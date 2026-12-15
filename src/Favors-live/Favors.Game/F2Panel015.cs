using System;
using System.Collections.Generic;
using System.Text;
using Favors.Core;

namespace Favors.Game;

// 0.1.15 (Mike 12 Dec 21:04: "why do the ctrl f7 favours get a menu of their own again whats the fucing point"):
// the favor panel is served to Outfit F2 > Leads through Favors.v1.Panel.
//   "rows"        -> title \x1E info lines joined by \x1F \x1E rows "id\x1Dlabel" joined by \x1F
//   "pick" + id   -> does what Enter on that row did in the old Ctrl+F7 panel, returns the line it said.
// While Outfit hosts it (OutfitMod.v1.FavorsInF2), Ctrl+F7 only points to F2. Kill switch: Favors.ini [Missions] PanelInF2=false.
public sealed partial class FavorsScript
{
	private bool F2Hosts015()
	{
		if (!_cfg.PanelInF2)
		{
			return false;
		}
		try
		{
			return AppDomain.CurrentDomain.GetData("OutfitMod.v1.FavorsInF2") is bool b && b;
		}
		catch
		{
			return false;
		}
	}

	private string PanelBus015(string verb, string arg)
	{
		try
		{
			string v = (verb ?? "").ToLowerInvariant();
			if (v == "rows")
			{
				if (!_cfg.Enabled || !_cfg.PanelInF2)
				{
					return "";
				}
				FavorInstance current = _eng.Current;
				bool none = current == null || current.State == FavorState.Resolved || current.State == FavorState.Idle;
				StringBuilder sb = new StringBuilder();
				sb.Append(none ? "" : (current.Title + " - " + current.Town)).Append('\u001E');
				sb.Append(none ? "" : string.Join("\u001F", PanelLines())).Append('\u001E');
				List<string> rows = new List<string>();
				if (!none)
				{
					foreach (PanelRow r in PanelRows())
					{
						if (r.Id == "close")
						{
							continue;
						}
						rows.Add(r.Id + "\u001D" + ((r.Id == "walk") ? "Turn it down" : r.Label));
					}
				}
				sb.Append(string.Join("\u001F", rows));
				return sb.ToString();
			}
			if (v == "card")
			{
				return PanelCard016();
			}
			if (v == "pick")
			{
				return PanelPick015(arg ?? "");
			}
			return null;
		}
		catch (Exception ex)
		{
			Log.Error("[F2FAVOR] " + verb + ": " + ex.Message);
			return "";
		}
	}

	private string PanelPick015(string id)
	{
		FavorInstance current = _eng.Current;
		Log.Info("[F2FAVOR] pick " + id + ((current != null) ? (" on " + current.Title + " (" + current.State.ToString() + ")") : ""));
		if (current == null)
		{
			return "";
		}
		string said = "";
		switch (id)
		{
		case "inperson":
		{
			MissionPlan missionPlan = _eng.StartMission(RollFor(current), Nat.GameMin());
			if (missionPlan == null)
			{
				said = "Can't take this one on in person.";
				break;
			}
			MLog("job taken (F2): " + current.Title + " - " + missionPlan.Mark + " (" + missionPlan.FactionName + ") at " + missionPlan.SiteName);
			said = missionPlan.Mark + " is at " + missionPlan.SiteName + ". Marked on your map.";
			_eng.Save(rotate: true);
			break;
		}
		case "accept":
			if (_eng.Accept())
			{
				said = "Accepted on paper: " + current.Title + ". Pick a path.";
				_eng.Save(rotate: true);
			}
			break;
		case "walk":
		case "calloff":
		{
			ResolveResult rr = _eng.Decline();
			said = rr.Chronicle;
			_eng.Save(rotate: true);
			break;
		}
		default:
			if (id.StartsWith("p:", StringComparison.Ordinal))
			{
				said = _eng.PaperChoose(id.Substring(2)) ?? "";
				if (said.Length > 0)
				{
					_eng.Save(rotate: true);
				}
			}
			else if (id.StartsWith("b:", StringComparison.Ordinal))
			{
				ResolveResult rr2 = _eng.Choose(id.Substring(2));
				said = rr2.Chronicle + RewardLine0118(rr2);
				_eng.Save(rotate: true);
				Log.Info("[FAVOR] paper path (F2) " + id.Substring(2) + " -> " + rr2.Outcome);
			}
			break;
		}
		_nextOverlayBuild = 0;
		if (!string.IsNullOrEmpty(said))
		{
			Toast(said);
		}
		return said;
	}

	// 0.1.18 (Mike 14 Dec 02:42, after The Feud: "do I get respect or something bro?"): a finished favour always says what it got
	// you - the standing it moved in that town and the reward - instead of only the story line. [Favors.ini ShowReward=false hides it]
	private string RewardLine0118(ResolveResult rr)
	{
		if (!_cfg.ShowReward || rr == null)
		{
			return "";
		}
		try
		{
			List<string> parts = new List<string>();
			foreach (InfluenceDelta d in rr.Effects)
			{
				if (d != null && d.Delta != 0 && !string.IsNullOrEmpty(d.Town))
				{
					parts.Add((d.Delta > 0 ? "respect in " : "standing lost in ") + d.Town + (string.IsNullOrEmpty(d.Faction) ? "" : (" with " + d.Faction)) + " " + (d.Delta > 0 ? "+" : "") + d.Delta);
				}
			}
			if (!string.IsNullOrEmpty(rr.RewardDetail))
			{
				parts.Add(rr.RewardDetail.Trim().TrimEnd('.'));
			}
			else if (rr.Ok && !string.IsNullOrEmpty(rr.Reward) && rr.Reward != "None")
			{
				parts.Add(rr.Reward);
			}
			if (parts.Count == 0)
			{
				return rr.Ok ? " (No reward this time.)" : "";
			}
			return " You earned: " + string.Join("; ", parts) + ".";
		}
		catch
		{
			return "";
		}
	}
}

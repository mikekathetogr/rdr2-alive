using System;
using System.Collections.Generic;
using Favors.Core;

namespace Favors.Game;

// 0.1.16 (Mike 12 Dec 22:21, F2 Leads favour: "this is the wort ui ive seen in my life"):
// a short card for Outfit F2 > Leads instead of the wall of text: Target / Where / Pay / Spot him / Watch out.
//   Favors.v1.Panel("card") -> title \x1E lines "Label\x1Dvalue" joined by \x1F   ("" = no card, Outfit falls back to the old lines)
// Kill switch: Favors.ini [Missions] PanelCard=false.
public sealed partial class FavorsScript
{
	private string PanelCard016()
	{
		if (!_cfg.Enabled || !_cfg.PanelInF2 || !_cfg.PanelCard)
		{
			return "";
		}
		FavorInstance current = _eng.Current;
		if (current == null || current.State == FavorState.Resolved || current.State == FavorState.Idle)
		{
			return "";
		}
		List<string> rows = new List<string>();
		Action<string, string> add = delegate(string k, string v)
		{
			if (!string.IsNullOrWhiteSpace(v))
			{
				rows.Add(k + "\u001D" + Flat016(v));
			}
		};
		MissionPlan p = _eng.Mission;
		bool mine = p != null && p.FavorId == current.Id && _cfg.Missions.Enabled;
		if (mine)
		{
			add("Asks", p.Giver + (string.IsNullOrEmpty(p.GiverRole) ? "" : (", " + p.GiverRole)));
			add("Target", p.Mark + ((p.FactionName != null) ? (" (" + p.FactionName + ")") : ""));
			add("Where", p.SiteName + (_eng.MissionOpen || _eng.CanDoInPerson ? ", on your map" : ""));
			add("Pay", "$" + (p.PayCents + p.QuietBonusCents) / 100 + " quiet, $" + p.PayCents / 100 + " loud");
			MissionTell tell = null;
			try
			{
				tell = MissionGen.Tell(p.TellId);
			}
			catch
			{
			}
			add("Spot him", (tell != null) ? tell.Brief : null);
			add("Watch out", (p.Decoys > 0 ? (p.Decoys + " look-alikes") : "") + ((p.Decoys > 0 && p.Guards > 0) ? ", " : "") + (p.Guards > 0 ? (p.Guards + " on guard") : ""));
		}
		else
		{
			add("Job", FirstSentence016(current.Setup));
			string where = null;
			try
			{
				where = _eng.PlaceLine();
			}
			catch
			{
			}
			add("Where", where);
		}
		if (_eng.MissionOpen && p != null)
		{
			add("Now", (p.Stage == MissionStage.Travel) ? ("ride to " + p.SiteName) : ("find " + p.Mark + (p.Identified ? " (you know his face)" : "")));
		}
		if (!string.IsNullOrEmpty(current.Twist) && current.TwistRevealed)
		{
			add("Twist", current.Twist);
		}
		if (_eng.CrewHolds && _eng.Paper != null)
		{
			add("Your man", _eng.Paper.Who + " at " + _eng.Paper.SiteName + ((_eng.Paper.Pending == "orders") ? ", waiting on your word" : ""));
		}
		if (rows.Count == 0)
		{
			return "";
		}
		return current.Title + " - " + current.Town + "\u001E" + string.Join("\u001F", rows);
	}

	private static string Flat016(string s)
	{
		return (s ?? "").Replace('\u001D', ' ').Replace('\u001E', ' ').Replace('\u001F', ' ').Replace('\n', ' ').Replace('\r', ' ').Trim().TrimEnd('.');
	}

	private static string FirstSentence016(string s)
	{
		s = (s ?? "").Trim();
		int i = s.IndexOf(". ", StringComparison.Ordinal);
		return (i > 20) ? s.Substring(0, i) : s;
	}
}

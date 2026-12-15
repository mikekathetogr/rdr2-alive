using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Native;

namespace OutfitMod;

// 0.7.459 (Mike 22:35): "the camps tab should just be MY CAMP TAB". F2 "Camps" is now your own camp:
// where it is, make / move / break it, track it, who is there, who is out, captives, purse - and when you
// stand in it, the full camp menu (crew, purse, supplies, captives, jobs) right in the tab.
// Rival camps you know of move to their own tab "Rival camps" (unchanged rows).
// Kill switch: Outfit.ini CampsTabIsMine=false (old single "Camps" tab).
public sealed partial class OutfitScript
{
	private int _myCampBlip07459;

	private void AddMyCampTabs07459(List<MenuTab> T)
	{
		T.Add(new MenuTab("Camps", MyCampRows07459));
		if (Camps07427.Tab && !Cfg.RivalCampsOnMap)
		{
			T.Add(new MenuTab("Rival camps", CampRows07427));
		}
	}

	internal List<MenuItem> MyCampRows07459()
	{
		List<MenuItem> L = new List<MenuItem>();
		SaveData d = Store.Data;
		bool set = d.CampSet;
		bool atCamp = false;
		try
		{
			atCamp = set && AtCamp();
		}
		catch
		{
		}
		if (set)
		{
			double dist = Math.Sqrt((d.CampX - PPos.X) * (d.CampX - PPos.X) + (d.CampY - PPos.Y) * (d.CampY - PPos.Y));
			string where = atCamp ? "You're in your camp." : ("Your camp is " + Camps07427.DistWords(dist) + " " + DipFx07427.Compass(PPos.X, PPos.Y, d.CampX, d.CampY) + ".");
			L.Add(MenuItem.InfoRow("mc:where", where, null));
		}
		else
		{
			L.Add(MenuItem.InfoRow("mc:where", "You have no camp pitched. Stand where you want it, on foot, and pick \"Make camp here\".", null));
		}
		string cw;
		bool canSet = CanSetCamp(out cw);
		L.Add(MenuItem.Row("mc:set", set ? "Move camp here" : "Make camp here", set ? "your camp moves to where you stand" : "pitch your gang's camp where you stand", canSet, cw, SetCamp));
		if (set && !atCamp)
		{
			L.Add(MenuItem.Row("mc:track", "Track my camp", "marks your camp on the map", true, null, delegate
			{
				TrackMyCamp07459();
			}));
		}
		if (set)
		{
			bool here = BreakCampHere07456();
			bool cap = HasCampCaptive;
			L.Add(MenuItem.Row("mc:break", "Break camp", "takes the whole camp down", here && !cap, cap ? "a captive is held at camp" : "only standing in your own camp", StrikeCamp));
		}
		List<Member> ms = d.Members ?? new List<Member>();
		List<string> home = new List<string>();
		List<string> out1 = new List<string>();
		List<string> held = new List<string>();
		int dead = 0;
		foreach (Member m in ms)
		{
			string st = (m.State ?? "").ToLowerInvariant();
			if (st == "dead")
			{
				dead++;
			}
			else if (st == "held")
			{
				held.Add(m.Name + (string.IsNullOrEmpty(m.HeldBy) ? "" : (" (" + m.HeldBy + ")")));
			}
			else
			{
				string s;
				try
				{
					s = ManState(m);
				}
				catch
				{
					s = st;
				}
				if (s == "at camp")
				{
					home.Add(m.Name);
				}
				else
				{
					out1.Add(m.Name + " - " + s);
				}
			}
		}
		L.Add(MenuItem.InfoRow("mc:h:People", "-- People --", null));
		L.Add(MenuItem.InfoRow("mc:home", "At camp (" + home.Count + "): " + (home.Count == 0 ? "nobody" : string.Join(", ", home)), null));
		if (out1.Count > 0)
		{
			L.Add(MenuItem.InfoRow("mc:out", "Out (" + out1.Count + "): " + string.Join(", ", out1), null));
		}
		if (held.Count > 0)
		{
			L.Add(MenuItem.InfoRow("mc:held", "Held by rivals (" + held.Count + "): " + string.Join(", ", held), null));
		}
		if (dead > 0)
		{
			L.Add(MenuItem.InfoRow("mc:dead", "Buried: " + dead, null));
		}
		int caps = (d.CampCaptives?.Count ?? 0) + ((d.PoleCaptive != null) ? 1 : 0);
		L.Add(MenuItem.InfoRow("mc:caps", "Captives at camp: " + caps + ". Purse: $" + (d.CampCashCents / 100) + "." + (d.CampCashCents % 100).ToString("00"), null));
		if (atCamp)
		{
			AddCampSection07459(L, "Crew", CampCrewRows);
			AddCampSection07459(L, "Purse", CampPurseRows);
			AddCampSection07459(L, "Supplies", CampSupplyRows);
			AddCampSection07459(L, "Captives", CampCaptiveRows);
			AddCampSection07459(L, "Jobs", CampJobRows);
		}
		else if (set)
		{
			L.Add(MenuItem.InfoRow("mc:foot", "Crew, purse, supplies, captives and jobs show here when you're standing in your camp.", null));
		}
		return L;
	}

	private void AddCampSection07459(List<MenuItem> L, string title, Func<List<MenuItem>> rows)
	{
		try
		{
			List<MenuItem> r = rows();
			if (r == null || r.Count == 0)
			{
				return;
			}
			L.Add(MenuItem.InfoRow("mc:h:" + title, "-- " + title + " --", null));
			L.AddRange(r);
		}
		catch (Exception ex)
		{
			Log.Info("[MYCAMP] " + title + " rows: " + ex.Message);
		}
	}

	private void TrackMyCamp07459()
	{
		SaveData d = Store.Data;
		try
		{
			if (_myCampBlip07459 != 0)
			{
				N.RemoveBlip(_myCampBlip07459);
				_myCampBlip07459 = 0;
			}
			int b = MAP.BLIP_ADD_FOR_COORDS(N.Hash2("BLIP_STYLE_WAYPOINT"), d.CampX, d.CampY, d.CampZ);
			if (b != 0)
			{
				MAP._SET_BLIP_NAME(b, "My camp");
				_myCampBlip07459 = b;
			}
			Note("Your camp is marked.");
			Log.Info("[MYCAMP] tracked camp at " + d.CampX + "," + d.CampY);
		}
		catch (Exception ex)
		{
			Log.Info("[MYCAMP] track: " + ex.Message);
			Note("Couldn't mark the camp.");
		}
	}
}

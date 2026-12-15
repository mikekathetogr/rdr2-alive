using System;
using System.Collections.Generic;
using System.Linq;
using RDR2.Math;

namespace OutfitMod;

// 0.7.536 (Mike 13 Dec 01:29-01:30 Q12 "what exactly are we contesting ... theres no businesses", Q13 "are thye ever gonna
// pushh"). Rivals now really push, whether you are there or not:
//  - Once per game hour each town with a business where a rival gang holds turf may draw a push. The chance grows the longer
//    since their last push there and when your share beats theirs; at the latest one comes every 3 game days.
//  - You are warned first (a local or a rat brings word): "The <gang> mean to ride on <town> - in about N hours."
//  - When it lands: if you are in town it becomes the normal push scene you fight. If not, your men posted there at that
//    hour hold it or don't: more of yours than theirs and the push breaks (ground +1); fewer and they take ground (-1, -2
//    if you had nobody there). So men have to be there through the day, not only at midnight.
//  - Turf circles are drawn only where there is something to take (a business); empty wilderness circles go.
//  - The "biggest piece" rumour no longer says that about a gang with less turf than you.
// Kill switches: Outfit.ini RivalPush=false, BizZonesOnly=false.
public sealed partial class OutfitScript
{
	private long _pushHour07536;

	private void RivalPushTick07536()
	{
		if (!Cfg.RivalPush07536 || !TurfOnline)
		{
			return;
		}
		long gm = GameMin();
		long hour = gm / 60;
		if (hour <= 0 || hour == _pushHour07536)
		{
			return;
		}
		bool first = _pushHour07536 == 0;
		_pushHour07536 = hour;
		if (first)
		{
			return;
		}
		SaveData sd = Store.Data;
		if (sd.PushDue07536 == null)
		{
			sd.PushDue07536 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		}
		if (sd.PushBy07536 == null)
		{
			sd.PushBy07536 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}
		if (sd.PushLast07536 == null)
		{
			sd.PushLast07536 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		}
		foreach (DistrictDef def in Districts.All)
		{
			if (def == null || !def.HasBusiness || def.Key == "grizzlies")
			{
				continue;
			}
			try
			{
				if (sd.PushDue07536.TryGetValue(def.Key, out var due))
				{
					if (gm >= due)
					{
						LandPush07536(def, gm);
					}
					continue;
				}
				MaybeWarnPush07536(def, gm);
			}
			catch (Exception ex)
			{
				Log.Dbg("rival push " + def.Key + ": " + ex.Message);
			}
		}
	}

	private void MaybeWarnPush07536(DistrictDef def, long gm)
	{
		SaveData sd = Store.Data;
		DistrictState ds = DS(def.Key);
		if (!string.IsNullOrEmpty(ds.PushScene) || PushQuiet(def.Key))
		{
			return;
		}
		Dictionary<string, int> row = LiveRow(def.Key);
		if (row == null)
		{
			return;
		}
		KeyValuePair<string, int> top = (from kv in row
			where kv.Key != "vdl" && kv.Key != "army" && kv.Value > 0 && IsGang(kv.Key)
			orderby kv.Value descending
			select kv).FirstOrDefault();
		if (top.Key == null)
		{
			return;
		}
		row.TryGetValue("vdl", out var me);
		if (me <= 0)
		{
			return;
		}
		sd.PushLast07536.TryGetValue(def.Key, out var last);
		if (last == 0)
		{
			sd.PushLast07536[def.Key] = gm;
			Store.Dirty();
			return;
		}
		double days = (double)(gm - last) / 1440.0;
		if (days < 1.0)
		{
			return;
		}
		double pct = 2.0 + days * 2.0 + ((me > top.Value) ? 3.0 : 0.0);
		if (days < 3.0 && Rng.NextDouble() * 100.0 >= pct)
		{
			return;
		}
		int inHours = 2 + Rng.Next(5);
		sd.PushDue07536[def.Key] = gm + inHours * 60;
		sd.PushBy07536[def.Key] = top.Key;
		sd.PushLast07536[def.Key] = gm;
		Store.Dirty();
		string town = def.Town ?? def.Name;
		Report("Word from " + town + ": the " + Cfg.FactionName(top.Key) + " mean to ride on " + town + " - in about " + inHours + " hours. Have men posted there.");
		Log.Info("[RIVALPUSH] warned: " + top.Key + " will push " + def.Key + " in " + inHours + " game h (their share " + top.Value + ", yours " + me + ", " + days.ToString("0.0") + " days since the last)");
	}

	private void LandPush07536(DistrictDef def, long gm)
	{
		SaveData sd = Store.Data;
		sd.PushBy07536.TryGetValue(def.Key, out var gang);
		sd.PushDue07536.Remove(def.Key);
		sd.PushBy07536.Remove(def.Key);
		Store.Dirty();
		if (string.IsNullOrEmpty(gang))
		{
			return;
		}
		string town = def.Town ?? def.Name;
		DistrictDef here = Districts.At(PPos);
		if (here != null && here.Key == def.Key && string.IsNullOrEmpty(DS(def.Key).PushScene))
		{
			QueueScene(def, "ride", gang, null);
			Log.Info("[RIVALPUSH] " + gang + " push on " + def.Key + " lands with you in town - push scene");
			return;
		}
		int mine = MyLiving(def, gm);
		int theirs = 0;
		try
		{
			RivalLiving(def).TryGetValue(gang, out theirs);
		}
		catch
		{
		}
		theirs = Math.Max(2, theirs);
		if (mine > theirs)
		{
			SendShift(def, 1, "rival push broken: your " + mine + " posted men vs " + theirs + " " + gang);
			Report("The " + Cfg.FactionName(gang) + " rode on " + town + ". Your " + mine + " men held - they rode off. Ground +1.");
			Log.Info("[RIVALPUSH] " + gang + " push on " + def.Key + " broken off-screen: " + mine + " of yours vs " + theirs);
		}
		else
		{
			int pts = (mine == 0) ? 2 : 1;
			SendShift(def, -pts, "rival push: " + gang + " " + theirs + " vs your " + mine + " posted");
			Report("The " + Cfg.FactionName(gang) + " rode on " + town + (mine == 0 ? " and found nobody of yours there" : (" - your " + mine + " men were too few")) + ". Ground -" + pts + ".");
			Log.Info("[RIVALPUSH] " + gang + " push on " + def.Key + " won off-screen: " + theirs + " vs your " + mine + " (-" + pts + ")");
		}
	}
}
using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.535 (Mike 13 Dec 01:49 Q20: "is there any reason for me to place my guys at the town posted all day instead of posting
// them just before tick"). The daily turf count no longer looks only at who stands in town at midnight. Every game hour Outfit
// notes how many of your men are posted in each town; at the daily tick it uses the day's average (rounded). Posting men just
// before midnight now counts for about one hour out of 24. Kill switch: Outfit.ini TurfHours=false (old midnight count).
public sealed partial class OutfitScript
{
	private void TurfHourSample07535()
	{
		if (!Cfg.TurfHours07535)
		{
			return;
		}
		long gm = GameMin();
		long hour = gm / 60;
		SaveData sd = Store.Data;
		if (hour <= 0 || hour == sd.TurfHourLast07535)
		{
			return;
		}
		bool first = sd.TurfHourLast07535 == 0;
		sd.TurfHourLast07535 = hour;
		if (first)
		{
			return;
		}
		if (sd.TurfHourSum07535 == null)
		{
			sd.TurfHourSum07535 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		}
		if (sd.TurfHourN07535 == null)
		{
			sd.TurfHourN07535 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		}
		foreach (DistrictDef def in Districts.All)
		{
			if (def == null || !def.HasBusiness)
			{
				continue;
			}
			int n = MyLiving(def, gm);
			sd.TurfHourSum07535.TryGetValue(def.Key, out var s);
			sd.TurfHourN07535.TryGetValue(def.Key, out var c);
			sd.TurfHourSum07535[def.Key] = s + n;
			sd.TurfHourN07535[def.Key] = c + 1;
		}
		Store.Dirty();
	}

	private int TurfAvg07535(DistrictDef def, long gm, bool consume)
	{
		int now = MyLiving(def, gm);
		if (!Cfg.TurfHours07535)
		{
			return now;
		}
		SaveData sd = Store.Data;
		double s = 0.0;
		int c = 0;
		if (sd.TurfHourSum07535 != null)
		{
			sd.TurfHourSum07535.TryGetValue(def.Key, out s);
		}
		if (sd.TurfHourN07535 != null)
		{
			sd.TurfHourN07535.TryGetValue(def.Key, out c);
		}
		if (c < 4)
		{
			return now;
		}
		int avg = (int)Math.Round(s / c, MidpointRounding.AwayFromZero);
		if (consume)
		{
			Log.Info("[TURFHOURS] " + def.Key + ": your men averaged " + (s / c).ToString("0.0") + " over " + c + " game hours (" + now + " there right now) -> counted " + avg);
			sd.TurfHourSum07535.Remove(def.Key);
			sd.TurfHourN07535.Remove(def.Key);
			Store.Dirty();
		}
		return avg;
	}
}
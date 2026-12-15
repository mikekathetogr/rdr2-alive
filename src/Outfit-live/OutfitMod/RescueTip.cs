using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class RescueTip
{
	public static bool ShouldTell(bool heard, long toldMin, long nowMin, bool wordAll, bool early, bool due, bool newsOn, int repeatMin)
	{
		if (!heard)
		{
			if (!(wordAll || early || due))
			{
				return !newsOn;
			}
			return true;
		}
		if (!wordAll || repeatMin <= 0)
		{
			return false;
		}
		if (toldMin > 0)
		{
			return nowMin - toldMin >= repeatMin;
		}
		return true;
	}

	public static string Dist(float km)
	{
		if (km < 0f)
		{
			return "";
		}
		if (!(km < 1f))
		{
			return km.ToString("0.0", CultureInfo.InvariantCulture) + " km";
		}
		return ((int)Math.Round(km * 1000f / 10f) * 10).ToString(CultureInfo.InvariantCulture) + " m";
	}

	public static string Where(string place, string dir, float km)
	{
		string p = (string.IsNullOrEmpty(place) ? "a camp out in the country" : place);
		if (km < 0f)
		{
			return "near " + p;
		}
		return "near " + p + ", about " + Dist(km) + (string.IsNullOrEmpty(dir) ? "" : (" " + dir)) + " of here";
	}

	public static string Compose(IList<RescueMan> men)
	{
		if (men == null || men.Count == 0)
		{
			return null;
		}
		if (men.Count == 1)
		{
			RescueMan i = men[0];
			string g = (string.IsNullOrEmpty(i.Gang) ? "a rival outfit" : i.Gang);
			return "Word is " + (string.IsNullOrEmpty(i.Name) ? "one of your men" : i.Name) + " is being held by the " + g + " " + Where(i.Place, i.Dir, i.Km) + ". It's marked on your map.";
		}
		List<string> gangs = men.Select((RescueMan x) => x.Gang ?? "").Distinct().ToList();
		string by = ((gangs.Count == 1 && gangs[0].Length > 0) ? (" by the " + gangs[0]) : "");
		IEnumerable<string> parts = men.Select((RescueMan x) => (string.IsNullOrEmpty(x.Name) ? "a man" : x.Name) + ((x.Km >= 0f) ? (" (" + Dist(x.Km) + (string.IsNullOrEmpty(x.Dir) ? "" : (" " + x.Dir)) + ")") : ""));
		return "Word is " + men.Count + " of your men are held" + by + ": " + string.Join(", ", parts) + ". The camps are marked on your map.";
	}

	public static string ReportLine(RescueMan m)
	{
		string g = (string.IsNullOrEmpty(m.Gang) ? "a rival outfit" : m.Gang);
		return (string.IsNullOrEmpty(m.Name) ? "One of your men" : m.Name) + " is held by the " + g + " " + Where(m.Place, m.Dir, m.Km) + ".";
	}
}

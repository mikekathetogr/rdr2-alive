using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class Desertion
{
	public static int Streak(int prev, bool unpaidToday)
	{
		if (!unpaidToday)
		{
			return 0;
		}
		return prev + 1;
	}

	public static bool CanGo(DesertView m, DesertCfg c)
	{
		if (m != null && !m.Riding && (m.State == "home" || m.State == "posted"))
		{
			return m.Loyalty <= c.MaxLoyalty;
		}
		return false;
	}

	public static List<DesertView> Pick(int streak, IEnumerable<DesertView> men, DesertCfg c)
	{
		if (streak < c.AfterDays || men == null)
		{
			return new List<DesertView>();
		}
		return (from m in men
			where CanGo(m, c)
			orderby m.Loyalty, m.Name
			select m).Take(Math.Max(0, c.PerDay)).ToList();
	}

	public static string Line(string name, int streak)
	{
		return name + " walked out - " + streak + " days without pay. He took nothing but his horse.";
	}
}

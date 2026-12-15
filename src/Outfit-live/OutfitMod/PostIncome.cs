using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class PostIncome
{
	public static int Cents(IEnumerable<(string town, int share)> posts, PostIncomeCfg c)
	{
		if (posts == null)
		{
			return 0;
		}
		double total = 0.0;
		foreach (IGrouping<string, (string, int)> g in from p in posts
			where !string.IsNullOrEmpty(p.town)
			group p by p.town)
		{
			int men = Math.Min(Math.Max(0, c.MaxMenPerTown), g.Count());
			int share = Math.Max(0, Math.Min(100, g.First().Item2));
			total += (double)men * Math.Max(0.0, c.PerManDollars) * (1.0 + (double)share / 100.0);
		}
		return (int)Math.Round(total * 100.0, MidpointRounding.AwayFromZero);
	}
}

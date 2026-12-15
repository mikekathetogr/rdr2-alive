using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class WorldEvents
{
	public static readonly EvDef[] Defs = new EvDef[10]
	{
		new EvDef
		{
			Id = "spoil",
			Setback = true,
			Weight = 3,
			Needs = "camp",
			MinCents = 200,
			MaxCents = 600,
			Title = "Camp supplies spoiled"
		},
		new EvDef
		{
			Id = "theft",
			Setback = true,
			Weight = 2,
			Needs = "campcash",
			MinCents = 300,
			MaxCents = 1500,
			Title = "Somebody lifted cash from the camp chest"
		},
		new EvDef
		{
			Id = "skim",
			Setback = true,
			Weight = 3,
			Needs = "payer",
			MinCents = 200,
			MaxCents = 800,
			Title = "A shopkeeper skimmed your protection",
			Respect = 0
		},
		new EvDef
		{
			Id = "graffiti",
			Setback = true,
			Weight = 2,
			Needs = "rivalpost",
			Title = "A rival gang left a warning by their post",
			Standing = -2
		},
		new EvDef
		{
			Id = "spook",
			Setback = true,
			Weight = 2,
			MinCents = 300,
			MaxCents = 800,
			Title = "Your horse spooked and wrecked a garden - fined",
			Law = -1.0
		},
		new EvDef
		{
			Id = "tip",
			Setback = false,
			Weight = 3,
			Needs = "payer",
			Title = "A friendly shopkeeper tipped you off",
			Respect = 2
		},
		new EvDef
		{
			Id = "stash",
			Setback = false,
			Weight = 2,
			MinCents = 1000,
			MaxCents = 3000,
			Title = "A stray stash lead paid off"
		},
		new EvDef
		{
			Id = "gift",
			Setback = false,
			Weight = 3,
			MinCents = 300,
			MaxCents = 1000,
			Title = "A grateful townsperson pressed cash on you",
			Respect = 3
		},
		new EvDef
		{
			Id = "recruit",
			Setback = false,
			Weight = 2,
			Title = "Word is a drifter wants to ride with you"
		},
		new EvDef
		{
			Id = "lawnod",
			Setback = false,
			Weight = 1,
			Needs = "lawok",
			Title = "The sheriff tipped his hat to you",
			Law = 2.0
		}
	};

	public static EvDef Get(string id)
	{
		return Defs.FirstOrDefault((EvDef d) => d.Id == id);
	}

	public static bool Applies(EvDef d, EvCtx c)
	{
		if (d == null)
		{
			return false;
		}
		if (c == null)
		{
			return d.Needs == null;
		}
		switch (d.Needs)
		{
		case null:
			return true;
		case "camp":
			return c.HasCamp;
		case "campcash":
			if (c.HasCamp)
			{
				return c.CampCashCents >= d.MinCents;
			}
			return false;
		case "payer":
			return c.HasPayer;
		case "rivalpost":
			return c.HasRivalPost;
		case "lawok":
			return c.LawOk;
		default:
			return false;
		}
	}

	public static EvDef Pick(Random r, bool setback, EvCtx c)
	{
		List<EvDef> pool = Defs.Where((EvDef d) => d.Setback == setback && Applies(d, c)).ToList();
		int total = pool.Sum((EvDef d) => Math.Max(0, d.Weight));
		if (total <= 0)
		{
			return null;
		}
		int x = r.Next(total);
		foreach (EvDef d2 in pool)
		{
			x -= Math.Max(0, d2.Weight);
			if (x < 0)
			{
				return d2;
			}
		}
		return pool[pool.Count - 1];
	}

	public static bool RollToday(Random r, int pct, long dayNum, long lastDayNum, int gapDays)
	{
		if (pct <= 0)
		{
			return false;
		}
		if (lastDayNum > 0 && dayNum - lastDayNum < Math.Max(0, gapDays))
		{
			return false;
		}
		return r.Next(100) < Math.Min(100, pct);
	}

	public static int MinuteOfDay(Random r)
	{
		return 480 + r.Next(720);
	}

	public static int Cents(Random r, EvDef d, EvCtx c)
	{
		if (d == null || d.MaxCents <= 0)
		{
			return 0;
		}
		int v = d.MinCents + r.Next(Math.Max(1, d.MaxCents - d.MinCents + 1));
		if (d.Setback && c != null)
		{
			v = ((!(d.Needs == "campcash")) ? Math.Min(v, Math.Max(0, c.PurseCents + ((d.Needs == "camp") ? c.CampCashCents : 0))) : Math.Min(v, Math.Max(0, c.CampCashCents)));
		}
		return Math.Max(0, v);
	}

	public static string Money(int cents)
	{
		return "$" + ((double)cents / 100.0).ToString((cents % 100 == 0) ? "0" : "0.00", CultureInfo.InvariantCulture);
	}

	public static string Line(EvDef d, int cents, string detail)
	{
		if (d == null)
		{
			return "";
		}
		string i = ((cents > 0) ? (" " + (d.Setback ? "-" : "+") + Money(cents)) : "");
		string fx = ((d.Respect != 0) ? (" respect " + ((d.Respect > 0) ? "+" : "") + d.Respect) : "") + ((d.Standing != 0) ? (" standing " + d.Standing) : "") + ((d.Law != 0.0) ? (" law " + ((d.Law > 0.0) ? "+" : "") + d.Law.ToString("0.#", CultureInfo.InvariantCulture)) : "");
		return (d.Setback ? "SETBACK " : "GOOD NEWS ") + d.Title + (string.IsNullOrEmpty(detail) ? "" : (" (" + detail + ")")) + i + fx;
	}
}

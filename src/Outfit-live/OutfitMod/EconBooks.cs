using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class EconBooks
{
	public const string Other = "other (trades, fines, raids)";

	public static readonly string[] Transfers = new string[3] { "you took the cut", "you put in the chest", "you took from the chest" };

	public static bool IsTransfer(string cat)
	{
		return Array.IndexOf(Transfers, cat) >= 0;
	}

	public static double TurfShare(IList<int> townShares, int minShare)
	{
		if (townShares == null || townShares.Count == 0)
		{
			return 0.0;
		}
		double sum = 0.0;
		foreach (int s in townShares)
		{
			if (s >= minShare)
			{
				sum += (double)Math.Max(0, Math.Min(100, s));
			}
		}
		return sum / (double)townShares.Count;
	}

	public static int TurfIncomeCents(double share, EconBooksCfg c)
	{
		return (int)Math.Round(Math.Max(0.0, share) * Math.Max(0.0, c.TurfPerSharePoint) * 100.0, MidpointRounding.AwayFromZero);
	}

	public static int DaysCovered(int purseCents, int chestCents, int wagesPerDayCents)
	{
		if (wagesPerDayCents <= 0)
		{
			return -1;
		}
		return (Math.Max(0, purseCents) + Math.Max(0, chestCents)) / wagesPerDayCents;
	}

	public static BooksDay Close(long day, IDictionary<string, int> lines, int startCents, int endCents, int wagesPerDayCents, EconBooksCfg c)
	{
		BooksDay b = new BooksDay
		{
			Day = day,
			EndCents = endCents,
			WagesCents = wagesPerDayCents
		};
		int known = 0;
		if (lines != null)
		{
			foreach (KeyValuePair<string, int> kv in from x in lines
				where x.Value != 0
				orderby Math.Abs(x.Value) descending
				select x)
			{
				b.Lines.Add(new BookLine
				{
					Cat = kv.Key,
					Cents = kv.Value
				});
				known += kv.Value;
			}
		}
		int other = endCents - startCents - known;
		if (Math.Abs(other) >= c.OtherMinCents)
		{
			b.Lines.Add(new BookLine
			{
				Cat = "other (trades, fines, raids)",
				Cents = other
			});
		}
		foreach (BookLine i in b.Lines)
		{
			if (!IsTransfer(i.Cat))
			{
				if (i.Cents > 0)
				{
					b.InCents += i.Cents;
				}
				else
				{
					b.OutCents -= i.Cents;
				}
			}
		}
		b.NetCents = b.InCents - b.OutCents;
		return b;
	}

	public static string D(int cents)
	{
		return ((cents < 0) ? "-$" : "$") + ((double)Math.Abs(cents) / 100.0).ToString((Math.Abs(cents) % 100 == 0) ? "0" : "0.00", CultureInfo.InvariantCulture);
	}

	public static string Signed(int cents)
	{
		return ((cents >= 0) ? "+" : "") + D(cents);
	}

	public static string Head(BooksDay b)
	{
		return "in " + D(b.InCents) + ", out " + D(b.OutCents) + ", net " + Signed(b.NetCents);
	}

	public static string Summary(BooksDay b, int daysCovered)
	{
		IEnumerable<string> inn = from l in b.Lines
			where l.Cents > 0 && !IsTransfer(l.Cat)
			select l.Cat + " " + D(l.Cents);
		IEnumerable<string> outt = from l in b.Lines
			where l.Cents < 0 && !IsTransfer(l.Cat)
			select l.Cat + " " + D(-l.Cents);
		string s = "Day's books: in " + D(b.InCents) + (inn.Any() ? (" (" + string.Join(", ", inn) + ")") : "") + ", out " + D(b.OutCents) + (outt.Any() ? (" (" + string.Join(", ", outt) + ")") : "") + ", net " + Signed(b.NetCents) + ".";
		if (daysCovered >= 0)
		{
			s = s + " Wages covered for " + daysCovered + ((daysCovered == 1) ? " day." : " days.");
		}
		return s;
	}

	public static bool BigSwing(BooksDay b, EconBooksCfg c)
	{
		return Math.Abs(b.NetCents) >= c.BigSwingDollars * 100;
	}
}

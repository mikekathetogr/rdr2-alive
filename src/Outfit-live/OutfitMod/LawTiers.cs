using System;
using System.Globalization;

namespace OutfitMod;

internal static class LawTiers
{
	public static readonly string[] Names = new string[5] { "Trusted", "Clean", "Watched", "Hot", "Marked" };

	public static LawTier Of(double v, double trustedAt = 40.0, double cleanAt = 10.0, double hotAt = -20.0, double markedAt = -60.0)
	{
		if (v >= trustedAt)
		{
			return LawTier.Trusted;
		}
		if (v >= cleanAt)
		{
			return LawTier.Clean;
		}
		if (v > hotAt)
		{
			return LawTier.Watched;
		}
		if (v > markedAt)
		{
			return LawTier.Hot;
		}
		return LawTier.Marked;
	}

	public static string Name(LawTier t)
	{
		return Names[Math.Max(0, Math.Min(Names.Length - 1, (int)t))];
	}

	public static double SheriffPayMult(LawTier t)
	{
		return t switch
		{
			LawTier.Hot => 0.8, 
			LawTier.Watched => 1.0, 
			LawTier.Clean => 1.1, 
			LawTier.Trusted => 1.25, 
			_ => 0.0, 
		};
	}

	public static bool SheriffAccepts(LawTier t)
	{
		return t != LawTier.Marked;
	}

	public static string SheriffRefusal(LawTier t)
	{
		if (t != LawTier.Marked)
		{
			return null;
		}
		return "the law won't deal with you (law: Marked)";
	}

	public static double HeatMult(LawTier t)
	{
		return t switch
		{
			LawTier.Hot => 1.25, 
			LawTier.Watched => 1.0, 
			LawTier.Clean => 0.9, 
			LawTier.Trusted => 0.75, 
			_ => 1.5, 
		};
	}

	public static int SheriffPrice(int basePrice, LawTier t)
	{
		if (basePrice > 0)
		{
			return Math.Max((t != LawTier.Marked) ? 1 : 0, (int)Math.Round((double)basePrice * SheriffPayMult(t)));
		}
		return 0;
	}

	public static double Clamp(double v)
	{
		if (!double.IsNaN(v))
		{
			return Math.Max(-100.0, Math.Min(100.0, v));
		}
		return 0.0;
	}

	public static string Line(double v, LawTier t)
	{
		return "Law: " + Name(t) + " (" + ((v > 0.0) ? "+" : "") + Math.Round(v).ToString(CultureInfo.InvariantCulture) + ")";
	}
}

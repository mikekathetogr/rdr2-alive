using System;
using System.Collections.Generic;

namespace OutfitMod;

public static class DipFx07427
{
	public sealed class Spot
	{
		public string Gang;

		public string Key;

		public string Name;

		public float X;

		public float Y;

		public float Z;
	}

	public const string Switch = "[Diplomacy] BandEffects";

	public static bool Effects = true;

	public static bool IntelLetters = true;

	public static bool TrustedWarnings = true;

	public static double IntelEveryHours = 48.0;

	public static double IntelAnyHours = 12.0;

	public const float IntelMaxM = 1500f;

	public static bool NoRaids(Dip07425.Band b)
	{
		if (Effects)
		{
			return b >= Dip07425.Band.Tolerated;
		}
		return false;
	}

	public static bool NoHideoutDefense(Dip07425.Band b)
	{
		if (Effects)
		{
			return b >= Dip07425.Band.Friendly;
		}
		return false;
	}

	public static bool DropRaidGrudge(Dip07425.Band b)
	{
		if (Effects)
		{
			return b >= Dip07425.Band.Friendly;
		}
		return false;
	}

	public static bool Intel(Dip07425.Band b)
	{
		if (Effects && IntelLetters)
		{
			return b >= Dip07425.Band.Friendly;
		}
		return false;
	}

	public static bool Warns(Dip07425.Band b)
	{
		if (Effects && TrustedWarnings)
		{
			return b >= Dip07425.Band.Trusted;
		}
		return false;
	}

	public static Spot PickIntel(string friend, IEnumerable<Spot> spots, float px, float py, Func<string, string, bool> isRival, ISet<string> told)
	{
		Spot best = null;
		double bd = double.MaxValue;
		foreach (Spot s in spots)
		{
			if (s != null && !string.IsNullOrEmpty(s.Gang) && !(s.Gang == friend) && (told == null || !told.Contains(s.Key)) && (isRival == null || isRival(friend, s.Gang)))
			{
				double num = s.X - px;
				double dy = s.Y - py;
				double d = Math.Sqrt(num * num + dy * dy);
				if (!(d > 1500.0) && d < bd)
				{
					bd = d;
					best = s;
				}
			}
		}
		return best;
	}

	public static string Compass(float px, float py, float x, float y)
	{
		double a = Math.Atan2(x - px, y - py) * 180.0 / Math.PI;
		if (a < 0.0)
		{
			a += 360.0;
		}
		return (new string[8] { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" })[(int)Math.Round(a / 45.0) % 8];
	}

	public static string Far(double m)
	{
		if (!(m < 400.0))
		{
			if (!(m < 900.0))
			{
				return "a good ride";
			}
			return "a short ride";
		}
		return "close by";
	}

	public static string IntelText(string friendName, string rivalName, string place, string compass, string far)
	{
		return "A rider from the " + friendName + " found you: \"The " + rivalName + " keep a hideout " + far + " " + compass + " of here" + (string.IsNullOrEmpty(place) ? "" : (", out by " + place)) + ". Didn't hear it from us.\"";
	}

	public static string WarnText(string friendName, string rivalName, string target)
	{
		return "Word from the " + friendName + ": the " + rivalName + " are riding on " + target + ".";
	}

	public static string CfgLine()
	{
		return "[DIPLOMACY] BandEffects " + (Effects ? "on" : "off") + ", IntelLetters " + (IntelLetters ? "on" : "off") + ", TrustedWarnings " + (TrustedWarnings ? "on" : "off") + ", intel cap " + 1500f + " m (no pin)";
	}
}

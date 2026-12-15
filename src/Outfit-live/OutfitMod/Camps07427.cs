using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

public static class Camps07427
{
	public sealed class Site
	{
		public string Id;

		public string Owner;

		public string Label;

		public float X;

		public float Y;

		public float Z;

		public bool Hideout;

		public bool Known;
	}

	public static bool Tab = true;

	public static bool Marks = true;

	public static float SeenM = 120f;

	public const float MarkMaxM = 1500f;

	public static List<Site> Parse(string text)
	{
		List<Site> L = new List<Site>();
		if (string.IsNullOrEmpty(text))
		{
			return L;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] f = array[i].Trim().Split('|');
			if (f.Length >= 10 && !(f[0] != "CAMP") && !(f[1] != "1") && float.TryParse(f[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) && float.TryParse(f[5], NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
			{
				float.TryParse(f[6], NumberStyles.Float, CultureInfo.InvariantCulture, out var z);
				L.Add(new Site
				{
					Id = f[2],
					Owner = f[3],
					X = x,
					Y = y,
					Z = z,
					Hideout = (f[7] == "1"),
					Known = (f[8] == "1"),
					Label = f[9]
				});
			}
		}
		return L;
	}

	public static bool Shown(Site s, ISet<string> seen)
	{
		if (s != null)
		{
			if (!s.Known)
			{
				return seen?.Contains(s.Id) ?? false;
			}
			return true;
		}
		return false;
	}

	public static bool CanMark(Site s, ISet<string> seen, double distM)
	{
		if (Marks && s != null && !s.Hideout && seen != null && seen.Contains(s.Id))
		{
			return distM <= 1500.0;
		}
		return false;
	}

	public static string DistWords(double m)
	{
		if (!(m < 400.0))
		{
			if (!(m < 1500.0))
			{
				if (!(m < 4000.0))
				{
					return "far off";
				}
				return "a good ride";
			}
			return "a short ride";
		}
		return "close by";
	}
}

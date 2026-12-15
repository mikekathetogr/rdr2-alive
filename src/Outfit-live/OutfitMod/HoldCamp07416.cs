using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class HoldCamp07416
{
	public sealed class Camp
	{
		public string Id;

		public string Label;

		public string Gang;

		public float X;

		public float Y;

		public float Z;
	}

	public static bool Enabled = true;

	public static bool VanillaCamps = true;

	public static bool OwnCamp = true;

	public static bool ScaleGuards = true;

	public static bool Stash = true;

	public static bool Route = true;

	public static bool SpawnCheck = true;

	public static bool FixOld = true;

	public static int GuardsMin = 2;

	public static int GuardsMax = 5;

	public static string StashModels = "p_chest01x,p_trunk04x,p_trunk01x,p_strongbox01x";

	public static string OldAnchors = "Oscar Ratliff@Valentine|Burton Swain@Valentine";

	public const string KeyRoute = "rt07416:";

	public static readonly (string kind, float fwd, float right, float head)[] OwnLayout = new(string, float, float, float)[3]
	{
		("fire", 4f, 0f, 0f),
		("bed", 6.5f, 2.5f, 200f),
		("tent", 9f, -3.5f, 180f)
	};

	public static readonly (float fwd, float right) StashAt = (fwd: 2.5f, right: -3f);

	public static bool NemesisCamps = true;

	public static float Dist2D(double ax, double ay, double bx, double by)
	{
		double num = ax - bx;
		double dy = ay - by;
		return (float)Math.Sqrt(num * num + dy * dy);
	}

	public static Camp Choose(double kx, double ky, IEnumerable<Camp> camps, string gang, float effCap)
	{
		Camp best = null;
		float bd = float.MaxValue;
		if (camps == null || string.IsNullOrEmpty(gang))
		{
			return null;
		}
		foreach (Camp c in camps)
		{
			if (c != null && !(c.Gang != gang) && (c.X != 0f || c.Y != 0f))
			{
				float d = Dist2D(kx, ky, c.X, c.Y);
				if (d <= effCap && d < bd)
				{
					bd = d;
					best = c;
				}
			}
		}
		return best;
	}

	public static int Guards(int strength, double r01)
	{
		int b = ((strength <= 4) ? 2 : ((strength <= 8) ? 3 : ((strength <= 14) ? 4 : 5)));
		if (r01 < 0.2)
		{
			b--;
		}
		else if (r01 > 0.8)
		{
			b++;
		}
		int val = Math.Max(1, Math.Min(GuardsMin, GuardsMax));
		int hi = Math.Max(val, GuardsMax);
		return Math.Max(val, Math.Min(hi, b));
	}

	public static Dictionary<string, (string town, float x, float y)> ParseAnchors(string s)
	{
		Dictionary<string, (string, float, float)> d = new Dictionary<string, (string, float, float)>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(s))
		{
			return d;
		}
		string[] array = s.Split(';', '|');
		foreach (string part in array)
		{
			int at = part.IndexOf('@');
			if (at <= 0)
			{
				continue;
			}
			string name = part.Substring(0, at).Trim();
			string where = part.Substring(at + 1).Trim();
			if (name.Length != 0 && where.Length != 0)
			{
				string[] xy = where.Split(',');
				if (xy.Length == 2 && float.TryParse(xy[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var x) && float.TryParse(xy[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
				{
					d[name] = (null, x, y);
				}
				else
				{
					d[name] = (where, 0f, 0f);
				}
			}
		}
		return d;
	}

	public static List<string> Models(string csv)
	{
		List<string> i = new List<string>();
		if (string.IsNullOrWhiteSpace(csv))
		{
			return i;
		}
		string[] array = csv.Split(',');
		for (int j = 0; j < array.Length; j++)
		{
			string t = array[j].Trim();
			if (t.Length > 0)
			{
				i.Add(t);
			}
		}
		return i;
	}

	public static string SpawnVerdict(bool groundLoaded, bool wet)
	{
		if (groundLoaded)
		{
			if (!wet)
			{
				return null;
			}
			return "wet spot";
		}
		return "ground not loaded yet";
	}

	public static bool Exempt(string key)
	{
		return key?.StartsWith("rt07416:", StringComparison.Ordinal) ?? false;
	}

	public static string RouteLabel(bool on, string name)
	{
		if (!on)
		{
			return "Route to " + (name ?? "him");
		}
		return "Clear the route";
	}

	public static string RouteDetail(string place)
	{
		if (!string.IsNullOrEmpty(place))
		{
			return place;
		}
		return "where they hold him";
	}

	public static string KindWord(string kind)
	{
		return kind switch
		{
			"own" => "their own camp", 
			"vanilla" => "a gang camp", 
			"nemesis" => "a gang camp", 
			_ => "a camp", 
		};
	}

	public static string CfgLine()
	{
		return "[HOLDCAMP] cfg [HoldCamp] Enabled=" + Enabled + " VanillaCamps=" + VanillaCamps + " OwnCamp=" + OwnCamp + " ScaleGuards=" + ScaleGuards + " GuardsMin=" + GuardsMin + " GuardsMax=" + GuardsMax + " Stash=" + Stash + " Route=" + Route + " SpawnCheck=" + SpawnCheck + " FixOld=" + FixOld + " OldAnchors=" + OldAnchors + (Enabled ? "" : " (= 0.7.415)");
	}
}

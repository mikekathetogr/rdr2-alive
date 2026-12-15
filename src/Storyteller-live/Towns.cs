// The eight towns WorldSim tracks (names = WorldSim.ini Town.* keys). Centres are each town's general-store door from Outfit's district table; radius = how far from that point the town's life is active.
// Valentine is a normal row like every other town: it has NO special case and is never excluded or marked safe.
using System;
using System.Collections.Generic;

namespace Storyteller.Core;

internal sealed class TownDef
{
	public string Name, District; public float X, Y, Z, Radius;
	public TownDef(string name, string district, float x, float y, float z, float radius) { Name = name; District = district; X = x; Y = y; Z = z; Radius = radius; }
}

internal static class Towns
{
	public static readonly TownDef[] All =
	{
		new TownDef("Valentine", "heartlands", -324.63f, 803.98f, 117.88f, 200f),
		new TownDef("Strawberry", "big_valley", -1789.69f, -387.86f, 160.33f, 170f),
		new TownDef("Rhodes", "scarlett_meadows", 1328.17f, -1293.22f, 77.02f, 170f),
		new TownDef("Blackwater", "great_plains", -785.28f, -1323.79f, 44.88f, 230f),
		new TownDef("Saint Denis", "bayou_nwa", 2824.86f, -1319.70f, 46.75f, 380f),
		new TownDef("Annesburg", "roanoke", 2932.45f, 1302.07f, 44.48f, 170f),
		new TownDef("Armadillo", "cholla_springs", -3687.33f, -2622.47f, -13.43f, 170f),
		new TownDef("Tumbleweed", "gaptooth_ridge", -5485.73f, -2938.13f, -0.39f, 150f),
	};

	public static TownDef ByName(string n) { foreach (var t in All) if (string.Equals(t.Name, n, StringComparison.OrdinalIgnoreCase)) return t; return null; }

	/// the town whose active circle (scaled by radiusPct) holds the point, nearest centre wins; null = open country
	public static TownDef At(float x, float y, int radiusPct)
	{
		TownDef best = null; float bd = float.MaxValue;
		foreach (var t in All)
		{
			float dx = t.X - x, dy = t.Y - y, d2 = dx * dx + dy * dy, r = t.Radius * radiusPct / 100f;
			if (d2 <= r * r && d2 < bd) { bd = d2; best = t; }
		}
		return best;
	}

	public static float Dist2D(float ax, float ay, float bx, float by) { float dx = ax - bx, dy = ay - by; return (float)Math.Sqrt(dx * dx + dy * dy); }
}

internal static class Gangs
{
	public static string Name(string id)
	{
		switch ((id ?? "").ToLowerInvariant())
		{
			case "vdl": return "You";
			case "laramie": return "Laramie";
			case "odriscoll": return "O'Driscolls";
			case "army": return "Army";
			case "lemoyneraiders": return "Lemoyne Raiders";
			case "skinners": return "Skinner Brothers";
			case "murfree": return "Murfree Brood";
			case "delobo": return "Del Lobos";
			case "bronte": return "Bronte";
			case "nightfolk": return "Night Folk";
			case "klan": return "Klan";
			default: return string.IsNullOrEmpty(id) ? "nobody" : id;
		}
	}
	public static string The(string id) { string n = Name(id); return n == "You" ? "you" : n; }
}


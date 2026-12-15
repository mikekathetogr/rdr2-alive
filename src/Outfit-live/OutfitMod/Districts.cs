using System;
using System.Collections.Generic;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

internal static class Districts
{
	public static readonly List<DistrictDef> All;

	private static readonly Dictionary<uint, DistrictDef> _byHash;

	private static readonly Dictionary<string, DistrictDef> _byKey;

	static Districts()
	{
		All = new List<DistrictDef>();
		_byHash = new Dictionary<uint, DistrictDef>();
		_byKey = new Dictionary<string, DistrictDef>(StringComparer.OrdinalIgnoreCase);
		Add("heartlands", "The Heartlands", "Valentine", "odriscoll", 400f, 350f, 90f, -324.63f, 803.98f, 117.88f);
		Add("scarlett_meadows", "Scarlett Meadows", "Rhodes", "lemoyneraiders", 1250f, -1300f, 60f, 1328.17f, -1293.22f, 77.02f);
		Add("bayou_nwa", "Bayou Nwa", "Saint Denis", "bronte", 2400f, -1000f, 45f, 2824.86f, -1319.7f, 46.75f);
		Add("roanoke", "Roanoke Ridge", "Annesburg", "murfree", 2600f, 1100f, 100f, 2932.45f, 1302.07f, 44.48f);
		Add("big_valley", "Big Valley", "Strawberry", "odriscoll", -1700f, 450f, 150f, -1789.69f, -387.86f, 160.33f);
		Add("great_plains", "Great Plains", "Blackwater", "odriscoll", -800f, -1450f, 50f, -785.28f, -1323.79f, 44.88f);
		Add("cholla_springs", "Cholla Springs", "Armadillo", "delobo", -3600f, -2600f, 0f, -3687.33f, -2622.47f, -13.43f);
		Add("gaptooth_ridge", "Gaptooth Ridge", "Tumbleweed", "delobo", -5400f, -2900f, 0f, -5485.73f, -2938.13f, -0.39f);
		Add("bluewater_marsh", "Bluewater Marsh", null, "lemoyneraiders", 2050f, -150f, 45f);
		Add("bluegill_marsh", "Bluegill Marsh", null, "nightfolk", 2100f, -650f, 42f);
		Add("cumberland", "Cumberland Forest", null, "odriscoll", 500f, 1350f, 150f);
		Add("grizzlies_east", "Grizzlies East", null, "odriscoll", 700f, 2150f, 300f);
		Add("grizzlies_west", "Grizzlies West", null, "odriscoll", -1300f, 2350f, 500f);
		Add("grizzlies", "The Grizzlies", null, "odriscoll", -1000f, 2000f, 400f);
		Add("tall_trees", "Tall Trees", null, "skinners", -2300f, -1450f, 100f);
		Add("hennigans_stead", "Hennigan's Stead", null, "laramie", -2600f, -2500f, 50f);
		Add("rio_bravo", "Rio Bravo", null, "delobo", -4800f, -3500f, 20f);
	}

	private static void Add(string key, string name, string town, string holder, float cx, float cy, float cz, float bx = 0f, float by = 0f, float bz = 0f)
	{
		DistrictDef d = new DistrictDef
		{
			Key = key,
			Name = name,
			Town = town,
			DefaultHolder = holder,
			Center = new Vector3(cx, cy, cz),
			ZoneHash = N.Hash2(key.ToUpperInvariant())
		};
		if (town != null)
		{
			d.Business = new Vector3(bx, by, bz);
			d.HasBusiness = true;
		}
		All.Add(d);
		_byHash[d.ZoneHash] = d;
		_byKey[key] = d;
	}

	public static DistrictDef ByZone(Vector3 p)
	{
		try
		{
			uint h = ZONE._GET_MAP_ZONE_AT_COORDS(p.X, p.Y, p.Z, 10);
			if (h != 0 && _byHash.TryGetValue(h, out var d))
			{
				return d;
			}
		}
		catch
		{
		}
		return null;
	}

	public static DistrictDef Get(string key)
	{
		if (key == null || !_byKey.TryGetValue(key, out var d))
		{
			return null;
		}
		return d;
	}

	public static DistrictDef At(Vector3 p)
	{
		try
		{
			uint h = ZONE._GET_MAP_ZONE_AT_COORDS(p.X, p.Y, p.Z, 10);
			if (h != 0 && _byHash.TryGetValue(h, out var d2))
			{
				return d2;
			}
		}
		catch
		{
		}
		DistrictDef best = null;
		float bd = float.MaxValue;
		foreach (DistrictDef d in All)
		{
			if (!(d.Key == "grizzlies"))
			{
				float dx = d.Center.X - p.X;
				float dy = d.Center.Y - p.Y;
				float dd = dx * dx + dy * dy;
				if (dd < bd)
				{
					bd = dd;
					best = d;
				}
			}
		}
		return best;
	}
}

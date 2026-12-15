using System;

namespace Heat.Core;

internal static class Pools
{
	public static readonly string[] Covers = new string[8] { "saloon patron", "lone rider", "townsfolk on the porch", "card player", "drifter at the livery", "man reading a paper", "farmhand buying supplies", "drunk by the bar" };

	public static readonly string[] Relations = new string[5] { "brother", "partner", "son", "cousin", "old riding partner" };

	public static readonly string[] First = new string[12]
	{
		"Cole", "Wyatt", "Jesse", "Eli", "Boone", "Clay", "Abel", "Hank", "Luke", "Rory",
		"Shay", "Conor"
	};

	public static readonly string[] Targets = new string[6] { "a pay wagon", "a supply cart", "a stash house", "a horse buyer", "a lieutenant's card game", "an ammunition drop" };

	public static readonly string[] Places = new string[7] { "Emerald Ranch", "Flatneck Station", "the Valentine stockyards", "Dewberry Creek", "Six Point Cabin road", "the Heartland oil fields", "Cumberland Forest" };

	public static readonly string[] Warnings = new string[4] { "A whisper at the bar", "An informant slips you a note", "A stable boy saw riders gathering", "A drunk brags too loudly" };

	public static readonly PlacePoint[] PlacePoints = new PlacePoint[7]
	{
		new PlacePoint("Emerald Ranch", 1432f, 318f, 89f, verified: true, "Outfit OutpostTable hrt_emerald_ranch"),
		new PlacePoint("Flatneck Station", -305f, -352f, 88f, verified: true, "Outfit OutpostTable hrt_flatneck (RedM list -333,-354)"),
		new PlacePoint("the Valentine stockyards", -225.97f, 642.59f, 113.21f, verified: true, "RedM list Valentine Auction Yard (station/sheriff/saloon match Outfit)"),
		new PlacePoint("Dewberry Creek", 807.8f, -360.3f, 0f, verified: true, "game mapzones.meta WATER_DEWBERRY_CREEK hull centre line (Z from ground at spawn)"),
		new PlacePoint("Six Point Cabin road", -43.4f, 1230.9f, 172.7f, verified: true, "Nemesis Camps.cs six_point_cabin"),
		new PlacePoint("the Heartland oil fields", 515f, 645f, 115f, verified: true, "Outfit OutpostTable hrt_oil_fields"),
		new PlacePoint("Cumberland Forest", 645.5f, 1298.7f, 197.1f, verified: true, "Outfit OutpostTable cml_lookout / Nemesis gang_odriscollboys_cml002")
	};

	public static PlacePoint PointOf(string place)
	{
		PlacePoint[] placePoints = PlacePoints;
		foreach (PlacePoint placePoint in placePoints)
		{
			if (placePoint.Verified && string.Equals(placePoint.Name, place, StringComparison.OrdinalIgnoreCase))
			{
				return placePoint;
			}
		}
		return null;
	}

	public static string PlaceIn(string text)
	{
		string text2 = "";
		if (string.IsNullOrEmpty(text))
		{
			return text2;
		}
		string[] places = Places;
		foreach (string text3 in places)
		{
			if (text.IndexOf(" at " + text3, StringComparison.OrdinalIgnoreCase) >= 0 && text3.Length > text2.Length)
			{
				text2 = text3;
			}
		}
		return text2;
	}

	public static string TargetIn(string text)
	{
		string text2 = "";
		if (string.IsNullOrEmpty(text))
		{
			return text2;
		}
		string[] targets = Targets;
		foreach (string text3 in targets)
		{
			if (text.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0 && text3.Length > text2.Length)
			{
				text2 = text3;
			}
		}
		return text2;
	}

	public static string TipLine(string gang, string target, string place, int deadline)
	{
		string text = (gang ?? "").ToLowerInvariant();
		string text2 = ((text == "laramie") ? "Laramie men" : ((!(text == "odriscoll")) ? GangName(gang) : "the O'Driscolls"));
		string text3 = target switch
		{
			"a pay wagon" => "send a pay wagon through", 
			"a supply cart" => "run a supply cart through", 
			"a stash house" => "keep a stash house at", 
			"a horse buyer" => "meet a horse buyer at", 
			"a lieutenant's card game" => "hold a lieutenant's card game at", 
			"an ammunition drop" => "have an ammunition drop at", 
			_ => "have " + target + " at", 
		};
		return "Messenger: " + text2 + " " + text3 + " " + place + " - hit it before day " + deadline + ".";
	}

	public static string GangName(string gang)
	{
		string text = (gang ?? "").ToLowerInvariant();
		if (!(text == "laramie"))
		{
			if (text == "odriscoll")
			{
				return "O'Driscolls";
			}
			if (!string.IsNullOrEmpty(gang))
			{
				return char.ToUpperInvariant(gang[0]) + gang.Substring(1);
			}
			return "?";
		}
		return "Laramie";
	}

	public static string Pick(string[] pool, ulong seed, string stream, int day, int salt)
	{
		return pool[HeatRng.Range(seed, stream, day, salt, 0, pool.Length - 1)];
	}
}

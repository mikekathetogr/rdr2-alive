using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Favors.Core;

internal static class NemesisRoster
{
	private struct CampDef
	{
		public string Id;

		public string Name;

		public float X;

		public float Y;

		public float Z;

		public CampDef(string id, float x, float y, float z, string name)
		{
			Id = id;
			X = x;
			Y = y;
			Z = z;
			Name = name;
		}
	}

	public static readonly Dictionary<string, string> Lore = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "odriscoll", "Colm O'Driscoll" },
		{ "lemoyneraiders", "Lindsey Wofford" },
		{ "army", "Col. Henry Favours" },
		{ "klan", "High Warden Jebediah Pruitt" },
		{ "wapiti", "Rains Fall" },
		{ "bronte", "Angelo Bronte" },
		{ "murfree", "Old Esau Murfree" },
		{ "skinners", "Elias Skinner" },
		{ "skinner", "Elias Skinner" },
		{ "laramie", "Wade Haskell" },
		{ "delobo", "Hector Sandoval" },
		{ "nightfolk", "Silas Thibodeaux" },
		{ "vdl", "Dutch van der Linde" }
	};

	private static readonly CampDef[] Camps = BuildCamps();

	private static readonly string[] First = new string[16]
	{
		"Silas", "Abner", "Jeb", "Cyrus", "Eli", "Wade", "Ezra", "Hollis", "Amos", "Virgil",
		"Otto", "Lem", "Rufus", "Clem", "Jasper", "Moses"
	};

	private static readonly string[] Last = new string[32]
	{
		"Crane", "Pruitt", "Dobbs", "Kettle", "Marsh", "Brannigan", "Tolliver", "Haskell", "Pike", "Grimes",
		"Sutter", "Vickers", "Lacey", "Rook", "Fenn", "Calloway", "Boone", "Hargrove", "Whitlock", "Dunbar",
		"Pell", "Yarrow", "Coates", "Blevins", "Sutcliffe", "Hanley", "Ridley", "Colfax", "Wynn", "Pardew",
		"Guthrie", "Ives"
	};

	public static int CampCount => Camps.Length;

	private static CampDef[] BuildCamps()
	{
		return new CampDef[100]
		{
			new CampDef("six_point_cabin", -43.4f, 1230.9f, 172.7f, "Six Point Cabin"),
			new CampDef("hanging_dog_ranch", -2197.1f, 700.3f, 121.5f, "Hanging Dog Ranch"),
			new CampDef("gang_odriscollboys_bgv001", -1118.4f, -220.2f, 91.2f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv002", -980.4f, -212.6f, 90.2f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv003", -2601.2f, -24.6f, 161.5f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv004", -1602.5f, -893f, 86.5f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv005", -2763.2f, 113.3f, 165.2f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv006", -1448.7f, 101.4f, 91.6f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv007", -1580.8f, 496.3f, 115.5f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv008", -1345.1f, 492.8f, 97.3f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv009", -1711.5f, 605.2f, 119.3f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_bgv010", -1622.6f, 822.5f, 153.1f, "the camp in Big Valley"),
			new CampDef("gang_odriscollboys_cml001", -2.8f, 949.6f, 211.4f, "the camp in Cumberland Forest"),
			new CampDef("gang_odriscollboys_cml002", 645.5f, 1298.7f, 197.1f, "the camp in Cumberland Forest"),
			new CampDef("gang_odriscollboys_cml003", 102.4f, 1406.9f, 168.4f, "the camp in Cumberland Forest"),
			new CampDef("gang_odriscollboys_cml004", 586.5f, 1431.2f, 185.7f, "the camp in Cumberland Forest"),
			new CampDef("gang_odriscollboys_cml005", 497.3f, 1498.1f, 173.9f, "the camp in Cumberland Forest"),
			new CampDef("gang_odriscollboys_hrt001", -647.6f, -391.5f, 80.3f, "the camp in the Heartlands"),
			new CampDef("gang_odoriscollboys_hrt002", 499.1f, -259.1f, 144.8f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt003", 649.7f, -111.8f, 150.6f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt004", 1059.1f, 34.3f, 87.3f, "the camp in the Heartlands"),
			new CampDef("gang_odoriscollboys_hrt005", -1172.4f, 94.5f, 45.1f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt006", -961f, 296.2f, 96.1f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt007", -645.9f, 277.5f, 91.5f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt008", -191.8f, 294.7f, 97.5f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt009", 182.8f, 344.3f, 121.4f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt010", -849.9f, 465.8f, 91f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt011", 439.7f, 830f, 147.1f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt012", 275.6f, 835.1f, 191.2f, "the camp in the Heartlands"),
			new CampDef("gang_odriscollboys_hrt013", 1000.1f, 991.4f, 152.3f, "the camp in the Heartlands"),
			new CampDef("gang_lemoyne_scm001", 1173.2f, -2180.8f, 55.8f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm002", 1426.4f, -2185f, 50f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm003", 1562.1f, -2048.9f, 49f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm004", 1705f, -2008.8f, 45.4f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm005", 1380.3f, -1696.1f, 68.3f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm006", 1622.1f, -1649.4f, 57.7f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm007", 1503f, -1470.5f, 73f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm008", 868.5f, -1330.5f, 56.3f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm009", 948f, -1318.5f, 59.8f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm010", 1083.4f, -1268.5f, 69.2f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm011", 701.8f, -1173.6f, 48.6f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm012", 856.7f, -1134.3f, 59f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm013", 683.4f, -992.4f, 54.1f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm014", 911.2f, -986.3f, 58.6f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm015", 708.5f, -885.4f, 49.9f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm016", 1334.9f, -594.7f, 76.2f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm017", 879.3f, -538.3f, 89.7f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm018", 961.2f, -572.9f, 90.9f, "the camp in Scarlett Meadows"),
			new CampDef("gang_lemoyne_scm019", 1012.5f, -392.5f, 92.1f, "the camp in Scarlett Meadows"),
			new CampDef("gang_skinner_tal001", -2014.5f, -1828.5f, 114f, "the camp in Tall Trees"),
			new CampDef("gang_skinner_tal002", -2136.9f, -1783.6f, 139.3f, "the camp in Tall Trees"),
			new CampDef("gang_skinner_tal003", -2667.6f, -1462.4f, 146.2f, "the camp in Tall Trees"),
			new CampDef("gang_skinner_tal004", -2429.4f, -1329.6f, 151.9f, "the camp in Tall Trees"),
			new CampDef("gang_skinner_tal005", -2109.8f, -1275f, 123.7f, "the camp in Tall Trees"),
			new CampDef("gang_skinner_tal006", -2033.1f, -1278.6f, 115.2f, "the camp in Tall Trees"),
			new CampDef("murfree_beaver_hollow", 2351.4f, 1358.2f, 106.9f, "Beaver Hollow"),
			new CampDef("murfree_ransack07", 2357.8f, 836.1f, 79.6f, "the camp in Roanoke Ridge"),
			new CampDef("murfree_ransack11", 2299.3f, 1050.8f, 116.6f, "the camp in Roanoke Ridge"),
			new CampDef("murfree_ransack12", 2517.6f, 1746.4f, 88.3f, "the camp in Roanoke Ridge"),
			new CampDef("murfree_ransack13", 2792.8f, 2008.3f, 165.3f, "the camp in Roanoke Ridge"),
			new CampDef("murfree_ransack01", 2119.9f, -139.3f, 50.3f, "the camp in Bluewater Marsh"),
			new CampDef("murfree_mossy_flats", 2453.5f, 290.5f, 70.4f, "the camp in Roanoke Ridge"),
			new CampDef("murfree_rocky_seven", 2996.8f, 2197.3f, 166.1f, "the camp in Roanoke Ridge"),
			new CampDef("bronte_mansion", 2338.6f, -1204.4f, 44f, "the Bronte Mansion"),
			new CampDef("bronte_warehouses", 2574.1f, -1405.9f, 45f, "the camp in Saint Denis"),
			new CampDef("placed_bronte_c43b22", 2367.1f, -1435.6f, 45.5f, "the camp in Saint Denis"),
			new CampDef("bronte_slums", 2840f, -1229.3f, 47.6f, "the camp in Saint Denis"),
			new CampDef("bronte_lakay", 2264.4f, -764.2f, 43.1f, "Lakay"),
			new CampDef("bronte_boathouse", 2020.9f, -775.8f, 42.7f, "the camp in Bayou Nwa"),
			new CampDef("bronte_copperhead", 2040.7f, -1639.4f, 41.3f, "the camp in Bayou Nwa"),
			new CampDef("laramie_manteca", -1657f, -2760f, 71f, "Manteca Falls"),
			new CampDef("laramie_hen_shack", -1810.8f, -2393.1f, 41.5f, "the camp in Hennigan's Stead"),
			new CampDef("laramie_hen_cabin", -1412.4f, -2671.5f, 43.4f, "the camp in Hennigan's Stead"),
			new CampDef("laramie_quakers", -1199.9f, -1938.9f, 42.6f, "the camp in the Great Plains"),
			new CampDef("delobo_gaptooth", -5990f, -3261f, -21f, "Gaptooth Breach"),
			new CampDef("delobo_gap_shack", -5850.3f, -3743.9f, -25.9f, "the camp in Gaptooth Ridge"),
			new CampDef("delobo_ben_shack", -5204.8f, -3490.9f, -23.4f, "the camp in Gaptooth Ridge"),
			new CampDef("delobo_rio_camp", -5248.1f, -3851.5f, -2.1f, "the camp in Rio Bravo"),
			new CampDef("delobo_cho_shack", -3400.6f, -3305.4f, -6.2f, "the camp in Cholla Springs"),
			new CampDef("delobo_cho_shack2", -3552.2f, -3009.9f, 10.1f, "the camp in Cholla Springs"),
			new CampDef("delobo_cho_rocks", -3956.8f, -2124.6f, -5.8f, "the camp in Cholla Springs"),
			new CampDef("nightfolk_shack", 1707.4f, -1005.4f, 40.2f, "the camp in Bayou Nwa"),
			new CampDef("nightfolk_shady", 1870f, -1853f, 43f, "the camp in Bayou Nwa"),
			new CampDef("placed_delobo_1d0d56", -4350.9f, -2950.6f, -14.5f, "the camp in Cholla Springs"),
			new CampDef("placed_delobo_03907f", -3835.7f, -3150.5f, -12.4f, "the camp in Cholla Springs"),
			new CampDef("placed_delobo_80f73c", -5600.3f, -3306.9f, -21.5f, "the camp in Gaptooth Ridge"),
			new CampDef("placed_laramie_a7c059", -1949.7f, -2993.8f, -4.4f, "the camp in Hennigan's Stead"),
			new CampDef("placed_skinners_4fa891", -1545f, -1958.1f, 47.7f, "the camp in Tall Trees"),
			new CampDef("placed_skinners_7ac923", -2236f, -1291.2f, 134.9f, "the camp in Tall Trees"),
			new CampDef("placed_murfree_db3b49", 2476.3f, 1756.8f, 87.5f, "the camp in Roanoke Ridge"),
			new CampDef("placed_murfree_70f4d7", 3244.3f, 1488.8f, 51.7f, "the camp in Roanoke Ridge"),
			new CampDef("placed_lemoyneraiders_c2958d", 2172.3f, -399.5f, 42.4f, "the camp in Bluewater Marsh"),
			new CampDef("placed_lemoyneraiders_701490", 1053.3f, 1248.7f, 201.2f, "the camp in the Grizzlies"),
			new CampDef("wapiti_hunting_camp", 712.7f, 1882.3f, 239.1f, "the camp in Grizzlies East"),
			new CampDef("wapiti_lowland_camp", 794f, 1511f, 204f, "the camp in Grizzlies East"),
			new CampDef("wapiti_ridge", 992.4f, 1452.6f, 276f, "the camp in Grizzlies East"),
			new CampDef("wapiti_village", 440.8f, 2229.5f, 247.8f, "the Wapiti Reservation"),
			new CampDef("bronte_railyard", 2327.5f, -1502.4f, 46.2f, "the Bronte rail yard camp in Saint Denis"),
			new CampDef("lemoyneraiders_556783", 2356.25f, -1422.886f, 45.53f, "the Raiders' camp in Saint Denis"),
			new CampDef("bronte_docks", 2806.9f, -1417.9f, 43f, "the Bronte docks camp in Saint Denis")
		};
	}

	public static bool TryCamp(string campId, out RosterCamp camp)
	{
		camp = null;
		if (string.IsNullOrEmpty(campId))
		{
			return false;
		}
		CampDef[] camps = Camps;
		for (int i = 0; i < camps.Length; i++)
		{
			CampDef campDef = camps[i];
			if (string.Equals(campDef.Id, campId, StringComparison.OrdinalIgnoreCase))
			{
				camp = new RosterCamp
				{
					Id = campDef.Id,
					Name = campDef.Name,
					X = campDef.X,
					Y = campDef.Y,
					Z = campDef.Z
				};
				return true;
			}
		}
		return false;
	}

	public static string GangKey(string gang)
	{
		string text = (gang ?? "").Trim().ToLowerInvariant();
		if (text == "skinner")
		{
			return "skinners";
		}
		return text;
	}

	public static bool SameGang(string a, string b)
	{
		return GangKey(a) == GangKey(b);
	}

	public static string Surname(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return "";
		}
		string text = name.Trim();
		int num = text.LastIndexOf(' ');
		if (num >= 0)
		{
			return text.Substring(num + 1);
		}
		return text;
	}

	public static HashSet<string> RivalSurnames(RosterSnap snap, string gang)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string text = GangKey(gang);
		if (Lore.TryGetValue(text, out var value) || Lore.TryGetValue(gang ?? "", out value))
		{
			string text2 = Surname(value);
			if (text2.Length > 0)
			{
				hashSet.Add(text2);
			}
		}
		if (snap != null)
		{
			foreach (RosterMan person in snap.People)
			{
				if (SameGang(person.Gang, text))
				{
					string text3 = Surname(person.Name);
					if (text3.Length > 0)
					{
						hashSet.Add(text3);
					}
				}
			}
		}
		return hashSet;
	}

	public static RosterSnap Read(string worldJson, string nemesesJson)
	{
		RosterSnap rosterSnap = new RosterSnap();
		string text = "";
		Dictionary<string, object> dictionary = null;
		Dictionary<string, object> dictionary2 = null;
		try
		{
			string text2 = TopObject(worldJson, "Leaders");
			if (text2 != null)
			{
				dictionary = MiniJson.Parse(text2) as Dictionary<string, object>;
			}
		}
		catch (Exception ex)
		{
			text = text + "world Leaders: " + ex.Message + "; ";
		}
		try
		{
			string text3 = TopObject(worldJson, "Destroyed");
			if (text3 != null)
			{
				dictionary2 = MiniJson.Parse(text3) as Dictionary<string, object>;
			}
		}
		catch
		{
		}
		List<RosterMan> list;
		try
		{
			list = ParseNemeses(nemesesJson, out var why);
			if (!string.IsNullOrEmpty(why))
			{
				text += why;
			}
		}
		catch (Exception ex2)
		{
			list = new List<RosterMan>();
			text = text + "nemeses: " + ex2.Message + "; ";
		}
		if (list.Count == 0 && dictionary == null)
		{
			rosterSnap.Why = (text + "nothing readable").Trim();
			return rosterSnap;
		}
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> dictionary4 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (RosterMan item in list)
		{
			if (!string.IsNullOrEmpty(item.Gang))
			{
				hashSet.Add(GangKey(item.Gang));
			}
		}
		foreach (string key2 in Lore.Keys)
		{
			hashSet.Add(GangKey(key2));
		}
		if (dictionary != null)
		{
			foreach (string key3 in dictionary.Keys)
			{
				hashSet.Add(GangKey(key3));
			}
		}
		Dictionary<string, RosterMan> dictionary5 = new Dictionary<string, RosterMan>(StringComparer.Ordinal);
		foreach (RosterMan item2 in list)
		{
			if (!string.IsNullOrEmpty(item2.Id) && !dictionary5.ContainsKey(item2.Id))
			{
				dictionary5[item2.Id] = item2;
			}
		}
		foreach (string item3 in hashSet)
		{
			Lore.TryGetValue(item3, out var value);
			object value2;
			Dictionary<string, object> dictionary6 = ((dictionary != null && dictionary.TryGetValue(item3, out value2)) ? (value2 as Dictionary<string, object>) : null);
			string obj2 = ((dictionary6 != null) ? Str(dictionary6, "Fallen") : null);
			string text4 = ((dictionary6 != null) ? Str(dictionary6, "Successor") : null);
			bool flag = dictionary2 != null && (dictionary2.ContainsKey(item3) || dictionary2.ContainsKey((item3 == "skinners") ? "skinner" : item3));
			string text5 = null;
			string text6 = null;
			RosterMan value3;
			if (obj2 == null)
			{
				text5 = value;
			}
			else if (text4 != null && dictionary5.TryGetValue(text4, out value3) && Alive(value3))
			{
				text5 = value3.Name;
				text6 = value3.Id;
			}
			if (flag)
			{
				text5 = null;
				text6 = null;
			}
			if (text5 != null)
			{
				dictionary3[item3] = text5;
			}
			if (text6 != null)
			{
				dictionary4[item3] = text6;
			}
		}
		foreach (RosterMan item4 in list)
		{
			string key = GangKey(item4.Gang);
			string value4;
			string value5;
			bool flag2 = (!string.IsNullOrEmpty(item4.Id) && dictionary4.TryGetValue(key, out value4) && value4 == item4.Id) || (!string.IsNullOrEmpty(item4.Name) && dictionary3.TryGetValue(key, out value5) && string.Equals(value5, item4.Name, StringComparison.OrdinalIgnoreCase));
			item4.Role = (flag2 ? "boss" : "soldier");
		}
		foreach (string item5 in hashSet)
		{
			List<RosterMan> list2 = new List<RosterMan>();
			foreach (RosterMan item6 in list)
			{
				if (SameGang(item6.Gang, item5) && Alive(item6) && item6.Role != "boss" && !(item6.Id ?? "").StartsWith("lore_leader_", StringComparison.Ordinal))
				{
					list2.Add(item6);
				}
			}
			list2.Sort(delegate(RosterMan a, RosterMan b)
			{
				int num2 = b.Rank.CompareTo(a.Rank);
				return (num2 == 0) ? string.CompareOrdinal(a.Id ?? "", b.Id ?? "") : num2;
			});
			int num = Math.Min(3, list2.Count);
			for (int i = 0; i < num; i++)
			{
				list2[i].Role = "lieutenant";
			}
		}
		rosterSnap.People.AddRange(list);
		rosterSnap.Loaded = true;
		rosterSnap.Why = text.Trim();
		return rosterSnap;
	}

	public static bool Alive(RosterMan r)
	{
		if (r != null)
		{
			return string.Equals(r.Status, "Alive", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static RosterMan PickTarget(RosterSnap snap, string gang, string defId, int roll, out string why)
	{
		why = "";
		if (snap == null || !snap.Loaded)
		{
			why = "no Nemesis roster loaded";
			return null;
		}
		string text = GangKey(gang);
		List<RosterMan> list = new List<RosterMan>();
		List<RosterMan> list2 = new List<RosterMan>();
		foreach (RosterMan person in snap.People)
		{
			if (SameGang(person.Gang, text) && Alive(person) && !(person.Role == "boss") && !(person.Id ?? "").StartsWith("lore_leader_", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(person.Name))
			{
				if (person.Role == "lieutenant")
				{
					list.Add(person);
				}
				else
				{
					list2.Add(person);
				}
			}
		}
		FavorDef favorDef = Catalog.Find(defId);
		bool flag = defId == "debt" || defId == "witness" || (favorDef != null && favorDef.IsNew && favorDef.MarkLieutenant);
		List<RosterMan> list3;
		if (flag && list.Count > 0)
		{
			list3 = list;
		}
		else if (!flag && list2.Count > 0)
		{
			list3 = list2;
		}
		else if (list.Count > 0)
		{
			list3 = list;
		}
		else
		{
			if (list2.Count <= 0)
			{
				why = "no living lieutenant or soldier for " + text;
				return null;
			}
			list3 = list2;
		}
		RosterMan rosterMan = list3[Math.Abs(roll) % list3.Count];
		string text2 = (flag ? "lieutenant" : "soldier");
		if (rosterMan.Role != text2)
		{
			why = "no living " + text2 + " for " + text + ", used " + rosterMan.Role + " " + rosterMan.Name;
		}
		else
		{
			why = "roster " + rosterMan.Name + ", " + rosterMan.Role + (string.IsNullOrEmpty(rosterMan.CampId) ? "" : (", camp " + rosterMan.CampId));
		}
		return rosterMan;
	}

	public static string TownsmanName(int roll, int salt, HashSet<string> blocked, string avoidFull, out string why)
	{
		why = "";
		int num = Math.Abs(roll * 31 + salt * 7) % First.Length;
		int num2 = Math.Abs(roll * 17 + salt * 13 + 5) % Last.Length;
		for (int i = 0; i < Last.Length; i++)
		{
			string text = Last[(num2 + i) % Last.Length];
			if (blocked != null && blocked.Contains(text))
			{
				continue;
			}
			string text2 = First[num] + " " + text;
			if (string.IsNullOrEmpty(avoidFull) || !string.Equals(text2, avoidFull, StringComparison.OrdinalIgnoreCase))
			{
				if (i > 0)
				{
					why = "townsman " + text2 + " (avoided rival surnames)";
				}
				else
				{
					why = "townsman " + text2;
				}
				return text2;
			}
		}
		why = "every pool surname was a rival surname";
		return First[num] + " " + Last[num2];
	}

	public static string TopObject(string json, string key)
	{
		if (string.IsNullOrEmpty(json))
		{
			return null;
		}
		int num = json.IndexOf("\"" + key + "\":", StringComparison.Ordinal);
		if (num < 0)
		{
			return null;
		}
		int num2 = json.IndexOf('{', num);
		if (num2 < 0)
		{
			return null;
		}
		int num3 = 0;
		bool flag = false;
		for (int i = num2; i < json.Length; i++)
		{
			char c = json[i];
			if (flag)
			{
				switch (c)
				{
				case '\\':
					i++;
					break;
				case '"':
					flag = false;
					break;
				}
				continue;
			}
			switch (c)
			{
			case '"':
				flag = true;
				break;
			case '{':
				num3++;
				break;
			case '}':
				num3--;
				if (num3 == 0)
				{
					return json.Substring(num2, i - num2 + 1);
				}
				break;
			}
		}
		return null;
	}

	public static List<RosterMan> ParseNemeses(string json, out string why)
	{
		why = "";
		List<RosterMan> list = new List<RosterMan>();
		if (string.IsNullOrEmpty(json))
		{
			why = "empty nemeses";
			return list;
		}
		int i;
		for (i = 0; i < json.Length && char.IsWhiteSpace(json[i]); i++)
		{
		}
		if (i >= json.Length || json[i] != '[')
		{
			why = "nemeses is not an array";
			return list;
		}
		i++;
		while (i < json.Length)
		{
			for (; i < json.Length && (char.IsWhiteSpace(json[i]) || json[i] == ','); i++)
			{
			}
			if (i >= json.Length || json[i] == ']')
			{
				break;
			}
			if (json[i] != '{')
			{
				i++;
				continue;
			}
			int from = i;
			int num = 0;
			bool flag = false;
			for (; i < json.Length; i++)
			{
				char c = json[i];
				if (flag)
				{
					switch (c)
					{
					case '\\':
						i++;
						break;
					case '"':
						flag = false;
						break;
					}
					continue;
				}
				switch (c)
				{
				case '"':
					flag = true;
					continue;
				case '{':
					num++;
					continue;
				case '}':
					break;
				default:
					continue;
				}
				num--;
				if (num == 0)
				{
					i++;
					break;
				}
			}
			RosterMan rosterMan = Fields(json, from, i);
			if (rosterMan != null && !string.IsNullOrEmpty(rosterMan.Name))
			{
				list.Add(rosterMan);
			}
		}
		return list;
	}

	private static RosterMan Fields(string json, int from, int to)
	{
		RosterMan rosterMan = new RosterMan
		{
			Status = "",
			CampId = "",
			Gang = "",
			Id = "",
			Name = ""
		};
		bool flag = false;
		int num = from;
		while (num < to)
		{
			int num2 = json.IndexOf('"', num);
			if (num2 < 0 || num2 >= to)
			{
				break;
			}
			int i;
			for (i = num2 + 1; i < to && json[i] != '"'; i++)
			{
				if (json[i] == '\\')
				{
					i++;
				}
			}
			if (i >= to)
			{
				break;
			}
			string text = json.Substring(num2 + 1, i - num2 - 1);
			int j;
			for (j = i + 1; j < to && (char.IsWhiteSpace(json[j]) || json[j] == ':'); j++)
			{
			}
			if (j >= to)
			{
				break;
			}
			switch (text)
			{
			case "Id":
			case "Name":
			case "Gang":
			case "Status":
			case "CampId":
			{
				if (json[j] != '"')
				{
					break;
				}
				int num3 = j + 1;
				StringBuilder stringBuilder = new StringBuilder();
				while (num3 < to)
				{
					char c = json[num3];
					if (c == '\\' && num3 + 1 < to)
					{
						stringBuilder.Append(json[num3 + 1]);
						num3 += 2;
						continue;
					}
					if (c == '"')
					{
						break;
					}
					stringBuilder.Append(c);
					num3++;
				}
				string text2 = stringBuilder.ToString();
				switch (text)
				{
				case "Id":
					rosterMan.Id = text2;
					break;
				case "Name":
					rosterMan.Name = text2;
					break;
				case "Gang":
					rosterMan.Gang = text2;
					break;
				case "Status":
					rosterMan.Status = text2;
					flag = true;
					break;
				default:
					rosterMan.CampId = text2;
					break;
				}
				num = num3 + 1;
				continue;
			}
			case "Rank":
			{
				int k;
				for (k = j; k < to && (json[k] == '-' || json[k] == '+' || char.IsDigit(json[k]) || json[k] == '.'); k++)
				{
				}
				if (double.TryParse(json.Substring(j, k - j).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					rosterMan.Rank = (int)Math.Round(result);
				}
				num = k;
				continue;
			}
			case "IsAlive":
				if (!flag)
				{
					if (j + 4 <= to && string.Compare(json, j, "true", 0, 4, StringComparison.OrdinalIgnoreCase) == 0)
					{
						rosterMan.Status = "Alive";
					}
					else if (j + 5 <= to && string.Compare(json, j, "false", 0, 5, StringComparison.OrdinalIgnoreCase) == 0)
					{
						rosterMan.Status = "Dead";
					}
				}
				break;
			}
			num = SkipValue(json, j, to);
		}
		return rosterMan;
	}

	private static int SkipValue(string json, int c, int to)
	{
		while (c < to && char.IsWhiteSpace(json[c]))
		{
			c++;
		}
		if (c >= to)
		{
			return to;
		}
		char c2 = json[c];
		switch (c2)
		{
		case '"':
			c++;
			while (c < to)
			{
				if (json[c] == '\\')
				{
					c += 2;
					continue;
				}
				if (json[c] == '"')
				{
					return c + 1;
				}
				c++;
			}
			return to;
		case '[':
		case '{':
		{
			char c3 = c2;
			char c4 = ((c2 == '{') ? '}' : ']');
			int num = 0;
			bool flag = false;
			while (c < to)
			{
				char c5 = json[c];
				if (flag)
				{
					switch (c5)
					{
					case '\\':
						c++;
						break;
					case '"':
						flag = false;
						break;
					}
				}
				else if (c5 == '"')
				{
					flag = true;
				}
				else if (c5 == c3)
				{
					num++;
				}
				else if (c5 == c4)
				{
					num--;
					if (num == 0)
					{
						return c + 1;
					}
				}
				c++;
			}
			return to;
		}
		}
		while (c < to && json[c] != ',' && json[c] != '}' && json[c] != ']')
		{
			c++;
		}
		return c;
	}

	private static string Str(Dictionary<string, object> d, string k)
	{
		if (d == null || !d.TryGetValue(k, out var value))
		{
			return null;
		}
		return value as string;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace TestBench;

internal sealed class Config
{
	public bool Enabled = true;

	public bool FullMenu;

	public string MenuKey = "Ctrl+Shift+Oemcomma";

	public int AutoReleaseMin = 10;

	public Core.Combo Combo;

	public string KeyNote;

	public static int ParseKey(string name)
	{
		if (Enum.TryParse<Keys>(name, ignoreCase: true, out var result))
		{
			return (int)(result & Keys.KeyCode);
		}
		switch (name.ToLowerInvariant())
		{
		case "comma":
		case ",":
			return 188;
		case "period":
		case ".":
			return 190;
		case "slash":
		case "/":
			return 191;
		default:
			return 0;
		}
	}

	public static Config Load(string path)
	{
		Config config = new Config();
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string text = "";
		try
		{
			if (File.Exists(path))
			{
				string[] array = File.ReadAllLines(path);
				for (int i = 0; i < array.Length; i++)
				{
					string text2 = array[i];
					int num = text2.IndexOf(';');
					if (num >= 0)
					{
						text2 = text2.Substring(0, num);
					}
					string text3 = text2.Trim();
					if (text3.StartsWith("[") && text3.EndsWith("]"))
					{
						text = text3.Substring(1, text3.Length - 2).Trim();
						continue;
					}
					int num2 = text2.IndexOf('=');
					if (num2 > 0)
					{
						string text4 = text2.Substring(0, num2).Trim();
						string value = text2.Substring(num2 + 1).Trim();
						if (text.Equals("AnimPlayer", StringComparison.OrdinalIgnoreCase))
						{
							dictionary["AnimPlayer." + text4] = value;
						}
						else if (text.Equals("Despawn", StringComparison.OrdinalIgnoreCase) || text.Equals("GridMenu", StringComparison.OrdinalIgnoreCase))
						{
							dictionary[text + "." + text4] = value;
						}
						else
						{
							dictionary[text4] = value;
						}
					}
				}
			}
		}
		catch
		{
		}
		if (dictionary.TryGetValue("Enabled", out var value2) && bool.TryParse(value2, out var result))
		{
			config.Enabled = result;
		}
		if (dictionary.TryGetValue("FullMenu", out var value3) && bool.TryParse(value3, out var result2))
		{
			config.FullMenu = result2;
		}
		if (dictionary.TryGetValue("AutoReleaseMin", out var value4) && int.TryParse(value4, out var result3))
		{
			config.AutoReleaseMin = Math.Max(1, Math.Min(120, result3));
		}
		if (dictionary.TryGetValue("MenuKey", out var value5) && !string.IsNullOrWhiteSpace(value5))
		{
			config.MenuKey = value5;
		}
		if (dictionary.TryGetValue("SpawnSpread", out var value6) && bool.TryParse(value6, out var result4))
		{
			SpreadCore.Enabled = result4;
		}
		if (dictionary.TryGetValue("DistinctRiderNames", out var value7) && bool.TryParse(value7, out var result5))
		{
			RiderNames.Enabled = result5;
		}
		if (dictionary.TryGetValue("HogHoldFire", out var value8) && bool.TryParse(value8, out var result6))
		{
			HogHold.Enabled = result6;
		}
		if (dictionary.TryGetValue("SurrenderGroupCheck", out var value9) && bool.TryParse(value9, out var result7))
		{
			SurrenderGrp.Enabled = result7;
		}
		if (dictionary.TryGetValue("RowCleanup", out var value10) && bool.TryParse(value10, out var result8))
		{
			RowCleanupCore.Enabled = result8;
		}
		if (dictionary.TryGetValue("RangeRows", out var value11) && bool.TryParse(value11, out var result9))
		{
			RangeTestCore.Enabled = result9;
		}
		if (dictionary.TryGetValue("SquadAnyCount", out var value12) && bool.TryParse(value12, out var result10))
		{
			SquadCore.AnyCount = result10;
		}
		if (dictionary.TryGetValue("SquadRiders", out var value13) && bool.TryParse(value13, out var result11))
		{
			SquadCore.Enabled = result11;
		}
		if (dictionary.TryGetValue("SetupOptions", out var value14) && bool.TryParse(value14, out var result12))
		{
			SetupCore.Enabled = result12;
		}
		if (dictionary.TryGetValue("MissionFlipLog", out var value15) && bool.TryParse(value15, out var result13))
		{
			MissionFlip.Enabled = result13;
		}
		if (dictionary.TryGetValue("RoeRow", out var value16) && bool.TryParse(value16, out var result14))
		{
			RoeCore.Enabled = result14;
		}
		if (dictionary.TryGetValue("SpawnWithHorse", out var value17) && bool.TryParse(value17, out var result15))
		{
			SquadHorseCore.Enabled = result15;
		}
		if (dictionary.TryGetValue("RoeNames", out var value18) && bool.TryParse(value18, out var result16))
		{
			RoeRowsCore.NewNames = result16;
		}
		if (dictionary.TryGetValue("RoeRows", out var value19) && bool.TryParse(value19, out var result17))
		{
			RoeRowsCore.Enabled = result17;
		}
		if (dictionary.TryGetValue("GritBench", out var value20) && bool.TryParse(value20, out var result18))
		{
			GritBenchCore.Enabled = result18;
		}
		if (dictionary.TryGetValue("CombatGrit", out var value21) && bool.TryParse(value21, out var result19))
		{
			GritLogCore.Enabled = result19;
		}
		if (dictionary.TryGetValue("SceneDebounce", out var value22) && bool.TryParse(value22, out var result20))
		{
			SceneGuardCore.Enabled = result20;
		}
		if (dictionary.TryGetValue("SquadLeave", out var value23) && bool.TryParse(value23, out var result21))
		{
			SquadLeaveCore.Enabled = result21;
		}
		DespawnCore.LoadKv(dictionary);
		if (dictionary.TryGetValue("AnimPlayer.Enabled", out var value24) && bool.TryParse(value24, out var result22))
		{
			AnimPlayerCore.Enabled = result22;
		}
		if (dictionary.TryGetValue("AnimPlayer", out var value25) && bool.TryParse(value25, out var result23))
		{
			AnimPlayerCore.Enabled = result23;
		}
		if (dictionary.TryGetValue("AnimPlayer.SpawnDistM", out var value26) && float.TryParse(value26, NumberStyles.Float, CultureInfo.InvariantCulture, out var result24))
		{
			AnimPlayerCore.SpawnDistM = AnimPlayerCore.ClampDist(result24);
		}
		if (dictionary.TryGetValue("AnimPlayer.HoldLastFrame", out var value27) && bool.TryParse(value27, out var result25))
		{
			AnimPlayerCore.HoldLastFrame = result25;
		}
		if (dictionary.TryGetValue("PatchMenu", out var value28) && bool.TryParse(value28, out var result26))
		{
			PatchMenuCore.Enabled = result26;
		}
		if (dictionary.TryGetValue("Archive", out var value29) && bool.TryParse(value29, out var result27))
		{
			PatchMenuCore.ShowArchive = result27;
		}
		if (dictionary.TryGetValue("TonightRows", out var value30) && bool.TryParse(value30, out var result28))
		{
			PatchMenuCore.Tonight = result28;
		}
		if (dictionary.TryGetValue("Dec10Rows", out var value31) && bool.TryParse(value31, out var result29))
		{
			PatchMenuCore.Dec10 = result29;
		}
		if (dictionary.TryGetValue("CallTierRows", out var value32) && bool.TryParse(value32, out var result30))
		{
			PatchMenuCore.CallTierRows = result30;
		}
		HiddenCore.Apply(dictionary.TryGetValue("HiddenRows", out var value33) ? value33 : null);
		if (dictionary.TryGetValue("KillCompare", out var value34) && bool.TryParse(value34, out var result31))
		{
			KillCmpCore.Enabled = result31;
		}
		if (dictionary.TryGetValue("SurrenderSims", out var value35) && bool.TryParse(value35, out var result32))
		{
			SimCore.Enabled = result32;
		}
		if (dictionary.TryGetValue("SceneSetsRow9", out var value36) && bool.TryParse(value36, out var result33))
		{
			SimCore.SceneSetsRow9 = result33;
		}
		if (dictionary.TryGetValue("SurrenderLightHits", out var value37) && bool.TryParse(value37, out var result34))
		{
			SimCore.LightHits = result34;
		}
		if (dictionary.TryGetValue("PatchWoundSetup", out var value38) && bool.TryParse(value38, out var result35))
		{
			PatchCheckCore.WoundSetup = result35;
		}
		if (dictionary.TryGetValue("PatchNeedsInfo", out var value39) && bool.TryParse(value39, out var result36))
		{
			PatchCheckCore.NeedsInfo = result36;
		}
		if (dictionary.TryGetValue("PatchChecks", out var value40) && bool.TryParse(value40, out var result37))
		{
			PatchCheckCore.Enabled = result37;
		}
		if (dictionary.TryGetValue("GritTuneRow", out var value41) && bool.TryParse(value41, out var result38))
		{
			GritTuneTestCore.Enabled = result38;
		}
		if (dictionary.TryGetValue("CrewDropSims", out var value42) && bool.TryParse(value42, out var result39))
		{
			CrewDropTestCore.Enabled = result39;
		}
		if (dictionary.TryGetValue("TieAllSims", out var value43) && bool.TryParse(value43, out var result40))
		{
			TieAllCore.Enabled = result40;
		}
		if (dictionary.TryGetValue("DeleteLeftoverRiders", out var value44) && bool.TryParse(value44, out var result41))
		{
			SimCore.DeleteLeftoverRiders = result41;
		}
		if (dictionary.TryGetValue("SceneCleanup", out var value45) && bool.TryParse(value45, out var result42))
		{
			SimCore.SceneCleanup = result42;
		}
		if (dictionary.TryGetValue("EnemyGivesUpReport", out var value46) && bool.TryParse(value46, out var result43))
		{
			GiveUpCore.Enabled = result43;
		}
		if (dictionary.TryGetValue("CrewSideCheck", out var value47) && bool.TryParse(value47, out var result44))
		{
			CrewSideCore.Enabled = result44;
		}
		if (dictionary.TryGetValue("SurrenderSpawnFar", out var value48) && bool.TryParse(value48, out var result45))
		{
			SimCore.SpawnFar = result45;
		}
		if (dictionary.TryGetValue("SurrenderSpawnMinM", out var value49) && float.TryParse(value49, NumberStyles.Float, CultureInfo.InvariantCulture, out var result46))
		{
			SimCore.SpawnMinM = SimCore.ClampSpawnMin(result46);
		}
		if (dictionary.TryGetValue("HealSims", out var value50) && bool.TryParse(value50, out var result47))
		{
			HealCore.Enabled = result47;
		}
		if (dictionary.TryGetValue("LeadSims", out var value51) && bool.TryParse(value51, out var result48))
		{
			LeadCore.Enabled = result48;
		}
		if (dictionary.TryGetValue("CarrySims", out var value52) && bool.TryParse(value52, out var result49))
		{
			CarryCore.Enabled = result49;
		}
		if (dictionary.TryGetValue("CprSims", out var value53) && bool.TryParse(value53, out var result50))
		{
			CprCore.Enabled = result50;
		}
		if (dictionary.TryGetValue("HoldSims", out var value54) && bool.TryParse(value54, out var result51))
		{
			HoldCore.Enabled = result51;
		}
		if (dictionary.TryGetValue("ExchangeSims", out var value55) && bool.TryParse(value55, out var result52))
		{
			XchgCore.Enabled = result52;
		}
		if (dictionary.TryGetValue("SpawnRetry", out var value56) && bool.TryParse(value56, out var result53))
		{
			SpawnCore.Enabled = result53;
		}
		if (dictionary.TryGetValue("SpawnArmed", out var value57) && bool.TryParse(value57, out var result54))
		{
			SpawnCore.Armed = result54;
		}
		if (dictionary.TryGetValue("SpawnClearAmbient", out var value58) && bool.TryParse(value58, out var result55))
		{
			SpawnCore.ClearAmbient = result55;
		}
		if (dictionary.TryGetValue("SpawnTries", out var value59) && int.TryParse(value59, out var result56))
		{
			SpawnCore.Tries = Math.Max(1, Math.Min(20, result56));
		}
		if (dictionary.TryGetValue("SpawnGapMs", out var value60) && int.TryParse(value60, out var result57))
		{
			SpawnCore.GapMs = Math.Max(100, Math.Min(5000, result57));
		}
		if (dictionary.TryGetValue("SpawnCrowdPool", out var value61) && int.TryParse(value61, out var result58))
		{
			SpawnCore.CrowdPool = Math.Max(20, result58);
		}
		if (dictionary.TryGetValue("SpawnCrowdNear", out var value62) && int.TryParse(value62, out var result59))
		{
			SpawnCore.CrowdNear = Math.Max(10, result59);
		}
		if (dictionary.TryGetValue("SpawnClearCount", out var value63) && int.TryParse(value63, out var result60))
		{
			SpawnCore.ClearCount = Math.Max(0, Math.Min(10, result60));
		}
		if (dictionary.TryGetValue("SpawnClearMinDistM", out var value64) && float.TryParse(value64, NumberStyles.Float, CultureInfo.InvariantCulture, out var result61))
		{
			SpawnCore.ClearMinDistM = Math.Max(40f, result61);
		}
		config.Combo = Core.Parse(config.MenuKey, ParseKey);
		if (!Core.Allowed(config.Combo))
		{
			config.KeyNote = "MenuKey '" + config.MenuKey + "' is not allowed (taken by the game / another mod, or no modifier) - using Ctrl+Shift+Oemcomma";
			config.MenuKey = "Ctrl+Shift+Oemcomma";
			config.Combo = Core.Parse("Ctrl+Shift+Oemcomma", ParseKey);
		}
		return config;
	}
}

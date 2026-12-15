using System;
using System.IO;

namespace TestBench;

public static class SimCore
{
	public enum AnyMeans
	{
		Missing,
		Off,
		On
	}

	public static bool Enabled = true;

	public static bool SpawnFar = true;

	public static float SpawnMinM = 20f;

	public const float SpawnMinLo = 10f;

	public const float SpawnMinHi = 60f;

	public const float CrewDistM = 4f;

	public const float EnemyDistM = 9f;

	public const float ThreatDistM = 10f;

	public const float ThreatSideDeg = 40f;

	public const float Gap25M = 25f;

	public const float Gap50M = 50f;

	public const int WoundAfterMs = 5000;

	public const int Wound2AfterMs = 12000;

	public const int WatchMs = 45000;

	public const int WatchLongMs = 90000;

	public const string AnyMeansSection = "CrewHostages";

	public const string AnyMeansKey = "AnyMeans";

	public static bool SceneSetsRow9 = true;

	public static bool LightHits = true;

	public static bool DeleteLeftoverRiders = true;

	public static bool SceneCleanup = true;

	public const int LightWoundAfterMs = 8000;

	public const int HogWatchMs = 20000;

	public const string LightWoundSpec = "Bruise@LUpperArm";

	public const int PrioHostages = 0;

	public const int PrioTargets = 1;

	public const int PrioKillAll = 2;

	public const int PrioAnyMeans = 3;

	public static string OutfitIniPath;

	public static int GunmanConfirmMs = 1000;

	public static bool MayDeleteLeftoverRider(bool deleteOn, bool isRider, bool exists, bool dead, bool ragdoll, bool hogtied, bool bound)
	{
		if (deleteOn && isRider && exists && !dead && !ragdoll && !hogtied)
		{
			return !bound;
		}
		return false;
	}

	public static string DeletedRiderLog(int ped, string why)
	{
		return "[CLEAR] deleted leftover test rider ped=" + ped + " (" + why + "): he is no longer crew, so he is removed instead of left armed in the field";
	}

	public static string HogPassText()
	{
		return "[HOGTIE] PASS: after he went down, a crew man hogtied him.";
	}

	public static string HogFailText()
	{
		return "[HOGTIE] FAIL: he went down after giving up, and no crew man hogtied him.";
	}

	public static int WoundDelayMs()
	{
		if (!LightHits)
		{
			return 5000;
		}
		return 8000;
	}

	public static int MaxWounds()
	{
		if (!LightHits)
		{
			return 2;
		}
		return 1;
	}

	public static string WoundSpec(int n)
	{
		if (!LightHits)
		{
			if (n != 0)
			{
				return "Flesh@RThigh";
			}
			return "Flesh@LUpperArm";
		}
		return "Bruise@LUpperArm";
	}

	public static string WoundWhy()
	{
		if (!LightHits)
		{
			return "to let grit break after the shot, if he is still holding";
		}
		return "light hit only (so grit can break without a KO); [TestBench] SurrenderLightHits=false restores two Flesh wounds";
	}

	public static bool Known(string kind)
	{
		switch (kind)
		{
		default:
			return kind == "roe";
		case "tie":
		case "threat":
		case "tie25":
		case "tie50":
		case "threat50":
		case "anymeans":
		case "grit":
		case "hogonly":
			return true;
		}
	}

	public static bool SetsRow9(string kind)
	{
		return Known(kind);
	}

	public static int ClampPrio(int p)
	{
		if (p != 1 && p != 2 && p != 3)
		{
			return 0;
		}
		return p;
	}

	public static string PrioName(int p)
	{
		p = ClampPrio(p);
		return p switch
		{
			1 => "Enemies: prioritize targets", 
			2 => "Enemies: kill them all", 
			3 => "Enemies: take hostages by any means necessary", 
			_ => "Enemies: prioritize hostages", 
		};
	}

	public static string Row9DoLine()
	{
		if (!SceneSetsRow9)
		{
			return " F3 row 9 is left as you set it ([TestBench] SceneSetsRow9=false).";
		}
		return " This row sets F3 row 9 to Enemies: prioritize hostages for the test only, then puts your choice back; Outfit.ini is not edited.";
	}

	public static string Row9Toast(int was, bool set)
	{
		if (!set)
		{
			return "Could not set F3 row 9 to prioritize hostages. The scene still runs with whatever row 9 is now.";
		}
		return "F3 row 9 is " + PrioName(0) + " for this test (was " + PrioName(was) + "). Your choice is put back when the scene ends.";
	}

	public static bool NeedsThreat(string kind)
	{
		if (!(kind == "threat") && !(kind == "threat50"))
		{
			return kind == "anymeans";
		}
		return true;
	}

	public static int Jobs(string kind)
	{
		if (!NeedsThreat(kind))
		{
			return 2;
		}
		return 3;
	}

	public static bool IsLong(string kind)
	{
		if (!(kind == "tie25") && !(kind == "tie50"))
		{
			return kind == "threat50";
		}
		return true;
	}

	public static int WatchMsFor(string kind)
	{
		if (!(kind == "grit"))
		{
			if (!(kind == "hogonly"))
			{
				if (!IsLong(kind))
				{
					return 45000;
				}
				return 90000;
			}
			return 60000;
		}
		return 70000;
	}

	public static float ClampSpawnMin(float m)
	{
		if (m < 10f)
		{
			return 10f;
		}
		if (m > 60f)
		{
			return 60f;
		}
		return m;
	}

	public static bool UsesFarGap(string kind)
	{
		if (!(kind == "tie"))
		{
			return kind == "threat";
		}
		return true;
	}

	public static float GapM(string kind)
	{
		switch (kind)
		{
		case "tie25":
			return 25f;
		case "tie50":
		case "threat50":
			return 50f;
		default:
			if (UsesFarGap(kind) && SpawnFar)
			{
				return ClampSpawnMin(SpawnMinM);
			}
			return 5f;
		}
	}

	public static void Place(string role, out float dist, out float sideDeg)
	{
		Place("tie", role, out dist, out sideDeg);
	}

	public static void Place(string kind, string role, out float dist, out float sideDeg)
	{
		switch (role)
		{
		case "crew":
			dist = 4f;
			sideDeg = 0f;
			break;
		case "planted":
			dist = 4f + GapM(kind);
			sideDeg = 0f;
			break;
		case "gunright":
			dist = 10f;
			sideDeg = 40f;
			break;
		default:
			dist = 4f;
			sideDeg = 0f;
			break;
		}
	}

	public static bool MayWound(bool exists, bool dead, string woundsState, bool hogtied, bool carried, bool held, bool ragdoll)
	{
		if (exists && !dead && (string.IsNullOrEmpty(woundsState) || woundsState == "awake") && !hogtied && !carried && !held)
		{
			return !ragdoll;
		}
		return false;
	}

	public static AnyMeans ReadAnyMeans(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return AnyMeans.Missing;
		}
		string text2 = "";
		string[] array = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text3 = array[i];
			int num = text3.IndexOf(';');
			if (num >= 0)
			{
				text3 = text3.Substring(0, num);
			}
			text3 = text3.Trim();
			if (text3.Length == 0)
			{
				continue;
			}
			if (text3[0] == '[' && text3.IndexOf(']') > 1)
			{
				text2 = text3.Substring(1, text3.IndexOf(']') - 1).Trim();
				continue;
			}
			int num2 = text3.IndexOf('=');
			if (num2 > 0 && text2.Equals("CrewHostages", StringComparison.OrdinalIgnoreCase) && text3.Substring(0, num2).Trim().Equals("AnyMeans", StringComparison.OrdinalIgnoreCase))
			{
				string text4 = text3.Substring(num2 + 1).Trim();
				if (text4.Equals("false", StringComparison.OrdinalIgnoreCase) || text4 == "0" || text4.Equals("no", StringComparison.OrdinalIgnoreCase) || text4.Equals("off", StringComparison.OrdinalIgnoreCase))
				{
					return AnyMeans.Off;
				}
				return AnyMeans.On;
			}
		}
		return AnyMeans.Missing;
	}

	public static AnyMeans LiveAnyMeans()
	{
		try
		{
			if (string.IsNullOrEmpty(OutfitIniPath) || !File.Exists(OutfitIniPath))
			{
				return AnyMeans.Missing;
			}
			return ReadAnyMeans(File.ReadAllText(OutfitIniPath));
		}
		catch
		{
			return AnyMeans.Missing;
		}
	}

	public static string AnyMeansLabel(AnyMeans s)
	{
		if (s != 0)
		{
			return "Take hostages by any means necessary";
		}
		return "Any means necessary (order not installed)";
	}

	public static string AnyMeansDo(AnyMeans s)
	{
		return s switch
		{
			AnyMeans.Missing => "Press Enter twice. The 'any means necessary' order is not in Outfit yet. This row will run the scene once Outfit.ini has [CrewHostages] AnyMeans (no TestBench rebuild needed).", 
			AnyMeans.Off => "Press Enter twice. The order is off (Outfit.ini [CrewHostages] AnyMeans=false). Turn it on and run this row again.", 
			_ => "Press Enter twice (open country or a quiet street). F3: take hostages by any means necessary. A crew man, one enemy in front, and a second enemy to the right spawn. Your test rider and both enemies spawn with a Cattleman in hand (ammo included). Stand back and watch." + Row9DoLine(), 
		};
	}

	public static string AnyMeansSee(AnyMeans s)
	{
		return s switch
		{
			AnyMeans.Missing => "You should see: 'order not installed'. No men spawn. Once the order exists, the same row runs the scene with no TestBench rebuild.", 
			AnyMeans.Off => "You should see: the order is off. No men spawn until AnyMeans is true.", 
			_ => "Your man ignores the second enemy and goes straight to hogtie the man he is holding up. Hold-fire stays on the surrenderer. TestBench.log [SIM] / Outfit.log CREWHOSTAGE / Hostage.log [CREWHOSTAGE].", 
		};
	}

	public static string AnyMeansBlocked(AnyMeans s)
	{
		return s switch
		{
			AnyMeans.Missing => "The 'any means necessary' order is not installed yet. This row will run the scene once Outfit.ini has [CrewHostages] AnyMeans (no TestBench rebuild needed).", 
			AnyMeans.Off => "The 'any means necessary' order is off (Outfit.ini [CrewHostages] AnyMeans=false). Turn it on and run this row again.", 
			_ => null, 
		};
	}

	public static bool WantsRealTie(string kind)
	{
		switch (kind)
		{
		default:
			return kind == "grit";
		case "tie":
		case "tie25":
		case "tie50":
		case "threat":
		case "threat50":
		case "anymeans":
			return true;
		}
	}

	public static bool ReallyTied(bool bound, bool hogtied)
	{
		return bound || hogtied;
	}

	public static bool PassOnHold(bool sceneCleanup, string kind, bool bound, bool hogtied, bool held)
	{
		if (sceneCleanup && WantsRealTie(kind))
		{
			return ReallyTied(bound, hogtied);
		}
		return held || hogtied;
	}

	public static bool MayClearLeftover(bool exists, bool dead, bool hogtied, bool bound, bool down, bool ragdoll)
	{
		if (!exists)
		{
			return true;
		}
		if (dead)
		{
			return false;
		}
		if (hogtied || bound)
		{
			return false;
		}
		if (down || ragdoll)
		{
			return false;
		}
		return true;
	}

	public static bool IsRiderRole(string role)
	{
		switch (role)
		{
		default:
			return role == "carrier2";
		case "crew":
		case "healer":
		case "hurtcrew":
		case "carrier":
			return true;
		}
	}

	public static bool IsPlantedRole(string role)
	{
		switch (role)
		{
		default:
			return role == "squad";
		case "planted":
		case "gunman":
		case "gunright":
			return true;
		}
	}

	public static string RealTiePassLog(int ped, int crew, bool bound, bool hogtied)
	{
		return "[HOGTIE] PASS ped=" + ped + " crew=" + crew + (hogtied ? " (hogtied)" : " (bound)");
	}

	public static string RealTieFailLog(int ped, int crew, int sec)
	{
		return "[HOGTIE] FAIL ped=" + ped + " crew=" + crew + " (no bind or hogtie in " + sec + " s)";
	}

	public static string WaitingHandsUp()
	{
		return "He has his hands up. Waiting for a real tie (Bound or hogtied).";
	}

	public static string GunmanGone()
	{
		return "The gunman is gone - he vanished after spawn. Leftover men may have crowded the field; try again in open country.";
	}

	public static string GunmanHere()
	{
		return "The gunman is still here.";
	}

	public static string StartNote(string kind)
	{
		return kind switch
		{
			"tie" => "shoot-and-tie", 
			"threat" => "surrender-with-second-enemy", 
			"tie25" => "surrender 25 m from your man", 
			"tie50" => "surrender 50 m from your man", 
			"threat50" => "50 m apart, with a second enemy to the right", 
			"anymeans" => "any means necessary", 
			"grit" => GritCore.StartNote(), 
			"hogonly" => HogtieCore.StartNote(), 
			_ => kind, 
		};
	}

	public static string WatchText(string kind)
	{
		switch (kind)
		{
		case "tie":
		case "tie25":
		case "tie50":
			if (!(kind == "tie"))
			{
				return "Watch: same as the close shoot-and-tie, but the surrenderer is " + ((kind == "tie25") ? "25" : "50") + " m from your man. He may run if he is no longer watched at that range.";
			}
			return "Watch: your man shoots, the enemy stays put (" + GapM("tie").ToString("0") + " m from your man), grit breaks, he puts his hands up, your man walks over and ties him.";
		case "threat":
		case "threat50":
			return "Watch: this run sets F3 row 9 to prioritize hostages (your choice is put back after). Your man must not walk over to tie him while the second enemy to the right is alive; he keeps his gun on the man who gave up. Hold-fire stays on." + ((kind == "threat50") ? " The surrenderer is 50 m from your man." : "");
		case "anymeans":
			return "Watch: your man ignores the second enemy and goes straight to hogtie the man he is holding up. Hold-fire stays on.";
		case "grit":
			return GritCore.WatchIntro();
		case "hogonly":
			return HogtieCore.WatchIntro();
		default:
			return "Watch the scene.";
		}
	}

	public static string TiedText(string kind)
	{
		switch (kind)
		{
		case "threat":
		case "threat50":
			return "The surrenderer was tied (in prioritize-targets mode he should have been left until the second enemy was down).";
		case "anymeans":
			return "He's tied - your man went straight to him (any means necessary: other enemies should have been ignored).";
		case "grit":
			return "He's tied - grit broke and the crew arrest path ran.";
		case "hogonly":
			return HogtieCore.PassText();
		default:
			return "He's tied - the crew arrest path ran.";
		}
	}

	public static string TimeoutText(string kind)
	{
		return WatchMsFor(kind) / 1000 + " s on and he has not been tied yet. Watch Hostage.log [CREWHOSTAGE] and Outfit.log CREWHOSTAGE for why. This run should have set F3 row 9 to prioritize hostages.";
	}
}

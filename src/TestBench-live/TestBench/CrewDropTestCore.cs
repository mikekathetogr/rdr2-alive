using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TestBench;

public static class CrewDropTestCore
{
	public sealed class Snap
	{
		public bool CrewDown;

		public bool EnemyDead;

		public bool WoundGiven;

		public bool CantStand;

		public bool Held;

		public bool EnemyGun;

		public bool GunAtWound;

		public bool CrewGun;

		public int SinceWoundMs;

		public int SinceStartMs;
	}

	public const string Step = "crewdrop";

	public const string RowId = "crewdrop";

	public const string WoundSpec = "Fracture@LThigh";

	public const int WatchMs = 60000;

	public const int MaxWaitUpMs = 8000;

	public const int LostGunGraceMs = 4000;

	public const float NearM = 12f;

	public static bool Enabled = true;

	public const string FarRowId = "crewdropfar";

	public const string FarArg = "far";

	public const float FarNearM = 30f;

	public const float FarCrewFwdM = 6f;

	public const float FarEnemyFwdM = 31f;

	public const float OldRangeM = 12f;

	public static bool IsFar(string arg)
	{
		return arg == "far";
	}

	public static string FarLabel()
	{
		return "Crew drop from ~25 m (30 m range)";
	}

	public static string FarDoText()
	{
		return "Press Enter twice. Open country, stay back and do NOT aim at him. An armed test rider and an armed enemy spawn about 25 m apart. This row sets F3 row 9 to take hostages for the test only and puts your choice back. As soon as the enemy stands in range, it gives him ONE thigh fracture (Wounds' own command), then never touches his body again. Needs Hostage 0.6.109 and Outfit.";
	}

	public static string FarSeeText()
	{
		return "The downed man drops his gun and stays down while your rider is still far off (Hostage.log '[CREWDROP] FORCE DROP ... (NN.N m)' with NN.N above 12), your rider stops shooting him, status says PASS. FAIL if he dies or keeps the gun for 60 s. Hostage.ini [CrewDrop] FarRange=false = the old 12 m (expect the drop only once your rider walks up close).";
	}

	public static bool FarProof(float loggedDistM)
	{
		return loggedDistM > 12f;
	}

	public static float LineDist(string line)
	{
		if (string.IsNullOrEmpty(line) || line.IndexOf("[CREWDROP] FORCE DROP", StringComparison.Ordinal) < 0)
		{
			return -1f;
		}
		Match match = Regex.Match(line, "(\\d+(?:\\.\\d+)?) m\\)");
		if (!match.Success)
		{
			return -1f;
		}
		return float.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
	}

	public static int Jobs()
	{
		return 2;
	}

	public static string Label()
	{
		return "Crew auto-drop on a downed armed man";
	}

	public static string StartNote()
	{
		return "crew auto-drop";
	}

	public static string DoText()
	{
		return "Press Enter twice. Open country or a quiet street, stay back and do NOT aim at him. An armed test rider and an armed enemy spawn close together. This row sets F3 row 9 to take hostages for the test only and puts your choice back. Once the enemy is standing, it gives him ONE thigh fracture (Wounds' own command) so he can't stand, then never touches his body again. Needs Hostage 0.6.105 and Outfit.";
	}

	public static string SeeText()
	{
		return "The downed man drops his gun and stays down ('He drops his gun and stays down.'), your rider stops shooting him, and the status line says PASS. Hostage.log has '[CREWDROP] FORCE DROP ped=... by crew ped=...'. FAIL if he dies or keeps the gun for 60 s. Hostage.ini [CrewDrop] Enabled=false = the old behaviour (expect FAIL).";
	}

	public static string WatchIntro()
	{
		return "Watch, do not aim: the enemy gets one thigh fracture, then your armed rider should make him drop his gun and stop shooting him.";
	}

	public static string Off()
	{
		return "Crew auto-drop test is off (TestBench.ini CrewDropSims=false).";
	}

	public static bool MayWound(bool exists, bool dead, string bodyState, bool ragdoll, bool hogtied, bool carried, bool held)
	{
		return SimCore.MayWound(exists, dead, bodyState, hogtied, carried, held, ragdoll);
	}

	public static bool QueryCantStand(string q)
	{
		if (!string.IsNullOrEmpty(q))
		{
			return q.IndexOf("cantstand=1", StringComparison.Ordinal) >= 0;
		}
		return false;
	}

	public static bool ReadyToWound(float crewDistM, bool crewGun, bool enemyGun)
	{
		return ReadyToWound(crewDistM, crewGun, enemyGun, far: false);
	}

	public static bool ReadyToWound(float crewDistM, bool crewGun, bool enemyGun, bool far)
	{
		if (crewGun && enemyGun && crewDistM >= 0f)
		{
			return crewDistM <= (far ? 30f : 12f);
		}
		return false;
	}

	public static string Judge(Snap s)
	{
		if (s == null)
		{
			return "FAIL: no scene.";
		}
		if (s.CrewDown)
		{
			return "FAIL: your test rider is down - the scene stops. A downed body is never written to.";
		}
		if (s.EnemyDead && !s.WoundGiven)
		{
			return "FAIL: the enemy died before the test could down him (your rider shot him first). Run it again.";
		}
		if (s.EnemyDead)
		{
			return "FAIL: he died after the thigh fracture - the crew shot him (or he bled out) and the forced drop did not stop it. Hostage.log: look for [CREWDROP] FORCE DROP / 'no drop: <why>'.";
		}
		if (s.WoundGiven && s.CantStand && s.Held && !s.EnemyGun)
		{
			return "PASS: he can't stand, dropped his gun, is held and alive. Hostage.log [CREWDROP] FORCE DROP is the proof line.";
		}
		if (s.WoundGiven && s.CantStand && !s.Held && !s.EnemyGun && s.GunAtWound && s.SinceWoundMs > 4000)
		{
			return "FAIL: he lost his gun but Hostage is not holding him (he dropped it himself, or the crew drop did not hold). Check Hostage.log [CREWDROP].";
		}
		return null;
	}

	public static string TimeoutText(Snap s)
	{
		if (s == null)
		{
			return "FAIL: no scene.";
		}
		if (!s.WoundGiven)
		{
			return "FAIL: could not set the scene up in " + 60 + " s (the enemy was never standing, armed and within " + 12 + " m of an armed rider). No fracture was given.";
		}
		if (!s.CantStand)
		{
			return "FAIL: Wounds never marked him can't stand after the fracture, so the crew drop could not apply. Wounds.log.";
		}
		if (s.Held && s.EnemyGun)
		{
			return "FAIL: he is held but still has a gun in hand after " + 60 + " s. The forced drop did not run.";
		}
		if (s.EnemyGun)
		{
			return "FAIL: he is down and armed with your armed rider near, and nobody made him drop it in " + 60 + " s. Hostage.ini [CrewDrop] Enabled=false, Hostage older than 0.6.105, or Outfit F3 row 9 not on take hostages. Hostage.log [CREWDROP] 'no drop' says why.";
		}
		return "FAIL: he is down and unarmed but not held in " + 60 + " s. Hostage.log [CREWDROP].";
	}
}

namespace TestBench;

public static class HoldCore
{
	public sealed class Snap
	{
		public bool EnemyDead;

		public bool EnemyDown;

		public bool CrewDown;

		public bool Held;

		public bool Hogtied;

		public bool Escorting;

		public bool GunInHand;

		public bool WasHeld;

		public bool Dropped;

		public bool HitAfterHold;

		public int HeldMs;
	}

	public const string Step = "holdcap";

	public const string RowId = "holdcap";

	public const int WatchMs = 90000;

	public const int HeldOkMs = 4000;

	public static bool Enabled = true;

	public static int Jobs()
	{
		return 2;
	}

	public static string Label()
	{
		return "Crew holds a captive";
	}

	public static string StartNote()
	{
		return "crew-holds-a-captive";
	}

	public static string DoText()
	{
		return "Press Enter twice. Open country or a quiet street. An armed test rider and an armed enemy spawn (Cattleman in hand). Stand back and watch. This row sets F3 row 9 to Enemies: prioritize hostages for the test only, then puts your choice back; Outfit.ini is not edited. UNTESTED until you run this row.";
	}

	public static string SeeText()
	{
		return "He gives up, is disarmed, and stays held: he does not wander or drop, is not beaten or shot. If he gives up and then goes down, a crew hogtie is a pass. Then your man ties him, or starts taking him to camp. Status line + TestBench.log [HOLD] show PASS or FAIL and the cause. UNTESTED until you run this row.";
	}

	public static string WatchIntro()
	{
		return "Watch: your armed rider holds the man who gave up. He should stay held, be disarmed, not be beaten or shot. If he gives up and then goes down, a crew man should hogtie him. Then a tie or a walk to camp should start.";
	}

	public static bool IsDown(string bodyState, bool ragdoll)
	{
		if (!ragdoll)
		{
			if (!string.IsNullOrEmpty(bodyState))
			{
				return bodyState != "awake";
			}
			return false;
		}
		return true;
	}

	public static bool MayDisarm(bool exists, bool dead, string bodyState, bool ragdoll, bool held, bool gunInHand)
	{
		return exists && !dead && !IsDown(bodyState, ragdoll) && held && gunInHand;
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
		if (s.WasHeld && s.EnemyDead)
		{
			return "FAIL: he was killed after he gave up. A body is never touched.";
		}
		if (s.HitAfterHold && s.EnemyDead)
		{
			return "FAIL: he was shot after he gave up. A body is never touched.";
		}
		if (s.WasHeld && s.EnemyDown && s.Hogtied)
		{
			return "PASS: " + SimCore.HogPassText();
		}
		if (s.WasHeld && s.EnemyDown)
		{
			return null;
		}
		if (s.HitAfterHold)
		{
			return "FAIL: he was shot after he gave up.";
		}
		if (s.EnemyDead)
		{
			return "FAIL: the captive is dead - a body is never touched. The crew did not keep him held.";
		}
		if (!s.WasHeld && s.EnemyDown)
		{
			return "FAIL: he went down before he could give up (fallback / knockout) - a downed body is never written to. The crew never held him.";
		}
		if (s.Dropped)
		{
			return "FAIL: he was held, then dropped or wandered off. The crew did not keep the hold.";
		}
		if (s.WasHeld && s.HeldMs >= 4000 && (s.Hogtied || s.Escorting))
		{
			if (s.Hogtied)
			{
				return "PASS: he stayed held, was disarmed, and has been tied.";
			}
			return "PASS: he stayed held, was disarmed, and is being taken to camp.";
		}
		if (s.WasHeld && (s.Hogtied || s.Escorting))
		{
			return null;
		}
		if (s.Held && s.GunInHand)
		{
			return "He is held and still has a gun in hand - waiting for disarm.";
		}
		if (s.Held)
		{
			return "He is held and disarmed. Waiting for a tie or a walk to camp.";
		}
		return null;
	}

	public static string TimeoutText(Snap s)
	{
		if (s != null && s.WasHeld && s.EnemyDown && !s.Hogtied && !s.EnemyDead)
		{
			return SimCore.HogFailText();
		}
		if (s != null && s.WasHeld && s.Held && !s.Dropped && !s.EnemyDown && !s.EnemyDead)
		{
			return "FAIL: he stayed held and was disarmed, but was not tied and no escort to camp started in " + 90 + " s.";
		}
		if (s != null && s.WasHeld && s.Dropped)
		{
			return "FAIL: he was held, then dropped or wandered off. The crew did not keep the hold.";
		}
		return "FAIL: the crew never held him in " + 90 + " s. Watch Outfit.log ARM Test rider and CREWHOSTAGE for why.";
	}
}

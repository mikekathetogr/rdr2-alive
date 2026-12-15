namespace WoundsMod;

internal static class DelayedLethalRule0958
{
	public enum Act
	{
		Send,
		Wait,
		Revived,
		GiveUp
	}

	public static bool Enabled = true;

	public static bool PinMission = true;

	public static int Tries = 3;

	public const int DefaultTries = 3;

	public const int MaxTries = 6;

	public const int WaitMs = 1200;

	public const int GunWindowMs = 4000;

	public static int ClampTries(int t)
	{
		if (t >= 1)
		{
			if (t <= 6)
			{
				return t;
			}
			return 6;
		}
		return 1;
	}

	public static Act Next(int sentAt, int tries, int maxTries, int now, bool gameDead)
	{
		if (sentAt == 0)
		{
			if (tries < maxTries)
			{
				return Act.Send;
			}
			return Act.GiveUp;
		}
		if (!gameDead)
		{
			return Act.Revived;
		}
		if (now - sentAt < 1200)
		{
			return Act.Wait;
		}
		if (tries < maxTries)
		{
			return Act.Send;
		}
		return Act.GiveUp;
	}

	public static bool Applies(bool enabled, bool isPlayer, bool recentGun, bool brainHit, bool organicDecides)
	{
		return enabled && !isPlayer && recentGun && !brainHit && organicDecides;
	}

	public static bool InstantDeathFor(bool brainHit)
	{
		return brainHit;
	}

	public static bool HeartKillsAtOnce(bool enabled, bool heartShotKills)
	{
		return !enabled && heartShotKills;
	}

	public static bool CervicalDeathClock(bool enabled)
	{
		return !enabled;
	}

	public static bool NeckBoneIsExecution(bool enabled)
	{
		return !enabled;
	}

	public static bool ShouldPinOnHit(bool pinMission, bool isPlayerSide, bool gun, bool alive, bool storyPed, bool inVehicle, bool pinReleased, bool alreadyPinned, bool ownedByOther)
	{
		if (!pinMission || !isPlayerSide || !gun || !alive || storyPed || inVehicle || pinReleased)
		{
			return false;
		}
		return !alreadyPinned || ownedByOther;
	}

	public static string Judge(string kind, bool dead, out string why)
	{
		why = null;
		if (kind == "brain")
		{
			if (dead)
			{
				return "PASS";
			}
			why = "brain shot but he is alive";
			return "FAIL";
		}
		if (!dead)
		{
			return "PASS";
		}
		why = kind + " shot but he is dead before the verdict time";
		return "FAIL";
	}

	public static string Line(string verdict, string text)
	{
		return "[DELAYEDLETHAL] " + verdict + " " + text;
	}
}

namespace WoundsMod;

internal static class DeathFinish
{
	internal enum Step
	{
		Wait,
		ForceKill,
		Done
	}

	internal static Step Next(bool exists, bool gameDead, bool koTaskRunning, int frames, bool forced, bool koCleared)
	{
		if (!exists)
		{
			return Step.Done;
		}
		if (!gameDead)
		{
			if (frames < 2 || forced)
			{
				if (frames <= 30)
				{
					return Step.Wait;
				}
				return Step.Done;
			}
			return Step.ForceKill;
		}
		return Step.Done;
	}

	internal static bool PinMayTouch(bool exists, bool gameDead, bool woundsDead, bool deathVerdict, bool finishing)
	{
		if (exists && !gameDead && !woundsDead && !deathVerdict)
		{
			return !finishing;
		}
		return false;
	}

	internal static bool CorpsePinAllowed()
	{
		return false;
	}

	internal static bool CollapseAtDeath(bool isPlayer)
	{
		return false;
	}
}

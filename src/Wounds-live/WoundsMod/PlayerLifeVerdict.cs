namespace WoundsMod;

public static class PlayerLifeVerdict
{
	public static bool MayRestorePlayerFromMelee(bool gameDead, int hp)
	{
		if (!gameDead)
		{
			return hp > 0;
		}
		return false;
	}

	public static bool PausePlayerBleed(bool loadingScreen, bool fadedOut, bool fadingOut, bool fadingIn, bool playerDead)
	{
		return loadingScreen || fadedOut || fadingOut || fadingIn || playerDead;
	}

	public static bool PlayerPedChanged(int lastPlayer, int currentPlayer)
	{
		if (lastPlayer != 0 && currentPlayer != 0)
		{
			return lastPlayer != currentPlayer;
		}
		return false;
	}

	public static bool ClearAfterLongFade(int fadedForMs, int minMs, bool playerHasWounds)
	{
		if (playerHasWounds && minMs > 0)
		{
			return fadedForMs >= minMs;
		}
		return false;
	}
}

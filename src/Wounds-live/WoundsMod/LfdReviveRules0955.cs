namespace WoundsMod;

internal static class LfdReviveRules0955
{
	public enum Act
	{
		Send,
		Wait,
		Proceed,
		GiveUp
	}

	public static bool Enabled = true;

	public const int RecheckMs = 150;

	public const int GiveUpMs = 1200;

	public static Act Next(bool fixOn, int sentAt, int now, bool gameDead)
	{
		if (!fixOn)
		{
			return Act.Proceed;
		}
		if (sentAt == 0)
		{
			return Act.Send;
		}
		if (!gameDead)
		{
			return Act.Proceed;
		}
		if (now - sentAt < 1200)
		{
			return Act.Wait;
		}
		return Act.GiveUp;
	}

	public static bool Judge(bool gameDead, bool woundsAlive, bool lfdFlag, int hp, out string why)
	{
		why = null;
		if (gameDead)
		{
			why = "the game still reports him dead";
			return false;
		}
		if (!woundsAlive)
		{
			why = "Wounds holds him as dead";
			return false;
		}
		if (!lfdFlag)
		{
			why = "no left-for-dead flag on him";
			return false;
		}
		if (hp <= 0)
		{
			why = "health " + hp;
			return false;
		}
		return true;
	}

	public static string Line(string verdict, string text)
	{
		return "[LFDFIX] " + verdict + " " + text;
	}
}

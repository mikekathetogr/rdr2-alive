namespace HostageMod;

public static class HogtieTerminalCore
{
	public static bool Enabled = true;

	public static bool TakeHostageOnHostage = true;

	public static bool TakeHostageOnStranger = true;

	public static bool RegisterOnlyOn = true;

	public static bool KeepRope = true;

	public static bool ResumeAsHostage = false;

	public static bool GoTerminal(bool on, bool alreadyHogtiedState, bool hogtied, bool beingHogtied, bool dead)
	{
		if (on && !dead && !alreadyHogtiedState && hogtied)
		{
			return !beingHogtied;
		}
		return false;
	}

	public static bool HandsOffWhileTying(bool on, bool beingHogtied, bool dead)
	{
		if (on && beingHogtied)
		{
			return !dead;
		}
		return false;
	}

	public static bool OfferTakeHostage(bool on, bool isOurHostage)
	{
		if (!on)
		{
			return true;
		}
		if (!isOurHostage)
		{
			return TakeHostageOnStranger;
		}
		return TakeHostageOnHostage;
	}

	public static bool ReleaseOnExit(bool on, bool terminal)
	{
		if (on && terminal)
		{
			return !ResumeAsHostage;
		}
		return false;
	}

	public static bool RegisterOnly(bool on)
	{
		if (on)
		{
			return RegisterOnlyOn;
		}
		return false;
	}

	public static bool BlockOrder(bool on, bool terminal, bool lieDown)
	{
		if (on && terminal)
		{
			return !lieDown;
		}
		return false;
	}

	public static bool KeepRopeLyingDown(bool on)
	{
		if (on)
		{
			return KeepRope;
		}
		return false;
	}

	public static bool ClaimRestraint(bool on, bool hogtied, bool terminal)
	{
		if (on)
		{
			return !(hogtied || terminal);
		}
		return true;
	}
}

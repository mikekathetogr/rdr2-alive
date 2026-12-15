namespace WoundsMod;

internal static class HealCancelRule09977
{
	public static bool SelfKey = true;

	public static bool HTreatKey = true;

	public static bool MoveKey = true;

	public static bool Prompt = true;

	public const int ArmMs = 350;

	public const int None = 0;

	public const int ByKey = 1;

	public const int ByMove = 2;

	public static bool AnyOn
	{
		get
		{
			if (!SelfKey && !HTreatKey)
			{
				return MoveKey;
			}
			return true;
		}
	}

	public static bool KeyForbidden(int vk)
	{
		if (vk != 75 && vk != 117)
		{
			return vk == 120;
		}
		return true;
	}

	public static int Decide(bool self, bool stimulant, bool keyDown, bool moveDown, ref bool keyArmed, ref bool moveArmed, int ageMs)
	{
		bool flag = (self ? SelfKey : HTreatKey);
		if (!keyDown)
		{
			keyArmed = true;
		}
		if (!moveDown)
		{
			moveArmed = true;
		}
		if (ageMs < 350)
		{
			return 0;
		}
		if ((flag && keyDown) & keyArmed)
		{
			return 1;
		}
		if ((MoveKey && !stimulant && moveDown) & moveArmed)
		{
			return 2;
		}
		return 0;
	}

	public static string Line(string who, int how)
	{
		return "[HEALCANCEL] " + who + " cancelled by " + ((how == 1) ? "key" : "move input");
	}

	public static string PromptText(bool self)
	{
		if (!self)
		{
			return "Treating him: tap T or H to stop (or move)";
		}
		return "Treating yourself: tap T to stop (or move)";
	}
}

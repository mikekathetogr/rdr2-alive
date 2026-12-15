namespace OutfitMod;

internal static class CrewMedicCancelRule
{
	public static bool Enabled = true;

	public const int ArmMs = 350;

	public const int VkT = 84;

	public const int None = 0;

	public const int ByKey = 1;

	public const int ByMove = 2;

	public static bool KeyForbidden(int vk)
	{
		if (vk != 75 && vk != 117)
		{
			return vk == 120;
		}
		return true;
	}

	public static int Decide(bool on, bool keyDown, bool moveDown, ref bool keyArmed, ref bool moveArmed, int ageMs)
	{
		if (!keyDown)
		{
			keyArmed = true;
		}
		if (!moveDown)
		{
			moveArmed = true;
		}
		if (!on || ageMs < 350)
		{
			return 0;
		}
		if (keyDown & keyArmed)
		{
			return 1;
		}
		if (moveDown & moveArmed)
		{
			return 2;
		}
		return 0;
	}

	public static string Prompt(string medic)
	{
		return (string.IsNullOrEmpty(medic) ? "Your medic" : medic) + " is treating you: tap T to stop (or move)";
	}

	public static string Line(string medic, int how, string kind)
	{
		return "[HEALCANCEL] crew medic " + (string.IsNullOrEmpty(medic) ? "?" : medic) + " (" + kind + ") cancelled by you: " + ((how == 1) ? "tap T" : "move input") + " [UNPROVEN in game]";
	}
}

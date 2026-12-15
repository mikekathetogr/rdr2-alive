namespace OutfitMod;

public static class CampBusRules
{
	public const int Taken = 1;

	public const int Refused = 0;

	public const int AlreadyOurs = 2;

	public const int Off = -1;

	public static float[] CampPos(bool busOn, bool campSet, float x, float y, float z, float h, float holdRadius)
	{
		if (!busOn || !campSet)
		{
			return null;
		}
		return new float[5] { x, y, z, h, holdRadius };
	}

	public static int CanTake(bool busOn, bool campUp, bool exists, bool dead, bool alreadyHeld, bool carriedByPlayer, float captiveToCamp, float playerToCamp, float holdRadius, out string reason)
	{
		reason = "";
		if (!busOn)
		{
			reason = "camp bus off";
			return -1;
		}
		if (!exists || dead)
		{
			reason = (dead ? "he is dead" : "he is gone");
			return 0;
		}
		if (alreadyHeld)
		{
			reason = "already Outfit's captive";
			return 2;
		}
		if (!campUp)
		{
			reason = "camp not loaded (you are too far)";
			return 0;
		}
		if (carriedByPlayer)
		{
			reason = "drop him first";
			return 0;
		}
		if (captiveToCamp > holdRadius + 4f)
		{
			reason = "he is " + captiveToCamp.ToString("0") + " m from camp";
			return 0;
		}
		if (playerToCamp > holdRadius)
		{
			reason = "you are " + playerToCamp.ToString("0") + " m from camp";
			return 0;
		}
		return 1;
	}
}

namespace HostageMod;

internal static class GPromptRules
{
	public const bool CarrySafeDisablesKey = false;

	public const string GroupShared = "shared";

	public const string GroupLockOn = "lockon";

	public const string GroupNone = "none";

	public static bool ShouldActivateGroup(bool cfgOn, bool nativeOn, int group, int ownGroup)
	{
		if (cfgOn && nativeOn && group != 0)
		{
			return group != ownGroup;
		}
		return false;
	}

	public static string BodyStackGroup(bool yieldOn, bool vanillaPickUp, int lockOnGroup, int ownGroup)
	{
		if (!yieldOn || !vanillaPickUp)
		{
			return "shared";
		}
		if (lockOnGroup != 0 && lockOnGroup != ownGroup)
		{
			return "lockon";
		}
		return "none";
	}

	public static bool VanillaPickUpOffered(bool playerFreeHands, bool alreadyCarried, bool hogtied, bool ragdoll, int carriableState)
	{
		if (!playerFreeHands || alreadyCarried)
		{
			return false;
		}
		if (carriableState >= 4 && carriableState <= 7)
		{
			return false;
		}
		if (!(hogtied || ragdoll) && carriableState != 3)
		{
			return carriableState == 2;
		}
		return true;
	}
}

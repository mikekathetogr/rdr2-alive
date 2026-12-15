namespace OutfitMod;

public static class NoF6_07389
{
	public static bool Enabled = true;

	public const int VkF6 = 117;

	public const int VkK = 75;

	public static bool Forbidden(int keyCode)
	{
		if (keyCode != 117)
		{
			return keyCode == 75;
		}
		return true;
	}

	public static int Guard(bool enabled, int keyCode)
	{
		if (!enabled || !Forbidden(keyCode))
		{
			return keyCode;
		}
		return 0;
	}
}

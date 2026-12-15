namespace OutfitMod;

internal static class TestKeys
{
	public const int VkF4 = 115;

	public const int VkF6 = 117;

	public const int VkK = 75;

	public const int VkL = 76;

	public static bool KeyAllowed(int vk)
	{
		if (vk != 0 && vk != 115 && vk != 117 && vk != 75)
		{
			return vk != 76;
		}
		return false;
	}

	public static bool Matches(bool enabled, int vk, bool ctrl, bool shift, bool alt, int wantVk, bool wantCtrl, bool wantShift)
	{
		if (enabled && KeyAllowed(wantVk) && vk == wantVk && ctrl == wantCtrl && shift == wantShift)
		{
			return !alt;
		}
		return false;
	}

	public static bool Armed(string armedKey, int armedAt, string key, int now)
	{
		if (armedKey == key && armedAt != 0 && now - armedAt >= 0)
		{
			return now - armedAt < 5000;
		}
		return false;
	}
}

namespace OutfitMod;

internal static class PromptFail
{
	public const int Grey = 210;

	public static bool Show(bool hubLegacyText, bool failText, bool allFailed)
	{
		if (!hubLegacyText)
		{
			return failText && allFailed;
		}
		return true;
	}
}

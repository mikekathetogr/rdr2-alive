namespace OutfitMod;

internal static class WordNames
{
	public static bool On = true;

	public static string Pick(bool on, string outfitName, string oldName)
	{
		if (on && !string.IsNullOrWhiteSpace(outfitName))
		{
			return outfitName.Trim();
		}
		return oldName;
	}
}

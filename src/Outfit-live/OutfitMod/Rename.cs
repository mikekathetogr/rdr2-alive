namespace OutfitMod;

internal static class Rename
{
	public static string W(bool on, string gangWord, string old)
	{
		if (!on)
		{
			return old;
		}
		return gangWord;
	}
}

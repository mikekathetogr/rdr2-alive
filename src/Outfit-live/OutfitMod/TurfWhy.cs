namespace OutfitMod;

internal static class TurfWhy
{
	private static readonly string[] SafeWords = new string[7] { "safe", "calm", "neutral", "peace", "settled", "truce", "none" };

	public static string StageClean(string nemStage)
	{
		string s = (nemStage ?? "").Trim();
		if (s.Length == 0 || s == "-")
		{
			return "";
		}
		string i = s.ToLowerInvariant();
		string[] safeWords = SafeWords;
		foreach (string w in safeWords)
		{
			if (i.StartsWith(w))
			{
				return "";
			}
		}
		return s;
	}

	public static string Tag(string cell)
	{
		if (!string.IsNullOrEmpty(cell))
		{
			return "  (" + cell + ")";
		}
		return "";
	}
}

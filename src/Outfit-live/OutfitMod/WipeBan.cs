namespace OutfitMod;

internal static class WipeBan
{
	public static uint Hash(string s)
	{
		uint h = 2166136261u;
		string text = s ?? "";
		foreach (char c in text)
		{
			h ^= c;
			h *= 16777619;
		}
		return h;
	}

	public static int Days(string np, long sinceDay, int min, int max)
	{
		if (max < min)
		{
			max = min;
		}
		return min + (int)(Hash(np + "#" + sinceDay) % (uint)(max - min + 1));
	}
}

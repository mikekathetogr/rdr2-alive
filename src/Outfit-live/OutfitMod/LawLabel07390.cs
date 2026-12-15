namespace OutfitMod;

public static class LawLabel07390
{
	public static bool Enabled = true;

	public const uint RelCop = 707888648u;

	public static string Kind(bool enabled, string kind, bool isLawman, uint rel)
	{
		if (!enabled || !(kind == "stranger") || (!isLawman && rel != 707888648))
		{
			return kind;
		}
		return "lawman";
	}
}

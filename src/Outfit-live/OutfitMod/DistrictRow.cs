namespace OutfitMod;

internal static class DistrictRow
{
	public const string Key = "districts";

	public const string Label = "Open the district view";

	public const string Hint = "same as F2 again";

	public static bool ShowOpenView(bool keep)
	{
		return keep;
	}

	public static bool Include(string key, bool keep)
	{
		return key != "districts" || keep;
	}
}

namespace OutfitMod;

internal static class GangManName
{
	public static string Label(string name, string gangName)
	{
		string i = (string.IsNullOrWhiteSpace(name) ? null : name.Trim());
		string g = (string.IsNullOrWhiteSpace(gangName) ? null : gangName.Trim());
		if (i == null && g == null)
		{
			return "Gang man";
		}
		if (i == null)
		{
			return g + " man";
		}
		if (g != null)
		{
			return i + " (" + g + ")";
		}
		return i;
	}
}

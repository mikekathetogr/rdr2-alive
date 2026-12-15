namespace OutfitMod;

internal static class ClerkShown
{
	public static string Screen(string knownName, string role, bool strangerOn)
	{
		if (!ClerkName.IsBlank(knownName))
		{
			return knownName.Trim();
		}
		if (strangerOn)
		{
			return "Stranger";
		}
		if (!string.IsNullOrWhiteSpace(role))
		{
			return role;
		}
		return "Stranger";
	}
}

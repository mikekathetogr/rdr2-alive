namespace OutfitMod;

internal static class KillLogName
{
	public static string First(params string[] names)
	{
		if (names == null)
		{
			return null;
		}
		foreach (string s in names)
		{
			if (!string.IsNullOrWhiteSpace(s))
			{
				return s.Trim();
			}
		}
		return null;
	}

	public static string Pick(bool on, string posseName, string campName, string claimedName, string memberById, string nameOf, string speakerName, int ped)
	{
		if (!on)
		{
			return ClerkName.KillName(posseName, speakerName, ped);
		}
		string seen = First(posseName, campName, claimedName, memberById, nameOf);
		if (seen != null)
		{
			return seen;
		}
		return ClerkName.KillName(null, speakerName, ped);
	}
}

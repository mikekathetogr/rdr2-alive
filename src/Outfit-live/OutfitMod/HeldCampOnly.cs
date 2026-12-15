namespace OutfitMod;

internal static class HeldCampOnly
{
	public static string Why(bool on, bool held, bool atCamp, string gang)
	{
		if (!(!on || !held || atCamp))
		{
			return "only at your camp - he is held by the " + (string.IsNullOrEmpty(gang) ? "rivals" : gang);
		}
		return null;
	}
}

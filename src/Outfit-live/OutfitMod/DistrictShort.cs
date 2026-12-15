namespace OutfitMod;

internal static class DistrictShort
{
	public static bool Matters(bool owned, bool here, int men, int myShare, string stage, string ride, bool calm)
	{
		if (!(owned || here) && men <= 0 && myShare <= 0 && string.IsNullOrEmpty(ride))
		{
			if (!string.IsNullOrEmpty(stage))
			{
				return stage != "quiet";
			}
			return false;
		}
		return true;
	}
}

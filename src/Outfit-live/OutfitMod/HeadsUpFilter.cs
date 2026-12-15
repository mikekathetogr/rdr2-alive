namespace OutfitMod;

internal static class HeadsUpFilter
{
	public static string Skip(HuPedFacts f, bool skipPosted = true)
	{
		if (f == null)
		{
			return null;
		}
		if (f.OurMan)
		{
			return "our man";
		}
		if (f.Hostage)
		{
			return "hostage";
		}
		if (f.Captive)
		{
			return "captive";
		}
		if (f.Hogtied || f.BeingHogtied)
		{
			return "hogtied";
		}
		if (f.Cuffed)
		{
			return "cuffed";
		}
		if (f.Carried)
		{
			return "carried";
		}
		if (skipPosted && f.Posted)
		{
			return "posted";
		}
		return null;
	}
}

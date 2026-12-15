namespace OutfitMod;

public static class TransportRow
{
	public static string GreyLabel(bool alwaysShow, string why)
	{
		if (!alwaysShow || string.IsNullOrEmpty(why))
		{
			return null;
		}
		return "Take him to camp (" + why + ")|0";
	}
}

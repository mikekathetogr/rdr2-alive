namespace OutfitMod;

internal static class MenuKeyName
{
	public static string Norm(string k)
	{
		if (!(k == "Return"))
		{
			return k;
		}
		return "Enter";
	}
}

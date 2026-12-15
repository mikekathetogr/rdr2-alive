namespace StrictLaw.Core;

internal static class Pools
{
	public static readonly string[] FirstNames = new string[10] { "Silas", "Eli", "Jonah", "Wade", "Cyrus", "Abel", "Lucius", "Ezra", "Clay", "Amos" };

	public static readonly string[] LastNames = new string[10] { "Harlan", "Creed", "Whitlock", "Mercer", "Boone", "Calloway", "Pryor", "Vance", "Doyle", "Rourke" };

	public static readonly string[] Ranks = new string[8] { "Sheriff", "Deputy", "Deputy", "Deputy", "Deputy", "Deputy", "Deputy", "Deputy" };

	public static string CrimeName(string k)
	{
		return k switch
		{
			"murder" => "murder", 
			"robbery" => "robbery", 
			"kidnap" => "kidnapping", 
			"arson" => "arson", 
			"law_kill" => "killing a lawman", 
			_ => k, 
		};
	}
}

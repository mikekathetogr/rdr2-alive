namespace OutfitMod;

internal static class CrewSort
{
	public static int Rank(string code)
	{
		return code switch
		{
			"posse" => 0, 
			"posted" => 1, 
			"home" => 2, 
			"held" => 4, 
			"dead" => 5, 
			_ => 3, 
		};
	}

	public static int OldRank(string code, string state)
	{
		if (!(code == "posse"))
		{
			if (!(code == "posted"))
			{
				return state switch
				{
					"held" => 4, 
					"home" => 3, 
					"coming" => 2, 
					_ => 5, 
				};
			}
			return 1;
		}
		return 0;
	}
}

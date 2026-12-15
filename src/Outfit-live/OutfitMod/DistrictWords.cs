namespace OutfitMod;

internal static class DistrictWords
{
	public static string Calm(string kind, string span)
	{
		return kind switch
		{
			"pushed" => "backing off - you pushed them out (" + span + " left)", 
			"holding" => "holding back - you hold one of their men (" + span + ")", 
			"tribute" => "calm - you paid them tribute (" + span + " left)", 
			"family" => "calm - you warned their family (" + span + " left)", 
			_ => "calm", 
		};
	}

	public static string ThreatWord(string stage, bool calm, bool rival)
	{
		if (stage == "RAID")
		{
			return "RAID";
		}
		if (calm)
		{
			return stage + " - calm";
		}
		if (stage == "quiet")
		{
			if (!rival)
			{
				return "quiet - no rival";
			}
			return "quiet - they can push";
		}
		return stage;
	}

	public static int[] ThreatColor(string stage, bool calm, bool rival)
	{
		if (stage == "RAID")
		{
			return new int[3] { 245, 135, 115 };
		}
		if (calm)
		{
			return new int[3] { 150, 215, 175 };
		}
		switch (stage)
		{
		case "leaning":
			return new int[3] { 240, 160, 120 };
		case "warned":
			return new int[3] { 240, 195, 120 };
		case "noticed":
			return new int[3] { 225, 215, 150 };
		default:
			if (rival)
			{
				return new int[3] { 205, 200, 175 };
			}
			return new int[3] { 165, 165, 160 };
		}
	}

	public static int[] RespectColor(int v)
	{
		if (v < 10)
		{
			if (v <= -10)
			{
				return new int[3] { 245, 155, 145 };
			}
			return new int[3] { 200, 200, 190 };
		}
		return new int[3] { 165, 225, 165 };
	}
}

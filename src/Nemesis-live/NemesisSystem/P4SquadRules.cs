namespace NemesisSystem;

internal static class P4SquadRules
{
	private static string[] Nouns(string gang)
	{
		return (gang ?? "").ToLowerInvariant() switch
		{
			"odriscoll" => new string[3] { "Boys", "Riders", "Crew" }, 
			"lemoyneraiders" => new string[3] { "Raiders", "Irregulars", "Column" }, 
			"skinners" => new string[3] { "Skinners", "Butchers", "Pack" }, 
			"delobo" => new string[3] { "Lobos", "Pistoleros", "Riders" }, 
			"murfree" => new string[3] { "Brood", "Kin", "Pack" }, 
			"laramie" => new string[3] { "Gang", "Riders", "Boys" }, 
			"bronte" => new string[3] { "Family", "Men", "Associates" }, 
			"nightfolk" => new string[3] { "Folk", "Shades", "Pack" }, 
			"klan" => new string[3] { "Riders", "Night Riders", "Klavern" }, 
			_ => new string[3] { "Boys", "Crew", "Riders" }, 
		};
	}

	public static string Surname(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		string[] array = name.Replace("\"", " ").Replace("'", "'").Split(' ');
		for (int num = array.Length - 1; num >= 0; num--)
		{
			string text = array[num].Trim().TrimEnd(',', '.');
			if (text.Length >= 2 && char.IsUpper(text[0]))
			{
				return text;
			}
		}
		return null;
	}

	public static string Name(string gangId, string seed, string leaderName)
	{
		if (string.IsNullOrEmpty(gangId))
		{
			return null;
		}
		string text = gangId.ToLowerInvariant();
		switch (text)
		{
		case "army":
		case "vdl":
		case "wapiti":
			return null;
		default:
		{
			string text2 = Surname(leaderName);
			uint num = P4Text.Fnv((seed ?? leaderName ?? gangId) + "|squad");
			string[] array = Nouns(text);
			string text3 = array[num % (uint)array.Length];
			if (text2 == null)
			{
				return "the " + text3;
			}
			bool flag = ((num >> 8) & 1) == 0;
			if (text3 == "Family" || text3 == "Kin")
			{
				flag = false;
			}
			if (!flag)
			{
				return "the " + text2 + " " + text3;
			}
			return text2 + "'s " + text3;
		}
		}
	}

	public static string Who(string who, string squad)
	{
		if (string.IsNullOrEmpty(squad))
		{
			return who;
		}
		return who + " of " + squad;
	}

	public static string HeadsUpTitle(string squad, string gangName)
	{
		return P4Text.Cap(squad) + (string.IsNullOrEmpty(gangName) ? "" : (" (" + gangName + ")")) + " coming for you";
	}

	public static string HeadsUpBody(string leader, int men, string how)
	{
		return "led by " + leader + ((men > 0) ? (" + " + men + ((men == 1) ? " man" : " men")) : "") + ", " + how;
	}

	public static string Notice(string squad, string leader, int men, string how)
	{
		return P4Text.Cap(squad) + ": " + leader + " and " + men + ((men == 1) ? " man" : " men") + ", " + how + ".";
	}
}

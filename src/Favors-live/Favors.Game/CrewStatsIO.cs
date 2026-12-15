using System;
using System.IO;
using Favors.Core;

namespace Favors.Game;

internal static class CrewStatsIO
{
	public static string Dir()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Outfit");
	}

	public static ManStats Load(string who)
	{
		string first = PaperGen.FirstName(who);
		string text = who ?? "";
		int num = text.IndexOf(',');
		if (num > 0)
		{
			text = text.Substring(0, num).Trim();
		}
		int num2 = text.IndexOf(';');
		if (num2 > 0)
		{
			text = text.Substring(0, num2).Trim();
		}
		string text2 = RosterIO.ReadShared(Path.Combine(Dir(), "outfit.json"));
		if (string.IsNullOrEmpty(text2))
		{
			return null;
		}
		return OutfitStats.Parse(text2, text, first);
	}
}

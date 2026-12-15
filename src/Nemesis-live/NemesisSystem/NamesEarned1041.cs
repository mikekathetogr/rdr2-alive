using System;

namespace NemesisSystem;

// 1.0.4.1 (Mike 13 Dec 01:04 Q2: "shouldnt i not know anyone of the nemesus guys until i interrgoate and reveal their names?").
// Names are earned. A gang man you have never dealt with shows only his side and role over his head and on his card
// ("Laramie gunman", "Army soldier"). His name shows once you know it: you interrogated him, he introduced himself, you
// fought him, he hurt or killed you, he's your informant, or he rides with you. Kill switch: NemesisMod.ini [Names] Earned=false.
public partial class NemesisMod
{
	internal static bool NamesEarned1041 = true;

	internal static bool NameKnown1041(NemesisRecord r, int ped)
	{
		if (!NamesEarned1041 || r == null)
		{
			return true;
		}
		if (r.NameKnown || r.TimesInterrogated > 0 || r.TimesKilledPlayer > 0 || r.TimesAntagonized > 0 || r.TimesAmbushed > 0 || r.TimesKnockedOutByPlayer > 0 || r.Informant || r.LastInteraction.HasValue || r.KilledByPlayer || r.Story)
		{
			return true;
		}
		try
		{
			if (ped != 0 && OutfitMan268k(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	internal static string RoleTag1041(NemesisRecord r)
	{
		if (r == null)
		{
			return "Stranger";
		}
		string side = ShortGang(r.Gang);
		string role;
		if (r.Gang == "army")
		{
			role = (r.Rank >= 3) ? "officer" : "soldier";
		}
		else if (r.LeaderPage)
		{
			role = "boss";
		}
		else
		{
			role = (r.Rank >= 3) ? "lieutenant" : "gunman";
		}
		if (side.EndsWith("s") && !side.EndsWith("ss"))
		{
			side = side.TrimEnd('s');
		}
		return side + " " + role;
	}

	internal static string ShownName1041(NemesisRecord r, int ped)
	{
		if (r == null)
		{
			return null;
		}
		return NameKnown1041(r, ped) ? r.Name : RoleTag1041(r);
	}
}
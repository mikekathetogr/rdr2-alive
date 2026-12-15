using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class SelfHealMeds
{
	public const string NoMedsBlock = "no bandages (pockets + camp stash empty)";

	public static int Pocket(int stored, int start)
	{
		if (stored >= 0)
		{
			return stored;
		}
		return Math.Max(0, start);
	}

	public static MedSource Pick(int pocket, int camp, int campUnits)
	{
		if (pocket > 0)
		{
			return MedSource.Pocket;
		}
		if (camp >= Math.Max(1, campUnits))
		{
			return MedSource.Camp;
		}
		return MedSource.None;
	}

	public static MedSource Take(ref int pocket, ref int camp, int campUnits)
	{
		MedSource s = Pick(pocket, camp, campUnits);
		switch (s)
		{
		case MedSource.Pocket:
			pocket--;
			break;
		case MedSource.Camp:
			camp -= Math.Max(1, campUnits);
			break;
		}
		return s;
	}

	public static string NoMedsMsg(string name)
	{
		return (string.IsNullOrEmpty(name) ? "Your man" : name) + " has no bandages.";
	}

	public static string SourceText(MedSource s, int pocketLeft, int campLeft)
	{
		return s switch
		{
			MedSource.Camp => "camp stash (" + campLeft + " left)", 
			MedSource.Pocket => "his pocket (" + pocketLeft + " left)", 
			_ => "nothing", 
		};
	}

	public static string LedgerLine(bool enabled, bool needMeds, int camp, IList<KeyValuePair<string, int>> pockets, int maxNames = 6)
	{
		if (!enabled || !needMeds)
		{
			return null;
		}
		string s = "  Crew bandages: camp stash " + Math.Max(0, camp);
		int j = pockets?.Count ?? 0;
		if (j > 0)
		{
			List<string> parts = new List<string>();
			for (int i = 0; i < j && i < maxNames; i++)
			{
				parts.Add((pockets[i].Key ?? "?") + " " + Math.Max(0, pockets[i].Value));
			}
			s = s + " - pockets: " + string.Join(", ", parts) + ((j > maxNames) ? (" (+" + (j - maxNames) + " more)") : "");
		}
		return s + ((camp <= 0) ? " - restock at a doctor" : "");
	}
}

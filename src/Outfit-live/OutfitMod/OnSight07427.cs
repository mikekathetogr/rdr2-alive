using System.Collections.Generic;

namespace OutfitMod;

public static class OnSight07427
{
	public static bool Enabled = true;

	// 0.7.477 (Mike Q3 12 Dec 01:19 "when it says in valentine it means only threre its on sight or in general ... its confusung"): enforcement was always district-only (only that gang's men posted in that district attack you), so the text now says so. Outfit.ini OnSightClearWording=false restores the old text.
	public static bool ClearWording07477 = true;

	public const string Nobody = "  Nobody has you on sight.";

	public static string Reason(bool war, string raidKind, string raidDistrict, int notorietyLevel, bool army, string armyOrders)
	{
		if (army)
		{
			if (!(armyOrders == "Shoot on Sight"))
			{
				return null;
			}
			return "Army orders: shoot on sight";
		}
		if (war)
		{
			return "at war with you";
		}
		if (raidKind != null)
		{
			if (ClearWording07477)
			{
				string why = ((raidKind == "raid") ? "you hit them" : "they hold a grudge");
				if (string.IsNullOrEmpty(raidDistrict))
				{
					return "shoot on sight anywhere (" + why + ")";
				}
				return "shoot on sight in " + raidDistrict + " only (" + why + ((raidKind == "raid") ? (" there)") : ")");
			}
			return ((raidKind == "raid") ? "you hit them" : "they have a grudge") + (string.IsNullOrEmpty(raidDistrict) ? ", anywhere they see you" : (" - in " + raidDistrict));
		}
		if (notorietyLevel >= 4)
		{
			return "blood feud - they want you dead";
		}
		return null;
	}

	public static List<(string text, bool red)> Rows(IList<(string name, string reason)> hits)
	{
		List<(string, bool)> L = new List<(string, bool)> { ("SHOOT ON SIGHT", false) };
		if (hits == null || hits.Count == 0)
		{
			L.Add(("  Nobody has you on sight.", false));
			return L;
		}
		foreach (var h in hits)
		{
			L.Add(("  " + h.name + ": " + h.reason, true));
		}
		return L;
	}
}

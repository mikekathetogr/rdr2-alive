using System.Collections.Generic;

namespace OutfitMod;

internal sealed class StoreDefenseReport
{
	public bool Away;

	public string ShopName;

	public List<string> DefenderNames = new List<string>();

	public string RaiderFaction;

	public StoreDefenseOutcome Outcome;

	public bool FreezeProtection;
}

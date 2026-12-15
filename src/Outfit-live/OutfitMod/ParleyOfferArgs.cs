using System;

namespace OutfitMod;

internal sealed class ParleyOfferArgs
{
	public bool MenuMode = true;

	public bool OfferJob;

	public bool TurnEnabled;

	public bool LegacyOpen;

	public bool ParleyWar;

	public bool AtWar;

	public int JobPayDollars;

	public int TributeDollars;

	public long PurseCents;

	public string Who;

	public string Gang;

	public string GangName;

	public Action OpenMenu;

	public Action OpenLegacy;

	public Action DoJob;

	public Action DoTribute;

	public Action DoTruce;

	public Action DoWar;

	public string Title => Who + " (" + GangName + ")";
}

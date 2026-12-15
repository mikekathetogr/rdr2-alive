namespace OutfitMod;

internal sealed class TradeLead
{
	public string Kind;

	public string TargetId;

	public string Name;

	public string Role;

	public string Label;

	public string Detail;

	public string Why;

	public string CaravanText;

	public string CaravanLie;

	public int Tier;

	public int Price;

	public bool On => Why == null;
}

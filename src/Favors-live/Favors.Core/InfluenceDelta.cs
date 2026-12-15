namespace Favors.Core;

internal sealed class InfluenceDelta
{
	public string Town;

	public string Faction;

	public int Delta;

	public string Reason;

	public bool Raw;

	public InfluenceDelta()
	{
	}

	public InfluenceDelta(string town, string faction, int delta, string reason)
	{
		Town = town;
		Faction = faction;
		Delta = delta;
		Reason = reason;
	}
}

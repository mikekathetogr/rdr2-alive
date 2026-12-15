using System.Collections.Generic;

namespace OutfitMod;

public sealed class SaveAlly07427
{
	public Dictionary<string, Ally07427.AllyRec> Allies = new Dictionary<string, Ally07427.AllyRec>();

	public Dictionary<string, long> OfferDue = new Dictionary<string, long>();

	public Dictionary<string, long> RefusedAt = new Dictionary<string, long>();

	public Dictionary<string, long> DemandUntil = new Dictionary<string, long>();

	public Dictionary<string, int> Demand = new Dictionary<string, int>();

	public List<string> FavourKeys = new List<string>();

	public List<string> Late = new List<string>();

	public List<string> CampsSeen = new List<string>();

	public long StoryAt;
}

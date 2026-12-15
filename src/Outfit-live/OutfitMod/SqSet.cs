using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal sealed class SqSet
{
	public int V = 1;

	public uint Seed;

	public int NextId = 1;

	public List<SqItem> Items = new List<SqItem>();

	public bool Frozen;

	public Dictionary<string, object> Extra = new Dictionary<string, object>();

	public SqItem ById(string id)
	{
		return Items.FirstOrDefault((SqItem s) => s.Id == id);
	}

	public SqItem Of(string manId)
	{
		return Items.FirstOrDefault((SqItem s) => s.Ids.Contains(manId));
	}
}

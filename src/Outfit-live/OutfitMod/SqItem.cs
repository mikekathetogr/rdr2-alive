using System.Collections.Generic;

namespace OutfitMod;

internal sealed class SqItem
{
	public string Id = "";

	public string Name = "";

	public string NameKind = "auto";

	public string LeaderId = "";

	public List<string> Ids = new List<string>();

	public int FormedDay;

	public Dictionary<string, object> Extra = new Dictionary<string, object>();
}

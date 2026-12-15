using System.Linq;

namespace OutfitMod;

// 0.7.480 (found in Mike's 12 Dec log): your own men standing at camp were named "Stranger" in camp-guard lines and in
// anything else that asked the stranger namer (it only knew Nemesis names). Now your riders and camp men are always
// called by their gang name. Kill switch: Outfit.ini OwnMenNamed=false.
public sealed partial class OutfitScript
{
	private string OwnManName07480(int ped)
	{
		if (!Cfg.OwnMenNamed || ped == 0)
		{
			return null;
		}
		try
		{
			Follower f = FollowerOf(ped);
			if (f?.M != null && !string.IsNullOrEmpty(f.M.Name))
			{
				return f.M.Name;
			}
			foreach (var kv in _campPedOf)
			{
				if (kv.Value == ped)
				{
					Member m = Store.Data.Members.FirstOrDefault((Member x) => x.Id == kv.Key);
					if (m != null && !string.IsNullOrEmpty(m.Name))
					{
						return m.Name;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
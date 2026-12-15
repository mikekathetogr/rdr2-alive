using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class OutpostPlan
{
	public static OutpostPlanResult Plan(string district, IDictionary<string, int> shares, Func<string, bool> banned, Func<string, bool> hasModel, OutpostCfg c, ICollection<string> badSpots = null)
	{
		OutpostPlanResult res = new OutpostPlanResult();
		if (string.IsNullOrEmpty(district) || shares == null || c == null)
		{
			return res;
		}
		List<OutpostSpot> spots = (from s in OutpostTable.Of(district)
			where badSpots == null || !badSpots.Contains(s.Id)
			select s).ToList();
		HashSet<string> taken = new HashSet<string>();
		int used = 0;
		foreach (KeyValuePair<string, int> kv in shares.OrderByDescending((KeyValuePair<string, int> k) => k.Value).ThenBy((KeyValuePair<string, int> k) => k.Key, StringComparer.Ordinal))
		{
			string g = kv.Key;
			int share = kv.Value;
			bool ban = banned?.Invoke(g) ?? false;
			if (!PostElig.MayPost(g, share, c.TierMin, ban))
			{
				string why = (PostElig.NeverPosts(g) ? "never posts" : (ban ? "no-post ban" : ("share under " + c.TierMin + "%")));
				res.Lines.Add("OUTPOST skip: " + district + " " + g + " " + share + "% " + why);
				continue;
			}
			if (hasModel != null && !hasModel(g))
			{
				res.Lines.Add("OUTPOST skip: " + district + " " + g + " " + share + "% no gang model");
				continue;
			}
			int tier = RivalTier.Of(share, c);
			if (tier < 2)
			{
				res.Lines.Add("OUTPOST skip: " + district + " " + g + " " + share + "% " + RivalTier.Name(tier));
				continue;
			}
			List<OutpostSpot> open = (from s in spots
				where !taken.Contains(s.Id) && RivalTier.Allows(tier, s.Kind)
				orderby s.Money descending
				select s).ThenBy((OutpostSpot s) => s.Id, StringComparer.Ordinal).ToList();
			if (open.Count == 0)
			{
				res.Lines.Add("OUTPOST skip: " + district + " " + g + " " + share + "% " + RivalTier.Name(tier) + " - no free spot in this district");
				continue;
			}
			List<OutpostSpot> order = new List<OutpostSpot>();
			OutpostKind[] array = new OutpostKind[4]
			{
				OutpostKind.Ranch,
				OutpostKind.Settlement,
				OutpostKind.RoadCamp,
				OutpostKind.Lookout
			};
			foreach (OutpostKind i in array)
			{
				OutpostSpot best = open.FirstOrDefault((OutpostSpot s) => s.Kind == i);
				if (best != null)
				{
					order.Add(best);
				}
			}
			order.AddRange(open.Where((OutpostSpot s) => !order.Contains(s)));
			int lookMax = RivalTier.Lookouts(share, c);
			int looks = 0;
			foreach (OutpostSpot s2 in order)
			{
				if (s2.Kind == OutpostKind.Lookout && looks >= lookMax)
				{
					res.Lines.Add("OUTPOST skip: " + district + " " + g + " " + share + "% tier " + tier + " spot " + s2.Id + " (" + s2.Name + ") - lookout limit " + lookMax);
					continue;
				}
				int men = RivalTier.MenAt(s2.Kind, share, c);
				int left = c.DistrictCap - used;
				if (left <= 0)
				{
					res.Lines.Add("OUTPOST skip: " + district + " " + g + " " + share + "% tier " + tier + " spot " + s2.Id + " (" + s2.Name + ") - district cap " + c.DistrictCap + " men reached");
					continue;
				}
				men = Math.Min(men, left);
				if (men > 0)
				{
					taken.Add(s2.Id);
					used += men;
					if (s2.Kind == OutpostKind.Lookout)
					{
						looks++;
					}
					res.Assign.Add(new OutpostAssign
					{
						Spot = s2,
						Gang = g,
						Share = share,
						Tier = tier,
						Men = men
					});
					res.Lines.Add("OUTPOST plan: " + district + " " + g + " " + share + "% tier " + tier + " spot " + s2.Id + " (" + s2.Name + ", " + s2.KindName + ") " + men + " men");
				}
			}
		}
		return res;
	}

	public static int TownMen(int share, int tier)
	{
		if (tier < 1)
		{
			return 0;
		}
		return PostElig.Wanted(share, 0.15000000596046448, 5);
	}
}

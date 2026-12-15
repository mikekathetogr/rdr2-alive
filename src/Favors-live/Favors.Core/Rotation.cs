using System;
using System.Collections.Generic;

namespace Favors.Core;

internal static class Rotation
{
	public const float MaxTargetM = 1500f;

	public static FavorDef Pick(IReadOnlyList<FavorDef> all, WorldSnap snap, string lastDefId, int roll)
	{
		if (all == null || all.Count == 0)
		{
			return null;
		}
		int num = IndexOf(all, lastDefId);
		if (num < 0)
		{
			foreach (FavorDef item in all)
			{
				if (Catalog.Matches(item, snap))
				{
					return item;
				}
			}
			return null;
		}
		return all[(num + 1) % all.Count];
	}

	public static FavorDef PickBag(IReadOnlyList<FavorDef> all, WorldSnap snap, IList<string> recent, string lastDefId, int window)
	{
		if (all == null || all.Count == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		if (recent != null)
		{
			foreach (string item in recent)
			{
				if (!string.IsNullOrEmpty(item))
				{
					list.Add(item);
				}
			}
		}
		if (list.Count == 0 && !string.IsNullOrEmpty(lastDefId))
		{
			list.Add(lastDefId);
		}
		if (list.Count == 0)
		{
			foreach (FavorDef item2 in all)
			{
				if (Catalog.Matches(item2, snap))
				{
					return item2;
				}
			}
			return null;
		}
		int num = Math.Max(1, Math.Min(window, all.Count - 1));
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int num2 = list.Count - 1;
		while (num2 >= 0 && hashSet.Count < num)
		{
			hashSet.Add(list[num2]);
			num2--;
		}
		int num3 = IndexOf(all, list[list.Count - 1]);
		int num4 = Math.Max(1, all.Count / 2);
		FavorDef favorDef = null;
		int num5 = int.MinValue;
		for (int i = 1; i <= all.Count; i++)
		{
			FavorDef favorDef2 = all[(((num3 < 0) ? (-1) : num3) + i + all.Count) % all.Count];
			if (hashSet.Contains(favorDef2.Id))
			{
				continue;
			}
			int num6 = list.Count + all.Count;
			for (int num7 = list.Count - 1; num7 >= 0; num7--)
			{
				if (string.Equals(list[num7], favorDef2.Id, StringComparison.OrdinalIgnoreCase))
				{
					num6 = list.Count - 1 - num7;
					break;
				}
			}
			int num8 = num6 + (Catalog.Matches(favorDef2, snap) ? num4 : 0);
			if (num8 > num5)
			{
				num5 = num8;
				favorDef = favorDef2;
			}
		}
		return favorDef ?? all[(((num3 >= 0) ? num3 : 0) + 1) % all.Count];
	}

	public static int IndexOf(IReadOnlyList<FavorDef> all, string id)
	{
		if (all == null || string.IsNullOrEmpty(id))
		{
			return -1;
		}
		for (int i = 0; i < all.Count; i++)
		{
			if (string.Equals(all[i].Id, id, StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}
		return -1;
	}

	public static float Dist2D(float ax, float ay, float bx, float by)
	{
		float num = ax - bx;
		float num2 = ay - by;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	public static bool WithinCap(float gx, float gy, float sx, float sy, float maxM)
	{
		return Dist2D(gx, gy, sx, sy) <= Math.Max(0f, maxM);
	}

	public static LifeSite PickNear(string town, float gx, float gy, int roll, int hour, float maxM, string avoidSiteId)
	{
		List<LifeSite> list = DailyLife.InTown(town);
		List<LifeSite> list2 = new List<LifeSite>();
		foreach (LifeSite item in list)
		{
			if (WithinCap(gx, gy, item.X, item.Y, maxM))
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		List<LifeSite> list3 = new List<LifeSite>();
		foreach (LifeSite item2 in list2)
		{
			if (DailyLife.InHours(item2.Kind, hour))
			{
				list3.Add(item2);
			}
		}
		List<LifeSite> list4 = ((list3.Count > 0) ? list3 : list2);
		if (list4.Count > 1 && !string.IsNullOrEmpty(avoidSiteId))
		{
			list4.RemoveAll((LifeSite s) => string.Equals(s.Id, avoidSiteId, StringComparison.OrdinalIgnoreCase));
		}
		if (list4.Count == 0)
		{
			list4 = list2;
		}
		return list4[Math.Abs(roll % list4.Count)];
	}

	public static MissionSite PickSiteNear(string district, float gx, float gy, int roll, float maxM, string avoidSiteId)
	{
		List<MissionSite> list = new List<MissionSite>();
		MissionSite[] sites = MissionGen.Sites;
		foreach (MissionSite missionSite in sites)
		{
			if (missionSite.District == district && WithinCap(gx, gy, missionSite.X, missionSite.Y, maxM))
			{
				list.Add(missionSite);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count > 1 && !string.IsNullOrEmpty(avoidSiteId))
		{
			list.RemoveAll((MissionSite s) => string.Equals(s.Id, avoidSiteId, StringComparison.OrdinalIgnoreCase));
		}
		return list[Math.Abs(roll % list.Count)];
	}
}

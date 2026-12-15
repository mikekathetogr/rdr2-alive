using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class MultiCrew
{
	public static int MaxOut(bool enabled, int max)
	{
		if (!enabled)
		{
			return 1;
		}
		return Math.Max(1, Math.Min(6, max));
	}

	public static string Why(bool enabled, bool multi, int outNow, int maxOut, bool thisJobOut, bool sendable, int ableAtCamp, long cooldownLeftMin, CrewJobCfg c)
	{
		if (!enabled || !sendable)
		{
			return CrewFavour.Why(enabled, busy: false, sendable, ableAtCamp, 0L, c);
		}
		if (thisJobOut)
		{
			return "your men are already on this one";
		}
		if (outNow >= maxOut)
		{
			if (maxOut != 1)
			{
				return outNow + " crews are out on jobs already (max " + maxOut + ")";
			}
			return "your men are already out on a favour";
		}
		return CrewFavour.Why(enabled: true, busy: false, sendable: true, ableAtCamp, multi ? 0 : cooldownLeftMin, c);
	}

	public static bool Resting(IDictionary<string, long> restBy, string memberId, long now)
	{
		if (restBy != null && memberId != null && restBy.TryGetValue(memberId, out var v))
		{
			return v > now;
		}
		return false;
	}

	public static bool Orphan(string memberId, IEnumerable<CrewFavourJob> jobs)
	{
		if (jobs != null)
		{
			return !jobs.Any((CrewFavourJob j) => j != null && j.Ids != null && j.Ids.Contains(memberId));
		}
		return true;
	}

	public static bool Migrate(CrewFavourJob legacy, List<CrewFavourJob> list)
	{
		if (legacy == null || list == null)
		{
			return false;
		}
		if (!list.Contains(legacy))
		{
			list.Add(legacy);
		}
		return true;
	}
}

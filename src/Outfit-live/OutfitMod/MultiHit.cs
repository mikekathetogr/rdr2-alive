using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class MultiHit
{
	public static int MaxOut(bool enabled, int max)
	{
		if (!enabled)
		{
			return 1;
		}
		return Math.Max(1, Math.Min(6, max));
	}

	public static string Why(bool enabled, int outNow, int maxOut, bool thisSquadOut, int ableAtCamp, long cooldownLeftMin, bool hasTargets, SquadHitCfg c)
	{
		if (!enabled)
		{
			return SquadHit.Why(enabled: false, busy: false, ableAtCamp, 0L, hasTargets, c);
		}
		if (thisSquadOut)
		{
			return "this squad is already out on a hit";
		}
		if (outNow >= maxOut)
		{
			if (maxOut != 1)
			{
				return outNow + " squads are out on hits already (max " + maxOut + ")";
			}
			return "a squad is already out on a hit";
		}
		return SquadHit.Why(enabled: true, busy: false, ableAtCamp, cooldownLeftMin, hasTargets, c);
	}

	public static bool SameTarget(SquadHitJob j, string kind, string key, string campId)
	{
		if (j != null && j.Kind == kind)
		{
			if (!(kind == "camp"))
			{
				return j.TargetKey == key;
			}
			return j.CampId == campId;
		}
		return false;
	}

	public static bool Migrate(SquadHitJob legacy, List<SquadHitJob> list)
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

	public static bool Orphan(string memberId, IEnumerable<SquadHitJob> jobs)
	{
		if (jobs != null)
		{
			return !jobs.Any((SquadHitJob j) => j != null && j.Ids != null && j.Ids.Contains(memberId));
		}
		return true;
	}

	public static long CooldownLeft(IDictionary<string, long> readyBy, string squadId, long legacyReadyMin, long now)
	{
		long r = legacyReadyMin;
		if (readyBy != null && squadId != null && readyBy.TryGetValue(squadId, out var v))
		{
			r = Math.Max(r, v);
		}
		return Math.Max(0L, r - now);
	}
}

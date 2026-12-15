using System;
using System.Collections.Generic;

namespace OutfitMod;

public static class CoverFirst
{
	public static bool Enabled = true;

	public static bool IsLiveEnemy(bool alive, bool human, bool armed, bool ours, bool captive, bool inCombatWithUs, bool rival, bool gunInHand)
	{
		if (!alive || !human || !armed || ours || captive)
		{
			return false;
		}
		if (!inCombatWithUs)
		{
			return rival && gunInHand;
		}
		return true;
	}

	public static int EnemyInSight(IEnumerable<(int ped, float dist)> enemies, float rangeM, Func<int, bool> clearLos)
	{
		if (enemies == null || clearLos == null)
		{
			return 0;
		}
		foreach (var e in enemies)
		{
			if (e.ped != 0 && !(e.dist > rangeM))
			{
				bool los = false;
				try
				{
					los = clearLos(e.ped);
				}
				catch
				{
					los = false;
				}
				if (los)
				{
					return e.ped;
				}
			}
		}
		return 0;
	}

	public static string Action(bool enabled, bool tieWhenIdle, bool coverWhenEnemySeen, bool enemySeen, bool fightOver)
	{
		if (enabled && enemySeen)
		{
			return GrabRules.ClaimAction(tieWhenIdle, coverWhenEnemySeen, enemySeen: true, fightOver: false);
		}
		return GrabRules.ClaimAction(tieWhenIdle, coverWhenEnemySeen, enemySeen, fightOver);
	}

	public static bool WalkToCover(bool enabled, bool enemySeen, float distM, float coverM)
	{
		if (distM > coverM)
		{
			return !(enabled && enemySeen);
		}
		return false;
	}

	public static string Why(bool enabled, bool enemySeen, bool fightOver)
	{
		if (!(enabled && enemySeen))
		{
			if (!fightOver)
			{
				if (!enemySeen)
				{
					return "nobody to shoot in view";
				}
				return "he sees an enemy";
			}
			return "fight over";
		}
		return "he sees a live enemy - covers from where he stands, no walk over, no tie";
	}
}

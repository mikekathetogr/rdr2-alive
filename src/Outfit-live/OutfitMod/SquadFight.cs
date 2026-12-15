using System;

namespace OutfitMod;

public static class SquadFight
{
	public enum Verdict
	{
		Continue,
		Won,
		Lost,
		Timeout,
		Abandoned
	}

	public static int Defenders(int rivalShare, bool camp, int min, int max)
	{
		int i = 3 + Math.Max(0, Math.Min(100, rivalShare)) / 25 + (camp ? 1 : 0);
		return Math.Max(min, Math.Min(max, i));
	}

	public static Verdict Step(int rivalsUp, int rivalsTotal, int oursUp, int oursTotal, long ageMs, long maxMs, float playerDist, float abandonM)
	{
		if (rivalsTotal <= 0 || oursTotal <= 0)
		{
			return Verdict.Timeout;
		}
		if (rivalsUp <= 0)
		{
			return Verdict.Won;
		}
		if (oursUp <= 0)
		{
			return Verdict.Lost;
		}
		if (playerDist > abandonM)
		{
			return Verdict.Abandoned;
		}
		if (ageMs >= maxMs)
		{
			return Verdict.Timeout;
		}
		return Verdict.Continue;
	}

	public static string Fate(bool dead, bool down, int health, int maxHealth)
	{
		if (dead)
		{
			return "dead";
		}
		if (down)
		{
			return "hurt";
		}
		if (maxHealth > 0 && health * 2 < maxHealth)
		{
			return "hurt";
		}
		return "ok";
	}

	public static bool RivalOut(bool exists, bool dead, bool down, float distFromCentre, float fleeM)
	{
		if (!(!exists || dead || down))
		{
			return distFromCentre > fleeM;
		}
		return true;
	}
}

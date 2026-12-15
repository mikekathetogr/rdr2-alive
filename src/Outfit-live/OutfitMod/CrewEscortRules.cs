using System;

namespace OutfitMod;

internal static class CrewEscortRules
{
	public static bool CaptiveOk(bool dead, bool woundsDown, bool tied, bool heldUp, bool isCrew, bool alreadyHeld, bool story)
	{
		if (dead || woundsDown || isCrew || alreadyHeld || story)
		{
			return false;
		}
		return tied || heldUp;
	}

	public static string CaptiveBlock(bool dead, bool woundsDown, bool tied, bool heldUp, bool isCrew, bool alreadyHeld, bool story)
	{
		if (dead)
		{
			return "he's dead";
		}
		if (woundsDown)
		{
			return "leave him, he's down";
		}
		if (story)
		{
			return "you can't take him";
		}
		if (isCrew)
		{
			return "that's one of yours";
		}
		if (alreadyHeld)
		{
			return "he's already held at camp";
		}
		if (!tied && !heldUp)
		{
			return "he isn't held up or tied";
		}
		return null;
	}

	public static string RiderBlock(bool exists, bool alive, bool woundsDown, bool mission, bool busy, bool campSet, bool noSlot, bool noCaptive)
	{
		if (!exists)
		{
			return "he isn't here";
		}
		if (!alive)
		{
			return "he's dead";
		}
		if (woundsDown)
		{
			return "he's down";
		}
		if (mission)
		{
			return "not during a mission";
		}
		if (busy)
		{
			return "he's busy";
		}
		if (!campSet)
		{
			return "set up camp first";
		}
		if (noSlot)
		{
			return "no free pole, cage or wagon";
		}
		if (noCaptive)
		{
			return "no held-up or tied man nearby";
		}
		return null;
	}

	public static bool Walk(float distM, float walkM)
	{
		if (distM <= walkM)
		{
			return distM >= 0f;
		}
		return false;
	}

	public static long Eta(long nowMin, float distM, float kmPerHour, int minMinutes)
	{
		double kph = (((double)kmPerHour < 0.5) ? 0.5 : ((double)kmPerHour));
		int floor = ((minMinutes < 1) ? 1 : minMinutes);
		long add = (long)Math.Round((double)distM / 1000.0 / kph * 60.0);
		if (add < floor)
		{
			add = floor;
		}
		if (nowMin <= 0)
		{
			return add;
		}
		return nowMin + add;
	}

	public static string PreferKind(bool cageOk, bool poleOk, bool wagonOk)
	{
		if (cageOk)
		{
			return "cage";
		}
		if (poleOk)
		{
			return "pole";
		}
		if (wagonOk)
		{
			return "wagon";
		}
		return null;
	}

	public static string StartSay(string rider, string captive, bool walk, string kind)
	{
		string r = (string.IsNullOrEmpty(rider) ? "Your man" : rider);
		string c = (string.IsNullOrEmpty(captive) ? "the prisoner" : captive);
		string where = ((kind == "cage") ? "the cage" : ((kind == "wagon") ? "the wagon" : "a pole"));
		if (walk)
		{
			return r + " is taking " + c + " to camp, to " + where + ".";
		}
		return r + " is taking " + c + " to camp. He'll have him in " + where + " shortly.";
	}

	public static string ArrivedSay(string rider, string captive, string kind)
	{
		string r = (string.IsNullOrEmpty(rider) ? "Your man" : rider);
		string c = (string.IsNullOrEmpty(captive) ? "the prisoner" : captive);
		string where = ((kind == "cage") ? "the cage" : ((kind == "wagon") ? "the wagon" : "a pole"));
		return r + " got " + c + " back to camp. He's in " + where + " now.";
	}

	public static string Status(string captive, long etaMin, long nowMin, bool walk)
	{
		string c = (string.IsNullOrEmpty(captive) ? "a prisoner" : captive);
		if (walk)
		{
			return "taking " + c + " to camp";
		}
		long left = etaMin - nowMin;
		if (left < 1)
		{
			left = 1L;
		}
		return "taking " + c + " to camp (" + left + " min)";
	}

	public static bool FlipToPaper(float walkedM, int elapsedMs, float flipM, int flipMs)
	{
		if (!(walkedM >= flipM))
		{
			return elapsedMs >= flipMs;
		}
		return true;
	}
}

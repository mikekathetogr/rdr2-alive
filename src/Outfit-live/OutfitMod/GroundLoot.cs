using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class GroundLoot
{
	public static bool Eligible(bool enabled, bool stdKit, int handedCount, bool busy, string mode)
	{
		if (enabled && !stdKit && handedCount == 0 && !busy)
		{
			return mode == "follow";
		}
		return false;
	}

	public static bool Quiet(int now, int lastCombat, int quietMs)
	{
		if (lastCombat != 0 && now - lastCombat >= quietMs)
		{
			return now - lastCombat < quietMs + 120000;
		}
		return false;
	}

	public static string Pick(string seenInHand, IEnumerable<string> onBody)
	{
		if (!string.IsNullOrEmpty(seenInHand) && DeathGuns.IsGun(seenInHand, takeBows: false))
		{
			return seenInHand;
		}
		return (onBody ?? new string[0]).FirstOrDefault((string g) => DeathGuns.IsGun(g, takeBows: false));
	}
}

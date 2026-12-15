namespace OutfitMod;

internal static class KillWho
{
	public static string Kind(bool isPlayer, bool crew, bool posted, string faction, bool isGang)
	{
		if (isPlayer)
		{
			return "you";
		}
		if (posted)
		{
			return "posted";
		}
		if (crew)
		{
			return "crew";
		}
		if (!string.IsNullOrEmpty(faction))
		{
			if (faction == "law" || faction == "lawmen")
			{
				return "law";
			}
			if (isGang)
			{
				return "nemesis";
			}
		}
		return "stranger";
	}

	public static string How(int src, int lastDamager)
	{
		if (src == 0)
		{
			if (lastDamager == 0)
			{
				return "unknown";
			}
			return "last_damager";
		}
		return "source_of_death";
	}

	public static string FirstOf(ShotBook b, int killer, int victim, int now)
	{
		if (b == null || !b.Active(now))
		{
			return "first shot: none seen";
		}
		int i = ((killer != 0) ? b.FirstShotOf(killer) : (-1));
		int v = b.FirstShotOf(victim);
		if (i < 0 && v < 0)
		{
			return "first shot: neither (opened by " + b.FirstKind + ")";
		}
		if (v < 0)
		{
			return "first shot: killer (victim never fired)";
		}
		if (i < 0)
		{
			return "first shot: victim (killer not seen firing)";
		}
		if (i > v)
		{
			return "first shot: victim";
		}
		return "first shot: killer";
	}

	public static string Hex(uint h)
	{
		return "0x" + h.ToString("X8");
	}
}

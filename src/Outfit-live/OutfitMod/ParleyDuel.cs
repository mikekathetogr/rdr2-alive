namespace OutfitMod;

internal static class ParleyDuel
{
	public static string Verdict(int hisHpPct, bool hisKo, int hisDownMs, bool hisFled, bool hisDead, int myHpPct, bool myDown, bool myDead, bool iDrewGun, bool heDrewGun, int elapsedMs, DuelCfg c)
	{
		if (myDead || myDown)
		{
			return "loss";
		}
		if (iDrewGun)
		{
			return "forfeit";
		}
		if (hisDead || hisKo || hisFled)
		{
			return "win";
		}
		if (heDrewGun)
		{
			return "dirty";
		}
		if (myHpPct <= c.LoseHpPct)
		{
			return "loss";
		}
		if (hisHpPct <= c.LoseHpPct || hisDownMs >= c.RagdollWinMs)
		{
			return "win";
		}
		if (elapsedMs >= c.TimeoutMs)
		{
			return "draw";
		}
		return null;
	}

	public static bool Won(string v)
	{
		if (!(v == "win"))
		{
			return v == "dirty";
		}
		return true;
	}

	public static bool Lost(string v)
	{
		if (!(v == "loss"))
		{
			return v == "forfeit";
		}
		return true;
	}

	public static int RespectDelta(string v, DuelCfg c)
	{
		if (!Won(v))
		{
			if (!Lost(v))
			{
				return 0;
			}
			return -c.LossRespect;
		}
		return c.WinRespect;
	}

	public static string Say(string v, string who)
	{
		string w = (string.IsNullOrEmpty(who) ? "He" : who);
		return v switch
		{
			"win" => w + " is beaten. Word of it will get round.", 
			"dirty" => w + " pulled iron in a fistfight. Nobody will forget that.", 
			"loss" => w + " put you down. That'll cost you.", 
			"forfeit" => "You went for your gun. The fight's over, and so is your word.", 
			_ => "You both back off. Nobody's won.", 
		};
	}

	public static string Why(bool handsUp, bool myArmedHand, bool mounted, bool cooldown, bool crewFighting)
	{
		if (handsUp)
		{
			return "his hands are up - there's no fight in that";
		}
		if (myArmedHand)
		{
			return "put your gun away first";
		}
		if (mounted)
		{
			return "get off your horse";
		}
		if (cooldown)
		{
			return "he's had enough for today";
		}
		if (crewFighting)
		{
			return "not while your crew is fighting";
		}
		return null;
	}
}

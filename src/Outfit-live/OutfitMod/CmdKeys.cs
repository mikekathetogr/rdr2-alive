using System.Collections.Generic;

namespace OutfitMod;

internal static class CmdKeys
{
	public static readonly CmdOrder[] ByDigit = new CmdOrder[10]
	{
		CmdOrder.Fists,
		CmdOrder.GoThere,
		CmdOrder.SendHome,
		CmdOrder.PostUp,
		CmdOrder.LootBodies,
		CmdOrder.CallPosse,
		CmdOrder.ShootTarget,
		CmdOrder.FollowMe,
		CmdOrder.HoldFire,
		CmdOrder.HoldHere
	};

	public static bool HostageRow;

	public static bool KillAll;

	public static int Priority;

	public const int MovedHoldHere = 10;

	public static bool HoldHereRow;

	public static bool HealRow;

	public static int HealChoice = 1;

	public const int HealDigit = 11;

	public static bool EscortRow;

	public const int EscortDigit = 12;

	public static bool TieAllRow;

	public const int TieAllDigit = 13;

	public static bool TargetRows;

	public static bool TgtEffFists;

	public static bool TgtCanTie;

	public static bool TgtCanTake;

	public static bool TgtExec;

	public static bool IsTarget(CmdOrder o)
	{
		if (o >= CmdOrder.TgtHoldUp)
		{
			return o <= CmdOrder.TgtAttack;
		}
		return false;
	}

	public static TgtKind TgtKindOf(CmdOrder o)
	{
		return (TgtKind)(o - 15);
	}

	public static CmdOrder FromDigit(int d)
	{
		if (TargetRows && TargetCmd.IsTargetDigit(d))
		{
			return (CmdOrder)(15 + (d - 20));
		}
		if (HostageRow)
		{
			switch (d)
			{
			case 9:
				return CmdOrder.CrewHostages;
			case 10:
				if (!HoldHereRow)
				{
					return CmdOrder.None;
				}
				return CmdOrder.HoldHere;
			}
		}
		if (HealRow && d == 11)
		{
			return CmdOrder.Heal;
		}
		if (EscortRow && d == 12)
		{
			return CmdOrder.TakeToCamp;
		}
		if (TieAllRow && d == 13)
		{
			return CmdOrder.TieAll;
		}
		if (d == 9 && !HoldHereRow)
		{
			return CmdOrder.None;
		}
		if (d < 0 || d > 9)
		{
			return CmdOrder.None;
		}
		return ByDigit[d];
	}

	public static int DigitOf(CmdOrder o)
	{
		if (IsTarget(o))
		{
			if (!TargetRows)
			{
				return -1;
			}
			return (int)(20 + (o - 15));
		}
		if (o == CmdOrder.HoldHere && !HoldHereRow)
		{
			return -1;
		}
		if (HostageRow)
		{
			switch (o)
			{
			case CmdOrder.CrewHostages:
				return 9;
			case CmdOrder.HoldHere:
				return 10;
			}
		}
		switch (o)
		{
		case CmdOrder.Heal:
			if (!HealRow)
			{
				return -1;
			}
			return 11;
		case CmdOrder.TakeToCamp:
			if (!EscortRow)
			{
				return -1;
			}
			return 12;
		case CmdOrder.TieAll:
			if (!TieAllRow)
			{
				return -1;
			}
			return 13;
		default:
		{
			for (int i = 1; i <= 9; i++)
			{
				if (ByDigit[i] == o)
				{
					return i;
				}
			}
			if (ByDigit[0] != o)
			{
				return -1;
			}
			return 0;
		}
		}
	}

	public static IEnumerable<int> LegendDigits()
	{
		if (TargetRows)
		{
			for (int t2 = 0; t2 < 7; t2++)
			{
				yield return 20 + t2;
			}
		}
		for (int t2 = 1; t2 <= 9; t2++)
		{
			if (t2 != 9 || HostageRow || HoldHereRow)
			{
				yield return t2;
			}
		}
		yield return 0;
		if (HostageRow && HoldHereRow)
		{
			yield return 10;
		}
		if (HealRow)
		{
			yield return 11;
		}
		if (EscortRow)
		{
			yield return 12;
		}
		if (TieAllRow)
		{
			yield return 13;
		}
	}

	public static string NumberTag(int d)
	{
		if (d < 0 || d > 9)
		{
			return "";
		}
		return "[" + d + "]";
	}

	public static string Label(CmdOrder o, bool holdFire, bool fists)
	{
		if (IsTarget(o))
		{
			return TargetCmd.Label(TgtKindOf(o), TgtEffFists, TgtCanTie, TgtCanTake, TgtExec);
		}
		switch (o)
		{
		case CmdOrder.GoThere:
			return "Go there";
		case CmdOrder.SendHome:
			return "Send home";
		case CmdOrder.PostUp:
			return "Post all here";
		case CmdOrder.LootBodies:
			return "Loot the area";
		case CmdOrder.CallPosse:
			return "Call posse";
		case CmdOrder.ShootTarget:
			return "Shoot target";
		case CmdOrder.FollowMe:
			return "Follow me";
		case CmdOrder.HoldFire:
			if (!holdFire)
			{
				return "Hold fire";
			}
			return "Weapons free";
		case CmdOrder.HoldHere:
			return "Hold here";
		case CmdOrder.Fists:
			if (!fists)
			{
				return "Fists only";
			}
			return "Guns back";
		case CmdOrder.CrewHostages:
			return CrewHostageRules.RowLabel(CrewHostageRules.Migrate(Priority, KillAll));
		case CmdOrder.Heal:
			return HealRules.RowLabel(HealChoice);
		case CmdOrder.TakeToCamp:
			return "Take hostages to camp";
		case CmdOrder.TieAll:
			return "Tie them all up";
		default:
			return "";
		}
	}

	public static string Ack(CmdOrder o, bool holdFireNow)
	{
		switch (o)
		{
		case CmdOrder.GoThere:
			return "Moving up.";
		case CmdOrder.SendHome:
			return "Heading back to camp.";
		case CmdOrder.PostUp:
			return "We'll hold this spot.";
		case CmdOrder.LootBodies:
			return "Checking the bodies.";
		case CmdOrder.ShootTarget:
			return "Taking the shot.";
		case CmdOrder.FollowMe:
			return "Right behind you.";
		case CmdOrder.HoldFire:
			if (!holdFireNow)
			{
				return "Weapons free.";
			}
			return "Holding fire.";
		case CmdOrder.HoldHere:
			return "Holding here.";
		case CmdOrder.CrewHostages:
			return CrewHostageRules.RowAck(CrewHostageRules.Migrate(Priority, KillAll));
		case CmdOrder.Heal:
			return HealRules.RowAck(HealChoice);
		case CmdOrder.TakeToCamp:
			return "We'll take them to camp.";
		case CmdOrder.TieAll:
			return "Your men will hogtie every surrendered or downed man nearby.";
		default:
			return null;
		}
	}

	public static string Speech(CmdOrder o)
	{
		return o switch
		{
			CmdOrder.GoThere => "GENERIC_YES", 
			CmdOrder.SendHome => "GENERIC_BYE", 
			CmdOrder.ShootTarget => "GENERIC_YES", 
			CmdOrder.None => null, 
			_ => "GENERIC_YES", 
		};
	}

	public static string Token(CmdOrder o)
	{
		if (IsTarget(o))
		{
			return TargetCmd.Token(TgtKindOf(o));
		}
		return o switch
		{
			CmdOrder.GoThere => "go_there", 
			CmdOrder.SendHome => "send_home", 
			CmdOrder.PostUp => "post_all", 
			CmdOrder.LootBodies => "loot_bodies", 
			CmdOrder.CallPosse => "call_posse", 
			CmdOrder.ShootTarget => "shoot_target", 
			CmdOrder.FollowMe => "follow_me", 
			CmdOrder.HoldFire => "hold_fire", 
			CmdOrder.HoldHere => "hold_here", 
			CmdOrder.Fists => "fists", 
			CmdOrder.CrewHostages => "crew_hostages", 
			CmdOrder.Heal => "heal_wounded", 
			CmdOrder.TakeToCamp => "take_to_camp", 
			CmdOrder.TieAll => "tie_all", 
			_ => "none", 
		};
	}
}

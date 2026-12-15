using System;

namespace OutfitMod;

internal static class TapHoldAll
{
	public enum Kind
	{
		Cycle,
		Squad,
		Action,
		Shoot
	}

	public enum Press
	{
		Wait,
		Tap,
		Hold
	}

	public const string HintCycle = "tap: next, hold: do it";

	public const string HintAction = "tap: preview, hold: do it";

	public const string HintShoot = "tap: preview, hold: arm / fire";

	public const string LogTap = "[F3TAP]";

	public const string LogHold = "[F3HOLD]";

	public static Kind KindOf(CmdOrder o, bool squadCycle)
	{
		switch (o)
		{
		case CmdOrder.HoldFire:
		case CmdOrder.Fists:
		case CmdOrder.CrewHostages:
		case CmdOrder.Heal:
			return Kind.Cycle;
		case CmdOrder.SendHome:
		case CmdOrder.CallPosse:
			if (!squadCycle)
			{
				return Kind.Action;
			}
			return Kind.Squad;
		case CmdOrder.ShootTarget:
			return Kind.Shoot;
		default:
			return Kind.Action;
		}
	}

	public static Press Judge(bool stillDown, int heldMs, int holdMs)
	{
		if (!stillDown)
		{
			if (heldMs < holdMs)
			{
				return Press.Tap;
			}
			return Press.Hold;
		}
		if (heldMs < holdMs)
		{
			return Press.Wait;
		}
		return Press.Hold;
	}

	public static bool StayOpen(bool on, Kind k)
	{
		if (on)
		{
			return k == Kind.Cycle;
		}
		return false;
	}

	public static bool ClosesMenu(bool autoClose, bool tapHold, bool rowNineStay, CmdOrder o, bool squadCycle)
	{
		if (StayOpen(tapHold, KindOf(o, squadCycle)))
		{
			return false;
		}
		return RowNine.ClosesMenu(autoClose, rowNineStay, o);
	}

	public static int CycleTap(int current, int pending, bool hasPending, Func<int, int> next)
	{
		return next(hasPending ? pending : current);
	}

	public static int CycleHoldValue(int current, int pending, bool hasPending)
	{
		if (!hasPending)
		{
			return current;
		}
		return pending;
	}

	public static string Hint(Kind k)
	{
		switch (k)
		{
		default:
			return "tap: preview, hold: do it";
		case Kind.Shoot:
			return "tap: preview, hold: arm / fire";
		case Kind.Cycle:
		case Kind.Squad:
			return "tap: next, hold: do it";
		}
	}

	public static string CycleRow(string active, string pending, bool pendingDiffers, string nextWords)
	{
		if (string.IsNullOrEmpty(active))
		{
			active = "";
		}
		if (pendingDiffers && !string.IsNullOrEmpty(pending))
		{
			return active + "  → " + pending + "  (tap: next, hold: do it)";
		}
		if (!string.IsNullOrEmpty(nextWords))
		{
			return active + "  (tap: next " + nextWords + ", hold: do it)";
		}
		return active + "  (tap: next, hold: do it)";
	}

	public static string ActionRow(string label)
	{
		return label + "  (tap: preview, hold: do it)";
	}

	public static string ShootRow(string label)
	{
		return label + "  (tap: preview, hold: arm / fire)";
	}

	public static string Foot(bool armed, bool on, bool squadCycle)
	{
		if (armed)
		{
			return CmdNav.Foot(armed: true);
		}
		if (!on)
		{
			if (!squadCycle)
			{
				return CmdNav.Foot(armed: false);
			}
			return CmdNav.FootCycle(armed: false);
		}
		return "Up/Down  -  tap: next, hold: do it  -  F3 / Esc close";
	}

	public static string ConfirmCycle(string words)
	{
		return "Now: " + words + ".";
	}

	public static float ExtraWidth(bool on)
	{
		if (!on)
		{
			return 0f;
		}
		return 0.14f;
	}
}

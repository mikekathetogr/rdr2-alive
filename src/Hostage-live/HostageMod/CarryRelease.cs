using System.Collections.Generic;

namespace HostageMod;

internal static class CarryRelease
{
	internal interface IPedOps
	{
		void BlockEvents(int ped, bool on);

		void KeepTask(int ped, bool on);

		void CombatAttr(int ped, int attr, bool on);

		void SetFlag(int ped, int flag, bool on);

		bool GetFlag(int ped, int flag);

		void FleeAttributesOff(int ped);
	}

	internal enum Exit
	{
		Keep,
		Forget,
		ReleaseAll
	}

	internal static readonly int[] SuppressFlagsOn = new int[6] { 113, 217, 111, 61, 230, 442 };

	internal static readonly int[] SuppressFlagsOff = new int[3] { 168, 178, 453 };

	internal static void ApplyHold(IPedOps o, int ped, Dictionary<int, bool[]> origOff)
	{
		o.BlockEvents(ped, on: true);
		o.FleeAttributesOff(ped);
		o.CombatAttr(ped, 17, on: false);
		o.CombatAttr(ped, 58, on: true);
		o.CombatAttr(ped, 78, on: true);
		o.KeepTask(ped, on: true);
		if (origOff != null && !origOff.ContainsKey(ped))
		{
			bool[] v = new bool[SuppressFlagsOff.Length];
			for (int i = 0; i < v.Length; i++)
			{
				try
				{
					v[i] = o.GetFlag(ped, SuppressFlagsOff[i]);
				}
				catch
				{
					v[i] = true;
				}
			}
			origOff[ped] = v;
		}
		int[] suppressFlagsOn = SuppressFlagsOn;
		foreach (int f2 in suppressFlagsOn)
		{
			o.SetFlag(ped, f2, on: true);
		}
		suppressFlagsOn = SuppressFlagsOff;
		foreach (int f in suppressFlagsOn)
		{
			o.SetFlag(ped, f, on: false);
		}
	}

	internal static void ReleaseAll(IPedOps o, int ped, Dictionary<int, bool[]> origOff)
	{
		try
		{
			o.BlockEvents(ped, on: false);
		}
		catch
		{
		}
		try
		{
			o.KeepTask(ped, on: false);
		}
		catch
		{
		}
		try
		{
			o.CombatAttr(ped, 58, on: false);
		}
		catch
		{
		}
		try
		{
			o.CombatAttr(ped, 78, on: false);
		}
		catch
		{
		}
		int[] suppressFlagsOn = SuppressFlagsOn;
		foreach (int f in suppressFlagsOn)
		{
			try
			{
				o.SetFlag(ped, f, on: false);
			}
			catch
			{
			}
		}
		bool[] v = null;
		if (origOff != null && origOff.TryGetValue(ped, out v))
		{
			origOff.Remove(ped);
		}
		for (int i = 0; i < SuppressFlagsOff.Length; i++)
		{
			try
			{
				o.SetFlag(ped, SuppressFlagsOff[i], v == null || v[i]);
			}
			catch
			{
			}
		}
	}

	internal static Exit SurrenderedExit(bool exists, bool dead, bool hostageOwned, bool woundsOut, bool carried)
	{
		if (!exists || hostageOwned)
		{
			return Exit.Forget;
		}
		if (dead || woundsOut || carried)
		{
			return Exit.ReleaseAll;
		}
		return Exit.Keep;
	}

	internal static bool CarriedState(int state)
	{
		if ((state < 4 || state > 9) && state != 11)
		{
			return state == 12;
		}
		return true;
	}

	internal static bool HandsOff(bool playerCarrying, int pedCarriableState, bool pedHasCarrier, bool pedDead)
	{
		if (!(playerCarrying || pedHasCarrier || pedDead))
		{
			return CarriedState(pedCarriableState);
		}
		return true;
	}

	internal static bool TieNativeMayBeOn(bool circleVisible, bool handsOff)
	{
		if (circleVisible)
		{
			return !handsOff;
		}
		return false;
	}

	internal static bool DownForLapse(string woundsBody, bool woundsCantStand, bool gameWrithe)
	{
		switch (woundsBody ?? "")
		{
		case "downed":
		case "writhing":
		case "unconscious":
		case "lfd":
		case "dead":
			return true;
		default:
			return woundsCantStand || gameWrithe;
		}
	}

	internal static bool EnemyLapse(bool enemy, float distM, float lapseM, bool down)
	{
		if (enemy && !down && lapseM > 0f)
		{
			return distM >= lapseM;
		}
		return false;
	}
}

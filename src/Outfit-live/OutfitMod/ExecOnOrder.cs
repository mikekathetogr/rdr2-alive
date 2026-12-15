using System;

namespace OutfitMod;

internal static class ExecOnOrder
{
	public enum Hold
	{
		Wait,
		Fire,
		Released
	}

	public static bool Enabled = true;

	public const int HoldMsDefault = 1200;

	public static int HoldMs = 1200;

	public const int ArmWindowMs = 6000;

	public const string LogTag = "[EXECORDER]";

	public const string HoldPrompt = "Hold to order the execution";

	public const string AttackLabel = "Execute him (hold)";

	public static int ClampHold(int ms)
	{
		return Math.Max(600, Math.Min(3000, ms));
	}

	public static int EffectiveArmWindowMs(int confirmWindowMs)
	{
		return Math.Max(confirmWindowMs, 6000);
	}

	public static string ArmSay(string name)
	{
		return "Hold to order the execution of " + name + " - keep the key down, Esc cancels.";
	}

	public static string RowArmed(string name)
	{
		return "Hold to order the execution: " + name;
	}

	public static string RowAim(string name, string dist)
	{
		return "Execute: " + name + " (" + dist + " m)  (hold to arm)";
	}

	public static string WorldArmed(string name)
	{
		return "Hold to order the execution: " + name;
	}

	public static string TooShortSay()
	{
		return "Hold to order the execution - keep the key down.";
	}

	public static string CancelSay(string why)
	{
		return "Execution order cancelled - " + why + ".";
	}

	public static bool Executable(bool onOrder, bool exists, bool human, bool dead, bool isPlayer, bool crew, bool woundsOut, bool attached, bool campCaptive, bool held)
	{
		if (!onOrder)
		{
			return ExecOrder.Executable(exists, human, dead, isPlayer, crew, woundsOut, attached, campCaptive, held);
		}
		return ExecOrder.Executable(exists, human, dead, isPlayer, crew, woundsOut, attached, campCaptive: false, held || campCaptive);
	}

	public static Hold Judge(bool keyDown, int heldMs, int needMs)
	{
		if (keyDown)
		{
			if (heldMs < needMs)
			{
				return Hold.Wait;
			}
			return Hold.Fire;
		}
		if (heldMs < needMs)
		{
			return Hold.Released;
		}
		return Hold.Fire;
	}

	public static string ArmCancelWhy(bool onOrder, bool stillExecutable, int armedTarget, int aimNow)
	{
		if (!onOrder)
		{
			return null;
		}
		if (!stillExecutable)
		{
			return "he is no longer held";
		}
		if (aimNow != 0 && aimNow != armedTarget)
		{
			return "the menu changed target";
		}
		return null;
	}

	public static string AttackBlock(bool down, bool effFists, int freeMen)
	{
		return TargetCmd.ExecAttackBlock(down, effFists, freeMen);
	}

	public static bool HoldOrderOk(bool heldPress, int targetAtKeyDown, int targetNow)
	{
		if (heldPress && targetAtKeyDown != 0)
		{
			return targetAtKeyDown == targetNow;
		}
		return false;
	}

	public static string CfgLine()
	{
		return "[EXECORDER] [Posse] ExecuteOnOrder=" + (Enabled ? "on" : "off") + ", hold " + HoldMs + " ms, camp captives " + (Enabled ? "orderable" : "protected");
	}
}

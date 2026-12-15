namespace HostageMod;

public static class HandsUpOrdersCore
{
	public static bool Enabled = true;

	public static bool PanelLeadCamp = true;

	public const int Fire = 0;

	public const int Tie = 1;

	public const int TooFar = 2;

	public const int Panel = 3;

	public const string StepCloserText = "Step closer to tie him.";

	public static bool TieOnly(bool on, bool handsUpTarget)
	{
		return on && handsUpTarget;
	}

	public static int OnHold(bool on, bool aliveTarget, bool alreadyHostage, bool handsUpTarget, bool close)
	{
		if (!on || !aliveTarget)
		{
			return 0;
		}
		if (alreadyHostage)
		{
			return 3;
		}
		if (!handsUpTarget)
		{
			return 0;
		}
		if (!close)
		{
			return 2;
		}
		return 1;
	}

	public static bool TapCycles(bool on, bool alreadyHostage)
	{
		return !(on && alreadyHostage);
	}

	public static string Caption(bool alreadyHostage, bool close)
	{
		if (!alreadyHostage)
		{
			if (!close)
			{
				return "Tie hands (step closer)";
			}
			return "Tie hands";
		}
		return "Orders";
	}

	public static string TiedText(string label)
	{
		return (string.IsNullOrEmpty(label) ? "Hostage" : label) + " tied. Hold G for his orders.";
	}
}

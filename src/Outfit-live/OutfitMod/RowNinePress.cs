namespace OutfitMod;

internal static class RowNinePress
{
	public static bool ApplyOnTap(bool rowNineStay, CmdOrder o)
	{
		if (rowNineStay)
		{
			return o == CmdOrder.CrewHostages;
		}
		return false;
	}

	public static bool HoldIsNoOp(bool rowNineStay, CmdOrder o)
	{
		return ApplyOnTap(rowNineStay, o);
	}

	public static bool UseStayLabel(bool rowNineStay, CmdOrder o)
	{
		return ApplyOnTap(rowNineStay, o);
	}

	public static bool ClosesMenu(bool autoClose, bool tapHold, bool rowNineStay, CmdOrder o, bool squadCycle)
	{
		if (ApplyOnTap(rowNineStay, o))
		{
			return false;
		}
		return TapHoldAll.ClosesMenu(autoClose, tapHold, rowNineStay, o, squadCycle);
	}
}

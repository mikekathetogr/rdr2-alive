using System.Collections.Generic;

namespace OutfitMod;

internal static class CmdPolicy
{
	public static readonly string[] QuickSelect = new string[8] { "INPUT_SELECT_QUICKSELECT_SIDEARMS_LEFT", "INPUT_SELECT_QUICKSELECT_DUALWIELD", "INPUT_SELECT_QUICKSELECT_SIDEARMS_RIGHT", "INPUT_SELECT_QUICKSELECT_UNARMED", "INPUT_SELECT_QUICKSELECT_MELEE_NO_UNARMED", "INPUT_SELECT_QUICKSELECT_SECONDARY_LONGARM", "INPUT_SELECT_QUICKSELECT_THROWN", "INPUT_SELECT_QUICKSELECT_PRIMARY_LONGARM" };

	public static bool UseCommandMode(bool radialUseCommandMode, string radialMode, bool commandMode)
	{
		if (!radialUseCommandMode || !commandMode)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(radialMode))
		{
			switch (radialMode.Trim().ToLowerInvariant())
			{
			case "wheel":
			case "radial":
			case "false":
			case "0":
			case "off":
				return false;
			}
		}
		return true;
	}

	public static List<string> ControlsOff(bool commandMode, bool blockFire)
	{
		List<string> i = new List<string>(QuickSelect);
		if (commandMode)
		{
			return i;
		}
		i.Insert(0, "INPUT_LOOK_UD");
		i.Insert(0, "INPUT_LOOK_LR");
		if (blockFire)
		{
			i.Add("INPUT_ATTACK");
			i.Add("INPUT_AIM");
		}
		return i;
	}
}

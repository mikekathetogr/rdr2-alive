using System;

namespace Favors.Game;

internal static class WoundsGuard
{
	public static bool BusPresent()
	{
		try
		{
			return AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") != null || AppDomain.CurrentDomain.GetData("WoundsMod.v1.HandsOff") != null;
		}
		catch
		{
			return false;
		}
	}

	public static string Status()
	{
		try
		{
			bool flag = AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") != null;
			bool flag2 = AppDomain.CurrentDomain.GetData("WoundsMod.v1.HandsOff") != null;
			if (flag && flag2)
			{
				return "present (BodyState + HandsOff)";
			}
			if (flag)
			{
				return "present (BodyState only)";
			}
			if (flag2)
			{
				return "present (HandsOff only)";
			}
			return "not seen this session";
		}
		catch
		{
			return "lookup failed";
		}
	}

	public static bool Dying(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			string text = (AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") as Func<int, string>)?.Invoke(ped);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			text = text.ToLowerInvariant();
			return text.IndexOf("dead", StringComparison.Ordinal) >= 0 || text.IndexOf("leftfordead", StringComparison.Ordinal) >= 0;
		}
		catch
		{
			return false;
		}
	}

	public static bool HandsOff(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("WoundsMod.v1.HandsOff") is Func<int, bool> func && func(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") is Func<int, string> func2))
			{
				return false;
			}
			string text = func2(ped);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			text = text.ToLowerInvariant();
			return text.IndexOf("dead", StringComparison.Ordinal) >= 0 || text.IndexOf("knock", StringComparison.Ordinal) >= 0 || text.IndexOf("unconscious", StringComparison.Ordinal) >= 0 || text.IndexOf("left-for-dead", StringComparison.Ordinal) >= 0 || text.IndexOf("leftfordead", StringComparison.Ordinal) >= 0;
		}
		catch
		{
			return false;
		}
	}
}

using System.Globalization;

namespace OutfitMod;

internal static class CapRules
{
	public const string SellMsg = "Word's spread — wait till tomorrow before selling another.";

	public const string RansomMsg = "Word's spread — wait till tomorrow before ransoming another.";

	public static CapKind KindOf(string dealKind)
	{
		if (string.IsNullOrEmpty(dealKind))
		{
			return CapKind.None;
		}
		switch (dealKind.Trim().ToLowerInvariant())
		{
		case "ransom":
			return CapKind.Ransom;
		case "sheriff":
		case "rival":
		case "skinners":
			return CapKind.Sale;
		default:
			return CapKind.None;
		}
	}

	public static bool Roll(Save0780 s, long day)
	{
		if (s == null || day <= 0 || s.CapDay == day)
		{
			return false;
		}
		s.CapDay = day;
		s.RansomsToday = 0;
		s.SalesToday = 0;
		return true;
	}

	public static bool Allowed(Save0780 s, long day, CapKind k, int ransomCap, int sellCap)
	{
		if (s == null || k == CapKind.None)
		{
			return true;
		}
		Roll(s, day);
		if (k == CapKind.Ransom)
		{
			if (ransomCap > 0)
			{
				return s.RansomsToday < ransomCap;
			}
			return true;
		}
		if (sellCap > 0)
		{
			return s.SalesToday < sellCap;
		}
		return true;
	}

	public static void Count(Save0780 s, long day, CapKind k)
	{
		if (s != null && k != 0)
		{
			Roll(s, day);
			if (k == CapKind.Ransom)
			{
				s.RansomsToday++;
			}
			else
			{
				s.SalesToday++;
			}
		}
	}

	public static string Msg(CapKind k)
	{
		if (k != CapKind.Ransom)
		{
			return "Word's spread — wait till tomorrow before selling another.";
		}
		return "Word's spread — wait till tomorrow before ransoming another.";
	}

	public static string Status(Save0780 s, long day, int ransomCap, int sellCap)
	{
		int r = 0;
		int x = 0;
		if (s != null && s.CapDay == day)
		{
			r = s.RansomsToday;
			x = s.SalesToday;
		}
		return "Ransoms today " + r + "/" + ((ransomCap <= 0) ? "-" : ransomCap.ToString(CultureInfo.InvariantCulture)) + "    Captive sales today " + x + "/" + ((sellCap <= 0) ? "-" : sellCap.ToString(CultureInfo.InvariantCulture));
	}
}

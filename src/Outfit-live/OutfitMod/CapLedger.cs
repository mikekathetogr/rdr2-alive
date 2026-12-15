using System.Globalization;

namespace OutfitMod;

internal static class CapLedger
{
	public static string LedgerLine(Save0780 s, long day, int ransomCap, int sellCap)
	{
		int r = 0;
		int x = 0;
		if (s != null && s.CapDay == day)
		{
			r = s.RansomsToday;
			x = s.SalesToday;
		}
		string a = ((r > 0) ? ("Ransoms today " + r + "/" + ((ransomCap <= 0) ? "-" : ransomCap.ToString(CultureInfo.InvariantCulture))) : null);
		string b = ((x > 0) ? ("Captive sales today " + x + "/" + ((sellCap <= 0) ? "-" : sellCap.ToString(CultureInfo.InvariantCulture))) : null);
		if (a == null && b == null)
		{
			return null;
		}
		if (a == null)
		{
			return b;
		}
		if (b == null)
		{
			return a;
		}
		return a + "    " + b;
	}
}

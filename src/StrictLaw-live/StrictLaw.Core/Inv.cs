using System.Globalization;

namespace StrictLaw.Core;

internal static class Inv
{
	public static string S(int n)
	{
		return n.ToString(CultureInfo.InvariantCulture);
	}

	public static string S(long n)
	{
		return n.ToString(CultureInfo.InvariantCulture);
	}
}

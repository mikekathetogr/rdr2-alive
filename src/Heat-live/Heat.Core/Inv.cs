using System.Globalization;

namespace Heat.Core;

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

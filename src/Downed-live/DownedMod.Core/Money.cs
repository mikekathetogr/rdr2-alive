using System;
using System.Globalization;

namespace DownedMod.Core;

public static class Money
{
	public static void Charge(int cashCents, int billCents, bool allowDebt, out int takeCents, out int debtCents)
	{
		cashCents = Math.Max(0, cashCents);
		billCents = Math.Max(0, billCents);
		takeCents = Math.Min(cashCents, billCents);
		debtCents = (allowDebt ? (billCents - takeCents) : 0);
	}

	public static int Percent(int cashCents, int percent)
	{
		return (int)((long)Math.Max(0, cashCents) * (long)Math.Max(0, Math.Min(100, percent)) / 100);
	}

	public static string Dollars(int cents)
	{
		return "$" + (cents / 100).ToString(CultureInfo.InvariantCulture) + "." + Math.Abs(cents % 100).ToString("00", CultureInfo.InvariantCulture);
	}
}

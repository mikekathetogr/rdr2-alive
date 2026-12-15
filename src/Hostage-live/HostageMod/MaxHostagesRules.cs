using System.Collections.Generic;
using System.Globalization;

namespace HostageMod;

public static class MaxHostagesRules
{
	public const int Default = 12;

	public const int Ceiling = 24;

	public const int Min = 1;

	public const int RaisedDefault = 24;

	public const int RaisedCeiling = 40;

	public static bool RaiseCeiling;

	public const int OldHardCap = 3;

	public static int DefaultNow
	{
		get
		{
			if (!RaiseCeiling)
			{
				return 12;
			}
			return 24;
		}
	}

	public static int CeilingNow
	{
		get
		{
			if (!RaiseCeiling)
			{
				return 24;
			}
			return 40;
		}
	}

	public static int Band(int active)
	{
		if (active < 30)
		{
			if (active < 20)
			{
				if (active < 12)
				{
					return 0;
				}
				return 12;
			}
			return 20;
		}
		return 30;
	}

	public static string CapLine(int active, int max, double avgMs, double worstMs, long frames)
	{
		return "[CAP] active hostages up to " + active + " of " + max + " (band >= " + Band(active) + "): Hostage tick avg " + avgMs.ToString("0.000", CultureInfo.InvariantCulture) + " ms, worst " + worstMs.ToString("0.0", CultureInfo.InvariantCulture) + " ms over " + frames + " frames (ceiling " + CeilingNow + ", RaiseCeiling=" + RaiseCeiling + ")";
	}

	public static int Clamp(int raw)
	{
		if (raw < 1)
		{
			return 1;
		}
		if (raw > CeilingNow)
		{
			return CeilingNow;
		}
		return raw;
	}

	public static int Resolve(int? hostageSection, int? generalSection)
	{
		if (hostageSection.HasValue)
		{
			return Clamp(hostageSection.Value);
		}
		if (generalSection.HasValue && generalSection.Value != 3)
		{
			return Clamp(generalSection.Value);
		}
		return DefaultNow;
	}

	public static int NextIndex(ICollection<int> used, int max)
	{
		int cap = Clamp(max);
		for (int i = 1; i <= cap; i++)
		{
			if (used == null || !used.Contains(i))
			{
				return i;
			}
		}
		return 0;
	}
}

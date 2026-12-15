using System;
using System.Collections.Generic;

namespace Favors.Core;

internal sealed class WorldSnap
{
	public int Day;

	public string Date = "";

	public string Owner = "";

	public string Town = "Valentine";

	public string Control = "";

	public readonly Dictionary<string, int> Influence = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	public bool BusUp;

	public string BusError = "";

	public bool Contested
	{
		get
		{
			if (string.IsNullOrEmpty(Control))
			{
				return RisingFactions() >= 2;
			}
			return false;
		}
	}

	public int Get(string faction)
	{
		if (!Influence.TryGetValue(faction, out var value))
		{
			return 0;
		}
		return value;
	}

	public int RisingFactions()
	{
		int num = 0;
		foreach (KeyValuePair<string, int> item in Influence)
		{
			if (item.Value > 0)
			{
				num++;
			}
		}
		return num;
	}

	public string TopRival()
	{
		string result = "";
		int num = 0;
		foreach (KeyValuePair<string, int> item in Influence)
		{
			if (!IsYou(item.Key) && item.Value > num)
			{
				num = item.Value;
				result = item.Key;
			}
		}
		return result;
	}

	public static bool IsYou(string f)
	{
		if (string.IsNullOrEmpty(f))
		{
			return false;
		}
		if (!f.Equals("vdl", StringComparison.OrdinalIgnoreCase) && !f.Equals("you", StringComparison.OrdinalIgnoreCase))
		{
			return f.Equals("player", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}

using System.Collections.Generic;

namespace OutfitMod;

internal static class SquadCycle
{
	public enum Press
	{
		Wait,
		Tap,
		Hold
	}

	public static readonly string[] Letters = new string[3] { "A", "B", "C" };

	public static List<string> Targets(IList<string> squads)
	{
		List<string> L = new List<string>();
		if (squads != null)
		{
			for (int i = 0; i < squads.Count; i++)
			{
				if (L.Count >= 3)
				{
					break;
				}
				if (!string.IsNullOrEmpty(squads[i]))
				{
					L.Add(squads[i]);
				}
			}
		}
		L.Add("All");
		if (CallTier.On)
		{
			L.Add("Red alert");
		}
		return L;
	}

	public static int Next(int idx, int count)
	{
		if (count > 0)
		{
			return (idx + 1) % count;
		}
		return 0;
	}

	public static string Name(IList<string> targets, int idx)
	{
		if (targets == null || targets.Count == 0)
		{
			if (!CallTier.On)
			{
				return "All";
			}
			return "Call all (reserves)";
		}
		if (idx < 0 || idx >= targets.Count)
		{
			idx = 0;
		}
		string t = targets[idx];
		if (t == "All")
		{
			if (!CallTier.On)
			{
				return "All";
			}
			return "Call all (reserves)";
		}
		if (t == "Red alert")
		{
			return "Red alert";
		}
		return "Squad " + Letters[idx] + " (" + t + ")";
	}

	public static Press Judge(bool stillDown, int heldMs, int holdMs)
	{
		if (!stillDown)
		{
			if (heldMs < holdMs)
			{
				return Press.Tap;
			}
			return Press.Hold;
		}
		if (heldMs < holdMs)
		{
			return Press.Wait;
		}
		return Press.Hold;
	}
}

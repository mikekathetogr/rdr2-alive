using System.Collections.Generic;

namespace OutfitMod;

internal static class Transport0911
{
	public const string Tag = "take him to camp";

	public static string Label(string rider, string why)
	{
		if (why != null)
		{
			return "Take him to camp (" + why + ")|0";
		}
		return "Have " + rider + " take him to camp|1";
	}

	public static string[] Append(string[] baseOpts, string opt)
	{
		if (opt == null)
		{
			return baseOpts;
		}
		List<string> i = new List<string>();
		if (baseOpts != null)
		{
			i.AddRange(baseOpts);
		}
		i.Add(opt);
		return i.ToArray();
	}

	public static bool IsOurs(int idx, int baseCount, bool offered)
	{
		if (offered)
		{
			return idx == baseCount;
		}
		return false;
	}

	public static int PickNearest(IList<float> dist, IList<string> why, float maxM)
	{
		int best = -1;
		float bd = float.MaxValue;
		for (int i = 0; i < dist.Count; i++)
		{
			if (why[i] == null && dist[i] <= maxM && dist[i] < bd)
			{
				bd = dist[i];
				best = i;
			}
		}
		return best;
	}
}

using System.Collections.Generic;

namespace OutfitMod;

internal static class GoCampRules
{
	public enum Load
	{
		None,
		Body,
		Tied,
		HandsUp
	}

	public enum Trip
	{
		Go,
		Arrived,
		Paper,
		Lost,
		Timeout
	}

	public const string All = "All riders";

	public static string NextWho(string cur, IList<string> squadsRiding)
	{
		List<string> list = new List<string> { "All riders" };
		if (squadsRiding != null)
		{
			foreach (string s in squadsRiding)
			{
				if (!string.IsNullOrEmpty(s) && !list.Contains(s))
				{
					list.Add(s);
				}
			}
		}
		int i = list.IndexOf(cur ?? "All riders");
		return list[(i + 1 + list.Count) % list.Count];
	}

	public static string ValidWho(string cur, IList<string> squadsRiding)
	{
		if (!(cur == "All riders") && (squadsRiding == null || !squadsRiding.Contains(cur)))
		{
			return "All riders";
		}
		return cur;
	}

	public static bool Goes(string who, string squadOfMan)
	{
		if (!(who == "All riders"))
		{
			if (squadOfMan != null)
			{
				return squadOfMan == who;
			}
			return false;
		}
		return true;
	}

	public static string BodyWhy(bool valid, bool buried, bool attached, bool carriedByYou, bool woundsHandsOff, float toYouM, float rangeM, bool atCampAlready)
	{
		if (!valid)
		{
			return "body gone";
		}
		if (buried)
		{
			return "already buried";
		}
		if (carriedByYou)
		{
			return "you are carrying him";
		}
		if (attached)
		{
			return "on a horse / being carried";
		}
		if (woundsHandsOff)
		{
			return "Wounds still has him";
		}
		if (atCampAlready)
		{
			return "already at camp";
		}
		if (toYouM > rangeM)
		{
			return "too far from you";
		}
		return null;
	}

	public static Load HostageLoad(bool captiveOk, bool tied, bool carriedByYou, bool attached, bool campOwns, float toYouM, float rangeM)
	{
		if (!captiveOk || carriedByYou || attached || campOwns || toYouM > rangeM)
		{
			return Load.None;
		}
		if (!tied)
		{
			return Load.HandsUp;
		}
		return Load.Tied;
	}

	public static int[] Assign(IList<float[]> manToLoadM)
	{
		if (manToLoadM == null)
		{
			return new int[0];
		}
		HashSet<int> used = new HashSet<int>();
		int[] r = new int[manToLoadM.Count];
		for (int i = 0; i < manToLoadM.Count; i++)
		{
			int best = -1;
			float bd = float.MaxValue;
			float[] row = manToLoadM[i];
			int j = 0;
			while (row != null && j < row.Length)
			{
				if (!used.Contains(j) && row[j] < bd)
				{
					bd = row[j];
					best = j;
				}
				j++;
			}
			r[i] = best;
			if (best >= 0)
			{
				used.Add(best);
			}
		}
		return r;
	}

	public static Trip Step(float riderToCampM, float riderToYouM, bool riderSeen, bool loadHeld, int ageMs, float arriveM, float paperM, int timeoutMs)
	{
		if (!loadHeld)
		{
			return Trip.Lost;
		}
		if (riderToCampM <= arriveM)
		{
			return Trip.Arrived;
		}
		if (riderToYouM > paperM && !riderSeen)
		{
			return Trip.Paper;
		}
		if (ageMs > timeoutMs)
		{
			return Trip.Timeout;
		}
		return Trip.Go;
	}

	public static bool Held(int carrierPed, int carrierMount, int rider, int horse, int carriableState)
	{
		if ((rider == 0 || carrierPed != rider) && (horse == 0 || carrierMount != horse) && carriableState != 4 && carriableState != 8)
		{
			return carriableState == 9;
		}
		return true;
	}

	public static string RowDetail(int riders, int bodies, int tied, int handsUp, bool carryOn)
	{
		if (riders == 0)
		{
			return "nobody riding";
		}
		string s = riders + ((riders == 1) ? " man" : " men");
		if (!carryOn)
		{
			return s + ", carrying nothing";
		}
		List<string> bits = new List<string>();
		if (bodies > 0)
		{
			bits.Add(bodies + " fallen");
		}
		if (tied + handsUp > 0)
		{
			bits.Add(tied + handsUp + " hostage" + ((tied + handsUp == 1) ? "" : "s"));
		}
		return s + ((bits.Count == 0) ? "" : (", bringing " + string.Join(" + ", bits)));
	}
}

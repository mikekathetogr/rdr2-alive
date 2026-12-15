using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class BurialRules
{
	public static readonly string[] WordsLabels = new string[2] { "Say a few words", "Say a prayer" };

	private static readonly string[] CrewWords = new string[3] { "{0} rode with us. He's done riding now. Rest easy, brother.", "We'll keep your place by the fire, {0}. Rest easy.", "{0} was one of us. Nobody forgets that." };

	private static readonly string[] StrangerWords = new string[3] { "I didn't know you, friend. Rest easy all the same.", "Whoever you were, it's over now. Rest.", "Nobody should lie out in the open. Rest easy." };

	private static readonly string[] Prayers = new string[2] { "Lord, take this soul and give him the peace he didn't find here. Amen.", "Ashes to ashes, dust to dust. Rest in peace. Amen." };

	public static bool VanillaBusy(int carryState)
	{
		if (carryState != 4 && carryState != 5 && carryState != 6 && carryState != 7 && carryState != 8 && carryState != 9)
		{
			return carryState == 12;
		}
		return true;
	}

	public static bool InGrave(float dx, float dy, float dz, float dropM)
	{
		if (dx * dx + dy * dy <= dropM * dropM)
		{
			return Math.Abs(dz) <= 1.6f;
		}
		return false;
	}

	public static string NotBuryable(bool exists, bool isPed, bool human, bool dead, bool isPlayer, string pulse)
	{
		if (!exists)
		{
			return "the body is gone";
		}
		if (!isPed || !human)
		{
			return "not a man";
		}
		if (isPlayer)
		{
			return "that's you";
		}
		if (!dead)
		{
			return "he's still alive";
		}
		if (pulse == "no-pulse" || pulse == "downed")
		{
			return "Wounds may still bring him back";
		}
		return null;
	}

	public static bool FlatEnough(float centre, IList<float> probes, float maxDiff)
	{
		if (float.IsNaN(centre) || probes == null)
		{
			return false;
		}
		float lo = centre;
		float hi = centre;
		foreach (float z in probes)
		{
			if (float.IsNaN(z))
			{
				return false;
			}
			lo = Math.Min(lo, z);
			hi = Math.Max(hi, z);
		}
		return hi - lo <= maxDiff;
	}

	public static List<string> BodyLabels(string crewName, bool campSet)
	{
		List<string> L = new List<string>();
		if (string.IsNullOrEmpty(crewName))
		{
			L.Add("Dig a grave here");
			return L;
		}
		L.Add("Dig a grave here for " + crewName);
		if (campSet)
		{
			L.Add("Bury " + crewName + " at camp");
		}
		return L;
	}

	public static string Line(int pick, bool crew, string name, int seed)
	{
		int s = Math.Abs(seed);
		if (pick == 1)
		{
			return Prayers[s % Prayers.Length];
		}
		if (crew && !string.IsNullOrEmpty(name))
		{
			return string.Format(CrewWords[s % CrewWords.Length], name);
		}
		return StrangerWords[s % StrangerWords.Length];
	}

	public static int WordsGain(bool crew, bool alreadySaid, int crewGain, int strangerGain)
	{
		if (!alreadySaid)
		{
			return Math.Max(0, crew ? crewGain : strangerGain);
		}
		return 0;
	}

	public static void Trim<T>(List<T> list, int keep)
	{
		if (list != null)
		{
			keep = Math.Max(1, keep);
			while (list.Count > keep)
			{
				list.RemoveAt(0);
			}
		}
	}

	public static string WhyNoDig(bool enabled, bool busy, bool campFuneral, bool mounted, bool carrying, bool fighting, bool mission, bool inWater, bool inside)
	{
		if (!enabled)
		{
			return "burials are off (BurialEnabled=false)";
		}
		if (busy)
		{
			return "you already have a grave going";
		}
		if (campFuneral)
		{
			return "a burial at camp is going on";
		}
		if (mounted)
		{
			return "get off your horse first";
		}
		if (carrying)
		{
			return "put him down first";
		}
		if (fighting)
		{
			return "finish the fight first";
		}
		if (mission)
		{
			return "not during a mission";
		}
		if (inWater)
		{
			return "not in the water";
		}
		if (inside)
		{
			return "not indoors";
		}
		return null;
	}
}

using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class Letters07433
{
	public enum Want
	{
		None,
		Grace,
		NemesisThere,
		Spawn
	}

	public static bool NoteKeyByText = true;

	public static bool FromLetters = true;

	public static bool DoneKeyByPlace = true;

	public static float TriggerM = 150f;

	public static float NemCheckM = 150f;

	public static int GraceMs = 20000;

	public static double StaleDays = 3.0;

	public const string SitePrefix = "ltr:";

	public static readonly string[] Targets = new string[6] { "a pay wagon", "a supply cart", "a stash house", "a horse buyer", "a lieutenant's card game", "an ammunition drop" };

	public static string Hash8(string text)
	{
		uint h = 2166136261u;
		string text2 = text ?? "";
		foreach (char c in text2)
		{
			h ^= c;
			h *= 16777619;
		}
		return h.ToString("x8");
	}

	public static string NoteKey(string heatId, string text)
	{
		if (!NoteKeyByText)
		{
			return "note:" + heatId;
		}
		return "note:" + heatId + "#" + Hash8(text);
	}

	public static bool SameNote(string recId, string recText, string heatId, string text)
	{
		if (recId == null)
		{
			return false;
		}
		if (!NoteKeyByText)
		{
			return recId == "note:" + heatId;
		}
		if (!(recId == NoteKey(heatId, text)))
		{
			if (recId == "note:" + heatId)
			{
				return string.Equals(recText, text, StringComparison.Ordinal);
			}
			return false;
		}
		return true;
	}

	public static string DoneKey(string id, float x, float y)
	{
		if (!DoneKeyByPlace)
		{
			return id;
		}
		return id + "@" + (int)Math.Round(x) + "," + (int)Math.Round(y);
	}

	public static string SiteId(string letterId)
	{
		return "ltr:" + letterId;
	}

	public static bool IsLetterSite(string tipId)
	{
		return tipId?.StartsWith("ltr:", StringComparison.Ordinal) ?? false;
	}

	public static string HeatName(string id)
	{
		string text = (id ?? "").ToLowerInvariant();
		if (!(text == "laramie"))
		{
			if (text == "odriscoll")
			{
				return "O'Driscolls";
			}
			if (!string.IsNullOrEmpty(id))
			{
				return char.ToUpperInvariant(id[0]) + id.Substring(1);
			}
			return null;
		}
		return "Laramie";
	}

	public static string GangIn(string text, IEnumerable<KeyValuePair<string, string>> idToName)
	{
		if (string.IsNullOrEmpty(text) || idToName == null)
		{
			return null;
		}
		string best = null;
		int at = int.MaxValue;
		int len = 0;
		foreach (KeyValuePair<string, string> kv in idToName)
		{
			string[] array = new string[3]
			{
				kv.Value,
				HeatName(kv.Key),
				kv.Key
			};
			foreach (string j in array)
			{
				if (!string.IsNullOrEmpty(j) && j.Length >= 3)
				{
					int i = text.IndexOf(j, StringComparison.OrdinalIgnoreCase);
					if (i >= 0 && (i < at || (i == at && j.Length > len)))
					{
						at = i;
						len = j.Length;
						best = kv.Key;
					}
				}
			}
		}
		return best;
	}

	public static string TargetIn(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string[] targets = Targets;
		foreach (string t in targets)
		{
			if (text.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return t;
			}
		}
		return null;
	}

	public static bool Stale(long gotMin, long nowMin)
	{
		if (StaleDays > 0.0 && gotMin > 0)
		{
			return nowMin - gotMin > (long)(StaleDays * 1440.0);
		}
		return false;
	}

	public static Want Decide(bool on, float dist, int nemMen, int nearMs)
	{
		if (!on || float.IsNaN(dist) || dist > TriggerM)
		{
			return Want.None;
		}
		if (nemMen > 0)
		{
			return Want.NemesisThere;
		}
		if (nearMs < GraceMs)
		{
			return Want.Grace;
		}
		return Want.Spawn;
	}

	public static string CfgLine()
	{
		return "[LETTERSITE] cfg [Letters] NoteKeyByText=" + NoteKeyByText + " [TipSites] FromLetters=" + FromLetters + " DoneKeyByPlace=" + DoneKeyByPlace + " LetterStaleDays=" + StaleDays + " (trigger " + (int)TriggerM + " m, grace " + GraceMs / 1000 + " s)";
	}
}

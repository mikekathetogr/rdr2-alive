using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TestBench;

internal static class DespawnCore
{
	public sealed class Rec
	{
		public string Session;

		public int Ped;

		public uint Model;

		public float X;

		public float Y;

		public float Z;

		public string Utc;

		public bool Seen;

		public int Age;
	}

	public enum Verdict
	{
		Remove,
		SkipGone,
		SkipDead,
		SkipPlayer,
		SkipNotHuman,
		SkipRealCrew,
		SkipOutfitCaptive,
		SkipNotTest,
		SkipNotBound
	}

	public sealed class Facts
	{
		public bool Exists;

		public bool Dead;

		public bool Player;

		public bool Human;

		public bool ThisSession;

		public bool OldMatch;

		public bool Picked;

		public bool Bound;

		public int Member;

		public bool OutfitCaptive;
	}

	public static bool Enabled = true;

	public static bool OldSessions = true;

	public static float MatchM = 3f;

	public static int MaxPerRun = 40;

	public static int ConfirmMs = 10000;

	public static int RegCap = 300;

	public static bool AutoOnLoad = true;

	public static int AutoDelayMs = 20000;

	public static int AutoEveryMs = 30000;

	public static int AutoTries = 10;

	public static float PickRangeM = 25f;

	public const string FileName = "TestBench-spawns.txt";

	public const string Tag = "[DESPAWN]";

	public static void LoadKv(Dictionary<string, string> kv)
	{
		B("Enabled", ref Enabled);
		B("OldSessions", ref OldSessions);
		B("AutoOnLoad", ref AutoOnLoad);
		I("AutoDelayMs", 5000, 120000, ref AutoDelayMs);
		I("AutoEveryMs", 10000, 300000, ref AutoEveryMs);
		I("AutoTries", 1, 30, ref AutoTries);
		F("MatchM", 1f, 10f, ref MatchM);
		F("PickRangeM", 5f, 60f, ref PickRangeM);
		I("MaxPerRun", 1, 80, ref MaxPerRun);
		I("RegistryMax", 50, 1000, ref RegCap);
		int v2 = ConfirmMs / 1000;
		I("ConfirmSec", 3, 30, ref v2);
		ConfirmMs = v2 * 1000;
		bool B(string k, ref bool v)
		{
			if (kv.TryGetValue("Despawn." + k, out var value3) && bool.TryParse(value3, out var result3))
			{
				v = result3;
				return true;
			}
			return false;
		}
		float F(string k, float lo, float hi, ref float v)
		{
			if (kv.TryGetValue("Despawn." + k, out var value) && float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				v = Math.Max(lo, Math.Min(hi, result));
			}
			return v;
		}
		int I(string k, int lo, int hi, ref int v)
		{
			if (kv.TryGetValue("Despawn." + k, out var value2) && int.TryParse(value2, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				v = Math.Max(lo, Math.Min(hi, result2));
			}
			return v;
		}
	}

	public static string FormatRec(Rec r)
	{
		return string.Join("|", "v1", r.Session, r.Ped.ToString(CultureInfo.InvariantCulture), r.Model.ToString(CultureInfo.InvariantCulture), r.X.ToString("0.00", CultureInfo.InvariantCulture), r.Y.ToString("0.00", CultureInfo.InvariantCulture), r.Z.ToString("0.00", CultureInfo.InvariantCulture), r.Utc ?? "");
	}

	public static Rec ParseRec(string line)
	{
		if (string.IsNullOrWhiteSpace(line))
		{
			return null;
		}
		string[] array = line.Trim().Split('|');
		if (array.Length < 8 || array[0] != "v1")
		{
			return null;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		if (!int.TryParse(array[2], NumberStyles.Integer, invariantCulture, out var result) || !uint.TryParse(array[3], NumberStyles.Integer, invariantCulture, out var result2))
		{
			return null;
		}
		if (!float.TryParse(array[4], NumberStyles.Float, invariantCulture, out var result3) || !float.TryParse(array[5], NumberStyles.Float, invariantCulture, out var result4) || !float.TryParse(array[6], NumberStyles.Float, invariantCulture, out var result5))
		{
			return null;
		}
		if (string.IsNullOrEmpty(array[1]))
		{
			return null;
		}
		return new Rec
		{
			Session = array[1],
			Ped = result,
			Model = result2,
			X = result3,
			Y = result4,
			Z = result5,
			Utc = array[7]
		};
	}

	public static List<Rec> ParseAll(IEnumerable<string> lines, int cap)
	{
		List<Rec> list = new List<Rec>();
		foreach (string item in lines ?? new string[0])
		{
			Rec rec = ParseRec(item);
			if (rec != null)
			{
				list.Add(rec);
			}
		}
		int num = Math.Max(1, cap);
		if (list.Count <= num)
		{
			return list;
		}
		return list.Skip(list.Count - num).ToList();
	}

	public static string NewSession()
	{
		return Guid.NewGuid().ToString("N").Substring(0, 8);
	}

	public static float Dist2D(float ax, float ay, float bx, float by)
	{
		return (float)Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
	}

	public static Rec OldMatch(IEnumerable<Rec> recs, string session, uint model, float x, float y, float z)
	{
		Rec result = null;
		float num = float.MaxValue;
		foreach (Rec item in recs ?? new Rec[0])
		{
			if (item != null && !(item.Session == session) && item.Model == model && model != 0)
			{
				float num2 = Dist2D(item.X, item.Y, x, y);
				if (!(num2 > MatchM) && !(Math.Abs(item.Z - z) > 4f) && num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	public static Verdict Decide(Facts f)
	{
		if (f == null || !f.Exists)
		{
			return Verdict.SkipGone;
		}
		if (f.Player)
		{
			return Verdict.SkipPlayer;
		}
		if (f.Dead)
		{
			return Verdict.SkipDead;
		}
		if (!f.Human)
		{
			return Verdict.SkipNotHuman;
		}
		if (f.Member == 2)
		{
			return Verdict.SkipRealCrew;
		}
		if (f.OutfitCaptive)
		{
			return Verdict.SkipOutfitCaptive;
		}
		if (f.ThisSession)
		{
			return Verdict.Remove;
		}
		if (f.OldMatch)
		{
			if (!f.Bound)
			{
				return Verdict.SkipNotBound;
			}
			return Verdict.Remove;
		}
		if (f.Picked)
		{
			return Verdict.Remove;
		}
		return Verdict.SkipNotTest;
	}

	public static string VerdictText(Verdict v)
	{
		return v switch
		{
			Verdict.Remove => "remove", 
			Verdict.SkipGone => "gone already", 
			Verdict.SkipDead => "dead body: the game owns it, not touched", 
			Verdict.SkipPlayer => "that is you", 
			Verdict.SkipNotHuman => "not a man (horse / animal)", 
			Verdict.SkipRealCrew => "real crew man: use Outfit's own dismiss, not touched", 
			Verdict.SkipOutfitCaptive => "Outfit's own captive: not touched", 
			Verdict.SkipNotTest => "not a test man", 
			Verdict.SkipNotBound => "old-session spot match but not tied / cuffed: left alone", 
			_ => "?", 
		};
	}

	public static string Origin(Facts f)
	{
		if (f != null)
		{
			if (!f.ThisSession)
			{
				if (!f.OldMatch)
				{
					if (!f.Picked)
					{
						return "other";
					}
					return "picked";
				}
				return "old-session-match";
			}
			return "test-spawn";
		}
		return "?";
	}

	public static string OffText()
	{
		return "Despawn is off ([Despawn] Enabled=false in TestBench.ini).";
	}

	public static string NothingText(string scope)
	{
		return "Nothing to remove (" + scope + "): no test men found. Dead bodies and real hostages / crew are never listed.";
	}

	public static string PreviewText(int n, string scope, int skipped, int secs)
	{
		return "Remove " + n + " " + ((scope == "pick") ? "man you aim at" : ("test " + ((n == 1) ? "man" : "men"))) + "? " + ((skipped > 0) ? ("(" + skipped + " skipped, see TestBench.log [DESPAWN]) ") : "") + "Press this row again within " + secs + " s to confirm. Nobody is shot.";
	}

	public static string DoneText(int removed, int kept, int total)
	{
		return "Removed " + removed + " of " + total + ((kept > 0) ? ("; " + kept + " could not be removed (see [DESPAWN] lines).") : ".") + " Nobody was shot.";
	}

	public static string Line(int ped, string role, string origin, double distM, string released, string result)
	{
		return "[DESPAWN] ped=" + ped + " role=" + role + " origin=" + origin + " dist=" + distM.ToString("0.0", CultureInfo.InvariantCulture) + "m released=[" + released + "] result=" + result;
	}

	public static string Summary(string scope, int found, int removed, int kept, int skipped, int jsonLeft)
	{
		return "[DESPAWN] SUMMARY scope=" + scope + " found=" + found + " removed=" + removed + " kept=" + kept + " skipped=" + skipped + " hostages.json-ids-left=" + jsonLeft;
	}

	public static bool JsonHasId(string json, string id)
	{
		if (!string.IsNullOrEmpty(json) && !string.IsNullOrEmpty(id))
		{
			return json.IndexOf("\"" + id + "\"", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}
}

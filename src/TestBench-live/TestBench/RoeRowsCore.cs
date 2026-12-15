using System;
using System.Globalization;
using System.Text;

namespace TestBench;

public static class RoeRowsCore
{
	public sealed class Obs
	{
		public int Now;

		public bool Exists;

		public bool Dead;

		public bool Held;

		public bool Bound;

		public bool Hogtied;

		public bool BeingHogtied;

		public bool CrewDead;

		public int Hp;

		public int MaxHp;

		public int Wounds = -1;

		public float CrewDist = -1f;

		public bool ClaimLine;
	}

	public sealed class State
	{
		public int Mode;

		public int StartAt = -1;

		public int GaveUpAt = -1;

		public int BoundAt = -1;

		public int HogAt = -1;

		public int DeadAt = -1;

		public double GaveUpHp;

		public int GaveUpWounds = -1;

		public bool Damaged;

		public bool KilledAfter;

		public bool Claimed;

		public bool CrewDown;

		public bool EverBeingHogtied;

		public string DamageWhy = "";

		public float MinCrewDist = 999f;

		public double LastHp = 1.0;

		public int LastWounds = -1;

		public bool HandsTiedNoHog
		{
			get
			{
				if (BoundAt >= 0)
				{
					return HogAt < 0;
				}
				return false;
			}
		}

		public bool GaveUp => GaveUpAt >= 0;

		public bool Tied
		{
			get
			{
				if (BoundAt < 0)
				{
					return HogAt >= 0;
				}
				return true;
			}
		}

		public int TiedAt
		{
			get
			{
				if (BoundAt < 0 || HogAt < 0)
				{
					if (BoundAt < 0)
					{
						return HogAt;
					}
					return BoundAt;
				}
				return Math.Min(BoundAt, HogAt);
			}
		}
	}

	public enum V
	{
		Pending,
		Pass,
		Fail,
		Unknown
	}

	public sealed class Result
	{
		public V Verdict;

		public string Why = "";

		public string Actual = "";

		public string Raw = "";

		public bool Done => Verdict != V.Pending;
	}

	public static bool Enabled = true;

	public static bool NewNames = true;

	public const string KeepId = "roekeep";

	public const string GoId = "roego";

	public const string IgnoreId = "roeignore";

	public const string KeepStep = "sim:roekeep";

	public const string GoStep = "sim:roego";

	public const string IgnoreStep = "sim:roeignore";

	public const string MinOutfit = "0.7.358";

	public const int SurrenderWaitMs = 90000;

	public const int TieWaitMs = 45000;

	public const int IgnoreWatchMs = 30000;

	public const int SettleMs = 5000;

	public const int SpawnWaitMs = 40000;

	public const double HpDropNoWounds = 0.15;

	public const int Keep = 0;

	public const int Go = 1;

	public const int Ignore = 2;

	public static bool IsRowKind(string kind)
	{
		if (!(kind == "roekeep") && !(kind == "roego"))
		{
			return kind == "roeignore";
		}
		return true;
	}

	public static int ModeOf(string kind)
	{
		if (!(kind == "roego"))
		{
			if (!(kind == "roeignore"))
			{
				return 0;
			}
			return 2;
		}
		return 1;
	}

	public static int PrioOf(int mode)
	{
		if (mode != 1)
		{
			return (mode == 2) ? 1 : 0;
		}
		return 3;
	}

	public static string ModeName(int mode)
	{
		if (!NewNames)
		{
			return mode switch
			{
				2 => "Ignore them, keep fighting", 
				1 => "Go straight for them", 
				_ => "Keep guns on them", 
			};
		}
		return mode switch
		{
			2 => "NEUTRALISE THREATS", 
			1 => "CAPTURE BY ANY MEANS", 
			_ => "TAKE THEM ALIVE", 
		};
	}

	public static string NameOfPrio(int prio)
	{
		return ModeName(prio switch
		{
			1 => 2, 
			3 => 1, 
			_ => 0, 
		});
	}

	public static string Phrase(int mode)
	{
		if (!NewNames)
		{
			return mode switch
			{
				2 => "ignore them", 
				1 => "go straight", 
				_ => "guns on them", 
			};
		}
		return ModeName(mode);
	}

	public static int ParseMode(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return -1;
		}
		string text2 = text.Trim().ToLowerInvariant();
		if (text2.StartsWith("roe:"))
		{
			text2 = text2.Substring(4).Trim();
		}
		int num = text2.IndexOf("  (9", StringComparison.Ordinal);
		if (num >= 0)
		{
			text2 = text2.Substring(0, num).Trim();
		}
		switch (text2)
		{
		case "take them alive":
		case "keep guns on them":
		case "roe_keep_guns_on":
			return 0;
		case "capture by any means":
		case "go straight for them":
		case "roe_go_straight":
			return 1;
		case "neutralise threats":
		case "ignore them, keep fighting":
		case "roe_ignore_keep_fighting":
			return 2;
		default:
			return -1;
		}
	}

	public static int ModeFromHook(string hook)
	{
		if (string.IsNullOrEmpty(hook))
		{
			return -1;
		}
		int num = hook.IndexOf(" mode=", StringComparison.Ordinal);
		if (num >= 0)
		{
			num += 6;
			int num2 = hook.IndexOf(' ', num);
			int num3 = ParseMode((num2 > num) ? hook.Substring(num, num2 - num) : hook.Substring(num));
			if (num3 >= 0)
			{
				return num3;
			}
		}
		int num4 = hook.IndexOf(" label=", StringComparison.Ordinal);
		if (num4 >= 0)
		{
			num4 += 7;
			int num5 = hook.IndexOf(" words=", num4, StringComparison.Ordinal);
			if (num5 < 0)
			{
				num5 = hook.IndexOf(" ties=", num4, StringComparison.Ordinal);
			}
			if (num5 < 0)
			{
				num5 = hook.Length;
			}
			return ParseMode(hook.Substring(num4, num5 - num4));
		}
		return -1;
	}

	public static string HookLine(int wantMode, string hook)
	{
		int num = ModeFromHook(hook);
		if (num < 0)
		{
			return "[ROE] Outfit row 9 reads: unreadable (" + (hook ?? "no answer") + ")";
		}
		return "[ROE] Outfit row 9 reads: " + ModeName(num) + ((num == wantMode) ? " (matches the row)" : (" (DIFFERS from the row: wanted " + ModeName(wantMode) + ")"));
	}

	public static string Tag(int mode)
	{
		return mode switch
		{
			2 => "ignore", 
			1 => "go", 
			_ => "keep", 
		};
	}

	public static string LabelOf(int mode)
	{
		return "ROE: " + ModeName(mode);
	}

	public static string DoText(int mode)
	{
		string text = "Press Enter twice (open country or a quiet street). A crew man and one enemy spawn in front of you; F3 row 9 (Rules of Engagement) is set to '" + ModeName(mode) + "' for this scene only and put back when the verdict is in. Stand back, do NOT shoot or tie him yourself. ";
		return mode switch
		{
			1 => text + "Judged: he gives up, nobody hurts him after his hands are up, your man walks to him and hogtie-ties him (the game's clip).", 
			2 => text + "Judged: your man leaves him alone - no tie, no hogtie, no crew claim - and nobody hurts him once his hands are up (judged for " + 30 + " s after his hands go up).", 
			_ => text + "Judged: he gives up, nobody hurts him after his hands are up, your man ties him after the fight.", 
		};
	}

	public static string SeeText(int mode)
	{
		return "Status line + TestBench.log: one [ROE] PASS / FAIL / UNKNOWN line with expected vs actual and the reason. UNKNOWN = it could not be judged (Outfit below 0.7.358, row 9 not set, he never gave up, a crew man died). Needs Outfit 0.7.358+ for a PASS.";
	}

	public static string Expect(int mode)
	{
		return mode switch
		{
			1 => "ROE " + Phrase(mode) + ": he gives up, is left undamaged after his hands go up, and your man walks to him and hogtie-ties him (game clip)", 
			2 => "ROE " + Phrase(mode) + ": your man leaves him alone - NO tie, NO hogtie, no crew claim - and he is left undamaged after his hands go up", 
			_ => "ROE " + Phrase(mode) + ": he gives up, is left undamaged after his hands go up, and your man ties him (hands tie or hogtie) after the fight", 
		};
	}

	public static string OffText()
	{
		return "The three ROE rows are off ([TestBench] RoeRows=false). The old one-row ROE test is back.";
	}

	public static string OldRowMoved()
	{
		return "This ROE row was split into three: '" + LabelOf(2) + "', '" + LabelOf(0) + "', '" + LabelOf(1) + "' (each its own scene with PASS / FAIL). [TestBench] RoeRows=false brings this one back.";
	}

	public static bool HidesOldRow(string id)
	{
		if (Enabled)
		{
			return id == "roetest";
		}
		return false;
	}

	public static Version Parse(string v)
	{
		if (string.IsNullOrWhiteSpace(v))
		{
			return null;
		}
		if (!Version.TryParse(v.Trim(), out var result))
		{
			return null;
		}
		return result;
	}

	public static bool OutfitOk(string version)
	{
		Version version2 = Parse(version);
		if (version2 == null)
		{
			return false;
		}
		return version2 >= new Version(0, 7, 358, 0);
	}

	public static string OutfitNote(string version, bool outfitUp)
	{
		if (!outfitUp)
		{
			return "Outfit is not running, so there is no Rules of Engagement to test";
		}
		if (Parse(version) == null)
		{
			return "the live Outfit version could not be read";
		}
		if (!OutfitOk(version))
		{
			return "live Outfit " + version + " is below 0.7.358 (no Rules of Engagement)";
		}
		return "Outfit " + version + " has Rules of Engagement";
	}

	public static double HpFrac(int hp, int max)
	{
		if (max > 0)
		{
			return Math.Max(0.0, Math.Min(1.0, (double)hp / (double)max));
		}
		return 0.0;
	}

	public static void Observe(State s, Obs o)
	{
		if (s.StartAt < 0)
		{
			s.StartAt = o.Now;
		}
		if (o.ClaimLine)
		{
			s.Claimed = true;
		}
		if (o.CrewDead)
		{
			s.CrewDown = true;
		}
		if (o.CrewDist >= 0f && o.CrewDist < s.MinCrewDist)
		{
			s.MinCrewDist = o.CrewDist;
		}
		if (!o.Exists || o.Dead)
		{
			if (s.DeadAt < 0 && o.Exists && o.Dead)
			{
				s.DeadAt = o.Now;
				if (s.GaveUp)
				{
					s.KilledAfter = true;
				}
			}
			return;
		}
		double num = HpFrac(o.Hp, o.MaxHp);
		bool flag = o.Bound || o.Hogtied || o.BeingHogtied;
		if ((o.Held || flag) && s.GaveUpAt < 0)
		{
			s.GaveUpAt = o.Now;
			s.GaveUpHp = num;
			s.GaveUpWounds = o.Wounds;
		}
		if (o.Bound && s.BoundAt < 0)
		{
			s.BoundAt = o.Now;
		}
		if ((o.Hogtied || o.BeingHogtied) && s.HogAt < 0)
		{
			s.HogAt = o.Now;
		}
		if (o.BeingHogtied)
		{
			s.EverBeingHogtied = true;
		}
		if (s.GaveUpAt >= 0 && !s.Damaged)
		{
			if (o.Wounds >= 0 && s.GaveUpWounds >= 0)
			{
				if (o.Wounds > s.GaveUpWounds)
				{
					s.Damaged = true;
					s.DamageWhy = "wounds " + s.GaveUpWounds + " -> " + o.Wounds;
				}
			}
			else if (s.GaveUpHp - num > 0.15)
			{
				s.Damaged = true;
				s.DamageWhy = "health " + F(s.GaveUpHp) + " -> " + F(num) + " (wounds unreadable)";
			}
		}
		s.LastHp = num;
		s.LastWounds = o.Wounds;
	}

	private static string F(double d)
	{
		return d.ToString("0.00", CultureInfo.InvariantCulture);
	}

	private static string Sec(int from, int at)
	{
		return ((double)Math.Max(0, at - from) / 1000.0).ToString("0", CultureInfo.InvariantCulture) + " s";
	}

	public static string Actual(State s, int now)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (s.GaveUp)
		{
			stringBuilder.Append("gave up at t=" + Sec(s.StartAt, s.GaveUpAt) + " (health " + F(s.GaveUpHp) + ((s.GaveUpWounds >= 0) ? (", " + s.GaveUpWounds + " wound(s)") : "") + ")");
		}
		else
		{
			stringBuilder.Append((s.DeadAt >= 0) ? ("never gave up, died fighting at t=" + Sec(s.StartAt, s.DeadAt)) : ("never gave up (t=" + Sec(s.StartAt, now) + ")"));
		}
		stringBuilder.Append("; hurt after hands up: " + (s.Damaged ? ("YES (" + s.DamageWhy + ")") : (s.KilledAfter ? "YES (killed)" : (s.GaveUp ? "no" : "n/a"))));
		stringBuilder.Append("; tied by hands: " + ((s.BoundAt >= 0) ? ("yes at t=" + Sec(s.StartAt, s.BoundAt)) : "no"));
		stringBuilder.Append("; hogtie clip: " + ((s.HogAt >= 0) ? ("yes at t=" + Sec(s.StartAt, s.HogAt)) : "no"));
		stringBuilder.Append("; crew closest " + ((s.MinCrewDist < 900f) ? (s.MinCrewDist.ToString("0.0", CultureInfo.InvariantCulture) + " m") : "?"));
		stringBuilder.Append("; Hostage claim line: " + (s.Claimed ? "yes" : "no"));
		if (s.CrewDown)
		{
			stringBuilder.Append("; a crew man died");
		}
		return stringBuilder.ToString();
	}

	public static Result Raw(State s, int now)
	{
		Result result = new Result
		{
			Actual = Actual(s, now)
		};
		int num = ((s.StartAt >= 0) ? (now - s.StartAt) : 0);
		if (s.CrewDown && !s.Tied)
		{
			result.Verdict = V.Unknown;
			result.Why = "a crew man died before the question was settled";
			return result;
		}
		if (s.KilledAfter)
		{
			result.Verdict = V.Fail;
			result.Why = "he was killed after his hands went up - nobody may shoot a man who has given up";
			return result;
		}
		if (s.Damaged)
		{
			result.Verdict = V.Fail;
			result.Why = "he was hurt after his hands went up (" + s.DamageWhy + ")";
			return result;
		}
		if (s.Mode == 2)
		{
			if (s.Claimed)
			{
				result.Verdict = V.Fail;
				result.Why = "Hostage logged a crew claim on him although the rule is " + ModeName(2);
				return result;
			}
			if (s.Tied || s.EverBeingHogtied)
			{
				result.Verdict = V.Fail;
				result.Why = "he was tied / hogtied although the rule is " + ModeName(2) + " (if YOU tied him, ignore this FAIL)";
				return result;
			}
			if (s.GaveUp && now - s.GaveUpAt >= 30000)
			{
				result.Verdict = V.Pass;
				result.Why = "he gave up and was left alone for " + 30 + " s: no tie, no hogtie, no claim, no damage";
				return result;
			}
			if (!s.GaveUp && s.DeadAt >= 0)
			{
				result.Verdict = V.Pass;
				result.Why = "he never gave up (died fighting): only 'no claim, no tie, no damage after hands up' was proven, not what the crew does to a surrendered man";
				return result;
			}
			if (!s.GaveUp && num >= 90000)
			{
				result.Verdict = V.Pass;
				result.Why = "he never gave up in " + 90 + " s: only 'no claim, no tie' was proven, not what the crew does to a surrendered man";
				return result;
			}
			return result;
		}
		if (!s.GaveUp)
		{
			if (s.DeadAt >= 0)
			{
				result.Verdict = V.Unknown;
				result.Why = "he died fighting and never gave up, so the rule could not be judged (grit, not ROE)";
				return result;
			}
			if (num >= 90000)
			{
				result.Verdict = V.Unknown;
				result.Why = "he never gave up in " + 90 + " s, so the rule could not be judged (grit, not ROE)";
				return result;
			}
			return result;
		}
		if (s.Mode == 0)
		{
			if (s.Tied && now - s.TiedAt >= 5000)
			{
				result.Verdict = V.Pass;
				result.Why = "he gave up, was left undamaged and was tied" + ((s.HogAt >= 0) ? " (hogtie clip)" : " (hands tie)");
				return result;
			}
			if (!s.Tied && now - s.GaveUpAt >= 45000)
			{
				result.Verdict = V.Fail;
				result.Why = "he gave up but nobody tied him within " + 45 + " s";
				return result;
			}
			return result;
		}
		if (s.HogAt >= 0 && now - s.HogAt >= 5000)
		{
			result.Verdict = V.Pass;
			result.Why = "he gave up, was left undamaged and was hogtied with the game's clip" + ((s.MinCrewDist < 900f) ? (" (crew came to " + s.MinCrewDist.ToString("0.0", CultureInfo.InvariantCulture) + " m)") : "");
			return result;
		}
		if (s.HogAt < 0 && now - s.GaveUpAt >= 45000)
		{
			result.Verdict = V.Fail;
			result.Why = ((s.BoundAt >= 0) ? "he was tied by hands but never hogtied with the game's clip" : ("he gave up but nobody went to hogtie him within " + 45 + " s"));
			return result;
		}
		return result;
	}

	public static Result Judge(State s, int now, bool outfitOk, string outfitNote, bool row9Set)
	{
		Result result = Raw(s, now);
		result.Raw = result.Verdict.ToString().ToUpperInvariant();
		if (!result.Done)
		{
			return result;
		}
		if (!outfitOk)
		{
			result.Why = outfitNote + ", so what the crew did was not under Rules of Engagement and cannot count (raw: " + result.Raw + " - " + result.Why + ")";
			result.Verdict = V.Unknown;
			return result;
		}
		if (!row9Set)
		{
			result.Why = "F3 row 9 could not be set for this scene, so the mode under test was not on (raw: " + result.Raw + " - " + result.Why + ")";
			result.Verdict = V.Unknown;
			return result;
		}
		return result;
	}

	public static Result Abort(State s, int now, string why)
	{
		Result obj = new Result
		{
			Verdict = V.Unknown,
			Actual = Actual(s, now),
			Why = why
		};
		Result result = Raw(s, now);
		obj.Raw = result.Verdict.ToString().ToUpperInvariant();
		return obj;
	}

	public static string StartLine(int mode, int was, bool set, string wasName, string outfitNote, bool outfitOk)
	{
		return "[ROE] start " + ModeName(mode) + ": expected: " + Expect(mode) + " | " + (set ? ("F3 row 9 set to " + ModeName(mode) + " (was " + wasName + ", put back when the verdict is in)") : "F3 row 9 NOT set") + " | " + outfitNote + (outfitOk ? "" : " -> the verdict will be UNKNOWN");
	}

	public static string ResultLine(int mode, Result r)
	{
		return "[ROE] " + r.Verdict.ToString().ToUpperInvariant() + " " + ModeName(mode) + ": expected: " + Expect(mode) + " | actual: " + r.Actual + " | why: " + r.Why;
	}

	public static string StatusText(int mode, Result r)
	{
		return "ROE " + r.Verdict.ToString().ToUpperInvariant() + " (" + ModeName(mode) + "): " + r.Why;
	}

	public static string Waiting(int mode, State s, int now)
	{
		if (!s.GaveUp)
		{
			return "ROE " + ModeName(mode) + ": waiting for him to give up (" + Math.Max(0, now - s.StartAt) / 1000 + " s)";
		}
		return "ROE " + ModeName(mode) + ": he gave up; watching what your man does (" + Math.Max(0, now - s.GaveUpAt) / 1000 + " s)";
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace TestBench;

public static class GritBenchCore
{
	public sealed class Case
	{
		public string Id;

		public string Label;

		public string Kind;

		public string Subject;

		public string Path;

		public string Armed;

		public int Riders;

		public bool Count;

		public bool Manual;

		public int WindowSec = 45;

		public string ExpectVerdict;

		public string ExpectHold;

		public string Do;

		public string See;
	}

	public sealed class Rec
	{
		public DateTime At;

		public bool HasTime;

		public string Path;

		public string Cls;

		public string Armed;

		public string Personality;

		public string Verdict;

		public string Hold;

		public string Why;

		public int Ped;

		public int Grit = -1;

		public int Thr = -1;

		public int Mine = -1;

		public int His = -1;

		public int Excl = -1;

		public string Raw;

		public string Key => Path + "|" + Verdict + "|" + Grit + "|" + Thr;
	}

	public sealed class Check
	{
		public string Name;

		public string Note;

		public bool Ok;

		public bool Hard = true;

		public bool Info;
	}

	public sealed class Result
	{
		public string Status;

		public string Case;

		public string Summary;

		public List<Check> Checks = new List<Check>();

		public List<string> Lines = new List<string>();
	}

	public sealed class Ctx
	{
		public int Subject;

		public string HostageVersion;

		public int ExpectMine = -1;

		public int ExpectHis = 1;

		public int ExpectExcl = -1;

		public bool SubjectSeen = true;
	}

	public static bool Enabled = true;

	public const string Group = "Grit bench";

	public const string Step = "gb";

	public const string Tag = "[GRITBENCH]";

	public const string MinHostage = "0.6.123.0";

	public const string HoldFieldHostage = "0.6.125.0";

	public const double ArithTol = 3.0;

	private const string Open = " Open country or a quiet street, away from other men (other men nearby change the 'his' number). TestBench spawns ONE man (and test riders) and only READS Hostage.log.";

	public static readonly Case[] Cases = new Case[8]
	{
		C("gbunarmed", "Unarmed, normal, 3 riders", "normal", "brawler", "crew", "no gun", 3, count: true, manual: false, 45, null, null, "Press Enter twice. Open country or a quiet street, away from other men (other men nearby change the 'his' number). TestBench spawns ONE man (and test riders) and only READS Hostage.log. 3 test riders (counted in the odds) and ONE unarmed man who comes at you with fists. Don't touch him.", "Row result: [GRITBENCH] PASS / FAIL for the unarmed normal man. Expect numbers 4 v 1 and exactly one [GRIT-ALL] line per decision."),
		C("gbcoward", "Unarmed, coward, 3 riders", "coward", "brawler", "crew", "no gun", 3, count: true, manual: false, 45, "GIVES UP", "none", "Press Enter twice. Open country or a quiet street, away from other men (other men nearby change the 'his' number). TestBench spawns ONE man (and test riders) and only READS Hostage.log. Same as the unarmed row but the man is forced coward.", "PASS = one line per decision, numbers 4 v 1, personality coward. Prediction (unproven): he gives up (hold=none)."),
		C("gbstubborn", "Unarmed, stubborn, 3 riders", "stubborn", "brawler", "crew", "no gun", 3, count: true, manual: false, 45, "HOLDS", "stubborn", "Press Enter twice. Open country or a quiet street, away from other men (other men nearby change the 'his' number). TestBench spawns ONE man (and test riders) and only READS Hostage.log. Same, the man is forced stubborn.", "PASS = one line per decision, numbers 4 v 1. Prediction (unproven): HOLDS with hold=stubborn."),
		C("gbarmedfight", "Armed, normal, 1 rider (not counted)", "normal", "gunman", "crew", "gun in hand", 1, count: false, manual: false, 45, "HOLDS", "pressure", "Press Enter twice. Open country or a quiet street, away from other men (other men nearby change the 'his' number). TestBench spawns ONE man (and test riders) and only READS Hostage.log. ONE test rider (NOT counted: numbers 1 v 1, excluded 1) and ONE armed gunman 18 m out. This is the 22:56 case of ped 3995394.", "Prediction (unproven): HOLDS, hold=pressure(a/3) with a under 3, armed=gun in hand. Armed men DO get [GRIT-ALL] lines."),
		C("gbarmedstub", "Armed, stubborn, 3 riders", "stubborn", "gunman", "crew", "gun in hand", 3, count: true, manual: false, 45, "HOLDS", "stubborn", "Press Enter twice. Open country or a quiet street, away from other men (other men nearby change the 'his' number). TestBench spawns ONE man (and test riders) and only READS Hostage.log. 3 counted riders and ONE armed gunman forced stubborn.", "Prediction (unproven): HOLDS, hold=stubborn, armed=gun in hand, numbers 4 v 1."),
		C("gbarmedcoward", "Armed, coward, 3 riders", "coward", "gunman", "crew", "gun in hand", 3, count: true, manual: false, 45, null, null, "Press Enter twice. Open country or a quiet street, away from other men (other men nearby change the 'his' number). TestBench spawns ONE man (and test riders) and only READS Hostage.log. 3 counted riders and ONE armed gunman forced coward.", "No verdict is predicted (grit depends on live pressure); PASS = the log is consistent: one line per decision, numbers 4 v 1, breakdown adds up."),
		C("gbholdup", "Hold-up: YOU aim at a man", "normal", "stranger", "hold-up", "", 0, count: false, manual: true, 60, null, null, "Press Enter twice. ONE man stands 4 m in front of you. Pull your gun and AIM at him for at least 10 s (you do the aiming; TestBench cannot). Do not shoot.", "If you never aim the row says SKIP (never a PASS). PASS = the hold-up [GRIT-ALL] line follows the one-line-per-decision rules."),
		C("gbinjured", "Injured-aim: you hurt him, then aim", "normal", "gunman", "injured-aim", "gun in hand", 0, count: false, manual: true, 90, null, null, "Press Enter twice. ONE armed gunman comes at you. YOU shoot him once (not dead), then AIM at him while he is hurt. TestBench writes no wound. Takes up to 90 s.", "If no injured-aim line appears the row says SKIP. PASS = the injured-aim line follows the rules.")
	};

	public static readonly string[] AutoIds = (from c in Cases
		where !c.Manual
		select c.Id).ToArray();

	public const string AllId = "gbench";

	private static readonly Regex RHead = new Regex("\\[GRIT-ALL\\] path=(\\S+) ped=(-?\\d+) class=(\\S+) armed=(.*?) personality=(.*?) verdict=(.*?) grit=(n/a|-?\\d+) threshold=(n/a|-?\\d+) numbers=(\\?|\\d+) v (\\?|\\d+) \\(yours v his; test riders excluded (\\d+)\\)(?: hold=(\\S+))? \\| (.*)$", RegexOptions.Compiled);

	private static readonly Regex RBase = new Regex("\\bbase (\\d+)");

	private static readonly Regex RCls = new Regex("\\bclass ([+-]\\d+)");

	private static readonly Regex RAdr = new Regex("adrenaline \\+(\\d+)");

	private static readonly Regex RBlood = new Regex("blood -(\\d+)");

	private static readonly Regex RShock = new Regex("shock -(\\d+)");

	private static readonly Regex RPain = new Regex("pain -(\\d+)");

	private static readonly Regex RCond = new Regex("condition -(\\d+)");

	private static readonly Regex RFear = new Regex("fear -(\\d+)");

	private static readonly Regex ROdds = new Regex("\\bodds ([+-]?\\d+) \\(");

	private static readonly Regex RPress = new Regex("pressure -(\\d+) \\((\\d+) pts\\)");

	private static readonly Regex RUnarm = new Regex("unarmed ([+-]\\d+) \\(fists");

	private static readonly Regex RPers = new Regex("personality \\w+ ([+-]?\\d+(?:[.,]\\d+)?)");

	private static readonly Regex RNum = new Regex("numbers (\\d+) v (\\d+) ([+-]?\\d+(?:[.,]\\d+)?)");

	private static readonly Regex RShot = new Regex("he shot you \\+(\\d+)");

	private static readonly Regex RHit = new Regex("he hit you \\+(\\d+)");

	private static readonly Regex RMate = new Regex("mate gave up -(\\d+)");

	private static readonly Regex RGl = new Regex("\\bgrit (\\d+) (<|>=) (\\d+)");

	public static string AllTrigger => "gb:all:go";

	public static string AllLabel => "GritBench: all 6 automatic cases, one at a time";

	public static string AllDo => "Press Enter twice. Open country or a quiet street, away from other men (other men nearby change the 'his' number). TestBench spawns ONE man (and test riders) and only READS Hostage.log. Runs the six automatic cases one after another (spawn one man, wait, judge, clean up, next). About 6 minutes. The two cases that need your aim (gbholdup, gbinjured) are separate rows.";

	public static string AllSee => "[GRITBENCH] PASS / FAIL per case in TestBench.log and TestBench-gritbench.log, then one [GRITBENCH] SUMMARY line.";

	public static string OffText => "GritBench is off ([TestBench] GritBench=false).";

	private static Case C(string id, string label, string kind, string subj, string path, string armed, int riders, bool count, bool manual, int win, string ev, string eh, string d, string s)
	{
		return new Case
		{
			Id = id,
			Label = label,
			Kind = kind,
			Subject = subj,
			Path = path,
			Armed = armed,
			Riders = riders,
			Count = count,
			Manual = manual,
			WindowSec = win,
			ExpectVerdict = ev,
			ExpectHold = eh,
			Do = d,
			See = s
		};
	}

	public static Case Find(string id)
	{
		return Cases.FirstOrDefault((Case c) => c.Id == id);
	}

	public static string Trigger(string id)
	{
		return "gb:run:" + id;
	}

	public static DateTime? ParseTime(string line)
	{
		if (line == null)
		{
			return null;
		}
		line = line.TrimStart('\ufeff');
		if (line.Length >= 19 && DateTime.TryParseExact(line.Substring(0, 19), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return result;
		}
		return null;
	}

	public static Rec ParseGritAll(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return null;
		}
		line = line.TrimStart('\ufeff');
		Match match = RHead.Match(line);
		if (!match.Success)
		{
			return null;
		}
		Rec rec = new Rec
		{
			Raw = line,
			Path = match.Groups[1].Value,
			Ped = int.Parse(match.Groups[2].Value),
			Cls = match.Groups[3].Value,
			Armed = match.Groups[4].Value,
			Personality = match.Groups[5].Value,
			Verdict = match.Groups[6].Value,
			Why = match.Groups[13].Value
		};
		rec.Grit = ((match.Groups[7].Value == "n/a") ? (-1) : int.Parse(match.Groups[7].Value));
		rec.Thr = ((match.Groups[8].Value == "n/a") ? (-1) : int.Parse(match.Groups[8].Value));
		rec.Mine = ((match.Groups[9].Value == "?") ? (-1) : int.Parse(match.Groups[9].Value));
		rec.His = ((match.Groups[10].Value == "?") ? (-1) : int.Parse(match.Groups[10].Value));
		rec.Excl = int.Parse(match.Groups[11].Value);
		rec.Hold = (match.Groups[12].Success ? match.Groups[12].Value : null);
		DateTime? dateTime = ParseTime(line);
		if (dateTime.HasValue)
		{
			rec.At = dateTime.Value;
			rec.HasTime = true;
		}
		return rec;
	}

	public static string HoldOf(Rec r)
	{
		if (r.Path == "unarmed-beh")
		{
			return "n/a";
		}
		if (r.Verdict == "GIVES UP")
		{
			return "none";
		}
		if (r.Verdict != "HOLDS")
		{
			return "n/a";
		}
		string text = r.Why ?? "";
		if (text.StartsWith("stubborn - holds out", StringComparison.Ordinal))
		{
			return "stubborn";
		}
		if (text.StartsWith("gate: gun in hand, not enough pressure (", StringComparison.Ordinal))
		{
			int num = text.IndexOf(')', "gate: gun in hand, not enough pressure (".Length);
			return "pressure(" + ((num > "gate: gun in hand, not enough pressure (".Length) ? text.Substring("gate: gun in hand, not enough pressure (".Length, num - "gate: gun in hand, not enough pressure (".Length).Replace(" ", "") : "?") + ")";
		}
		if (text.StartsWith("gate: surround hold ", StringComparison.Ordinal))
		{
			int num2 = text.IndexOf(';', "gate: surround hold ".Length);
			return "surround-hold(" + ((num2 > "gate: surround hold ".Length) ? text.Substring("gate: surround hold ".Length, num2 - "gate: surround hold ".Length).Replace(" ", "") : "?") + ")";
		}
		if (r.Grit >= 0 && r.Thr >= 0 && r.Grit >= r.Thr)
		{
			return "grit>=threshold";
		}
		return "unknown";
	}

	private static bool Num(string s, out double v)
	{
		return double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
	}

	public static bool Reconstruct(Rec r, out double sum, out string note)
	{
		sum = 0.0;
		note = null;
		string w = r.Why ?? "";
		if (r.Path == "unarmed-beh")
		{
			note = "no breakdown on this path";
			return false;
		}
		if (w.Contains("from behind and close") || w.Contains("terrified") || w.Contains("on adrenaline:") || (w.StartsWith("stubborn") && !w.Contains("base ") && !w.Contains("layered")))
		{
			note = "fixed override, no sum";
			return false;
		}
		Match match = RBase.Match(w);
		if (!match.Success)
		{
			note = "no 'base' term";
			return false;
		}
		double v;
		Func<Regex, int, double> func = delegate(Regex rx, int gi)
		{
			Match match2 = rx.Match(w);
			return (!match2.Success || !Num(match2.Groups[gi].Value, out v)) ? 0.0 : v;
		};
		sum = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) + func(RCls, 1) + func(RAdr, 1) - func(RBlood, 1) - func(RShock, 1) - func(RPain, 1) - func(RCond, 1) - func(RFear, 1) + func(ROdds, 1) - func(RPress, 1) + func(RUnarm, 1) + func(RPers, 1) + func(RNum, 3) + func(RShot, 1) + func(RHit, 1) - func(RMate, 1);
		return true;
	}

	private static string LegacyPath(string line, int ped)
	{
		string text = " ped=" + ped;
		if (line.Contains("[UNARMED-BEH]" + text + " ") || line.Contains("[UNARMED-BEH]" + text))
		{
			return "unarmed-beh";
		}
		if (line.Contains("[GRIT] injured-holdup" + text + " "))
		{
			return "injured-aim";
		}
		if (line.Contains("[GRIT]" + text + " "))
		{
			return "hold-up";
		}
		if (line.Contains("[CREWHOSTAGE] SURRENDER" + text + " ") || line.Contains("[CREWHOSTAGE]" + text + " holds out"))
		{
			return "crew";
		}
		return null;
	}

	public static Result Judge(Case c, IList<string> lines, Ctx x)
	{
		Result res = new Result
		{
			Case = c.Id
		};
		Action<string, bool, string, bool> action = delegate(string n, bool ok, string note, bool hard)
		{
			res.Checks.Add(new Check
			{
				Name = n,
				Ok = ok,
				Note = note,
				Hard = hard,
				Info = (!hard && !ok)
			});
		};
		List<Rec> list = new List<Rec>();
		foreach (string item in lines ?? new string[0])
		{
			Rec rec = ParseGritAll(item);
			if (rec != null && rec.Ped == x.Subject)
			{
				list.Add(rec);
			}
		}
		List<Rec> list2 = list.Where((Rec r) => r.Path == c.Path).ToList();
		string text = string.Join(",", from r in list
			group r by r.Path into gp
			select gp.Key + ":" + gp.Count());
		res.Summary = "ped=" + x.Subject + " lines=" + list.Count + " [" + text + "]";
		if (!x.SubjectSeen)
		{
			res.Status = (c.Manual ? "SKIP" : "FAIL");
			res.Summary += " | the man never spawned";
			return Finish(res);
		}
		if (list2.Count == 0)
		{
			if (c.Manual)
			{
				res.Status = "SKIP";
				Result result = res;
				result.Summary = result.Summary + " | no " + c.Path + " [GRIT-ALL] line appeared: the step you do yourself (aim / hurt him) was not done in time. NOT a pass.";
				return Finish(res);
			}
			res.Status = "FAIL";
			action("line", arg2: false, "no [GRIT-ALL] path=" + c.Path + " line for ped " + x.Subject + ((list.Count > 0) ? (" (other paths did log: " + text + ")") : " (no line at all: did he ever fight the riders, or is [GritLog] Unified off?)"), arg4: true);
			return Finish(res);
		}
		action("line", arg2: true, list2.Count + " line(s) on path " + c.Path, arg4: true);
		List<string> list3 = new List<string>();
		foreach (IGrouping<string, Rec> item2 in from r in list
			group r by r.Key)
		{
			List<Rec> list4 = (from r in item2
				where r.HasTime
				orderby r.At
				select r).ToList();
			for (int i = 1; i < list4.Count; i++)
			{
				if ((list4[i].At - list4[i - 1].At).TotalSeconds < 2.0)
				{
					list3.Add(item2.Key + " @" + list4[i].At.ToString("HH:mm:ss"));
				}
			}
		}
		action("one-line-per-key", list3.Count == 0, (list3.Count == 0) ? "no identical decision written twice within 2 s" : ("same decision written twice: " + string.Join("; ", list3)), arg4: true);
		List<string> list5 = new List<string>();
		int num = 0;
		foreach (string item3 in lines ?? new string[0])
		{
			string lp = LegacyPath(item3 ?? "", x.Subject);
			if (lp == null)
			{
				continue;
			}
			DateTime? lt = ParseTime(item3);
			if (!lt.HasValue)
			{
				continue;
			}
			num++;
			List<Rec> list6 = list.Where((Rec r) => r.Path == lp && r.HasTime && Math.Abs((r.At - lt.Value).TotalSeconds) <= 1.0).ToList();
			if (list6.Count == 0)
			{
				if (!list.Any((Rec r) => r.Path == lp && r.HasTime && Math.Abs((r.At - lt.Value).TotalSeconds) <= 3.0))
				{
					list5.Add(lp + " decision @" + lt.Value.ToString("HH:mm:ss") + " has no [GRIT-ALL]");
				}
			}
			else if ((from r in list6
				group r by r.Key).Any((IGrouping<string, Rec> gp) => gp.Count() > 1))
			{
				list5.Add(lp + " decision @" + lt.Value.ToString("HH:mm:ss") + " has 2 identical [GRIT-ALL] lines");
			}
		}
		action("one-per-legacy-decision", list5.Count == 0, (list5.Count == 0) ? (num + " legacy decision line(s), each with exactly one [GRIT-ALL]") : string.Join("; ", list5), arg4: true);
		List<string> list7 = new List<string>();
		foreach (Rec item4 in list)
		{
			if (item4.Mine < 0 || item4.His < 0)
			{
				list7.Add(item4.Path + " numbers unknown (?)");
				continue;
			}
			if (x.ExpectMine >= 0 && item4.Mine != x.ExpectMine)
			{
				list7.Add(item4.Path + " yours " + item4.Mine + " expected " + x.ExpectMine);
			}
			if (x.ExpectHis >= 0 && item4.His != x.ExpectHis)
			{
				list7.Add(item4.Path + " his " + item4.His + " expected " + x.ExpectHis + " (another armed man near him counts)");
			}
			if (x.ExpectExcl >= 0 && item4.Excl != x.ExpectExcl)
			{
				list7.Add(item4.Path + " excluded " + item4.Excl + " expected " + x.ExpectExcl);
			}
			Match match = RNum.Match(item4.Why ?? "");
			if (match.Success && (int.Parse(match.Groups[1].Value) != item4.Mine || int.Parse(match.Groups[2].Value) != item4.His))
			{
				list7.Add(item4.Path + " header " + item4.Mine + " v " + item4.His + " but breakdown says " + match.Groups[1].Value + " v " + match.Groups[2].Value);
			}
		}
		List<string> list8 = list.Select((Rec r) => r.Mine + " v " + r.His).Distinct().ToList();
		if (list8.Count > 1 && list.All((Rec r) => r.Mine >= 0))
		{
			list7.Add("the numbers moved during the case: " + string.Join(" / ", list8));
		}
		action("numbers", list7.Count == 0, (list7.Count == 0) ? ("numbers " + ((list.Count > 0) ? (list[0].Mine + " v " + list[0].His) : "?") + ", excluded " + list[0].Excl + " on every line") : string.Join("; ", list7.Distinct()), arg4: true);
		List<string> list9 = new List<string>();
		int num2 = 0;
		foreach (Rec item5 in list)
		{
			if (item5.Path == "unarmed-beh")
			{
				continue;
			}
			Match match2 = RGl.Match(item5.Why ?? "");
			if (match2.Success && (int.Parse(match2.Groups[1].Value) != item5.Grit || int.Parse(match2.Groups[3].Value) != item5.Thr))
			{
				list9.Add(item5.Path + " header grit " + item5.Grit + "/" + item5.Thr + " vs text " + match2.Groups[1].Value + "/" + match2.Groups[3].Value);
			}
			string text2 = HoldOf(item5);
			if (item5.Verdict == "GIVES UP" && item5.Grit >= item5.Thr && item5.Grit != 0)
			{
				list9.Add(item5.Path + " GIVES UP at grit " + item5.Grit + " >= " + item5.Thr);
			}
			if (item5.Verdict == "HOLDS" && item5.Grit >= 0 && item5.Thr >= 0 && item5.Grit < item5.Thr && text2 == "unknown")
			{
				list9.Add(item5.Path + " HOLDS at grit " + item5.Grit + " < " + item5.Thr + " with NO gate named");
			}
			if (item5.Hold != null && item5.Hold != text2)
			{
				list9.Add(item5.Path + " hold=" + item5.Hold + " but the why text says " + text2);
			}
			if (Reconstruct(item5, out var sum, out var _))
			{
				num2++;
				if (Math.Abs(Math.Max(0.0, Math.Min(100.0, sum)) - (double)item5.Grit) > 3.0)
				{
					list9.Add(item5.Path + " breakdown adds to " + sum.ToString("0.0", CultureInfo.InvariantCulture) + " but grit=" + item5.Grit);
				}
			}
		}
		action("breakdown", list9.Count == 0, (list9.Count == 0) ? ("verdict, threshold, gate and arithmetic agree (" + num2 + " breakdown(s) summed, tolerance " + 3.0 + ")") : string.Join("; ", list9.Distinct()), arg4: true);
		if (!string.IsNullOrEmpty(c.Kind) && c.Path != "hold-up" && c.Path != "injured-aim")
		{
			List<string> list10 = (from r in list
				where !r.Personality.StartsWith(c.Kind + "(", StringComparison.Ordinal)
				select r.Path + " " + r.Personality).Distinct().ToList();
			action("personality", list10.Count == 0, (list10.Count == 0) ? ("every line says " + c.Kind + " (forced by hrows:force)") : ("expected " + c.Kind + ", saw " + string.Join("; ", list10)), arg4: true);
		}
		if (!string.IsNullOrEmpty(c.Armed) && c.Subject != "stranger")
		{
			List<string> list11 = (from r in list
				where r.Path == "crew" && r.Armed != c.Armed
				select r.Armed).Distinct().ToList();
			action("armed-label", list11.Count == 0, (list11.Count == 0) ? ("crew lines say armed=" + c.Armed) : ("expected armed=" + c.Armed + ", saw " + string.Join("; ", list11) + " (a man can drop his gun after he gives up)"), arg4: false);
		}
		bool flag = list2.Any((Rec r) => r.Hold != null);
		action("hold-field", flag || (!string.IsNullOrEmpty(x.HostageVersion) && !AtLeast(x.HostageVersion, "0.6.125.0")), flag ? ("hold= present: " + string.Join(",", list2.Select((Rec r) => r.Hold).Distinct())) : ("no hold= field (Hostage " + (x.HostageVersion ?? "?") + " is older than 0.6.125); the gate was read from the why text: " + string.Join(",", list2.Select((Rec r) => HoldOf(r)).Distinct())), arg4: false);
		if (c.ExpectVerdict != null)
		{
			Rec rec2 = list2[0];
			string text3 = HoldOf(rec2);
			bool flag2 = rec2.Verdict == c.ExpectVerdict && (c.ExpectHold == null || text3.StartsWith(c.ExpectHold, StringComparison.Ordinal));
			action("predicted-outcome", flag2, flag2 ? ("as predicted: " + rec2.Verdict + ", hold " + text3) : ("PREDICTION MISSED (a prediction, not a spec): expected " + c.ExpectVerdict + ((c.ExpectHold != null) ? (" / hold " + c.ExpectHold) : "") + ", first line says " + rec2.Verdict + " / hold " + text3 + ", grit " + rec2.Grit + " v " + rec2.Thr), arg4: true);
		}
		res.Status = (res.Checks.Any((Check k) => k.Hard && !k.Ok) ? "FAIL" : "PASS");
		return Finish(res);
	}

	private static Result Finish(Result res)
	{
		int num = res.Checks.Count((Check k) => k.Hard);
		int num2 = res.Checks.Count((Check k) => k.Hard && k.Ok);
		res.Lines.Add("[GRITBENCH] " + res.Status + " " + res.Case + " " + res.Summary + " | checks " + num2 + "/" + num + (res.Checks.Any((Check k) => k.Hard && !k.Ok) ? (" FAILED: " + string.Join(", ", from k in res.Checks
			where k.Hard && !k.Ok
			select k.Name)) : ""));
		foreach (Check check in res.Checks)
		{
			res.Lines.Add("[GRITBENCH] CHECK " + res.Case + " " + check.Name + " " + (check.Ok ? "ok" : (check.Hard ? "FAIL" : "info")) + ": " + check.Note);
		}
		return res;
	}

	public static bool AtLeast(string live, string min)
	{
		if (!Version.TryParse(live ?? "", out var result) || !Version.TryParse(min ?? "", out var result2))
		{
			return false;
		}
		return result >= result2;
	}

	public static string SummaryLine(IList<Result> rs, IEnumerable<string> notRun, string hostage, string bench)
	{
		return "[GRITBENCH] SUMMARY " + rs.Count((Result r) => r.Status == "PASS") + " PASS, " + rs.Count((Result r) => r.Status == "FAIL") + " FAIL, " + rs.Count((Result r) => r.Status == "SKIP") + " SKIP of " + rs.Count + " run" + ((notRun != null && notRun.Any()) ? ("; not run: " + string.Join(",", notRun)) : "") + " | Hostage " + (hostage ?? "?") + " TestBench " + (bench ?? "?");
	}

	public static void Expect(Case c, bool ridersCounted, out int mine, out int excl)
	{
		mine = 1 + (ridersCounted ? c.Riders : 0);
		excl = ((!ridersCounted) ? c.Riders : 0);
	}
}

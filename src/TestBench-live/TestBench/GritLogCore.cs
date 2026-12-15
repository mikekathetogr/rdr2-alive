using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace TestBench;

public static class GritLogCore
{
	public sealed class Decision
	{
		public int Ped;

		public string Kind = "";

		public string Verdict = "";

		public double Health = -1.0;

		public int PressureHave = -1;

		public int PressureNeed = -1;

		public int Crew = -1;

		public int RangeM = -1;

		public int Allies = -1;

		public int Healthy = -1;

		public int RatioCrew = -1;

		public int RatioHealthy = -1;

		public int Surround = -1;

		public int AimNeedMs = -1;

		public int Bar = -1;

		public int Th = -1;

		public bool Outnumbered;

		public bool TestRiderExcluded;

		public string Gate = "";

		public int ReadAt;
	}

	public sealed class Sample
	{
		public double TSec;

		public string Label = "E?";

		public int Ped;

		public string State = "fight";

		public int Hp;

		public int MaxHp = 1;

		public int Wounds = -1;

		public Decision D;

		public int DAgeSec = -1;

		public int LiveBar = -1;

		public int LiveTh = -1;

		public string LiveGate = "";

		public int RidersNear;

		public int AlliesNear;

		public int HealthyNear;

		public int ExclCfg = -1;
	}

	public sealed class Track
	{
		public string Label = "E?";

		public string Name = "";

		public int Ped;

		public int GaveUpAt = -1;

		public int DeadAt = -1;

		public int TiedAt = -1;

		public int HeldAt = -1;

		public int LeadAt = -1;

		public int CampAt = -1;

		public int FleeSince = -1;

		public double GaveUpHp = -1.0;

		public bool EverFled;

		public bool EverTied;

		public string State = "fight";

		public double Hp = 1.0;

		public bool GaveUp => GaveUpAt >= 0;

		public void Observe(int tSec, string state, double hpFrac, bool tied, bool heldList, bool leading, bool atCamp)
		{
			_ = State;
			State = state;
			Hp = hpFrac;
			if ((state == "hands up" || state == "tied") && GaveUpAt < 0)
			{
				GaveUpAt = tSec;
				GaveUpHp = hpFrac;
			}
			if (state == "dead" && DeadAt < 0)
			{
				DeadAt = tSec;
			}
			if (state == "flee")
			{
				EverFled = true;
				if (FleeSince < 0)
				{
					FleeSince = tSec;
				}
			}
			else
			{
				FleeSince = -1;
			}
			if ((tied || state == "tied") && TiedAt < 0)
			{
				TiedAt = tSec;
				EverTied = true;
			}
			if (heldList && HeldAt < 0)
			{
				HeldAt = tSec;
			}
			if (leading && LeadAt < 0)
			{
				LeadAt = tSec;
			}
			if (atCamp && CampAt < 0)
			{
				CampAt = tSec;
			}
		}

		public string Outcome()
		{
			if (GaveUp && State == "dead")
			{
				return "killed after giving up";
			}
			if (GaveUp)
			{
				return "surrendered";
			}
			if (State == "dead")
			{
				return "died fighting";
			}
			if (State == "gone")
			{
				return "gone";
			}
			if (EverFled)
			{
				return "fled";
			}
			return "still fighting";
		}

		public bool Resolved(int tSec)
		{
			if (!(State == "dead") && !(State == "gone") && !(State == "hands up") && !(State == "tied") && !(State == "down"))
			{
				if (State == "flee" && FleeSince >= 0)
				{
					return tSec - FleeSince >= 10;
				}
				return false;
			}
			return true;
		}
	}

	public static bool Enabled = true;

	public const string Step = "combat";

	public const int FightMaxMs = 180000;

	public const int AfterMs = 150000;

	public const int LogEveryMs = 1000;

	public const int RiderLogEveryMs = 5000;

	public const int FleeSettleMs = 10000;

	public const float NearM = 20f;

	public const float HealthyHealth = 0.65f;

	public static readonly string[] Codes = new string[4] { "11", "33", "51", "13" };

	private static readonly Regex RPed = new Regex("\\[CREWHOSTAGE\\] (?:SURRENDER )?ped=(\\d+)", RegexOptions.Compiled);

	private static readonly Regex RHealth = new Regex("health (\\d+(?:[.,]\\d+)?)", RegexOptions.Compiled);

	private static readonly Regex RPress = new Regex("pressure (\\d+)/(\\d+)", RegexOptions.Compiled);

	private static readonly Regex RCrew = new Regex("crew (\\d+) within (\\d+) m", RegexOptions.Compiled);

	private static readonly Regex RAllies = new Regex("allies (\\d+) \\((\\d+) healthy\\)", RegexOptions.Compiled);

	private static readonly Regex RRatio = new Regex("ratio (\\d+):(\\d+)", RegexOptions.Compiled);

	private static readonly Regex RSur = new Regex("surround \\+(\\d+)", RegexOptions.Compiled);

	private static readonly Regex RAim = new Regex("aim need (\\d+) ms", RegexOptions.Compiled);

	private static readonly Regex RGrit = new Regex("grit (\\d+) (<|>=) (\\d+)", RegexOptions.Compiled);

	public static string RowId(string code)
	{
		return "cgrit" + code;
	}

	public static string Trigger(string code)
	{
		return "combat:" + code;
	}

	public static bool Scenario(string code, out int enemies, out int riders)
	{
		enemies = (riders = 0);
		switch (code)
		{
		case "11":
			enemies = 1;
			riders = 1;
			return true;
		case "33":
			enemies = 3;
			riders = 3;
			return true;
		case "51":
			enemies = 5;
			riders = 1;
			return true;
		case "13":
			enemies = 1;
			riders = 3;
			return true;
		default:
			return false;
		}
	}

	public static string Label(string code)
	{
		if (!Scenario(code, out var enemies, out var riders))
		{
			return code;
		}
		return "Combat grit: " + enemies + ((enemies == 1) ? " enemy" : " enemies") + " vs " + riders + ((riders == 1) ? " rider" : " riders");
	}

	public static string DoText(string code)
	{
		Scenario(code, out var enemies, out var riders);
		return "Press Enter twice (open country or a quiet street). " + riders + " armed Test " + ((riders == 1) ? "rider" : "riders") + " and " + enemies + " armed " + ((enemies == 1) ? "enemy" : "enemies") + " spawn and shoot each other. Nobody is made to surrender and nobody gets a scripted hit: Hostage's own grit decides. Stand back and watch. TestBench.log and TestBench-grit.log get one [GRITLOG] line per enemy per second, then a summary. Row 9 is NOT changed. UNTESTED until you run it.";
	}

	public static string SeeText(string code)
	{
		return "A real fight. Enemies who give up show 'hands up' in the [GRITLOG] lines with their health and the grit numbers; the ones who fight on die or run. After the fight the log says whether each man who gave up was tied, held, or led to camp and how long each step took. Test riders are not counted as crew pressure by Hostage (ExcludeTestRiders), so crew / surround / outnumbered read 0 - the log and status line say so.";
	}

	public static string OffText()
	{
		return "The combat grit rows are off ([TestBench] CombatGrit=false).";
	}

	public static string StartNote(string code)
	{
		Scenario(code, out var enemies, out var riders);
		return "combat grit (" + enemies + " v " + riders + ")";
	}

	public static bool TryNum(string s, out double v)
	{
		v = 0.0;
		if (string.IsNullOrWhiteSpace(s))
		{
			return false;
		}
		return double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
	}

	public static Decision ParseDecision(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return null;
		}
		bool flag = line.IndexOf("[CREWHOSTAGE] SURRENDER ped=", StringComparison.Ordinal) >= 0;
		bool flag2 = !flag && line.IndexOf("[CREWHOSTAGE] ped=", StringComparison.Ordinal) >= 0 && line.IndexOf(" holds out: ", StringComparison.Ordinal) >= 0;
		if (!flag && !flag2)
		{
			return null;
		}
		Decision decision = new Decision
		{
			Kind = (flag ? "gave" : "holds")
		};
		Match match = RPed.Match(line);
		if (!match.Success)
		{
			return null;
		}
		decision.Ped = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
		int num = line.IndexOf(flag ? "): " : " holds out: ", StringComparison.Ordinal);
		int num2 = (flag ? (num + 3) : (num + " holds out: ".Length));
		if (num >= 0 && num2 < line.Length)
		{
			int num3 = line.IndexOf(" (", num2, StringComparison.Ordinal);
			decision.Verdict = ((num3 > num2) ? line.Substring(num2, num3 - num2) : line.Substring(num2)).Trim();
		}
		match = RHealth.Match(line);
		if (match.Success && TryNum(match.Groups[1].Value, out var v))
		{
			decision.Health = v;
		}
		match = RPress.Match(line);
		if (match.Success)
		{
			decision.PressureHave = int.Parse(match.Groups[1].Value);
			decision.PressureNeed = int.Parse(match.Groups[2].Value);
		}
		match = RCrew.Match(line);
		if (match.Success)
		{
			decision.Crew = int.Parse(match.Groups[1].Value);
			decision.RangeM = int.Parse(match.Groups[2].Value);
		}
		match = RAllies.Match(line);
		if (match.Success)
		{
			decision.Allies = int.Parse(match.Groups[1].Value);
			decision.Healthy = int.Parse(match.Groups[2].Value);
		}
		match = RRatio.Match(line);
		if (match.Success)
		{
			decision.RatioCrew = int.Parse(match.Groups[1].Value);
			decision.RatioHealthy = int.Parse(match.Groups[2].Value);
		}
		match = RSur.Match(line);
		if (match.Success)
		{
			decision.Surround = int.Parse(match.Groups[1].Value);
		}
		match = RAim.Match(line);
		if (match.Success)
		{
			decision.AimNeedMs = int.Parse(match.Groups[1].Value);
		}
		match = RGrit.Match(line);
		if (match.Success)
		{
			decision.Bar = int.Parse(match.Groups[1].Value);
			decision.Th = int.Parse(match.Groups[3].Value);
		}
		decision.Outnumbered = line.IndexOf("outnumbered +3", StringComparison.Ordinal) >= 0;
		decision.TestRiderExcluded = line.IndexOf("test rider", StringComparison.OrdinalIgnoreCase) >= 0;
		int num4 = line.IndexOf("[GRIT] ", StringComparison.Ordinal);
		GritCore.Snap snap = new GritCore.Snap
		{
			Why = ((num4 >= 0) ? line.Substring(num4 + 7) : (decision.Verdict ?? ""))
		};
		GritCore.ParseWhy(snap);
		decision.Gate = snap.Gate ?? "";
		if (decision.Th < 0 && snap.Threshold >= 0)
		{
			decision.Th = snap.Threshold;
		}
		return decision;
	}

	public static List<string> WholeLines(byte[] buf, int n, out int consumed)
	{
		consumed = 0;
		List<string> list = new List<string>();
		int num = -1;
		for (int i = 0; i < n; i++)
		{
			if (buf[i] == 10)
			{
				num = i;
			}
		}
		if (num < 0)
		{
			return list;
		}
		consumed = num + 1;
		string[] array = Encoding.UTF8.GetString(buf, 0, consumed).Split('\n');
		for (int j = 0; j < array.Length; j++)
		{
			string text = array[j].TrimEnd('\r');
			if (text.Length > 0)
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static string ClassifyState(bool exists, bool dead, bool tied, bool handsUp, bool fleeing, bool down)
	{
		if (!exists)
		{
			return "gone";
		}
		if (dead)
		{
			return "dead";
		}
		if (tied)
		{
			return "tied";
		}
		if (handsUp)
		{
			return "hands up";
		}
		if (down)
		{
			return "down";
		}
		if (fleeing)
		{
			return "flee";
		}
		return "fight";
	}

	public static int SurroundPoints(int crew)
	{
		if (crew < 8)
		{
			if (crew < 5)
			{
				return (crew >= 3) ? 1 : 0;
			}
			return 2;
		}
		return 3;
	}

	public static double HpFrac(int hp, int max)
	{
		if (max > 0)
		{
			return Math.Max(0.0, Math.Min(1.0, (double)hp / (double)max));
		}
		return 0.0;
	}

	private static string F2(double v)
	{
		return v.ToString("0.00", CultureInfo.InvariantCulture);
	}

	public static bool TestRidersHidden(Sample s)
	{
		if (s == null || s.RidersNear <= 0)
		{
			return false;
		}
		bool flag = s.D == null || s.D.Crew <= 0;
		return (s.ExclCfg == 1 || (s.ExclCfg == -1 && s.D != null && s.D.TestRiderExcluded)) && flag;
	}

	public static string ExcludedNote()
	{
		return "NOTE: Hostage does not count Test riders as crew pressure (ExcludeTestRiders is on), so crew / surround / outnumbered read 0 in Hostage's own math here even though riders are near. Grit is decided without those points.";
	}

	public static string Format(Sample s)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[GRITLOG] t=").Append(((int)s.TSec).ToString(CultureInfo.InvariantCulture)).Append("s ")
			.Append(s.Label)
			.Append(" ped=")
			.Append(s.Ped)
			.Append(" state=")
			.Append(s.State);
		stringBuilder.Append(" hp=").Append(F2(HpFrac(s.Hp, s.MaxHp))).Append(" (")
			.Append(s.Hp)
			.Append("/")
			.Append(s.MaxHp)
			.Append(")");
		stringBuilder.Append(" wounds=").Append((s.Wounds < 0) ? "?" : s.Wounds.ToString(CultureInfo.InvariantCulture));
		Decision d = s.D;
		string value = ((s.DAgeSec >= 0) ? (" [hostage.log " + s.DAgeSec + "s ago]") : "");
		if (d != null && d.PressureHave >= 0)
		{
			stringBuilder.Append(" pressure=").Append(d.PressureHave).Append("/")
				.Append(d.PressureNeed)
				.Append(value);
		}
		else
		{
			stringBuilder.Append(" pressure=? [no Hostage decision line yet]");
		}
		stringBuilder.Append(" crew20=").Append((d != null && d.Crew >= 0) ? d.Crew.ToString(CultureInfo.InvariantCulture) : "?").Append("(hostage)/")
			.Append(s.RidersNear)
			.Append("(riders here)");
		stringBuilder.Append(" allies=").Append((d != null && d.Allies >= 0) ? d.Allies.ToString(CultureInfo.InvariantCulture) : "?").Append("/")
			.Append(s.AlliesNear)
			.Append("(here)");
		stringBuilder.Append(" healthy=").Append((d != null && d.Healthy >= 0) ? d.Healthy.ToString(CultureInfo.InvariantCulture) : "?").Append("/")
			.Append(s.HealthyNear)
			.Append("(here)");
		stringBuilder.Append(" ratio=").Append((d != null && d.RatioCrew >= 0) ? (d.RatioCrew + ":" + d.RatioHealthy) : "?").Append(" here=")
			.Append(s.RidersNear)
			.Append(":")
			.Append(s.HealthyNear);
		stringBuilder.Append(" surround=").Append((d != null && d.Surround >= 0) ? ("+" + d.Surround) : "?").Append((d != null && d.Outnumbered) ? " outnumbered+3" : "");
		int num = ((d != null && d.Bar >= 0) ? d.Bar : s.LiveBar);
		int num2 = ((d != null && d.Th >= 0) ? d.Th : s.LiveTh);
		stringBuilder.Append(" bar=").Append((num >= 0) ? num.ToString(CultureInfo.InvariantCulture) : "?").Append(" th=")
			.Append((num2 >= 0) ? num2.ToString(CultureInfo.InvariantCulture) : "?");
		string text = ((d != null && !string.IsNullOrEmpty(d.Gate)) ? d.Gate : (s.LiveGate ?? ""));
		stringBuilder.Append(" gate=").Append(string.IsNullOrEmpty(text) ? "?" : text);
		if (d != null)
		{
			stringBuilder.Append(" last-decision=").Append((d.Kind == "gave") ? "GAVE UP" : "holds out");
		}
		stringBuilder.Append(" exclTestRiders=").Append((s.ExclCfg == 1) ? "yes" : ((s.ExclCfg == 0) ? "no" : "?"));
		if (TestRidersHidden(s))
		{
			stringBuilder.Append(" !riders-not-counted");
		}
		return stringBuilder.ToString();
	}

	private static string StepText(int from, int to)
	{
		if (to >= 0)
		{
			if (from < 0)
			{
				return "t=" + to;
			}
			return "+" + (to - from) + " s (t=" + to + ")";
		}
		return "not seen";
	}

	public static string StepsLine(Track t)
	{
		if (!t.GaveUp)
		{
			return t.Label + ": did not give up (" + t.Outcome() + ")";
		}
		int gaveUpAt = t.GaveUpAt;
		string text = string.Concat(t.Label + ": hands up at t=" + t.GaveUpAt + " s (health " + F2(t.GaveUpHp) + ")", " -> tied ", StepText(gaveUpAt, t.TiedAt));
		int num = ((t.TiedAt >= 0) ? t.TiedAt : gaveUpAt);
		string text2 = text + " -> held by Hostage " + StepText(num, t.HeldAt);
		int num2 = ((t.HeldAt >= 0) ? t.HeldAt : num);
		return string.Concat(text2 + " -> led to camp started " + StepText(num2, t.LeadAt), " -> at camp ", StepText((t.LeadAt >= 0) ? t.LeadAt : num2, t.CampAt));
	}

	public static string SummaryLine(string scene, int durationSec, List<Track> foes, int ridersAlive, int ridersDown, int ridersDead, IEnumerable<string> shots)
	{
		int num = foes.Count((Track f) => f.Outcome() == "surrendered" || f.Outcome() == "killed after giving up");
		int num2 = foes.Count((Track f) => f.Outcome() == "died fighting");
		int num3 = foes.Count((Track f) => f.Outcome() == "fled");
		int num4 = foes.Count((Track f) => f.Outcome() == "still fighting" || f.Outcome() == "gone");
		string text = string.Join(", ", from f in foes
			where f.GaveUp
			select f.Label + " " + F2(f.GaveUpHp) + " health at t=" + f.GaveUpAt + "s");
		string text2 = ((shots == null) ? "" : string.Join(", ", shots.OrderBy((string x) => x, StringComparer.Ordinal)));
		return "[GRITLOG] SUMMARY " + scene + " after " + durationSec + " s: " + foes.Count + " enemies: " + num + " surrendered" + ((text.Length > 0) ? (" (" + text + ")") : "") + ", " + num2 + " died fighting, " + num3 + " fled, " + num4 + " still fighting or gone; riders: " + ridersAlive + " fighting, " + ridersDown + " down, " + ridersDead + " dead; who hit whom: " + ((text2.Length > 0) ? text2 : "no hit read");
	}

	public static bool AfterDone(IEnumerable<Track> foes, int sinceFightEndMs)
	{
		List<Track> list = foes.Where((Track f) => f.GaveUp && f.State != "dead" && f.State != "gone").ToList();
		if (list.Count == 0)
		{
			return sinceFightEndMs >= 3000;
		}
		if (list.All((Track f) => f.CampAt >= 0))
		{
			return true;
		}
		return sinceFightEndMs >= 150000;
	}

	public static string StatusEvent(string label, string state, double hp, int tSec)
	{
		return state switch
		{
			"tied" => label + " is tied (t=" + tSec + " s).", 
			"flee" => label + " is running away (t=" + tSec + " s).", 
			"dead" => label + " is dead (t=" + tSec + " s).", 
			"hands up" => label + " gave up at " + F2(hp) + " health (t=" + tSec + " s).", 
			_ => label + " " + state + " (t=" + tSec + " s).", 
		};
	}
}

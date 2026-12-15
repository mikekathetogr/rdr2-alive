using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HostageMod;

public static class AnimLogCore
{
	public sealed class PedState
	{
		public string Logged;

		public string Pending;

		public int PendingCount;

		public int Lines;

		public int LastSeen;
	}

	public sealed class Rate
	{
		public int WindowStart;

		public int Count;

		public bool Started;

		public int Dropped;
	}

	public static bool Enabled = true;

	public const int IntervalDefault = 500;

	public static int IntervalMs = 500;

	public static bool ScanNear = true;

	public const int ScanMsDefault = 2000;

	public static int ScanMs = 2000;

	public const float ScanMDefault = 20f;

	public static float ScanM = 20f;

	public const int PerMinuteDefault = 40;

	public static int MaxPerMinute = 40;

	public static bool RequireLoaded = true;

	public const int MaxTracked = 24;

	public const int MaxProbePerRound = 3;

	public const int MaxLinesPerPed = 30;

	public const int ConfirmProbes = 2;

	public static readonly string[][] Candidates = new string[48][]
	{
		new string[2] { "mech_busted@arrest", "hands_up_loop" },
		new string[2] { "mech_busted@arrest", "hands_up_transition" },
		new string[2] { "mech_busted@arrest", "hands_middle_loop" },
		new string[2] { "mech_busted@arrest", "hands_over_holster_loop" },
		new string[2] { "mech_busted@unapproved", "idle_2_hands_up" },
		new string[2] { "mech_busted@unapproved", "idle_2_hands_up_2h" },
		new string[2] { "mech_busted@unapproved", "hands_up_2_idle" },
		new string[2] { "mech_busted@unapproved", "idle_a" },
		new string[2] { "mech_busted@unapproved", "idle_b" },
		new string[2] { "mech_busted@unapproved", "reach_weapon" },
		new string[2] { "mech_loco_m@generic@reaction@handsup@unarmed@normal", "intro" },
		new string[2] { "mech_loco_m@generic@reaction@handsup@unarmed@normal", "loop" },
		new string[2] { "mech_loco_m@generic@reaction@handsup@unarmed@normal", "outro" },
		new string[2] { "mech_loco_m@generic@reaction@handsup@unarmed@tough", "intro" },
		new string[2] { "mech_loco_m@generic@reaction@handsup@unarmed@tough", "loop" },
		new string[2] { "mech_loco_m@generic@reaction@handsup@unarmed@tough", "outro" },
		new string[2] { "mini_hostage", "gped_host_knl_pre" },
		new string[2] { "mini_hostage", "gped_host_knl_idl" },
		new string[2] { "mini_hostage", "gped_host_knl_stn" },
		new string[2] { "mini_hostage", "gped_host_knl_pst" },
		new string[2] { "mini_hostage", "gped_host_sit_pre" },
		new string[2] { "mini_hostage", "gped_host_sit_idl" },
		new string[2] { "mini_hostage", "gped_host_sit_stn" },
		new string[2] { "mini_hostage", "gped_host_sit_pst" },
		new string[2] { "mech_loco_m@generic@handcuffed@unarmed@idle", "idle" },
		new string[2] { "mech_loco_m@generic@handcuffed@unarmed@idle@_variations", "idle" },
		new string[2] { "mech_loco@generic@handcuffed", "idle" },
		new string[2] { "mech_loco@generic@handcuffed", "sit" },
		new string[2] { "ai_getup@cuffed@base", "back_to_default" },
		new string[2] { "ai_getup@cuffed@base", "front_to_default" },
		new string[2] { "ai_getup@cuffed@base", "left_to_default" },
		new string[2] { "ai_getup@cuffed@base", "right_to_default" },
		new string[2] { "mech_hogtie@human@base", "hogtie_face_down" },
		new string[2] { "mech_hogtie@human@base", "hogtie_face_up" },
		new string[2] { "mech_hogtie@human@base", "hogtie_lt_side" },
		new string[2] { "mech_hogtie@human@base", "hogtie_rt_side" },
		new string[2] { "mech_hogtie@human@idle@ground@calm", "idle" },
		new string[2] { "mech_hogtie@human@idle@ground@passive", "idle" },
		new string[2] { "mech_hogtie@human@idle@ground@struggle", "idle" },
		new string[2] { "mech_hogtie@human@unconscious", "hogtie_face_down" },
		new string[2] { "script_mp@emotes@surrender@male@unarmed@upper", "intro" },
		new string[2] { "script_mp@emotes@surrender@male@unarmed@upper", "loop" },
		new string[2] { "script_mp@emotes@surrender@male@unarmed@upper", "outro" },
		new string[2] { "script_mp@emotes@surrender@male@unarmed@full", "fullbody" },
		new string[2] { "script_re@pick_pocket@surrender", "surrender" },
		new string[2] { "script_mp@bounty@legendary@lbc@ig@lbc_ig1_surrender", "cecil_surrender_loop" },
		new string[2] { "script_story@odr1@ig@ig7_kieran_surrenders", "ig7_surrender_idle_loop_kieran" },
		new string[2] { "mech_loco_m@character@random_event@lone_prisoner@idle", "idle" }
	};

	private static readonly Dictionary<int, string> Causes = new Dictionary<int, string>();

	public static long CostTicks;

	public static long WorstTicks;

	public static int Rounds;

	public static int Probes;

	public static int ClampInterval(int v)
	{
		if (v >= 250)
		{
			if (v <= 5000)
			{
				return v;
			}
			return 5000;
		}
		return 250;
	}

	public static int ClampScanMs(int v)
	{
		if (v >= 1000)
		{
			if (v <= 10000)
			{
				return v;
			}
			return 10000;
		}
		return 1000;
	}

	public static float ClampScanM(float v)
	{
		if (!(v < 5f))
		{
			if (!(v > 40f))
			{
				return v;
			}
			return 40f;
		}
		return 5f;
	}

	public static int ClampPerMinute(int v)
	{
		if (v >= 5)
		{
			if (v <= 200)
			{
				return v;
			}
			return 200;
		}
		return 5;
	}

	public static string[] Dicts()
	{
		HashSet<string> seen = new HashSet<string>();
		List<string> list = new List<string>();
		string[][] candidates = Candidates;
		foreach (string[] c in candidates)
		{
			if (seen.Add(c[0]))
			{
				list.Add(c[0]);
			}
		}
		return list.ToArray();
	}

	public static void NoteCause(int ped, string why)
	{
		if (ped != 0 && !string.IsNullOrEmpty(why))
		{
			if (Causes.Count > 128)
			{
				Causes.Clear();
			}
			if (!(why == "tracked hands-up man") || !Causes.ContainsKey(ped))
			{
				Causes[ped] = why;
			}
		}
	}

	public static string CauseOf(int ped)
	{
		if (!Causes.TryGetValue(ped, out var c))
		{
			return null;
		}
		return c;
	}

	public static void ForgetCause(int ped)
	{
		Causes.Remove(ped);
	}

	public static void ClearCauses()
	{
		Causes.Clear();
	}

	public static string CauseLabel(string why)
	{
		if (why != null && (why == null || why.Length != 0))
		{
			return why switch
			{
				"gave up to you" => "you (aim / E hands up / pressure on him)", 
				"gave up to a crew man" => "crew pressure (gave up to a crew man)", 
				"injured hold-up" => "injured hold-up", 
				"tracked hands-up man" => "hostage hold-up (tracked hands-up man)", 
				_ => why, 
			};
		}
		return "unknown (not seen entering a hold)";
	}

	public static string StateLabel(bool onHandsUpList, bool kneelOrder, bool entering, bool injured, bool downCaptive, string hostageState, bool aimed, bool nearGate)
	{
		List<string> parts = new List<string>();
		if (onHandsUpList)
		{
			parts.Add(kneelOrder ? "kneeling (kneel order)" : (injured ? "injured hold" : (downCaptive ? "down captive" : (entering ? "hands-up (entering)" : "hands-up"))));
		}
		if (!string.IsNullOrEmpty(hostageState) && hostageState != "None")
		{
			parts.Add("hostage " + hostageState.ToLowerInvariant());
		}
		if (parts.Count == 0 && aimed)
		{
			parts.Add("aimed at (not held yet)");
		}
		if (parts.Count == 0 && nearGate)
		{
			parts.Add("nearby (engine says hands-up / hogtied / cuffed)");
		}
		if (parts.Count != 0)
		{
			return string.Join(" + ", parts);
		}
		return "watched";
	}

	public static bool Observe(PedState s, string sig)
	{
		if (s == null || sig == null)
		{
			return false;
		}
		if (s.Logged == sig)
		{
			s.Pending = null;
			s.PendingCount = 0;
			return false;
		}
		if (s.Pending == sig)
		{
			s.PendingCount++;
		}
		else
		{
			s.Pending = sig;
			s.PendingCount = 1;
		}
		if (s.PendingCount < 2)
		{
			return false;
		}
		if (s.Lines >= 30)
		{
			return false;
		}
		s.Logged = sig;
		s.Pending = null;
		s.PendingCount = 0;
		s.Lines++;
		return true;
	}

	public static string Signature(IList<string> playing, int handsUpTask, int playAnimTask, int hogtieTask, bool hogtied, bool cuffed, int scenario)
	{
		StringBuilder sb = new StringBuilder();
		if (playing != null)
		{
			foreach (string p in playing)
			{
				sb.Append(p).Append(';');
			}
		}
		sb.Append('|').Append(handsUpTask).Append(',')
			.Append(playAnimTask)
			.Append(',')
			.Append(hogtieTask)
			.Append('|')
			.Append(hogtied ? 'H' : '-')
			.Append(cuffed ? 'C' : '-')
			.Append(scenario);
		return sb.ToString();
	}

	public static bool Allow(Rate r, int now, int perMinute)
	{
		if (r == null)
		{
			return false;
		}
		if (!r.Started || now - r.WindowStart >= 60000)
		{
			r.Started = true;
			r.WindowStart = now;
			r.Count = 0;
		}
		if (r.Count >= perMinute)
		{
			r.Dropped++;
			return false;
		}
		r.Count++;
		return true;
	}

	public static string CostLine(long freq)
	{
		if (Rounds == 0)
		{
			return null;
		}
		double ms = (double)CostTicks * 1000.0 / (double)freq;
		double worst = (double)WorstTicks * 1000.0 / (double)freq;
		return "[ANIMLOG] cost: " + Rounds.ToString(CultureInfo.InvariantCulture) + " rounds, " + Probes.ToString(CultureInfo.InvariantCulture) + " man-probes, total " + ms.ToString("0.00", CultureInfo.InvariantCulture) + " ms, average " + (ms / (double)Rounds).ToString("0.000", CultureInfo.InvariantCulture) + " ms per round, worst round " + worst.ToString("0.000", CultureInfo.InvariantCulture) + " ms";
	}

	private static string Yn(bool b)
	{
		if (!b)
		{
			return "no";
		}
		return "yes";
	}

	private static string Task(int s)
	{
		if (s != 7)
		{
			return s.ToString(CultureInfo.InvariantCulture);
		}
		return "none";
	}

	public static string Line(int ped, string name, string state, string cause, IList<string> playing, int handsUpTask, int playAnimTask, int hogtieTask, bool hogtied, bool cuffed, int scenario, float distM, IList<string> loaded, bool requireLoaded)
	{
		StringBuilder sb = new StringBuilder("[ANIMLOG] ped=");
		sb.Append(ped).Append(" name=").Append(string.IsNullOrEmpty(name) ? "?" : name)
			.Append(" state=")
			.Append(state)
			.Append(" cause=")
			.Append(CauseLabel(cause));
		sb.Append(" | PLAYING: ");
		if (playing == null || playing.Count == 0)
		{
			sb.Append("none of ").Append(Candidates.Length).Append(" candidates");
		}
		else
		{
			sb.Append(string.Join("; ", playing));
		}
		sb.Append(" | tasks HANDS_UP=").Append(Task(handsUpTask)).Append(" PLAY_ANIM=")
			.Append(Task(playAnimTask))
			.Append(" HOGTIE=")
			.Append(Task(hogtieTask));
		sb.Append(" | hogtied=").Append(Yn(hogtied)).Append(" cuffed=")
			.Append(Yn(cuffed))
			.Append(" scenario=")
			.Append((scenario < 0) ? "?" : Yn(scenario > 0));
		sb.Append(" | d=").Append((distM < 0f) ? "?" : (distM.ToString("0", CultureInfo.InvariantCulture) + "m"));
		sb.Append(" | dicts loaded=").Append(loaded?.Count ?? 0).Append(requireLoaded ? " (only loaded dicts asked)" : " (all asked)");
		return sb.ToString();
	}
}

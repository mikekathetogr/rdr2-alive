using System;
using System.Collections.Generic;
using System.Linq;

namespace TestBench;

public static class AnimPlayerCore
{
	public sealed class Clip
	{
		public string Id;

		public string Group;

		public string Label;

		public string Dict;

		public string Clip1;

		public string Partner;

		public string Then;

		public string ThenPartner;

		public string RoleA;

		public string RoleB;

		public string Cert;

		public string Note;

		public bool Loop;

		public bool IsPair => !string.IsNullOrEmpty(Partner);

		public bool IsChain => !string.IsNullOrEmpty(Then);

		public string LastClip
		{
			get
			{
				if (!IsChain)
				{
					return Clip1;
				}
				return Then;
			}
		}

		public string LastPartner
		{
			get
			{
				if (!IsChain)
				{
					return Partner;
				}
				return ThenPartner;
			}
		}
	}

	public static bool Enabled = true;

	public static float SpawnDistM = 3.5f;

	public static bool HoldLastFrame = true;

	public const int DictTimeoutMs = 4000;

	public const int ModelTimeoutMs = 5000;

	public const int VerifyMs = 900;

	public const int KeepAliveMs = 1500;

	public const int MaxReissue = 3;

	public const int DebounceMs = 300;

	public const int ChainMinMs = 400;

	public const int ChainMaxMs = 5000;

	public const int OverlayMs = 30000;

	public const int IdleCleanupMs = 600000;

	public const int OnMeAutoStopMs = 90000;

	public const float CleanupDistM = 80f;

	public const int SpawnTries = 6;

	public const int SpawnGapMs = 600;

	public static readonly string[] Models = new string[3] { "A_M_M_VALTOWNFOLK_01", "A_M_M_VALTOWNFOLK_02", "A_M_M_VALFARMER_01" };

	public const string Step = "animp";

	public const string GKneelB = "Kneel B (hands on head)";

	public const string GKneelA = "Kneel A (hostage)";

	public const string GStand = "Standing hands up";

	public const string GPair = "Two-person pairs";

	public const string GOther = "Sit / cower / cuffed / other";

	public static readonly string[] Filters = new string[6] { "All clips", "Kneel B (hands on head)", "Kneel A (hostage)", "Standing hands up", "Two-person pairs", "Sit / cower / cuffed / other" };

	private const string BU = "mech_busted@unapproved";

	private const string BA = "mech_busted@arrest";

	private const string MH = "mini_hostage";

	private const string SC = "script_common@other@unapproved";

	private const string LB = "script_mp@bounty@legendary@lbnik@ig@lbnik_ig3_bullettime";

	private const string HU = "mech_loco_m@generic@reaction@handsup@unarmed@";

	public static readonly Clip[] All = new Clip[38]
	{
		C("b-chain", "Kneel B (hands on head)", "B: hands up, drop to kneel (enter + loop)", "mech_busted@unapproved", "idle_2_hands_up", loop: true, "V", "The exact /huk chain: idle_2_hands_up once, then idle_b looped.", "idle_b"),
		C("b-idle-b", "Kneel B (hands on head)", "B: kneel loop idle_b", "mech_busted@unapproved", "idle_b", loop: true, "V", "Loop only. Kneeling, hands on the head, fairly straight back."),
		C("b-exit", "Kneel B (hands on head)", "B: exit hands_up_2_idle (arms drop, stand)", "mech_busted@unapproved", "hands_up_2_idle", loop: false, "V", "One-shot. Play it after the kneel loop to see him stand."),
		C("b-idle-a", "Kneel B (hands on head)", "B?: idle_a (sibling of idle_b)", "mech_busted@unapproved", "idle_a", loop: true, "N", "Same dictionary as idle_b; not in the video."),
		C("b-enter-2h", "Kneel B (hands on head)", "B?: idle_2_hands_up_2h (2-handed enter)", "mech_busted@unapproved", "idle_2_hands_up_2h", loop: false, "N", "Enter variant for a 2-handed weapon; not in the video."),
		C("b-reach", "Kneel B (hands on head)", "B?: reach_weapon", "mech_busted@unapproved", "reach_weapon", loop: false, "N", "In the same dictionary; pose unseen."),
		C("a-chain", "Kneel A (hostage)", "A: mini_hostage kneel enter + loop", "mini_hostage", "gped_host_knl_pre", loop: true, "M", "knl_idl is Hostage's Kneel order today; knl_pre as the enter is a name guess.", "gped_host_knl_idl"),
		C("a-idl", "Kneel A (hostage)", "A: gped_host_knl_idl (Hostage's Kneel)", "mini_hostage", "gped_host_knl_idl", loop: true, "M", "Loop. Used by Hostage today."),
		C("a-pst", "Kneel A (hostage)", "A?: gped_host_knl_pst (exit?)", "mini_hostage", "gped_host_knl_pst", loop: false, "N", "_pst = exit by name only."),
		C("a-stn", "Kneel A (hostage)", "A?: gped_host_knl_stn (kneel to stand?)", "mini_hostage", "gped_host_knl_stn", loop: false, "N", "_stn = stand by name only."),
		C("a-fall", "Kneel A (hostage)", "A?: hostage_fallstoknees + hostage_knees_loop", "script_common@other@unapproved", "hostage_fallstoknees", loop: true, "N", "Name-only: fall to knees once, then the knees loop.", "hostage_knees_loop"),
		C("a-knees-loop", "Kneel A (hostage)", "A?: hostage_knees_loop", "script_common@other@unapproved", "hostage_knees_loop", loop: true, "N", "Loop only; name-only."),
		C("a-stn2", "Kneel A (hostage)", "A?: script_common gped_host_knl_stn", "script_common@other@unapproved", "gped_host_knl_stn", loop: false, "N", "Same clip name as in mini_hostage, other dictionary."),
		C("s-chain", "Standing hands up", "Standing hands up (transition + loop)", "mech_busted@arrest", "hands_up_transition", loop: true, "V", "/hu: transition once, then hands_up_loop (arms out, not on head).", "hands_up_loop"),
		C("s-loop", "Standing hands up", "Standing hands_up_loop only", "mech_busted@arrest", "hands_up_loop", loop: true, "V", "Loop. Arms out at the sides."),
		C("s-mid", "Standing hands up", "Standing hands_middle_loop", "mech_busted@arrest", "hands_middle_loop", loop: true, "N", "Hands at mid-body by name only."),
		C("s-holster", "Standing hands up", "Standing hands_over_holster_loop", "mech_busted@arrest", "hands_over_holster_loop", loop: true, "N", "Hand over holster by name only."),
		C("s-react", "Standing hands up", "Engine hands-up reaction (normal): intro + loop", "mech_loco_m@generic@reaction@handsup@unarmed@normal", "intro", loop: true, "N", "The generic reaction dictionary; intro once, loop after.", "loop"),
		C("s-react-tough", "Standing hands up", "Engine hands-up reaction (tough): intro + loop", "mech_loco_m@generic@reaction@handsup@unarmed@tough", "intro", loop: true, "N", "Tougher variant of the reaction.", "loop"),
		C("s-react-out", "Standing hands up", "Engine hands-up reaction: outro", "mech_loco_m@generic@reaction@handsup@unarmed@normal", "outro", loop: false, "N", "Exit of the normal reaction."),
		C("s-guard", "Standing hands up", "Guard hands-up: handsup_enter + guard_handsup_loop", "script_common@other@unapproved", "handsup_enter", loop: true, "N", "Name-only.", "guard_handsup_loop"),
		C("s-aitemp", "Standing hands up", "ai_temp@base handsup_enter + handsup_base", "ai_temp@base", "handsup_enter", loop: true, "N", "Generic hands up; name-only.", "handsup_base"),
		P("p-lbnik-knees", "Pair: hostage + captor on knees (idle)", "script_mp@bounty@legendary@lbnik@ig@lbnik_ig3_bullettime", "on_knees_idle_hostage", "on_knees_idle_yukon", "hostage", "captor (yukon)", loop: true, "N", "Mission scene clips; both names exist in the dump. Alignment is a guess."),
		P("p-lbnik-enter", "Pair: stand-to-knees, then knees idle", "script_mp@bounty@legendary@lbnik@ig@lbnik_ig3_bullettime", "trans_stand_to_knee_hostage", "trans_stand_to_knee_yukon", "hostage", "captor (yukon)", loop: true, "N", "Enter pair then the knees idle pair.", "on_knees_idle_hostage", "on_knees_idle_yukon"),
		P("p-lbnik-stand", "Pair: standing idles (hostage + captor)", "script_mp@bounty@legendary@lbnik@ig@lbnik_ig3_bullettime", "standing_idles_hostage", "standing_idles_yukon", "hostage", "captor (yukon)", loop: true, "N", "Standing version of the same mission scene."),
		P("p-lbnik-ground", "Pair: on the ground (hostage + captor)", "script_mp@bounty@legendary@lbnik@ig@lbnik_ig3_bullettime", "on_ground_idle_hostage", "on_ground_idle_yukon", "hostage", "captor (yukon)", loop: true, "N", "Ground version of the same mission scene."),
		P("p-arrest", "Pair: arrest from the front (attacker + victim)", "mech_melee@pistol@_male@_ambient@_healthy@_streamed", "arrest_enter_from_front_aiming_v1_att", "arrest_enter_from_front_aiming_v1_vic", "attacker", "victim", loop: false, "M", "The pair family Hostage's crew arrest uses (clip format arrest_enter_from_{side}_aiming_v1_{att|vic})."),
		P("p-untie", "Pair: untie (untier + tied man)", "mech_hogtie@human@base", "untie", "untie_vtm", "untier", "tied man (vtm)", loop: false, "N", "Hogtie dictionary; the _vtm clip is the victim by name."),
		P("p-cutfree", "Pair: cut free (cutter + tied man)", "mech_hogtie@human@base", "cut_free", "cut_free_vtm", "cutter", "tied man (vtm)", loop: false, "N", "Hogtie dictionary; the _vtm clip is the victim by name."),
		C("p-hostage-solo", "Two-person pairs", "Mission hostage idle (no partner clip exists)", "script_mp@bounty@legendary@lbnik@ig@lbnik_ig3_bullettime", "hostage_idle_hostage", loop: true, "N", "This mission clip has NO _yukon twin in the dump, so it plays ONE ped and the screen says so."),
		C("o-sit", "Sit / cower / cuffed / other", "Sit on the ground: gped_host_sit_pre + idl", "mini_hostage", "gped_host_sit_pre", loop: true, "M", "sit_idl is Hostage's Sit order today; sit_pre as the enter is a name guess.", "gped_host_sit_idl"),
		C("o-sit-idl", "Sit / cower / cuffed / other", "Sit loop gped_host_sit_idl", "mini_hostage", "gped_host_sit_idl", loop: true, "M", "Loop. Used by Hostage today."),
		C("o-cuffed", "Sit / cower / cuffed / other", "Cuffed standing idle", "mech_loco_m@generic@handcuffed@unarmed@idle", "idle", loop: true, "M", "Hostage's tied idle. Needs no rope."),
		C("o-surrender-emote", "Sit / cower / cuffed / other", "MP surrender emote: intro + loop", "script_mp@emotes@surrender@male@unarmed@upper", "intro", loop: true, "N", "Upper-body emote; intro once, loop after.", "loop"),
		C("o-cower", "Sit / cower / cuffed / other", "Cower (base)", "amb_temp@code_human_cower@male@base", "base", loop: true, "N", "CODE_HUMAN_COWER male base loop."),
		C("o-cower2", "Sit / cower / cuffed / other", "Cower (crowd control)", "script_common@crowd_control@unapproved@a@ped_d@cower", "cower", loop: true, "N", "Loop."),
		C("o-pickpocket", "Sit / cower / cuffed / other", "Pickpocket surrender", "script_re@pick_pocket@surrender", "surrender", loop: true, "N", "Loop unknown."),
		C("o-hogtie-calm", "Sit / cower / cuffed / other", "Hogtied on the ground (calm idle)", "mech_hogtie@human@idle@ground@calm", "idle", loop: true, "N", "Ground idle of a hogtied man; may need his hands tied to look right.")
	};

	public static int FilterIdx = 0;

	public static int Cur = 0;

	public static readonly Dictionary<string, string> Results = new Dictionary<string, string>();

	public const int FlagOnce = 0;

	public const int FlagLoop = 1;

	public const int FlagHold = 2;

	private static Clip C(string id, string group, string label, string dict, string clip, bool loop, string cert, string note, string then = null)
	{
		return new Clip
		{
			Id = id,
			Group = group,
			Label = label,
			Dict = dict,
			Clip1 = clip,
			Loop = loop,
			Cert = cert,
			Note = note,
			Then = then,
			RoleA = "ped",
			RoleB = null
		};
	}

	private static Clip P(string id, string label, string dict, string a, string b, string roleA, string roleB, bool loop, string cert, string note, string thenA = null, string thenB = null)
	{
		return new Clip
		{
			Id = id,
			Group = "Two-person pairs",
			Label = label,
			Dict = dict,
			Clip1 = a,
			Partner = b,
			RoleA = roleA,
			RoleB = roleB,
			Loop = loop,
			Cert = cert,
			Note = note,
			Then = thenA,
			ThenPartner = thenB
		};
	}

	public static List<Clip> Visible()
	{
		string f = Filters[Math.Max(0, Math.Min(Filters.Length - 1, FilterIdx))];
		if (FilterIdx != 0)
		{
			return All.Where((Clip c) => c.Group == f).ToList();
		}
		return All.ToList();
	}

	public static Clip Current()
	{
		List<Clip> list = Visible();
		if (list.Count == 0)
		{
			return null;
		}
		Cur = Math.Max(0, Math.Min(list.Count - 1, Cur));
		return list[Cur];
	}

	public static Clip Move(int d)
	{
		List<Clip> list = Visible();
		if (list.Count == 0)
		{
			return null;
		}
		Cur = ((Cur + d) % list.Count + list.Count) % list.Count;
		return list[Cur];
	}

	public static string NextFilter()
	{
		FilterIdx = (FilterIdx + 1) % Filters.Length;
		Cur = 0;
		return "Clip list: " + Filters[FilterIdx] + " (" + Visible().Count + " clips).";
	}

	public static string ResultTag(Clip c)
	{
		if (c == null)
		{
			return "";
		}
		if (!Results.TryGetValue(c.Id, out var value))
		{
			return "";
		}
		if (!(value == "played"))
		{
			return "  [DID NOT PLAY]";
		}
		return "  [played ok]";
	}

	public static bool Debounced(int now, int last)
	{
		if (last != 0 && now - last >= 0)
		{
			return now - last < 300;
		}
		return false;
	}

	public static int FlagsFor(Clip c, int stage)
	{
		if (c == null)
		{
			return 0;
		}
		if (stage != 2 && c.IsChain)
		{
			return 0;
		}
		if (c.Loop)
		{
			return 1;
		}
		if (!HoldLastFrame)
		{
			return 0;
		}
		return 2;
	}

	public static float ClampDist(float v)
	{
		if (!(v < 2f))
		{
			if (!(v > 8f))
			{
				return v;
			}
			return 8f;
		}
		return 2f;
	}

	public static string CertText(Clip c)
	{
		if (c != null)
		{
			if (!(c.Cert == "V"))
			{
				if (!(c.Cert == "M"))
				{
					return "name only (pose unseen)";
				}
				return "used by our mods";
			}
			return "VERIFIED on video";
		}
		return "";
	}

	public static string Short(Clip c)
	{
		if (c != null)
		{
			return c.Dict + " / " + c.Clip1 + (c.IsChain ? (" > " + c.Then) : "") + (c.IsPair ? (" + " + c.Partner) : "");
		}
		return "(no clip)";
	}

	public static string Position()
	{
		List<Clip> list = Visible();
		if (list.Count != 0)
		{
			return Math.Min(Cur, list.Count - 1) + 1 + "/" + list.Count;
		}
		return "0/0";
	}

	public static string PartnerLine(Clip c)
	{
		if (c == null)
		{
			return "";
		}
		if (c.IsPair)
		{
			return "Pair: ped A = " + c.RoleA + " (" + c.Clip1 + "), ped B = " + c.RoleB + " (" + c.Partner + "). Partner clip found.";
		}
		if (c.Group == "Two-person pairs")
		{
			return "Solo: this clip has no partner clip in the dump, only ONE ped plays it.";
		}
		return "Solo clip: one ped.";
	}

	public static string Fit(string t)
	{
		if (t.Length > 52)
		{
			return t.Substring(0, 50) + "..";
		}
		return t;
	}

	public static string RowLabel(string id)
	{
		Clip clip = Current();
		switch (id)
		{
		case "applay":
			if (!Enabled)
			{
				return "Animation player is off";
			}
			return Fit("PLAY " + Position() + " " + ((clip == null) ? "(none)" : clip.Label) + ResultTag(clip));
		case "apnext":
			return "Next clip   (now " + Position() + ")";
		case "apprev":
			return "Previous clip   (now " + Position() + ")";
		case "apnextplay":
			return "Next clip + play it";
		case "apprevplay":
			return "Previous clip + play it";
		case "apstop":
			return "STOP / RESET (removes the spawned peds)";
		case "apme":
			return "Extra: play it on ME";
		case "apnear":
			return "Extra: play it on the NEAREST ped";
		case "apgroup":
			return Fit("List: " + Filters[FilterIdx] + " (" + Visible().Count + ")");
		default:
			return id;
		}
	}

	public static string RowDo(string id)
	{
		if (!Enabled)
		{
			return "Animation player is off (TestBench.ini [AnimPlayer] Enabled=false).";
		}
		Clip clip = Current();
		string text = ((clip == null) ? "No clip." : ("Now: " + Position() + " " + Short(clip) + " - " + CertText(clip) + "."));
		switch (id)
		{
		case "applay":
			return "Press Enter: " + ((clip != null && clip.IsPair) ? "TWO peds" : "one ped") + " spawn " + SpawnDistM.ToString("0.#") + " m in front of you, facing you, and play this clip. " + text;
		case "apnext":
		case "apprev":
			return "Press Enter to step the clip. " + text;
		case "apnextplay":
		case "apprevplay":
			return "Press Enter: step the clip and play it at once on the spawned ped(s). " + text;
		case "apstop":
			return "Press Enter: stops the clip, clears the tasks, removes the peds this menu spawned, and puts you / a borrowed ped back to normal.";
		case "apme":
			return "Press Enter: plays it on you (the clip loops until you press STOP / RESET). A pair clip also spawns the partner next to you. " + text;
		case "apnear":
			return "Press Enter: plays it on the nearest ordinary townsman within 12 m (never crew, held, hurt or mission men). STOP / RESET gives him back. " + text;
		case "apgroup":
			return "Press Enter to switch the list: All, Kneel B, Kneel A, Standing hands up, Two-person pairs, Sit / cower / other.";
		default:
			return text;
		}
	}

	public static string RowSee(string id)
	{
		Clip clip = Current();
		if (clip == null)
		{
			return "";
		}
		if (id == "apstop")
		{
			return "The spawned peds vanish and you stand normally again.";
		}
		if (id == "apgroup")
		{
			return "The clip counter and the clip name change.";
		}
		return clip.Note + " " + PartnerLine(clip);
	}

	public static bool IsRow(string id)
	{
		if (id != null && id.StartsWith("ap", StringComparison.Ordinal))
		{
			switch (id)
			{
			default:
				return id == "apgroup";
			case "applay":
			case "apnext":
			case "apprev":
			case "apnextplay":
			case "apprevplay":
			case "apstop":
			case "apme":
			case "apnear":
				return true;
			}
		}
		return false;
	}

	public static string LogLine(string dict, string clip, string target, string result)
	{
		return "[ANIMPLAY] dict=" + dict + " clip=" + clip + " target=" + target + " result=" + result;
	}
}

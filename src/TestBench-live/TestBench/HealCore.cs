using System;
using System.Collections.Generic;

namespace TestBench;

public static class HealCore
{
	public sealed class Job
	{
		public int Patient;

		public int Phase;

		public string Healer;

		public string PatientName;

		public string Who;

		public string Kind;
	}

	public sealed class Snap
	{
		public bool OutfitUp;

		public bool HealOn;

		public bool MedicUp;

		public int Choice = -1;

		public int Treated;

		public int Runs;

		public string LastWait;

		public string Token;

		public string Error;

		public bool Quiet;

		public List<Job> Jobs = new List<Job>();
	}

	public const string Step = "healcap";

	public const string RowId = "healcap";

	public const string WoundSpec = "Flesh@LUpperArm";

	public const int WatchMs = 90000;

	public const int QuietMs = 8000;

	public const int WantChoice = 1;

	public static bool Enabled = true;

	public static string Label()
	{
		return "Capture then heal (gang first)";
	}

	public static string ChoiceName(int c)
	{
		return c switch
		{
			0 => "my gang", 
			2 => "everyone wounded", 
			1 => "take hostages and heal them", 
			_ => "unknown", 
		};
	}

	public static int FromSave(int saved)
	{
		if (saved < 1 || saved > 3)
		{
			return 1;
		}
		return saved - 1;
	}

	public static int ToSave(int c)
	{
		return ((c >= 0) ? ((c > 2) ? 2 : c) : 0) + 1;
	}

	public static void Place(string role, out float dist, out float side)
	{
		dist = 4f;
		side = 0f;
		if (role == "hurtcrew")
		{
			dist = 4f;
			side = -25f;
		}
		else if (role == "patient")
		{
			dist = 8f;
			side = 0f;
		}
		else
		{
			dist = 4f;
			side = 0f;
		}
	}

	public static int Jobs()
	{
		return 3;
	}

	public static string DoText()
	{
		return "Press Enter twice. Open country or a quiet street. A healer, a wounded rider, and a man to capture and heal spawn in front of you. Stand back and wait until it is quiet (about 8 s after any fighting). This row sets F3 heal to 'take hostages and heal them' for the test only, then puts it back; Outfit.ini is not edited.";
	}

	public static string SeeText()
	{
		return "Your healer patches up your wounded rider first, then the captive. A free enemy is never healed until captured. Status line + Outfit.log HEAL / 'patched up'.";
	}

	public static string WatchIntro()
	{
		return "Watch: your healer sees to your wounded rider first, then the captive, once it is quiet (about 8 s). A free enemy is never healed until captured. F3 heal is 'take hostages and heal them' for this test only (live choice; Outfit.ini is not edited). Outfit.log HEAL / 'patched up'.";
	}

	public static string StartNote()
	{
		return "A healer, a wounded rider, and a man to capture are coming. Stand back.";
	}

	public static string ModeLine(bool healOn, bool medicUp, int choice, bool toggled)
	{
		if (!healOn)
		{
			return "Heal wounded is off ([Heal] Enabled=false). Turn it on and reload Outfit (Insert) or restart, then run this row again. Outfit.ini is not edited.";
		}
		if (!medicUp)
		{
			return "Wounds medic API is not up (need Wounds 0.8.5+). Healing will not start.";
		}
		string text = "F3 heal is '" + ChoiceName(choice) + "'";
		if (toggled && choice == 1)
		{
			return text + " for this test only (live choice; Outfit.ini is not edited). The previous choice is put back when the scene ends.";
		}
		if (choice == 1)
		{
			return text + " (already the right choice). Outfit.ini is not edited.";
		}
		return text + ". This row could not set the live choice to 'take hostages and heal them'. The captive will not be treated on 'my gang'. Outfit.ini is not edited.";
	}

	public static bool IsFreeEnemyWait(string lastWait)
	{
		if (!string.IsNullOrEmpty(lastWait))
		{
			return lastWait.IndexOf("free enemy", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public static bool IsGang(string who)
	{
		if (!string.IsNullOrEmpty(who))
		{
			return who.IndexOf("Gang", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public static bool IsCaptive(string who)
	{
		if (!string.IsNullOrEmpty(who))
		{
			if (who.IndexOf("Captive", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return who.IndexOf("CapturedLaw", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}

	public static string PassBoth()
	{
		return "PASS: your rider was seen to first, then the captive. Both patched up.";
	}

	public static string PassGangThenCaptiveRun()
	{
		return "PASS so far: your rider was seen to first; now the captive is being seen to.";
	}

	public static string PassGangRun()
	{
		return "PASS so far: your man is seeing to your rider (gang first).";
	}

	public static string PassCaptiveOnly()
	{
		return "The captive is being seen to, but the wounded rider was not seen first. Keep watching.";
	}

	public static string FreeEnemyLine()
	{
		return "A free enemy is nearby - capture him first (healing is on hold).";
	}

	public static string WaitingQuiet()
	{
		return "Waiting for it to go quiet (~8 s). Then your man should treat the rider first, then the captive.";
	}

	public static string Format(Snap s, bool sawGang, bool sawCaptive, bool wounded, bool captured, int treatedHere)
	{
		if (s == null)
		{
			return "HEAL: Outfit is not running.";
		}
		if (!string.IsNullOrEmpty(s.Error))
		{
			return s.Error;
		}
		if (!s.OutfitUp)
		{
			return "HEAL: Outfit is not running.";
		}
		if (!s.HealOn)
		{
			return "Heal wounded is off. Turn [Heal] Enabled=true and reload Outfit.";
		}
		if (!s.MedicUp)
		{
			return "Wounds medic API is not up - healing will not start.";
		}
		if (IsFreeEnemyWait(s.LastWait))
		{
			return FreeEnemyLine();
		}
		if (sawGang && sawCaptive && treatedHere >= 2)
		{
			return PassBoth();
		}
		if (sawGang && HasWho(s, IsCaptive))
		{
			return PassGangThenCaptiveRun();
		}
		if (HasWho(s, IsGang))
		{
			return PassGangRun();
		}
		if (!sawGang && HasWho(s, IsCaptive))
		{
			return PassCaptiveOnly();
		}
		if (captured && wounded)
		{
			if (!string.IsNullOrEmpty(s.LastWait) && s.LastWait.IndexOf("waits", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return TrimWait(s.LastWait);
			}
			if (s.Quiet)
			{
				return "It's quiet. Waiting for your healer to start (gang first, then the captive). Treated " + s.Treated + " this session.";
			}
			return WaitingQuiet();
		}
		if (wounded && !captured)
		{
			return "Both men are wounded. Capturing the stranger...";
		}
		if (!wounded)
		{
			return "Waiting to wound the rider and the stranger (standing, awake, free - a downed body is never written to).";
		}
		return "HEAL choice='" + ChoiceName(s.Choice) + "'. Treated " + s.Treated + ".";
	}

	public static string StatusKey(Snap s, bool sawGang, bool sawCaptive, bool wounded, bool captured, int treatedHere)
	{
		if (s == null)
		{
			return "none";
		}
		string text = "";
		if (s.Jobs != null)
		{
			foreach (Job job in s.Jobs)
			{
				text = text + job.Who + job.Phase + ",";
			}
		}
		return s.Choice + "|" + treatedHere + "|" + text + "|" + (sawGang ? "g" : "") + (sawCaptive ? "c" : "") + "|" + (wounded ? "w" : "") + (captured ? "k" : "") + "|" + (IsFreeEnemyWait(s.LastWait) ? "fe" : "") + "|" + (s.Quiet ? "q" : "n");
	}

	private static bool HasWho(Snap s, Func<string, bool> pred)
	{
		if (s?.Jobs == null)
		{
			return false;
		}
		foreach (Job job in s.Jobs)
		{
			if (pred(job.Who))
			{
				return true;
			}
		}
		return false;
	}

	private static string TrimWait(string w)
	{
		if (string.IsNullOrEmpty(w))
		{
			return WaitingQuiet();
		}
		if (w.Length > 140)
		{
			return w.Substring(0, 137) + "...";
		}
		return w;
	}
}

using System;
using System.Collections.Generic;

namespace TestBench;

public static class CprCore
{
	public sealed class Job
	{
		public int Patient;

		public int Helper;

		public string PatientName;

		public string HelperName;

		public string Pulse;

		public bool Asked;
	}

	public sealed class Snap
	{
		public bool OutfitUp;

		public bool CprOn;

		public bool WoundsUp;

		public int Runs;

		public string Revivable;

		public string Error;

		public List<Job> Jobs = new List<Job>();
	}

	public const string Step = "crewcpr";

	public const string RowId = "crewcpr";

	public const string WoundSpec = "Concussion@Head";

	public const int WatchMs = 120000;

	public const int CalmMs = 8000;

	public static bool Enabled = true;

	public static string Label()
	{
		return "Crew CPR on a downed rider";
	}

	public static void Place(string role, out float dist, out float side)
	{
		if (role == "patient")
		{
			dist = 4f;
			side = 20f;
		}
		else
		{
			dist = 4f;
			side = 0f;
		}
	}

	public static int Jobs()
	{
		return 2;
	}

	public static string DoText()
	{
		return "Press Enter twice. Open country, stay calm, no fighting. Two riders spawn close together. This row may give the patient a standing concussion (Wounds' own command) only while he is standing, awake and free; once he is down, the body is never written to and revive is never called from here. If he stays on his feet, a short knockout or fight can put him down, then stay calm. UNTESTED until you run this row.";
	}

	public static string SeeText()
	{
		return "UNTESTED: the other rider kneels (about 8 s, within 12 m, calm) and Outfit asks Wounds to revive him. Dead-final is never touched. Status line + Outfit.log CREW_CPR. The old 'Hurt men break off, rejoin; CPR' fight helper is unchanged.";
	}

	public static string WatchIntro()
	{
		return "Stand back and stay calm (~8 s, no fighting). Once one rider is down or no-pulse, the other should kneel and try CPR. Dead-final is never touched. Outfit.log CREW_CPR. UNTESTED until you finish this run.";
	}

	public static string StartNote()
	{
		return "Two test riders are coming. Stand back and stay calm.";
	}

	public static string Off()
	{
		return "Crew CPR is off ([CrewCpr] Enabled=false). Turn it on and reload Outfit, then run this row again. Outfit.ini is not edited.";
	}

	public static string NoOutfit()
	{
		return "Outfit is not running. Need Outfit 0.7.103+ (live 0.7.322).";
	}

	public static string NoWounds()
	{
		return "Wounds is not running (need Wounds 0.9.8.9+ / live 0.9.9.37 for revive).";
	}

	public static string StillUp()
	{
		return "He's still on his feet. This row will not force a death or write to a downed body. A short knockout or fight can put him down; then stay calm. The scene keeps watching.";
	}

	public static string HandsOff()
	{
		return "He's down. This row will not touch the body. Stay calm; your other rider should kneel.";
	}

	public static string DeadFinal()
	{
		return "He's gone (dead-final). CPR will not start, and nothing is undone.";
	}

	public static string PassStart(string helper, string patient, string pulse)
	{
		return "PASS so far: " + helper + " is helping " + patient + " (" + pulse + "). After about 8 s Outfit asks Wounds to revive him. Outfit.log CREW_CPR. UNTESTED until you confirm this in game.";
	}

	public static string PassBack(string helper, string patient)
	{
		return "PASS: " + helper + " brought " + patient + " back. Outfit.log CREW_CPR. UNTESTED until you confirm this in game.";
	}

	public static string Waiting()
	{
		return "Waiting for a rider to go down or no-pulse, then for CPR...";
	}

	public static bool IsDeadFinal(string pulse)
	{
		if (!string.IsNullOrEmpty(pulse))
		{
			return pulse.IndexOf("dead-final", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public static bool NeedsCpr(string pulse)
	{
		if (string.IsNullOrEmpty(pulse))
		{
			return false;
		}
		string text = pulse.Trim().ToLowerInvariant();
		if (!(text == "downed") && !(text == "no-pulse"))
		{
			return text == "down";
		}
		return true;
	}

	public static string Format(Snap s, bool patientDown, string bodyState)
	{
		if (s == null)
		{
			return "CPR: Outfit is not running.";
		}
		if (!string.IsNullOrEmpty(s.Error))
		{
			return s.Error;
		}
		if (!s.OutfitUp)
		{
			return NoOutfit();
		}
		if (!s.WoundsUp)
		{
			return NoWounds();
		}
		if (!s.CprOn)
		{
			return Off();
		}
		if (IsDeadFinal(s.Revivable) || IsDeadFinal(bodyState))
		{
			return DeadFinal();
		}
		if (s.Jobs != null)
		{
			using List<Job>.Enumerator enumerator = s.Jobs.GetEnumerator();
			if (enumerator.MoveNext())
			{
				Job current = enumerator.Current;
				string helper = (string.IsNullOrEmpty(current.HelperName) ? "Your man" : current.HelperName);
				string patient = (string.IsNullOrEmpty(current.PatientName) ? "your man" : current.PatientName);
				if (current.Asked)
				{
					return PassBack(helper, patient);
				}
				return PassStart(helper, patient, string.IsNullOrEmpty(current.Pulse) ? "CPR" : current.Pulse);
			}
		}
		if (patientDown)
		{
			return HandsOff();
		}
		if (!string.IsNullOrEmpty(bodyState) && bodyState != "awake")
		{
			return HandsOff();
		}
		return StillUp();
	}

	public static string StatusKey(Snap s, bool patientDown, string bodyState)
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
				text = text + job.Pulse + (job.Asked ? "a" : "") + ",";
			}
		}
		return (s.CprOn ? "y" : "n") + "|" + (patientDown ? "d" : "u") + "|" + bodyState + "|" + s.Revivable + "|" + text;
	}
}

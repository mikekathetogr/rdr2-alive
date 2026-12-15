using System;
using System.Collections.Generic;

namespace TestBench;

public static class CarryCore
{
	public sealed class Job
	{
		public int Cargo;

		public int Phase;

		public string Who;

		public string CargoName;

		public string Kind;
	}

	public sealed class Snap
	{
		public bool OutfitUp;

		public bool CampSet;

		public bool Enabled;

		public bool CarryOn;

		public bool Pressed;

		public int Runs;

		public int Bodies;

		public int Tied;

		public int Hands;

		public string Error;

		public List<Job> Jobs = new List<Job>();
	}

	public const string Step = "crewcarry";

	public const string RowId = "crewcarry";

	public const int WatchMs = 180000;

	public static bool Enabled = true;

	public static string Label()
	{
		return "Crew carry fallen and hostages";
	}

	public static void Place(string role, out float dist, out float side)
	{
		if (role == "carrier2")
		{
			dist = 4f;
			side = 25f;
		}
		else if (role == "captive")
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
		return "Press Enter twice. Be near your Outfit camp or anywhere a ride back is fine. Two of your men and a captive spawn. This row turns 'Carry the fallen and hostages' on for the test only, then starts F2 Go back to camp; Outfit.ini is not edited. UNTESTED until you run this row.";
	}

	public static string SeeText()
	{
		return "UNTESTED: one man carries a hogtied hostage or leads a tied / hands-up one back to camp. A fallen crew body is carried first if one is already nearby. A downed body is never written to. Status line + Outfit.log [GOCAMP].";
	}

	public static string WatchIntro()
	{
		return "Watch: your men go back to camp, taking the hostage (carried if hogtied, led if tied or hands-up). A fallen crew body is carried first if one is already nearby. Outfit.log [GOCAMP]. UNTESTED until you finish this run.";
	}

	public static string StartNote()
	{
		return "Two riders and a man to capture are coming. Stand back.";
	}

	public static string NoCamp()
	{
		return "No camp is set. Set your Outfit camp first, then run this row again.";
	}

	public static string Off()
	{
		return "Go back to camp is off ([GoCamp] Enabled=false). Turn it on and reload Outfit, then run this row again. Outfit.ini is not edited.";
	}

	public static string NoOutfit()
	{
		return "Outfit is not running. Need Outfit 0.7.316+ (live 0.7.322).";
	}

	public static string PassCarry(string who, string what)
	{
		return "PASS so far: " + who + " is taking " + what + " back to camp (carry / lead). Outfit.log [GOCAMP]. UNTESTED until you confirm this in game.";
	}

	public static string PassHome()
	{
		return "Your men were sent home, but nobody took the hostage (he may not be in range, or there is no free cage, pole or wagon). Check Outfit.log [GOCAMP].";
	}

	public static string Waiting()
	{
		return "Waiting for your men to pick up or lead the hostage back to camp...";
	}

	public static bool IsLoad(string kind)
	{
		if (!string.IsNullOrEmpty(kind))
		{
			if (kind.IndexOf("Tied", StringComparison.OrdinalIgnoreCase) < 0 && kind.IndexOf("Hands", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return kind.IndexOf("Body", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}

	public static string KindWord(string kind)
	{
		if (string.IsNullOrEmpty(kind))
		{
			return "a load";
		}
		if (kind.IndexOf("Body", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "a fallen man";
		}
		if (kind.IndexOf("Tied", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "a hogtied hostage";
		}
		if (kind.IndexOf("Hands", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "a tied or hands-up hostage";
		}
		return kind;
	}

	public static string Format(Snap s)
	{
		if (s == null)
		{
			return "CARRY: Outfit is not running.";
		}
		if (!string.IsNullOrEmpty(s.Error))
		{
			return s.Error;
		}
		if (!s.OutfitUp)
		{
			return NoOutfit();
		}
		if (!s.Enabled)
		{
			return Off();
		}
		if (!s.CampSet)
		{
			return NoCamp();
		}
		if (s.Jobs != null)
		{
			foreach (Job job in s.Jobs)
			{
				if (IsLoad(job.Kind))
				{
					string who = (string.IsNullOrEmpty(job.Who) ? "Your man" : job.Who);
					string what = (string.IsNullOrEmpty(job.CargoName) ? KindWord(job.Kind) : (job.CargoName + " (" + KindWord(job.Kind) + ")"));
					return PassCarry(who, what);
				}
			}
		}
		if (s.Pressed && s.Runs == 0)
		{
			return PassHome();
		}
		return Waiting();
	}

	public static string StatusKey(Snap s)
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
				text = text + job.Kind + job.Who + job.Phase + ",";
			}
		}
		return (s.CampSet ? "c" : "n") + (s.CarryOn ? "y" : "n") + (s.Pressed ? "p" : "") + "|" + s.Runs + "|" + text;
	}
}

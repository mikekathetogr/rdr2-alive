using System;

namespace TestBench;

public static class LeadCore
{
	public sealed class Snap
	{
		public bool CampKnown;

		public bool Leading;

		public bool Arrived;

		public bool Riding;

		public int Kept;

		public string SpeedName;

		public float CampDist = -1f;

		public int ArrivedAt;

		public string Name;

		public string Error;
	}

	public const string Step = "leadbase";

	public const string RowId = "leadbase";

	public const int WatchMs = 1800000;

	public const float MinStartM = 30f;

	public const int BandM = 50;

	public static bool Enabled = true;

	public const string BumpRowId = "leadbump";

	public const string SpeedRowId = "leadspeed";

	public static string BumpLabel()
	{
		return "Lead him, walk into him: he keeps following";
	}

	public static string SpeedLabel()
	{
		return "Lead him, change his escort speed";
	}

	public static string BumpDo()
	{
		return "Press Enter twice. Be at least 30 m from your Outfit camp. A tied man spawns in front of you and follows you toward camp. Walk, then walk into his back with your gun out so Arthur bumps him (do it two or three times). Outfit.ini is not edited. UNTESTED until you run this row.";
	}

	public static string BumpSee()
	{
		return "After each bump he plays the vanilla hand-push, then walks behind you again; he does NOT stop and the lead is not cancelled. The status line counts the bumps kept as Follow; Hostage.log has [LEADCAMP] ... walk-in bump over - Follow order given back. If the lead ends, the status line says so and points at the [LEADCAMP] END line.";
	}

	public static string SpeedDo()
	{
		return "Press Enter twice. Be at least 30 m from your Outfit camp. A tied man spawns and follows you. Hold G on him, pick the Escort speed row in the grey panel and accept: Walk > Brisk > Run > Walk. Walk away from him and watch his pace. Outfit.ini is not edited. UNTESTED until you run this row.";
	}

	public static string SpeedSee()
	{
		return "Each accept shows 'Escort speed: <name>' and he follows at that pace right away (Walk = the old pace). The status line shows the current speed. Hostage.log [LEADCAMP] [LEADFOLLOW] escort speed ...";
	}

	public static string EndedNote(int kept)
	{
		if (kept <= 0)
		{
			return " Reason: Hostage.log [LEADCAMP] END line.";
		}
		return " (He was bumped " + kept + "x and kept following before this.)";
	}

	public static string Label()
	{
		return "Go back to base with a held man";
	}

	public static void Place(out float dist, out float side)
	{
		dist = 6f;
		side = 0f;
	}

	public static int Jobs()
	{
		return 1;
	}

	public static int DistBand(float m)
	{
		if (m < 0f)
		{
			m = 0f;
		}
		return (int)(Math.Round((double)m / 50.0) * 50.0);
	}

	public static string DoText()
	{
		return "Press Enter twice. Be at least 30 m from your Outfit camp (if you are already at camp, ride out first). A tied man spawns in front of you and starts following you to camp. Walk or ride there - if you mount next to him he rides behind you. Outfit.ini is not edited. UNTESTED until you run this row.";
	}

	public static string SeeText()
	{
		return "UNTESTED: he walks behind you to camp (or rides along if you mount next to him). At camp he is handed to Outfit (shackled) or left tied there. Status line + Hostage.log [LEADCAMP].";
	}

	public static string WatchIntro()
	{
		return "Walk or ride to camp. He follows you. Get on your horse next to him and he rides along. Hostage.log [LEADCAMP]. UNTESTED until you finish this run.";
	}

	public static string StartNote()
	{
		return "A man is being tied, then he will follow you to camp. Stand back a moment.";
	}

	public static string NoCamp()
	{
		return "No camp is set. Set your Outfit camp first, then run this row again.";
	}

	public static string TooClose(int m)
	{
		return "You are already at camp (" + m + " m). Ride at least 30 m away, then run this row so you can walk him back.";
	}

	public static string NoHostage()
	{
		return "Hostage is not running (need Hostage 0.6.58+ / live 0.6.85). Cannot start the lead.";
	}

	public static string PassArrived()
	{
		return "PASS: he arrived at camp. Hostage hands him to Outfit (shackle) or leaves him tied there. Hostage.log [LEADCAMP] ARRIVED. UNTESTED until you confirm this in game.";
	}

	public static string Leading(int band, bool riding)
	{
		if (!riding)
		{
			return "Leading him to camp (about " + band + " m). He walks behind you. Mount next to him and he rides along.";
		}
		return "Leading him to camp (about " + band + " m). He is riding behind you.";
	}

	public static string Lag()
	{
		return "He fell too far behind - the lead was cancelled and he stays put. Try again, and go slower or wait for him.";
	}

	public static string Grabbed()
	{
		return "Let go of him first, then run this row again (Lead to camp will not start while you are holding him).";
	}

	public static string Format(Snap s)
	{
		if (s == null)
		{
			return "LEAD: Hostage is not running.";
		}
		if (!string.IsNullOrEmpty(s.Error))
		{
			return s.Error;
		}
		if (s.Arrived)
		{
			return PassArrived();
		}
		if (s.Leading)
		{
			return Leading(DistBand(s.CampDist), s.Riding) + Extra(s);
		}
		if (!s.CampKnown)
		{
			return NoCamp();
		}
		return "Waiting for the lead to start...";
	}

	public static string Extra(Snap s)
	{
		if (s == null)
		{
			return "";
		}
		string text = "";
		if (s.Kept > 0)
		{
			text = text + " Bumped " + s.Kept + "x and he kept following (the bump fix works).";
		}
		if (!string.IsNullOrEmpty(s.SpeedName) && s.SpeedName != "Walk")
		{
			text = text + " Escort speed: " + s.SpeedName + ".";
		}
		return text;
	}

	public static string StatusKey(Snap s)
	{
		if (s == null)
		{
			return "none";
		}
		return (s.CampKnown ? "c" : "n") + "|" + DistBand(s.CampDist) + "|" + (s.Leading ? "l" : "") + (s.Arrived ? "a" : "") + (s.Riding ? "r" : "") + "|" + s.Kept + "|" + s.SpeedName;
	}
}

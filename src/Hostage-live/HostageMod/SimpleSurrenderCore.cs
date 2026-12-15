using System;

namespace HostageMod;

public static class SimpleSurrenderCore
{
	public enum Phase
	{
		None,
		Building,
		Ready,
		Refuses,
		Yes
	}

	public struct Status
	{
		public Phase Phase;

		public bool Yes;

		public bool WillGive;

		public int Bar;

		public string Why;

		public bool Known => Phase != Phase.None;
	}

	public static bool Enabled = true;

	public static bool ShowLine = true;

	public static bool NoFake = true;

	public const int BarWidth = 20;

	public static int GritBar(int grit, int threshold, bool gives)
	{
		if (gives)
		{
			return 100;
		}
		if (grit < 0)
		{
			return 0;
		}
		int span = Math.Max(1, 100 - threshold);
		int b = (int)Math.Round((double)Math.Max(0, Math.Min(100, 100 - grit)) * 100.0 / (double)span);
		return Math.Max(0, Math.Min(95, b));
	}

	public static int HoldBar(float remainingMs, float baseMs)
	{
		if (baseMs <= 0f)
		{
			return 0;
		}
		float f = 1f - Math.Max(0f, Math.Min(1f, remainingMs / baseMs));
		return Math.Min(95, (int)Math.Round(f * 100f));
	}

	public static Status Decide(bool enabled, bool handsUp, string heldBy, bool inSession, bool refused, bool gives, int bar, string whyNo)
	{
		Status status = default(Status);
		status.Phase = Phase.None;
		status.Why = "";
		Status st = status;
		if (!enabled)
		{
			return st;
		}
		if (handsUp || !string.IsNullOrEmpty(heldBy))
		{
			st.Phase = Phase.Yes;
			st.Yes = true;
			st.WillGive = true;
			st.Bar = 100;
			st.Why = ((!string.IsNullOrEmpty(heldBy)) ? heldBy : "hands up");
			return st;
		}
		if (!inSession)
		{
			return st;
		}
		st.Bar = Math.Max(0, Math.Min(100, bar));
		if (refused)
		{
			st.Phase = Phase.Refuses;
			st.Bar = Math.Min(st.Bar, 95);
			st.Why = "he refused: " + Short(whyNo, "his nerve holds");
			return st;
		}
		if (gives)
		{
			st.Phase = Phase.Ready;
			st.WillGive = true;
			st.Bar = 100;
			st.Why = "press E: he will give up";
			return st;
		}
		st.Phase = Phase.Building;
		st.Why = Short(whyNo, "his nerve holds");
		return st;
	}

	public static Status NotReally(string stayReason)
	{
		Status result = default(Status);
		result.Phase = Phase.Refuses;
		result.Yes = false;
		result.WillGive = false;
		result.Bar = 0;
		result.Why = "not surrendered: " + Short(stayReason, "he is not holding his hands up");
		return result;
	}

	public static string Short(string why, string fallback)
	{
		if (string.IsNullOrWhiteSpace(why))
		{
			return fallback;
		}
		int i = why.IndexOf(" (", StringComparison.Ordinal);
		string s = ((i > 0) ? why.Substring(0, i) : why);
		if (s.Length > 60)
		{
			s = s.Substring(0, 60);
		}
		return s.Trim();
	}

	public static string BarText(int bar)
	{
		int i = Math.Max(0, Math.Min(20, (int)Math.Round((double)bar / 100.0 * 20.0)));
		return "[" + new string('|', i).PadRight(20, '.') + "]";
	}

	public static string Line(Status s)
	{
		if (!s.Known)
		{
			return "";
		}
		return s.Phase switch
		{
			Phase.Yes => "SURRENDERED: YES  (" + s.Why + ")", 
			Phase.Ready => "WILL SURRENDER: YES " + BarText(100) + "  " + s.Why, 
			Phase.Refuses => "WILL SURRENDER: NO " + BarText(s.Bar) + " " + s.Bar + "%  " + s.Why, 
			_ => "WILL SURRENDER: NO " + BarText(s.Bar) + " " + s.Bar + "%  " + s.Why, 
		};
	}

	public static string Format(Status s)
	{
		if (!s.Known)
		{
			return "";
		}
		string w = (s.Why ?? "").Replace(';', ',');
		string ph = ((s.Phase == Phase.Yes) ? "yes" : ((s.Phase == Phase.Ready) ? "ready" : ((s.Phase == Phase.Refuses) ? "refused" : "building")));
		return (s.Yes ? "yes" : "no") + ";" + s.Bar + ";" + ph + ";" + w;
	}

	public static bool TryParse(string raw, out bool yes, out int bar, out string phase, out string why)
	{
		yes = false;
		bar = 0;
		phase = "";
		why = "";
		if (string.IsNullOrEmpty(raw))
		{
			return false;
		}
		string[] p = raw.Split(new char[1] { ';' }, 4);
		if (p.Length < 3)
		{
			return false;
		}
		if (p[0] != "yes" && p[0] != "no")
		{
			return false;
		}
		yes = p[0] == "yes";
		if (!int.TryParse(p[1], out bar))
		{
			return false;
		}
		bar = Math.Max(0, Math.Min(100, bar));
		phase = p[2];
		why = ((p.Length > 3) ? p[3] : "");
		return true;
	}

	public static bool SkipFakeRoll(bool enabled, bool noFake)
	{
		return enabled && noFake;
	}

	public static string ChangeLog(int ped, Status s, string full)
	{
		return "[SIMPLESURR] ped=" + ped + " " + (s.Yes ? "SURRENDERED YES" : (s.WillGive ? "WILL SURRENDER YES" : "WILL SURRENDER NO")) + " bar=" + s.Bar + "% " + s.Phase.ToString() + " - " + s.Why + (string.IsNullOrEmpty(full) ? "" : (" | " + full));
	}

	public static string NoFakeLog(int ped)
	{
		return "[SIMPLESURR] ped=" + ped + " no fake-it roll: he gives up for real (NoFake)";
	}

	public static string RefuseLog(int ped, string why)
	{
		return "[SIMPLESURR] ped=" + ped + " refuses openly (no fake): " + why;
	}
}

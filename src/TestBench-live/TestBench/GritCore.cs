using System;
using System.Globalization;

namespace TestBench;

public static class GritCore
{
	public sealed class Snap
	{
		public bool HostageUp;

		public string Mode = "";

		public bool IsLayered;

		public int BraveTh = 45;

		public int NormalTh = 50;

		public int CowardTh = 60;

		public int GatesTh = 50;

		public float AdrenalineGrit = 35f;

		public float AdrenalineFadeSec = 25f;

		public bool HasEval;

		public bool Gives;

		public int Grit = -1;

		public int Threshold = -1;

		public string Why = "";

		public string Gate = "";

		public float Bump = -1f;

		public int FadePct = -1;

		public string Personality = "";

		public string Error;
	}

	public const string Kind = "grit";

	public const int WatchMs = 70000;

	public static bool IsKind(string kind)
	{
		return kind == "grit";
	}

	public static void ParseWhy(Snap s)
	{
		if (s == null)
		{
			return;
		}
		string text = s.Why ?? "";
		string text2 = text.ToLowerInvariant();
		if (text2.StartsWith("from behind and close"))
		{
			s.Gate = "from behind and close";
		}
		else if (text2.StartsWith("terrified"))
		{
			s.Gate = "terrified";
		}
		else if (text2.IndexOf("on adrenaline: 100", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("on adrenaline:100", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			s.Gate = "brave on adrenaline";
		}
		else if (text2.StartsWith("gate: gun in hand"))
		{
			s.Gate = "gun in hand (not enough pressure)";
		}
		else if (text2.IndexOf("layered", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			s.Gate = "layered bar";
		}
		else if (text.Length > 0)
		{
			s.Gate = "bar";
		}
		int num = AfterInt(text, " th ");
		if (num < 0)
		{
			num = AfterInt(text, " th");
		}
		if (num < 0)
		{
			int num2 = AfterInt(text, " < ");
			int num3 = AfterInt(text, " >= ");
			if (num2 >= 0)
			{
				num = num2;
			}
			else if (num3 >= 0)
			{
				num = num3;
			}
		}
		if (num >= 0)
		{
			s.Threshold = num;
		}
		int num4 = IndexOfIgnore(text, "adrenaline +");
		if (num4 >= 0 && TryFloat(text, num4 + "adrenaline +".Length, out var v))
		{
			s.Bump = v;
		}
		int num5 = IndexOfIgnore(text, "fade ");
		if (num5 >= 0)
		{
			int num6 = AfterInt(text.Substring(num5), "fade ");
			if (num6 >= 0)
			{
				s.FadePct = num6;
			}
		}
		int num7 = IndexOfIgnore(text, "layered ");
		if (num7 >= 0)
		{
			string text3 = text.Substring(num7 + "layered ".Length);
			int num8 = text3.IndexOf(' ');
			string text4 = ((num8 < 0) ? text3 : text3.Substring(0, num8)).Trim().ToLowerInvariant();
			switch (text4)
			{
			case "brave":
			case "coward":
			case "normal":
				s.Personality = text4;
				break;
			}
		}
	}

	public static int FadeBand(int pct)
	{
		if (pct >= 0)
		{
			return pct / 10 * 10;
		}
		return -1;
	}

	public static string StatusKey(Snap s)
	{
		if (s == null)
		{
			return "";
		}
		return s.Mode + "|" + (s.HasEval ? "1" : "0") + "|" + (s.Gives ? "Y" : "N") + "|" + s.Grit + "|" + s.Threshold + "|" + s.Gate + "|" + FadeBand(s.FadePct) + "|" + s.Error + "|" + s.Personality;
	}

	public static string Format(Snap s)
	{
		if (s == null)
		{
			return "GRIT: no reading.";
		}
		if (!string.IsNullOrEmpty(s.Error) && !s.HostageUp && !s.HasEval)
		{
			return s.Error;
		}
		string text = (string.IsNullOrEmpty(s.Mode) ? "unknown" : s.Mode);
		string text2 = ModeNote(s);
		if (!s.HasEval)
		{
			string text3 = "Watching for a hold-up - the line will show the threshold, the adrenaline bump, and which gate fired.";
			if (!string.IsNullOrEmpty(s.Error))
			{
				return "GRIT Mode=" + text + ". " + s.Error + " " + text3;
			}
			return "GRIT Mode=" + text + text2 + " " + text3;
		}
		string text4 = ((s.Threshold >= 0) ? s.Threshold.ToString() : "?");
		string text5 = (string.IsNullOrEmpty(s.Personality) ? "" : (" (" + s.Personality + ")"));
		string text6 = ((s.Bump < 0f) ? "" : (" bump=+" + s.Bump.ToString("0") + ((s.FadePct >= 0) ? (" (fade " + s.FadePct + "%)") : "")));
		string text7 = (s.Gives ? "GIVES UP" : "HOLDS");
		string text8 = (string.IsNullOrEmpty(s.Gate) ? "" : (" Gate: " + s.Gate + "."));
		string text9 = "";
		if (s.Grit >= 0 && s.Threshold >= 0)
		{
			text9 = " (grit " + s.Grit + ((s.Grit < s.Threshold) ? " < " : " >= ") + s.Threshold + ")";
		}
		string text10 = (string.IsNullOrEmpty(s.Error) ? "" : (" " + s.Error));
		return "GRIT Mode=" + text + " th=" + text4 + text5 + " grit=" + ((s.Grit < 0) ? "?" : s.Grit.ToString()) + " " + text7 + text6 + "." + text8 + text9 + text10;
	}

	public static string ModeNote(Snap s)
	{
		if (s == null)
		{
			return "";
		}
		if (s.IsLayered)
		{
			return " (Layered: brave ~" + s.BraveTh + ", normal " + s.NormalTh + ", coward ~" + s.CowardTh + "; bump fades over " + s.AdrenalineFadeSec.ToString("0") + " s). Ini is read when Hostage starts.";
		}
		if (string.Equals(s.Mode, "Gates", StringComparison.OrdinalIgnoreCase))
		{
			return " (default Gates, one threshold " + s.GatesTh + "). To test layered grit, set [GritBar] Mode=Layered in Hostage.ini and reload scripts (Insert) or restart - ini is read when Hostage starts.";
		}
		return " Ini is read when Hostage starts (Hostage.ini [GritBar] Mode=Gates|Layered).";
	}

	public static string StartNote()
	{
		return "layered grit";
	}

	public static string WatchIntro()
	{
		return "Watch the status line for Mode, the threshold, the adrenaline bump (and its fade), grit, GIVES UP or HOLDS, and which gate fired. Same close shoot-and-tie scene as the first surrender row. Hostage.log [GRIT] has the same numbers.";
	}

	private static int IndexOfIgnore(string s, string tok)
	{
		if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(tok))
		{
			return -1;
		}
		return s.IndexOf(tok, StringComparison.OrdinalIgnoreCase);
	}

	private static int AfterInt(string s, string tok)
	{
		int num = IndexOfIgnore(s, tok);
		if (num < 0)
		{
			return -1;
		}
		for (num += tok.Length; num < s.Length && (s[num] == ' ' || s[num] == '\t'); num++)
		{
		}
		int i;
		for (i = num; i < s.Length && char.IsDigit(s[i]); i++)
		{
		}
		if (i > num && int.TryParse(s.Substring(num, i - num), out var result))
		{
			return result;
		}
		return -1;
	}

	private static bool TryFloat(string s, int i, out float v)
	{
		v = 0f;
		if (s == null || i < 0 || i >= s.Length)
		{
			return false;
		}
		int j;
		for (j = i; j < s.Length && (char.IsDigit(s[j]) || s[j] == '.'); j++)
		{
		}
		if (j <= i)
		{
			return false;
		}
		return float.TryParse(s.Substring(i, j - i), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
	}
}

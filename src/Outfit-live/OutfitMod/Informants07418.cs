using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class Informants07418
{
	public sealed class Inf
	{
		public string Name;

		public string Gang;

		public string State;
	}

	public sealed class RatLetter
	{
		public long Min;

		public string Kind;

		public string From;

		public string GangId;

		public string Place;

		public string Text;

		public float X;

		public float Y;

		public float Z;
	}

	public sealed class Traitor
	{
		public string Name;

		public string Gang;

		public string Phase;

		public int Handle;

		public bool Active
		{
			get
			{
				if (Phase == "fight")
				{
					return Handle > 0;
				}
				return false;
			}
		}
	}

	public static bool Enabled = true;

	public static bool Section = true;

	public static bool News = true;

	public static bool RatLetters = true;

	public static bool TraitorGuard = true;

	public const string KeyInf = "NemesisMod.v1.Informants";

	public const string KeyNews = "NemesisMod.v1.InformantNews";

	public const string KeyLetters = "NemesisMod.v1.RatLetters";

	public const string KeyTraitor = "NemesisMod.v1.Traitor";

	private static string[] Split(string line, string tag, int min)
	{
		if (string.IsNullOrWhiteSpace(line))
		{
			return null;
		}
		string[] a = line.Trim('\r', ' ').Split('|');
		if (a.Length < min || !(a[0] == tag) || !(a[1] == "1"))
		{
			return null;
		}
		return a;
	}

	public static bool ParseInf(string line, out Inf r)
	{
		r = null;
		string[] a = Split(line, "IN", 5);
		if (a == null || a[2].Length == 0)
		{
			return false;
		}
		r = new Inf
		{
			Name = a[2],
			Gang = a[3],
			State = a[4]
		};
		return true;
	}

	public static List<Inf> ParseInfs(string s)
	{
		List<Inf> i = new List<Inf>();
		if (s == null)
		{
			return i;
		}
		string[] array = s.Split('\n');
		for (int j = 0; j < array.Length; j++)
		{
			if (ParseInf(array[j], out var r))
			{
				i.Add(r);
			}
		}
		return i;
	}

	public static bool ParseNews(string line, out long min, out string text)
	{
		min = 0L;
		text = null;
		string[] a = Split(line, "NW", 4);
		if (a == null)
		{
			return false;
		}
		long.TryParse(a[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out min);
		text = string.Join("|", a, 3, a.Length - 3).Trim();
		return text.Length > 0;
	}

	public static bool ParseLetter(string line, out RatLetter r)
	{
		r = null;
		string[] a = Split(line, "RL", 11);
		if (a == null)
		{
			return false;
		}
		RatLetter i = new RatLetter
		{
			Kind = a[3],
			From = a[4],
			GangId = a[5],
			Place = a[6],
			Text = string.Join("|", a, 10, a.Length - 10).Trim()
		};
		long.TryParse(a[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out i.Min);
		float.TryParse(a[7], NumberStyles.Float, CultureInfo.InvariantCulture, out i.X);
		float.TryParse(a[8], NumberStyles.Float, CultureInfo.InvariantCulture, out i.Y);
		float.TryParse(a[9], NumberStyles.Float, CultureInfo.InvariantCulture, out i.Z);
		if (i.Text.Length == 0)
		{
			return false;
		}
		r = i;
		return true;
	}

	public static bool ParseTraitor(string s, out Traitor t)
	{
		t = null;
		if (string.IsNullOrWhiteSpace(s))
		{
			return false;
		}
		string[] a = Split(s.Split('\n')[0], "TR", 6);
		if (a == null)
		{
			return false;
		}
		int.TryParse(a[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var h);
		t = new Traitor
		{
			Name = a[2],
			Handle = h,
			Gang = a[4],
			Phase = a[5].Trim().ToLowerInvariant()
		};
		return true;
	}

	public static string LetterId(RatLetter r)
	{
		uint h = 2166136261u;
		string text = r.Kind + "|" + r.From + "|" + r.Text;
		foreach (char c in text)
		{
			h ^= c;
			h *= 16777619;
		}
		return "rl:" + r.Min.ToString(CultureInfo.InvariantCulture) + ":" + h.ToString("x8");
	}

	public static string NewsKey(long min, string text)
	{
		uint h = 2166136261u;
		string text2 = text ?? "";
		foreach (char c in text2)
		{
			h ^= c;
			h *= 16777619;
		}
		return "nw:" + min.ToString(CultureInfo.InvariantCulture) + ":" + h.ToString("x8");
	}

	public static string InfLine(Inf i)
	{
		return i.Name + (string.IsNullOrEmpty(i.Gang) ? "" : (" - " + i.Gang)) + ": " + (string.IsNullOrEmpty(i.State) ? "no word" : i.State);
	}

	public static string LetterKindWord(string kind)
	{
		return kind switch
		{
			"coming" => "who is coming", 
			"ratname" => "a rat's name", 
			"crewfound" => "a rat in your crew", 
			"exposed" => "an informant exposed", 
			"papers" => "papers found on a man", 
			"told" => "what a turned man told you", 
			"warning" => "a warning", 
			_ => "a letter from an informant", 
		};
	}

	public static string NewsReport(string line)
	{
		return (line ?? "").Trim();
	}

	public static bool KeepOut(Traitor t, int ped)
	{
		if (TraitorGuard && t != null && t.Active)
		{
			return t.Handle == ped;
		}
		return false;
	}

	public static string CfgLine()
	{
		return "[INFORMANTS] cfg [Informants] Enabled=" + Enabled + " Section=" + Section + " News=" + News + " RatLetters=" + RatLetters + " TraitorGuard=" + TraitorGuard + (Enabled ? "" : " (= 0.7.417)");
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class ChronTab07384
{
	public sealed class Rec
	{
		public int Seq;

		public int Day;

		public string Time = "";

		public string Date = "";

		public string Place = "";

		public string Kind = "";

		public string Text = "";
	}

	public const string QueryKey = "Chronicle.v1.Query";

	public const string NoteKey = "Chronicle.v1.Note";

	public const string HookKey = "Chronicle.v1.TestBenchHook";

	public const string LogTag = "[CHRONICLE-TAB]";

	public static bool Tab = true;

	public static bool Feed = true;

	public const int HeadSize = 30;

	public static int ClampShow(int v)
	{
		return Math.Max(5, Math.Min(200, v));
	}

	public static Rec ParseRecord(string line)
	{
		if (string.IsNullOrEmpty(line) || !line.StartsWith("E|", StringComparison.Ordinal))
		{
			return null;
		}
		string[] p = line.Split(new char[1] { '|' }, 8);
		if (p.Length < 8)
		{
			return null;
		}
		if (!int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var seq) || !int.TryParse(p[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var day))
		{
			return null;
		}
		return new Rec
		{
			Seq = seq,
			Day = day,
			Time = p[3],
			Date = p[4],
			Place = p[5],
			Kind = p[6],
			Text = p[7]
		};
	}

	public static List<Rec> Parse(string recent)
	{
		List<Rec> i = new List<Rec>();
		if (string.IsNullOrEmpty(recent))
		{
			return i;
		}
		string[] array = recent.Replace("\r", "").Split('\n');
		for (int j = 0; j < array.Length; j++)
		{
			Rec r = ParseRecord(array[j]);
			if (r != null)
			{
				i.Add(r);
			}
		}
		return i;
	}

	public static List<(string t, float s, int r, int g, int b)> Tuples(bool busUp, string enabled, string total, string recent, int show)
	{
		List<(string, float, int, int, int)> L = new List<(string, float, int, int, int)>();
		L.Add(("The Chronicle", 0.3f, 235, 220, 190));
		if (!busUp)
		{
			L.Add(("Chronicle.dll is not running, so nothing is being written down. (Not installed, or [Chronicle] Enabled=false.)", 0.26f, 190, 190, 185));
			return L;
		}
		if (enabled == "0")
		{
			L.Add(("The Chronicle is switched off ([Chronicle] Enabled=false).", 0.26f, 190, 190, 185));
			return L;
		}
		List<Rec> recs = Parse(recent);
		int i = 0;
		int.TryParse(total ?? "", NumberStyles.Integer, CultureInfo.InvariantCulture, out i);
		if (recs.Count == 0)
		{
			L.Add(("Nothing has been written yet. Tie up a man, get badly hurt, declare a war: it shows here in plain words.", 0.26f, 190, 190, 185));
			return L;
		}
		if (recs.Count > show)
		{
			recs = recs.GetRange(0, show);
		}
		L.Add((i + ((i == 1) ? " line kept" : " lines kept") + ((i > recs.Count) ? (", the latest " + recs.Count + " shown, newest first.") : ", newest first."), 0.26f, 175, 175, 170));
		if (ChronColour07478.On)
		{
			string day = null;
			List<Rec> run = new List<Rec>();
			foreach (Rec r2 in recs)
			{
				string h2 = "Day " + r2.Day.ToString(CultureInfo.InvariantCulture) + " - " + r2.Date;
				if (h2 != day)
				{
					ChronColour07478.AddRows(L, run);
					run.Clear();
					day = h2;
					L.Add((h2, 0.3f, 235, 220, 190));
				}
				run.Add(r2);
			}
			ChronColour07478.AddRows(L, run);
			return L;
		}
		string cur = null;
		foreach (Rec r in recs)
		{
			string h = "Day " + r.Day.ToString(CultureInfo.InvariantCulture) + " - " + r.Date;
			if (h != cur)
			{
				cur = h;
				L.Add((h, 0.3f, 235, 220, 190));
			}
			L.Add((r.Time + "  " + ((r.Place.Length > 0) ? (r.Place + ": ") : "") + r.Text, 0.26f, 215, 205, 190));
		}
		return L;
	}

	public static string Cfg(bool tab, bool feed, int show)
	{
		return "[CHRONICLE-TAB] [Chronicle] Tab=" + tab + " Feed=" + feed + " Show=" + show;
	}
}

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace OutfitMod;

// 0.7.479 (Mike 12 Dec 01:20 Q5: "maybe a "what appened" action that i could press to see what the fuck happened just
// around me , who aggroed who in nconversational tone"): a new F2 tab "What happened?" tells the last few minutes in plain
// words, oldest first: who came at you, who shot first (when the game saw it), who killed whom, who gave up, who got tied,
// patched up or searched, what your men looted. Built only from what Outfit already notices; reads nothing new from the
// game and costs nothing when the tab is closed. Kill switch: Outfit.ini WhatHappened=false.
internal static class Recap07479
{
	public static bool On = true;

	public static int Minutes = 5;

	private static readonly object _lk = new object();

	private static readonly List<(DateTime at, string text)> _ring = new List<(DateTime, string)>();

	private static readonly Regex Kill = new Regex("^\\[KILL\\] victim=(.+?)\\((\\w+)[^)]*\\) killer=(.+?)(?:\\((\\w+)[^)]*\\))? how=\\S+ weapon=(.+?) \\(.*?first shot: ([^|]+)", RegexOptions.Compiled);

	private static readonly Regex Guard = new Regex("^\\[CAMPGUARD\\] (.+?) \\(camp man.*stops shooting ped \\d+ \\((surrendered|Wounds dead)\\)", RegexOptions.Compiled);

	private static readonly Regex Attack = new Regex("^HIDEOUT ATTACK: (\\d+) (\\w+) men in (\\w+) led by (.+)$", RegexOptions.Compiled);

	public static void Note(string m)
	{
		if (!On || string.IsNullOrEmpty(m))
		{
			return;
		}
		try
		{
			string t = Say(m);
			if (t == null)
			{
				return;
			}
			lock (_lk)
			{
				if (_ring.Count > 0 && _ring[_ring.Count - 1].text == t)
				{
					return;
				}
				_ring.Add((DateTime.Now, t));
				if (_ring.Count > 160)
				{
					_ring.RemoveRange(0, _ring.Count - 160);
				}
			}
		}
		catch
		{
		}
	}

	private static string Who(string raw)
	{
		string s = (raw ?? "").Trim();
		if (s == "you")
		{
			return "you";
		}
		if (s.StartsWith("ped ", StringComparison.Ordinal))
		{
			return "a man";
		}
		return s;
	}

	public static string Say(string m)
	{
		if (m.StartsWith("msg: ", StringComparison.Ordinal))
		{
			string x = m.Substring(5).Trim();
			if (x.Length == 0 || x.Contains("Tap to") || x.Contains("Hold to") || x.Contains("none of them are out") || x.StartsWith("Your hideout:", StringComparison.Ordinal) || x.StartsWith("Your camp:", StringComparison.Ordinal))
			{
				return null;
			}
			return x;
		}
		Match k = Kill.Match(m);
		if (k.Success)
		{
			string victim = Who(k.Groups[1].Value);
			string killer = Who(k.Groups[3].Value);
			string weapon = k.Groups[5].Value.Trim();
			string first = k.Groups[6].Value.Trim();
			string line = ((killer == "you") ? "You" : Cap(killer)) + " killed " + victim + ((weapon.Length > 0 && weapon != "unarmed") ? (" with a " + weapon) : "") + ".";
			if (first.Length > 0 && !first.StartsWith("none", StringComparison.Ordinal))
			{
				line = line + " The first shot came from " + Who(first.Split(' ')[0] == "ped" ? first : first) + ".";
			}
			return line;
		}
		Match g = Guard.Match(m);
		if (g.Success)
		{
			string who = g.Groups[1].Value;
			who = (who == "Stranger") ? "Your camp men" : who;
			return (g.Groups[2].Value == "surrendered") ? (who + " held fire - the man gave up.") : null;
		}
		Match a = Attack.Match(m);
		if (a.Success)
		{
			return a.Groups[4].Value + " brought " + (int.Parse(a.Groups[1].Value) - 1) + " " + Cap(a.Groups[2].Value) + " men at your hideout.";
		}
		if (m.StartsWith("FIGHT on", StringComparison.Ordinal))
		{
			return "Shooting started.";
		}
		if (m.StartsWith("FIGHT over", StringComparison.Ordinal))
		{
			return "It went quiet.";
		}
		if (m.StartsWith("[WITNESSONLY] nobody saw", StringComparison.Ordinal))
		{
			return "Nobody saw it.";
		}
		return null;
	}

	private static string Cap(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return s;
		}
		return char.ToUpperInvariant(s[0]) + s.Substring(1);
	}

	public static List<(string t, float s, int r, int g, int b)> Tuples()
	{
		List<(string, float, int, int, int)> L = new List<(string, float, int, int, int)>();
		L.Add(("What happened? (last " + Minutes + " minutes)", 0.3f, 235, 220, 190));
		List<(DateTime, string)> rows;
		DateTime from = DateTime.Now.AddMinutes(-Minutes);
		lock (_lk)
		{
			rows = _ring.FindAll(((DateTime at, string text) x) => x.at >= from);
		}
		if (rows.Count == 0)
		{
			L.Add(("Nothing worth telling around you in the last " + Minutes + " minutes.", 0.26f, 190, 190, 185));
			return L;
		}
		if (rows.Count > 40)
		{
			rows = rows.GetRange(rows.Count - 40, 40);
		}
		foreach (var (at, text) in rows)
		{
			int ago = (int)Math.Max(0.0, (DateTime.Now - at).TotalMinutes);
			string when = (ago == 0) ? "just now" : (ago + " min ago");
			int cr = 215, cg = 205, cb = 190;
			if (text.Contains(" killed "))
			{
				cr = 225; cg = 95; cb = 85;
			}
			else if (text.Contains("gave up") || text.Contains("hostage") || text.Contains(" ties "))
			{
				cr = 130; cg = 180; cb = 225;
			}
			else if (text.StartsWith("You", StringComparison.Ordinal))
			{
				cr = 240; cg = 205; cb = 110;
			}
			L.Add((when + "  " + text, 0.26f, cr, cg, cb));
		}
		return L;
	}
}
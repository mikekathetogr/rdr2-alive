using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace OutfitMod;

internal static class RichText
{
	private static readonly string[] GoodWords = new string[5] { "YOURS", "TRACKING", "you hold", "paid in", "on your map" };

	private static readonly string[] BadWords = new string[7] { "RAID", "HIT COMING", "ON SIGHT", "NOW", "DEAD", "shoot on sight", "hated" };

	private static readonly Regex RxMoney = new Regex("~?\\$\\d[\\d,]*(\\.\\d+)?(/day| a day)?");

	private static readonly Regex RxPct = new Regex("\\b\\d+(\\.\\d+)?%");

	private static readonly Regex RxSigned = new Regex("(?<![\\w$])[+\\-]\\d+\\b(?!:)");

	private static readonly Regex RxUpDown = new Regex("\\((up|down) \\d+ this week\\)");

	public static float Width(string s, float scale)
	{
		if (string.IsNullOrEmpty(s))
		{
			return 0f;
		}
		float u = 0f;
		foreach (char c in s)
		{
			switch (c)
			{
			case ' ':
				u += 0.55f;
				break;
			case '!':
			case '\'':
			case ',':
			case '.':
			case ':':
			case ';':
			case 'i':
			case 'j':
			case 'l':
			case '|':
				u += 0.45f;
				break;
			case '(':
			case ')':
			case '-':
			case '/':
			case '[':
			case ']':
			case 'f':
			case 'r':
			case 't':
				u += 0.7f;
				break;
			case 'M':
			case 'W':
			case 'm':
			case 'w':
				u += 1.45f;
				break;
			default:
				u = ((!char.IsUpper(c) && !char.IsDigit(c) && c != '$' && c != '%') ? (u + 0.95f) : (u + 1.1f));
				break;
			}
		}
		return u * 0.02f * scale;
	}

	public static int Chars(float width, float scale)
	{
		return Math.Max(4, (int)(width / (0.0185f * scale)));
	}

	public static string Clip(string s, float width, float scale)
	{
		s = s ?? "";
		if (Width(s, scale) <= width)
		{
			return s;
		}
		int i = s.Length;
		while (i > 1 && Width(s.Substring(0, i) + ".", scale) > width)
		{
			i--;
		}
		return s.Substring(0, Math.Max(1, i)).TrimEnd() + ".";
	}

	public static List<RichSeg> Tokenize(string text, int[] bas, float scale, IList<string> gangNames = null)
	{
		List<RichSeg> res = new List<RichSeg>();
		if (string.IsNullOrEmpty(text))
		{
			return res;
		}
		List<(int at, int len, int[] col)> marks = new List<(int, int, int[])>();
		Action<Regex, Func<Match, int[]>> scan = delegate(Regex rx, Func<Match, int[]> pick)
		{
			foreach (Match match in rx.Matches(text))
			{
				int[] array = pick(match);
				if (array != null)
				{
					bool flag = false;
					foreach (var current in marks)
					{
						if (match.Index < current.at + current.len && current.at < match.Index + match.Length)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						marks.Add((match.Index, match.Length, array));
					}
				}
			}
		};
		scan(RxUpDown, (Match m) => (!m.Value.StartsWith("(up", StringComparison.Ordinal)) ? RichPal.Down : RichPal.Up);
		scan(RxMoney, (Match m) => (!IsZeroMoney(m.Value)) ? RichPal.MoneyOn : RichPal.MoneyOff);
		scan(RxPct, (Match m) => RichPal.Pct);
		scan(RxSigned, (Match m) => (m.Value.TrimStart()[0] != '+') ? RichPal.Down : RichPal.Up);
		if (gangNames != null)
		{
			foreach (string g in from x in gangNames
				where !string.IsNullOrEmpty(x) && x.Length >= 4
				orderby x.Length descending
				select x)
			{
				scan(new Regex(Regex.Escape(g)), (Match m) => RichPal.Gang(g));
			}
		}
		string[] goodWords = GoodWords;
		foreach (string w2 in goodWords)
		{
			scan(new Regex(Regex.Escape(w2)), (Match m) => RichPal.Up);
		}
		goodWords = BadWords;
		foreach (string w in goodWords)
		{
			scan(new Regex("\\b" + Regex.Escape(w) + "\\b"), (Match m) => RichPal.Down);
		}
		marks.Sort(((int at, int len, int[] col) a, (int at, int len, int[] col) b) => a.at.CompareTo(b.at));
		int pos = 0;
		foreach (var i in marks)
		{
			if (i.at > pos)
			{
				res.Add(new RichSeg(text.Substring(pos, i.at - pos), bas[0], bas[1], bas[2], scale));
			}
			res.Add(new RichSeg(text.Substring(i.at, i.len), i.col[0], i.col[1], i.col[2], scale));
			pos = i.at + i.len;
		}
		if (pos < text.Length)
		{
			res.Add(new RichSeg(text.Substring(pos), bas[0], bas[1], bas[2], scale));
		}
		return res;
	}

	private static bool IsZeroMoney(string v)
	{
		string d = v.Replace("~", "").Replace("$", "");
		int i;
		for (i = 0; i < d.Length && (char.IsDigit(d[i]) || d[i] == ',' || d[i] == '.'); i++)
		{
		}
		if (double.TryParse(d.Substring(0, i).Replace(",", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var x))
		{
			return x == 0.0;
		}
		return false;
	}

	public static List<RichLine> Wrap(List<RichSeg> segs, float width, float scale, float indentW, float x0 = 0f)
	{
		List<RichLine> lines = new List<RichLine>();
		RichLine cur = new RichLine(scale);
		float x = 0f;
		bool first = true;
		cur.Indent = x0;
		Action brk = delegate
		{
			lines.Add(cur);
			cur = new RichLine(scale);
			cur.Indent = x0 + indentW;
			x = 0f;
			first = false;
		};
		foreach (RichSeg g in segs)
		{
			string rest = g.T ?? "";
			while (rest.Length > 0)
			{
				int sp = rest.IndexOf(' ');
				string word;
				if (sp < 0)
				{
					word = rest;
					rest = "";
				}
				else
				{
					int e;
					for (e = sp; e < rest.Length && rest[e] == ' '; e++)
					{
					}
					word = rest.Substring(0, e);
					rest = rest.Substring(e);
				}
				float w = Width(word, scale);
				float wTrim = Width(word.TrimEnd(), scale);
				float room = width - (first ? 0f : indentW) - x;
				if (x > 0f && wTrim > room)
				{
					brk();
					word = word;
				}
				if (cur.Segs.Count > 0 && cur.Segs[cur.Segs.Count - 1].R == g.R && cur.Segs[cur.Segs.Count - 1].G == g.G && cur.Segs[cur.Segs.Count - 1].B == g.B && cur.Segs[cur.Segs.Count - 1].X < 0f)
				{
					RichSeg p = cur.Segs[cur.Segs.Count - 1];
					p.T += word;
					cur.Segs[cur.Segs.Count - 1] = p;
				}
				else
				{
					cur.Segs.Add(new RichSeg(word, g.R, g.G, g.B, scale));
				}
				x += w;
			}
		}
		if (cur.Segs.Count > 0 || lines.Count == 0)
		{
			lines.Add(cur);
		}
		return lines;
	}

	public static float[] Positions(RichLine l, float left)
	{
		float[] xs = new float[l.Segs.Count];
		float x = left + l.Indent;
		for (int i = 0; i < l.Segs.Count; i++)
		{
			RichSeg g = l.Segs[i];
			if (g.X >= 0f)
			{
				xs[i] = g.X;
				x = g.X + Width(g.T, g.S);
			}
			else
			{
				xs[i] = x;
				x += Width(g.T, g.S);
			}
		}
		return xs;
	}
}

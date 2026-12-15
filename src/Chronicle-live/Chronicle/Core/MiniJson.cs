// MiniJson - tiny strict JSON reader/writer for Chronicle's own save file (BCL only, no game dependency).
// Output types: Dictionary<string,object>, List<object>, string, double, bool, null. Malformed input throws FormatException.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Chronicle.Core;

internal static class MiniJson
{
	public static object Parse(string s)
	{
		if (s == null) throw new FormatException("null text");
		int i = 0;
		object v = Value(s, ref i);
		Ws(s, ref i);
		if (i != s.Length) throw new FormatException("trailing data at " + i);
		return v;
	}

	private static void Ws(string s, ref int i) { while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\r' || s[i] == '\n')) i++; }

	private static object Value(string s, ref int i)
	{
		Ws(s, ref i);
		if (i >= s.Length) throw new FormatException("unexpected end");
		char c = s[i];
		if (c == '{')
		{
			var d = new Dictionary<string, object>(StringComparer.Ordinal);
			i++; Ws(s, ref i);
			if (i < s.Length && s[i] == '}') { i++; return d; }
			while (true)
			{
				Ws(s, ref i);
				if (i >= s.Length || s[i] != '"') throw new FormatException("key expected at " + i);
				string k = Str(s, ref i);
				Ws(s, ref i);
				if (i >= s.Length || s[i] != ':') throw new FormatException(": expected at " + i);
				i++;
				d[k] = Value(s, ref i);
				Ws(s, ref i);
				if (i >= s.Length) throw new FormatException("unexpected end in object");
				if (s[i] == ',') { i++; continue; }
				if (s[i] == '}') { i++; return d; }
				throw new FormatException(", or } expected at " + i);
			}
		}
		if (c == '[')
		{
			var l = new List<object>();
			i++; Ws(s, ref i);
			if (i < s.Length && s[i] == ']') { i++; return l; }
			while (true)
			{
				l.Add(Value(s, ref i));
				Ws(s, ref i);
				if (i >= s.Length) throw new FormatException("unexpected end in array");
				if (s[i] == ',') { i++; continue; }
				if (s[i] == ']') { i++; return l; }
				throw new FormatException(", or ] expected at " + i);
			}
		}
		if (c == '"') return Str(s, ref i);
		if (Lit(s, ref i, "true")) return true;
		if (Lit(s, ref i, "false")) return false;
		if (Lit(s, ref i, "null")) return null;
		int st = i;
		while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
		if (i == st) throw new FormatException("bad value at " + st);
		double n;
		if (!double.TryParse(s.Substring(st, i - st), NumberStyles.Float, CultureInfo.InvariantCulture, out n)) throw new FormatException("bad number at " + st);
		return n;
	}

	private static bool Lit(string s, ref int i, string w)
	{
		if (string.CompareOrdinal(s, i, w, 0, w.Length) == 0) { i += w.Length; return true; }
		return false;
	}

	private static string Str(string s, ref int i)
	{
		i++; // opening quote
		var sb = new StringBuilder();
		while (true)
		{
			if (i >= s.Length) throw new FormatException("unterminated string");
			char c = s[i++];
			if (c == '"') return sb.ToString();
			if (c != '\\') { sb.Append(c); continue; }
			if (i >= s.Length) throw new FormatException("bad escape");
			char e = s[i++];
			switch (e)
			{
				case '"': sb.Append('"'); break;
				case '\\': sb.Append('\\'); break;
				case '/': sb.Append('/'); break;
				case 'b': sb.Append('\b'); break;
				case 'f': sb.Append('\f'); break;
				case 'n': sb.Append('\n'); break;
				case 'r': sb.Append('\r'); break;
				case 't': sb.Append('\t'); break;
				case 'u':
					if (i + 4 > s.Length) throw new FormatException("bad \\u");
					sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture)); i += 4; break;
				default: throw new FormatException("bad escape \\" + e);
			}
		}
	}

	// ---- writer helpers (callers build the document by hand so key order stays stable and readable)
	public static void Q(StringBuilder sb, string s)
	{
		sb.Append('"');
		foreach (char c in s ?? "")
		{
			if (c == '"') sb.Append("\\\"");
			else if (c == '\\') sb.Append("\\\\");
			else if (c == '\n') sb.Append("\\n");
			else if (c == '\r') sb.Append("\\r");
			else if (c == '\t') sb.Append("\\t");
			else if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
			else sb.Append(c);
		}
		sb.Append('"');
	}

	// ---- typed getters (throw FormatException on a missing / wrong field so a damaged save is rejected, not half-read)
	public static Dictionary<string, object> Obj(object o, string what)
	{
		var d = o as Dictionary<string, object>;
		if (d == null) throw new FormatException(what + ": object expected");
		return d;
	}
	public static object Field(Dictionary<string, object> d, string k)
	{
		object v;
		if (!d.TryGetValue(k, out v)) throw new FormatException("missing field " + k);
		return v;
	}
	public static int Int(Dictionary<string, object> d, string k)
	{
		object v = Field(d, k);
		if (!(v is double)) throw new FormatException(k + ": number expected");
		double x = (double)v;
		if (x < int.MinValue || x > int.MaxValue || Math.Floor(x) != x) throw new FormatException(k + ": integer expected");
		return (int)x;
	}
	public static long Long(Dictionary<string, object> d, string k)
	{
		object v = Field(d, k);
		if (!(v is double)) throw new FormatException(k + ": number expected");
		double x = (double)v;
		if (Math.Floor(x) != x) throw new FormatException(k + ": integer expected");
		return (long)x;
	}
	public static string Text(Dictionary<string, object> d, string k)
	{
		object v = Field(d, k);
		if (!(v is string)) throw new FormatException(k + ": string expected");
		return (string)v;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Heat.Core;

internal static class MiniJson
{
	public static object Parse(string s)
	{
		if (s == null)
		{
			throw new FormatException("null text");
		}
		int i = 0;
		object result = Value(s, ref i);
		Ws(s, ref i);
		if (i != s.Length)
		{
			throw new FormatException("trailing data at " + i);
		}
		return result;
	}

	private static void Ws(string s, ref int i)
	{
		while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\r' || s[i] == '\n'))
		{
			i++;
		}
	}

	private static object Value(string s, ref int i)
	{
		Ws(s, ref i);
		if (i >= s.Length)
		{
			throw new FormatException("unexpected end");
		}
		switch (s[i])
		{
		case '{':
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			i++;
			Ws(s, ref i);
			if (i < s.Length && s[i] == '}')
			{
				i++;
				return dictionary;
			}
			while (true)
			{
				Ws(s, ref i);
				if (i >= s.Length || s[i] != '"')
				{
					throw new FormatException("key expected at " + i);
				}
				string key = Str(s, ref i);
				Ws(s, ref i);
				if (i >= s.Length || s[i] != ':')
				{
					throw new FormatException(": expected at " + i);
				}
				i++;
				dictionary[key] = Value(s, ref i);
				Ws(s, ref i);
				if (i >= s.Length)
				{
					throw new FormatException("unexpected end in object");
				}
				if (s[i] != ',')
				{
					break;
				}
				i++;
			}
			if (s[i] == '}')
			{
				i++;
				return dictionary;
			}
			throw new FormatException(", or } expected at " + i);
		}
		case '[':
		{
			List<object> list = new List<object>();
			i++;
			Ws(s, ref i);
			if (i < s.Length && s[i] == ']')
			{
				i++;
				return list;
			}
			while (true)
			{
				list.Add(Value(s, ref i));
				Ws(s, ref i);
				if (i >= s.Length)
				{
					throw new FormatException("unexpected end in array");
				}
				if (s[i] != ',')
				{
					break;
				}
				i++;
			}
			if (s[i] == ']')
			{
				i++;
				return list;
			}
			throw new FormatException(", or ] expected at " + i);
		}
		case '"':
			return Str(s, ref i);
		default:
		{
			if (Lit(s, ref i, "true"))
			{
				return true;
			}
			if (Lit(s, ref i, "false"))
			{
				return false;
			}
			if (Lit(s, ref i, "null"))
			{
				return null;
			}
			int num = i;
			while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0)
			{
				i++;
			}
			if (i == num)
			{
				throw new FormatException("bad value at " + num);
			}
			if (!double.TryParse(s.Substring(num, i - num), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				throw new FormatException("bad number at " + num);
			}
			return result;
		}
		}
	}

	private static bool Lit(string s, ref int i, string w)
	{
		if (string.CompareOrdinal(s, i, w, 0, w.Length) == 0)
		{
			i += w.Length;
			return true;
		}
		return false;
	}

	private static string Str(string s, ref int i)
	{
		i++;
		StringBuilder stringBuilder = new StringBuilder();
		while (i < s.Length)
		{
			char c = s[i++];
			switch (c)
			{
			case '"':
				return stringBuilder.ToString();
			default:
				stringBuilder.Append(c);
				break;
			case '\\':
			{
				if (i >= s.Length)
				{
					throw new FormatException("bad escape");
				}
				char c2 = s[i++];
				switch (c2)
				{
				case '"':
					stringBuilder.Append('"');
					break;
				case '\\':
					stringBuilder.Append('\\');
					break;
				case '/':
					stringBuilder.Append('/');
					break;
				case 'b':
					stringBuilder.Append('\b');
					break;
				case 'f':
					stringBuilder.Append('\f');
					break;
				case 'n':
					stringBuilder.Append('\n');
					break;
				case 'r':
					stringBuilder.Append('\r');
					break;
				case 't':
					stringBuilder.Append('\t');
					break;
				case 'u':
					if (i + 4 > s.Length)
					{
						throw new FormatException("bad \\u");
					}
					stringBuilder.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
					i += 4;
					break;
				default:
					throw new FormatException("bad escape \\" + c2);
				}
				break;
			}
			}
		}
		throw new FormatException("unterminated string");
	}

	public static void Q(StringBuilder sb, string s)
	{
		sb.Append('"');
		string text = s ?? "";
		foreach (char c in text)
		{
			if (c == '"')
			{
				sb.Append("\\\"");
			}
			else if (c == '\\')
			{
				sb.Append("\\\\");
			}
			else if (c == '\n')
			{
				sb.Append("\\n");
			}
			else if (c == '\r')
			{
				sb.Append("\\r");
			}
			else if (c == '\t')
			{
				sb.Append("\\t");
			}
			else if (c < ' ')
			{
				StringBuilder stringBuilder = sb.Append("\\u");
				int num = c;
				stringBuilder.Append(num.ToString("x4", CultureInfo.InvariantCulture));
			}
			else
			{
				sb.Append(c);
			}
		}
		sb.Append('"');
	}

	public static Dictionary<string, object> Obj(object o, string what)
	{
		return (o as Dictionary<string, object>) ?? throw new FormatException(what + ": object expected");
	}

	public static object Field(Dictionary<string, object> d, string k)
	{
		if (!d.TryGetValue(k, out var value))
		{
			throw new FormatException("missing field " + k);
		}
		return value;
	}

	public static int Int(Dictionary<string, object> d, string k)
	{
		if (!(Field(d, k) is double num))
		{
			throw new FormatException(k + ": number expected");
		}
		if (num < -2147483648.0 || num > 2147483647.0 || Math.Floor(num) != num)
		{
			throw new FormatException(k + ": integer expected");
		}
		return (int)num;
	}

	public static long Long(Dictionary<string, object> d, string k)
	{
		if (!(Field(d, k) is double num))
		{
			throw new FormatException(k + ": number expected");
		}
		if (Math.Floor(num) != num)
		{
			throw new FormatException(k + ": integer expected");
		}
		return (long)num;
	}

	public static string TextOr(Dictionary<string, object> d, string k, string def)
	{
		if (d == null || !d.TryGetValue(k, out var value))
		{
			return def;
		}
		return (value as string) ?? def;
	}

	public static string Text(Dictionary<string, object> d, string k)
	{
		object obj = Field(d, k);
		if (!(obj is string))
		{
			throw new FormatException(k + ": string expected");
		}
		return (string)obj;
	}
}

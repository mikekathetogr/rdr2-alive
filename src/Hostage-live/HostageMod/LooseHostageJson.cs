using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HostageMod;

internal static class LooseHostageJson
{
	public static List<LooseHostageRecord> Read(string json)
	{
		List<LooseHostageRecord> list = new List<LooseHostageRecord>();
		if (string.IsNullOrWhiteSpace(json))
		{
			return list;
		}
		int i = 0;
		Skip(json, ref i);
		if (i >= json.Length || json[i] != '{')
		{
			if (i < json.Length && json[i] == '[')
			{
				ReadArray(json, ref i, list);
				return list;
			}
			throw new FormatException("json: expected object");
		}
		i++;
		while (true)
		{
			Skip(json, ref i);
			if (i < json.Length && json[i] == '}')
			{
				i++;
				break;
			}
			string a = ReadString(json, ref i);
			Skip(json, ref i);
			if (i >= json.Length || json[i] != ':')
			{
				throw new FormatException("json: colon");
			}
			i++;
			Skip(json, ref i);
			if (string.Equals(a, "hostages", StringComparison.OrdinalIgnoreCase))
			{
				ReadArray(json, ref i, list);
			}
			else
			{
				SkipValue(json, ref i);
			}
			Skip(json, ref i);
			if (i < json.Length && json[i] == ',')
			{
				i++;
				continue;
			}
			if (i < json.Length && json[i] == '}')
			{
				i++;
				break;
			}
			throw new FormatException("json: object");
		}
		return list;
	}

	private static void ReadArray(string json, ref int i, List<LooseHostageRecord> list)
	{
		if (i >= json.Length || json[i] != '[')
		{
			throw new FormatException("json: array");
		}
		i++;
		Skip(json, ref i);
		if (i < json.Length && json[i] == ']')
		{
			i++;
			return;
		}
		while (true)
		{
			Skip(json, ref i);
			list.Add(ReadRecord(json, ref i));
			Skip(json, ref i);
			if (i >= json.Length || json[i] != ',')
			{
				break;
			}
			i++;
		}
		if (i < json.Length && json[i] == ']')
		{
			i++;
			return;
		}
		throw new FormatException("json: array item");
	}

	private static LooseHostageRecord ReadRecord(string json, ref int i)
	{
		if (i >= json.Length || json[i] != '{')
		{
			throw new FormatException("json: record");
		}
		i++;
		LooseHostageRecord r = new LooseHostageRecord
		{
			Preset = -1
		};
		while (true)
		{
			Skip(json, ref i);
			if (i < json.Length && json[i] == '}')
			{
				i++;
				break;
			}
			string key = ReadString(json, ref i);
			Skip(json, ref i);
			if (i >= json.Length || json[i] != ':')
			{
				throw new FormatException("json: colon");
			}
			i++;
			Skip(json, ref i);
			switch (key)
			{
			case "id":
				r.Id = ReadStringOrNull(json, ref i);
				break;
			case "modelHash":
				r.ModelHash = ReadUInt(json, ref i);
				break;
			case "x":
				r.X = ReadFloat(json, ref i);
				break;
			case "y":
				r.Y = ReadFloat(json, ref i);
				break;
			case "z":
				r.Z = ReadFloat(json, ref i);
				break;
			case "heading":
				r.Heading = ReadFloat(json, ref i);
				break;
			case "tied":
				r.Tied = ReadBool(json, ref i);
				break;
			case "shackled":
				r.Shackled = ReadBool(json, ref i);
				break;
			case "outfitHash":
			case "outfitVariation":
				r.OutfitHash = ReadUInt(json, ref i);
				break;
			case "preset":
				r.Preset = (int)ReadLong(json, ref i);
				break;
			case "savedAtUtc":
				r.SavedAtUtc = ReadStringOrNull(json, ref i);
				break;
			default:
				SkipValue(json, ref i);
				break;
			}
			Skip(json, ref i);
			if (i < json.Length && json[i] == ',')
			{
				i++;
				continue;
			}
			if (i < json.Length && json[i] == '}')
			{
				i++;
				break;
			}
			throw new FormatException("json: record field");
		}
		return r;
	}

	private static void Skip(string s, ref int i)
	{
		while (i < s.Length)
		{
			char c = s[i];
			if (c == ' ' || c == '\t' || c == '\n' || c == '\r')
			{
				i++;
				continue;
			}
			break;
		}
	}

	private static string ReadStringOrNull(string s, ref int i)
	{
		Skip(s, ref i);
		if (i + 4 <= s.Length && s[i] == 'n' && s[i + 1] == 'u' && s[i + 2] == 'l' && s[i + 3] == 'l')
		{
			i += 4;
			return null;
		}
		return ReadString(s, ref i);
	}

	private static string ReadString(string s, ref int i)
	{
		Skip(s, ref i);
		if (i >= s.Length || s[i] != '"')
		{
			throw new FormatException("json: string");
		}
		i++;
		StringBuilder sb = new StringBuilder();
		while (i < s.Length)
		{
			char c = s[i++];
			switch (c)
			{
			case '"':
				return sb.ToString();
			default:
				sb.Append(c);
				break;
			case '\\':
			{
				if (i >= s.Length)
				{
					throw new FormatException("json: escape");
				}
				char e = s[i++];
				switch (e)
				{
				case '"':
				case '/':
				case '\\':
					sb.Append(e);
					break;
				case 'b':
					sb.Append('\b');
					break;
				case 'f':
					sb.Append('\f');
					break;
				case 'n':
					sb.Append('\n');
					break;
				case 'r':
					sb.Append('\r');
					break;
				case 't':
					sb.Append('\t');
					break;
				case 'u':
				{
					int v = 0;
					for (int j = 0; j < 4; j++)
					{
						if (i >= s.Length)
						{
							throw new FormatException("json: \\u");
						}
						char h = s[i++];
						int x = ((h >= '0' && h <= '9') ? (h - 48) : ((h >= 'a' && h <= 'f') ? (h - 97 + 10) : ((h >= 'A' && h <= 'F') ? (h - 65 + 10) : (-1))));
						if (x < 0)
						{
							throw new FormatException("json: \\u");
						}
						v = v * 16 + x;
					}
					sb.Append((char)v);
					break;
				}
				default:
					throw new FormatException("json: escape");
				}
				break;
			}
			}
		}
		throw new FormatException("json: unterminated string");
	}

	private static bool ReadBool(string s, ref int i)
	{
		Skip(s, ref i);
		if (i + 4 <= s.Length && s.CompareOrdinal(i, "true"))
		{
			i += 4;
			return true;
		}
		if (i + 5 <= s.Length && s.CompareOrdinal(i, "false"))
		{
			i += 5;
			return false;
		}
		throw new FormatException("json: bool");
	}

	private static uint ReadUInt(string s, ref int i)
	{
		long j = ReadLong(s, ref i);
		if (j < 0)
		{
			j = 0L;
		}
		_ = uint.MaxValue;
		return (uint)j;
	}

	private static float ReadFloat(string s, ref int i)
	{
		if (float.TryParse(ReadNumberToken(s, ref i), NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
		{
			return f;
		}
		throw new FormatException("json: number");
	}

	private static long ReadLong(string s, ref int i)
	{
		string tok = ReadNumberToken(s, ref i);
		if (long.TryParse(tok, NumberStyles.Integer, CultureInfo.InvariantCulture, out var j))
		{
			return j;
		}
		if (decimal.TryParse(tok, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
		{
			return (long)d;
		}
		throw new FormatException("json: number");
	}

	private static string ReadNumberToken(string s, ref int i)
	{
		Skip(s, ref i);
		int a = i;
		if (i < s.Length && (s[i] == '-' || s[i] == '+'))
		{
			i++;
		}
		while (i < s.Length)
		{
			char c = s[i];
			if ((c < '0' || c > '9') && c != '.' && c != 'e' && c != 'E' && c != '+' && c != '-')
			{
				break;
			}
			i++;
		}
		if (i == a)
		{
			throw new FormatException("json: number");
		}
		return s.Substring(a, i - a);
	}

	private static void SkipValue(string s, ref int i)
	{
		Skip(s, ref i);
		if (i >= s.Length)
		{
			throw new FormatException("json: eof");
		}
		switch (s[i])
		{
		case '"':
			ReadString(s, ref i);
			break;
		case '{':
			SkipContainer(s, ref i, '{', '}');
			break;
		case '[':
			SkipContainer(s, ref i, '[', ']');
			break;
		case 'f':
		case 't':
			ReadBool(s, ref i);
			break;
		case 'n':
			if (i + 4 <= s.Length)
			{
				i += 4;
				break;
			}
			throw new FormatException("json: null");
		default:
			ReadNumberToken(s, ref i);
			break;
		}
	}

	private static void SkipContainer(string s, ref int i, char open, char close)
	{
		if (s[i] != open)
		{
			throw new FormatException("json: container");
		}
		int depth = 1;
		i++;
		while (i < s.Length && depth > 0)
		{
			char c = s[i];
			if (c == '"')
			{
				ReadString(s, ref i);
				continue;
			}
			if (c == open)
			{
				depth++;
			}
			else if (c == close)
			{
				depth--;
			}
			i++;
		}
	}
}

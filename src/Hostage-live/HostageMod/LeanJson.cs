using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HostageMod;

internal sealed class LeanJson
{
	private readonly TextReader _r;

	private readonly char[] _buf = new char[32768];

	private int _len;

	private int _pos;

	private readonly StringBuilder _sb = new StringBuilder(256);

	private char[] _key = new char[128];

	private int _keyLen;

	private LeanJson(TextReader r)
	{
		_r = r;
	}

	private static StreamReader Open(string path)
	{
		return new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 65536, FileOptions.SequentialScan), Encoding.UTF8, detectEncodingFromByteOrderMarks: true, 65536);
	}

	public static object ReadRecords(string path, string[] keep)
	{
		using StreamReader sr = Open(path);
		return new LeanJson(sr).Records(keep);
	}

	public static object ReadRoot(string path, string[] keep)
	{
		using StreamReader sr = Open(path);
		return new LeanJson(sr).Root(keep);
	}

	public static int ForEach(string path, Action<object> each)
	{
		using StreamReader sr = Open(path);
		return new LeanJson(sr).Each(each);
	}

	private object Records(string[] keep)
	{
		Ws();
		switch (Peek())
		{
		case 91:
		{
			Next();
			List<object> list = new List<object>(1024);
			Ws();
			if (Peek() == 93)
			{
				Next();
				End();
				return list.ToArray();
			}
			while (true)
			{
				Ws();
				list.Add((Peek() == 123) ? Filtered(keep) : Value(build: true));
				Ws();
				switch (Next())
				{
				case 44:
					break;
				default:
					throw Bad("array");
				case 93:
					End();
					return list.ToArray();
				}
			}
		}
		case 123:
		{
			Next();
			Dictionary<string, object> map = new Dictionary<string, object>(1024);
			Ws();
			if (Peek() == 125)
			{
				Next();
				End();
				return map;
			}
			while (true)
			{
				Ws();
				string i = String(build: true);
				Ws();
				if (Next() != 58)
				{
					break;
				}
				Ws();
				map[i] = ((Peek() == 123) ? Filtered(keep) : Value(build: true));
				Ws();
				switch (Next())
				{
				case 44:
					break;
				default:
					throw Bad("object");
				case 125:
					End();
					return map;
				}
			}
			throw Bad("colon");
		}
		default:
			throw Bad("root");
		}
	}

	private object Root(string[] keep)
	{
		Ws();
		if (Peek() != 123)
		{
			return Value(build: true);
		}
		Dictionary<string, object> result = Filtered(keep);
		End();
		return result;
	}

	private int Each(Action<object> each)
	{
		Ws();
		if (Next() != 91)
		{
			throw Bad("root array");
		}
		int i = 0;
		Ws();
		if (Peek() == 93)
		{
			Next();
			End();
			return 0;
		}
		while (true)
		{
			Ws();
			each(Value(build: true));
			i++;
			Ws();
			switch (Next())
			{
			case 44:
				break;
			default:
				throw Bad("array");
			case 93:
				End();
				return i;
			}
		}
	}

	private void End()
	{
		Ws();
		if (Peek() != -1)
		{
			throw Bad("trailing data");
		}
	}

	private Dictionary<string, object> Filtered(string[] keep)
	{
		if (Next() != 123)
		{
			throw Bad("object");
		}
		Dictionary<string, object> d = new Dictionary<string, object>();
		Ws();
		if (Peek() == 125)
		{
			Next();
			return d;
		}
		while (true)
		{
			Ws();
			string i = KeyMatch(keep);
			Ws();
			if (Next() != 58)
			{
				break;
			}
			Ws();
			if (i != null)
			{
				d[i] = Value(build: true);
			}
			else
			{
				Value(build: false);
			}
			Ws();
			switch (Next())
			{
			case 44:
				break;
			case 125:
				return d;
			default:
				throw Bad("object");
			}
		}
		throw Bad("colon");
	}

	private object Value(bool build)
	{
		int c = Peek();
		switch (c)
		{
		case 123:
		{
			Next();
			Dictionary<string, object> d = (build ? new Dictionary<string, object>() : null);
			Ws();
			if (Peek() == 125)
			{
				Next();
				return d;
			}
			while (true)
			{
				Ws();
				string i = String(build);
				Ws();
				if (Next() != 58)
				{
					break;
				}
				Ws();
				object v2 = Value(build);
				if (build)
				{
					d[i] = v2;
				}
				Ws();
				switch (Next())
				{
				case 44:
					break;
				case 125:
					return d;
				default:
					throw Bad("object");
				}
			}
			throw Bad("colon");
		}
		case 91:
		{
			Next();
			List<object> j = (build ? new List<object>() : null);
			Ws();
			if (Peek() == 93)
			{
				Next();
				if (!build)
				{
					return null;
				}
				return new object[0];
			}
			while (true)
			{
				Ws();
				object v = Value(build);
				if (build)
				{
					j.Add(v);
				}
				Ws();
				switch (Next())
				{
				case 44:
					break;
				case 93:
					if (!build)
					{
						return null;
					}
					return j.ToArray();
				default:
					throw Bad("array");
				}
			}
		}
		case 34:
			return String(build);
		case 116:
			Lit("true");
			return true;
		case 102:
			Lit("false");
			return false;
		case 110:
			Lit("null");
			return null;
		default:
			switch (c)
			{
			case 45:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
				return Number(build);
			default:
				throw Bad("value");
			}
		}
	}

	private void Lit(string s)
	{
		for (int i = 0; i < s.Length; i++)
		{
			if (Next() != s[i])
			{
				throw Bad("literal");
			}
		}
	}

	private object Number(bool build)
	{
		_sb.Clear();
		bool frac = false;
		while (true)
		{
			int c = Peek();
			if ((c < 48 || c > 57) && c != 45 && c != 43)
			{
				if (c != 46 && c != 101 && c != 69)
				{
					break;
				}
				frac = true;
			}
			Next();
			if (build)
			{
				_sb.Append((char)c);
			}
		}
		if (!build)
		{
			return null;
		}
		string s = _sb.ToString();
		if (!frac)
		{
			if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
			{
				return i;
			}
			if (long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var j))
			{
				return j;
			}
		}
		if (decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var k))
		{
			return k;
		}
		if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var db))
		{
			return db;
		}
		throw Bad("number");
	}

	private string String(bool build)
	{
		if (Next() != 34)
		{
			throw Bad("string");
		}
		if (build)
		{
			_sb.Clear();
		}
		while (true)
		{
			int c = Next();
			switch (c)
			{
			case -1:
				throw Bad("eof in string");
			case 34:
				if (!build)
				{
					return null;
				}
				return _sb.ToString();
			case 92:
			{
				char ch;
				switch (Next())
				{
				case 34:
					ch = '"';
					break;
				case 92:
					ch = '\\';
					break;
				case 47:
					ch = '/';
					break;
				case 98:
					ch = '\b';
					break;
				case 102:
					ch = '\f';
					break;
				case 110:
					ch = '\n';
					break;
				case 114:
					ch = '\r';
					break;
				case 116:
					ch = '\t';
					break;
				case 117:
				{
					int v = 0;
					for (int i = 0; i < 4; i++)
					{
						int h = Next();
						int x = ((h >= 48 && h <= 57) ? (h - 48) : ((h >= 97 && h <= 102) ? (h - 97 + 10) : ((h >= 65 && h <= 70) ? (h - 65 + 10) : (-1))));
						if (x < 0)
						{
							throw Bad("\\u escape");
						}
						v = v * 16 + x;
					}
					ch = (char)v;
					break;
				}
				default:
					throw Bad("escape");
				}
				if (build)
				{
					_sb.Append(ch);
				}
				break;
			}
			default:
				if (build)
				{
					_sb.Append((char)c);
				}
				break;
			}
		}
	}

	private string KeyMatch(string[] keep)
	{
		if (Next() != 34)
		{
			throw Bad("key");
		}
		_keyLen = 0;
		bool esc = false;
		while (true)
		{
			int c = Next();
			switch (c)
			{
			case -1:
				throw Bad("eof in key");
			case 92:
				esc = true;
				if (Next() == 117)
				{
					for (int i = 0; i < 4; i++)
					{
						Next();
					}
				}
				break;
			default:
				if (_keyLen == _key.Length)
				{
					Array.Resize(ref _key, _key.Length * 2);
				}
				_key[_keyLen++] = (char)c;
				break;
			case 34:
				if (esc)
				{
					return null;
				}
				foreach (string s in keep)
				{
					if (s.Length == _keyLen)
					{
						int j;
						for (j = 0; j < _keyLen && _key[j] == s[j]; j++)
						{
						}
						if (j == _keyLen)
						{
							return s;
						}
					}
				}
				return null;
			}
		}
	}

	private void Ws()
	{
		while (true)
		{
			int c = Peek();
			if (c == 32 || c == 9 || c == 10 || c == 13)
			{
				_pos++;
				continue;
			}
			break;
		}
	}

	private int Peek()
	{
		if (_pos >= _len)
		{
			_len = _r.Read(_buf, 0, _buf.Length);
			_pos = 0;
			if (_len <= 0)
			{
				_len = 0;
				return -1;
			}
		}
		return _buf[_pos];
	}

	private int Next()
	{
		int num = Peek();
		if (num != -1)
		{
			_pos++;
		}
		return num;
	}

	private static FormatException Bad(string what)
	{
		return new FormatException("json: bad " + what);
	}
}

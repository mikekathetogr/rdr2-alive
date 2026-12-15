using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace WoundsMod;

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
		using StreamReader r = Open(path);
		return new LeanJson(r).Records(keep);
	}

	public static object ReadRoot(string path, string[] keep)
	{
		using StreamReader r = Open(path);
		return new LeanJson(r).Root(keep);
	}

	public static int ForEach(string path, Action<object> each)
	{
		using StreamReader r = Open(path);
		return new LeanJson(r).Each(each);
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
			Dictionary<string, object> dictionary = new Dictionary<string, object>(1024);
			Ws();
			if (Peek() == 125)
			{
				Next();
				End();
				return dictionary;
			}
			while (true)
			{
				Ws();
				string key = String(build: true);
				Ws();
				if (Next() != 58)
				{
					break;
				}
				Ws();
				dictionary[key] = ((Peek() == 123) ? Filtered(keep) : Value(build: true));
				Ws();
				switch (Next())
				{
				case 44:
					break;
				default:
					throw Bad("object");
				case 125:
					End();
					return dictionary;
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
		int num = 0;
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
			num++;
			Ws();
			switch (Next())
			{
			case 44:
				break;
			default:
				throw Bad("array");
			case 93:
				End();
				return num;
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
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Ws();
		if (Peek() == 125)
		{
			Next();
			return dictionary;
		}
		while (true)
		{
			Ws();
			string text = KeyMatch(keep);
			Ws();
			if (Next() != 58)
			{
				break;
			}
			Ws();
			if (text != null)
			{
				dictionary[text] = Value(build: true);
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
				return dictionary;
			default:
				throw Bad("object");
			}
		}
		throw Bad("colon");
	}

	private object Value(bool build)
	{
		int num = Peek();
		switch (num)
		{
		case 123:
		{
			Next();
			Dictionary<string, object> dictionary = (build ? new Dictionary<string, object>() : null);
			Ws();
			if (Peek() == 125)
			{
				Next();
				return dictionary;
			}
			while (true)
			{
				Ws();
				string key = String(build);
				Ws();
				if (Next() != 58)
				{
					break;
				}
				Ws();
				object value = Value(build);
				if (build)
				{
					dictionary[key] = value;
				}
				Ws();
				switch (Next())
				{
				case 44:
					break;
				case 125:
					return dictionary;
				default:
					throw Bad("object");
				}
			}
			throw Bad("colon");
		}
		case 91:
		{
			Next();
			List<object> list = (build ? new List<object>() : null);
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
				object item = Value(build);
				if (build)
				{
					list.Add(item);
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
					return list.ToArray();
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
			if (num == 45 || (uint)(num - 48) <= 9u)
			{
				return Number(build);
			}
			throw Bad("value");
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
		bool flag = false;
		while (true)
		{
			int num = Peek();
			if ((num < 48 || num > 57) && num != 45 && num != 43)
			{
				if (num != 46 && num != 101 && num != 69)
				{
					break;
				}
				flag = true;
			}
			Next();
			if (build)
			{
				_sb.Append((char)num);
			}
		}
		if (!build)
		{
			return null;
		}
		string s = _sb.ToString();
		if (!flag)
		{
			if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			if (long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				return result2;
			}
		}
		if (decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
		{
			return result3;
		}
		if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
		{
			return result4;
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
			int num = Next();
			switch (num)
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
				char value;
				switch (Next())
				{
				case 34:
					value = '"';
					break;
				case 92:
					value = '\\';
					break;
				case 47:
					value = '/';
					break;
				case 98:
					value = '\b';
					break;
				case 102:
					value = '\f';
					break;
				case 110:
					value = '\n';
					break;
				case 114:
					value = '\r';
					break;
				case 116:
					value = '\t';
					break;
				case 117:
				{
					int num2 = 0;
					for (int i = 0; i < 4; i++)
					{
						int num3 = Next();
						int num4 = ((num3 >= 48 && num3 <= 57) ? (num3 - 48) : ((num3 >= 97 && num3 <= 102) ? (num3 - 97 + 10) : ((num3 >= 65 && num3 <= 70) ? (num3 - 65 + 10) : (-1))));
						if (num4 < 0)
						{
							throw Bad("\\u escape");
						}
						num2 = num2 * 16 + num4;
					}
					value = (char)num2;
					break;
				}
				default:
					throw Bad("escape");
				}
				if (build)
				{
					_sb.Append(value);
				}
				break;
			}
			default:
				if (build)
				{
					_sb.Append((char)num);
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
		bool flag = false;
		while (true)
		{
			int num = Next();
			switch (num)
			{
			case -1:
				throw Bad("eof in key");
			case 92:
				flag = true;
				if (Next() == 117)
				{
					for (int k = 0; k < 4; k++)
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
				_key[_keyLen++] = (char)num;
				break;
			case 34:
				if (flag)
				{
					return null;
				}
				foreach (string text in keep)
				{
					if (text.Length == _keyLen)
					{
						int j;
						for (j = 0; j < _keyLen && _key[j] == text[j]; j++)
						{
						}
						if (j == _keyLen)
						{
							return text;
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
			int num = Peek();
			if (num == 32 || num == 9 || num == 10 || num == 13)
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

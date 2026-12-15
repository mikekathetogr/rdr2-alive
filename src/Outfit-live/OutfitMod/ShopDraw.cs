using System;
using System.Linq;

namespace OutfitMod;

internal static class ShopDraw
{
	public static string CleanLabel(string label)
	{
		if (string.IsNullOrEmpty(label))
		{
			return "";
		}
		string s = label;
		int t = s.IndexOf("  /  tap:", StringComparison.Ordinal);
		if (t >= 0)
		{
			s = s.Substring(0, t);
		}
		s = s.TrimEnd();
		int sp = s.LastIndexOf(' ');
		string tail = ((sp >= 0) ? s.Substring(sp + 1).Trim('(', ')') : "");
		int sl = tail.IndexOf('/');
		if (sl > 0 && sl < tail.Length - 1 && tail.Substring(0, sl).All(char.IsDigit) && tail.Substring(sl + 1).All(char.IsDigit))
		{
			s = s.Substring(0, sp).TrimEnd();
		}
		return s;
	}

	public static string HintText(string key, string shop, int options)
	{
		return "[" + PrettyKey(key) + "] Outfit: " + (string.IsNullOrEmpty(shop) ? "this shop" : shop) + ((options > 0) ? (" (" + options + ((options == 1) ? " option)" : " options)")) : "");
	}

	public static string PrettyKey(string k)
	{
		if (string.IsNullOrWhiteSpace(k))
		{
			return "";
		}
		string t = k.Trim();
		if (t == ";" || t.Equals("OemSemicolon", StringComparison.OrdinalIgnoreCase))
		{
			return ";";
		}
		return t.ToUpperInvariant();
	}

	public static bool KeyMatches(string configured, string keyCode)
	{
		if (string.IsNullOrWhiteSpace(configured) || string.IsNullOrWhiteSpace(keyCode))
		{
			return false;
		}
		string want = configured.Trim();
		string got = keyCode.Trim();
		if (want == ";" || want.Equals("OemSemicolon", StringComparison.OrdinalIgnoreCase))
		{
			return got.Equals("OemSemicolon", StringComparison.OrdinalIgnoreCase);
		}
		return got.Equals(want, StringComparison.OrdinalIgnoreCase);
	}

	public static bool ShowHint(bool enabled, bool atCounter, bool fresh, bool onFoot, bool dead, bool menuOpen, int rows)
	{
		if (enabled && atCounter && fresh && onFoot && !dead && !menuOpen)
		{
			return rows > 0;
		}
		return false;
	}

	public static string Why(string label, bool on)
	{
		if (!on)
		{
			if (!string.IsNullOrWhiteSpace(label))
			{
				return CleanLabel(label);
			}
			return "not now";
		}
		return null;
	}
}

using System.Collections.Generic;

namespace OutfitMod;

internal static class IniKeys07422
{
	public static bool TryGet(Dictionary<string, string> v, Dictionary<string, string> sec, string k, out string s)
	{
		s = null;
		if (k == null)
		{
			return false;
		}
		if (v != null && v.TryGetValue(k, out s))
		{
			return true;
		}
		if (k.IndexOf('.') > 0 && sec != null && sec.TryGetValue(k, out s))
		{
			return true;
		}
		s = null;
		return false;
	}

	public static bool ParseBool(string s, bool d)
	{
		if (s == null)
		{
			return d;
		}
		s = s.Trim().ToLowerInvariant();
		switch (s)
		{
		default:
			return d;
		case "false":
		case "0":
		case "no":
		case "off":
			return false;
		case "true":
		case "1":
		case "yes":
		case "on":
			return true;
		}
	}
}

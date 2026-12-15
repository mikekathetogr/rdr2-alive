using System;
using System.Collections.Generic;
using System.Globalization;

namespace NemesisSystem;

internal static class P4IsolationRules
{
	public static bool IsHeldNotice(string text)
	{
		if (text == null)
		{
			return false;
		}
		if (!text.StartsWith("Riders coming up behind you", StringComparison.Ordinal))
		{
			return text.StartsWith("Bounty hunters on your trail", StringComparison.Ordinal);
		}
		return true;
	}

	public static string Messenger(bool inTown, string town, float crewM, float personM, float limitM)
	{
		if (inTown)
		{
			return "in " + (string.IsNullOrEmpty(town) ? "town" : town);
		}
		if (crewM >= 0f && crewM <= limitM)
		{
			return "crew within " + crewM.ToString("0") + " m";
		}
		if (personM >= 0f && personM <= limitM)
		{
			return "a person within " + personM.ToString("0") + " m";
		}
		return null;
	}

	public static string SuppressLine(string text, float nearestM)
	{
		string text2 = ((nearestM < 0f) ? "none seen" : (nearestM.ToString("0") + " m"));
		return "[ISOLATION] warning suppressed: " + text + " (alone, nearest person " + text2 + ")";
	}

	public static string Step(bool expired, bool arrived, bool gone, bool messenger)
	{
		if (expired)
		{
			return "drop-expired";
		}
		if (gone)
		{
			return "drop-gone";
		}
		if (arrived)
		{
			return "drop-arrived";
		}
		if (!messenger)
		{
			return "keep";
		}
		return "deliver";
	}

	public static bool Expired(int now, int at, int maxMs)
	{
		return now - at > maxMs;
	}

	public static int ParseBus(string v, out string reason, out float nearest)
	{
		reason = null;
		nearest = -1f;
		if (v == null)
		{
			return -1;
		}
		if (v.StartsWith("alone:", StringComparison.Ordinal))
		{
			if (float.TryParse(v.Substring(6), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				nearest = result;
			}
			return 0;
		}
		if (v.StartsWith("ok:", StringComparison.Ordinal))
		{
			reason = v.Substring(3);
			if (reason == "gate off" || reason == "error")
			{
				return -1;
			}
			return 1;
		}
		return -1;
	}

	public static P4IsoCfg Parse(string[] lines)
	{
		P4IsoCfg p4IsoCfg = new P4IsoCfg();
		if (lines == null)
		{
			return p4IsoCfg;
		}
		bool flag = false;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[')
			{
				flag = text.StartsWith("[Warnings]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				int num = text.IndexOf(';');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				int num2 = text.IndexOf('=');
				if (num2 <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
				string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
				int num3;
				switch (text3)
				{
				default:
					num3 = ((text3 == "off") ? 1 : 0);
					break;
				case "false":
				case "0":
				case "no":
					num3 = 1;
					break;
				}
				bool flag2 = (byte)num3 != 0;
				switch (text2)
				{
				case "isolationgate":
					p4IsoCfg.Gate = !flag2;
					break;
				case "defertotown":
					p4IsoCfg.Defer = !flag2;
					break;
				case "isolationpersonm":
				{
					if (float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
					{
						p4IsoCfg.PersonM = ((result2 < 5f) ? 5f : ((result2 > 200f) ? 200f : result2));
					}
					break;
				}
				case "defermaxsec":
				{
					if (int.TryParse(text3, out var result))
					{
						p4IsoCfg.DeferMaxSec = ((result < 10) ? 10 : ((result > 900) ? 900 : result));
					}
					break;
				}
				}
			}
		}
		return p4IsoCfg;
	}

	public static void Add(List<P4IsoPend> l, P4IsoPend p)
	{
		for (int i = 0; i < l.Count; i++)
		{
			if (l[i].Kind == p.Kind && l[i].Key == p.Key)
			{
				l.RemoveAt(i);
				break;
			}
		}
		l.Add(p);
		while (l.Count > 4)
		{
			l.RemoveAt(0);
		}
	}
}

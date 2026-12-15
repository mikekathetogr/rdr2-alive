using System;
using System.Globalization;

namespace WoundsMod;

public static class KoPunchRule0951
{
	public enum Kind
	{
		Pass,
		Fail,
		Info
	}

	public static bool Enabled = true;

	public const int Hits = 7;

	public const int HitGapMs = 400;

	public const int MaxHits = 12;

	public const int CheckAtMs = 3000;

	public const int StayMs = 10000;

	public const int MaxUpGapMs = 1000;

	public const int AgainLimit = 5;

	public const int FlinchLeadMs = 120;

	public const float DefaultDmg = 10f;

	public const float PickRangeM = 20f;

	public const float CuffedPickRangeM = 45f;

	public static bool IsDown(bool ragdoll, bool koTask, bool hogtied)
	{
		return ragdoll || koTask || hogtied;
	}

	public static bool IsDown2(bool ragdoll, bool upright, bool hogtied)
	{
		return ragdoll || !upright || hogtied;
	}

	public static void ParseArg2(string arg, out string mode, out bool flinch, out float dmg)
	{
		mode = "";
		flinch = false;
		dmg = 10f;
		if (string.IsNullOrWhiteSpace(arg))
		{
			return;
		}
		string[] array = arg.Trim().ToLowerInvariant().Split(':');
		if (array[0] == "bound" || array[0] == "free" || array[0] == "cuffed")
		{
			mode = array[0];
		}
		if (mode == "free")
		{
			flinch = true;
		}
		for (int i = 1; i < array.Length; i++)
		{
			float result;
			if (array[i] == "noflinch")
			{
				flinch = false;
			}
			else if (array[i] == "flinch")
			{
				flinch = true;
			}
			else if (array[i].StartsWith("dmg=", StringComparison.Ordinal) && float.TryParse(array[i].Substring(4), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				dmg = Math.Max(1f, Math.Min(40f, result));
			}
		}
	}

	public static string Line2(Kind k, string mode, int ped, int hits, int koAtHit, bool downAtCheck, bool ragAtCheck, bool uprightAtCheck, string rawAtCheck, int longestUpMs, int againOrders, int koFails, bool clipOn, bool clip2On, string why)
	{
		string text = "[KOPUNCH-TEST] " + k switch
		{
			Kind.Fail => "FAIL ", 
			Kind.Pass => "PASS ", 
			_ => "INFO ", 
		} + mode + " ped " + ped + ": ";
		if (k == Kind.Info)
		{
			return text + why + " (" + hits + " hits); run the row again.";
		}
		return text + "hits " + hits + ((koAtHit > 0) ? (" (knock-out recorded at hit " + koAtHit + ")") : "") + ", at " + 3 + " s down=" + (downAtCheck ? "yes" : "no") + " (ragdoll " + (ragAtCheck ? "yes" : "no") + ", upright " + (uprightAtCheck ? "yes" : "no") + "; raw KO status " + rawAtCheck + " is NOT used), longest stand-up gap " + longestUpMs + " ms in the next " + 10 + " s, 'ragdoll again' orders " + againOrders + ", [KOFAIL] " + koFails + ", HostageKoClip " + (clipOn ? "on" : "off") + ", HostageKoClip2 " + (clip2On ? "on" : "off") + ((k == Kind.Fail) ? (" - " + why) : "");
	}

	public static bool MoreHits(int hits, bool koRecorded)
	{
		if (hits >= 7)
		{
			if (!koRecorded)
			{
				return hits < 12;
			}
			return false;
		}
		return true;
	}

	public static Kind Judge(bool koRecorded, bool downAtCheck, int longestUpMs, int againOrders, int koFails, out string why)
	{
		why = "";
		if (!koRecorded)
		{
			why = "no knock-out recorded after the head hits";
			return Kind.Info;
		}
		if (!downAtCheck)
		{
			why = "not down " + 3 + " s after the last hit";
			return Kind.Fail;
		}
		if (longestUpMs > 1000)
		{
			why = "got up for " + longestUpMs + " ms during the next " + 10 + " s";
			return Kind.Fail;
		}
		if (againOrders >= 5)
		{
			why = againOrders + " 'ragdoll again' orders (limit " + 5 + ")";
			return Kind.Fail;
		}
		if (koFails > 0)
		{
			why = koFails + " [KOFAIL] line(s)";
			return Kind.Fail;
		}
		return Kind.Pass;
	}

	public static string Line(Kind k, string mode, int ped, int hits, int koAtHit, bool downAtCheck, bool ragAtCheck, bool koTaskAtCheck, int longestUpMs, int againOrders, int koFails, bool clipOn, string why)
	{
		string text = "[KOPUNCH-TEST] " + k switch
		{
			Kind.Fail => "FAIL ", 
			Kind.Pass => "PASS ", 
			_ => "INFO ", 
		} + mode + " ped " + ped + ": ";
		if (k == Kind.Info)
		{
			return text + why + " (" + hits + " hits); run the row again.";
		}
		return text + "hits " + hits + ((koAtHit > 0) ? (" (knock-out recorded at hit " + koAtHit + ")") : "") + ", at " + 3 + " s down=" + (downAtCheck ? "yes" : "no") + " (ragdoll " + (ragAtCheck ? "yes" : "no") + ", KO task " + (koTaskAtCheck ? "yes" : "no") + "), longest stand-up gap " + longestUpMs + " ms in the next " + 10 + " s, 'ragdoll again' orders " + againOrders + ", [KOFAIL] " + koFails + ", HostageKoClip " + (clipOn ? "on" : "off") + ((k == Kind.Fail) ? (" - " + why) : "");
	}

	public static void ParseArg(string arg, out string mode, out bool flinch, out float dmg)
	{
		mode = "";
		flinch = true;
		dmg = 10f;
		if (string.IsNullOrWhiteSpace(arg))
		{
			return;
		}
		string[] array = arg.Trim().ToLowerInvariant().Split(':');
		if (array[0] == "bound" || array[0] == "free")
		{
			mode = array[0];
		}
		for (int i = 1; i < array.Length; i++)
		{
			float result;
			if (array[i] == "noflinch")
			{
				flinch = false;
			}
			else if (array[i].StartsWith("dmg=", StringComparison.Ordinal) && float.TryParse(array[i].Substring(4), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				dmg = Math.Max(1f, Math.Min(40f, result));
			}
		}
	}
}

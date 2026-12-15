using System;
using System.Globalization;

namespace HostageMod;

internal static class PersistVisibleCore
{
	public enum Cmd
	{
		None,
		Check,
		Fix
	}

	public static bool Enabled = true;

	public const string Tag = "[PERSIST]";

	public const string CheckTag = "[PERSISTCHECK]";

	public const int VerifyAtMs = 2000;

	public const int WatchMs = 8000;

	public const int StepMs = 500;

	public const float UndergroundM = 0.75f;

	public const float FellM = 3f;

	public const float ProbeMaxM = 15f;

	public static bool WantVariation(bool enabled)
	{
		return enabled;
	}

	public static float SpawnZ(float recZ, bool groundFound, float groundZ)
	{
		if (!groundFound)
		{
			return recZ;
		}
		float d = groundZ - recZ;
		if (d > 0.75f && d < 15f)
		{
			return groundZ + 0.1f;
		}
		return recZ;
	}

	public static bool Fell(float curZ, float recZ)
	{
		return curZ < recZ - 3f;
	}

	public static float RecoverZ(float recZ, bool groundFound, float groundZ)
	{
		if (groundFound && Math.Abs(groundZ - recZ) < 15f)
		{
			return groundZ + 0.1f;
		}
		return recZ + 0.5f;
	}

	public static Cmd Parse(string c)
	{
		string s = (c ?? "").Trim().ToLowerInvariant();
		while (s.Contains("  "))
		{
			s = s.Replace("  ", " ");
		}
		switch (s)
		{
		case "persistcheck":
		case "check":
			return Cmd.Check;
		case "persistcheck fix":
		case "check fix":
			return Cmd.Fix;
		default:
			return Cmd.None;
		}
	}

	public static string F(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	public static string RestoredLine(string id, int ped, uint model, string variation, string outfit, bool visible, int alpha, bool collisionOn, float recZ, float spawnZ, string state, bool tied, bool shackled)
	{
		return "[PERSIST] restored id=" + id + " ped=" + ped + " model=0x" + model.ToString("X8") + " state=" + state + " tied=" + tied + " shackled=" + shackled + " | model loaded before CREATE_PED | outfit variation: " + variation + " saved outfit: " + outfit + " | visible=" + visible + " alpha=" + alpha + " collision=" + (collisionOn ? "on" : "OFF") + " | z saved " + F(recZ) + " spawned " + F(spawnZ) + ((spawnZ - recZ > 0.2f) ? " (saved z was inside the ground)" : "");
	}

	public static string VerifyLine(string id, int ped, bool exists, bool modelOk, bool visible, int alpha, bool collisionOff, float z, float recZ, string forced)
	{
		if (!exists)
		{
			return "[PERSIST] verify id=" + id + " ped=" + ped + " gone";
		}
		return "[PERSIST] verify id=" + id + " ped=" + ped + " modelOk=" + modelOk + " visible=" + visible + " alpha=" + alpha + " collisionDisabled=" + collisionOff + " z=" + F(z) + " (saved " + F(recZ) + ") forced: " + (string.IsNullOrEmpty(forced) ? "nothing needed" : forced);
	}

	public static bool RowOk(bool handleValid, bool modelOk, bool visible, int alpha, bool collisionDisabled, bool underground)
	{
		if (handleValid && modelOk && visible && (alpha < 0 || alpha >= 255) && !collisionDisabled)
		{
			return !underground;
		}
		return false;
	}

	public static string Verdict(bool fix, int rows, int bad, int missingInRange, int saved)
	{
		string head = "[PERSISTCHECK]" + (fix ? " FIX " : " ");
		if (rows == 0 && saved == 0)
		{
			return head + "INFO no saved captive and no live captive - take a hostage, save, quit, reload, then run this row";
		}
		if (bad > 0)
		{
			return head + "FAIL " + bad + " of " + rows + " captive(s) not right (see rows)" + (fix ? " - forced visible + alpha reset + collision on + outfit variation just now; run persistcheck again" : " - run 'persistcheck fix' to force visibility back on");
		}
		if (missingInRange > 0)
		{
			return head + "FAIL " + missingInRange + " saved captive(s) are within spawn range but no live ped has been re-created for them";
		}
		if (rows == 0)
		{
			return head + "INFO " + saved + " saved captive(s) but none re-created yet (out of spawn range or still settling) - go to them and run again";
		}
		return head + "PASS " + rows + " captive(s): handle valid, right model, visible, alpha 255, collision on" + (fix ? " (fix forced these on)" : "");
	}
}

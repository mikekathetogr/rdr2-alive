using System;
using System.Collections.Generic;
using System.Globalization;

namespace WoundsMod;

internal static class GunDiagRules
{
	public const float PickupRadiusM = 5f;

	public const float BodyRadiusM = 8f;

	public const float OnGunM = 1.2f;

	public const float NearGunM = 2.5f;

	public const int ScanMs = 1500;

	public const int KeyScanMs = 250;

	public const int MaxLines = 700;

	public const int MaxGuns = 6;

	public const int MaxBodies = 4;

	public static bool ShouldScan(bool enabled, bool keyPressed, bool bodyNearPlayer, int now, int lastScan, int linesUsed)
	{
		if (!enabled || linesUsed >= 700)
		{
			return false;
		}
		if (now < lastScan)
		{
			return true;
		}
		int num = now - lastScan;
		if (keyPressed)
		{
			return num >= 250;
		}
		if (bodyNearPlayer)
		{
			return num >= 1500;
		}
		return false;
	}

	public static string BodyKind(bool dead, bool hogtied, bool ragdoll, bool writhing, bool carried)
	{
		string text = (dead ? "dead" : (writhing ? "writhing" : ((!ragdoll) ? "standing" : "KO/ragdoll")));
		if (hogtied)
		{
			text += "+hogtied";
		}
		if (carried)
		{
			text += "+carried";
		}
		return text;
	}

	public static bool IsBody(bool dead, bool hogtied, bool ragdoll, bool writhing)
	{
		return dead || hogtied || ragdoll || writhing;
	}

	public static string Relation(float gunToBody)
	{
		if (gunToBody < 0f)
		{
			return "no body in range";
		}
		if (gunToBody <= 1.2f)
		{
			return "ON the gun";
		}
		if (gunToBody <= 2.5f)
		{
			return "next to the gun";
		}
		return "apart from the gun";
	}

	public static bool BodyCloseToGun(float gunToBody)
	{
		if (gunToBody >= 0f)
		{
			return gunToBody <= 2.5f;
		}
		return false;
	}

	public static string Hex(uint h)
	{
		return "0x" + h.ToString("X8");
	}

	public static string Pos(float x, float y, float z)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return x.ToString("0.0", invariantCulture) + "," + y.ToString("0.0", invariantCulture) + "," + z.ToString("0.0", invariantCulture);
	}

	public static string Meters(float d)
	{
		return d.ToString("0.0", CultureInfo.InvariantCulture) + " m";
	}

	public static string Reading(int guns, bool anyBodyOnOrNextToGun, int bodies, string lootTarget)
	{
		if (guns == 0)
		{
			if (bodies != 0)
			{
				return "NO pickup-object within " + 5f.ToString("0") + " m while " + bodies + " body(ies) are near: the gun is not a normal ground pickup (still on the man / not spawned / not flagged a pickup)";
			}
			return "no gun lying within " + 5f.ToString("0") + " m and no body near";
		}
		if (anyBodyOnOrNextToGun)
		{
			return "a gun lies on / next to a body (loot target now: " + lootTarget + ") - compare with [GUNDIAG] prompts below";
		}
		return "gun(s) lie clear of every body (loot target now: " + lootTarget + ")";
	}

	public static string LootTargetKind(int target, ICollection<int> gunHandles, ICollection<int> bodyHandles)
	{
		if (target == 0)
		{
			return "nothing";
		}
		if (gunHandles != null && gunHandles.Contains(target))
		{
			return "the gun (" + target + ")";
		}
		if (bodyHandles != null && bodyHandles.Contains(target))
		{
			return "a body (" + target + ")";
		}
		return "entity " + target;
	}

	public static string SceneSig(IEnumerable<string> parts)
	{
		return string.Join("|", new List<string>(parts).ToArray());
	}

	public static string Round(float v)
	{
		return (Math.Round((double)v * 2.0) / 2.0).ToString("0.0", CultureInfo.InvariantCulture);
	}
}

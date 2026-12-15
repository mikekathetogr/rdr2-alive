using System.Text;

namespace WoundsMod;

internal static class GrabCutRule09971
{
	public enum Verdict
	{
		Normal,
		Block
	}

	public static bool Enabled = true;

	public static int GroundMs = 700;

	public static int LinkMs = 2500;

	public static int TailMs = 3000;

	public static int RealKnifeMs = 1500;

	public const float ExecuteRangeM = 3.5f;

	public const float UprightHeadM = 0.35f;

	public static string LoadLine()
	{
		return "[Melee] UnarmedNoCuts=" + (Enabled ? "true" : "false") + " GrabGroundMs=" + GroundMs + " GrabLinkMs=" + LinkMs + " GrabTailMs=" + TailMs + (Enabled ? ": a plain grab (with or without a knife in hand) is blunt only; the neck artery cut is the ground execute only" : ": OFF = 0.9.9.70 (held knife makes a grab a knife wound, grapple = throat cut)");
	}

	public static bool IsLying(bool headKnown, float headAboveOriginM, bool hogtied)
	{
		if (!hogtied)
		{
			if (headKnown)
			{
				return headAboveOriginM <= 0.35f;
			}
			return false;
		}
		return true;
	}

	public static bool IsGroundExecute(bool lyingNow, int lyingForMs, bool gettingUp, bool carried, float rangeM)
	{
		if (lyingNow && lyingForMs >= GroundMs && !gettingUp && !carried)
		{
			return rangeM <= 3.5f;
		}
		return false;
	}

	public static bool AllowNeckRemap(bool enabled, bool groundExecute, bool testBenchFinisher)
	{
		return !enabled || groundExecute || testBenchFinisher;
	}

	public static Verdict Decide(bool enabled, bool killMove, bool reportedKnife, float dmg, bool groundExecute, bool linkNow, bool linkRecent, bool hostageHold, bool tailRecent, bool realKnifeRecent)
	{
		if (!enabled || killMove || groundExecute)
		{
			return Verdict.Normal;
		}
		bool flag = linkNow || linkRecent;
		if (reportedKnife)
		{
			if (flag)
			{
				return Verdict.Block;
			}
			if (dmg < 1f && (hostageHold || tailRecent))
			{
				return Verdict.Block;
			}
			return Verdict.Normal;
		}
		if (realKnifeRecent && !flag && !hostageHold)
		{
			return Verdict.Normal;
		}
		return Verdict.Block;
	}

	public static string Why(bool reportedKnife, bool grabbing, bool hostageHold, bool tail)
	{
		if (!reportedKnife)
		{
			if (!grabbing)
			{
				if (!hostageHold)
				{
					return "unarmed-reported hit on a man on his feet, knife only in hand";
				}
				return "unarmed-reported hit on a man you hold, knife only in hand";
			}
			return "unarmed-reported grab hit, knife only in hand";
		}
		if (!grabbing)
		{
			if (!tail)
			{
				return "zero-damage knife residual on a held man";
			}
			return "zero-damage knife residual right after a blocked grab";
		}
		return "knife-named hit while in a grapple with a man on his feet";
	}

	public static string DryCheck(bool enabled)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = enabled;
		bool flag2 = Decide(enabled: true, killMove: false, reportedKnife: false, 7.5f, groundExecute: false, linkNow: true, linkRecent: true, hostageHold: false, tailRecent: false, realKnifeRecent: false) == Verdict.Block;
		bool flag3 = Decide(enabled: true, killMove: false, reportedKnife: true, 7.5f, groundExecute: false, linkNow: true, linkRecent: true, hostageHold: false, tailRecent: false, realKnifeRecent: false) == Verdict.Block;
		bool flag4 = Decide(enabled: true, killMove: false, reportedKnife: false, 7.5f, groundExecute: true, linkNow: false, linkRecent: false, hostageHold: false, tailRecent: false, realKnifeRecent: false) == Verdict.Normal;
		bool flag5 = Decide(enabled: true, killMove: false, reportedKnife: true, 7.5f, groundExecute: false, linkNow: false, linkRecent: false, hostageHold: false, tailRecent: false, realKnifeRecent: false) == Verdict.Normal;
		bool flag6 = Decide(enabled: true, killMove: true, reportedKnife: true, 2000f, groundExecute: false, linkNow: true, linkRecent: true, hostageHold: false, tailRecent: false, realKnifeRecent: false) == Verdict.Normal;
		bool flag7 = Decide(enabled: true, killMove: false, reportedKnife: true, 0f, groundExecute: false, linkNow: false, linkRecent: false, hostageHold: true, tailRecent: false, realKnifeRecent: false) == Verdict.Block;
		bool flag8 = Decide(enabled: true, killMove: false, reportedKnife: false, 7.5f, groundExecute: false, linkNow: false, linkRecent: false, hostageHold: false, tailRecent: false, realKnifeRecent: true) == Verdict.Normal;
		bool flag9 = Decide(enabled: false, killMove: false, reportedKnife: false, 7.5f, groundExecute: false, linkNow: true, linkRecent: true, hostageHold: false, tailRecent: false, realKnifeRecent: false) == Verdict.Normal;
		bool flag10 = !AllowNeckRemap(enabled: true, groundExecute: false, testBenchFinisher: false) && AllowNeckRemap(enabled: true, groundExecute: true, testBenchFinisher: false) && AllowNeckRemap(enabled: false, groundExecute: false, testBenchFinisher: false);
		bool flag11 = !IsGroundExecute(lyingNow: true, GroundMs - 1, gettingUp: false, carried: false, 1f) && IsGroundExecute(lyingNow: true, GroundMs, gettingUp: false, carried: false, 1f) && !IsGroundExecute(lyingNow: false, 5000, gettingUp: false, carried: false, 1f) && !IsGroundExecute(lyingNow: true, 5000, gettingUp: true, carried: false, 1f) && !IsGroundExecute(lyingNow: true, 5000, gettingUp: false, carried: true, 1f) && !IsGroundExecute(lyingNow: true, 5000, gettingUp: false, carried: false, 5f);
		bool flag12 = IsLying(headKnown: true, 0.1f, hogtied: false) && !IsLying(headKnown: true, 0.7f, hogtied: false) && IsLying(headKnown: false, 0f, hogtied: true) && !IsLying(headKnown: false, 0f, hogtied: false);
		flag = flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7 && flag8 && flag9 && flag10 && flag11 && flag12;
		stringBuilder.Append(flag ? "PASS" : "FAIL").Append(" grabcut: UnarmedNoCuts=").Append(enabled)
			.Append(" GrabGroundMs=")
			.Append(GroundMs)
			.Append(" GrabLinkMs=")
			.Append(LinkMs)
			.Append(" GrabTailMs=")
			.Append(TailMs);
		stringBuilder.Append(" | dry table: plain grab with knife in hand=blunt:").Append(flag2).Append(" knife-named hit in a grapple=blunt:")
			.Append(flag3)
			.Append(" ground execute stays a knife hit:")
			.Append(flag4)
			.Append(" real swing stays a knife hit:")
			.Append(flag5)
			.Append(" kill move untouched:")
			.Append(flag6)
			.Append(" zero-damage residual on a held man=blunt:")
			.Append(flag7)
			.Append(" Phase 8 tail kept:")
			.Append(flag8)
			.Append(" switch off = 0.9.9.70:")
			.Append(flag9)
			.Append(" neck remap only for the ground execute:")
			.Append(flag10)
			.Append(" ground test (lying >= ")
			.Append(GroundMs)
			.Append(" ms, <= 3.5 m, not carried / getting up):")
			.Append(flag11)
			.Append(" lying test:")
			.Append(flag12);
		return stringBuilder.ToString();
	}
}

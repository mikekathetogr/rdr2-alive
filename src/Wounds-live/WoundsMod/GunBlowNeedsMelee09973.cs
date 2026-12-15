using System.Text;

namespace WoundsMod;

internal static class GunBlowNeedsMelee09973
{
	public static bool Enabled = true;

	public static string LoadLine()
	{
		return "[Hits] GunBlowNeedsMelee=" + (Enabled ? "true" : "false") + (Enabled ? ": a firearm hit is a pistol-whip / butt blow only when the attacker is within melee range AND in melee; otherwise it is a bullet wound" : ": OFF = 0.9.9.72 (any firearm hit without shot evidence is a gun blow)");
	}

	public static float LimitM(float gunBlowRange)
	{
		if (!(gunBlowRange > 2.05f))
		{
			return 2.05f;
		}
		return gunBlowRange;
	}

	public static bool CloseMeleeFlag(bool gameMeleeFlag, float rangeM, float gunBlowRange)
	{
		if (gameMeleeFlag && rangeM > 0f)
		{
			return rangeM <= LimitM(gunBlowRange);
		}
		return false;
	}

	public static GunBlowRules.Kind Adjust(GunBlowRules.Kind decided, bool enabled, bool isDual, bool meleeEvidence, bool closeMeleeFlag)
	{
		if (!enabled || isDual || decided != GunBlowRules.Kind.PistolWhip)
		{
			return decided;
		}
		if (!(meleeEvidence || closeMeleeFlag))
		{
			return GunBlowRules.Kind.Gunshot;
		}
		return GunBlowRules.Kind.PistolWhip;
	}

	public static string Reason(bool meleeEvidence, bool closeMeleeFlag, float rangeM, bool shotEvidence)
	{
		return "range " + ((rangeM > 0f) ? (rangeM.ToString("0.0") + " m") : "unknown") + ", attacker shooting flag " + (shotEvidence ? "yes" : "no") + ", in melee/grapple " + (meleeEvidence ? "yes" : "no") + ", game melee tag within range " + (closeMeleeFlag ? "yes" : "no");
	}

	public static string DryCheck(bool enabled, float gunBlowRange)
	{
		GunBlowRules.Kind kind = GunBlowRules.Kind.PistolWhip;
		GunBlowRules.Kind kind2 = GunBlowRules.Kind.Gunshot;
		bool flag = Adjust(kind, enabled: true, isDual: false, meleeEvidence: false, closeMeleeFlag: false) == kind2;
		bool flag2 = Adjust(kind, enabled: true, isDual: false, meleeEvidence: true, closeMeleeFlag: false) == kind;
		bool flag3 = Adjust(kind, enabled: true, isDual: false, meleeEvidence: false, CloseMeleeFlag(gameMeleeFlag: true, 1.2f, gunBlowRange)) == kind;
		bool flag4 = Adjust(kind, enabled: true, isDual: false, meleeEvidence: false, CloseMeleeFlag(gameMeleeFlag: true, 12f, gunBlowRange)) == kind2;
		bool flag5 = Adjust(kind, enabled: true, isDual: false, meleeEvidence: false, CloseMeleeFlag(gameMeleeFlag: true, 0f, gunBlowRange)) == kind2;
		bool flag6 = Adjust(kind, enabled: true, isDual: true, meleeEvidence: false, closeMeleeFlag: false) == kind;
		bool flag7 = Adjust(kind2, enabled: true, isDual: false, meleeEvidence: false, closeMeleeFlag: false) == kind2 && Adjust(GunBlowRules.Kind.Ignore, enabled: true, isDual: false, meleeEvidence: false, closeMeleeFlag: false) == GunBlowRules.Kind.Ignore;
		bool flag8 = Adjust(kind, enabled: false, isDual: false, meleeEvidence: false, closeMeleeFlag: false) == kind;
		bool flag9 = LimitM(1.8f) == 2.05f && LimitM(3f) == 3f;
		bool flag10 = enabled && flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7 && flag8 && flag9;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(flag10 ? "PASS" : "FAIL").Append(" gunblow: GunBlowNeedsMelee=").Append(enabled)
			.Append(" limit ")
			.Append(LimitM(gunBlowRange).ToString("0.00"))
			.Append(" m");
		stringBuilder.Append(" | dry table: far rifle hit = bullet:").Append(flag).Append(" real whip in melee = whip:")
			.Append(flag2)
			.Append(" game melee tag at 1.2 m = whip:")
			.Append(flag3)
			.Append(" stale melee tag at 12 m = bullet:")
			.Append(flag4)
			.Append(" unknown attacker = bullet:")
			.Append(flag5)
			.Append(" dual-wield untouched:")
			.Append(flag6)
			.Append(" Gunshot / Ignore untouched:")
			.Append(flag7)
			.Append(" switch off = 0.9.9.72:")
			.Append(flag8)
			.Append(" limit rule:")
			.Append(flag9);
		return stringBuilder.ToString();
	}
}

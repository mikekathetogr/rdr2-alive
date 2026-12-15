using System;

namespace WoundsMod;

public static class KnifeFix
{
	public enum Pack
	{
		None,
		Neck,
		Chest,
		Back,
		LeftArm,
		RightArm,
		RightLeg
	}

	public static float FloorSeverity(KnifeFixRules r, float sev, float bleed)
	{
		if (!r.Enabled || r.MinBleedPerSec <= 0f || sev <= 0f || bleed <= 0f || bleed >= r.MinBleedPerSec)
		{
			return sev;
		}
		float val = sev * r.MinBleedPerSec / bleed;
		return Math.Min(Math.Max(sev, val), Math.Max(sev, r.MaxSeverity));
	}

	public static float FleshDepth(KnifeFixRules r, bool knife, bool depthKnown, float configured)
	{
		if (!r.Enabled || !knife || depthKnown)
		{
			return configured;
		}
		return Math.Max(configured, r.DepthWhenUnknown);
	}

	public static float TorsoHeightFromBone(int bone)
	{
		switch (bone)
		{
		case 14415:
		case 14416:
			return 0.85f;
		case 14414:
			return 0.72f;
		case 14413:
			return 0.55f;
		case 14412:
			return 0.42f;
		case 14410:
		case 14411:
			return 0.28f;
		case 56200:
			return 0.08f;
		default:
			return 0f;
		}
	}

	public static Pack PackFor(BodyPart part, bool fromBehind)
	{
		switch (part)
		{
		case BodyPart.Neck:
			return Pack.Neck;
		case BodyPart.Torso:
			if (!fromBehind)
			{
				return Pack.Chest;
			}
			return Pack.Back;
		case BodyPart.LUpperArm:
		case BodyPart.LForearm:
		case BodyPart.LHand:
			return Pack.LeftArm;
		case BodyPart.RUpperArm:
		case BodyPart.RForearm:
		case BodyPart.RHand:
			return Pack.RightArm;
		case BodyPart.RThigh:
		case BodyPart.RCalf:
		case BodyPart.RFoot:
			return Pack.RightLeg;
		default:
			return Pack.None;
		}
	}
}

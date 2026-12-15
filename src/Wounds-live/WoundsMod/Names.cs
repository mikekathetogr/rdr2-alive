namespace WoundsMod;

public static class Names
{
	public static string Part(BodyPart p)
	{
		return p switch
		{
			BodyPart.LUpperArm => "left upper arm", 
			BodyPart.RUpperArm => "right upper arm", 
			BodyPart.LForearm => "left forearm", 
			BodyPart.RForearm => "right forearm", 
			BodyPart.LHand => "left hand", 
			BodyPart.RHand => "right hand", 
			BodyPart.LThigh => "left thigh", 
			BodyPart.RThigh => "right thigh", 
			BodyPart.LCalf => "left calf", 
			BodyPart.RCalf => "right calf", 
			BodyPart.LFoot => "left foot", 
			BodyPart.RFoot => "right foot", 
			BodyPart.Torso => "torso", 
			BodyPart.Neck => "neck", 
			BodyPart.Head => "head", 
			_ => "body", 
		};
	}

	public static string Wound(WoundType t)
	{
		return t switch
		{
			WoundType.NeckArtery => "neck artery", 
			WoundType.FemoralArtery => "femoral artery", 
			WoundType.BrachialArtery => "brachial artery", 
			WoundType.Bruise => "bruise", 
			WoundType.Concussion => "concussion", 
			WoundType.Flesh => "flesh wound", 
			WoundType.Gut => "gut (intestines)", 
			WoundType.VenaCava => "vena cava", 
			_ => t.ToString().ToLowerInvariant(), 
		};
	}

	public static bool IsLeg(BodyPart p)
	{
		if (p != BodyPart.LThigh && p != BodyPart.LCalf && p != BodyPart.LFoot && p != BodyPart.RThigh && p != BodyPart.RCalf)
		{
			return p == BodyPart.RFoot;
		}
		return true;
	}

	public static bool IsArm(BodyPart p)
	{
		if (p != BodyPart.LUpperArm && p != BodyPart.LForearm && p != BodyPart.LHand && p != BodyPart.RUpperArm && p != BodyPart.RForearm)
		{
			return p == BodyPart.RHand;
		}
		return true;
	}

	public static bool IsLimb(BodyPart p)
	{
		if (!IsLeg(p))
		{
			return IsArm(p);
		}
		return true;
	}
}

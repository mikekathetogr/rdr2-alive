using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WoundsMod;

internal static class TorsoShotLog
{
	public static bool On = true;

	public const float DefaultTorsoHeightM = 0.55f;

	public const float HeartH = 0.68f;

	public const float HeartLat = -0.025f;

	public const float HeartDepth = 0.06f;

	public const float HeartAH = 0.05f;

	public const float HeartAL = 0.045f;

	public const float HeartAD = 0.0325f;

	public static string BoneName(int bone)
	{
		return bone switch
		{
			56200 => "Pelvis", 
			14410 => "Spine0", 
			14411 => "Spine1", 
			14412 => "Spine2", 
			14413 => "Spine3", 
			14414 => "Spine4", 
			14415 => "Spine5", 
			14416 => "Spine6", 
			14283 => "Neck0", 
			14284 => "Neck1", 
			14285 => "Neck2", 
			21030 => "Head", 
			30226 => "LClavicle", 
			54802 => "RClavicle", 
			0 => "none", 
			_ => "id " + bone.ToString(CultureInfo.InvariantCulture), 
		};
	}

	public static int Zone(BodyPart part)
	{
		switch (part)
		{
		case BodyPart.Head:
		case BodyPart.Neck:
			return 1;
		case BodyPart.LUpperArm:
		case BodyPart.LForearm:
		case BodyPart.LHand:
			return 2;
		case BodyPart.RUpperArm:
		case BodyPart.RForearm:
		case BodyPart.RHand:
			return 3;
		case BodyPart.LThigh:
		case BodyPart.LCalf:
		case BodyPart.LFoot:
			return 4;
		case BodyPart.RThigh:
		case BodyPart.RCalf:
		case BodyPart.RFoot:
			return 5;
		default:
			return 0;
		}
	}

	public static string Verdict(IList<WoundType> wounds)
	{
		if (wounds == null || wounds.Count == 0)
		{
			return "none";
		}
		for (int i = 0; i < wounds.Count; i++)
		{
			if (wounds[i] == WoundType.Heart)
			{
				return "heart destroyed (gunshot through the heart)";
			}
		}
		for (int j = 0; j < wounds.Count; j++)
		{
			if (wounds[j] == WoundType.Head)
			{
				return "brain destroyed (gunshot through the brain)";
			}
		}
		for (int k = 0; k < wounds.Count; k++)
		{
			if (wounds[k] == WoundType.Aorta)
			{
				return "aorta hit";
			}
		}
		for (int l = 0; l < wounds.Count; l++)
		{
			if (wounds[l] == WoundType.Spine)
			{
				return "spine hit";
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int m = 0; m < wounds.Count; m++)
		{
			if (m > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(wounds[m].ToString());
		}
		return stringBuilder.ToString();
	}

	public static string Organs(IList<WoundType> wounds)
	{
		if (wounds == null || wounds.Count == 0)
		{
			return "none";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < wounds.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(wounds[i].ToString());
		}
		return stringBuilder.ToString();
	}

	private static string F2(float x)
	{
		return x.ToString("0.00", CultureInfo.InvariantCulture);
	}

	public static string Line(string who, float h, float lat, float depth, int bone, BodyPart part, IList<WoundType> wounds, string method, float torsoHeight = 0f)
	{
		int num = Zone(part);
		float num2 = ((torsoHeight >= 0.2f) ? torsoHeight : 0.55f);
		bool flag = HeartContains(h, lat, depth, num2);
		return "[TORSO] " + (string.IsNullOrEmpty(who) ? "unknown" : who) + " entry h=" + F2(h) + " lat=" + F2(lat) + " depth=" + F2(depth) + " bone=" + bone.ToString(CultureInfo.InvariantCulture) + " (" + BoneName(bone) + ") zone=" + num.ToString(CultureInfo.InvariantCulture) + " (" + part.ToString() + ") organs=" + Organs(wounds) + " entryInHeart=" + (flag ? "yes" : "no") + " heartH=" + F2(0.68f) + " torsoH=" + F2(num2) + "m verdict=" + Verdict(wounds) + " method=" + (string.IsNullOrEmpty(method) ? "unknown" : method);
	}

	public static bool HeartContains(float hFrac, float lat, float dep, float torsoHeight)
	{
		float num = ((torsoHeight < 0.2f) ? 0.2f : torsoHeight);
		float num2 = (hFrac * num - 0.68f * num) / 0.05f;
		float num3 = (lat - -0.025f) / 0.045f;
		float num4 = (dep - 0.06f) / 0.0325f;
		return num2 * num2 + num3 * num3 + num4 * num4 <= 1f;
	}
}

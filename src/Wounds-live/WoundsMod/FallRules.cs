using System;
using System.Collections.Generic;

namespace WoundsMod;

internal static class FallRules
{
	public sealed class Watch
	{
		public float LastZ = float.NaN;

		public float LastX;

		public float LastY;

		public int LastMs;

		public float PeakDown;

		public float PeakHoriz;

		public float StartZ = float.NaN;

		public bool Air;

		public float PhantomSpeed;

		public float PhantomDrop;

		public float FootZ;

		public float PelvisZ;

		public float HeadZ;

		public float HandZ;

		public float ShoulderZ;

		public float Feed(float x, float y, float z, int ms, FallTuning t)
		{
			float num = -1f;
			if (float.IsNaN(LastZ) || ms <= LastMs)
			{
				LastZ = z;
				LastX = x;
				LastY = y;
				LastMs = ms;
				return -1f;
			}
			float num2 = (float)(ms - LastMs) / 1000f;
			if (num2 > 0.5f)
			{
				Reset(x, y, z, ms);
				return -1f;
			}
			float num3 = (z - LastZ) / num2;
			float num4 = (float)Math.Sqrt((x - LastX) * (x - LastX) + (y - LastY) * (y - LastY)) / num2;
			if (Math.Abs(num3) > t.TeleportSpeed || num4 > t.TeleportSpeed * 2f)
			{
				Reset(x, y, z, ms);
				return -1f;
			}
			if (num3 < -2.5f)
			{
				if (!Air)
				{
					Air = true;
					StartZ = LastZ;
					PeakDown = 0f;
					PeakHoriz = 0f;
				}
				if (0f - num3 > PeakDown)
				{
					PeakDown = 0f - num3;
				}
				if (num4 > PeakHoriz)
				{
					PeakHoriz = num4;
				}
			}
			else if (Air && num3 > -1f)
			{
				Air = false;
				if (PeakDown >= 2.5f && StartZ - z >= 0.8f)
				{
					num = ContactSpeed(PeakDown, PeakHoriz, t);
				}
				if (num > 0f && !WhipFixRule09976.FallPlausible(WhipFixRule09976.PhysicsCheck, PeakDown, StartZ - z, WhipFixRule09976.MinDropShare))
				{
					PhantomSpeed = num;
					PhantomDrop = StartZ - z;
					num = -1f;
				}
				PeakDown = 0f;
				PeakHoriz = 0f;
			}
			LastZ = z;
			LastX = x;
			LastY = y;
			LastMs = ms;
			return num;
		}

		public void SetBones(float foot, float pelvis, float head, float hand, float shoulder)
		{
			FootZ = foot;
			PelvisZ = pelvis;
			HeadZ = head;
			HandZ = hand;
			ShoulderZ = shoulder;
		}

		public FallZone FirstContact()
		{
			return Zone(FootZ, PelvisZ, HeadZ, HandZ, ShoulderZ);
		}

		public void Reset(float x, float y, float z, int ms)
		{
			LastZ = z;
			LastX = x;
			LastY = y;
			LastMs = ms;
			Air = false;
			PeakDown = 0f;
			PeakHoriz = 0f;
			StartZ = float.NaN;
		}
	}

	public const float G = 9.81f;

	public static float ContactSpeed(float downSpeed, float horizSpeed, FallTuning t)
	{
		float num = Math.Max(0f, downSpeed);
		float num2 = Math.Max(0f, horizSpeed) * t.HorizWeight;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	public static float HeightFor(float v)
	{
		return v * v / 19.62f;
	}

	public static float Index(float v, FallTuning t)
	{
		if (v <= t.MinSpeed)
		{
			return 0f;
		}
		float num = t.RefSpeed * t.RefSpeed - t.MinSpeed * t.MinSpeed;
		if (num <= 0f)
		{
			return 0f;
		}
		return Math.Min(2.5f, (v * v - t.MinSpeed * t.MinSpeed) / num);
	}

	public static FallZone Zone(float footZ, float pelvisZ, float headZ, float handZ, float shoulderZ)
	{
		float num = Math.Min(Math.Min(footZ, pelvisZ), Math.Min(Math.Min(headZ, handZ), shoulderZ));
		if (footZ <= num + 0.05f && pelvisZ - footZ > 0.45f)
		{
			return FallZone.Feet;
		}
		if (headZ <= num + 0.05f)
		{
			return FallZone.Head;
		}
		if (handZ <= num + 0.05f && handZ < pelvisZ - 0.15f)
		{
			return FallZone.Arm;
		}
		if (shoulderZ <= num + 0.05f && shoulderZ < pelvisZ - 0.1f)
		{
			return FallZone.Side;
		}
		return FallZone.Back;
	}

	public static float FractureChance(float idx, FallZone z, FallTuning t)
	{
		if (idx <= 0f)
		{
			return 0f;
		}
		return Math.Min(t.FractureMax, (t.FractureBase + t.FractureK * idx) * z switch
		{
			FallZone.Feet => 1f, 
			FallZone.Arm => 0.9f, 
			FallZone.Side => 0.7f, 
			FallZone.Back => 0.55f, 
			_ => 0f, 
		});
	}

	public static float ConcussionChance(float idx, FallZone z, FallTuning t)
	{
		if (idx <= 0f)
		{
			return 0f;
		}
		switch (z)
		{
		case FallZone.Head:
			return Math.Min(0.98f, t.ConcussBase + t.ConcussK * idx);
		case FallZone.Back:
		case FallZone.Side:
			return Math.Min(0.6f, 0.2f * idx);
		default:
			return 0f;
		}
	}

	public static float SpineChance(float idx, FallZone z, FallTuning t)
	{
		if (idx < t.SpineMinIndex)
		{
			return 0f;
		}
		if (z != FallZone.Back && z != FallZone.Head && z != 0)
		{
			return 0f;
		}
		float num = ((z == FallZone.Feet) ? 0.4f : 1f);
		return Math.Min(t.SpineMax, t.SpineK * (idx - t.SpineMinIndex + 0.4f) * num);
	}

	public static List<FallInjury> Evaluate(float v, FallZone z, bool left, FallTuning t, Func<double> roll)
	{
		List<FallInjury> list = new List<FallInjury>();
		if (!t.Enabled)
		{
			return list;
		}
		float num = Index(v, t);
		if (num <= 0f)
		{
			return list;
		}
		BodyPart bodyPart = (left ? BodyPart.LFoot : BodyPart.RFoot);
		BodyPart p = (left ? BodyPart.LCalf : BodyPart.RCalf);
		BodyPart p2 = (left ? BodyPart.LThigh : BodyPart.RThigh);
		BodyPart bodyPart2 = (left ? BodyPart.LForearm : BodyPart.RForearm);
		BodyPart bodyPart3 = (left ? BodyPart.LUpperArm : BodyPart.RUpperArm);
		string text = (left ? "left" : "right");
		BodyPart bodyPart4 = z switch
		{
			FallZone.Feet => bodyPart, 
			FallZone.Head => BodyPart.Head, 
			FallZone.Arm => bodyPart2, 
			FallZone.Side => bodyPart3, 
			_ => BodyPart.Torso, 
		};
		list.Add(new FallInjury
		{
			Type = WoundType.Bruise,
			Part = bodyPart4,
			Severity = 1f + num,
			Label = "bruised " + PartWord(bodyPart4)
		});
		if (roll() < (double)FractureChance(num, z, t))
		{
			switch (z)
			{
			case FallZone.Feet:
				if (num < 0.5f)
				{
					list.Add(Frac(bodyPart, "foot", "broken " + text + " ankle"));
				}
				else if (num < 1.2f)
				{
					list.Add(Frac(p, "tibia", "broken " + text + " shin"));
				}
				else if (roll() < 0.5)
				{
					list.Add(Frac(BodyPart.Torso, "pelvis", "broken pelvis", shattered: true));
				}
				else
				{
					list.Add(Frac(p2, "femur", "broken " + text + " thigh"));
				}
				if (num >= 0.8f && roll() < 0.5)
				{
					BodyPart p3 = (left ? BodyPart.RCalf : BodyPart.LCalf);
					list.Add(Frac(p3, "tibia", "broken " + (left ? "right" : "left") + " shin"));
				}
				break;
			case FallZone.Arm:
				list.Add(Frac(bodyPart2, (num < 0.6f) ? "wrist" : "radius", "broken " + text + ((num < 0.6f) ? " wrist" : " forearm")));
				break;
			case FallZone.Side:
				list.Add(Frac(bodyPart3, (num < 0.8f) ? "collarbone" : "humerus", "broken " + text + ((num < 0.8f) ? " collarbone" : " upper arm")));
				break;
			case FallZone.Back:
				list.Add(Frac(BodyPart.Torso, (num < 0.9f) ? "ribs" : "pelvis", (num < 0.9f) ? "broken ribs" : "broken pelvis", num >= 0.9f));
				break;
			}
		}
		if (roll() < (double)ConcussionChance(num, z, t))
		{
			list.Add(new FallInjury
			{
				Type = WoundType.Concussion,
				Part = BodyPart.Head,
				Severity = 1f + num,
				Label = "concussion"
			});
		}
		if (z == FallZone.Head && num >= 0.3f)
		{
			list.Add(new FallInjury
			{
				Type = WoundType.Flesh,
				Part = BodyPart.Head,
				Severity = Math.Min(3f, 0.6f + num),
				Label = "split scalp"
			});
		}
		if (roll() < (double)SpineChance(num, z, t))
		{
			list.Add(new FallInjury
			{
				Type = WoundType.Spine,
				Part = ((z == FallZone.Head) ? BodyPart.Neck : BodyPart.Torso),
				Severity = 1f,
				Label = ((z == FallZone.Head) ? "broken neck" : "broken back")
			});
		}
		return list;
	}

	private static FallInjury Frac(BodyPart p, string bone, string label, bool shattered = false)
	{
		return new FallInjury
		{
			Type = WoundType.Fracture,
			Part = p,
			Bone = bone,
			Label = label,
			Severity = (shattered ? 2f : 1f)
		};
	}

	public static string PartWord(BodyPart p)
	{
		return p switch
		{
			BodyPart.Head => "head", 
			BodyPart.Neck => "neck", 
			BodyPart.Torso => "back", 
			BodyPart.LFoot => "left ankle", 
			BodyPart.RFoot => "right ankle", 
			BodyPart.LForearm => "left wrist", 
			BodyPart.RForearm => "right wrist", 
			BodyPart.LUpperArm => "left shoulder", 
			BodyPart.RUpperArm => "right shoulder", 
			_ => p.ToString(), 
		};
	}
}

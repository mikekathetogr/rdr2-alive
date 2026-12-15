using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WoundsMod;

public static class Anatomy
{
	private struct Seg
	{
		public BodyPart Part;

		public Vec3 A;

		public Vec3 B;

		public float R;

		public Seg(BodyPart p, Vec3 a, Vec3 b, float r)
		{
			Part = p;
			A = a;
			B = b;
			R = r;
		}
	}

	public sealed class Frame
	{
		public Vec3 Origin;

		public Vec3 Up;

		public Vec3 Right;

		public Vec3 Fwd;

		public float Height;

		public Vec3[] Chain;

		public float[] ChainH;

		public Vec3 Local(Vec3 p)
		{
			float num = float.MaxValue;
			float num2 = 0f;
			Vec3 vec = Origin;
			float num3 = 0f;
			for (int i = 0; i + 1 < Chain.Length; i++)
			{
				Vec3 vec2 = Chain[i];
				Vec3 vec3 = Chain[i + 1];
				float length = (vec3 - vec2).Length;
				Vec3 vec4 = Closest(p, vec2, vec3);
				float length2 = (p - vec4).Length;
				if (length2 < num)
				{
					num = length2;
					vec = vec4;
					num2 = (num3 + (vec4 - vec2).Length) / Math.Max(0.01f, Height);
				}
				num3 += length;
			}
			float num4 = Vec3.Dot(p - Chain[0], Up);
			if (num4 < 0f && num2 <= 0.001f)
			{
				num2 = num4 / Math.Max(0.01f, Height);
			}
			Vec3 a = p - vec;
			return new Vec3(num2, Vec3.Dot(a, Right), Vec3.Dot(a, Fwd));
		}
	}

	internal struct Org
	{
		public WoundType T;

		public string Key;

		public int Kind;

		public float H0;

		public float L0;

		public float D0;

		public float H1;

		public float L1;

		public float D1;

		public int R;

		public Org(WoundType t, string key, int kind, float h0, float l0, float d0, float h1, float l1, float d1, int r = 0)
		{
			T = t;
			Key = key;
			Kind = kind;
			H0 = h0;
			L0 = l0;
			D0 = d0;
			H1 = h1;
			L1 = l1;
			D1 = d1;
			R = r;
		}
	}

	internal const float HeartH = 0.68f;

	internal const float HeartLat = -0.025f;

	internal const float HeartDepth = 0.06f;

	internal const float HeartAH = 0.05f;

	internal const float HeartAL = 0.045f;

	internal const float HeartAD = 0.0325f;

	internal const float HeartRadius = 0.05f;

	internal const int RAorta = 1;

	internal const int RIvc = 2;

	internal const int RSvc = 3;

	internal const int RFemoral = 4;

	internal static readonly Org[] Orgs = new Org[15]
	{
		new Org(WoundType.Heart, "heart", 0, 0.68f, -0.025f, 0.06f, 0.05f, 0.045f, 0.0325f),
		new Org(WoundType.Aorta, "aorta", 1, 0.76f, 0.003f, 0.065f, 0.84f, 0.003f, 0.065f, 1),
		new Org(WoundType.Aorta, "aorta", 1, 0.84f, 0.003f, 0.065f, 0.84f, -0.024f, 0.03f, 1),
		new Org(WoundType.Aorta, "aorta", 1, 0.84f, -0.024f, 0.03f, 0.52f, -0.03f, 0.015f, 1),
		new Org(WoundType.Aorta, "aorta", 1, 0.52f, -0.03f, 0.015f, 0.15f, -0.012f, 0.035f, 1),
		new Org(WoundType.VenaCava, "vena_cava", 1, 0.15f, 0.025f, 0.035f, 0.62f, 0.025f, 0.04f, 2),
		new Org(WoundType.VenaCava, "vena_cava", 1, 0.72f, 0.03f, 0.065f, 0.88f, 0.03f, 0.065f, 3),
		new Org(WoundType.Liver, "liver", 0, 0.48f, 0.045f, 0.04f, 0.075f, 0.115f, 0.065f),
		new Org(WoundType.Spleen, "spleen", 0, 0.5f, -0.1f, -0.02f, 0.055f, 0.035f, 0.025f),
		new Org(WoundType.Kidney, "kidney_r", 0, 0.33f, 0.055f, -0.025f, 0.0575f, 0.03f, 0.02f),
		new Org(WoundType.Kidney, "kidney_l", 0, 0.36f, -0.055f, -0.025f, 0.0575f, 0.03f, 0.02f),
		new Org(WoundType.Stomach, "stomach", 0, 0.455f, -0.06f, 0.07f, 0.06f, 0.06f, 0.045f),
		new Org(WoundType.Bladder, "bladder", 0, 0.02f, 0f, 0.07f, 0.04f, 0.04f, 0.04f),
		new Org(WoundType.FemoralArtery, "femoral_r", 1, 0.06f, 0.075f, 0.05f, -0.14f, 0.09f, 0.075f, 4),
		new Org(WoundType.FemoralArtery, "femoral_l", 1, 0.06f, -0.075f, 0.05f, -0.14f, -0.09f, 0.075f, 4)
	};

	internal const float LungDepthC = 0.03f;

	internal const float LungDepthA = 0.07f;

	internal const float LungLatA = 0.15f;

	public static List<HitResult> ClassifyShot(HitInput hit, AnatomyTuning tun)
	{
		List<HitResult> list = new List<HitResult>();
		CaliberProfile profile = hit.Profile;
		AnatomyTuning anatomyTuning = tun;
		if (profile != null && profile.BoneMult != 1f)
		{
			anatomyTuning = tun.Clone();
			anatomyTuning.FemurRadius *= profile.BoneMult;
			anatomyTuning.HumerusRadius *= profile.BoneMult;
			anatomyTuning.ShinRadius *= profile.BoneMult;
			anatomyTuning.ForearmBoneRadius *= profile.BoneMult;
			anatomyTuning.HandFootBoneRadius *= profile.BoneMult;
			anatomyTuning.SpineRadius *= Math.Max(1f, profile.BoneMult * 0.75f);
		}
		if (profile == null || profile.Pellets <= 1 || hit.Melee || hit.Impact.IsZero || hit.Shooter.IsZero)
		{
			HitResult hitResult = Classify(hit, anatomyTuning);
			if (profile != null)
			{
				hitResult.Caliber = profile.Name;
			}
			list.Add(hitResult);
			return list;
		}
		float length = (hit.Impact - hit.Shooter).Length;
		int num = ((length <= profile.CloseRange || profile.CloseRange <= 0f) ? profile.Pellets : Math.Max(1, (int)Math.Round((float)profile.Pellets * profile.CloseRange / length)));
		float num2 = Math.Min(profile.MaxSpread, profile.SpreadPerM * length);
		Vec3 normalized = (hit.Impact - hit.Shooter).Normalized;
		Vec3 vec = Vec3.Cross(normalized, new Vec3(0f, 0f, 1f)).Normalized;
		if (vec.IsZero)
		{
			vec = new Vec3(1f, 0f, 0f);
		}
		Vec3 normalized2 = Vec3.Cross(vec, normalized).Normalized;
		for (int i = 0; i < num; i++)
		{
			Vec3 vec2 = default(Vec3);
			if (i > 0)
			{
				double num3 = Math.PI * 2.0 * (double)(i - 1) / (double)Math.Max(1, num - 1);
				vec2 = vec * (float)(Math.Cos(num3) * (double)num2) + normalized2 * (float)(Math.Sin(num3) * (double)num2);
			}
			HitResult hitResult2 = Classify(new HitInput
			{
				Bones = hit.Bones,
				Impact = hit.Impact + vec2,
				Shooter = hit.Shooter + vec2,
				DamageBone = ((i == 0) ? hit.DamageBone : 0),
				Melee = false,
				Profile = profile
			}, anatomyTuning);
			if (i <= 0 || !hitResult2.Method.StartsWith("bone"))
			{
				hitResult2.Caliber = profile.Name + " pellet " + (i + 1) + "/" + num;
				list.Add(hitResult2);
			}
		}
		return list;
	}

	public static HitResult Classify(HitInput hit, AnatomyTuning tun)
	{
		HitResult hitResult = new HitResult();
		Dictionary<int, Vec3> bones = hit.Bones;
		BodyPart value = BodyPart.None;
		if (hit.DamageBone != 0)
		{
			BoneTable.Map.TryGetValue(hit.DamageBone, out value);
		}
		Vec3 impact = hit.Impact;
		string why = null;
		if ((!impact.IsZero || hit.Melee || !TryEstimateImpact(hit, out impact, out why)) && (!Has(bones, 56200) || !Has(bones, 14283) || impact.IsZero))
		{
			return Fallback(hit, value, hitResult, impact.IsZero ? "bone(no impact)" : "bone(no skeleton)");
		}
		if (!Has(bones, 56200) || !Has(bones, 14283))
		{
			return Fallback(hit, value, hitResult, "bone(no skeleton)");
		}
		List<Seg> list = BuildSegments(bones);
		int num = -1;
		float num2 = float.MaxValue;
		float num3 = float.MaxValue;
		Vec3 normalized = (bones[14283] - bones[56200]).Normalized;
		float num4 = Vec3.Dot(impact - bones[14283], normalized);
		float num5 = 0f - Vec3.Dot(impact - bones[56200], normalized);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Part != BodyPart.Torso || (!(num4 > 0f) && !(num5 > 0.06f)))
			{
				float num6 = DistToSeg(impact, list[i].A, list[i].B) - list[i].R;
				if (num6 < num2)
				{
					num2 = num6;
					num = i;
				}
				if (list[i].Part == value && num6 < num3)
				{
					num3 = num6;
				}
			}
		}
		if (num < 0 || num2 > tun.MaxImpactDistance)
		{
			return Fallback(hit, value, hitResult, "bone(stale impact " + num2.ToString("0.00") + "m)");
		}
		BodyPart bodyPart = list[num].Part;
		BodyPart bodyPart2 = bodyPart;
		if (value != 0 && num3 - num2 < 0.06f)
		{
			bodyPart = value;
		}
		bool flag = ((hit.RangeM > 0f) ? hit.RangeM : ((!hit.Shooter.IsZero && !impact.IsZero) ? (impact - hit.Shooter).Length : float.MaxValue)) <= 2.05f;
		bool flag2 = value == BodyPart.Head || value == BodyPart.Neck;
		if (value != 0 && value != bodyPart && (flag2 || flag))
		{
			hitResult.GeometryPart = bodyPart2;
			hitResult.BoneTrusted = true;
			bodyPart = value;
			if (flag2 && Has(bones, hit.DamageBone))
			{
				impact = bones[hit.DamageBone];
			}
		}
		hitResult.Part = bodyPart;
		string method = ((why != null) ? ("geometry(" + why + ")") : "geometry");
		if (hitResult.BoneTrusted)
		{
			method = "bone(trusted, geometry was " + Names.Part(bodyPart2) + ")";
		}
		hitResult.Method = method;
		Seg seg = list[num];
		foreach (Seg item in list)
		{
			if (item.Part == bodyPart)
			{
				seg = item;
				break;
			}
		}
		Vec3 vec = Closest(impact, seg.A, seg.B);
		Vec3 dir = ((hit.Shooter.IsZero || !((impact - hit.Shooter).Length > 0.3f) || hit.Melee) ? (vec - impact).Normalized : (impact - hit.Shooter).Normalized);
		if (dir.IsZero)
		{
			dir = (vec - impact).Normalized;
		}
		float num7 = (hit.Melee ? tun.MeleePenetration : tun.BulletPenetration);
		if (hit.Profile != null && (!hit.Melee || hit.Profile.Class == Caliber.Knife))
		{
			num7 = hit.Profile.Penetration;
		}
		if (hit.Profile != null && hit.Profile.Pellets > 1 && !hit.Shooter.IsZero && (impact - hit.Shooter).Length <= 3f)
		{
			num7 *= 2f;
		}
		if (!hit.Melee && !hit.Shooter.IsZero && !impact.IsZero)
		{
			float length = (impact - hit.Shooter).Length;
			if (length <= 3f)
			{
				num7 *= 1.6f;
			}
			else if (length <= 8f)
			{
				num7 *= 1.2f;
			}
			else if (length >= 30f)
			{
				num7 *= 0.55f;
			}
		}
		if (hit.Estimated && bodyPart == BodyPart.Torso)
		{
			num7 = Math.Min(num7, tun.EstimatedPenetration);
		}
		Frame frame = TorsoFrame(bones);
		Vec3 vec2 = frame.Local(impact);
		hitResult.H = vec2.X;
		hitResult.Lat = vec2.Y;
		hitResult.Depth = vec2.Z;
		switch (bodyPart)
		{
		case BodyPart.Head:
			Add(hitResult, WoundType.Head);
			break;
		case BodyPart.Neck:
			NeckPath(impact, dir, num7, seg, frame, tun, hitResult);
			break;
		case BodyPart.Torso:
			TorsoPath(impact, dir, num7, frame, tun, hitResult);
			break;
		default:
			LimbPath(impact, dir, num7, seg, frame, tun, hitResult);
			break;
		}
		if (bodyPart == BodyPart.Torso && !hit.Melee)
		{
			EnsureTorsoPenetration(hit, hitResult, hitResult.H);
		}
		if (hitResult.Wounds.Count == 0 || (hitResult.Wounds.Count == 1 && hitResult.Wounds[0] == WoundType.Fracture))
		{
			if (bodyPart == BodyPart.Torso && !hit.Melee)
			{
				EnsureTorsoPenetration(hit, hitResult, hitResult.H);
			}
			if (hitResult.Wounds.Count == 0 || (hitResult.Wounds.Count == 1 && hitResult.Wounds[0] == WoundType.Fracture))
			{
				Add(hitResult, WoundType.Flesh);
			}
		}
		if (hit.Estimated)
		{
			hitResult.Wounds.Remove(WoundType.Heart);
			hitResult.Wounds.Remove(WoundType.Aorta);
			hitResult.Wounds.Remove(WoundType.Spine);
			if (hitResult.Wounds.Count == 0)
			{
				Add(hitResult, WoundType.Flesh);
			}
		}
		DescribeTrack(hit, hitResult, impact, dir, num7, frame);
		try
		{
			hitResult.PathRec = BuildPathRec(bones, list, impact, dir, num7, hitResult);
		}
		catch
		{
		}
		return hitResult;
	}

	private static void TorsoPath(Vec3 p0, Vec3 dir, float pen, Frame f, AnatomyTuning t, HitResult res)
	{
		bool flag = false;
		Vec3 vec = f.Local(p0);
		float value = vec.Y / t.Scale;
		float num = vec.Z / t.Scale;
		if (vec.X >= 0.48f && vec.X <= 0.92f && Math.Abs(value) < 0.04f && num > 0.05f)
		{
			flag = true;
			Add(res, WoundType.Fracture);
			if (!res.Track.Contains("sternum"))
			{
				res.Track.Add("sternum");
			}
		}
		Vec3 p = p0;
		Vec3 d = dir;
		bool flag2 = false;
		float budget = pen;
		if (flag)
		{
			Bend(ref d, ref budget, p0, f, 0f, "sternum", res);
			flag2 = true;
		}
		for (float num2 = 0f; num2 <= budget; num2 += 0.006f)
		{
			if (num2 > 0f)
			{
				p += d * 0.006f;
			}
			Vec3 vec2 = f.Local(p);
			float x = vec2.X;
			float num3 = vec2.Y / t.Scale;
			float num4 = vec2.Z / t.Scale;
			if (num2 > 0.05f && Math.Abs(num3) > 0.24f)
			{
				break;
			}
			if (x < -0.15f || x > 1.1f)
			{
				continue;
			}
			if (num2 < 0.03f && x > 0.62f && Math.Abs(num3) > 0.07f && num4 < -0.04f)
			{
				Add(res, WoundType.Fracture);
				if (!flag2)
				{
					Bend(ref d, ref budget, p0, f, num2, "rib", res);
					flag2 = true;
				}
			}
			if (Math.Abs(num3) < t.SpineRadius && num4 > -0.03f && num4 < 0.03f && x > 0f)
			{
				Add(res, WoundType.Spine);
				if (!flag2)
				{
					Bend(ref d, ref budget, p0, f, num2, "spine", res);
					flag2 = true;
				}
			}
			else
			{
				Organ09(x, num3, num4, flag, f, t, res);
			}
		}
	}

	private static void Bend(ref Vec3 d, ref float budget, Vec3 p0, Frame f, float at, string bone, HitResult res)
	{
		int num = (int)(Math.Abs(p0.X * 1000f) + Math.Abs(p0.Y * 7000f) + Math.Abs(p0.Z * 13000f)) & 0x7FFFFFFF;
		float num2 = (6f + (float)(num % 13)) * (float)Math.PI / 180f;
		Vec3 v = ((num / 13 % 2 == 0) ? f.Up : f.Right);
		if (num / 26 % 2 == 1)
		{
			v *= -1f;
		}
		Vec3 vec = Ortho(v, d);
		if (!vec.IsZero)
		{
			Vec3 normalized = (d + vec * (float)Math.Tan(num2)).Normalized;
			if (!normalized.IsZero)
			{
				d = normalized;
				budget = at + (budget - at) * 0.75f;
				res.BendDist = at;
				res.Dir2 = normalized;
				res.BendBone = bone + " " + (int)Math.Round((double)(num2 * 180f) / Math.PI) + "deg";
			}
		}
	}

	internal static Vec3 TrackPoint(Vec3 impact, Vec3 dir, float num, HitResult res)
	{
		if (res == null || res.BendDist < 0f || res.Dir2.IsZero || num <= res.BendDist)
		{
			return impact + dir * num;
		}
		return impact + dir * res.BendDist + res.Dir2 * (num - res.BendDist);
	}

	internal static bool Ell(float hm, float lat, float dep, float ch, float cl, float cd, float ah, float al, float ad, float Hm)
	{
		float num = (hm - ch * Hm) / ah;
		float num2 = (lat - cl) / al;
		float num3 = (dep - cd) / ad;
		return num * num + num2 * num2 + num3 * num3 <= 1f;
	}

	internal static bool Tube(float hm, float lat, float dep, float h0, float h1, float l0, float d0, float l1, float d1, float r, float Hm)
	{
		float num = h0 * Hm;
		float num2 = h1 * Hm - num;
		float num3 = l1 - l0;
		float num4 = d1 - d0;
		float num5 = hm - num;
		float num6 = lat - l0;
		float num7 = dep - d0;
		float num8 = num2 * num2 + num3 * num3 + num4 * num4;
		float num9 = ((num8 > 1E-08f) ? Math.Max(0f, Math.Min(1f, (num5 * num2 + num6 * num3 + num7 * num4) / num8)) : 0f);
		float num10 = num5 - num9 * num2;
		float num11 = num6 - num9 * num3;
		float num12 = num7 - num9 * num4;
		return num10 * num10 + num11 * num11 + num12 * num12 <= r * r;
	}

	internal static float TubeR(int code, AnatomyTuning t)
	{
		return code switch
		{
			1 => t.AortaRadius, 
			2 => t.VenaCavaRadius, 
			3 => t.SvcRadius, 
			4 => t.FemoralArteryRadius, 
			_ => 0.01f, 
		};
	}

	internal static bool OrgHit(Org o, float hm, float lat, float dep, float Hm, AnatomyTuning t)
	{
		if (o.Kind == 0)
		{
			return Ell(hm, lat, dep, o.H0, o.L0, o.D0, o.H1, o.L1, o.D1, Hm);
		}
		return Tube(hm, lat, dep, o.H0, o.H1, o.L0, o.D0, o.L1, o.D1, TubeR(o.R, t), Hm);
	}

	internal static bool LungAt(float x, float lat, float dep)
	{
		if (x > 1f || Math.Abs(lat) < 0.02f)
		{
			return false;
		}
		float num = ((lat >= 0f) ? 0.62f : 0.58f);
		float num2 = Math.Max(0f, Math.Min(1f, (dep - -0.04f) / 0.14f));
		float num3 = 0.5f + (num - 0.5f) * num2;
		if (x < num3)
		{
			return false;
		}
		float num4 = 0.15f * ((x > 0.88f) ? Math.Max(0.4f, 1f - (x - 0.88f) / 0.12f * 0.6f) : 1f);
		float num5 = lat / num4;
		float num6 = (dep - 0.03f) / 0.07f;
		return num5 * num5 + num6 * num6 <= 1f;
	}

	internal static bool GutAt(float x, float lat, float dep)
	{
		if (x <= -0.05f || x > 0.42f)
		{
			return false;
		}
		float num = lat / 0.14f;
		float num2 = (dep - 0.07f) / 0.095f;
		return num * num + num2 * num2 <= 1f;
	}

	private static void Organ09(float x, float lat, float dep, bool sternum, Frame f, AnatomyTuning t, HitResult res)
	{
		float num = Math.Max(0.2f, f.Height) / Math.Max(0.1f, t.Scale);
		float hm = x * num;
		for (int i = 0; i < Orgs.Length; i++)
		{
			Org o = Orgs[i];
			if (o.T == WoundType.Spleen)
			{
				break;
			}
			if (OrgHit(o, hm, lat, dep, num, t))
			{
				Add(res, o.T);
				return;
			}
		}
		if (LungAt(x, lat, dep))
		{
			Add(res, WoundType.Lung);
			if (!res.OrganLat.ContainsKey(WoundType.Lung))
			{
				res.OrganLat[WoundType.Lung] = lat;
			}
			return;
		}
		bool flag = false;
		for (int j = 0; j < Orgs.Length; j++)
		{
			Org o2 = Orgs[j];
			if (o2.T == WoundType.Spleen)
			{
				flag = true;
			}
			if (flag && o2.T != WoundType.FemoralArtery && !(o2.T == WoundType.Stomach && sternum) && OrgHit(o2, hm, lat, dep, num, t))
			{
				Add(res, o2.T);
				if (o2.T == WoundType.Kidney && !res.OrganLat.ContainsKey(WoundType.Kidney))
				{
					res.OrganLat[WoundType.Kidney] = lat;
				}
				return;
			}
		}
		if (GutAt(x, lat, dep))
		{
			Add(res, WoundType.Gut);
			return;
		}
		for (int k = 0; k < Orgs.Length; k++)
		{
			if (Orgs[k].T == WoundType.FemoralArtery && OrgHit(Orgs[k], hm, lat, dep, num, t))
			{
				Add(res, WoundType.FemoralArtery);
				break;
			}
		}
	}

	private static string F3(float v)
	{
		return v.ToString("0.0000", CultureInfo.InvariantCulture);
	}

	private static string Anchor(Dictionary<int, Vec3> bones, Vec3 p)
	{
		int key = 0;
		float num = float.MaxValue;
		foreach (KeyValuePair<int, Vec3> bone in bones)
		{
			float length = (bone.Value - p).Length;
			if (length < num)
			{
				num = length;
				key = bone.Key;
			}
		}
		Vec3 vec = p - bones[key];
		return key.ToString(CultureInfo.InvariantCulture) + ":" + F3(vec.X) + "," + F3(vec.Y) + "," + F3(vec.Z);
	}

	private static string BuildPathRec(Dictionary<int, Vec3> bones, List<Seg> segs, Vec3 impact, Vec3 dir, float pen, HitResult res)
	{
		float num = 0f;
		float num2 = -1f;
		bool flag = false;
		float num3 = Math.Max(pen, 0.05f) + 0.6f;
		for (float num4 = 0f; num4 <= num3; num4 += 0.005f)
		{
			Vec3 p = TrackPoint(impact, dir, num4, res);
			bool flag2 = false;
			for (int i = 0; i < segs.Count; i++)
			{
				if (DistToSeg(p, segs[i].A, segs[i].B) < segs[i].R)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				flag = true;
				num = num4;
			}
			else if (flag && num4 > 0.03f)
			{
				num2 = num4;
				break;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("E@").Append(Anchor(bones, impact));
		bool flag3 = res.Lodged || num2 < 0f;
		float num5 = ((!flag3) ? num2 : Math.Max(0.01f, Math.Min(pen, flag ? num : pen)));
		if (res.BendDist >= 0.01f && res.BendDist < num5 && !res.Dir2.IsZero)
		{
			stringBuilder.Append(";B@").Append(Anchor(bones, TrackPoint(impact, dir, res.BendDist, res)));
		}
		stringBuilder.Append(flag3 ? ";S@" : ";X@").Append(Anchor(bones, TrackPoint(impact, dir, num5, res)));
		return stringBuilder.ToString();
	}

	private static Vec3 ChainPoint(Frame f, float h)
	{
		float num = h * f.Height;
		Vec3[] chain = f.Chain;
		if (chain.Length < 2)
		{
			return f.Origin + f.Up * num;
		}
		if (num <= 0f)
		{
			return chain[0] + (chain[1] - chain[0]).Normalized * num;
		}
		float num2 = 0f;
		for (int i = 0; i + 1 < chain.Length; i++)
		{
			float length = (chain[i + 1] - chain[i]).Length;
			if (num2 + length >= num || i + 2 == chain.Length)
			{
				float num3 = ((length > 1E-05f) ? ((num - num2) / length) : 0f);
				return chain[i] + (chain[i + 1] - chain[i]) * num3;
			}
			num2 += length;
		}
		return chain[chain.Length - 1];
	}

	private static Vec3 TorsoWorld(Frame f, float h, float lat, float dep, float scale)
	{
		return ChainPoint(f, h) + f.Right * (lat * scale) + f.Fwd * (dep * scale);
	}

	private static void Ball(StringBuilder sb, string key, float r, Vec3 c)
	{
		sb.Append(key).Append(' ').Append(F3(r))
			.Append(' ')
			.Append(F3(c.X))
			.Append(' ')
			.Append(F3(c.Y))
			.Append(' ')
			.Append(F3(c.Z))
			.Append('\n');
	}

	private static void TubeBalls(StringBuilder sb, string key, Vec3 a, Vec3 b, float r)
	{
		float length = (b - a).Length;
		int num = Math.Max(1, (int)(length / 0.02f));
		float r2 = Math.Max(r, 0.009f);
		for (int i = 0; i <= num; i++)
		{
			Ball(sb, key, r2, a + (b - a) * ((float)i / (float)num));
		}
	}

	public static string OrganShapes(Dictionary<int, Vec3> bones, AnatomyTuning t)
	{
		if (!Has(bones, 56200) || !Has(bones, 14283))
		{
			return "";
		}
		Frame frame = TorsoFrame(bones);
		float num = Math.Max(0.1f, t.Scale);
		float num2 = Math.Max(0.2f, frame.Height) / num;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Orgs.Length; i++)
		{
			Org org = Orgs[i];
			if (org.Kind == 1)
			{
				TubeBalls(stringBuilder, org.Key, TorsoWorld(frame, org.H0, org.L0, org.D0, num), TorsoWorld(frame, org.H1, org.L1, org.D1, num), TubeR(org.R, t) * num);
				continue;
			}
			float h = org.H1;
			float l = org.L1;
			float d = org.D1;
			Vec3 c = TorsoWorld(frame, org.H0, org.L0, org.D0, num);
			if (h >= l && h >= d)
			{
				float num3 = (l + d) * 0.5f * num;
				Ball(stringBuilder, org.Key, num3, c);
				Ball(stringBuilder, org.Key, num3 * 0.8f, TorsoWorld(frame, org.H0 + h * 0.5f / num2, org.L0, org.D0, num));
				Ball(stringBuilder, org.Key, num3 * 0.8f, TorsoWorld(frame, org.H0 - h * 0.5f / num2, org.L0, org.D0, num));
			}
			else if (l >= d)
			{
				float num4 = (h + d) * 0.5f * num;
				Ball(stringBuilder, org.Key, num4, c);
				Ball(stringBuilder, org.Key, num4 * 0.8f, TorsoWorld(frame, org.H0, org.L0 + l * 0.5f, org.D0, num));
				Ball(stringBuilder, org.Key, num4 * 0.8f, TorsoWorld(frame, org.H0, org.L0 - l * 0.5f, org.D0, num));
			}
			else
			{
				float num5 = (h + l) * 0.5f * num;
				Ball(stringBuilder, org.Key, num5, c);
				Ball(stringBuilder, org.Key, num5 * 0.8f, TorsoWorld(frame, org.H0, org.L0, org.D0 + d * 0.5f, num));
				Ball(stringBuilder, org.Key, num5 * 0.8f, TorsoWorld(frame, org.H0, org.L0, org.D0 - d * 0.5f, num));
			}
		}
		float[] array = new float[4] { 0.62f, 0.72f, 0.82f, 0.92f };
		for (int j = 0; j < array.Length; j++)
		{
			float num6 = ((array[j] > 0.88f) ? 0.045f : 0.06f);
			Ball(stringBuilder, "lung_l", num6 * num, TorsoWorld(frame, array[j], -0.08f, 0.03f, num));
			Ball(stringBuilder, "lung_r", num6 * num, TorsoWorld(frame, array[j], 0.08f, 0.03f, num));
		}
		float[] array2 = new float[3] { 0.08f, 0.2f, 0.32f };
		for (int k = 0; k < array2.Length; k++)
		{
			Ball(stringBuilder, "intestines", 0.055f * num, TorsoWorld(frame, array2[k], -0.06f, 0.07f, num));
			Ball(stringBuilder, "intestines", 0.055f * num, TorsoWorld(frame, array2[k], 0.06f, 0.07f, num));
		}
		foreach (Seg item in BuildSegments(bones))
		{
			Vec3 normalized = (item.B - item.A).Normalized;
			if (item.Part == BodyPart.Neck)
			{
				Vec3 vec = Ortho(frame.Right, normalized);
				Vec3 vec2 = Ortho(frame.Fwd, normalized);
				TubeBalls(stringBuilder, "carotid_l", item.A + vec * -0.028f + vec2 * 0.018f, item.B + vec * -0.028f + vec2 * 0.018f, t.CarotidRadius);
				TubeBalls(stringBuilder, "carotid_r", item.A + vec * 0.028f + vec2 * 0.018f, item.B + vec * 0.028f + vec2 * 0.018f, t.CarotidRadius);
				TubeBalls(stringBuilder, "carotid_l", item.A + vec * -0.042f + vec2 * 0.012f, item.B + vec * -0.042f + vec2 * 0.012f, t.JugularRadius);
				TubeBalls(stringBuilder, "carotid_r", item.A + vec * 0.042f + vec2 * 0.012f, item.B + vec * 0.042f + vec2 * 0.012f, t.JugularRadius);
				continue;
			}
			bool flag = item.Part == BodyPart.LThigh || item.Part == BodyPart.RThigh;
			bool flag2 = item.Part == BodyPart.LUpperArm || item.Part == BodyPart.RUpperArm;
			if (flag || flag2)
			{
				Vec3 vec3 = item.B - item.A;
				Vec3 vec4 = Ortho(frame.Origin - item.A, vec3.Normalized);
				if (vec4.IsZero)
				{
					vec4 = Ortho(frame.Right * (IsLeft(item.Part) ? 1f : (-1f)), vec3.Normalized);
				}
				Vec3 vec5 = Ortho(frame.Fwd, vec3.Normalized);
				string text = (IsLeft(item.Part) ? "_l" : "_r");
				if (flag)
				{
					Vec3 vec6 = vec4 * 0.022f + vec5 * 0.012f;
					TubeBalls(stringBuilder, "femoral" + text, item.A + vec6, item.A + vec3 * 0.65f + vec6, t.FemoralArteryRadius);
				}
				else
				{
					Vec3 vec7 = vec4 * 0.015f;
					TubeBalls(stringBuilder, "brachial" + text, item.A + vec3 * 0.1f + vec7, item.B + vec7, t.BrachialRadius);
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static void NeckPath(Vec3 p0, Vec3 dir, float pen, Seg seg, Frame f, AnatomyTuning t, HitResult res)
	{
		Vec3 normalized = (seg.B - seg.A).Normalized;
		Vec3 vec = Ortho(f.Right, normalized);
		Vec3 vec2 = Ortho(f.Fwd, normalized);
		for (float num = 0f; num <= Math.Min(pen, 0.16f); num += 0.003f)
		{
			Vec3 p = p0 + dir * num;
			if (DistToSeg(p, seg.A, seg.B) < 0.018f)
			{
				Add(res, WoundType.Spine);
				continue;
			}
			Vec3 vec3 = vec * -0.028f + vec2 * 0.018f;
			Vec3 vec4 = vec * 0.028f + vec2 * 0.018f;
			Vec3 vec5 = vec * -0.042f + vec2 * 0.012f;
			Vec3 vec6 = vec * 0.042f + vec2 * 0.012f;
			if (DistToSeg(p, seg.A + vec3, seg.B + vec3) < t.CarotidRadius || DistToSeg(p, seg.A + vec4, seg.B + vec4) < t.CarotidRadius || DistToSeg(p, seg.A + vec5, seg.B + vec5) < t.JugularRadius || DistToSeg(p, seg.A + vec6, seg.B + vec6) < t.JugularRadius)
			{
				Add(res, WoundType.NeckArtery);
			}
		}
	}

	private static void LimbPath(Vec3 p0, Vec3 dir, float pen, Seg seg, Frame f, AnatomyTuning t, HitResult res)
	{
		Vec3 vec = seg.B - seg.A;
		Vec3 vec2 = Ortho(f.Origin - seg.A, vec.Normalized);
		if (vec2.IsZero)
		{
			vec2 = Ortho(f.Right * (IsLeft(seg.Part) ? 1f : (-1f)), vec.Normalized);
		}
		Vec3 vec3 = Ortho(f.Fwd, vec.Normalized);
		float num = BoneRadius(seg.Part, t);
		bool flag = seg.Part == BodyPart.LThigh || seg.Part == BodyPart.RThigh;
		bool flag2 = seg.Part == BodyPart.LUpperArm || seg.Part == BodyPart.RUpperArm;
		Vec3 vec4 = seg.A;
		Vec3 vec5 = seg.B;
		Vec3 vec6 = default(Vec3);
		if (flag)
		{
			vec5 = seg.A + vec * 0.65f;
			vec6 = vec2 * 0.022f + vec3 * 0.012f;
		}
		if (flag2)
		{
			vec4 = seg.A + vec * 0.1f;
			vec6 = vec2 * 0.015f;
		}
		float num2 = Math.Min(pen, seg.R * 2.2f);
		for (float num3 = 0f; num3 <= num2; num3 += 0.003f)
		{
			Vec3 p = p0 + dir * num3;
			if (DistToSeg(p, seg.A, seg.B) < num)
			{
				Add(res, WoundType.Fracture);
			}
			if ((flag || flag2) && DistToSeg(p, vec4 + vec6, vec5 + vec6) < (flag ? t.FemoralArteryRadius : t.BrachialRadius))
			{
				Add(res, flag ? WoundType.FemoralArtery : WoundType.BrachialArtery);
			}
		}
	}

	private static bool TryEstimateImpact(HitInput hit, out Vec3 impact, out string why)
	{
		impact = default(Vec3);
		why = null;
		Dictionary<int, Vec3> bones = hit.Bones;
		if (!Has(bones, 56200) || !Has(bones, 14283))
		{
			return false;
		}
		Frame frame = TorsoFrame(bones);
		Vec3 vec = bones[56200];
		Vec3 vec2 = bones[14283];
		float num = HeightFromBone(hit.DamageBone);
		Vec3 vec3 = vec + (vec2 - vec) * num;
		if (hit.DamageBone != 0 && Has(bones, hit.DamageBone))
		{
			vec3 = bones[hit.DamageBone];
		}
		if (hit.DamageBone == 0 || IsTorsoBone(hit.DamageBone))
		{
			int num2 = HitSeed(hit);
			float num3 = (((num2 & 1) == 0) ? 1f : (-1f));
			if (hit.DamageBone != 0 && Has(bones, hit.DamageBone))
			{
				float num4 = Vec3.Dot(bones[hit.DamageBone] - frame.Origin, frame.Right);
				if (Math.Abs(num4) > 0.04f)
				{
					num3 = ((num4 > 0f) ? 1f : (-1f));
				}
			}
			float num5 = 0.08f + (float)(num2 / 7 % 10) * 0.01f;
			Vec3 vec4 = frame.Fwd;
			if (!hit.Shooter.IsZero)
			{
				Vec3 a = hit.Shooter - vec3;
				Vec3 normalized = (vec2 - vec).Normalized;
				a -= normalized * Vec3.Dot(a, normalized);
				if (!a.IsZero)
				{
					vec4 = a.Normalized;
				}
			}
			impact = vec3 + frame.Right * (num3 * num5) + vec4 * 0.1f;
			hit.Estimated = true;
			why = "estimated lateral " + ((num3 > 0f) ? "right" : "left") + " (no impact, bone " + hit.DamageBone + ")";
			return true;
		}
		if (!hit.Shooter.IsZero)
		{
			Vec3 vec5 = hit.Shooter - vec3;
			Vec3 normalized2 = (vec2 - vec).Normalized;
			Vec3 vec6 = vec5 - normalized2 * Vec3.Dot(vec5, normalized2);
			if (vec6.IsZero)
			{
				vec6 = frame.Fwd;
			}
			impact = vec3 + vec6.Normalized * 0.12f;
			why = ((hit.DamageBone != 0) ? ("estimated from shooter to bone " + hit.DamageBone) : "estimated from shooter-torso line");
			return true;
		}
		if (hit.DamageBone != 0 && Has(bones, hit.DamageBone))
		{
			impact = bones[hit.DamageBone] + frame.Fwd * 0.1f;
			why = "estimated frontal at bone " + hit.DamageBone;
			return true;
		}
		impact = vec + (vec2 - vec) * 0.7f + frame.Fwd * 0.12f;
		why = "estimated frontal chest (unknown bone 0)";
		return true;
	}

	private static bool IsTorsoBone(int bone)
	{
		if ((uint)(bone - 14410) <= 6u || bone == 56200)
		{
			return true;
		}
		if (BoneTable.Map.TryGetValue(bone, out var value))
		{
			return value == BodyPart.Torso;
		}
		return false;
	}

	private static float HeightFromBone(int bone)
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
		case 14283:
		case 21030:
			return 1f;
		default:
			return 0.7f;
		}
	}

	private static float ShotRange(HitInput hit)
	{
		if (hit.Shooter.IsZero || hit.Impact.IsZero)
		{
			return -1f;
		}
		return (hit.Impact - hit.Shooter).Length;
	}

	private static int HitSeed(HitInput hit)
	{
		int num = hit.DamageBone * 397;
		num ^= (int)(hit.Shooter.X * 100f) ^ (int)(hit.Shooter.Y * 100f) ^ (int)(hit.Shooter.Z * 100f);
		num ^= (int)(hit.Impact.X * 100f) ^ (int)(hit.Impact.Y * 100f) ^ (int)(hit.Impact.Z * 100f);
		if (hit.Profile != null)
		{
			num ^= (int)(hit.Profile.Class + 1) * 31;
		}
		if (num == int.MinValue)
		{
			num = 0;
		}
		return num & 0x7FFFFFFF;
	}

	private static bool IsGraze(HitInput hit)
	{
		if (hit.Melee)
		{
			return false;
		}
		float num = ShotRange(hit);
		if (num < 0f)
		{
			return false;
		}
		if (num <= 12f)
		{
			return false;
		}
		if ((hit.Profile != null && hit.Profile.Class != Caliber.SmallPistol && hit.Profile.Class != 0) || num < 25f)
		{
			return false;
		}
		return HitSeed(hit) % 100 >= 35;
	}

	private static void EnsureTorsoPenetration(HitInput hit, HitResult res, float h)
	{
		if (hit.Melee || IsGraze(hit))
		{
			return;
		}
		bool num = res.Wounds.Exists((WoundType w) => w != WoundType.Flesh && w != WoundType.Fracture);
		if (!hit.Estimated && (hit.DamageBone == 14414 || hit.DamageBone == 14415 || hit.DamageBone == 14416))
		{
			Add(res, WoundType.Lung);
		}
		if (num)
		{
			MaybeUpgradeCloseChest(hit, res, h);
			return;
		}
		if (h <= 0f && hit.DamageBone != 0)
		{
			h = HeightFromBone(hit.DamageBone);
		}
		if (h <= 0f)
		{
			h = 0.7f;
		}
		float num2 = ShotRange(hit);
		bool flag = num2 >= 0f && num2 <= 4f;
		bool flag2 = (num2 >= 0f && num2 <= 1.5f) || num2 < 0f;
		int num3 = HitSeed(hit);
		if (hit.Profile != null)
		{
			_ = hit.Profile.Class;
		}
		if (h >= 0.5f)
		{
			Add(res, WoundType.Lung);
			if (flag || flag2)
			{
				Add(res, WoundType.Fracture);
			}
		}
		else if (h >= 0.36f)
		{
			if (num3 % 2 == 0)
			{
				Add(res, WoundType.Liver);
			}
			else
			{
				Add(res, WoundType.Stomach);
			}
			if (flag && num3 % 100 < 25)
			{
				Add(res, WoundType.Lung);
			}
		}
		else
		{
			Add(res, WoundType.Gut);
			if (num3 % 100 < 20)
			{
				Add(res, WoundType.Kidney);
			}
		}
		res.Part = BodyPart.Torso;
	}

	private static void MaybeUpgradeCloseChest(HitInput hit, HitResult res, float h)
	{
		float num = ShotRange(hit);
		if ((num < 0f || num <= 3f) && !(h < 0.5f))
		{
			int num2 = HitSeed(hit);
			if (hit.Profile != null)
			{
				_ = hit.Profile.Class;
			}
			if (!res.Wounds.Contains(WoundType.Fracture) && num2 / 7 % 100 < 60)
			{
				Add(res, WoundType.Fracture);
			}
		}
	}

	private static HitResult Fallback(HitInput hit, BodyPart hint, HitResult res, string why)
	{
		if (hint == BodyPart.None && hit.DamageBone == 0)
		{
			why += " unknown bone 0";
		}
		res.Method = why;
		if (hint == BodyPart.None)
		{
			hint = EstimatePart(hit);
		}
		res.Part = ((hint == BodyPart.None) ? BodyPart.Torso : hint);
		if (hit.Melee)
		{
			if (res.Part == BodyPart.Head)
			{
				Add(res, WoundType.Head);
			}
			else if (res.Part == BodyPart.Neck)
			{
				Add(res, WoundType.NeckArtery);
			}
			else
			{
				Add(res, WoundType.Flesh);
			}
			return res;
		}
		switch (res.Part)
		{
		case BodyPart.Head:
			Add(res, WoundType.Head);
			break;
		case BodyPart.Neck:
			Add(res, WoundType.NeckArtery);
			break;
		case BodyPart.Torso:
			EnsureTorsoPenetration(hit, res, HeightFromBone(hit.DamageBone));
			if (res.Wounds.Count == 0)
			{
				Add(res, WoundType.Flesh);
			}
			break;
		default:
			Add(res, WoundType.Flesh);
			break;
		}
		if (res.H == 0f && hit.DamageBone != 0)
		{
			res.H = HeightFromBone(hit.DamageBone);
		}
		DescribeTrack(hit, res, hit.Impact, default(Vec3), (hit.Profile != null) ? hit.Profile.Penetration : 0.45f, null);
		return res;
	}

	private static BodyPart EstimatePart(HitInput hit)
	{
		if (hit.DamageBone != 0 && BoneTable.Map.TryGetValue(hit.DamageBone, out var value) && value != 0)
		{
			return value;
		}
		if (!hit.Shooter.IsZero && Has(hit.Bones, 56200) && Has(hit.Bones, 14283))
		{
			Vec3 vec = hit.Bones[56200];
			Vec3 vec2 = hit.Bones[14283];
			HeightFromBone(0);
			Vec3 vec3 = vec + (vec2 - vec) * 0.7f;
			Vec3 normalized = (vec2 - vec).Normalized;
			float num = Vec3.Dot(((!hit.Impact.IsZero) ? hit.Impact : vec3) - vec, normalized) / Math.Max(0.01f, (vec2 - vec).Length);
			if (num > 1.02f)
			{
				return BodyPart.Head;
			}
			if (num > 0.95f)
			{
				return BodyPart.Neck;
			}
			if (num < 0f)
			{
				if (!(Vec3.Dot(((!hit.Impact.IsZero) ? hit.Impact : vec3) - vec, TorsoFrame(hit.Bones).Right) < 0f))
				{
					return BodyPart.RThigh;
				}
				return BodyPart.LThigh;
			}
			return BodyPart.Torso;
		}
		return BodyPart.Torso;
	}

	private static void DescribeTrack(HitInput hit, HitResult res, Vec3 impact, Vec3 dir, float pen, Frame f)
	{
		if (res.TrackText != null && res.TrackText.Length > 0)
		{
			return;
		}
		string text = (res.Entry = EntryName(res.Part, res.H, res.Lat, res.Depth, f, dir));
		if (res.Track.Contains("sternum"))
		{
			text = (res.Entry = "the breastbone");
		}
		foreach (WoundType wound in res.Wounds)
		{
			float value;
			string text2 = OrganOrBoneName(wound, res.Part, res.OrganLat.TryGetValue(wound, out value) ? value : res.Lat);
			if ((!(text2 == "ribs") || !res.Track.Contains("sternum")) && text2 != null && !res.Track.Contains(text2))
			{
				res.Track.Add(text2);
			}
		}
		if (res.Part == BodyPart.Torso && res.H >= 0.55f && Math.Abs(res.Lat) > 0.08f && res.Depth < 0.06f && !res.Track.Contains("scapula"))
		{
			res.Track.Add("scapula");
		}
		if (WoundLabel.AllowsSkull(res.Part, res.Entry) && !res.Track.Contains("skull"))
		{
			res.Track.Insert(0, "skull");
		}
		bool flag = false;
		string text3 = null;
		if (f != null && !impact.IsZero && !dir.IsZero && pen > 0f && res.Part == BodyPart.Torso)
		{
			for (float num = 0.04f; num <= pen; num += 0.02f)
			{
				Vec3 vec = f.Local(TrackPoint(impact, dir, num, res));
				float x = vec.X;
				float y = vec.Y;
				float z = vec.Z;
				if (Math.Abs(y) > 0.24f || x < -0.18f || x > 1.15f || z < -0.14f || z > 0.24f)
				{
					flag = true;
					text3 = EntryName(res.Part, x, y, z, f, ((res.BendDist >= 0f && !res.Dir2.IsZero && num > res.BendDist) ? res.Dir2 : dir) * -1f);
					break;
				}
			}
		}
		else if (!hit.Melee)
		{
			float num2 = pen;
			if (hit.Profile != null)
			{
				num2 = hit.Profile.Penetration;
			}
			flag = (hit.Profile == null || hit.Profile.Class != Caliber.Arrow) && num2 >= 0.35f;
			if (flag)
			{
				text3 = OppositeSide(text);
			}
		}
		if (hit.Profile != null && hit.Profile.Class == Caliber.Arrow)
		{
			flag = false;
		}
		res.Lodged = !flag && !hit.Melee;
		res.Exit = (flag ? text3 : null);
		List<string> list = new List<string>();
		list.Add("Entered " + (text ?? "the body"));
		if (res.Track.Count > 0)
		{
			list.Add("track: " + string.Join(", ", res.Track));
		}
		if (res.BendDist >= 0f && res.BendBone.Length > 0)
		{
			list.Add("deflected off the " + res.BendBone.Split(' ')[0]);
		}
		if (res.Lodged)
		{
			list.Add("lodged (no exit)");
		}
		else if (flag && text3 != null)
		{
			list.Add("exit: " + text3);
		}
		res.TrackText = string.Join(". ", list) + ".";
	}

	private static string OrganOrBoneName(WoundType w, BodyPart part, float lat)
	{
		switch (w)
		{
		case WoundType.Heart:
			return "heart";
		case WoundType.Aorta:
			return "aorta";
		case WoundType.Lung:
			if (!(lat < 0f))
			{
				if (!(lat > 0f))
				{
					return "lung";
				}
				return "right lung";
			}
			return "left lung";
		case WoundType.Liver:
			return "liver";
		case WoundType.Spleen:
			return "spleen";
		case WoundType.VenaCava:
			return "vena cava";
		case WoundType.Bladder:
			return "bladder";
		case WoundType.Stomach:
			return "stomach";
		case WoundType.Gut:
			return "intestines";
		case WoundType.Kidney:
			if (!(lat < 0f))
			{
				if (!(lat > 0f))
				{
					return "kidney";
				}
				return "right kidney";
			}
			return "left kidney";
		case WoundType.Spine:
			return "spine";
		case WoundType.Head:
			return "brain";
		case WoundType.NeckArtery:
			return "neck artery";
		case WoundType.FemoralArtery:
			return "femoral artery";
		case WoundType.BrachialArtery:
			return "brachial artery";
		case WoundType.Fracture:
			switch (part)
			{
			case BodyPart.Torso:
				return "ribs";
			case BodyPart.LThigh:
			case BodyPart.RThigh:
				return "femur";
			case BodyPart.LCalf:
			case BodyPart.RCalf:
				return "tibia";
			case BodyPart.LUpperArm:
			case BodyPart.RUpperArm:
				return "humerus";
			case BodyPart.LForearm:
			case BodyPart.RForearm:
				return "radius";
			default:
				return Names.Part(part) + " bone";
			}
		default:
			return null;
		}
	}

	private static string EntryName(BodyPart part, float h, float lat, float dep, Frame f, Vec3 dir)
	{
		string text = null;
		if (Math.Abs(lat) > 0.1f)
		{
			text = ((lat < 0f) ? "left" : "right");
		}
		bool flag = dep < 0.05f;
		if (f != null && !dir.IsZero)
		{
			float num = Vec3.Dot(dir, f.Fwd);
			if (num > 0.15f)
			{
				flag = true;
			}
			else if (num < -0.15f)
			{
				flag = false;
			}
		}
		switch (part)
		{
		case BodyPart.Head:
			if (flag)
			{
				return "the back of the skull";
			}
			if (text != null)
			{
				return "the " + text + " side of the head";
			}
			return "the face";
		case BodyPart.Neck:
			if (!flag)
			{
				return "the front of the neck";
			}
			return "the back of the neck";
		case BodyPart.Torso:
		{
			string text3 = ((h >= 0.55f) ? "chest" : ((h >= 0.32f) ? "stomach" : ((h < 0.05f && h != 0f) ? "hips" : "belly")));
			if (flag && h >= 0.55f)
			{
				if (text == null)
				{
					return "the upper back";
				}
				return "the " + text + " upper back";
			}
			if (flag)
			{
				if (text == null)
				{
					return "the lower back";
				}
				return "the " + text + " lower back";
			}
			if (text != null)
			{
				return "the " + text + " side of the " + text3;
			}
			return "the front of the " + text3;
		}
		default:
		{
			string text2 = Names.Part(part);
			return ((text != null && !text2.StartsWith("left") && !text2.StartsWith("right")) ? ("the " + text + " ") : "the ") + text2;
		}
		}
	}

	private static string OppositeSide(string entry)
	{
		if (string.IsNullOrEmpty(entry))
		{
			return "the far side";
		}
		if (entry.Contains("upper back"))
		{
			return "the front of the chest";
		}
		if (entry.Contains("lower back"))
		{
			return "the front of the belly";
		}
		if (entry.Contains("front of the chest"))
		{
			return "the upper back";
		}
		if (entry.Contains("front of the stomach") || entry.Contains("front of the belly"))
		{
			return "the lower back";
		}
		return "the far side";
	}

	public static bool RayEntry(Dictionary<int, Vec3> bones, Vec3 origin, Vec3 dir, out Vec3 entry)
	{
		entry = default(Vec3);
		if (!Has(bones, 56200) || !Has(bones, 14283) || dir.IsZero)
		{
			return false;
		}
		List<Seg> list = BuildSegments(bones);
		float num = Vec3.Dot((bones[56200] + bones[14283]) * 0.5f - origin, dir);
		if (num < 0f)
		{
			return false;
		}
		for (float num2 = Math.Max(0f, num - 1.2f); num2 <= num + 1.2f; num2 += 0.01f)
		{
			Vec3 vec = origin + dir * num2;
			foreach (Seg item in list)
			{
				if (DistToSeg(vec, item.A, item.B) <= item.R * 0.9f)
				{
					entry = vec;
					return true;
				}
			}
		}
		return false;
	}

	private static List<Seg> BuildSegments(Dictionary<int, Vec3> b)
	{
		List<Seg> list = new List<Seg>(16);
		Vec3 vec = b[56200];
		Vec3 vec2 = b[14283];
		Vec3 a = vec;
		int[] spineChain = Bones.SpineChain;
		foreach (int num in spineChain)
		{
			if (num != 56200 && Has(b, num))
			{
				list.Add(new Seg(BodyPart.Torso, a, b[num], 0.16f));
				a = b[num];
			}
		}
		if (Has(b, 21030))
		{
			list.Add(new Seg(BodyPart.Neck, vec2, b[21030], 0.06f));
			list.Add(new Seg(BodyPart.Head, b[21030], b[21030] + (b[21030] - vec2).Normalized * 0.12f, 0.1f));
		}
		Limb(list, b, BodyPart.LUpperArm, 37873, 53675, 0.055f);
		Limb(list, b, BodyPart.LForearm, 53675, 34606, 0.045f);
		Limb(list, b, BodyPart.RUpperArm, 46065, 54187, 0.055f);
		Limb(list, b, BodyPart.RForearm, 54187, 22798, 0.045f);
		Limb(list, b, BodyPart.LThigh, 65478, 55120, 0.085f);
		Limb(list, b, BodyPart.LCalf, 55120, 45454, 0.06f);
		Limb(list, b, BodyPart.RThigh, 6884, 43312, 0.085f);
		Limb(list, b, BodyPart.RCalf, 43312, 33646, 0.06f);
		if (Has(b, 34606) && Has(b, 53675))
		{
			list.Add(new Seg(BodyPart.LHand, b[34606], b[34606] + (b[34606] - b[53675]).Normalized * 0.1f, 0.04f));
		}
		if (Has(b, 22798) && Has(b, 54187))
		{
			list.Add(new Seg(BodyPart.RHand, b[22798], b[22798] + (b[22798] - b[54187]).Normalized * 0.1f, 0.04f));
		}
		if (Has(b, 45454) && Has(b, 55120))
		{
			list.Add(new Seg(BodyPart.LFoot, b[45454], b[45454] + Ortho(b[45454] - b[55120], new Vec3(0f, 0f, 1f)).Normalized * 0.15f, 0.05f));
		}
		if (Has(b, 33646) && Has(b, 43312))
		{
			list.Add(new Seg(BodyPart.RFoot, b[33646], b[33646] + Ortho(b[33646] - b[43312], new Vec3(0f, 0f, 1f)).Normalized * 0.15f, 0.05f));
		}
		return list;
	}

	private static void Limb(List<Seg> l, Dictionary<int, Vec3> b, BodyPart p, int a, int c, float r)
	{
		if (Has(b, a) && Has(b, c))
		{
			l.Add(new Seg(p, b[a], b[c], r));
		}
	}

	private static bool Has(Dictionary<int, Vec3> b, int id)
	{
		if (b.TryGetValue(id, out var value))
		{
			return !value.IsZero;
		}
		return false;
	}

	private static bool IsLeft(BodyPart p)
	{
		if (p != BodyPart.LUpperArm && p != BodyPart.LForearm && p != BodyPart.LHand && p != BodyPart.LThigh && p != BodyPart.LCalf)
		{
			return p == BodyPart.LFoot;
		}
		return true;
	}

	private static float BoneRadius(BodyPart p, AnatomyTuning t)
	{
		switch (p)
		{
		case BodyPart.LThigh:
		case BodyPart.RThigh:
			return t.FemurRadius;
		case BodyPart.LUpperArm:
		case BodyPart.RUpperArm:
			return t.HumerusRadius;
		case BodyPart.LCalf:
		case BodyPart.RCalf:
			return t.ShinRadius;
		case BodyPart.LForearm:
		case BodyPart.RForearm:
			return t.ForearmBoneRadius;
		default:
			return t.HandFootBoneRadius;
		}
	}

	private static void Add(HitResult r, WoundType w)
	{
		if (!r.Wounds.Contains(w))
		{
			r.Wounds.Add(w);
		}
	}

	public static Vec3 Closest(Vec3 p, Vec3 a, Vec3 b)
	{
		Vec3 vec = b - a;
		float num = Vec3.Dot(vec, vec);
		if (num < 1E-08f)
		{
			return a;
		}
		float num2 = Math.Max(0f, Math.Min(1f, Vec3.Dot(p - a, vec) / num));
		return a + vec * num2;
	}

	public static float DistToSeg(Vec3 p, Vec3 a, Vec3 b)
	{
		return (p - Closest(p, a, b)).Length;
	}

	private static Vec3 Ortho(Vec3 v, Vec3 axisUnit)
	{
		return (v - axisUnit * Vec3.Dot(v, axisUnit)).Normalized;
	}

	public static Frame TorsoFrame(Dictionary<int, Vec3> b)
	{
		List<Vec3> list = new List<Vec3>();
		int[] spineChain = Bones.SpineChain;
		foreach (int num in spineChain)
		{
			if (Has(b, num))
			{
				list.Add(b[num]);
			}
		}
		Frame frame = new Frame
		{
			Origin = b[56200],
			Chain = list.ToArray()
		};
		float num2 = 0f;
		for (int j = 0; j + 1 < list.Count; j++)
		{
			num2 += (list[j + 1] - list[j]).Length;
		}
		frame.Height = Math.Max(0.2f, num2);
		frame.Up = (b[14283] - b[56200]).Normalized;
		Vec3 v = ((Has(b, 54802) && Has(b, 30226)) ? (b[54802] - b[30226]) : ((!Has(b, 6884) || !Has(b, 65478)) ? new Vec3(1f, 0f, 0f) : (b[6884] - b[65478])));
		frame.Right = Ortho(v, frame.Up);
		frame.Fwd = Vec3.Cross(frame.Up, frame.Right).Normalized;
		return frame;
	}

	internal static Vec3 OrganPoint0958(Dictionary<int, Vec3> bones, float h, float lat, float dep)
	{
		return TorsoWorld(TorsoFrame(bones), h, lat, dep, 1f);
	}
}

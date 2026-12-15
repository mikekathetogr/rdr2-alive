using System;
using System.Globalization;

namespace WoundsMod;

internal static class DressingRule09974
{
	public static bool ShowDressings = false;

	public static bool Sanity = true;

	public static float MaxBoneM = 0.6f;

	public const int GraceMs = 1500;

	public const float FlatThinM = 0.02f;

	public const float FlatRatio = 3f;

	public const float FlatMaxM = 0.4f;

	public static readonly string[] ProbeModels = new string[24]
	{
		"p_cs_rag01x", "p_rag01x", "p_cs_rag02x", "p_rag02x", "p_cs_bandage01x", "p_bandage01x", "p_cs_cloth01x", "p_cloth01x", "p_cs_cloth02x", "p_clothfolded01x",
		"p_cs_clothfolded01x", "p_cs_handkerchief01x", "p_handkerchief01x", "p_cs_napkin01x", "p_napkin01x", "p_cs_towel01x", "p_towel01x", "p_cs_gauze01x", "p_gauze01x", "p_cs_patch01x",
		"p_cs_paper01x", "p_paper01x", "p_cs_note01x", "p_cs_letter01x"
	};

	public static bool BoneInvalid(int boneIndex)
	{
		if (Sanity)
		{
			return boneIndex < 0;
		}
		return false;
	}

	public static bool IsFlat(float x, float y, float z)
	{
		float num = Math.Abs(x);
		float num2 = Math.Abs(y);
		float num3 = Math.Abs(z);
		float num4 = Math.Min(num, Math.Min(num2, num3));
		float num5 = Math.Max(num, Math.Max(num2, num3));
		float num6 = num + num2 + num3 - num4 - num5;
		if (float.IsNaN(num4) || float.IsNaN(num5))
		{
			return false;
		}
		if (num4 > 0f && num4 <= 0.02f && num6 >= num4 * 3f)
		{
			return num5 <= 0.4f;
		}
		return false;
	}

	public static string Verdict(bool sanityOn, bool attached, float distFromBoneM, int ageMs, float maxM)
	{
		if (!sanityOn)
		{
			return null;
		}
		if (!attached && ageMs >= 1500)
		{
			return "not attached";
		}
		if (float.IsNaN(distFromBoneM))
		{
			return "no position";
		}
		if (distFromBoneM > maxM)
		{
			return "floating " + distFromBoneM.ToString("0.00", CultureInfo.InvariantCulture) + " m from its bone";
		}
		return null;
	}

	public static string LoadLine()
	{
		return "[Props] ShowDressings=" + (ShowDressings ? "true" : "false") + " DressingSanity=" + (Sanity ? "true" : "false") + " DressingMaxBoneM=" + MaxBoneM.ToString("0.00", CultureInfo.InvariantCulture) + (ShowDressings ? ": dressing props ON (the old dressing models)" : ": no dressing prop is created (treatment unchanged, visual only)") + (Sanity ? "; unattached / far / bad-bone props are deleted" : "; sanity check OFF");
	}

	public static string DryCheck(bool show, bool sanity, float maxM)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		bool flag = Verdict(sanity, attached: true, maxM + 0.4f, 5000, maxM) != null;
		bool flag2 = Verdict(sanity, attached: true, 0.27f, 5000, maxM) == null;
		bool flag3 = Verdict(sanity, attached: false, 0.1f, 5000, maxM) == "not attached";
		bool flag4 = Verdict(sanity, attached: false, 0.1f, 200, maxM) == null;
		bool flag5 = !IsFlat(0.054f, 0.054f, 0.101f);
		bool flag6 = IsFlat(0.15f, 0.1f, 0.005f);
		bool flag7 = Verdict(sanityOn: false, attached: false, 9f, 9000, maxM) == null;
		bool flag8 = flag2 && flag5 && flag6 && (!sanity || (flag && flag3 && flag4)) && (sanity || flag7);
		return (flag8 ? "PASS" : "FAIL") + " dressingcheck: props " + (show ? "ON" : "OFF (no dressing prop created)") + " | sanity " + (sanity ? "on" : "OFF") + " max " + maxM.ToString("0.00", invariantCulture) + " m | far=" + flag + " near=" + flag2 + " loose=" + flag3 + " grace=" + flag4 + " roll-not-flat=" + flag5 + " pad-flat=" + flag6 + " sanityOff-keeps=" + flag7;
	}
}

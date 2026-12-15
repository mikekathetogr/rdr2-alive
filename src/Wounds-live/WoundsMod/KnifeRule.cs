using System.Collections.Generic;

namespace WoundsMod;

internal static class KnifeRule
{
	public struct Add
	{
		public WoundType Type;

		public BodyPart Part;

		public float Sev;

		public Add(WoundType t, BodyPart p, float s)
		{
			Type = t;
			Part = p;
			Sev = s;
		}
	}

	public sealed class Stab
	{
		public readonly List<Add> Wounds = new List<Add>();

		public string Kill;

		public string Effect = "";
	}

	public static int KillStabsHelpless = 3;

	public static int KillStabsAwake = 6;

	public static Stab Score(BodyPart part, float h, bool helpless, int stabNo, double roll)
	{
		Stab stab = new Stab();
		float num = (helpless ? 2f : 1f);
		switch (part)
		{
		case BodyPart.Head:
			if (helpless)
			{
				stab.Kill = "stabbed through the skull";
				stab.Effect = "knife through the skull -> dead";
				return stab;
			}
			stab.Wounds.Add(new Add(WoundType.Flesh, BodyPart.Head, 3f));
			stab.Effect = "deep scalp / face cut, bleeds hard (no knockout)";
			break;
		case BodyPart.Neck:
			stab.Wounds.Add(new Add(WoundType.NeckArtery, BodyPart.Neck, num));
			stab.Effect = "NECK ARTERY cut -> bleeds out in seconds";
			break;
		case BodyPart.None:
		case BodyPart.Torso:
		{
			WoundType woundType = ((!(h > 0f)) ? ((roll < 0.4) ? WoundType.Lung : ((roll < 0.7) ? WoundType.Liver : WoundType.Gut)) : ((h >= 0.6f) ? WoundType.Lung : ((h >= 0.4f) ? WoundType.Liver : WoundType.Gut)));
			if (woundType == WoundType.Lung && roll < 0.15)
			{
				woundType = WoundType.Heart;
			}
			stab.Wounds.Add(new Add(woundType, BodyPart.Torso, (woundType == WoundType.Gut) ? (num * 3f) : num));
			stab.Effect = "stab into the " + woundType.ToString().ToLowerInvariant() + " -> bleeds inside, dies untreated";
			break;
		}
		default:
		{
			stab.Wounds.Add(new Add(WoundType.Flesh, part, 2.5f * num));
			bool flag = part == BodyPart.LThigh || part == BodyPart.RThigh;
			bool flag2 = part == BodyPart.LUpperArm || part == BodyPart.RUpperArm;
			if ((flag || flag2) && roll < 0.3)
			{
				stab.Wounds.Add(new Add(flag ? WoundType.FemoralArtery : WoundType.BrachialArtery, part, 1f));
				stab.Effect = "deep cut, artery opened -> bleeds out fast unless tied off";
			}
			else
			{
				stab.Effect = "deep cut, bleeds steadily -> bleeds out untreated";
			}
			break;
		}
		}
		int num2 = (helpless ? KillStabsHelpless : KillStabsAwake);
		if (stabNo >= num2)
		{
			stab.Kill = "stabbed to death (" + stabNo + " stabs" + (helpless ? " while helpless" : "") + ")";
			stab.Effect = stab.Effect + "; stab " + stabNo + " -> dead";
		}
		return stab;
	}
}

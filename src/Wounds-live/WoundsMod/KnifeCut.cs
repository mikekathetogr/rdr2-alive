using System;

namespace WoundsMod;

internal static class KnifeCut
{
	public static KnifeMove Default(KnifeCutRules r)
	{
		if (!string.Equals((r.DefaultMove ?? "").Trim(), "Slash", StringComparison.OrdinalIgnoreCase))
		{
			return KnifeMove.Thrust;
		}
		return KnifeMove.Slash;
	}

	public static KnifeMove Classify(KnifeCutRules r, bool killMove, bool helpless, bool havePath, float forward, float across, out string why)
	{
		if (!r.Enabled)
		{
			why = "cut/stab split off ([Knife] CutStab=false) - every knife hit is a stab";
			return KnifeMove.Thrust;
		}
		if (killMove)
		{
			why = "kill move / takedown = stab";
			return KnifeMove.Thrust;
		}
		if (helpless)
		{
			why = "knifing a helpless man = stab";
			return KnifeMove.Thrust;
		}
		float num = forward + across;
		if (!havePath || num < r.MinTravelM)
		{
			KnifeMove result = Default(r);
			why = (havePath ? ("hand moved only " + num.ToString("0.00") + " m") : "no hand path (not Mike's knife)") + " -> default " + result;
			return result;
		}
		float num2 = forward / num;
		KnifeMove knifeMove = ((!(num2 >= r.ThrustRatio)) ? KnifeMove.Slash : KnifeMove.Thrust);
		why = "hand " + forward.ToString("0.00") + " m forward, " + across.ToString("0.00") + " m across (forward " + (num2 * 100f).ToString("0") + "%) = " + ((knifeMove == KnifeMove.Thrust) ? "stab" : "slash");
		return knifeMove;
	}

	public static KnifeRule.Stab Slash(KnifeCutRules r, BodyPart part, bool helpless)
	{
		KnifeRule.Stab stab = new KnifeRule.Stab();
		BodyPart p = ((part == BodyPart.None) ? BodyPart.Torso : part);
		stab.Wounds.Add(new KnifeRule.Add(WoundType.Flesh, p, r.SlashSev * (helpless ? r.HelplessMult : 1f)));
		stab.Effect = "slash across the " + PartWord(p) + " -> skin and muscle cut, bleeds, no organ";
		return stab;
	}

	private static string PartWord(BodyPart p)
	{
		return p switch
		{
			BodyPart.Head => "face", 
			BodyPart.Neck => "neck", 
			BodyPart.Torso => "body", 
			_ => p.ToString().ToLowerInvariant(), 
		};
	}
}

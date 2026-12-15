using System;

namespace HostageMod;

public static class InjuredGrit
{
	public static bool GivesUp(MindIn s, MindRules r, GritIn g, bool nemKnown, bool morale, bool hitYou, out int grit, out string why)
	{
		if (hitYou)
		{
			s.HitYou = true;
		}
		if (GritRules.IsLayered)
		{
			grit = GiveUpGrit.LayeredGrit(s, r, g, nemKnown, out var parts);
			if (morale && grit > 0)
			{
				grit = (int)Math.Round(Math.Max(0f, Math.Min(100f, (float)grit - GritRules.MoraleGrit)));
				parts = parts + ", mate gave up -" + GritRules.MoraleGrit.ToString("0");
			}
			int th = GiveUpGrit.Threshold(s, nemKnown);
			bool givesL = grit < th;
			why = "grit " + grit + (givesL ? " < " : " >= ") + th + " (" + parts + ")";
			return givesL;
		}
		grit = GiveUpGrit.Grit(s, r, g, nemKnown, out var parts2);
		if (grit > 0 && grit < 100)
		{
			float adj = (morale ? (0f - GritRules.MoraleGrit) : 0f) + (hitYou ? GritRules.HitYouGrit : 0f);
			if (adj != 0f)
			{
				grit = (int)Math.Round(Math.Max(0f, Math.Min(100f, (float)grit + adj)));
				parts2 = parts2 + (morale ? (", mate gave up -" + GritRules.MoraleGrit.ToString("0")) : "") + (hitYou ? (", he hit you +" + GritRules.HitYouGrit.ToString("0")) : "");
			}
		}
		int thI = GritTune.Eff(GritRules.SurrenderGritThreshold);
		bool gives = grit < thI;
		why = "grit " + grit + (gives ? " < " : " >= ") + thI + " (" + parts2 + ")";
		return gives;
	}
}

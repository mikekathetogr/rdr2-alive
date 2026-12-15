using System;
using RDR2.Math;

namespace OutfitMod;

// 0.7.469 (Mike 12 Dec 00:50 "make the rest" - Barricades from the paid-upgrade list): a new paid camp upgrade,
// "Barricades" (3 tiers, $60 base, normal upkeep, raid damage + repair). Each tier puts 2 more wooden barricades in a
// ring 13 m out from your camp fire (outside the tents, cage, wagon and upgrade props), facing out - real objects your men
// and you can take cover behind when a raid comes in live. A raid settled on paper (you away) counts them too: each tier
// is worth about one more defender, and each tier cuts your men's chance of being hurt or killed by 15%.
// Kill switch: Outfit.ini Barricades=false.
public sealed partial class OutfitScript
{
	private static readonly string[] BaWall07469 = new string[4] { "p_barricadewood_sml01x", "p_barricade01x", "p_sandbagcover01x", "p_sandbags02x" };

	private bool BarrOn07469()
	{
		return Cfg.UpgEnabled && Cfg.Barricades && Tier("barr") > 0;
	}

	internal double BarricadePaperDef07469()
	{
		return BarrOn07469() ? ((double)Cfg.BarricadeDefPerTier * (double)Tier("barr")) : 0.0;
	}

	internal double BarricadeLossMult07469()
	{
		if (!BarrOn07469())
		{
			return 1.0;
		}
		return Math.Max(0.1, 1.0 - (double)Cfg.BarricadeLossCutPct / 100.0 * (double)Tier("barr"));
	}

	private StratSite07466 BarrPlan07469(Vector3 center, float campH)
	{
		StratSite07466 site = new StratSite07466
		{
			Kind = "barr",
			Center = center,
			Anchor = center,
			Start = RDR2.Game.GameTime
		};
		int n = Math.Max(1, Math.Min(12, 2 * Tier("barr")));
		for (int i = 0; i < n; i++)
		{
			float ang = campH + 30f + (float)i * (360f / (float)n);
			Vector3 at = Ring07446(center, ang, Cfg.BarricadeM);
			StratProp07466 p = new StratProp07466
			{
				Label = "barricade",
				Names = BaWall07469,
				At = at,
				Head = FaceTo07446(center, at),
				OnTable = false
			};
			StratNextModel07466(p);
			site.Props.Add(p);
		}
		return site;
	}
}
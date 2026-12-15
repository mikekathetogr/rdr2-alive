using System;
using RDR2.Math;

namespace OutfitMod;

// 0.7.471 (Mike 12 Dec 00:50 "make the rest" - Bunkhouse from the paid-upgrade list): a new paid camp upgrade,
// "Bunkhouse" (2 tiers, $75 base, normal upkeep, raid damage + repair). Each tier lets 3 more men join the gang on top of
// the Tents upgrade (the recruit cap; riding with you is still the ride limit). At camp, behind and right of the fire, a
// tent with bunk beds and bedrolls stands (tier 2 adds a second bunk). Kill switch: Outfit.ini Bunkhouse=false.
public sealed partial class OutfitScript
{
	private static readonly string[] BkBunk07471 = new string[3] { "p_bedbunk03x", "p_cot01x", "p_bedrollopen01x" };

	private static readonly string[] BkRoll07471 = new string[2] { "p_bedrollopen01x", "p_bedrollclosed01x" };

	private bool BunkOn07471()
	{
		return Cfg.UpgEnabled && Cfg.Bunkhouse && Tier("bunk") > 0;
	}

	internal int BunkExtraMen07471()
	{
		return BunkOn07471() ? (Cfg.BunkMenPerTier * Tier("bunk")) : 0;
	}

	private StratSite07466 BunkPlan07471(Vector3 s, Vector3 anchor)
	{
		StratSite07466 site = new StratSite07466
		{
			Kind = "bunk",
			Center = s,
			Anchor = anchor,
			Start = RDR2.Game.GameTime
		};
		float dx = s.X - anchor.X;
		float dy = s.Y - anchor.Y;
		float len = (float)Math.Sqrt(dx * dx + dy * dy);
		if (len < 0.1f)
		{
			dx = 1f;
			dy = 0f;
			len = 1f;
		}
		Vector3 u = new Vector3(dx / len, dy / len, 0f);
		Vector3 side = new Vector3(0f - u.Y, u.X, 0f);
		float faceFire = FaceTo07446(s, anchor);
		Vector3 tent = new Vector3(s.X + u.X * 2.6f, s.Y + u.Y * 2.6f, s.Z);
		Add("tent", StTent07466, tent, FaceTo07446(tent, s));
		Add("bunk", BkBunk07471, new Vector3(s.X + side.X * 1.2f, s.Y + side.Y * 1.2f, s.Z), faceFire + 90f);
		Add("roll", BkRoll07471, new Vector3(s.X - side.X * 1.2f, s.Y - side.Y * 1.2f, s.Z), faceFire + 90f);
		if (Tier("bunk") >= 2)
		{
			Add("bunk", BkBunk07471, new Vector3(s.X + side.X * 2.8f, s.Y + side.Y * 2.8f, s.Z), faceFire + 90f);
			Add("roll", BkRoll07471, new Vector3(s.X - side.X * 2.6f, s.Y - side.Y * 2.6f, s.Z), faceFire + 90f);
		}
		return site;
		void Add(string label, string[] names, Vector3 at, float head)
		{
			StratProp07466 p = new StratProp07466
			{
				Label = label,
				Names = names,
				At = at,
				Head = head,
				OnTable = false
			};
			StratNextModel07466(p);
			site.Props.Add(p);
		}
	}
}
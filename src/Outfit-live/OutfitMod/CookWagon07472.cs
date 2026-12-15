using System;
using System.Collections.Generic;
using System.Linq;
using RDR2.Math;

namespace OutfitMod;

// 0.7.472 (Mike 12 Dec 00:50 "make the rest" - Cook wagon from the paid-upgrade list): a new paid camp upgrade,
// "Cook wagon" (1 tier, $80, normal upkeep, raid damage + repair). Once a day, every man resting at camp eats well:
// +2 loyalty each (max 100), one line in the day report. At camp, behind-left of the fire: a cook fire with a pot, a
// table and a crate. Same cooking-fire props the hideouts already use. Kill switch: Outfit.ini CookWagon=false.
public sealed partial class OutfitScript
{
	private static readonly string[] CkFire07472 = new string[3] { "p_campfirecombined01x", "p_campfire05x", "p_campfire01x" };

	private static readonly string[] CkPot07472 = new string[3] { "p_cauldron01x", "p_cauldron02x", "p_cauldron03x" };

	private static readonly string[] CkCrate07472 = new string[3] { "p_chestmedproduce01x", "p_chest01x", "p_chestmedwicker01x" };

	private bool CookOn07472()
	{
		return Cfg.UpgEnabled && Cfg.CookWagon && Tier("cook") > 0;
	}

	private void CookDay07472()
	{
		if (!CookOn07472() || !Store.Data.CampSet)
		{
			return;
		}
		List<Member> home = Store.Data.Members.Where((Member m) => m.State == "home").ToList();
		if (home.Count == 0)
		{
			return;
		}
		int n = 0;
		foreach (Member m in home)
		{
			int before = m.Loyalty;
			m.Loyalty = Math.Min(100, m.Loyalty + Cfg.CookLoyaltyPerDay);
			if (m.Loyalty > before)
			{
				n++;
			}
		}
		Store.Dirty();
		Log.Info("[COOK] fed " + home.Count + " men at camp, +" + Cfg.CookLoyaltyPerDay + " loyalty (" + n + " went up)");
		if (n > 0)
		{
			Report("The cook fed " + home.Count + " men at camp - loyalty up.");
		}
	}

	private StratSite07466 CookPlan07472(Vector3 s, Vector3 anchor)
	{
		StratSite07466 site = new StratSite07466
		{
			Kind = "cook",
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
		Add("fire", CkFire07472, s, faceFire);
		Add("pot", CkPot07472, new Vector3(s.X + side.X * 1.1f, s.Y + side.Y * 1.1f, s.Z), faceFire);
		Vector3 table = new Vector3(s.X + u.X * 2.2f, s.Y + u.Y * 2.2f, s.Z);
		Add("table", InTable07468, table, FaceTo07446(table, s));
		Add("crate", CkCrate07472, new Vector3(s.X + u.X * 2.2f - side.X * 1.6f, s.Y + u.Y * 2.2f - side.Y * 1.6f, s.Z), faceFire + 90f);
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
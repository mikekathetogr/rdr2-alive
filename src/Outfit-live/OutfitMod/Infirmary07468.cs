using System;
using System.Collections.Generic;
using RDR2.Math;

namespace OutfitMod;

// 0.7.468 (Mike 12 Dec 00:50 "make the rest" - the Infirmary from the paid-upgrade list): a new paid camp upgrade,
// "Infirmary" (one tier, $90 from the camp chest, normal upkeep, raid damage + repair). Once built, a tent, a cot and a
// table with medicine bottles, a doctor's books and a lantern stand front-right of your camp fire. Outfit tells Wounds
// where that table is (OutfitMod.v1.InfirmaryAt); with Wounds 0.9.9.103+ the table is a doctor's counter: press N there to
// buy supplies and doctor drugs at the usual prices, without riding to town. Healing speed stays the Medical cot's job.
// Kill switch: Outfit.ini Infirmary=false.
public sealed partial class OutfitScript
{
	private float[] _infAt07468;

	private static readonly string[] InTable07468 = new string[3] { "p_table05x", "p_table01x", "p_table02x" };

	private static readonly string[] InBottle07468 = new string[3] { "p_bottlemedicine01x", "p_bottlemedicine03x", "p_bottlemedicine02x" };

	private static readonly string[] InBottleB07468 = new string[3] { "p_bottlemedicine05x", "p_bottlemedicine06x", "p_bottlemedicine04x" };

	private static readonly string[] InBooks07468 = new string[2] { "p_doctorsbookpile01x", "p_medicalchart02x" };

	private static readonly string[] InCot07468 = new string[3] { "p_cot01x", "p_bedrollopen01x", "p_bedroll01x" };

	private bool InfOn07468()
	{
		return Cfg.UpgEnabled && Cfg.Infirmary && Tier("infirm") > 0;
	}

	private StratSite07466 InfPlan07468(Vector3 s, Vector3 anchor)
	{
		StratSite07466 site = new StratSite07466
		{
			Kind = "inf",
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
		Vector3 tent = new Vector3(s.X + u.X * 2.8f, s.Y + u.Y * 2.8f, s.Z);
		Vector3 cot = new Vector3(s.X + side.X * 1.8f + u.X * 0.8f, s.Y + side.Y * 1.8f + u.Y * 0.8f, s.Z);
		Vector3 b1 = new Vector3(s.X + side.X * 0.3f, s.Y + side.Y * 0.3f, s.Z);
		Vector3 b2 = new Vector3(s.X + side.X * 0.45f + u.X * 0.12f, s.Y + side.Y * 0.45f + u.Y * 0.12f, s.Z);
		Vector3 books = new Vector3(s.X - side.X * 0.3f, s.Y - side.Y * 0.3f, s.Z);
		Add("tent", StTent07466, tent, FaceTo07446(tent, s), onTable: false);
		Add("table", InTable07468, s, faceFire, onTable: false);
		Add("cot", InCot07468, cot, faceFire + 90f, onTable: false);
		Add("bottle", InBottle07468, b1, faceFire, onTable: true);
		Add("bottle", InBottleB07468, b2, faceFire, onTable: true);
		Add("books", InBooks07468, books, faceFire, onTable: true);
		return site;
		void Add(string label, string[] names, Vector3 at, float head, bool onTable)
		{
			StratProp07466 p = new StratProp07466
			{
				Label = label,
				Names = names,
				At = at,
				Head = head,
				OnTable = onTable
			};
			StratNextModel07466(p);
			site.Props.Add(p);
		}
	}

	// Kept in a field so the bus call never touches the prop list.
	private void InfPublishTick07468()
	{
		float[] at = null;
		if (InfOn07468() && _strat07466.TryGetValue("inf", out var site) && site.Table != 0)
		{
			at = new float[3] { site.Center.X, site.Center.Y, float.IsNaN(site.TableTop) ? (site.Anchor.Z + 1f) : (site.TableTop + 0.2f) };
		}
		if ((at == null) != (_infAt07468 == null))
		{
			Log.Info("[INFIRMARY] " + ((at != null) ? ("doctor's counter up at " + at[0].ToString("0.0") + "," + at[1].ToString("0.0") + " (Wounds 0.9.9.103+ sells there on N)") : "counter down (away / not built / switched off)"));
		}
		_infAt07468 = at;
	}

	private float[] InfirmaryAtApi07468()
	{
		return _infAt07468;
	}

	private void InfirmaryBusUp07468()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("OutfitMod.v1.InfirmaryAt", Cfg.Infirmary ? new Func<float[]>(InfirmaryAtApi07468) : null);
		}
		catch (Exception ex)
		{
			Log.Error("[INFIRMARY] bus: " + ex.Message);
		}
	}
}
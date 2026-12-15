using System;
using System.Collections.Generic;
using RDR2.Math;

namespace OutfitMod;

// 0.7.473 (Mike 12 Dec 00:50 "make the rest" - Corral from the paid-upgrade list): a new paid camp upgrade, "Corral"
// (2 tiers, $70 base, normal upkeep, raid damage + repair). Today, when a man's horse dies while he rides with you he goes
// on foot until he is back at camp. With a corral, after ~45 s a spare horse from the corral is sent: he gets a new
// horse near you and rides on. Tier 1 = 2 spares a day, tier 2 = 4 (count resets each day). The free new horse at camp
// is unchanged. At camp: fence, hay, feed and a bucket, left-behind of the wagon. Kill switch: Outfit.ini Corral=false.
public sealed partial class OutfitScript
{
	private readonly Dictionary<string, int> _corralLost07473 = new Dictionary<string, int>();

	private int _corralUsed07473;

	private static readonly string[] CoFence07473 = new string[4] { "p_fence02ax", "p_fence04ax", "p_fence01ax", "p_fence06ax" };

	private static readonly string[] CoHay07473 = new string[3] { "p_haybale01x", "p_haybale03x", "p_haybale04x" };

	private static readonly string[] CoFeed07473 = new string[3] { "p_feedbags01x", "p_feedbag01x", "p_feedbags02x" };

	private static readonly string[] CoBucket07473 = new string[3] { "p_bucket01x", "p_bucket02x", "p_bucket03x" };

	private bool CorralOn07473()
	{
		return Cfg.UpgEnabled && Cfg.Corral && Cfg.PosseHorsesEnabled && Tier("corral") > 0;
	}

	private int CorralSpares07473()
	{
		return CorralOn07473() ? (Cfg.CorralSparesPerTier * Tier("corral")) : 0;
	}

	private void CorralDay07473()
	{
		if (_corralUsed07473 > 0)
		{
			Log.Info("[CORRAL] new day - spare horses back to " + CorralSpares07473() + " (" + _corralUsed07473 + " used yesterday)");
		}
		_corralUsed07473 = 0;
	}

	// Called from PosseHorseFoot before the horse decision: a man on foot because his horse died gets a corral spare.
	private void CorralSpareCheck07473(Follower f, int now)
	{
		if (f?.M == null)
		{
			return;
		}
		string id = f.M.Id ?? f.M.Name ?? "";
		if (!f.M.HorseLost)
		{
			_corralLost07473.Remove(id);
			return;
		}
		if (!_corralLost07473.TryGetValue(id, out var since))
		{
			_corralLost07473[id] = now;
			return;
		}
		if (!CorralOn07473() || now - since < Cfg.CorralSpareDelaySec * 1000)
		{
			return;
		}
		int left = CorralSpares07473() - _corralUsed07473;
		if (left <= 0)
		{
			return;
		}
		_corralUsed07473++;
		_corralLost07473.Remove(id);
		f.M.HorseLost = false;
		f.M.HorseModel = PosseHorse.Next(f.M.HorseModel, HorsePool());
		Store.Dirty();
		Say("A spare horse from the corral for " + f.M.Name + ".");
		Log.Info("[CORRAL] spare horse for " + f.M.Name + " (" + f.M.HorseModel + "), " + (left - 1) + " spares left today");
	}

	private StratSite07466 CorralPlan07473(Vector3 s, Vector3 anchor)
	{
		StratSite07466 site = new StratSite07466
		{
			Kind = "corral",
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
		float along = FaceTo07446(s, anchor) + 90f;
		Add("fence", CoFence07473, new Vector3(s.X + u.X * 2.5f - side.X * 1.6f, s.Y + u.Y * 2.5f - side.Y * 1.6f, s.Z), along);
		Add("fence", CoFence07473, new Vector3(s.X + u.X * 2.5f + side.X * 1.6f, s.Y + u.Y * 2.5f + side.Y * 1.6f, s.Z), along);
		Add("hay", CoHay07473, new Vector3(s.X + side.X * 1.5f, s.Y + side.Y * 1.5f, s.Z), along);
		Add("feed", CoFeed07473, new Vector3(s.X - side.X * 1.5f, s.Y - side.Y * 1.5f, s.Z), along);
		Add("bucket", CoBucket07473, new Vector3(s.X - u.X * 0.8f, s.Y - u.Y * 0.8f, s.Z), along);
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
using System;
using System.Linq;
using RDR2;

namespace OutfitMod;

// 0.7.496 (Mike 12 Dec 20:41 Q10: "it says just now the laramies overrun my camp. how is this possible. i think 2 are alive
// but wriggling and i submitted to the law, did that triger it?" - yes): a live gang raid hit his camp, he gave up to the LAW
// 8 s later, the ceasefire settled the raid on paper with 0 defenders (his camp men were standing right there but weren't
// "home" members) and he lost cash and purse.
//  - Giving up to the law with lawmen at hand no longer settles a gang raid: the raiders pull back when the law turns up,
//    the raid is called off, nobody wins or loses.
//  - Any other ceasefire (you went down) still settles it on paper, but every one of your men alive in camp counts as a
//    defender, and raiders already down / tied don't count (they never did).
// Log [RAIDCEASE]. Kill switch: Outfit.ini RaidLawCeasefireFix=false.
public sealed partial class OutfitScript
{
	private int _raidPresent07496;

	private bool CampRaidCeasefire07496(CampRaidRun run)
	{
		_raidPresent07496 = 0;
		if (!Cfg.RaidLawCeasefireFix07496 || run == null)
		{
			return false;
		}
		int present = 0;
		bool lawNear = false;
		try
		{
			foreach (Ped p in World.GetAllPeds())
			{
				int h = p?.Handle ?? 0;
				if (h == 0 || h == Player || !N.Exists(h) || N.IsDead(h))
				{
					continue;
				}
				if (IsOurMan(h) || _campMen.Contains(h))
				{
					if (Dist2D(N.Coords(h), CampCenter) < Cfg.CampRaidFledM)
					{
						present++;
					}
				}
				else if (!lawNear && Dist(N.Coords(h), PPos) < 80f && IsLawman(h))
				{
					lawNear = true;
				}
			}
		}
		catch
		{
		}
		bool lawSurrender = false;
		try
		{
			lawSurrender = _cfFn != null && _cfFn() && lawNear;
		}
		catch
		{
		}
		if (!lawSurrender)
		{
			_raidPresent07496 = present;
			return false;
		}
		int up = 0;
		foreach (int m in run.Men)
		{
			_raiders.Remove(m);
			if (!N.Exists(m) || N.IsDead(m) || Bound(m))
			{
				continue;
			}
			up++;
			try
			{
				if (N.IsInCombatWith(m, Player))
				{
					N.ClearTasks(m);
				}
			}
			catch
			{
			}
			Release(m);
		}
		int down = run.Men.Count - up;
		if (down > 0)
		{
			Spend(run.Gang, (float)down * Cfg.CampRaidRaiderCostPts);
		}
		_campRaid = null;
		CampRaidCalmEnd(Now);
		Log.Info("[RAIDCEASE] you gave up to the law with lawmen here - " + up + " " + run.Gang + " raiders pull back, raid called off (no paper fight; " + down + " of theirs down, " + present + " of your men in camp)");
		Report("The " + Cfg.FactionName(run.Gang) + " pulled back from your camp when the law showed up. Nothing was taken.");
		Store.Dirty();
		return true;
	}
}

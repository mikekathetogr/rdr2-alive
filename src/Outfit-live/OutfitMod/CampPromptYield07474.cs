using System;
using RDR2;
using RDR2.Math;

namespace OutfitMod;

// 0.7.474 (Mike 12 Dec 01:30, Q12: "i cant pick them up because the menu shows up and overtakes everythig"): the camp menu
// prompt showed anywhere inside the camp radius, on top of the vanilla pick-up prompt, so guns lying in camp could not be
// picked up. Now at your own camp it only shows within CampPromptNearM (6 m) of the camp fire, and it steps aside while a
// gun / pick-up or a body is within CampPromptYieldM (2.5 m) of you. Kill switch: Outfit.ini CampPromptYield=false.
public sealed partial class OutfitScript
{
	private int _cpyNext07474;

	private bool _cpyBusy07474;

	private bool _cpyLogged07474;

	private bool CampPromptHidden07474(CampScope sc)
	{
		if (!Cfg.CampPromptYield)
		{
			return false;
		}
		Vector3 me = PPos;
		if (sc == CampScope.Full && Store.Data.CampSet && Dist2D(me, CampCenter) > Cfg.CampPromptNearM && !NearHouse())
		{
			return true;
		}
		int now = Game.GameTime;
		if (now >= _cpyNext07474)
		{
			_cpyNext07474 = now + 1000;
			_cpyBusy07474 = SomethingToPickUp07474(me);
		}
		if (_cpyBusy07474 && !_cpyLogged07474)
		{
			_cpyLogged07474 = true;
			Log.Info("[CAMPPROMPT] camp menu prompt steps aside: a gun, pick-up or body is in reach (0.7.474)");
		}
		return _cpyBusy07474;
	}

	private bool SomethingToPickUp07474(Vector3 me)
	{
		float r = Cfg.CampPromptYieldM;
		try
		{
			foreach (Ped p in World.GetAllPeds())
			{
				int h = p.Handle;
				if (h != 0 && h != Player && N.IsHuman(h) && N.IsDead(h) && Dist(N.Coords(h), me) <= r)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		try
		{
			foreach (Prop pr in World.GetAllObjects())
			{
				int h2 = pr.Handle;
				if (h2 == 0)
				{
					continue;
				}
				Vector3 op = N.Coords(h2);
				if (Dist(op, me) > r)
				{
					continue;
				}
				if (BagGunsResolve(h2, out var _) != null)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}
}
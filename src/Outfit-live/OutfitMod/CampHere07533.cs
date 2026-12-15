using System;
using RDR2.Math;

namespace OutfitMod;

// 0.7.533 (Mike 13 Dec 01:52 Q22: "does sleeping fix the legs? also with upgrades can my guys take care of me?").
// Outfit is master of the camp, so it tells Wounds (master of the body) who is in camp: bus OutfitMod.v1.CampHere
// (Func<int, int>) - for a ped standing in your camp it returns how many of your men are in camp with him, else -1.
// Wounds uses it to knit bones faster at camp and let your men patch you up there. Kill switch: Outfit.ini CampHereBus=false.
public sealed partial class OutfitScript
{
	private bool _campHerePub07533;

	private int CampHereApi07533(int ped)
	{
		try
		{
			if (!Store.Data.CampSet || ped == 0 || !N.Exists(ped))
			{
				return -1;
			}
			if (Dist2D(N.Coords(ped), CampCenter) > Cfg.CampUseM)
			{
				return -1;
			}
			return _campCareSet.Count;
		}
		catch
		{
			return -1;
		}
	}

	private void CampHereBusTick07533()
	{
		bool want = Cfg.CampHereBus07533;
		if (want == _campHerePub07533)
		{
			return;
		}
		_campHerePub07533 = want;
		try
		{
			AppDomain.CurrentDomain.SetData("OutfitMod.v1.CampHere", want ? new Func<int, int>(CampHereApi07533) : null);
			Log.Info("[CAMPHERE] bus " + (want ? "published" : "withdrawn"));
		}
		catch
		{
		}
	}
}
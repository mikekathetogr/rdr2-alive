using System;
using RDR2;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.91 (Mike 22:15 "does food help in my wounds system any way"): it didn't - Wounds only listened for a hunger mod
// you don't have. In vanilla, eating fills your HEALTH CORE, so Wounds now reads that core as how well fed you are:
// core 70+ (well fed) -> blood rebuilds 1.5x; core 30-70 -> normal; core under 30 -> 0.75x; core under 10 (starving) -> 0.5x.
// Stew / cooked meat fill the core more than cans in vanilla, so they help more here too. Player only.
// Kill switch: Wounds.ini [Needs] FoodFromHealthCore=false.
public sealed partial class WoundsScript
{
	private int _foodLogAt0991;

	private int _foodLastBand0991 = -1;

	private bool FoodCoreMult0991(out float mult, out float core)
	{
		mult = 1f;
		core = -1f;
		try
		{
			core = Function.Call<int>(0x36731AC041289BB1uL, _player, 0);
		}
		catch
		{
			return false;
		}
		if (core < 0f || core > 100f)
		{
			return false;
		}
		int band;
		if (core >= 70f)
		{
			mult = 1.5f;
			band = 3;
		}
		else if (core >= 30f)
		{
			mult = 1f;
			band = 2;
		}
		else if (core >= 10f)
		{
			mult = 0.75f;
			band = 1;
		}
		else
		{
			mult = 0.5f;
			band = 0;
		}
		if (band != _foodLastBand0991 && Now - _foodLogAt0991 > 5000)
		{
			_foodLastBand0991 = band;
			_foodLogAt0991 = Now;
			Log.Info("[FOOD] health core " + core.ToString("0") + " -> blood regen x" + mult.ToString("0.00") + " (" + ((band == 3) ? "well fed" : ((band == 2) ? "fed" : ((band == 1) ? "hungry" : "starving"))) + ")");
		}
		return true;
	}
}
using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.89 (Mike 22:12 "shouldnt i be able to loot hp stuff from bodies" - yes 22:13). Wounds already gave supplies every
// Nth body (3rd = bandage, 6th = disinfectant ...), which is easy to miss. Now every body you loot rolls on its own:
// bandage 30%, disinfectant 15%, tourniquet 10%, splint 10%, chest seal 5%; lawmen carry about 1.5x. Vanilla looting is
// untouched - this only adds to your Wounds kit after the game's own loot. Kill switch: Wounds.ini [Supplies] LootRoll=false.
public sealed partial class WoundsScript
{
	private readonly Random _lootRng0989 = new Random();

	private void LootRoll0989(int looted, List<string> got)
	{
		float mult = 1f;
		try
		{
			int grp = Function.Call<int>(0x7DBDD04862D95F04uL, looted);
			if ((uint)grp == CaliberTable.Joaat("REL_COP"))
			{
				mult = 1.5f;
			}
		}
		catch
		{
		}
		Roll0989(TreatKind.Bandage, 0.30f * mult, "bandage", got);
		Roll0989(TreatKind.Disinfect, 0.15f * mult, "disinfectant", got);
		Roll0989(TreatKind.Tourniquet, 0.10f * mult, "tourniquet", got);
		Roll0989(TreatKind.Splint, 0.10f * mult, "splint", got);
		Roll0989(TreatKind.ChestSeal, 0.05f * mult, "chest seal", got);
	}

	private void Roll0989(TreatKind k, float chance, string name, List<string> got)
	{
		if (Sup.Own(k) >= Cfg.MaxCarry)
		{
			return;
		}
		if (_lootRng0989.NextDouble() < (double)chance)
		{
			Sup.Count[k] = Sup.Own(k) + 1;
			got.Add(name);
		}
	}
}
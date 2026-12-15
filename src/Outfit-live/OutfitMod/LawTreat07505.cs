using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.505 (Mike 12 Dec 21:46: "the cops protected me during the last fight ... also i healed them but got no goodwill from
// valentine is this intented"): treating a lawman only ever gave the line "You treated a lawman." - nothing else. Now a LIVING
// lawman you patch up counts like any townsman you help: respect in the district where he lies (TreatRespect, less if you hurt
// him yourself), once per lawman per day, inside the same daily healing cap. Treating a man who is already dead earns nothing
// and says so (tonight the deputy at 21:43:54 had died 2 s before your first bandage). Law heat and bounty are not touched.
// Log [LAWTREAT]. Kill switch: Outfit.ini LawTreatRespect=false.
public sealed partial class OutfitScript
{
	private readonly Dictionary<int, long> _lawTreated07505 = new Dictionary<int, long>();

	private void LawTreatRespect07505(int ped, float scale, bool selfHarm)
	{
		bool dead = false;
		try
		{
			dead = N.IsDead(ped);
		}
		catch
		{
		}
		if (dead)
		{
			Log.Info("[LAWTREAT] ped " + ped + " is already dead - treating him earns nothing");
			Note("That lawman was already gone. Treating the dead earns nothing.");
			return;
		}
		long day = GameMin() / 1440;
		if (_lawTreated07505.TryGetValue(ped, out var d0) && d0 == day)
		{
			Log.Info("[LAWTREAT] ped " + ped + " already counted today");
			return;
		}
		_lawTreated07505[ped] = day;
		if (_lawTreated07505.Count > 128)
		{
			_lawTreated07505.Clear();
		}
		DistrictDef def = null;
		try
		{
			def = Districts.At(N.Coords(ped)) ?? Here;
		}
		catch
		{
			def = Here;
		}
		if (def == null)
		{
			Note("You treated a lawman.");
			return;
		}
		double want = Math.Max(1.0, Math.Round((double)Cfg.TreatRespect * (double)scale * (selfHarm ? 0.5 : 1.0)));
		Store.Data.HealToday.TryGetValue(def.Key, out var tday);
		double gain = Math.Min((double)Cfg.HealRespectCapPerDay - tday, want);
		if (gain < 1.0)
		{
			Log.Info("[LAWTREAT] " + def.Key + ": daily healing respect cap reached");
			Note("You treated a lawman. (" + def.Name + " has seen enough good deeds from you today.)");
			return;
		}
		Store.Data.HealToday[def.Key] = tday + gain;
		RespectChange(def, (int)Math.Round(gain), "patched up a lawman", loud: false);
		Store.Dirty();
		Log.Info("[LAWTREAT] ped " + ped + " treated alive in " + def.Key + ": respect +" + gain.ToString("0") + (selfHarm ? " (you hurt him yourself: half)" : ""));
		Note("You patched up a lawman. " + def.Name + " thinks better of you (respect +" + gain.ToString("0") + ").");
	}
}

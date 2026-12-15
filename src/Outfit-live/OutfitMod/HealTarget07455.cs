using System;
using System.Linq;
using RDR2;
using RDR2.Native;

namespace OutfitMod;

// 0.7.455 (Mike 22:23): "targeting a stranger should let me tell my guys to heal them also." With an F3 target
// picked, holding the Heal row sends your nearest free man to treat THAT person (stranger, captive or your own),
// instead of cycling the heal mode. Never a free enemy who is fighting you - take him first.
public sealed partial class OutfitScript
{
	private string HealTarget07455(int ped)
	{
		string name = _f3tName ?? "him";
		if (ped == 0 || !N.Exists(ped) || N.IsDead(ped) || !N.IsHuman(ped) || ped == Player)
		{
			Say("Nobody there to heal.");
			return "none";
		}
		if (!MedicApiUp)
		{
			Say("Healing needs Wounds running.");
			return "no-wounds";
		}
		bool fighting = false;
		try
		{
			fighting = PED.IS_PED_IN_COMBAT(ped, Player) && !IsHostage(ped);
		}
		catch
		{
		}
		if (fighting)
		{
			Say(name + " is still fighting you. Take him first, then your men will patch him up.");
			Log.Info("[HEALTARGET] refused " + ped + " (" + name + "): in combat with you");
			return "refused-fighting";
		}
		if (_hlRuns.Any((HealRun r) => r.Patient == ped))
		{
			Say("Someone is already seeing to " + name + ".");
			return "already";
		}
		Follower best = null;
		float bd = float.MaxValue;
		foreach (Follower f in _posse)
		{
			if (f == null || f.Ped == 0 || !N.Exists(f.Ped) || N.IsDead(f.Ped) || f.Ped == ped || _hlRuns.Any((HealRun r) => r.F == f))
			{
				continue;
			}
			float d = Dist(N.Coords(f.Ped), N.Coords(ped));
			if (d < bd)
			{
				bd = d;
				best = f;
			}
		}
		if (best == null)
		{
			Say("None of your men is free to heal " + name + ".");
			return "no-medic";
		}
		Log.Info("[HEALTARGET] " + (best.M?.Name ?? "your man") + " sent to " + ped + " (" + name + ") " + bd.ToString("0") + " m (0.7.455)");
		HealStart(best, ped, 0, "your pick", name, Game.GameTime);
		return "sent";
	}
}

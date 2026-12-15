using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

// 0.7.520 (Mike 13 Dec 00:00 Q16 "total reset of my bounties", Q17 "no more law chasing me for no reason ... mind their
// own business"):
//  1) One-time wipe: when Downed 0.1.32 does its one-time law reset (bus KATHETO.LawWipe.v1), our law heat goes to 0 too.
//  2) Self-defence is no crime: a civilian (not a gang man) you hurt who was armed and fighting you first adds no law heat.
//  3) A rat-out (a scared townsman talking) no longer puts heat on you by itself; the law only reacts to crimes against
//     townsfolk or lawmen. Gang fights already never raised heat.
// Log [LAWWIPE] / [LAWSELFDEF] / [LAWRAT]. Kill switch: Outfit.ini LawOnlyRealCrimes=false.
public sealed partial class OutfitScript
{
	private int _lwSeen07520 = int.MinValue;

	private readonly HashSet<int> _lwFoughtYou07520 = new HashSet<int>();

	private void LawWipeTick07520(int now)
	{
		if (!Cfg.LawOnlyRealCrimes07520)
		{
			return;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("KATHETO.LawWipe.v1") is int stamp && stamp != _lwSeen07520)
			{
				_lwSeen07520 = stamp;
				double before = _heat;
				_heat = 0.0;
				Log.Info("[LAWWIPE] one-time law reset from Downed: law heat " + before.ToString("0.0", CultureInfo.InvariantCulture) + " -> 0");
			}
		}
		catch
		{
		}
	}

	// Remember armed civilians who are fighting you, before you hurt them.
	private void LawNoteFighter07520(int h, bool law, string fac)
	{
		if (!Cfg.LawOnlyRealCrimes07520 || law || fac != null || _lwFoughtYou07520.Contains(h))
		{
			return;
		}
		try
		{
			if (N.IsArmed(h) && N.IsInCombatWith(h, Player))
			{
				_lwFoughtYou07520.Add(h);
				if (_lwFoughtYou07520.Count > 300)
				{
					_lwFoughtYou07520.Clear();
				}
			}
		}
		catch
		{
		}
	}

	private bool LawSelfDefence07520(int h, bool law)
	{
		if (!Cfg.LawOnlyRealCrimes07520 || law || !_lwFoughtYou07520.Contains(h))
		{
			return false;
		}
		Log.Info("[LAWSELFDEF] ped " + h + " (" + SafeName(h) + ") was armed and fighting you first - self-defence, no law heat");
		return true;
	}
}

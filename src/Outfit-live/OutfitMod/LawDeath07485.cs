using System;
using System.Globalization;
using RDR2.Math;

namespace OutfitMod;

// 0.7.485 (Mike 12 Dec 20:38: "i vled out respawned and im still wanted bro"): our law heat (41 then 57) survived his deaths,
// so "law ON" put the law straight back on him after the respawn, though vanilla clears wanted on death. And the death check
// missed both deaths that night (no death line in the log), so we also catch the respawn itself: the game clock jumps
// 2+ hours and you land 40 m+ from where you were within 15 s (what a death/respawn does; sleeping doesn't move
// you, and the law won't let you fast travel while wanted). Either way our heat goes to 0. The bounty money stays vanilla.
// Log [LAWDEATH]. Kill switch: Outfit.ini LawClearOnDeath=false.
public sealed partial class OutfitScript
{
	private long _ldLastMin07485 = -1;

	private Vector3 _ldLastPos07485;

	private int _ldLastAt07485;

	private void LawDeathTick07485(int now, bool dead)
	{
		if (!Cfg.LawClearOnDeath)
		{
			return;
		}
		if (dead && !_wasDead)
		{
			LawDeathClear07485("you died");
		}
		long gm = GameMin();
		Vector3 pos = PPos;
		if (_ldLastMin07485 >= 0 && now - _ldLastAt07485 <= 15000)
		{
			long jump = gm - _ldLastMin07485;
			float moved = Dist(pos, _ldLastPos07485);
			if (jump >= 120 && moved >= 40f && !dead)
			{
				LawDeathClear07485("respawn: clock jumped " + jump + " game min and you moved " + moved.ToString("0", CultureInfo.InvariantCulture) + " m");
			}
		}
		_ldLastMin07485 = gm;
		_ldLastPos07485 = pos;
		_ldLastAt07485 = now;
	}

	private void LawDeathClear07485(string why)
	{
		if (_heat <= 0.0)
		{
			Log.Info("[LAWDEATH] " + why + " - no law heat to clear");
			return;
		}
		double before = _heat;
		_heat = 0.0;
		Log.Info("[LAWDEATH] " + why + " - law heat " + before.ToString("0.0", CultureInfo.InvariantCulture) + " -> 0 (vanilla cleared your wanted; the bounty money stays)");
	}
}
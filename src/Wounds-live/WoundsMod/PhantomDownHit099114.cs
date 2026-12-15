using System.Collections.Generic;

namespace WoundsMod;

// 0.9.9.114 (#13, BUG-82, Mike 12 Dec 22:03 "i just fucking stabilised him and he still does bs"): a downed or stabilised man
// got a new "SHOT" foot wound every 15 s with no shooter (range unknown, attacker shooting flag no) - the game's
// health drain on a downed man was read as a fresh hit from the last weapon. A hit on a downed / stabilised NPC
// with no live shooter is now ignored and logged as [PHANTOM]. Kill switch: Wounds.ini [Hits] IgnorePhantomDownHits=false.
public sealed partial class WoundsScript
{
	private readonly Dictionary<int, int> _phantomLog099114 = new Dictionary<int, int>();

	private bool PhantomDownHit099114(int victim, int damager, uint weapon, float dmg, bool fromPoll, DamageKind kind, Patient p)
	{
		if (!Cfg.IgnorePhantomDownHits099114 || p == null)
		{
			return false;
		}
		if (kind == DamageKind.Melee || kind == DamageKind.Animal || kind == DamageKind.Fall || kind == DamageKind.Fire)
		{
			return false;
		}
		bool downed;
		try
		{
			downed = p.Stabilized || IsDowned(victim);
		}
		catch
		{
			return false;
		}
		if (!downed)
		{
			return false;
		}
		bool noShooter = damager == 0 || damager == victim || !N.Exists(damager) || !N.IsPed(damager);
		bool liveShot;
		if (noShooter)
		{
			liveShot = false;
		}
		else if (damager == _player)
		{
			liveShot = Now - _lastShotMs < 1500;
		}
		else
		{
			bool shooting = false;
			try
			{
				shooting = N.IsShooting(damager);
			}
			catch
			{
			}
			liveShot = shooting || !fromPoll;
		}
		if (liveShot)
		{
			return false;
		}
		if (!_phantomLog099114.TryGetValue(victim, out var last) || Now - last > 10000)
		{
			_phantomLog099114[victim] = Now;
			if (_phantomLog099114.Count > 64)
			{
				_phantomLog099114.Clear();
			}
			Log.Info("[PHANTOM] ignored hit on downed ped " + victim + " (dmg " + dmg.ToString("0.0") + ", weapon 0x" + weapon.ToString("X8") + ", " + (noShooter ? "no shooter" : ("shooter " + damager + " not firing")) + ", poll " + (fromPoll ? "yes" : "no") + ") - not a new wound");
		}
		return true;
	}
}

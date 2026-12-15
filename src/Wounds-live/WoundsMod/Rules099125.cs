using System;
using System.Collections.Generic;
using System.Linq;

namespace WoundsMod;

// Stability 14 Dec 2026 (Mike: "ok go for stability"): rule checker, Wounds owns alive/dead.
// Rule: a man Wounds has declared dead (death verdict) stays dead. If the game still has him alive 10 s after the
// verdict, his Wounds card is set to Dead and the engine is told he is dead; logged as [INVARIANT] dead-alive.
// A real revive (CPR) clears the verdict first, so it is never undone. Wounds.ini [Rules] Enabled=false turns it off.
public sealed partial class WoundsScript
{
	private int _rulesAt099125;

	private readonly HashSet<int> _ruleFixed099125 = new HashSet<int>();

	private void RulesTick099125()
	{
		if (!Cfg.Rules099125)
		{
			return;
		}
		int now = Environment.TickCount;
		if (now - _rulesAt099125 < 1000 && now >= _rulesAt099125)
		{
			return;
		}
		_rulesAt099125 = now;
		foreach (KeyValuePair<int, int> kv in _deadFinal.ToList())
		{
			int ped = kv.Key;
			try
			{
				if (!N.Exists(ped))
				{
					_ruleFixed099125.Remove(ped);
					continue;
				}
				if (N.IsDead(ped) || Now - kv.Value < 10000)
				{
					continue;
				}
				Patients.TryGetValue(ped, out var p);
				if (VanillaFistKoNotDead(ped, p))
				{
					// A fist knock-out is not death: clear the stale verdict instead of killing him.
					if (p != null)
					{
						UnstampVanillaKoIfNeeded(p);
					}
					else
					{
						_deadFinal.Remove(ped);
					}
					continue;
				}
				if (p != null && p.State != PatientState.Dead)
				{
					p.State = PatientState.Dead;
				}
				N.SetHealth(ped, 0, 0);
				if (_ruleFixed099125.Add(ped))
				{
					Log.Info("[INVARIANT] dead-alive ped=" + ped + ": death verdict " + (Now - kv.Value) / 1000 + " s ago but the game had him alive - made dead again");
				}
			}
			catch
			{
			}
		}
		if (_ruleFixed099125.Count > 256)
		{
			_ruleFixed099125.Clear();
		}
	}
}

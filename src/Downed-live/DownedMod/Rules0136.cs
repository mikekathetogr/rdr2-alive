using System;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace DownedMod;

// Stability 14 Dec 2026 (Mike: "ok go for stability"): rule checker, Downed owns the law.
// Rule: during a gang fight and for 60 s after the last gang-fight call, your bounty never grows from it - unless you hurt a
// lawman (then the law is real). A late bounty from a witness report is put back and logged as [INVARIANT] gangwar-bounty.
// Downed.ini [Rules] Enabled=false turns it off.
public partial class DownedScript
{
	private int _rulesAt0136;

	private int _ruleLawHurtAt0136;

	private void RulesTick0136()
	{
		if (!Cfg.Rules0136 || !Cfg.GangWarNoBounty0136 || _gwLast0136 == 0)
		{
			return;
		}
		int now = Game.GameTime;
		if (now - _rulesAt0136 < 1000 && now >= _rulesAt0136)
		{
			return;
		}
		_rulesAt0136 = now;
		if (now - _gwLast0136 > 60000 || now < _gwLast0136)
		{
			return;
		}
		int pl = N.PlayerPed();
		if (pl == 0)
		{
			return;
		}
		try
		{
			Vector3 me = N.Coords(pl);
			foreach (Ped p in World.GetAllPeds())
			{
				int h = p?.Handle ?? 0;
				if (h == 0 || h == pl || !_law.Contains(N.RelGroup(h)))
				{
					continue;
				}
				Vector3 at = N.Coords(h);
				if ((at.X - me.X) * (at.X - me.X) + (at.Y - me.Y) * (at.Y - me.Y) > 40000f)
				{
					continue;
				}
				if (ENTITY.HAS_ENTITY_BEEN_DAMAGED_BY_ENTITY(h, pl, true, true))
				{
					if (_ruleLawHurtAt0136 == 0)
					{
						Log.Info("[RULES] you hurt a lawman (ped " + h + ") during the gang fight - that bounty is real and stays");
					}
					_ruleLawHurtAt0136 = now;
				}
			}
		}
		catch
		{
		}
		if (_ruleLawHurtAt0136 != 0 && now - _ruleLawHurtAt0136 < 120000 && now >= _ruleLawHurtAt0136)
		{
			return;
		}
		_ruleLawHurtAt0136 = 0;
		int b = 0;
		try
		{
			b = N.Bounty();
		}
		catch
		{
		}
		if (b > _gwBase0136)
		{
			try
			{
				N.SetBounty(_gwBase0136);
				N.ClearWantedScore();
				N.ClearWantedLevel();
			}
			catch
			{
			}
			Log.Info("[INVARIANT] gangwar-bounty: bounty rose to " + b + "c " + (now - _gwLast0136) / 1000 + " s after a gang fight, no lawman hurt - put back to " + _gwBase0136 + "c");
		}
	}
}

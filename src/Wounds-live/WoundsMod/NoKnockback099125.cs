using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.125 (Mike 14 Dec 02:58 "this guy knocked back when shot in head, and ive seen some of them in general knock back.
// i wanna remove all knockback from the game."): every non-player man within 120 m gets the ragdoll blocking flag for
// bullet impacts, so a hit no longer throws him back. Damage, ammo and death are untouched (a dead man still falls), and
// Wounds' own collapses are scripted, not bullet ragdolls. Player is left alone. Wounds.ini [Reactions] NoKnockback=false
// turns it off and clears the flag.
public sealed partial class WoundsScript
{
	private const int RBF_BULLET_IMPACT_099125 = 1;

	private readonly HashSet<int> _noKnock099125 = new HashSet<int>();

	private int _noKnockAt099125;

	private bool _noKnockLogged099125;

	private void NoKnockbackTick099125()
	{
		int now = Environment.TickCount;
		if (now - _noKnockAt099125 < 750 && now >= _noKnockAt099125)
		{
			return;
		}
		_noKnockAt099125 = now;
		if (!Cfg.NoKnockback099125)
		{
			if (_noKnock099125.Count > 0)
			{
				foreach (int h in _noKnock099125)
				{
					try
					{
						if (ENTITY.DOES_ENTITY_EXIST(h))
						{
							Function.Call(NAT_CLEAR_RAGDOLL_BLOCKING_FLAGS, h, RBF_BULLET_IMPACT_099125);
						}
					}
					catch
					{
					}
				}
				_noKnock099125.Clear();
			}
			return;
		}
		int pl = _player;
		if (pl == 0)
		{
			return;
		}
		RDR2.Math.Vector3 me = ENTITY.GET_ENTITY_COORDS(pl, true, true);
		HashSet<int> seen = new HashSet<int>();
		foreach (Ped p in World.GetAllPeds())
		{
			int h = p?.Handle ?? 0;
			if (h == 0 || h == pl)
			{
				continue;
			}
			try
			{
				if (!PED.IS_PED_HUMAN(h) || ENTITY.IS_ENTITY_DEAD(h))
				{
					continue;
				}
				RDR2.Math.Vector3 at = ENTITY.GET_ENTITY_COORDS(h, true, true);
				float dx = at.X - me.X, dy = at.Y - me.Y;
				if (dx * dx + dy * dy > 14400f)
				{
					continue;
				}
				seen.Add(h);
				if (_noKnock099125.Add(h))
				{
					Function.Call(NAT_SET_RAGDOLL_BLOCKING_FLAGS, h, RBF_BULLET_IMPACT_099125);
				}
			}
			catch
			{
			}
		}
		_noKnock099125.IntersectWith(seen);
		if (!_noKnockLogged099125)
		{
			_noKnockLogged099125 = true;
			Log.Info("[NOKNOCKBACK] on: bullet hits no longer throw men back (" + seen.Count + " men near you) - [Reactions] NoKnockback=false turns it off");
		}
	}
}

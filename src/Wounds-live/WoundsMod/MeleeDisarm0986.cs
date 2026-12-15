using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.86 (Mike 11 Dec 21:40): "shot me before his gun was up, after I threw him down ... if I grab them and I beat them,
// I can't grab their weapon". Patrick Nash (ped 1794) was punched down at 21:40:09, got up with his gun still in hand and
// shot Mike through the head at 21:40:12 while Mike was going for a choke.
// Now: while you are in a fist fight / grapple, an armed man within 2 m who is knocked to the ground (ragdoll) or held by
// you drops the gun in his hand on the ground, with his rounds, once. You can pick it up; he has nothing to shoot you with.
// Friendly men (your crew, anyone who likes you) are never touched. Unarmed hands / holstered guns: nothing changes.
// Kill switch: Wounds.ini [Player] MeleeDisarm=false.
public sealed partial class WoundsScript
{
	private int _mdLastMelee0986;

	private int _mdNext0986;

	private readonly Dictionary<int, int> _mdDone0986 = new Dictionary<int, int>();

	private const uint Unarmed0986 = 0xA2719263u;

	private static readonly uint GroupPistol0988 = CaliberTable.Joaat("GROUP_PISTOL");

	private static readonly uint GroupRevolver0988 = CaliberTable.Joaat("GROUP_REVOLVER");

	private static bool IsSidearm0988(uint w)
	{
		uint g = N.WeaponGroup(w);
		return g == GroupPistol0988 || g == GroupRevolver0988;
	}

	private void MeleeDisarmTick0986(int now)
	{
		if (!Cfg.MeleeDisarm || _player == 0 || now < _mdNext0986)
		{
			return;
		}
		_mdNext0986 = now + 100;
		try
		{
			bool melee = false;
			try
			{
				melee = N.InMelee(_player) || PedInMelee(_player);
			}
			catch
			{
			}
			if (melee)
			{
				_mdLastMelee0986 = now;
			}
			if (_mdLastMelee0986 == 0 || now - _mdLastMelee0986 > 2500)
			{
				return;
			}
			for (int i = 0; i < _near.Count; i++)
			{
				int p = _near[i];
				if (p == 0 || p == _player || i >= _nearD2.Count || _nearD2[i] > 4f || !N.Exists(p) || N.IsDead(p))
				{
					continue;
				}
				if (_mdDone0986.TryGetValue(p, out var at) && now - at < 30000)
				{
					continue;
				}
				bool down = false;
				bool held = false;
				try
				{
					down = PED.IS_PED_RAGDOLL(p);
				}
				catch
				{
				}
				try
				{
					held = N.Grappler(p) == _player;
				}
				catch
				{
				}
				if (!down && !held)
				{
					continue;
				}
				int rel = 255;
				try
				{
					rel = PED.GET_RELATIONSHIP_BETWEEN_PEDS(p, _player);
				}
				catch
				{
				}
				if (rel <= 2)
				{
					continue;
				}
				uint w = 0u;
				try
				{
					w = N.HeldWeapon(p);
				}
				catch
				{
				}
				if (w == 0 || w == Unarmed0986)
				{
					continue;
				}
				// 0.9.9.87 (Mike 22:50): "probably shouldnt drop a revolver that was already on waist, but could drop a long arm".
				// A pistol/revolver only drops if it is physically drawn in his hand. Long arms drop as before.
				if (Cfg.MeleeDisarmKeepHolstered && IsSidearm0988(w))
				{
					int inHand = 0;
					try
					{
						inHand = Function.Call<int>(0x3B390A939AF0B5FCuL, p, 0);
					}
					catch
					{
						inHand = 1;
					}
					if (inHand == 0)
					{
						_mdDone0986[p] = now;
						Log.Info("[MELEEDISARM] ped " + p + " sidearm 0x" + w.ToString("X8") + " is holstered - he keeps it (0.9.9.87)");
						continue;
					}
				}
				_mdDone0986[p] = now;
				int ammo = 0;
				try
				{
					ammo = Math.Max(0, WEAPON.GET_AMMO_IN_PED_WEAPON(p, w));
				}
				catch
				{
				}
				try
				{
					Function.Call(2344713528402755814uL, p, w, 0f, 0.6f, 0f, ammo);
				}
				catch (Exception ex)
				{
					Log.Error("[MELEEDISARM] drop: " + ex.Message);
					continue;
				}
				bool gone = true;
				try
				{
					gone = !WEAPON.HAS_PED_GOT_WEAPON(p, w, 0, p3: false);
				}
				catch
				{
				}
				Log.Info("[MELEEDISARM] ped " + p + " " + (held ? "held by you" : "knocked down by you") + " with gun 0x" + w.ToString("X8") + " in hand - " + (gone ? ("dropped it on the ground with " + ammo + " rounds") : "the game refused the drop (still on him)") + " (0.9.9.86)");
			}
			if (_mdDone0986.Count > 64)
			{
				List<int> old = new List<int>();
				foreach (KeyValuePair<int, int> kv in _mdDone0986)
				{
					if (now - kv.Value > 60000)
					{
						old.Add(kv.Key);
					}
				}
				foreach (int k in old)
				{
					_mdDone0986.Remove(k);
				}
			}
		}
		catch (Exception ex2)
		{
			Log.Dbg("[MELEEDISARM] tick: " + ex2.Message);
		}
	}
}

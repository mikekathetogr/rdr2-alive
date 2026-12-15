using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.90 (Mike 22:15, Bob Ashworth): a round that grazes the skull without reaching the brain left him standing
// for a minute on adrenaline. Real life: a bullet strike to the skull rings the bell - he drops for a few seconds.
// Now: a gun hit that misses the brain (the NONBRAIN verdict) knocks the man down for 3-8 s and the gun in his hand
// falls. He gets up groggy; Wounds' own bleeding / concussion keep working as before. Not the player.
// Kill switch: Wounds.ini [Head] GrazeKnockdown=false.
public sealed partial class WoundsScript
{
	private readonly Dictionary<int, int> _concussKd0990 = new Dictionary<int, int>();

	private readonly Random _concussRng0990 = new Random();

	private void ConcussKdQueue0990(int victim)
	{
		try
		{
			if (!Cfg.GrazeKnockdown0990 || victim == 0 || victim == _player)
			{
				return;
			}
			if (_concussKd0990.Count > 64)
			{
				_concussKd0990.Clear();
			}
			_concussKd0990[victim] = Now + 60;
		}
		catch
		{
		}
	}

	private void ConcussKdTick0990(int now)
	{
		if (_concussKd0990.Count == 0)
		{
			return;
		}
		List<int> due = new List<int>();
		foreach (KeyValuePair<int, int> kv in _concussKd0990)
		{
			if (now - kv.Value >= 0)
			{
				due.Add(kv.Key);
			}
		}
		foreach (int p in due)
		{
			_concussKd0990.Remove(p);
			try
			{
				if (!N.Exists(p) || N.IsDead(p) || p == _player)
				{
					continue;
				}
				if (N.IsHogtied(p) || IsHostage(p) || IsLeftForDead(p) || PED.IS_PED_RAGDOLL(p))
				{
					Log.Info("[CONCUSSKD] ped " + p + " skull graze - already down / held, no extra knockdown");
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
				int ms = 3000 + _concussRng0990.Next(5001);
				N.Ragdoll(p, ms, ms + 300);
				string gun = "no gun in hand";
				if (w != 0 && w != 0xA2719263u)
				{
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
						gun = "dropped gun 0x" + w.ToString("X8");
					}
					catch (Exception ex)
					{
						gun = "drop failed: " + ex.Message;
					}
				}
				Log.Info("[CONCUSSKD] ped " + p + " skull graze (missed the brain) -> knocked down " + ms + " ms, " + gun + " (0.9.9.90)");
			}
			catch (Exception ex2)
			{
				Log.Dbg("[CONCUSSKD] " + ex2.Message);
			}
		}
	}
}
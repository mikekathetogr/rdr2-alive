using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace HostageMod;

// 0.6.149 (Mike 22:08): "the brave ones ... should roll 50% to knock the gun out of my hand and fight, when we get close to
// get them". A man standing with his hands up (not tied, not cuffed, not your hostage) rolls ONCE when you come within 1.6 m:
// brave (hothead, or Nemesis bravery 75+) 50%, ordinary 15%, coward never. On a hit he tenses for ~0.9 s (you see a warning);
// back off past 2.5 m in that moment and he thinks better of it. Otherwise he knocks the gun out of your hand and comes at you
// with his fists - he is no longer surrendered. Kill switch: Hostage.ini [HoldUp] BraveFightBack=false.
internal sealed partial class HoldUp
{
	internal static bool BraveFightBack0149 = true;

	private readonly HashSet<int> _braveRolled0149 = new HashSet<int>();

	private readonly Random _braveRng0149 = new Random();

	private int _braveNext0149;

	private int _bravePed0149;

	private int _braveAt0149;

	private void BraveTick0149(int now, int pl)
	{
		if (!BraveFightBack0149 || now < _braveNext0149)
		{
			return;
		}
		_braveNext0149 = now + 100;
		try
		{
			if (_bravePed0149 != 0)
			{
				BraveResolve0149(now, pl);
				return;
			}
			if (N.IsDead(pl) || PED.IS_PED_ON_MOUNT(pl) || PED.IS_PED_IN_ANY_VEHICLE(pl, false))
			{
				return;
			}
			Vector3 pp = N.Coords(pl);
			foreach (KeyValuePair<int, Sur> kv in _surrendered)
			{
				int ped = kv.Key;
				if (kv.Value.DownCaptive || _braveRolled0149.Contains(ped) || !N.Exists(ped) || N.IsDead(ped))
				{
					continue;
				}
				if (HostageScript.DistTo(ped, pp) > 1.6f)
				{
					continue;
				}
				_braveRolled0149.Add(ped);
				if (_braveRolled0149.Count > 256)
				{
					_braveRolled0149.Clear();
				}
				if (N.IsHogtied(ped) || HostageScript.IsMetalCuffedShared(ped) || IsMyHostage0149(ped))
				{
					continue;
				}
				string temper = ReadTemper(ped);
				int bravery = -1;
				try
				{
					bravery = NemesisBridge.Lookup(ped, pl, now, Cfg)?.Bravery ?? (-1);
				}
				catch
				{
				}
				float chance = (temper == "coward") ? 0f : ((temper == "hothead" || bravery >= GritRules.BraveAdrenalineAt) ? 0.5f : 0.15f);
				double roll = _braveRng0149.NextDouble();
				bool go = roll < (double)chance;
				Log.Info("[BRAVEFIGHT] ped " + ped + " you came close (temper " + temper + ", bravery " + bravery + ") chance " + (int)(chance * 100f) + "% roll " + (int)(roll * 100.0) + " -> " + (go ? "HE TENSES UP" : "stays put"));
				if (go)
				{
					_bravePed0149 = ped;
					_braveAt0149 = now + 900;
					_s.Hint("He's eyeing your gun...");
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Log.Info("[BRAVEFIGHT] " + ex.Message);
		}
	}

	private bool IsMyHostage0149(int ped)
	{
		try
		{
			foreach (Hostage h in _s.List)
			{
				if (h != null && h.Ped == ped)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void BraveResolve0149(int now, int pl)
	{
		int ped = _bravePed0149;
		if (!N.Exists(ped) || N.IsDead(ped) || N.IsHogtied(ped) || IsMyHostage0149(ped) || !_surrendered.ContainsKey(ped))
		{
			_bravePed0149 = 0;
			return;
		}
		if (HostageScript.DistTo(ped, N.Coords(pl)) > 2.5f)
		{
			Log.Info("[BRAVEFIGHT] ped " + ped + " you backed off - he thinks better of it");
			_s.Hint("He thinks better of it.");
			_bravePed0149 = 0;
			return;
		}
		if (now < _braveAt0149)
		{
			return;
		}
		_bravePed0149 = 0;
		bool knocked = false;
		try
		{
			if (N.HasWeaponInHand(pl))
			{
				N.DropWeapon(pl);
				knocked = true;
			}
		}
		catch
		{
		}
		Forget(ped);
		try
		{
			N.SetUnarmed(ped, 2725352035u);
		}
		catch
		{
		}
		try
		{
			N.ClearTasksNow(ped);
			TASK.TASK_COMBAT_PED(ped, pl, 0, 16);
		}
		catch (Exception ex)
		{
			Log.Info("[BRAVEFIGHT] combat task: " + ex.Message);
		}
		_s.Hint(knocked ? "He knocks the gun out of your hand!" : "He goes for you!");
		Log.Info("[BRAVEFIGHT] ped " + ped + " fights back" + (knocked ? " - knocked your gun out of your hand" : "") + ", fists (0.6.149)");
	}
}
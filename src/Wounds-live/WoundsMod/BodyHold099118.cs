using System;
using System.Collections.Generic;
using RDR2.Math;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.118 (Mike Q8: Augustus Tubbs' body vanished 6 s after Wounds gave it back to the game, with Mike 2 m away).
// Wounds is the master of bodies: when a man dies near you, Wounds now holds his body (mission entity) until you are
// 150 m away, or 60 m away with him off screen, then hands it back. At most 8 held at once (oldest let go first).
// Bodies stay lootable and carriable. Kill switch: Wounds.ini [Bodies] HoldNearBodies=false.
public sealed partial class WoundsScript
{
	private readonly List<int> _bodyHold099118 = new List<int>();

	private int _bodyHoldNext099118;

	private void BodyHoldAdd099118(int ped)
	{
		if (!Cfg.HoldNearBodies099118 || ped == 0 || ped == _player || _bodyHold099118.Contains(ped))
		{
			return;
		}
		try
		{
			if (!N.Exists(ped) || Dist(N.Coords(ped), N.Coords(_player)) > 120f)
			{
				return;
			}
			ENTITY.SET_ENTITY_AS_MISSION_ENTITY(ped, true, true);
			_bodyHold099118.Add(ped);
			if (_bodyHold099118.Count > 8)
			{
				int old = _bodyHold099118[0];
				_bodyHold099118.RemoveAt(0);
				BodyLet099118(old, "8 bodies held - oldest let go");
			}
			Log.Info("[BODYHOLD] holding body of ped " + ped + " until you're 150 m away or it's out of sight (" + _bodyHold099118.Count + " held)");
		}
		catch (Exception ex)
		{
			Log.Dbg("body hold: " + ex.Message);
		}
	}

	private void BodyHoldTick099118()
	{
		if (_bodyHold099118.Count == 0 || Now < _bodyHoldNext099118)
		{
			return;
		}
		_bodyHoldNext099118 = Now + 2000;
		Vector3 me;
		try
		{
			me = N.Coords(_player);
		}
		catch
		{
			return;
		}
		for (int i = _bodyHold099118.Count - 1; i >= 0; i--)
		{
			int ped = _bodyHold099118[i];
			try
			{
				if (!N.Exists(ped))
				{
					_bodyHold099118.RemoveAt(i);
					continue;
				}
				float d = Dist(N.Coords(ped), me);
				bool onScreen = ENTITY.IS_ENTITY_ON_SCREEN(ped);
				if (d > 150f || (d > 60f && !onScreen) || !Cfg.HoldNearBodies099118)
				{
					_bodyHold099118.RemoveAt(i);
					BodyLet099118(ped, d.ToString("0") + " m" + (onScreen ? "" : ", out of sight"));
				}
			}
			catch
			{
				_bodyHold099118.RemoveAt(i);
			}
		}
	}

	private void BodyLet099118(int ped, string why)
	{
		try
		{
			if (N.Exists(ped))
			{
				N.NoLongerNeeded(ped);
			}
			Log.Info("[BODYHOLD] body of ped " + ped + " given back to the game (" + why + ")");
		}
		catch
		{
		}
	}
}

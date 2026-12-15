using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;

namespace OutfitMod;

// 0.7.461 (Mike 22:52, report page 8: "shouldnt they have a capacity to their inventory? everything they could carry
// 1 holster 2 shoulders plus 2 more?"): a man looting guns carries at most CrewCarryGuns (5) guns in all, counting the
// guns he already has on him (holster + shoulders) and what he has picked up for the stockpile since he was last at camp.
// The rest stays on the ground. His load empties when he is back at camp / goes home / leaves the posse.
// Kill switch: Outfit.ini CrewCarryGuns=0 (no limit, 0.7.460 behaviour).
public sealed partial class OutfitScript
{
	private readonly Dictionary<string, int> _carry07461 = new Dictionary<string, int>();

	private readonly Dictionary<string, int> _carrySaid07461 = new Dictionary<string, int>();

	private int _carryNext07461;

	private string CarryKey07461(Follower f)
	{
		return f?.M?.Id ?? ("ped" + (f?.Ped ?? 0));
	}

	private int CrewCarryOwn07461(Follower f)
	{
		int own = 0;
		try
		{
			foreach (string v in ArmsStock.Models.Values.Distinct())
			{
				if (CrewGunLoot07452.Rank(v) > 0 && N.HasWeapon(f.Ped, N.Hash2(v)))
				{
					own++;
				}
			}
		}
		catch
		{
		}
		return own;
	}

	internal int CrewCarryLeft07461(Follower f)
	{
		int cap = Cfg.CrewCarryGuns;
		if (cap <= 0 || f == null || f.Ped == 0)
		{
			return int.MaxValue;
		}
		_carry07461.TryGetValue(CarryKey07461(f), out var carried);
		return cap - CrewCarryOwn07461(f) - carried;
	}

	internal void CrewCarryAdd07461(Follower f)
	{
		if (Cfg.CrewCarryGuns <= 0 || f == null)
		{
			return;
		}
		string k = CarryKey07461(f);
		_carry07461.TryGetValue(k, out var c);
		_carry07461[k] = c + 1;
	}

	internal void CrewCarryFullSay07461(Follower f)
	{
		string k = CarryKey07461(f);
		int now = Game.GameTime;
		if (_carrySaid07461.TryGetValue(k, out var at) && now - at < 60000)
		{
			return;
		}
		_carrySaid07461[k] = now;
		_carry07461.TryGetValue(k, out var c);
		Log.Info("[CREWCARRY] " + (f?.M?.Name ?? "?") + " is full: " + CrewCarryOwn07461(f) + " on him + " + c + " carried for camp (cap " + Cfg.CrewCarryGuns + ") - leaves the rest");
		Say((f?.M?.Name ?? "Your man") + " can't carry any more guns - he leaves the rest.");
	}

	// Called once a second from the main tick: empties a man's load once he is at camp or no longer riding with you.
	private void CrewCarryTick07461()
	{
		int now = Game.GameTime;
		if (now < _carryNext07461 || _carry07461.Count == 0)
		{
			return;
		}
		_carryNext07461 = now + 1000;
		bool campSet = Store.Data.CampSet;
		Vector3 camp = new Vector3(Store.Data.CampX, Store.Data.CampY, Store.Data.CampZ);
		foreach (string k in _carry07461.Keys.ToList())
		{
			Follower f = _posse.FirstOrDefault((Follower x) => x != null && CarryKey07461(x) == k);
			bool drop = f == null || f.Ped == 0 || !N.Exists(f.Ped) || N.IsDead(f.Ped);
			if (!drop && campSet)
			{
				try
				{
					drop = Dist(N.Coords(f.Ped), camp) < 30f;
				}
				catch
				{
				}
			}
			if (drop)
			{
				_carry07461.Remove(k);
				Log.Info("[CREWCARRY] " + (f?.M?.Name ?? k) + " unloaded (at camp / left the posse)");
			}
		}
	}
}
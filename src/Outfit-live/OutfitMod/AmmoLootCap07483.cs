using System;
using System.Collections.Generic;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.483 (Mike 12 Dec 07:51 "how would we do it for me as well? without breaking the game" / 07:56 "do it , do everything"):
// when YOU loot a dead man the 0.7.482 ammo count tracked, you get at most the rounds he had left for the guns he fired,
// instead of the vanilla top-up. Only trims the gain from that body: never takes away ammo you already had, never
// touches bodies the mod didn't track (townsfolk, vanilla gangs, mission enemies), shops, prices, crafting or story
// missions. Satchel caps stay vanilla. Kill switch: Outfit.ini AmmoLootCap=false.
public sealed partial class OutfitScript
{
	private readonly Dictionary<uint, int> _alcSnap07483 = new Dictionary<uint, int>();

	private readonly Dictionary<long, int> _alcGiven07483 = new Dictionary<long, int>();

	private int _alcAt07483;

	private void AmmoLootCapTick07483(int now, bool mission)
	{
		if (!Cfg.AmmoReal || !Cfg.AmmoLootCap || Player == 0 || mission || now < _alcAt07483)
		{
			return;
		}
		_alcAt07483 = now + 150;
		if (SafeMission())
		{
			return;
		}
		Vector3 me = PPos;
		HashSet<uint> seenTypes = new HashSet<uint>();
		foreach (KeyValuePair<int, AmmoMan07482> kv in _ammo07482)
		{
			int body = kv.Key;
			AmmoMan07482 a = kv.Value;
			if (a.Crew || a.Left.Count == 0)
			{
				continue;
			}
			try
			{
				if (!N.Exists(body) || !N.IsDead(body))
				{
					continue;
				}
				float d = Dist(N.Coords(body), me);
				if (d > 15f)
				{
					continue;
				}
				foreach (KeyValuePair<uint, int> g in a.Left)
				{
					uint type = WEAPON._GET_AMMO_TYPE_FOR_WEAPON(g.Key);
					if (type == 0 || !seenTypes.Add(type))
					{
						continue;
					}
					int cur = WEAPON.GET_PED_AMMO_BY_TYPE(Player, type);
					if (_alcSnap07483.TryGetValue(type, out var snap) && cur > snap && d <= 3.5f)
					{
						long key = ((long)body << 32) | type;
						_alcGiven07483.TryGetValue(key, out var given);
						int allowed = Math.Max(0, g.Value - given);
						int gain = cur - snap;
						if (gain > allowed)
						{
							WEAPON.SET_PED_AMMO_BY_TYPE(Player, type, snap + allowed);
							Log.Info("[AMMOLOOT] looted body " + body + ": game gave +" + gain + " of ammo type 0x" + type.ToString("X8") + ", he only had " + allowed + " left - you get +" + allowed + " (0.7.483)");
							cur = snap + allowed;
							gain = allowed;
							if (allowed == 0)
							{
								SayOnce0773("ammoloot0|" + body, "His gun was empty - no rounds on him.");
							}
						}
						_alcGiven07483[key] = given + gain;
					}
					_alcSnap07483[type] = cur;
				}
			}
			catch (Exception ex)
			{
				Log.Dbg("[AMMOLOOT] " + ex.Message);
			}
		}
		if (seenTypes.Count == 0 && _alcSnap07483.Count > 0)
		{
			_alcSnap07483.Clear();
		}
	}
}
using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Release
{
	private static readonly Dictionary<int, P4RelState> _st = new Dictionary<int, P4RelState>();

	private static int _next;

	private static int _pruneAt;

	private static int _released;

	private static int _skipped;

	private unsafe static void Consider(NemesisMod self, Ped p, OurRole role, int now)
	{
		if (p == null || !p.Exists() || !P4ReleaseRules.Releasable(role))
		{
			return;
		}
		int handle = p.Handle;
		if (!ENTITY.IS_ENTITY_A_MISSION_ENTITY(handle))
		{
			if (_st.Count > 0)
			{
				_st.Remove(handle);
			}
			return;
		}
		bool flag = p.IsDead || p.IsIncapacitated || p.IsHogtied || TASK.IS_PED_IN_WRITHE(handle) || NemesisMod.LooksKnockedOut(p);
		if (!_st.TryGetValue(handle, out var value))
		{
			if (!flag)
			{
				return;
			}
			value = new P4RelState();
			_st[handle] = value;
		}
		if (!P4ReleaseRules.Step(value, flag, now))
		{
			return;
		}
		if (self._interro != null && self._interro.Ped != null && self._interro.Ped.Exists() && self._interro.Ped.Handle == handle)
		{
			value.Done = false;
			return;
		}
		if (self._interroMemory.ContainsKey(handle))
		{
			value.Done = false;
			return;
		}
		string text = "ped " + handle;
		NemesisRecord nemesisRecord = null;
		try
		{
			nemesisRecord = self.RecordAt(handle);
		}
		catch
		{
		}
		if (nemesisRecord != null)
		{
			text = nemesisRecord.Name + " (ped " + handle + ")";
		}
		if (!NemesisMod.BelongsToUs(handle))
		{
			_skipped++;
			P4Log.Line("[RELEASE] " + text + " (" + role.ToString() + "): down but not the mod's entity any more - nothing to release");
			return;
		}
		int num = handle;
		NemesisMod.ReleaseIfOurs(&num);
		_released++;
		bool flag2 = ENTITY.DOES_ENTITY_EXIST(handle) && ENTITY.IS_ENTITY_A_MISSION_ENTITY(handle);
		string text2 = (p.IsDead ? "dead" : (p.IsHogtied ? "hogtied" : "down"));
		P4Log.Line("[RELEASE] " + text + " (" + role.ToString() + "): " + text2 + " for " + 2500 + " ms - handed back to the game (mission flag " + (flag2 ? "STILL SET" : "cleared") + "); Wounds / Hostage / vanilla carry, hogtie and loot can take him. Not deleted.");
		try
		{
			self.GrudgeLog("RELEASE " + text + ": " + text2 + " - mission flag handed back so carry / hogtie / loot / pickup are vanilla");
		}
		catch
		{
		}
	}

	internal static void Tick(NemesisMod self)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _next < 0)
		{
			return;
		}
		_next = tickCount + 500;
		int gameTime = Game.GameTime;
		foreach (var item in self.OurPeds())
		{
			Consider(self, item.p, item.role, gameTime);
		}
		if (self._worldNemeses.Count > 0)
		{
			List<int> list = new List<int>(self._worldNemeses.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				Consider(self, Entity.FromHandle(list[i]) as Ped, OurRole.WorldNemesis, gameTime);
			}
		}
		if (tickCount - _pruneAt <= 15000 && _st.Count <= 300)
		{
			return;
		}
		_pruneAt = tickCount;
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, P4RelState> item2 in _st)
		{
			if (!ENTITY.DOES_ENTITY_EXIST(item2.Key))
			{
				list2.Add(item2.Key);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			_st.Remove(list2[j]);
		}
	}
}

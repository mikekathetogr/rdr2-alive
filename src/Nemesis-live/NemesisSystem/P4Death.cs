using System;
using System.Collections.Generic;
using System.IO;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Death
{
	private static P4DeathCfg _cfg = new P4DeathCfg();

	private static readonly Dictionary<int, P4DeathState> _st = new Dictionary<int, P4DeathState>();

	private static readonly HashSet<int> _noted = new HashSet<int>();

	private static int _cfgAt = -100000;

	private static int _pruneAt;

	private static string _path;

	private static DateTime _iniStamp;

	private static P4DeathCfg Cfg(int now)
	{
		if (now - _cfgAt < 20000)
		{
			return _cfg;
		}
		_cfgAt = now;
		try
		{
			if (_path == null)
			{
				_path = Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), Path.Combine("enRAGE", "nemesis_phase4.ini"));
			}
			if (File.Exists(_path))
			{
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_path);
				if (lastWriteTimeUtc != _iniStamp)
				{
					_iniStamp = lastWriteTimeUtc;
					_cfg = P4DeathRules.Parse(File.ReadAllLines(_path));
					P4Log.Line("[DEADNEM] settings read from nemesis_phase4.ini: " + (_cfg.Enabled ? "on" : "OFF") + ", confirm " + _cfg.ConfirmMs + " ms");
				}
			}
			else if (_iniStamp != DateTime.MinValue)
			{
				_iniStamp = DateTime.MinValue;
				_cfg = new P4DeathCfg();
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("dead nemesis ini", ex);
		}
		return _cfg;
	}

	private static void Prune(int now)
	{
		if (now - _pruneAt < 10000 && _st.Count < 200)
		{
			return;
		}
		_pruneAt = now;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, P4DeathState> item in _st)
		{
			if (!ENTITY.DOES_ENTITY_EXIST(item.Key))
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			_st.Remove(list[i]);
			_noted.Remove(list[i]);
		}
	}

	internal static int Look(NemesisMod self, Ped p, NemesisRecord rec)
	{
		int gameTime = Game.GameTime;
		P4DeathCfg p4DeathCfg = Cfg(gameTime);
		if (!p4DeathCfg.Enabled || p == null || !p.Exists())
		{
			return 0;
		}
		int handle = p.Handle;
		bool flag = p.IsDead && !p.IsIncapacitated && NemesisMod.LooksKnockedOut__orig(p);
		if (!_st.TryGetValue(handle, out var value))
		{
			if (!flag)
			{
				return 0;
			}
			value = new P4DeathState();
			_st[handle] = value;
		}
		int num = P4DeathRules.Step(value, flag, gameTime, p4DeathCfg.ConfirmMs);
		if (num == 0)
		{
			_st.Remove(handle);
			_noted.Remove(handle);
			return num;
		}
		if (!value.Said)
		{
			value.Said = true;
			string text = ((rec != null) ? rec.Name : "?");
			if (p4DeathCfg.Log)
			{
				P4Log.Line("[DEADNEM] " + text + " (ped " + handle + "): the game has him dead but the cause looks like a knockout (health " + p.Health + ", incapacitated " + p.IsIncapacitated + ", cause " + PED.GET_PED_CAUSE_OF_DEATH(handle) + ") - holding the KO story " + p4DeathCfg.ConfirmMs + " ms to see if he gets up");
			}
		}
		if (num == 2 && _noted.Add(handle))
		{
			string text2 = ((rec != null) ? rec.Name : "?");
			if (p4DeathCfg.Log)
			{
				P4Log.Line("[DEADNEM] " + text2 + " (ped " + handle + "): still dead " + p4DeathCfg.ConfirmMs + " ms later - he is DEAD, not knocked out: no knockout story, no beaten/robbed thread");
			}
			try
			{
				self.GrudgeLog("DEADNEM " + text2 + ": dead, not knocked out (the game kept him dead " + p4DeathCfg.ConfirmMs + " ms) - no KO memory, no beaten/robbed threads");
			}
			catch
			{
			}
		}
		return num;
	}

	internal static bool DeferActive(NemesisMod self)
	{
		Ped activeNemesisPed = self._activeNemesisPed;
		if (activeNemesisPed == null || !activeNemesisPed.Exists())
		{
			return false;
		}
		return Look(self, activeNemesisPed, self.ActiveRecord) == 1;
	}

	internal static List<KeyValuePair<int, NemesisRecord>> HoldWorld(NemesisMod self)
	{
		if (self._worldNemeses.Count == 0)
		{
			return null;
		}
		List<KeyValuePair<int, NemesisRecord>> list = null;
		List<int> list2 = new List<int>(self._worldNemeses.Keys);
		for (int i = 0; i < list2.Count; i++)
		{
			int num = list2[i];
			Ped ped = Entity.FromHandle(num) as Ped;
			if (!(ped == null) && ped.Exists() && self._worldNemeses.TryGetValue(num, out var value) && Look(self, ped, value) == 1)
			{
				if (list == null)
				{
					list = new List<KeyValuePair<int, NemesisRecord>>();
				}
				list.Add(new KeyValuePair<int, NemesisRecord>(num, value));
				self._worldNemeses.Remove(num);
			}
		}
		return list;
	}

	internal static void PutBackWorld(NemesisMod self, List<KeyValuePair<int, NemesisRecord>> held)
	{
		if (held == null)
		{
			return;
		}
		for (int i = 0; i < held.Count; i++)
		{
			if (!self._worldNemeses.ContainsKey(held[i].Key) && ENTITY.DOES_ENTITY_EXIST(held[i].Key))
			{
				self._worldNemeses[held[i].Key] = held[i].Value;
			}
		}
	}

	internal static bool Confirmed(Ped ped)
	{
		if (_st.Count == 0 || ped == null)
		{
			return false;
		}
		if (!_st.TryGetValue(ped.Handle, out var value) || !value.Confirmed)
		{
			return false;
		}
		if (ped.Exists())
		{
			return ped.IsDead;
		}
		return false;
	}

	internal static bool WasConfirmed(int handle)
	{
		if (_st.TryGetValue(handle, out var value))
		{
			return value.Confirmed;
		}
		return false;
	}

	internal static void AfterDeath(NemesisMod self, Ped ped, NemesisRecord rec)
	{
		if (rec == null || rec.IsAlive)
		{
			return;
		}
		int num = 0;
		if (rec.Threads != null)
		{
			long now = self.GameMinutesNow();
			for (int i = 0; i < rec.Threads.Count; i++)
			{
				LifeThread lifeThread = rec.Threads[i];
				if (lifeThread != null && lifeThread.Open)
				{
					self.CloseThread(rec, lifeThread, now, "he died");
					num++;
				}
			}
		}
		bool flag = ped != null && WasConfirmed(ped.Handle);
		if (flag)
		{
			self.NoteOutcome(rec, "killed");
		}
		if (num > 0 || flag)
		{
			P4Log.Line("[DEADNEM] " + rec.Name + " is dead: " + num + " open thread(s) closed" + (flag ? ", outcome 'killed'" : ""));
		}
	}
}

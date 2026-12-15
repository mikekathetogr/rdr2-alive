using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4KillTension
{
	private static P4KillCfg _cfg = new P4KillCfg();

	private static readonly P4KillWindow _win = new P4KillWindow();

	private static readonly HashSet<int> _seen = new HashSet<int>();

	private static bool _primed;

	private static bool _announced;

	private static bool _offSaid;

	private static int _cfgAt = -100000;

	private static int _scanAt = -100000;

	private static int _pendingAt;

	private static float _pending;

	private static int _pendingKills;

	private static string _path;

	private static DateTime _iniStamp;

	private static P4KillCfg Cfg(int now)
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
					_cfg = P4KillRules.Parse(File.ReadAllLines(_path));
					P4Log.Line("[TENSIONKILL] settings read from nemesis_phase4.ini: " + (_cfg.Enabled ? "on" : "OFF") + ", man " + _cfg.Man + ", named " + _cfg.Named + ", lieutenant " + _cfg.Lieutenant + ", captain " + _cfg.Captain + ", town x" + _cfg.TownMult + ", cap " + _cfg.CapPerMin + "/min");
				}
			}
			else if (_iniStamp != DateTime.MinValue)
			{
				_iniStamp = DateTime.MinValue;
				_cfg = new P4KillCfg();
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("kill tension ini", ex);
		}
		return _cfg;
	}

	private static string D(float v)
	{
		return v.ToString("0", CultureInfo.InvariantCulture);
	}

	private static string D1(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private static bool EncounterSide(OurRole r)
	{
		if (r != OurRole.Active && r != OurRole.Crew && r != OurRole.HiredGun && r != OurRole.Camp && r != OurRole.Rival)
		{
			return r == OurRole.Hunter;
		}
		return true;
	}

	internal static void After(NemesisMod m, Ped player, bool fighting, bool hadOurs)
	{
		int gameTime = Game.GameTime;
		P4KillCfg p4KillCfg = Cfg(gameTime);
		if (!p4KillCfg.Enabled || !m.Config.TensionEnabled)
		{
			if (!_offSaid)
			{
				_offSaid = true;
				P4Log.Line("[TENSIONKILL] off (" + ((!p4KillCfg.Enabled) ? "nemesis_phase4.ini [TensionKill] Enabled=false" : "[Tension] Enabled=false in NemesisMod.ini") + ") - kills drain / change nothing, the 2.22 rules");
			}
			_pending = 0f;
			_pendingKills = 0;
			_primed = false;
			return;
		}
		if (_offSaid)
		{
			_offSaid = false;
			P4Log.Line("[TENSIONKILL] on again");
		}
		if (!m._tensionRestored || player == null)
		{
			return;
		}
		if (!_announced)
		{
			_announced = true;
			P4Log.Line("[TENSIONKILL] on: a confirmed kill of a rival-gang man by you or your crew adds tension - man " + D(p4KillCfg.Man) + ", named " + D(p4KillCfg.Named) + ", lieutenant " + D(p4KillCfg.Lieutenant) + ", captain " + D(p4KillCfg.Captain) + "; x" + p4KillCfg.TownMult.ToString("0.##", CultureInfo.InvariantCulture) + " in a town; encounter men x" + p4KillCfg.EncounterMult.ToString("0.##", CultureInfo.InvariantCulture) + "; at most " + D(p4KillCfg.CapPerMin) + " a minute. Fights with strangers still drain it.");
		}
		bool tensionFighting = m._tensionFighting;
		bool flag = fighting && !tensionFighting;
		if (gameTime - _scanAt >= 500)
		{
			_scanAt = gameTime;
			try
			{
				Scan(m, player, p4KillCfg, gameTime);
			}
			catch (Exception ex)
			{
				P4Log.Err("kill scan", ex);
			}
		}
		if (!(_pending > 0f))
		{
			return;
		}
		bool flag2 = gameTime - _pendingAt > 90000;
		if (!tensionFighting || flag || flag2)
		{
			float tension = m.Tension;
			float fireLevel = m.FireLevel;
			float num = (m.Tension = P4KillRules.Apply(p4KillCfg, tension, fireLevel, _pending));
			try
			{
				m.TensionWhy = m.TensionWhy + ", kills +" + D1(num - tension);
			}
			catch
			{
			}
			try
			{
				m.Mark("kills");
			}
			catch
			{
			}
			if (p4KillCfg.Log)
			{
				P4Log.Line("[TENSIONKILL] " + _pendingKills + " kill" + ((_pendingKills == 1) ? "" : "s") + " landed" + (flag ? (" (the fight is over" + (hadOurs ? ", after the encounter clamp" : "") + ")") : (flag2 ? " (the fight went on 90 s)" : "")) + ": tension " + D1(tension) + " -> " + D1(num) + " (fires at " + D(fireLevel) + ")" + ((num < tension + _pending - 0.05f) ? (" - held at " + p4KillCfg.CeilingMult.ToString("0.##", CultureInfo.InvariantCulture) + " x the fire level") : ""));
			}
			try
			{
				m.GrudgeLog("TENSION kills +" + D1(num - tension) + ": " + D1(tension) + " -> " + D1(num) + " (fires at " + D(fireLevel) + ")");
			}
			catch
			{
			}
			_pending = 0f;
			_pendingKills = 0;
		}
	}

	private static void Scan(NemesisMod m, Ped player, P4KillCfg c, int now)
	{
		List<Ped> list = NemesisMod.PedsAround(player);
		if (list == null)
		{
			return;
		}
		if (_seen.Count > 600)
		{
			_seen.Clear();
			_primed = false;
		}
		Func<int, bool> isMember = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") as Func<int, bool>;
		int handle = player.Handle;
		bool primed = _primed;
		_primed = true;
		for (int i = 0; i < list.Count; i++)
		{
			Ped ped = list[i];
			if (ped == null || !ped.Exists() || !ped.IsDead)
			{
				continue;
			}
			int handle2 = ped.Handle;
			if (!_seen.Contains(handle2) && !NemesisMod.LooksKnockedOut(ped))
			{
				_seen.Add(handle2);
				if (primed)
				{
					Judge(m, player, ped, handle2, handle, isMember, c, now);
				}
			}
		}
	}

	private static void Judge(NemesisMod m, Ped player, Ped p, int h, int me, Func<int, bool> isMember, P4KillCfg c, int now)
	{
		Gang gang = Gangs.ShownFor((uint)p.Model.Hash);
		if (gang == null || m.IsLawman(p) || (isMember != null && SafeMember(isMember, h)) || p.Position.DistanceTo(player.Position) > c.RangeM)
		{
			return;
		}
		int num = PED.GET_PED_SOURCE_OF_DEATH(h);
		string text = null;
		if (num == me)
		{
			text = "you";
		}
		else if (num != 0 && ((isMember != null && SafeMember(isMember, num)) || m.IsCompanionKiller(num)))
		{
			text = "your crew";
		}
		else if (num == 0 && ENTITY.HAS_ENTITY_BEEN_DAMAGED_BY_ENTITY(h, me, p2: true, p3: true))
		{
			text = "you";
		}
		if (text == null)
		{
			return;
		}
		if (MISC.GET_MISSION_FLAG())
		{
			if (c.Log)
			{
				P4Log.Line("[TENSIONKILL] skipped a kill by " + text + " of a " + gang.Name + " man: a story mission is running - the game's own scene");
			}
			return;
		}
		NemesisRecord nemesisRecord = m.RecordAt(h);
		P4KillInput p4KillInput = new P4KillInput();
		p4KillInput.Named = nemesisRecord != null;
		p4KillInput.Rank = nemesisRecord?.Rank ?? 0;
		string text2 = m.TownAt(p.Position) ?? m._currentTown;
		p4KillInput.InTown = text2 != null;
		OurRole r = m.RoleOf(h);
		p4KillInput.EncounterSide = EncounterSide(r);
		float num2 = P4KillRules.Points(c, p4KillInput);
		float num3 = _win.Take(c, now, num2);
		string text3 = ((nemesisRecord != null) ? (nemesisRecord.FullName ?? nemesisRecord.Name) : ("a " + gang.Name + " man"));
		string text4 = text3 + " (" + gang.Name + ", " + P4KillRules.Tier(p4KillInput) + (p4KillInput.EncounterSide ? ", one of the fight's own men" : "") + ", " + ((text2 != null) ? text2 : "out in the wild") + ")";
		if (num3 <= 0f)
		{
			if (c.Log)
			{
				P4Log.Line("[TENSIONKILL] kill by " + text + " of " + text4 + ": +0 - already " + D(_win.Sum(now)) + " of the " + D(c.CapPerMin) + " a minute cap");
			}
			return;
		}
		if (_pending <= 0f)
		{
			_pendingAt = now;
		}
		_pending += num3;
		_pendingKills++;
		if (c.Log)
		{
			P4Log.Line("[TENSIONKILL] kill by " + text + " of " + text4 + ": +" + D1(num3) + (_win.LastCapped ? (" (cut from " + D1(num2) + " by the " + D(c.CapPerMin) + "/min cap)") : "") + (m._tensionFighting ? " - banked until the fight is over" : "") + " | tension now " + D1(m.Tension) + ", fires at " + D(m.FireLevel));
		}
	}

	private static bool SafeMember(Func<int, bool> f, int h)
	{
		try
		{
			return f(h);
		}
		catch
		{
			return false;
		}
	}
}

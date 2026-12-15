using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Spot
{
	private static P4SpotCfg _cfg = new P4SpotCfg();

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static readonly Dictionary<int, Blip> _rat = new Dictionary<int, Blip>();

	private static readonly HashSet<int> _eyeSaid = new HashSet<int>();

	internal static int Guards = -1;

	internal static bool Intel;

	internal static float Radius;

	internal static string Last = "";

	private static int _gAt = -100000;

	[SpecialName]
	internal static P4SpotCfg get_Cfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 20000)
		{
			_at = tickCount;
			try
			{
				string path = Path.Combine(Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE"), "nemesis_phase4.ini");
				if (File.Exists(path))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
					if (lastWriteTimeUtc != _stamp)
					{
						_stamp = lastWriteTimeUtc;
						_cfg = P4SpotRules.Parse(File.ReadAllLines(path));
						P4Log.Line("[SPOT] settings read: guard gate " + _cfg.GuardGate + ", intel range " + _cfg.IntelRange + " x" + _cfg.IntelMult.ToString("0.##") + ", rat blips " + _cfg.RatBlips);
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4SpotCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("spot ini", ex);
			}
		}
		return _cfg;
	}

	internal static int GuardsNow(NemesisMod mod)
	{
		int tickCount = Environment.TickCount;
		if (Guards >= 0 && tickCount - _gAt < 2000)
		{
			return Guards;
		}
		_gAt = tickCount;
		try
		{
			Guards = P4CrewThreat.CountCrew(mod, get_Cfg().GuardM);
		}
		catch
		{
			Guards = 0;
		}
		return Guards;
	}

	internal static float SquadRadius(NemesisMod mod, float baseM, out bool allowed)
	{
		P4SpotCfg cfg = get_Cfg();
		string gang = null;
		try
		{
			if (mod.ActiveRecord != null)
			{
				gang = mod.ActiveRecord.Gang;
			}
		}
		catch
		{
		}
		bool intel = false;
		try
		{
			intel = P4Rats.HasComing(gang, mod.GameMinutesNow(), cfg.IntelKeepGameMin);
		}
		catch
		{
		}
		int guards = ((!cfg.GuardGate) ? 1 : GuardsNow(mod));
		allowed = P4SpotRules.BlipsAllowed(cfg, guards);
		Intel = intel;
		Radius = P4SpotRules.Radius(cfg, baseM, intel);
		return Radius;
	}

	internal static void EyeLog(string what, float d)
	{
		Last = "[SPOT] " + what + " at " + d.ToString("0") + " m - no guards with you, no blip: keep your eyes open";
		P4Log.Line(Last);
	}

	internal static void RatTick(NemesisMod mod)
	{
		P4SpotCfg cfg = get_Cfg();
		bool ratBlips = cfg.RatBlips;
		try
		{
			ratBlips &= P4Rats.get_Cfg().Enabled;
		}
		catch
		{
			ratBlips = false;
		}
		if (!ratBlips)
		{
			DropAll();
			return;
		}
		Ped character = Game.Player.Character;
		if (character == null || !character.Exists())
		{
			DropAll();
			return;
		}
		Vector3 position = character.Position;
		bool flag = P4SpotRules.BlipsAllowed(cfg, (!cfg.GuardGate) ? 1 : GuardsNow(mod));
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < P4Rats.Rats.Count; i++)
		{
			P4Rat p4Rat = P4Rats.Rats[i];
			if (!p4Rat.Intel || p4Rat.State != "active" || p4Rat.Side != "enemy")
			{
				continue;
			}
			NemesisRecord nemesisRecord = null;
			for (int j = 0; j < mod.Roster.Count; j++)
			{
				if ((mod.Roster[j].Id ?? mod.Roster[j].Name) == p4Rat.Id)
				{
					nemesisRecord = mod.Roster[j];
					break;
				}
			}
			if (nemesisRecord == null || nemesisRecord.LastHandle == 0 || P4Rats.ChildRec(nemesisRecord))
			{
				continue;
			}
			int lastHandle = nemesisRecord.LastHandle;
			if (!ENTITY.DOES_ENTITY_EXIST(lastHandle) || PED.IS_PED_DEAD_OR_DYING(lastHandle, p1: true))
			{
				continue;
			}
			Ped ped = new Ped(lastHandle);
			if (P4Rats.ChildPed(ped))
			{
				continue;
			}
			try
			{
				if (nemesisRecord.LastHandleModel != 0 && ped.Model.Hash != (int)nemesisRecord.LastHandleModel)
				{
					continue;
				}
			}
			catch
			{
			}
			float num = (ped.Position - position).Length();
			float num2 = P4SpotRules.Radius(cfg, cfg.RatM, intel: true);
			bool flag2 = _rat.ContainsKey(lastHandle);
			if (num <= num2 || (flag2 && num <= num2 + cfg.RatHoldM))
			{
				if (flag)
				{
					hashSet.Add(lastHandle);
					if (flag2)
					{
						continue;
					}
					try
					{
						Blip blip = ped.AddBlip(BlipType.BLIP_STYLE_ENEMY);
						if (blip != null)
						{
							_rat[lastHandle] = blip;
							Last = "[SPOT] your men spotted the rat " + p4Rat.Name + " at " + num.ToString("0") + " m - blip on";
							P4Log.Line(Last);
						}
					}
					catch (Exception ex)
					{
						P4Log.Err("spot rat blip", ex);
					}
				}
				else if (_eyeSaid.Add(lastHandle))
				{
					EyeLog("the rat " + p4Rat.Name, num);
				}
			}
			else
			{
				_eyeSaid.Remove(lastHandle);
			}
		}
		if (cfg.CrewRatBlips)
		{
			try
			{
				P4CrewRatBlips.Tick(mod, cfg, position, hashSet, _rat, _eyeSaid);
			}
			catch (Exception ex2)
			{
				P4Log.Err("spot crew rats", ex2);
			}
		}
		List<int> list = new List<int>(_rat.Keys);
		for (int k = 0; k < list.Count; k++)
		{
			if (hashSet.Contains(list[k]))
			{
				continue;
			}
			Blip blip2 = _rat[list[k]];
			try
			{
				if (blip2 != null && blip2.Exists())
				{
					blip2.Delete();
				}
			}
			catch
			{
			}
			_rat.Remove(list[k]);
		}
	}

	private static void DropAll()
	{
		foreach (KeyValuePair<int, Blip> item in _rat)
		{
			try
			{
				if (item.Value != null && item.Value.Exists())
				{
					item.Value.Delete();
				}
			}
			catch
			{
			}
		}
		_rat.Clear();
	}

	[SpecialName]
	internal static int get_RatBlipCount()
	{
		return _rat.Count;
	}

	internal static bool HasBlip(int h)
	{
		return _rat.ContainsKey(h);
	}
}

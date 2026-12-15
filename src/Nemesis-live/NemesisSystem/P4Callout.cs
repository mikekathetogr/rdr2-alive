using System;
using System.IO;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Callout
{
	private static P4CalloutCfg _cfg = new P4CalloutCfg();

	private static int _cfgAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static int _next;

	private static int _taskedPed;

	private static int _lastTask;

	private static bool _offSaid;

	private static P4CalloutCfg Cfg(int now)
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
				if (lastWriteTimeUtc != _stamp)
				{
					_stamp = lastWriteTimeUtc;
					_cfg = P4CalloutRules.Parse(File.ReadAllLines(_path));
					P4Log.Line("[CALLOUT] settings read from nemesis_phase4.ini: come to you " + (_cfg.ComeToYou ? "on" : "OFF") + ", after " + _cfg.AfterSec + " s, within " + _cfg.MaxM + " m, stop " + _cfg.StopM + " m");
				}
			}
			else if (_stamp != DateTime.MinValue)
			{
				_stamp = DateTime.MinValue;
				_cfg = new P4CalloutCfg();
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("callout ini", ex);
		}
		return _cfg;
	}

	internal static int TaskMen(NemesisMod self, Ped lead)
	{
		int num = 0;
		if (self._followers == null)
		{
			return 0;
		}
		for (int i = 0; i < self._followers.Count; i++)
		{
			Ped ped = self._followers[i];
			if (!(ped == null) && ped.Exists() && P4CalloutRules.ManMayWalk(ped.IsDead, ped.IsIncapacitated, ped.IsHogtied, PED.IS_PED_RAGDOLL(ped.Handle), TASK.IS_PED_IN_WRITHE(ped.Handle), OutfitGang.IsMember(ped.Handle)))
			{
				TASK.TASK_GO_TO_ENTITY(ped.Handle, lead.Handle, -1, 3f, 1.2f, 0f, 0);
				num++;
			}
		}
		return num;
	}

	internal static void Tick(NemesisMod self)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _next < 0)
		{
			return;
		}
		_next = tickCount + 1000;
		P4CalloutCfg p4CalloutCfg = Cfg(tickCount);
		if (!p4CalloutCfg.ComeToYou)
		{
			if (!_offSaid)
			{
				_offSaid = true;
				P4Log.Line("[CALLOUT] off (nemesis_phase4.ini [Callout] ComeToYou=false) - a call-out man waits where he is, the 2.26 rule");
			}
			return;
		}
		NemesisMod.Encounter enc = self._enc;
		if (enc == null || enc.Kind != EncounterKind.Callout)
		{
			_taskedPed = 0;
			return;
		}
		Ped activeNemesisPed = self._activeNemesisPed;
		NemesisRecord activeRecord = self.ActiveRecord;
		if (activeNemesisPed == null || activeRecord == null || !activeNemesisPed.Exists())
		{
			return;
		}
		Ped character = Game.Player.Character;
		if (character == null || !character.Exists())
		{
			return;
		}
		bool leaderUp = !activeNemesisPed.IsDead && !activeNemesisPed.IsIncapacitated && !activeNemesisPed.IsHogtied && !PED.IS_PED_RAGDOLL(activeNemesisPed.Handle) && !TASK.IS_PED_IN_WRITHE(activeNemesisPed.Handle);
		bool playerUp = !character.IsDead;
		float num = activeNemesisPed.Position.DistanceTo(character.Position);
		int gameTime = Game.GameTime;
		if (!P4CalloutRules.Walk(p4CalloutCfg, callout: true, enc.Engaged, enc.Spotted, enc.StandoffUntil, gameTime - enc.Start, num, leaderUp, playerUp))
		{
			return;
		}
		int handle = activeNemesisPed.Handle;
		if (_taskedPed == handle && tickCount - _lastTask < p4CalloutCfg.EverySec * 1000)
		{
			return;
		}
		bool num2 = _taskedPed != handle;
		if (num2)
		{
			TASK.CLEAR_PED_TASKS(handle, p1: true, p2: true);
		}
		TASK.TASK_GO_TO_ENTITY(handle, character.Handle, -1, p4CalloutCfg.StopM, 1.2f, 0f, 0);
		_taskedPed = handle;
		_lastTask = tickCount;
		int num3 = (p4CalloutCfg.MenCome ? TaskMen(self, activeNemesisPed) : 0);
		if (!num2)
		{
			return;
		}
		P4Log.Line("[CALLOUT] " + activeRecord.FullName + " (ped " + handle + ") waited " + (gameTime - enc.Start) / 1000 + " s without seeing you - walking over to you (" + (int)num + " m)" + (p4CalloutCfg.MenCome ? (" with " + num3 + ((num3 == 1) ? " man" : " men")) : " - his men stay ([Callout] MenCome=false)"));
		try
		{
			self.GrudgeLog("CALLOUT " + activeRecord.Name + ": tired of waiting - walking over to you (" + (int)num + " m)");
		}
		catch
		{
		}
	}
}

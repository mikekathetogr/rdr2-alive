using System;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4WitnessTension
{
	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	internal static int Dropped;

	internal static int Passed;

	internal static int LastSeen = -1;

	[SpecialName]
	internal static bool get_On()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 20000)
		{
			_at = tickCount;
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
						_on = P4WitnessTensionRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[WITNESSTENSION] settings read: witness-only gang notoriety " + (_on ? "on" : "OFF"));
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_on = true;
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("witnesstension ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[WITNESSTENSION] a gang only grows angry at kills somebody saw " + (_on ? "on" : "OFF"));
			}
		}
		return _on;
	}

	internal static int CountWitnesses(NemesisMod mod)
	{
		Ped character = Game.Player.Character;
		if (character == null)
		{
			return 1;
		}
		int handle = character.Handle;
		Vector3 position = character.Position;
		int num = 0;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			if (ped == null)
			{
				continue;
			}
			int handle2 = ped.Handle;
			if (handle2 == handle)
			{
				continue;
			}
			float num2 = (ped.Position - position).Length();
			if (!(num2 > 60f))
			{
				bool alive = !ped.IsDead && !PED.IS_PED_DEAD_OR_DYING(handle2, p1: true);
				bool human = PED.IS_PED_HUMAN(handle2);
				bool isCrew = mod.IsCompanionKiller(handle2) || PED.IS_PED_GROUP_MEMBER(handle2, PLAYER.GET_PLAYER_GROUP(PLAYER.PLAYER_ID()), p2: false);
				bool los = num2 > 15f && ENTITY.HAS_ENTITY_CLEAR_LOS_TO_ENTITY(handle2, handle, 17);
				if (P4WitnessTensionRules.IsWitness(alive, human, isPlayer: false, isCrew, num2, los))
				{
					num++;
				}
			}
		}
		return num;
	}

	internal static bool Refuse(NemesisMod mod, Gang g, int amount, string why)
	{
		LastSeen = -1;
		if (!get_On() || !P4WitnessTensionRules.IsKillReason(why))
		{
			return false;
		}
		int num = 1;
		try
		{
			num = CountWitnesses(mod);
		}
		catch (Exception ex)
		{
			P4Log.Err("witnesstension scan", ex);
			num = 1;
		}
		LastSeen = num;
		if (P4WitnessTensionRules.Drop(on: true, why, num))
		{
			Dropped++;
			P4Log.Line("[WITNESSTENSION] nobody saw it: '" + why + "' - " + ((g != null) ? g.Name : "?") + " notoriety +" + amount + " NOT added");
			return true;
		}
		Passed++;
		P4Log.Line("[WITNESSTENSION] seen by " + num + ": '" + why + "' - " + ((g != null) ? g.Name : "?") + " notoriety +" + amount);
		return false;
	}
}

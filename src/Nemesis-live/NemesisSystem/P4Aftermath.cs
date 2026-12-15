using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;

namespace NemesisSystem;

internal static class P4Aftermath
{
	private static P4AftermathCfg _cfg = new P4AftermathCfg();

	private static bool _said;

	private static bool _baselined;

	private static int _at = -1000000;

	private static int _cfgAt = -1000000;

	private static int _scanAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static readonly Dictionary<string, bool> _seen = new Dictionary<string, bool>();

	internal static int Stripped;

	internal static int Kept;

	internal static string LastLine = "none yet";

	[SpecialName]
	internal static P4AftermathCfg get_Cfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _cfgAt >= 20000)
		{
			_cfgAt = tickCount;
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
						_cfg = P4AftermathRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[AFTERMATH1KM] settings read: " + (_cfg.Enabled ? "on" : "OFF") + ", cap " + _cfg.MaxDistM.ToString("0", CultureInfo.InvariantCulture) + " m");
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4AftermathCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("aftermath1km ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[AFTERMATH1KM] aftermath within " + _cfg.MaxDistM.ToString("0", CultureInfo.InvariantCulture) + " m of you " + (_cfg.Enabled ? "on" : "OFF"));
			}
		}
		return _cfg;
	}

	internal static void Scan(NemesisMod mod, Ped player)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _scanAt < 1000)
		{
			return;
		}
		_scanAt = tickCount;
		P4AftermathCfg cfg = get_Cfg();
		if (mod == null || mod.Chronicle == null || mod.Chronicle.Events == null)
		{
			return;
		}
		List<WorldEvent> events = mod.Chronicle.Events;
		if (!_baselined)
		{
			for (int i = 0; i < events.Count; i++)
			{
				if (events[i] != null && events[i].Id != null)
				{
					_seen[events[i].Id] = true;
				}
			}
			_baselined = true;
		}
		else
		{
			if (player == null)
			{
				return;
			}
			Vector3 position = player.Position;
			bool flag = false;
			for (int j = 0; j < events.Count; j++)
			{
				WorldEvent worldEvent = events[j];
				if (worldEvent == null || worldEvent.Id == null || _seen.ContainsKey(worldEvent.Id))
				{
					continue;
				}
				_seen[worldEvent.Id] = true;
				if (worldEvent.HasPos)
				{
					float num = worldEvent.X - position.X;
					float num2 = worldEvent.Y - position.Y;
					float distM = (float)Math.Sqrt(num * num + num2 * num2);
					if (P4AftermathRules.TooFar(cfg.Enabled, cfg.MaxDistM, distM))
					{
						worldEvent.HasPos = false;
						worldEvent.Marked = false;
						worldEvent.AftermathUntil = 0L;
						worldEvent.ForceSurvivors = false;
						Stripped++;
						flag = true;
						LastLine = "stripped " + worldEvent.Kind + " '" + worldEvent.Title + "' " + distM.ToString("0", CultureInfo.InvariantCulture) + " m from you (cap " + cfg.MaxDistM.ToString("0", CultureInfo.InvariantCulture) + " m)";
						P4Log.Line("[AFTERMATH1KM] " + LastLine + " - no battlefield, bodies or marker for it");
					}
					else
					{
						Kept++;
						LastLine = "kept " + worldEvent.Kind + " '" + worldEvent.Title + "' " + distM.ToString("0", CultureInfo.InvariantCulture) + " m from you";
						P4Log.Line("[AFTERMATH1KM] " + LastLine);
					}
				}
			}
			if (flag)
			{
				try
				{
					mod.SaveWorld();
				}
				catch (Exception ex)
				{
					P4Log.Err("aftermath1km save", ex);
				}
			}
		}
	}

	internal static string Status()
	{
		P4AftermathCfg cfg = get_Cfg();
		return (cfg.Enabled ? "on" : "OFF") + ", cap " + cfg.MaxDistM.ToString("0", CultureInfo.InvariantCulture) + " m, stripped " + Stripped + ", kept " + Kept + ", last: " + LastLine;
	}

	internal static string Fake(NemesisMod mod)
	{
		Ped character = Game.Player.Character;
		if (character == null)
		{
			return "no player";
		}
		int num = Stripped + Kept;
		_scanAt = -1000000;
		Scan(mod, character);
		mod.TestWarCard(0, character);
		_scanAt = -1000000;
		Scan(mod, character);
		if (Stripped + Kept == num)
		{
			return "no new aftermath event was made (needs a war near you, see grudges.log 'WAR test'); " + Status();
		}
		return LastLine + " (cap " + get_Cfg().MaxDistM.ToString("0", CultureInfo.InvariantCulture) + " m)";
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;

namespace NemesisSystem;

internal static class P4PoolGuard
{
	private static P4PoolCfg _cfg = new P4PoolCfg();

	private static bool _said;

	private static int _cfgAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static int _cntAt = -1000000;

	private static int _cnt;

	private static string _grantKey;

	private static int _grantUntil;

	private static int _fullUntil;

	private static readonly Dictionary<string, int> _heldBy = new Dictionary<string, int>();

	private static readonly Dictionary<string, int> _logAt = new Dictionary<string, int>();

	internal static int Held;

	internal static int Passed;

	internal static int PassedEngaged;

	internal static int PassedGroup;

	internal static int PassedUnknown;

	internal static int PeakCount;

	internal static string LastLine = "none yet";

	private static string Dir()
	{
		return Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE");
	}

	[SpecialName]
	internal static P4PoolCfg get_Cfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _cfgAt >= 20000)
		{
			_cfgAt = tickCount;
			try
			{
				if (_path == null)
				{
					_path = Path.Combine(Dir(), "nemesis_phase4.ini");
				}
				if (File.Exists(_path))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_path);
					if (lastWriteTimeUtc != _stamp)
					{
						_stamp = lastWriteTimeUtc;
						_cfg = P4PoolRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[POOLGUARD] settings read: " + (_cfg.Enabled ? "on" : "OFF") + ", max " + _cfg.Max);
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4PoolCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("poolguard ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[POOLGUARD] pool guard " + (_cfg.Enabled ? "on" : "OFF") + ", optional spawns held at " + _cfg.Max + " people (game pool " + 150 + ")");
			}
		}
		return _cfg;
	}

	internal static int Count()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _fullUntil < 0)
		{
			return 150;
		}
		if (tickCount - _cntAt >= 500)
		{
			_cntAt = tickCount;
			try
			{
				Ped[] allPeds = World.GetAllPeds();
				_cnt = ((allPeds != null) ? allPeds.Length : 0);
			}
			catch (Exception ex)
			{
				P4Log.Err("poolguard count", ex);
				_cnt = 0;
			}
			if (_cnt > PeakCount)
			{
				PeakCount = _cnt;
			}
		}
		return _cnt;
	}

	internal static int Near(float radius)
	{
		int num = 0;
		try
		{
			Ped character = Game.Player.Character;
			if (character == null || !character.Exists())
			{
				return 0;
			}
			Vector3 position = character.Position;
			Ped[] allPeds = World.GetAllPeds();
			int num2 = 0;
			while (allPeds != null && num2 < allPeds.Length)
			{
				Ped ped = allPeds[num2];
				if (!(ped == null))
				{
					Vector3 position2 = ped.Position;
					float num3 = position2.X - position.X;
					float num4 = position2.Y - position.Y;
					if (num3 * num3 + num4 * num4 <= radius * radius)
					{
						num++;
					}
				}
				num2++;
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("poolguard near", ex);
		}
		return num;
	}

	private static string Owner(Type t)
	{
		while (t != null && t.IsNested && t.Name.StartsWith("<", StringComparison.Ordinal))
		{
			t = t.DeclaringType;
		}
		if (!(t == null))
		{
			return t.Name;
		}
		return "?";
	}

	internal static string Caller()
	{
		try
		{
			StackFrame[] frames = new StackTrace(fNeedFileInfo: false).GetFrames();
			int num = 0;
			while (frames != null && num < frames.Length)
			{
				MethodBase method = frames[num].GetMethod();
				if (!(method == null))
				{
					Type declaringType = method.DeclaringType;
					string text = method.Name;
					if (!(declaringType == typeof(P4PoolGuard)) && !(declaringType == typeof(P4Hooks)))
					{
						if (text == "MoveNext" && declaringType != null && declaringType.Name.StartsWith("<", StringComparison.Ordinal))
						{
							text = declaringType.Name;
						}
						if (text.StartsWith("<", StringComparison.Ordinal))
						{
							int num2 = text.IndexOf('>');
							if (num2 > 1)
							{
								text = text.Substring(1, num2 - 1);
							}
						}
						switch (text)
						{
						default:
							return Owner(declaringType) + "." + text;
						case "SpawnPed":
						case "SpawnPed__orig":
						case "SpawnNemesisPed":
							break;
						}
					}
				}
				num++;
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("poolguard caller", ex);
		}
		return "?";
	}

	private static bool Engaged()
	{
		try
		{
			NemesisMod mod = P4Squad.Mod;
			return mod != null && (mod.ActiveRecord != null || mod._activeNemesisPed != null);
		}
		catch
		{
			return false;
		}
	}

	internal static bool Hold()
	{
		P4PoolCfg cfg = get_Cfg();
		if (!cfg.Enabled)
		{
			return false;
		}
		return Judge(cfg, Count(), Caller(), Engaged(), real: true);
	}

	internal static bool Judge(P4PoolCfg c, int count, string key, bool engaged, bool real)
	{
		int tickCount = Environment.TickCount;
		int num = P4PoolRules.Classify(key);
		bool flag = key == _grantKey && tickCount - _grantUntil < 0;
		if (P4PoolRules.Decide(c.Enabled, count, c.Max, num, engaged, flag) == 0)
		{
			if (real)
			{
				if (num == 1 && count >= c.Max && flag)
				{
					PassedGroup++;
				}
				else if (num != 1 || count < c.Max)
				{
					if (num == 0 && count >= c.Max)
					{
						if (key == "?")
						{
							PassedUnknown++;
						}
						else
						{
							PassedEngaged++;
						}
					}
					else if (engaged && count >= c.Max)
					{
						PassedEngaged++;
					}
				}
				Passed++;
				if (num == 1 && count < c.Max)
				{
					_grantKey = key;
					_grantUntil = tickCount + 4000;
				}
				_cnt++;
			}
			return false;
		}
		if (real)
		{
			Held++;
			_heldBy.TryGetValue(key, out var value);
			_heldBy[key] = value + 1;
			LastLine = key + " held at " + count + " people (max " + c.Max + ")";
			if (!_logAt.TryGetValue(key, out var value2) || tickCount - value2 > 30000)
			{
				_logAt[key] = tickCount;
				P4Log.Line("[POOLGUARD] " + LastLine + " - optional spawn skipped for now, nobody removed (" + Held + " held so far)");
			}
			try
			{
				NemesisMod.SpawnFail = "too many people about (" + count + " loaded, pool guard max " + c.Max + ")";
			}
			catch
			{
			}
		}
		return true;
	}

	internal static string Status()
	{
		P4PoolCfg cfg = get_Cfg();
		string text = "";
		foreach (KeyValuePair<string, int> item in _heldBy)
		{
			text = text + ((text.Length > 0) ? ", " : "") + item.Key + " " + item.Value;
		}
		return "[Spawn] PoolGuard=" + (cfg.Enabled ? "true" : "false") + " PoolGuardMax=" + cfg.Max + " | people loaded " + Count() + " of " + 150 + " (peak " + PeakCount + "), within 100 m of you " + Near(100f) + " | optional spawns held " + Held + ((text.Length > 0) ? (" (" + text + ")") : "") + ", let through " + Passed + " (group finished " + PassedGroup + ", engaged/exempt " + PassedEngaged + ", unknown caller " + PassedUnknown + ") | last: " + LastLine;
	}

	internal static string Test(NemesisMod m, string c, string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (c.StartsWith("poolguard "))
		{
			text = c.Substring(10).Trim();
		}
		P4PoolCfg cfg = get_Cfg();
		if (text == "full")
		{
			_fullUntil = Environment.TickCount + 60000;
			_cntAt = -1000000;
			P4Log.Line("[POOLGUARD-TEST] pretend full pool for 60 s");
			return "PASS poolguard full: for 60 s the guard sees a full pool (" + 150 + ") - ambient Nemesis spawns (town regulars, camp men, patrols, saloon men) are held, encounters never; watch '[POOLGUARD]' in enRAGE\\nemesis_phase4.log or run 'poolguard' for the counters. Guard is " + (cfg.Enabled ? "on" : "OFF - nothing will be held");
		}
		if (text == "test")
		{
			P4PoolCfg c2 = new P4PoolCfg
			{
				Enabled = true,
				Max = cfg.Max
			};
			P4PoolCfg c3 = new P4PoolCfg
			{
				Enabled = false,
				Max = cfg.Max
			};
			int count = 150;
			bool flag = Judge(c2, count, "NemesisMod.TrySpawnRegular", engaged: false, real: false);
			bool flag2 = Judge(c2, count, "NemesisMod.SpawnEncounter", engaged: false, real: false);
			bool flag3 = Judge(c2, count, "?", engaged: false, real: false);
			bool flag4 = Judge(c2, count, "NemesisMod.SpawnTownPresence", engaged: true, real: false);
			bool flag5 = Judge(c2, cfg.Max - 1, "NemesisMod.TrySpawnRegular", engaged: false, real: false);
			bool flag6 = Judge(c3, count, "NemesisMod.TrySpawnRegular", engaged: false, real: false);
			bool flag7 = flag && !flag2 && !flag3 && !flag4 && !flag5 && !flag6;
			string text2 = (flag7 ? "PASS" : "FAIL") + " poolguard test (nobody made): full pool - ambient town regular " + (flag ? "HELD" : "let through") + ", encounter " + (flag2 ? "HELD" : "let through") + ", unknown caller " + (flag3 ? "HELD" : "let through") + ", ambient while a nemesis is out for you " + (flag4 ? "HELD" : "let through") + "; below the max - ambient " + (flag5 ? "HELD" : "let through") + "; switch off - ambient " + (flag6 ? "HELD" : "let through") + " | expected: HELD, let through, let through, let through, let through, let through | live guard is " + (cfg.Enabled ? "on" : "OFF");
			P4Log.Line("[POOLGUARD-TEST] " + text2);
			return text2;
		}
		string text3 = "PASS poolguard: " + Status();
		P4Log.Line("[POOLGUARD-TEST] " + text3);
		return text3;
	}
}

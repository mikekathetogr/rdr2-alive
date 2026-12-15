using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Danger
{
	private static P4DangerCfg _cfg = new P4DangerCfg();

	private static bool _said;

	private static int _at = -1000000;

	private static int _next;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static int _eyeSeq = -1;

	private static readonly Dictionary<int, Blip> _blips = new Dictionary<int, Blip>();

	internal static int Seq;

	internal static int Dots;

	internal static float LastEnterDist = -1f;

	internal static float Nearest = -1f;

	internal static string LastLeader;

	[SpecialName]
	internal static P4DangerCfg get_Cfg()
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
						_cfg = P4DangerRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[DANGER] settings read: " + (_cfg.Enabled ? "on" : "OFF") + ", radius " + _cfg.RadiusM.ToString("0") + " m, hold " + _cfg.HoldM.ToString("0") + " m");
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4DangerCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("danger ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[DANGER] a dispatched hit squad gets red minimap dots when it comes within " + _cfg.RadiusM.ToString("0") + " m: " + (_cfg.Enabled ? "on" : "OFF"));
			}
		}
		return _cfg;
	}

	private static bool Alive(Ped p)
	{
		try
		{
			return p != null && p.Exists() && !p.IsDead && !PED.IS_PED_DEAD_OR_DYING(p.Handle, p1: true);
		}
		catch
		{
			return false;
		}
	}

	private static void Drop(int h, string why)
	{
		if (!_blips.TryGetValue(h, out var value))
		{
			return;
		}
		try
		{
			if (value != null && value.Exists())
			{
				value.Delete();
			}
		}
		catch
		{
		}
		_blips.Remove(h);
	}

	private static void DropAll(string why)
	{
		if (_blips.Count != 0)
		{
			List<int> list = new List<int>(_blips.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				Drop(list[i], why);
			}
			P4Log.Line("[DANGER] dots off (" + why + ")");
		}
	}

	internal static void Tick(NemesisMod mod)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _next < 0)
		{
			return;
		}
		_next = tickCount + 400;
		P4DangerCfg cfg = get_Cfg();
		if (!cfg.Enabled)
		{
			if (_blips.Count > 0)
			{
				DropAll("[Danger] Enabled=false");
			}
			return;
		}
		Ped ped = null;
		try
		{
			ped = Game.Player.Character;
		}
		catch
		{
		}
		if (ped == null || !ped.Exists())
		{
			DropAll("no player");
			return;
		}
		int handle = ped.Handle;
		Vector3 position = ped.Position;
		List<Ped> list = new List<Ped>();
		Ped ped2 = null;
		try
		{
			ped2 = mod._activeNemesisPed;
		}
		catch
		{
		}
		if (ped2 != null)
		{
			list.Add(ped2);
		}
		try
		{
			for (int i = 0; i < mod._followers.Count; i++)
			{
				if (mod._followers[i] != null)
				{
					list.Add(mod._followers[i]);
				}
			}
		}
		catch
		{
		}
		try
		{
			P4Spot.RatTick(mod);
		}
		catch (Exception ex)
		{
			P4Log.Err("spot rats", ex);
		}
		if (list.Count == 0)
		{
			DropAll("no squad out");
			Nearest = -1f;
			return;
		}
		float num = -1f;
		int num2 = 0;
		float num3 = -1f;
		float radiusM = cfg.RadiusM;
		bool allowed = true;
		try
		{
			radiusM = P4Spot.SquadRadius(mod, cfg.RadiusM, out allowed);
		}
		catch (Exception ex2)
		{
			P4Log.Err("spot radius", ex2);
			radiusM = cfg.RadiusM;
			allowed = true;
		}
		if (_blips.Count > 0)
		{
			List<int> list2 = new List<int>(_blips.Keys);
			for (int j = 0; j < list2.Count; j++)
			{
				bool flag = false;
				for (int k = 0; k < list.Count; k++)
				{
					if (list[k] != null && list[k].Handle == list2[j])
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Drop(list2[j], "gone");
				}
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			Ped ped3 = list[l];
			bool flag2 = Alive(ped3);
			int num4 = 0;
			float num5 = 9999f;
			if (flag2)
			{
				num4 = ped3.Handle;
				num5 = (ped3.Position - position).Length();
				if (num < 0f || num5 < num)
				{
					num = num5;
				}
			}
			else
			{
				try
				{
					if (ped3 != null)
					{
						num4 = ped3.Handle;
					}
				}
				catch
				{
				}
			}
			bool flag3 = _blips.ContainsKey(num4);
			bool fightingYou = false;
			bool otherBlip = false;
			if (flag2)
			{
				try
				{
					fightingYou = PED.IS_PED_IN_COMBAT(num4, handle);
				}
				catch
				{
				}
				try
				{
					int num6 = MAP.GET_BLIP_FROM_ENTITY(num4);
					if (num6 != 0)
					{
						otherBlip = !flag3 || !_blips.TryGetValue(num4, out var value) || value == null || value.Handle != num6;
					}
				}
				catch
				{
				}
			}
			string text = P4DangerRules.Decide(flag2, num5, radiusM, cfg.HoldM, flag3, fightingYou, otherBlip);
			if (!allowed)
			{
				if (flag3)
				{
					text = "drop-noguards";
				}
				else if (text == "add")
				{
					text = "none";
					int num7 = 0;
					try
					{
						num7 = ((ped2 != null) ? ped2.Handle : ((list[0] != null) ? list[0].Handle : 0));
					}
					catch
					{
					}
					if (_eyeSeq != num7)
					{
						_eyeSeq = num7;
						P4Spot.EyeLog("a hit squad" + (P4Spot.Intel ? " (your letter warned you)" : ""), num5);
					}
				}
			}
			if (text == "add")
			{
				try
				{
					Blip blip = ped3.AddBlip(BlipType.BLIP_STYLE_ENEMY);
					if (blip != null)
					{
						_blips[num4] = blip;
						num2++;
						Dots++;
						if (num3 < 0f || num5 < num3)
						{
							num3 = num5;
						}
					}
				}
				catch (Exception ex3)
				{
					P4Log.Err("danger blip", ex3);
				}
			}
			else if (text.StartsWith("drop", StringComparison.Ordinal))
			{
				Drop(num4, text);
			}
		}
		Nearest = num;
		if (num2 > 0)
		{
			Seq++;
			LastEnterDist = num3;
			LastLeader = "";
			try
			{
				if (mod.ActiveRecord != null)
				{
					LastLeader = mod.ActiveRecord.FullName;
				}
			}
			catch
			{
			}
			P4Log.Line("[DANGER] " + ((LastLeader.Length > 0) ? (LastLeader + "'s squad") : "a hit squad") + ": " + num2 + " man/men came within " + radiusM.ToString("0") + " m (nearest " + num3.ToString("0") + " m) - red minimap dots on (" + _blips.Count + " now)");
		}
		if (_blips.Count == 0)
		{
			_ = Nearest;
			_ = 0f;
		}
	}
}

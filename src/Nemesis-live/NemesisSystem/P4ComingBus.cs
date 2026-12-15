using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4ComingBus
{
	private static string _text = "";

	private static bool _up;

	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static int _cfgAt = -1000000;

	private static int _reads;

	private static DateTime _stamp = DateTime.MinValue;

	internal static int Builds;

	internal static string Last = "";

	internal static string Read()
	{
		_reads++;
		return _text ?? "";
	}

	private static bool On()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _cfgAt < 20000)
		{
			return _on;
		}
		_cfgAt = tickCount;
		try
		{
			string path = Path.Combine(Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE"), "nemesis_phase4.ini");
			if (File.Exists(path))
			{
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
				if (lastWriteTimeUtc != _stamp)
				{
					_stamp = lastWriteTimeUtc;
					_on = P4ComingRules.Parse(File.ReadAllLines(path));
					P4Log.Line("[CFBUS] settings read: [Bus] ComingForYou=" + (_on ? "true" : "false"));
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
			P4Log.Err("cfbus ini", ex);
		}
		return _on;
	}

	internal static void Tick(NemesisMod mod)
	{
		if (!On())
		{
			if (_up)
			{
				try
				{
					AppDomain.CurrentDomain.SetData("Nemesis.v1.ComingForYou", null);
					AppDomain.CurrentDomain.SetData("Nemesis.v1.ComingForYou.Version", null);
				}
				catch
				{
				}
				_up = false;
				_text = "";
				P4Log.Line("[CFBUS] bus taken down ([Bus] ComingForYou=false)");
			}
			return;
		}
		if (!_up)
		{
			try
			{
				AppDomain.CurrentDomain.SetData("Nemesis.v1.ComingForYou", new Func<string>(Read));
				AppDomain.CurrentDomain.SetData("Nemesis.v1.ComingForYou.Version", "nemesis-comingforyou 1 (2.58): CF|1|<gang>|<distM or -1>|<squadSize, 0=unknown>|<squad|assassin|rat|war|letter|test>, rebuilt <= 1/s");
				_up = true;
				if (!_said)
				{
					_said = true;
					P4Log.Line("[CFBUS] bus published: Nemesis.v1.ComingForYou (nemesis-comingforyou 1 (2.58): CF|1|<gang>|<distM or -1>|<squadSize, 0=unknown>|<squad|assassin|rat|war|letter|test>, rebuilt <= 1/s)");
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("cfbus publish", ex);
			}
		}
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 1000)
		{
			_at = tickCount;
			string text = "";
			try
			{
				text = Build(mod);
			}
			catch (Exception ex2)
			{
				P4Log.Err("cfbus build", ex2);
				text = _text ?? "";
			}
			if (text != _text)
			{
				_text = text;
				Builds++;
				Last = text;
				P4Log.Line("[CFBUS] " + ((text.Length == 0) ? "nothing coming" : text.Replace("\n", " ; ")));
			}
		}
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

	internal static string Build(NemesisMod mod)
	{
		List<string> list = new List<string>();
		Ped ped = null;
		try
		{
			ped = Game.Player.Character;
		}
		catch
		{
		}
		bool flag = ped != null && ped.Exists();
		Vector3 vector = (flag ? ped.Position : default(Vector3));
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
			string kind = null;
			try
			{
				if (mod._enc != null)
				{
					kind = mod._enc.Kind.ToString();
				}
			}
			catch
			{
			}
			bool attack = false;
			try
			{
				attack = NemesisBossHome._attack;
			}
			catch
			{
			}
			string text = P4ComingRules.KindSource(kind, attack, P4CrewThreat.ForceActive());
			NemesisRecord nemesisRecord = null;
			try
			{
				nemesisRecord = mod.ActiveRecord;
			}
			catch
			{
			}
			if (text != null && (nemesisRecord == null || !P4Rats.ChildRec(nemesisRecord)))
			{
				int num = 0;
				float num2 = -1f;
				List<Ped> list2 = new List<Ped>();
				list2.Add(ped2);
				try
				{
					for (int i = 0; i < mod._followers.Count; i++)
					{
						list2.Add(mod._followers[i]);
					}
				}
				catch
				{
				}
				for (int j = 0; j < list2.Count; j++)
				{
					Ped ped3 = list2[j];
					if (!Alive(ped3) || P4Rats.ChildPed(ped3))
					{
						continue;
					}
					num++;
					if (flag)
					{
						float num3 = (ped3.Position - vector).Length();
						if (num2 < 0f || num3 < num2)
						{
							num2 = num3;
						}
					}
				}
				if (num > 0)
				{
					list.Add(P4ComingRules.Line((nemesisRecord != null && nemesisRecord.Gang != null) ? nemesisRecord.Gang : "loner", num2, num, text));
				}
			}
		}
		string text2 = null;
		try
		{
			text2 = P4CrewRatBlips.Text();
		}
		catch
		{
		}
		for (int k = 0; k < P4Rats.Rats.Count; k++)
		{
			P4Rat p4Rat = P4Rats.Rats[k];
			if (!p4Rat.Intel)
			{
				continue;
			}
			float dist = -1f;
			if (p4Rat.Side == "enemy" && p4Rat.State == "active")
			{
				NemesisRecord nemesisRecord2 = null;
				for (int l = 0; l < mod.Roster.Count; l++)
				{
					if ((mod.Roster[l].Id ?? mod.Roster[l].Name) == p4Rat.Id)
					{
						nemesisRecord2 = mod.Roster[l];
						break;
					}
				}
				if (nemesisRecord2 == null || P4Rats.ChildRec(nemesisRecord2))
				{
					continue;
				}
				int lastHandle = nemesisRecord2.LastHandle;
				if (lastHandle != 0 && flag)
				{
					try
					{
						if (ENTITY.DOES_ENTITY_EXIST(lastHandle) && !PED.IS_PED_DEAD_OR_DYING(lastHandle, p1: true))
						{
							Ped ped4 = new Ped(lastHandle);
							if (P4Rats.ChildPed(ped4))
							{
								continue;
							}
							dist = (ped4.Position - vector).Length();
						}
					}
					catch
					{
					}
				}
				list.Add(P4ComingRules.Line(p4Rat.Gang, dist, 1, "rat"));
			}
			else
			{
				if (!P4CrewRatRules.Known(p4Rat.Side, p4Rat.State, p4Rat.Intel))
				{
					continue;
				}
				int num4 = P4CrewRatRules.Handle(text2, p4Rat.Name);
				if (num4 != 0 && flag)
				{
					try
					{
						if (ENTITY.DOES_ENTITY_EXIST(num4) && !PED.IS_PED_DEAD_OR_DYING(num4, p1: true))
						{
							Ped ped5 = new Ped(num4);
							if (P4Rats.ChildPed(ped5))
							{
								continue;
							}
							dist = (ped5.Position - vector).Length();
						}
					}
					catch
					{
					}
				}
				list.Add(P4ComingRules.Line(p4Rat.Handler, dist, 1, "rat"));
			}
		}
		P4ThreatCfg cfg = P4CrewThreat.get_Cfg();
		string text3 = null;
		if (cfg.UseWar && cfg.WarLinkFix)
		{
			try
			{
				text3 = P4WarLink.Text(cfg.WarLinkMirror, out var _, out var _);
			}
			catch
			{
			}
		}
		long now = 0L;
		try
		{
			now = mod.GameMinutesNow();
		}
		catch
		{
		}
		int keepMin = 1440;
		try
		{
			keepMin = P4Spot.get_Cfg().IntelKeepGameMin;
		}
		catch
		{
		}
		Gang[] array = null;
		try
		{
			array = Gangs.All;
		}
		catch
		{
		}
		int num5 = 0;
		while (array != null && num5 < array.Length)
		{
			if (array[num5] != null && array[num5].Id != null)
			{
				if (!string.IsNullOrEmpty(text3) && P4WarLinkRules.WarFromText(text3, array[num5].Id, multFromGangWar2: true, out var _, out var _) >= 0)
				{
					list.Add(P4ComingRules.Line(array[num5].Id, -1f, 0, "war"));
				}
				bool flag2 = false;
				try
				{
					flag2 = P4Rats.HasComing(array[num5].Id, now, keepMin);
				}
				catch
				{
				}
				if (flag2)
				{
					list.Add(P4ComingRules.Line(array[num5].Id, -1f, 0, "letter"));
				}
			}
			num5++;
		}
		return P4ComingRules.Join(list);
	}

	[SpecialName]
	internal static bool get_Up()
	{
		return _up;
	}

	[SpecialName]
	internal static string get_Text()
	{
		return _text ?? "";
	}

	[SpecialName]
	internal static int get_Reads()
	{
		return _reads;
	}
}

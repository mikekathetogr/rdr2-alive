using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Isolation
{
	private static P4IsoCfg _cfg = new P4IsoCfg();

	private static bool _said;

	private static int _at = -1000000;

	private static int _nextTick;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static readonly List<P4IsoPend> _pend = new List<P4IsoPend>();

	internal static int Held;

	internal static int Shown;

	internal static int Delivered;

	internal static int Dropped;

	internal static int TestMode;

	internal static bool TestArrived;

	[SpecialName]
	internal static P4IsoCfg get_Cfg()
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
						_cfg = P4IsolationRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[ISOLATION] settings read: gate " + (_cfg.Gate ? "on" : "OFF") + ", defer to town " + (_cfg.Defer ? "on" : "off") + ", person " + _cfg.PersonM.ToString("0") + " m, defer max " + _cfg.DeferMaxSec + " s");
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4IsoCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("isolation ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[ISOLATION] a 'coming for you' warning needs a messenger: gate " + (_cfg.Gate ? "on" : "OFF") + ", defer to town " + (_cfg.Defer ? "on" : "off"));
			}
		}
		return _cfg;
	}

	[SpecialName]
	internal static int get_PendingCount()
	{
		return _pend.Count;
	}

	internal static void ClearPending()
	{
		_pend.Clear();
	}

	internal static bool Verdict(NemesisMod mod, string gang, out string reason, out float nearest)
	{
		reason = null;
		nearest = -1f;
		if (TestMode == 1)
		{
			nearest = 140f;
			return false;
		}
		if (TestMode == 2)
		{
			reason = "in Valentine";
			return true;
		}
		string text = null;
		try
		{
			text = mod._currentTown;
		}
		catch
		{
		}
		if (!string.IsNullOrEmpty(text))
		{
			reason = "in " + text;
			return true;
		}
		string reason2 = null;
		float nearest2 = -1f;
		int num = -1;
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.WarnMessenger") is Func<string, string> func)
			{
				num = P4IsolationRules.ParseBus(func(gang ?? ""), out reason2, out nearest2);
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("isolation bus", ex);
		}
		switch (num)
		{
		case 1:
			reason = reason2;
			return true;
		case 0:
			nearest = nearest2;
			return false;
		default:
		{
			float crewM = -1f;
			float personM = -1f;
			try
			{
				Scan(mod, gang, out crewM, out personM);
			}
			catch (Exception ex2)
			{
				P4Log.Err("isolation scan", ex2);
			}
			nearest = ((crewM < 0f) ? personM : ((personM < 0f) ? crewM : ((crewM < personM) ? crewM : personM)));
			reason = P4IsolationRules.Messenger(inTown: false, null, crewM, personM, get_Cfg().PersonM);
			return reason != null;
		}
		}
	}

	private static void Scan(NemesisMod mod, string gang, out float crewM, out float personM)
	{
		crewM = -1f;
		personM = -1f;
		Ped character = Game.Player.Character;
		if (character == null)
		{
			return;
		}
		int handle = character.Handle;
		Vector3 position = character.Position;
		int groupId = PLAYER.GET_PLAYER_GROUP(PLAYER.PLAYER_ID());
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
			float num = (ped.Position - position).Length();
			if (num > 200f || ped.IsDead || PED.IS_PED_DEAD_OR_DYING(handle2, p1: true) || !PED.IS_PED_HUMAN(handle2))
			{
				continue;
			}
			bool flag = false;
			try
			{
				flag = mod.IsCompanionKiller(handle2) || PED.IS_PED_GROUP_MEMBER(handle2, groupId, p2: false);
			}
			catch
			{
			}
			if (flag)
			{
				if (crewM < 0f || num < crewM)
				{
					crewM = num;
				}
			}
			else if (!PED.IS_PED_IN_COMBAT(handle2, handle))
			{
				int num2 = 3;
				try
				{
					num2 = PED.GET_RELATIONSHIP_BETWEEN_PEDS(handle2, handle);
				}
				catch
				{
				}
				if (num2 < 4 && (personM < 0f || num < personM))
				{
					personM = num;
				}
			}
		}
	}

	internal static bool HoldSquad(NemesisMod mod, NemesisRecord rec, string title, string body, string why, string key, string gang, string notice)
	{
		P4IsoCfg cfg = get_Cfg();
		if (!cfg.Gate)
		{
			return false;
		}
		string text = title + " | " + body;
		// 1.0.3.5 (#14, BUG-85, Mike 12 Dec 22:05 "why am i on sight with the army and i dont even know it"): a real hit
		// squad is always announced, even when you ride alone. Kill switch: NemesisMod.ini [Calm] AlwaysWarnSquads=false.
		if (NemesisMod.AlwaysWarnSquads1035 && rec != null)
		{
			Shown++;
			string line = "[ISOLATION] squad warning always shown (1.0.3.5): " + text + " | why sent: " + (string.IsNullOrEmpty(why) ? "not given" : why);
			P4Log.Line(line);
			try
			{
				mod.GrudgeLog(line);
			}
			catch
			{
			}
			return false;
		}
		if (Verdict(mod, gang, out var reason, out var nearest))
		{
			Shown++;
			P4Log.Line("[ISOLATION] warning allowed (" + reason + "): " + text);
			return false;
		}
		Held++;
		string text2 = P4IsolationRules.SuppressLine(text, nearest);
		P4Log.Line(text2);
		try
		{
			mod.GrudgeLog(text2);
		}
		catch
		{
		}
		if (cfg.Defer)
		{
			P4IsoPend p4IsoPend = new P4IsoPend();
			p4IsoPend.Kind = 0;
			p4IsoPend.Key = key;
			p4IsoPend.Gang = gang;
			p4IsoPend.Title = title;
			p4IsoPend.Body = body;
			p4IsoPend.Why = why;
			p4IsoPend.Notice = notice;
			p4IsoPend.Text = text;
			p4IsoPend.Rec = rec;
			p4IsoPend.At = Environment.TickCount;
			P4IsolationRules.Add(_pend, p4IsoPend);
			P4Log.Line("[ISOLATION] kept for the next town / company (not older than " + cfg.DeferMaxSec + " s, dropped if the hunters get here first): " + title);
		}
		return true;
	}

	internal static bool HoldNotice(NemesisMod mod, string text)
	{
		if (!P4IsolationRules.IsHeldNotice(text))
		{
			return false;
		}
		P4IsoCfg cfg = get_Cfg();
		if (!cfg.Gate)
		{
			return false;
		}
		if (Verdict(mod, null, out var reason, out var nearest))
		{
			Shown++;
			P4Log.Line("[ISOLATION] notice allowed (" + reason + "): " + text);
			return false;
		}
		Held++;
		string text2 = P4IsolationRules.SuppressLine(text, nearest);
		P4Log.Line(text2);
		try
		{
			mod.GrudgeLog(text2);
		}
		catch
		{
		}
		if (cfg.Defer)
		{
			bool flag = false;
			for (int i = 0; i < _pend.Count; i++)
			{
				if (_pend[i].Kind == 0)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				P4IsoPend p4IsoPend = new P4IsoPend();
				p4IsoPend.Kind = 1;
				p4IsoPend.Key = text;
				p4IsoPend.Text = text;
				p4IsoPend.At = Environment.TickCount;
				P4IsolationRules.Add(_pend, p4IsoPend);
				P4Log.Line("[ISOLATION] kept for the next town / company: " + text);
			}
		}
		return true;
	}

	private static bool Gone(NemesisMod mod, out bool arrived)
	{
		arrived = false;
		Ped character = Game.Player.Character;
		Vector3 vector = ((character != null) ? character.Position : new Vector3(0f, 0f, 0f));
		bool flag = false;
		Ped activeNemesisPed = mod._activeNemesisPed;
		if (activeNemesisPed != null && activeNemesisPed.Exists() && !activeNemesisPed.IsDead)
		{
			flag = true;
			if ((activeNemesisPed.Position - vector).Length() <= get_Cfg().ArriveM)
			{
				arrived = true;
			}
		}
		for (int i = 0; i < mod._followers.Count; i++)
		{
			Ped ped = mod._followers[i];
			if (!(ped == null) && ped.Exists() && !ped.IsDead)
			{
				flag = true;
				if ((ped.Position - vector).Length() <= get_Cfg().ArriveM)
				{
					arrived = true;
				}
			}
		}
		for (int j = 0; j < mod._hunters.Count; j++)
		{
			Ped ped2 = mod._hunters[j];
			if (!(ped2 == null) && ped2.Exists() && !ped2.IsDead)
			{
				flag = true;
				if ((ped2.Position - vector).Length() <= get_Cfg().ArriveM)
				{
					arrived = true;
				}
			}
		}
		return !flag;
	}

	internal static void Tick(NemesisMod mod)
	{
		Tick(mod, force: false);
	}

	internal static void Tick(NemesisMod mod, bool force)
	{
		if (_pend.Count == 0)
		{
			return;
		}
		int tickCount = Environment.TickCount;
		if (!force && tickCount - _nextTick < 0)
		{
			return;
		}
		_nextTick = tickCount + 1000;
		for (int num = _pend.Count - 1; num >= 0; num--)
		{
			P4IsoPend p4IsoPend = _pend[num];
			bool flag = P4IsolationRules.Expired(tickCount, p4IsoPend.At, get_Cfg().DeferMaxSec * 1000);
			bool arrived = false;
			bool flag2 = false;
			if (TestMode != 0)
			{
				arrived = TestArrived;
			}
			else
			{
				try
				{
					flag2 = Gone(mod, out arrived);
				}
				catch (Exception ex)
				{
					P4Log.Err("isolation gone", ex);
				}
			}
			string reason = null;
			float nearest;
			bool messenger = !(flag || arrived || flag2) && Verdict(mod, p4IsoPend.Gang, out reason, out nearest);
			string text = P4IsolationRules.Step(flag, arrived, flag2, messenger);
			if (!(text == "keep"))
			{
				_pend.RemoveAt(num);
				if (text == "deliver")
				{
					Delivered++;
					P4Log.Line("[ISOLATION] delivering the held warning now (" + reason + "): " + p4IsoPend.Text);
					if (TestMode == 0)
					{
						try
						{
							if (p4IsoPend.Kind == 0)
							{
								NemesisHeadsUp.Bus()?.Invoke(new string[5]
								{
									p4IsoPend.Key,
									p4IsoPend.Gang ?? "",
									p4IsoPend.Title,
									p4IsoPend.Body,
									(string.IsNullOrEmpty(p4IsoPend.Why) ? "" : (p4IsoPend.Why + " ")) + "(word has caught up with you)"
								});
								if (!string.IsNullOrEmpty(p4IsoPend.Notice))
								{
									mod.GrudgeNotice__orig(p4IsoPend.Notice);
								}
							}
							else
							{
								mod.GrudgeNotice__orig(p4IsoPend.Text);
							}
						}
						catch (Exception ex2)
						{
							P4Log.Err("isolation deliver", ex2);
						}
					}
				}
				else
				{
					Dropped++;
					P4Log.Line("[ISOLATION] held warning dropped (" + ((text == "drop-arrived") ? "the hunters are already here" : ((text == "drop-gone") ? "they are gone" : "too old")) + "): " + p4IsoPend.Text);
				}
			}
		}
	}
}

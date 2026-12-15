using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4DeathReport
{
	private static P4DrCfg _cfg = new P4DrCfg();

	private static int _cfgAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static bool _said;

	private static readonly List<P4DrSnap> Ring = new List<P4DrSnap>();

	private static int _phase;

	private static int _snapAt = -1000000;

	private static int _deadSince;

	private static int _aliveSince;

	private static int _slowAt = -1000000;

	private static int _subAt = -1000000;

	private static P4DrSnap _death;

	private static P4DrDeath _info;

	private static string _gangPage;

	private static string _districts;

	private static string _gangPageWhy = "not read yet";

	private static string _districtsWhy = "not read yet";

	private static object _woundsSub;

	private static object _hostageSub;

	private static readonly object Lk = new object();

	private static int _playerHandle;

	private static NemesisMod _mod;

	private static string _woundsDied;

	private static int _woundsDiedAt;

	private static readonly List<string> _wounds = new List<string>();

	private static readonly List<int> _woundsAt = new List<int>();

	private static readonly List<string> _hev = new List<string>();

	private static readonly List<int> _hevAt = new List<int>();

	private static readonly List<string> _nev = new List<string>();

	private static readonly List<int> _nevAt = new List<int>();

	private static readonly HashSet<int> _captured = new HashSet<int>();

	private static Array _weps;

	private static readonly List<uint> _wepHash = new List<uint>();

	private static readonly List<string> _wepName = new List<string>();

	internal static int Written;

	internal static string LastPath = "";

	internal static string LastResult = "";

	[SpecialName]
	internal static P4DrCfg get_Cfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _cfgAt < 20000)
		{
			return _cfg;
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
					_cfg = P4DeathReportRules.Parse(File.ReadAllLines(path));
					P4Log.Line("[DEATHREPORT] settings read: [DeathReport] Enabled=" + (_cfg.Enabled ? "true" : "false") + " folder " + _cfg.Folder);
				}
			}
			else if (_stamp != DateTime.MinValue)
			{
				_stamp = DateTime.MinValue;
				_cfg = new P4DrCfg();
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("deathreport ini", ex);
		}
		if (!_said)
		{
			_said = true;
			P4Log.Line("[DEATHREPORT] 2.60 death report " + (_cfg.Enabled ? "on" : "OFF") + " -> " + _cfg.Folder);
		}
		return _cfg;
	}

	private static string Stamp()
	{
		return P4DeathReportRules.Athens(DateTime.UtcNow).ToString("HH:mm:ss", CultureInfo.InvariantCulture);
	}

	private static void Push(List<string> l, List<int> at, string s)
	{
		lock (Lk)
		{
			l.Add(s);
			at.Add(Environment.TickCount);
			while (l.Count > 40)
			{
				l.RemoveAt(0);
				at.RemoveAt(0);
			}
		}
	}

	private static List<string> Since(List<string> l, List<int> at, int fromTick)
	{
		List<string> list = new List<string>();
		lock (Lk)
		{
			for (int i = 0; i < l.Count; i++)
			{
				if (at[i] - fromTick >= 0)
				{
					list.Add(l[i]);
				}
			}
			return list;
		}
	}

	internal static void OnWounds(string kind, int ped, string detail)
	{
		if (ped == 0 || ped != _playerHandle)
		{
			return;
		}
		if (kind == "died")
		{
			lock (Lk)
			{
				_woundsDied = detail;
				_woundsDiedAt = Environment.TickCount;
				return;
			}
		}
		if (kind == "wounded")
		{
			Push(_wounds, _woundsAt, detail ?? "");
		}
	}

	internal static void OnHostage(string kind, int ped, string detail)
	{
		if (ped == 0 || kind == "state")
		{
			return;
		}
		lock (Lk)
		{
			if ((kind == "captured" || kind == "recaptured") && _captured.Count < 200)
			{
				_captured.Add(ped);
			}
		}
		string text = null;
		try
		{
			if (_mod != null)
			{
				text = NameOf(_mod, ped);
			}
		}
		catch
		{
		}
		Push(_hev, _hevAt, Stamp() + " " + kind + ": " + (text ?? ("unnamed man (ped " + ped.ToString(CultureInfo.InvariantCulture) + ")")) + (string.IsNullOrEmpty(detail) ? "" : (" (" + detail + ")")));
	}

	internal static void NoteNotoriety(Gang g, int amount, string why, bool dropped, int seen)
	{
		Push(_nev, _nevAt, Stamp() + " " + ((g != null) ? g.Name : "?") + " +" + amount.ToString(CultureInfo.InvariantCulture) + " '" + why + "' - " + (dropped ? "nobody saw it, NOT added" : ((seen > 0) ? ("seen by " + seen.ToString(CultureInfo.InvariantCulture)) : "added")));
	}

	private static void Subscribe()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _subAt < 5000)
		{
			return;
		}
		_subAt = tickCount;
		object obj = null;
		object obj2 = null;
		try
		{
			obj = AppDomain.CurrentDomain.GetData("WoundsMod.v1.Subscribe");
		}
		catch
		{
		}
		try
		{
			obj2 = AppDomain.CurrentDomain.GetData("HostageMod.v1.Subscribe");
		}
		catch
		{
		}
		if (obj != null && obj != _woundsSub && obj is Action<Action<string, int, string>> action)
		{
			_woundsSub = obj;
			try
			{
				action(OnWounds);
				P4Log.Line("[DEATHREPORT] listening to WoundsMod.v1.Subscribe (player cause of death)");
			}
			catch (Exception ex)
			{
				P4Log.Err("deathreport wounds sub", ex);
			}
		}
		if (obj2 == null || obj2 == _hostageSub || !(obj2 is Action<Action<string, int, string>> action2))
		{
			return;
		}
		_hostageSub = obj2;
		try
		{
			action2(OnHostage);
			P4Log.Line("[DEATHREPORT] listening to HostageMod.v1.Subscribe (captive events)");
		}
		catch (Exception ex2)
		{
			P4Log.Err("deathreport hostage sub", ex2);
		}
	}

	private static object Bus(string k)
	{
		try
		{
			return AppDomain.CurrentDomain.GetData(k);
		}
		catch
		{
			return null;
		}
	}

	private static string NameOf(NemesisMod m, int h)
	{
		try
		{
			NemesisRecord nemesisRecord = m.RecordAt(h);
			if (nemesisRecord != null && !string.IsNullOrEmpty(nemesisRecord.Name))
			{
				return nemesisRecord.Name;
			}
		}
		catch
		{
		}
		try
		{
			if (Bus("OutfitMod.v1.NameOf") is Func<int, string> func)
			{
				string text = func(h);
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static string WeaponName(uint h)
	{
		Weps();
		for (int i = 0; i < _wepHash.Count; i++)
		{
			if (_wepHash[i] == h)
			{
				return _wepName[i];
			}
		}
		if (h != 0)
		{
			return "weapon 0x" + h.ToString("X8", CultureInfo.InvariantCulture);
		}
		return "nothing";
	}

	private static void Weps()
	{
		if (_weps != null)
		{
			return;
		}
		_weps = Enum.GetValues(typeof(eWeapon));
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < _weps.Length; i++)
		{
			object value = _weps.GetValue(i);
			uint item = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			if (hashSet.Add(item))
			{
				_wepHash.Add(item);
				_wepName.Add(value.ToString());
			}
		}
	}

	internal static P4DrSnap Capture(NemesisMod m, bool fresh)
	{
		P4DrSnap p4DrSnap = new P4DrSnap();
		p4DrSnap.Utc = DateTime.UtcNow;
		p4DrSnap.Tick = Environment.TickCount;
		Ped ped = null;
		try
		{
			ped = Game.Player.Character;
		}
		catch
		{
		}
		bool flag = false;
		try
		{
			flag = ped != null && ped.Exists();
		}
		catch
		{
		}
		Vector3 vector = default(Vector3);
		if (flag)
		{
			try
			{
				vector = ped.Position;
				p4DrSnap.X = vector.X;
				p4DrSnap.Y = vector.Y;
				p4DrSnap.Z = vector.Z;
				p4DrSnap.HasPos = true;
				_playerHandle = ped.Handle;
			}
			catch
			{
			}
		}
		try
		{
			p4DrSnap.Place = (p4DrSnap.HasPos ? m.GetZoneName(vector) : "unknown");
		}
		catch
		{
			p4DrSnap.Place = "unknown";
		}
		try
		{
			p4DrSnap.Clock = P4DeathReportRules.GameClock(CLOCK.GET_CLOCK_YEAR(), CLOCK.GET_CLOCK_MONTH(), CLOCK.GET_CLOCK_DAY_OF_MONTH(), CLOCK.GET_CLOCK_HOURS(), CLOCK.GET_CLOCK_MINUTES());
		}
		catch
		{
		}
		try
		{
			p4DrSnap.Cash = MONEY._MONEY_GET_CASH_BALANCE();
			p4DrSnap.CashWhy = ((p4DrSnap.Cash < 0) ? "the game returned a negative balance" : null);
			if (p4DrSnap.Cash < 0)
			{
				p4DrSnap.Cash = -1;
			}
		}
		catch (Exception ex)
		{
			p4DrSnap.CashWhy = "cash read failed: " + ex.Message;
		}
		if (flag)
		{
			try
			{
				Weps();
				int handle = ped.Handle;
				for (int i = 0; i < _wepHash.Count; i++)
				{
					string text = _wepName[i];
					if (!(text == "Unarmed") && WEAPON.HAS_PED_GOT_WEAPON(handle, _wepHash[i], 0, p3: false))
					{
						p4DrSnap.Weapons.Add(text);
					}
				}
				p4DrSnap.WeaponsWhy = null;
				p4DrSnap.Holding = WeaponName(WEAPON._GET_PED_CURRENT_HELD_WEAPON(handle));
			}
			catch (Exception ex2)
			{
				p4DrSnap.WeaponsWhy = "weapon read failed: " + ex2.Message;
			}
		}
		else
		{
			p4DrSnap.WeaponsWhy = "no player ped";
		}
		if (!(Bus("HostageMod.v1.Held") is Func<int, string> func))
		{
			p4DrSnap.HostagesWhy = "Hostage's held list (HostageMod.v1.Held) is not published";
		}
		else
		{
			try
			{
				HashSet<int> hashSet = new HashSet<int>();
				Ped[] allPeds = World.GetAllPeds();
				foreach (Ped ped2 in allPeds)
				{
					if (!(ped2 == null))
					{
						int handle2 = ped2.Handle;
						if (!flag || handle2 != ped.Handle)
						{
							hashSet.Add(handle2);
						}
					}
				}
				lock (Lk)
				{
					foreach (int item in _captured)
					{
						hashSet.Add(item);
					}
				}
				foreach (int item2 in hashSet)
				{
					string text2 = null;
					try
					{
						text2 = func(item2);
					}
					catch
					{
					}
					bool flag2 = P4DeathReportRules.IsCaptiveReason(text2);
					bool flag3 = false;
					if (!flag2)
					{
						try
						{
							flag3 = ENTITY.DOES_ENTITY_EXIST(item2) && P4Bus.OutfitCaptive(item2);
						}
						catch
						{
						}
					}
					if (!flag2 && !flag3)
					{
						continue;
					}
					P4DrPerson p4DrPerson = new P4DrPerson();
					p4DrPerson.Key = item2.ToString(CultureInfo.InvariantCulture);
					p4DrPerson.Handle = item2;
					p4DrPerson.Note = (flag2 ? text2 : "Outfit captive");
					p4DrPerson.Name = NameOf(m, item2) ?? ("unnamed man (ped " + p4DrPerson.Key + ")");
					try
					{
						if (ENTITY.DOES_ENTITY_EXIST(item2) && p4DrSnap.HasPos)
						{
							Vector3 vector2 = ENTITY.GET_ENTITY_COORDS(item2, alive: true, realCoords: true);
							p4DrPerson.Dist = (vector2 - vector).Length();
						}
					}
					catch
					{
					}
					p4DrSnap.Hostages.Add(p4DrPerson);
				}
				p4DrSnap.HostagesWhy = null;
			}
			catch (Exception ex3)
			{
				p4DrSnap.HostagesWhy = "hostage scan failed: " + ex3.Message;
			}
		}
		try
		{
			P4DeathReportRules.ParseCrewHandles((!(Bus("Outfit.v1.CrewHandles") is Func<string> func2)) ? null : func2(), p4DrSnap);
		}
		catch (Exception ex4)
		{
			p4DrSnap.CrewHandlesWhy = "read failed: " + ex4.Message;
		}
		int tickCount = Environment.TickCount;
		if (fresh || tickCount - _slowAt >= get_Cfg().SlowFeedMs)
		{
			_slowAt = tickCount;
			try
			{
				if (!(Bus("OutfitMod.v1.GangPage") is Func<string> func3))
				{
					_gangPage = null;
					_gangPageWhy = "Outfit's YOUR GANG feed (OutfitMod.v1.GangPage) is not published";
				}
				else
				{
					string text3 = func3();
					if (!string.IsNullOrEmpty(text3))
					{
						_gangPage = text3;
					}
					_gangPageWhy = null;
				}
			}
			catch (Exception ex5)
			{
				_gangPageWhy = "read failed: " + ex5.Message;
			}
			try
			{
				_districts = P4Bus.Rows();
				_districtsWhy = null;
			}
			catch (Exception ex6)
			{
				_districtsWhy = "read failed: " + ex6.Message;
			}
		}
		if (_gangPageWhy != null)
		{
			p4DrSnap.CrewWhy = _gangPageWhy;
		}
		else
		{
			P4DeathReportRules.ParseGangPage(_gangPage, p4DrSnap);
		}
		if (_districtsWhy != null)
		{
			p4DrSnap.DistrictsWhy = _districtsWhy;
		}
		else
		{
			P4DeathReportRules.ParseDistricts(_districts, p4DrSnap);
		}
		for (int k = 0; k < p4DrSnap.Crew.Count; k++)
		{
			if (!p4DrSnap.CrewHandles.TryGetValue(p4DrSnap.Crew[k].Name, out var value))
			{
				continue;
			}
			p4DrSnap.Crew[k].Handle = value;
			try
			{
				if (ENTITY.DOES_ENTITY_EXIST(value) && p4DrSnap.HasPos)
				{
					Vector3 vector3 = ENTITY.GET_ENTITY_COORDS(value, alive: true, realCoords: true);
					p4DrSnap.Crew[k].Dist = (vector3 - vector).Length();
				}
			}
			catch
			{
			}
		}
		try
		{
			P4DeathReportRules.ParseWars(P4WarLink.Text(mirror: true, out var source, out var _), source, p4DrSnap);
		}
		catch (Exception ex7)
		{
			p4DrSnap.WarsWhy = "read failed: " + ex7.Message;
		}
		try
		{
			Gang[] all = Gangs.All;
			foreach (Gang gang in all)
			{
				if (gang == null || gang.Id == null)
				{
					continue;
				}
				p4DrSnap.GangNames[gang.Id] = gang.Name ?? gang.Id;
				p4DrSnap.Notoriety[gang.Id] = m.NotorietyOf(gang);
				int num = 0;
				foreach (CampSite item3 in m.SitesHeldBy(gang.Id))
				{
					_ = item3;
					num++;
				}
				p4DrSnap.Camps[gang.Id] = num;
			}
			p4DrSnap.NemWhy = null;
		}
		catch (Exception ex8)
		{
			p4DrSnap.NemWhy = "Nemesis world read failed: " + ex8.Message;
		}
		try
		{
			P4Rats.Find("");
			for (int n = 0; n < P4Rats.Rats.Count; n++)
			{
				P4Rat p4Rat = P4Rats.Rats[n];
				P4DrRat p4DrRat = new P4DrRat();
				p4DrRat.Id = p4Rat.Id ?? "";
				p4DrRat.Name = p4Rat.Name ?? "";
				p4DrRat.Side = p4Rat.Side ?? "";
				p4DrRat.Gang = p4Rat.Gang ?? "";
				p4DrRat.Handler = p4Rat.Handler ?? "";
				p4DrRat.State = p4Rat.State ?? "";
				p4DrRat.Intel = p4Rat.Intel;
				p4DrSnap.Rats.Add(p4DrRat);
			}
			p4DrSnap.RatsWhy = null;
		}
		catch (Exception ex9)
		{
			p4DrSnap.RatsWhy = "rat list read failed: " + ex9.Message;
		}
		return p4DrSnap;
	}

	private static void Fates(P4DrSnap before, P4DrSnap death, P4DrSnap after)
	{
		if (after == null)
		{
			return;
		}
		List<P4DrPerson> list = new List<P4DrPerson>();
		if (before != null)
		{
			list.AddRange(before.Hostages);
		}
		if (death != null)
		{
			list.AddRange(death.Hostages);
		}
		for (int i = 0; i < list.Count; i++)
		{
			P4DrPerson p4DrPerson = list[i];
			bool flag = false;
			for (int j = 0; j < after.Hostages.Count; j++)
			{
				if (after.Hostages[j].Key == p4DrPerson.Key)
				{
					flag = true;
				}
			}
			if (flag || after.Gone.ContainsKey(p4DrPerson.Key))
			{
				continue;
			}
			string value;
			try
			{
				int handle = p4DrPerson.Handle;
				if (!ENTITY.DOES_ENTITY_EXIST(handle))
				{
					value = "gone from the world (despawned or unloaded) - freed, escaped or dead is unknown";
				}
				else if (ENTITY.IS_ENTITY_DEAD(handle))
				{
					value = "DEAD";
				}
				else
				{
					float num = -1f;
					if (after.HasPos)
					{
						num = (ENTITY.GET_ENTITY_COORDS(handle, alive: true, realCoords: true) - new Vector3(after.X, after.Y, after.Z)).Length();
					}
					value = "alive and loose" + ((num >= 0f) ? (", " + ((int)num).ToString(CultureInfo.InvariantCulture) + " m from you") : "") + " - freed or escaped";
				}
			}
			catch
			{
				value = "unknown - his state could not be read";
			}
			after.Gone[p4DrPerson.Key] = value;
		}
	}

	private static P4DrDeath DeathInfo(NemesisMod m, P4DrSnap at, bool test)
	{
		P4DrDeath p4DrDeath = new P4DrDeath();
		p4DrDeath.Test = test;
		p4DrDeath.Utc = at.Utc;
		p4DrDeath.Clock = at.Clock;
		p4DrDeath.Place = at.Place;
		p4DrDeath.X = at.X;
		p4DrDeath.Y = at.Y;
		p4DrDeath.Z = at.Z;
		p4DrDeath.HasPos = at.HasPos;
		Ped ped = null;
		try
		{
			ped = Game.Player.Character;
		}
		catch
		{
		}
		int num = 0;
		try
		{
			num = ped.Handle;
		}
		catch
		{
		}
		if (test)
		{
			p4DrDeath.Killer = "none - TEST, you did not die";
			p4DrDeath.Cause = "none - TEST";
		}
		else
		{
			try
			{
				uint num2 = PED.GET_PED_CAUSE_OF_DEATH(num);
				p4DrDeath.Cause = ((num2 == 0) ? "unknown - the game gave no cause" : WeaponName(num2));
			}
			catch
			{
				p4DrDeath.Cause = "unknown - cause read failed";
			}
			try
			{
				int num3 = PED.GET_PED_SOURCE_OF_DEATH(num);
				if (num3 == 0)
				{
					p4DrDeath.Killer = "unknown - the game names no killer (fall, drowning, animal or bleed-out often leave none)";
				}
				else if (num3 == num)
				{
					p4DrDeath.Killer = "yourself";
				}
				else if (!ENTITY.DOES_ENTITY_EXIST(num3))
				{
					p4DrDeath.Killer = "unknown - the killer no longer exists";
				}
				else if (!ENTITY.IS_ENTITY_A_PED(num3))
				{
					p4DrDeath.Killer = "unknown - not a person (entity " + num3.ToString(CultureInfo.InvariantCulture) + ")";
				}
				else if (!PED.IS_PED_HUMAN(num3))
				{
					p4DrDeath.Killer = "an animal";
				}
				else
				{
					string text = NameOf(m, num3);
					string text2 = null;
					foreach (KeyValuePair<string, int> crewHandle in at.CrewHandles)
					{
						if (crewHandle.Value == num3)
						{
							text = crewHandle.Key;
							text2 = "YOUR crew";
						}
					}
					if (text2 == null)
					{
						try
						{
							Ped ped2 = Entity.FromHandle(num3) as Ped;
							Gang gang = ((ped2 == null) ? null : m.FactionOfPed(ped2));
							if (gang != null)
							{
								text2 = gang.Name;
							}
						}
						catch
						{
						}
					}
					float num4 = -1f;
					try
					{
						num4 = (ENTITY.GET_ENTITY_COORDS(num3, alive: true, realCoords: true) - new Vector3(at.X, at.Y, at.Z)).Length();
					}
					catch
					{
					}
					p4DrDeath.Killer = (text ?? "an unnamed man") + " (" + (text2 ?? "no known gang") + ")" + ((num4 >= 0f) ? (", " + ((int)num4).ToString(CultureInfo.InvariantCulture) + " m away") : "");
				}
			}
			catch
			{
				p4DrDeath.Killer = "unknown - killer read failed";
			}
			lock (Lk)
			{
				if (_woundsDied != null && Environment.TickCount - _woundsDiedAt < 20000)
				{
					p4DrDeath.WoundsCause = _woundsDied;
				}
			}
		}
		int fromTick = Environment.TickCount - get_Cfg().BaselineMs - 5000;
		List<string> list = Since(_wounds, _woundsAt, fromTick);
		for (int i = ((list.Count > 4) ? (list.Count - 4) : 0); i < list.Count; i++)
		{
			p4DrDeath.RecentWounds.Add(list[i]);
		}
		p4DrDeath.NotorietyEvents.AddRange(Since(_nev, _nevAt, fromTick));
		List<string> list2 = Since(_hev, _hevAt, fromTick);
		for (int j = 0; j < list2.Count; j++)
		{
			p4DrDeath.HostageEvents.Add(list2[j]);
		}
		try
		{
			if (!at.HasPos || num == 0)
			{
				p4DrDeath.WitnessWhy = "no player position";
			}
			else
			{
				HashSet<int> hashSet = new HashSet<int>();
				foreach (KeyValuePair<string, int> crewHandle2 in at.CrewHandles)
				{
					hashSet.Add(crewHandle2.Value);
				}
				int groupId = PLAYER.GET_PLAYER_GROUP(PLAYER.PLAYER_ID());
				Vector3 vector = new Vector3(at.X, at.Y, at.Z);
				Ped[] allPeds = World.GetAllPeds();
				foreach (Ped ped3 in allPeds)
				{
					if (ped3 == null)
					{
						continue;
					}
					int handle = ped3.Handle;
					if (handle == num)
					{
						continue;
					}
					float num5 = (ped3.Position - vector).Length();
					if (num5 > 60f || ped3.IsDead || PED.IS_PED_DEAD_OR_DYING(handle, p1: true) || !PED.IS_PED_HUMAN(handle) || hashSet.Contains(handle) || m.IsCompanionKiller(handle) || PED.IS_PED_GROUP_MEMBER(handle, groupId, p2: false) || (!(num5 <= 15f) && !ENTITY.HAS_ENTITY_CLEAR_LOS_TO_ENTITY(handle, num, 17)))
					{
						continue;
					}
					if (P4Rats.ChildPed(ped3))
					{
						p4DrDeath.WitnessKids++;
						continue;
					}
					Gang gang2 = null;
					try
					{
						gang2 = m.FactionOfPed(ped3);
					}
					catch
					{
					}
					string key = ((gang2 != null) ? gang2.Name : "no gang (townsfolk, lawmen or strangers - not told apart)");
					p4DrDeath.Witnesses.TryGetValue(key, out var value);
					p4DrDeath.Witnesses[key] = value + 1;
				}
			}
		}
		catch (Exception ex)
		{
			p4DrDeath.WitnessWhy = "witness scan failed: " + ex.Message;
		}
		return p4DrDeath;
	}

	private static string Write(P4DrDeath d, P4DrSnap before, P4DrSnap death, P4DrSnap after, out string text)
	{
		Fates(before, death, after);
		text = P4DeathReportRules.Render(d, before, death, after);
		string path = P4DeathReportRules.FileName(P4DeathReportRules.Athens(d.Utc), d.Test);
		string folder = get_Cfg().Folder;
		string text2 = null;
		try
		{
			Directory.CreateDirectory(folder);
			text2 = Path.Combine(folder, path);
			File.WriteAllText(text2, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			P4Log.Err("deathreport write " + folder, ex);
			folder = Path.Combine(Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE"), "deathreports");
			try
			{
				Directory.CreateDirectory(folder);
				text2 = Path.Combine(folder, path);
				File.WriteAllText(text2, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch (Exception ex2)
			{
				P4Log.Err("deathreport write fallback", ex2);
				text2 = null;
			}
		}
		if (text2 != null)
		{
			Written++;
			LastPath = text2;
			P4Log.Line("[DEATHREPORT] written " + text2);
		}
		return text2;
	}

	private static void Reset()
	{
		_phase = 0;
		_death = null;
		_info = null;
	}

	internal static void Tick(NemesisMod m)
	{
		_mod = m;
		P4DrCfg cfg = get_Cfg();
		if (!cfg.Enabled)
		{
			if (_phase != 0 || Ring.Count > 0)
			{
				Reset();
				Ring.Clear();
			}
			return;
		}
		Subscribe();
		Ped ped = null;
		try
		{
			ped = Game.Player.Character;
		}
		catch
		{
		}
		if (ped == null)
		{
			return;
		}
		bool flag = false;
		try
		{
			_playerHandle = ped.Handle;
			flag = ped.IsDead || PLAYER.IS_PLAYER_DEAD(PLAYER.PLAYER_ID());
		}
		catch
		{
			return;
		}
		int tickCount = Environment.TickCount;
		if (_phase == 0)
		{
			if (flag)
			{
				_phase = 1;
				_deadSince = tickCount;
			}
			else
			{
				if (tickCount - _snapAt < cfg.SnapshotMs)
				{
					return;
				}
				_snapAt = tickCount;
				P4DrSnap p4DrSnap = null;
				try
				{
					p4DrSnap = Capture(m, fresh: false);
				}
				catch (Exception ex)
				{
					P4Log.Err("deathreport snapshot", ex);
				}
				if (p4DrSnap != null)
				{
					Ring.Add(p4DrSnap);
					while (Ring.Count > 2 && tickCount - Ring[1].Tick > cfg.BaselineMs + 10000)
					{
						Ring.RemoveAt(0);
					}
					while (Ring.Count > 200)
					{
						Ring.RemoveAt(0);
					}
				}
			}
		}
		else if (_phase == 1)
		{
			if (!flag)
			{
				_phase = 0;
			}
			else if (tickCount - _deadSince >= cfg.ConfirmMs)
			{
				try
				{
					_death = Capture(m, fresh: true);
					_info = DeathInfo(m, _death, test: false);
				}
				catch (Exception ex2)
				{
					P4Log.Err("deathreport death", ex2);
					Reset();
					return;
				}
				P4Log.Line("[DEATHREPORT] you died at " + _info.Place + " - killer " + _info.Killer + ", cause " + _info.Cause + "; waiting for the respawn");
				_phase = 2;
			}
		}
		else if (_phase == 2)
		{
			bool flag2 = true;
			try
			{
				flag2 = CAM.IS_SCREEN_FADED_IN();
			}
			catch
			{
			}
			if (!flag && flag2)
			{
				_phase = 3;
				_aliveSince = tickCount;
			}
			else if (tickCount - _deadSince > cfg.MaxDeadMs)
			{
				_info.Respawn = "unknown - no respawn seen within " + (cfg.MaxDeadMs / 1000).ToString(CultureInfo.InvariantCulture) + " s";
				Finish(m, null);
			}
		}
		else
		{
			if (_phase != 3)
			{
				return;
			}
			if (flag)
			{
				_phase = 2;
			}
			else
			{
				if (tickCount - _aliveSince < cfg.SettleMs)
				{
					return;
				}
				P4DrSnap p4DrSnap2 = null;
				try
				{
					p4DrSnap2 = Capture(m, fresh: true);
				}
				catch (Exception ex3)
				{
					P4Log.Err("deathreport after", ex3);
				}
				if (p4DrSnap2 != null)
				{
					float num = -1f;
					if (p4DrSnap2.HasPos && _info.HasPos)
					{
						num = (new Vector3(p4DrSnap2.X, p4DrSnap2.Y, p4DrSnap2.Z) - new Vector3(_info.X, _info.Y, _info.Z)).Length();
					}
					_info.RespawnDist = num;
					_info.Respawn = M2(p4DrSnap2.Place) + ((num >= 0f) ? (", " + ((int)num).ToString(CultureInfo.InvariantCulture) + " m from where you died") : "");
				}
				else
				{
					_info.Respawn = "unknown - the after-respawn read failed";
				}
				_info.DeadSeconds = (_aliveSince - _deadSince) / 1000;
				Finish(m, p4DrSnap2);
			}
		}
	}

	private static string M2(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s;
		}
		return "unknown place";
	}

	private static void Finish(NemesisMod m, P4DrSnap after)
	{
		P4DrCfg cfg = get_Cfg();
		int num = P4DeathReportRules.PickBaseline(Ring, _deadSince, cfg.BaselineMs);
		P4DrSnap p4DrSnap = ((num >= 0) ? Ring[num] : null);
		_info.BaselineNote = ((p4DrSnap == null) ? "no snapshot before the death (Nemesis had just started)" : ("snapshot " + ((_deadSince - p4DrSnap.Tick) / 1000).ToString(CultureInfo.InvariantCulture) + " s before the death vs " + ((after == null) ? "nothing (no respawn)" : ((cfg.SettleMs / 1000).ToString(CultureInfo.InvariantCulture) + " s after you came back"))));
		string text = null;
		try
		{
			text = Write(_info, p4DrSnap, _death, after, out var _);
		}
		catch (Exception ex)
		{
			P4Log.Err("deathreport render", ex);
		}
		if (text != null && cfg.Notify)
		{
			try
			{
				m.ShowNotification("Death report written.");
			}
			catch
			{
			}
		}
		Reset();
		Ring.Clear();
		if (after != null)
		{
			Ring.Add(after);
		}
	}

	internal static string Fake(NemesisMod m)
	{
		P4DrSnap p4DrSnap = Capture(m, fresh: true);
		P4DrSnap p4DrSnap2 = ((Ring.Count > 0) ? Ring[P4DeathReportRules.PickBaseline(Ring, p4DrSnap.Tick, get_Cfg().BaselineMs)] : p4DrSnap);
		P4DrDeath p4DrDeath = DeathInfo(m, p4DrSnap, test: true);
		p4DrDeath.Respawn = "TEST - you did not die (after = the same moment)";
		p4DrDeath.DeadSeconds = 0;
		p4DrDeath.BaselineNote = ((p4DrSnap2 == p4DrSnap) ? "no earlier snapshot yet - before = now" : ("snapshot " + ((p4DrSnap.Tick - p4DrSnap2.Tick) / 1000).ToString(CultureInfo.InvariantCulture) + " s ago")) + " vs now (TEST)";
		string text;
		string text2 = Write(p4DrDeath, p4DrSnap2, p4DrSnap, p4DrSnap, out text);
		bool flag = text2 != null && File.Exists(text2);
		string text3 = null;
		if (flag)
		{
			try
			{
				text3 = File.ReadAllText(text2);
			}
			catch
			{
			}
		}
		bool flag2 = flag && P4DeathReportRules.SectionsOk(text3);
		LastResult = (flag2 ? "PASS" : "FAIL") + " - " + (text2 ?? "file not written") + ((!flag) ? "" : (flag2 ? " (all six sections)" : " (sections missing)"));
		return LastResult;
	}

	internal static string Status()
	{
		P4DrCfg cfg = get_Cfg();
		return "[DeathReport] Enabled=" + (cfg.Enabled ? "true" : "false") + ", folder " + cfg.Folder + ", phase " + _phase.ToString(CultureInfo.InvariantCulture) + ", snapshots " + Ring.Count.ToString(CultureInfo.InvariantCulture) + ", Wounds feed " + ((_woundsSub != null) ? "on" : "absent") + ", Hostage feed " + ((_hostageSub != null) ? "on" : "absent") + ", reports written this session " + Written.ToString(CultureInfo.InvariantCulture) + ((LastPath.Length > 0) ? (", last " + LastPath) : "");
	}
}

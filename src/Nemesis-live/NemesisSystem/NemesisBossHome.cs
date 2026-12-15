using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

public static class NemesisBossHome
{
	public const string Version = "nemesis-bosshome 1.3 (Outfit 0.7.51, Nemesis 2.13)";

	public static bool On = true;

	public static int MinRank = 2;

	public static bool Goons = true;

	public static int GoonMin = 2;

	public static int GoonMax = 3;

	internal static bool _attack;

	private static Func<string> _cfg;

	private static int _nextCfg;

	private static NemesisMod _mod;

	private static readonly Dictionary<string, int> _logged = new Dictionary<string, int>();

	private static bool _hello;

	private static void ReadCfg()
	{
		int tickCount = Environment.TickCount;
		if (_nextCfg != 0 && tickCount - _nextCfg < 0)
		{
			return;
		}
		_nextCfg = tickCount + 10000;
		if (_nextCfg == 0)
		{
			_nextCfg = 1;
		}
		try
		{
			if (_cfg == null)
			{
				_cfg = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NemStandoffCfg") as Func<string>;
			}
			if (_cfg == null)
			{
				return;
			}
			string text = _cfg();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i].IndexOf('=');
				if (num <= 0)
				{
					continue;
				}
				string text2 = array[i].Substring(0, num).Trim();
				string text3 = array[i].Substring(num + 1).Trim();
				switch (text2)
				{
				case "BossStayHome":
					On = text3 == "1" || text3.Equals("true", StringComparison.OrdinalIgnoreCase);
					break;
				case "BossMinRank":
				{
					if (int.TryParse(text3, out var result2))
					{
						MinRank = Math.Max(1, Math.Min(6, result2));
					}
					break;
				}
				case "GoonSquad":
					Goons = text3 == "1" || text3.Equals("true", StringComparison.OrdinalIgnoreCase);
					break;
				case "GoonMin":
				{
					if (int.TryParse(text3, out var result3))
					{
						GoonMin = Math.Max(1, Math.Min(8, result3));
					}
					break;
				}
				case "GoonMax":
				{
					if (int.TryParse(text3, out var result))
					{
						GoonMax = Math.Max(1, Math.Min(8, result));
					}
					break;
				}
				}
			}
		}
		catch
		{
			_cfg = null;
		}
	}

	private static void Log(NemesisRecord r, string what)
	{
		try
		{
			if (_mod == null || r == null)
			{
				return;
			}
			string key = (r.Id ?? r.Name ?? "?") + "|" + what;
			int tickCount = Environment.TickCount;
			if (!_logged.TryGetValue(key, out var value) || tickCount - value >= 60000)
			{
				_logged[key] = tickCount;
				if (_logged.Count > 400)
				{
					_logged.Clear();
				}
				_mod.GrudgeLog("BOSS HOME " + r.FullName + " (rank " + r.Rank + ", " + (r.Gang ?? "no gang") + "): " + what);
			}
		}
		catch
		{
		}
	}

	public static bool Barred(NemesisRecord r)
	{
		ReadCfg();
		if (!On || r == null)
		{
			return false;
		}
		if (!_hello && _mod != null)
		{
			_hello = true;
			try
			{
				_mod.GrudgeLog("BOSS HOME on: rank " + MinRank + "+ and gang leaders stay home (nemesis-bosshome 1.3 (Outfit 0.7.51, Nemesis 2.13))");
			}
			catch
			{
			}
		}
		if (r.Rank >= MinRank && r.Gang != null)
		{
			return true;
		}
		try
		{
			if (NemesisMod.IsLeaderCopy(r))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (_mod != null && r.Gang != null && _mod.IsLeader(Gangs.ById(r.Gang), r))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static void FilterPool(NemesisMod m, List<NemesisRecord> pool)
	{
		if (m != null)
		{
			_mod = m;
		}
		if (pool == null)
		{
			return;
		}
		for (int num = pool.Count - 1; num >= 0; num--)
		{
			NemesisRecord nemesisRecord = pool[num];
			if (Barred(nemesisRecord))
			{
				NemesisRecord nemesisRecord2 = (Goons ? Goon(m, nemesisRecord, pool) : null);
				if (nemesisRecord2 != null)
				{
					pool[num] = nemesisRecord2;
					Log(nemesisRecord, "stays home - sends " + nemesisRecord2.FullName + " (rank " + nemesisRecord2.Rank + ") in his place");
				}
				else
				{
					pool.RemoveAt(num);
					Log(nemesisRecord, "left out of the hunt / call-out pick - he stays home, no free man to send (" + pool.Count + " others in the pool)");
				}
			}
		}
	}

	public static NemesisRecord Encounter(NemesisMod m, NemesisRecord rec, EncounterCard card, bool forced)
	{
		return P4Hooks.NemesisBossHome_Encounter(m, rec, card, forced);
	}

	public static NemesisRecord TownHunter(NemesisMod m, NemesisRecord rec, bool hunter)
	{
		if (m != null)
		{
			_mod = m;
		}
		if (!hunter || !Barred(rec))
		{
			return rec;
		}
		NemesisRecord nemesisRecord = (Goons ? Goon(m, rec, null) : null);
		if (nemesisRecord == null)
		{
			Log(rec, "town hunt refused - he stays home, no free man to send");
			return null;
		}
		Log(rec, "town hunt: stays home - " + nemesisRecord.FullName + " (rank " + nemesisRecord.Rank + ") comes instead");
		return nemesisRecord;
	}

	public static NemesisRecord Goon(NemesisMod m, NemesisRecord boss, List<NemesisRecord> notThese)
	{
		if (m == null || boss == null || boss.Gang == null)
		{
			return null;
		}
		_mod = m;
		NemesisRecord nemesisRecord = null;
		int num = 0;
		List<NemesisRecord> roster = m.Roster;
		for (int i = 0; i < roster.Count; i++)
		{
			NemesisRecord nemesisRecord2 = roster[i];
			if (nemesisRecord2 == null || nemesisRecord2 == boss || nemesisRecord2.Gang != boss.Gang || nemesisRecord2.Rank >= 2 || nemesisRecord2.Rank >= MinRank || !nemesisRecord2.IsAlive || nemesisRecord2.PresumedDead)
			{
				continue;
			}
			if (nemesisRecord2.BossId == boss.Id)
			{
				num++;
			}
			if (nemesisRecord2.CanHunt && !Barred(nemesisRecord2) && (notThese == null || !notThese.Contains(nemesisRecord2)))
			{
				bool flag = false;
				try
				{
					flag = m.OffStage(nemesisRecord2);
				}
				catch
				{
				}
				if (flag && (nemesisRecord == null || (nemesisRecord2.BossId == boss.Id && nemesisRecord.BossId != boss.Id)))
				{
					nemesisRecord = nemesisRecord2;
				}
			}
		}
		if (nemesisRecord != null)
		{
			if (nemesisRecord.Hate < boss.Hate)
			{
				nemesisRecord.Hate = boss.Hate;
			}
			return nemesisRecord;
		}
		if (num >= 6)
		{
			return null;
		}
		try
		{
			Gang gang = Gangs.ById(boss.Gang);
			if (gang == null)
			{
				return null;
			}
			uint modelHash = m.HiredGunModel(boss);
			NemesisRecord nemesisRecord3 = m.NewRecord(modelHash, boss.KillLocation, gang);
			if (nemesisRecord3 == null)
			{
				return null;
			}
			nemesisRecord3.BossId = boss.Id;
			if (nemesisRecord3.Hate < boss.Hate)
			{
				nemesisRecord3.Hate = boss.Hate;
			}
			roster.Add(nemesisRecord3);
			m.GrudgeLog("BOSS HOME new goon " + nemesisRecord3.FullName + " (rank 1, " + boss.Gang + ") hired by " + boss.FullName + " to ride at you, hate " + nemesisRecord3.Hate);
			return nemesisRecord3;
		}
		catch (Exception ex)
		{
			try
			{
				m.GrudgeLog("BOSS HOME goon failed: " + ex.Message);
			}
			catch
			{
			}
			return null;
		}
	}

	private static int Clamp(int followers, int named)
	{
		int num = Math.Max(0, GoonMin - 1 - named);
		int num2 = Math.Max(0, Math.Max(GoonMin, GoonMax) - 1 - named);
		if (followers >= num)
		{
			if (followers <= num2)
			{
				return followers;
			}
			return num2;
		}
		return num;
	}

	public static int CrewRoll(int n)
	{
		return P4Hooks.NemesisBossHome_CrewRoll(n);
	}

	public static int? CrewOverride(int? v)
	{
		return P4Hooks.NemesisBossHome_CrewOverride(v);
	}

	public static int ArmyCrew(int n, List<NemesisRecord> named)
	{
		return P4Hooks.NemesisBossHome_ArmyCrew(n, named);
	}

	public static void CalloutCrew(NemesisMod m, NemesisRecord rec, int kind)
	{
		CalloutGoons(m, rec, kind);
		bool attack = _attack;
		NemesisHeadsUp.Spawned(m, rec, kind, attack);
	}

	private static void CalloutGoons(NemesisMod m, NemesisRecord rec, int kind)
	{
		if (kind != 4 || m == null || rec == null)
		{
			return;
		}
		_mod = m;
		ReadCfg();
		if (!_attack || !Goons || rec.Gang == null)
		{
			return;
		}
		try
		{
			Ped activeNemesisPed = m._activeNemesisPed;
			if (activeNemesisPed == null || !activeNemesisPed.Exists() || m.ActiveRecord != rec || m._followers.Count > 0)
			{
				return;
			}
			m.SpawnFollowers(rec, activeNemesisPed.Model, activeNemesisPed.Position, activeNemesisPed.Heading);
			int num = 0;
			for (int i = 0; i < m._followers.Count; i++)
			{
				Ped ped = m._followers[i];
				if (!(ped == null) && ped.Exists())
				{
					ped.BlockPermanentEvents = false;
					float offsetX = ((num % 2 == 0) ? (-1.2f) : 1.2f);
					float offsetY = -2.2f - 0.8f * (float)(num / 2);
					TASK.TASK_FOLLOW_TO_OFFSET_OF_ENTITY(ped.Handle, activeNemesisPed.Handle, offsetX, offsetY, 0f, 1f, -1, 1.5f, persistFollowing: true, p9: false, walkOnly: true, p11: false, p12: false, p13: false);
					PED.SET_PED_KEEP_TASK(ped.Handle, toggle: true);
					num++;
				}
			}
			m.GrudgeLog("GOON SQUAD call-out: " + rec.FullName + " + " + num + " men standing behind him (squad of " + (num + 1) + ")");
		}
		catch (Exception ex)
		{
			try
			{
				m.GrudgeLog("GOON SQUAD call-out crew failed: " + ex.Message);
			}
			catch
			{
			}
		}
	}

	public static int ArmyPurse(int shift)
	{
		if (!_attack || !Goons)
		{
			return shift;
		}
		return 0;
	}

	public static bool MayRideAlong(NemesisRecord n)
	{
		if (!Barred(n))
		{
			return true;
		}
		Log(n, "kept out of a crew riding at you");
		return false;
	}

	public static int CrewRoll__orig(int n)
	{
		if (!_attack || !Goons)
		{
			return n;
		}
		int num = Clamp(n, 0);
		if (num != n && _mod != null)
		{
			try
			{
				_mod.GrudgeLog("GOON SQUAD crew " + n + " -> " + num + " (squad of " + (num + 1) + ")");
			}
			catch
			{
			}
		}
		return num;
	}

	public static int? CrewOverride__orig(int? v)
	{
		if (!_attack || !Goons || !v.HasValue)
		{
			return v;
		}
		int num = Clamp(v.Value, 0);
		if (num != v.Value && _mod != null)
		{
			try
			{
				_mod.GrudgeLog("GOON SQUAD plan crew " + v.Value + " -> " + num + " (squad of " + (num + 1) + ")");
			}
			catch
			{
			}
		}
		return num;
	}

	public static int ArmyCrew__orig(int n, List<NemesisRecord> named)
	{
		if (!_attack || !Goons)
		{
			return n;
		}
		int num = Clamp(n, named?.Count ?? 0);
		if (num != n && _mod != null)
		{
			try
			{
				_mod.GrudgeLog("GOON SQUAD army crew " + n + " -> " + num + " (+" + (named?.Count ?? 0) + " named, squad of " + (num + 1 + (named?.Count ?? 0)) + ")");
			}
			catch
			{
			}
		}
		return num;
	}

	public static NemesisRecord Encounter__orig(NemesisMod m, NemesisRecord rec, EncounterCard card, bool forced)
	{
		if (m != null)
		{
			_mod = m;
		}
		ReadCfg();
		string text = (NemesisHeadsUp.LastCard = card?.Id);
		int num;
		if (!forced)
		{
			switch (text)
			{
			default:
				num = (text.StartsWith("plan-habit", StringComparison.Ordinal) ? 1 : 0);
				break;
			case "plan-job":
			case "plan-alone":
			case "plan-funeral":
				num = 1;
				break;
			case null:
				num = 0;
				break;
			}
		}
		else
		{
			num = 1;
		}
		_attack = num == 0;
		if (num != 0 || !Barred(rec))
		{
			return rec;
		}
		NemesisRecord nemesisRecord = (Goons ? Goon(m, rec, null) : null);
		if (nemesisRecord == null)
		{
			Log(rec, "encounter refused - top men never ride at you and he has no free man to send");
			return null;
		}
		Log(rec, "stays home - " + nemesisRecord.FullName + " (rank " + nemesisRecord.Rank + ") comes instead" + ((text != null) ? (" (" + text + ")") : ""));
		return nemesisRecord;
	}
}

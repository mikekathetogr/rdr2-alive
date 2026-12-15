using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace NemesisSystem;

public static class OutfitTurf
{
	public const string Version = "nemesis-turf 1.6 (X-ray 2.8: 3 gangs per town - you + 2 rivals)";

	public const string Me = "vdl";

	public const int OwnMin = 20;

	public const int HeldGain = 2;

	public const int HeldRivalHit = 2;

	public const int LetGoLoss = 2;

	public const int AbsentLoss = 5;

	public const int AbsentRivalGain = 3;

	public const int LeanLoss = 1;

	public const int NoticeAt = 8;

	public const int StepDays = 3;

	public const int IgnoreDays = 4;

	public const int Notoriety = 4;

	public const int ErodePerDay = 1;

	public const int ShiftCap = 5;

	public const long FearedRaidGap = 43200L;

	public const long NotoriousRaidGap = 20160L;

	private static NemesisMod _mod;

	private static bool _registered;

	private static bool _seeded;

	private static readonly object _lock = new object();

	private static readonly List<string> _events = new List<string>();

	private static readonly List<string> _shifts = new List<string>();

	internal static readonly HashSet<string> _owned = new HashSet<string>();

	private static readonly Dictionary<string, OutfitTurfPush> _push = new Dictionary<string, OutfitTurfPush>();

	private static readonly Dictionary<string, int> _lastMine = new Dictionary<string, int>();

	private static readonly Dictionary<string, int> _erodedDay = new Dictionary<string, int>();

	private static long _lastRollDay;

	private static long _lastRaidMin;

	private static long _erodeDayKey;

	private static bool _stateLoaded;

	private static bool _stateDirty;

	private static Func<int> _tierSrc;

	private static int _nextTierLookup;

	private static Dictionary<string, int> _stash;

	private static string _rows = "";

	private static int _firstTick;

	private static int _nextWork;

	private static int _errs;

	private static readonly Random _rng = new Random();

	private static readonly List<OutfitTurfSpot> _spots = new List<OutfitTurfSpot>();

	public static int Scroll;

	private static Func<string> _outfitRows;

	private static int _nextOutfitLookup;

	public static int Count;

	[SpecialName]
	internal static NemesisMod get_Mod()
	{
		return _mod;
	}

	public static string Rows()
	{
		lock (_lock)
		{
			return _rows;
		}
	}

	public static string Events()
	{
		lock (_lock)
		{
			if (_events.Count == 0)
			{
				return "";
			}
			string result = string.Join("\n", _events.ToArray());
			_events.Clear();
			return result;
		}
	}

	public static void Shift(string key, int delta, string why)
	{
		if (string.IsNullOrEmpty(key) || (delta == 0 && why != "threat" && (why == null || !why.StartsWith("force:", StringComparison.Ordinal))))
		{
			return;
		}
		lock (_lock)
		{
			if (_shifts.Count < 64)
			{
				_shifts.Add(key + "|" + delta.ToString(CultureInfo.InvariantCulture) + "|" + why);
			}
		}
	}

	private static void Event(string line)
	{
		lock (_lock)
		{
			if (_events.Count < 64)
			{
				_events.Add(line);
			}
		}
	}

	internal static void CapEvent(string line)
	{
		Event(line);
	}

	public static void Tick(NemesisMod mod)
	{
		try
		{
			_mod = mod;
			if (!_registered)
			{
				_registered = true;
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Turf.Rows", new Func<string>(Rows));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Turf.Events", new Func<string>(Events));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Turf.Shift", new Action<string, int, string>(Shift));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Post.Bind", new Func<int, string, string, string, string>(OutfitPost.Bind));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Post.Dead", new Action<string>(OutfitPost.Dead));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Life", new Func<string, string>(OutfitPost.KatLife));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Stranger", new Func<int, string, string>(OutfitPost.Stranger));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Turf.Version", "nemesis-turf 1.6 (X-ray 2.8: 3 gangs per town - you + 2 rivals)");
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Mercy", new Func<int, string, string, string, int, bool, string>(OutfitMercy.Mercy));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Mercy.Version", "nemesis-mercy 1.0");
				Spots();
				_firstTick = Environment.TickCount;
				OutfitGang.Log("nemesis-turf 1.6 (X-ray 2.8: 3 gangs per town - you + 2 rivals) ready");
			}
			int tickCount = Environment.TickCount;
			if (tickCount - _firstTick < 15000 || tickCount - _nextWork < 0)
			{
				return;
			}
			_nextWork = tickCount + 1000;
			if (_stash != null)
			{
				DriftPost(mod, 0);
			}
			District[] districts = NemesisMod.Districts;
			if (districts == null || districts.Length == 0)
			{
				return;
			}
			Dictionary<string, Dictionary<string, int>> controlMap = mod.ControlMap;
			if (controlMap != null)
			{
				if (!_stateLoaded)
				{
					LoadState();
				}
				long num = mod.GameMinutesNow();
				Dampen(mod, districts, controlMap, num);
				RunShifts(mod);
				Owners(mod, districts, controlMap);
				CheckRides(mod, controlMap, num);
				long num2 = num / 1440;
				if (_lastRollDay == 0L)
				{
					_lastRollDay = num2;
				}
				else if (num2 > _lastRollDay)
				{
					_lastRollDay = num2;
					Pushback(mod, districts, controlMap, num);
					_stateDirty = true;
				}
				TurfCap.Tick(mod, districts, controlMap, num);
				BuildRows(mod, districts, controlMap, num);
				if (_stateDirty)
				{
					SaveState();
				}
			}
		}
		catch (Exception ex)
		{
			Err("Tick", ex);
		}
	}

	private static int Hold(Dictionary<string, int> c, string id)
	{
		if (id == null || !c.TryGetValue(id, out var value))
		{
			return 0;
		}
		return value;
	}

	private static bool Rival(NemesisMod mod, string id)
	{
		if (id == null || id == "vdl")
		{
			return false;
		}
		Gang gang = Gangs.ById(id);
		if (gang == null || gang.StoryOnly || gang.OrdersNotFeelings || gang == Gangs.Wapiti)
		{
			return false;
		}
		return !mod.IsDestroyed(gang);
	}

	private static string TopRival(NemesisMod mod, Dictionary<string, int> c, out int val)
	{
		string result = null;
		val = 0;
		List<string> list = new List<string>(c.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			int num = c[text];
			if (Rival(mod, text) && num > val)
			{
				val = num;
				result = text;
			}
		}
		return result;
	}

	private static int Sum(Dictionary<string, int> c)
	{
		int num = 0;
		List<string> list = new List<string>(c.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			num += c[list[i]];
		}
		return num;
	}

	private static void Squeeze(Dictionary<string, int> c, string victim)
	{
		int num = Sum(c) - 100;
		if (num <= 0)
		{
			return;
		}
		if (victim != null && victim != "vdl" && c.ContainsKey(victim))
		{
			int num2 = Math.Min(num, c[victim]);
			c[victim] -= num2;
			num -= num2;
		}
		int num3 = 0;
		while (num > 0 && num3++ < 40)
		{
			string text = null;
			int num4 = 0;
			List<string> list = new List<string>(c.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				string text2 = list[i];
				if (text2 != "vdl" && c[text2] > num4)
				{
					num4 = c[text2];
					text = text2;
				}
			}
			if (text != null)
			{
				int num5 = Math.Min(num, num4);
				c[text] -= num5;
				num -= num5;
				continue;
			}
			break;
		}
	}

	internal static void AddMine(NemesisMod mod, District d, int delta, string victim, string giveTo, string why)
	{
		if (mod == null || d == null || delta == 0)
		{
			return;
		}
		Dictionary<string, int> dictionary = mod.ControlMap[d.Key];
		int num = Hold(dictionary, "vdl");
		int num2 = Math.Max(0, Math.Min(100, num + delta));
		if (num2 == num)
		{
			return;
		}
		dictionary["vdl"] = num2;
		_lastMine[d.Key] = num2;
		if (num2 > num)
		{
			Squeeze(dictionary, victim);
		}
		else if (giveTo != null && Gangs.ById(giveTo) != null)
		{
			int num3 = Math.Min(Math.Max(0, 100 - Sum(dictionary)), num - num2);
			if (num3 > 0)
			{
				dictionary[giveTo] = Hold(dictionary, giveTo) + num3;
			}
		}
		mod.SaveWorld();
		mod.GrudgeLog("CONTROL your outfit " + num + " -> " + num2 + " in " + d.Name + " (" + why + ")");
	}

	private static District ByKey(string key)
	{
		District[] districts = NemesisMod.Districts;
		if (districts == null)
		{
			return null;
		}
		for (int i = 0; i < districts.Length; i++)
		{
			if (districts[i] != null && districts[i].Key == key)
			{
				return districts[i];
			}
		}
		return null;
	}

	private static void RunShifts(NemesisMod mod)
	{
		List<string> list = null;
		lock (_lock)
		{
			if (_shifts.Count > 0)
			{
				list = new List<string>(_shifts);
				_shifts.Clear();
			}
		}
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			string[] array = list[i].Split('|');
			if (array.Length < 3)
			{
				continue;
			}
			District district = ByKey(array[0]);
			if (district == null || !int.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				continue;
			}
			Dictionary<string, int> c = mod.ControlMap[district.Key];
			int val;
			string text = TopRival(mod, c, out val);
			if (array[2] == "threat")
			{
				Heat(mod, district, mod.GameMinutesNow());
				if (result == 0)
				{
					continue;
				}
			}
			if (array[2].StartsWith("force:", StringComparison.Ordinal))
			{
				Force(mod, district, array[2].Substring(6));
			}
			else
			{
				AddMine(mod, district, Math.Max(-5, Math.Min(5, result)), text, (result < 0) ? text : null, "Outfit: " + array[2]);
			}
		}
	}

	public static void DriftPre(NemesisMod mod, int days)
	{
		try
		{
			if (mod == null)
			{
				return;
			}
			Dictionary<string, Dictionary<string, int>> controlMap = mod.ControlMap;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			List<string> list = new List<string>(controlMap.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, int> dictionary2 = controlMap[list[i]];
				if (dictionary2 != null && dictionary2.TryGetValue("vdl", out var value))
				{
					dictionary[list[i]] = value;
					dictionary2.Remove("vdl");
				}
			}
			_stash = dictionary;
		}
		catch (Exception ex)
		{
			Err("DriftPre", ex);
		}
	}

	public static void DriftPost(NemesisMod mod, int days)
	{
		try
		{
			Dictionary<string, int> stash = _stash;
			_stash = null;
			if (mod == null || stash == null || stash.Count == 0)
			{
				return;
			}
			Dictionary<string, Dictionary<string, int>> controlMap = mod.ControlMap;
			List<string> list = new List<string>(stash.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				if (controlMap.TryGetValue(list[i], out var value) && value != null)
				{
					value["vdl"] = stash[list[i]];
					Squeeze(value, null);
				}
			}
			mod.SaveWorld();
		}
		catch (Exception ex)
		{
			Err("DriftPost", ex);
		}
	}

	private static void Owners(NemesisMod mod, District[] ds, Dictionary<string, Dictionary<string, int>> map)
	{
		foreach (District district in ds)
		{
			if (district == null || !map.TryGetValue(district.Key, out var value) || value == null)
			{
				continue;
			}
			int num = Hold(value, "vdl");
			int val;
			string text = TopRival(mod, value, out val);
			bool flag = num >= 20 && num * 5 >= val * 4;
			bool flag2 = _owned.Contains(district.Key);
			if (flag == flag2)
			{
				continue;
			}
			if (flag)
			{
				_owned.Add(district.Key);
			}
			else
			{
				_owned.Remove(district.Key);
			}
			if (!_seeded)
			{
				continue;
			}
			Gang gang = Gangs.ById(text);
			string text2 = ((gang != null) ? gang.Name : "nobody");
			if (flag)
			{
				if (gang != null)
				{
					try
					{
						mod.AddNotoriety(gang, 4, "you took " + district.Name + " from them");
					}
					catch (Exception ex)
					{
						Err("AddNotoriety", ex);
					}
				}
				mod.GrudgeLog("TURF your outfit took " + district.Name + " (" + num + " vs the " + text2 + " " + val + ")");
				mod.GrudgeNotice(Cap(district.Name) + " is yours now. The " + text2 + " won't forget it.");
				Event("took|" + district.Key + "|" + Clean(district.Name) + "|" + text + "|" + Clean(text2));
			}
			else
			{
				mod.GrudgeLog("TURF your outfit lost " + district.Name + " (" + num + " vs the " + text2 + " " + val + ")");
				mod.GrudgeNotice("You've lost " + district.Name + ((gang != null) ? (" to the " + text2) : "") + ".");
				Event("lost|" + district.Key + "|" + Clean(district.Name) + "|" + text + "|" + Clean(text2));
			}
		}
		if (!_seeded)
		{
			_seeded = true;
			OutfitGang.Log("turf: " + _owned.Count + " district(s) yours at load");
		}
	}

	private static bool Ours(Plan p)
	{
		if (p != null && p.ToldAbout != null)
		{
			return p.ToldAbout.StartsWith("turf:", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool Settled(Plan p)
	{
		if (p != null && p.ToldAbout != null)
		{
			return p.ToldAbout.StartsWith("turf-done:", StringComparison.Ordinal);
		}
		return false;
	}

	private static string KeyOf(Plan p)
	{
		int num = p.ToldAbout.IndexOf(':');
		if (num < 0)
		{
			return null;
		}
		return p.ToldAbout.Substring(num + 1);
	}

	private static void CheckRides(NemesisMod mod, Dictionary<string, Dictionary<string, int>> map, long gm)
	{
		List<Plan> plans = mod.Plans;
		for (int i = 0; i < plans.Count; i++)
		{
			Plan plan = plans[i];
			if (!Ours(plan) || !plan.Done)
			{
				continue;
			}
			string text = KeyOf(plan);
			plan.ToldAbout = "turf-done:" + text;
			OutfitTurfPush outfitTurfPush = PushOf(text);
			outfitTurfPush.Stage = 2;
			outfitTurfPush.StageAt = gm;
			outfitTurfPush.MeAtWarn = ((map.TryGetValue(text, out var value) && value != null) ? Hold(value, "vdl") : 0);
			_stateDirty = true;
			District district = ByKey(text);
			Gang gang = Gangs.ById(plan.Gang);
			if (district == null || gang == null)
			{
				continue;
			}
			string name = gang.Name;
			string text2 = plan.Outcome ?? "";
			if (plan.Live)
			{
				NemesisRecord nemesisRecord = null;
				List<NemesisRecord> roster = mod.Roster;
				for (int j = 0; j < roster.Count; j++)
				{
					if (roster[j] != null && roster[j].Id == plan.LeaderId)
					{
						nemesisRecord = roster[j];
						break;
					}
				}
				if (nemesisRecord == null || !nemesisRecord.IsAlive || nemesisRecord.PresumedDead || (nemesisRecord.Scars != null && nemesisRecord.Scars.Count > plan.ScarsAt))
				{
					AddMine(mod, district, 2, gang.Id, null, "you beat the " + name + " ride on " + district.Name);
					try
					{
						mod.ShiftControl(district, gang, -mod.LossDown(district, gang, 2), "their ride on " + district.Name + " was beaten off");
					}
					catch (Exception ex)
					{
						Err("ShiftControl", ex);
					}
					mod.GrudgeNotice("You held " + district.Name + ". The " + name + " rode home short.");
					Event("held|" + text + "|" + Clean(district.Name) + "|" + gang.Id + "|" + Clean(name));
				}
				else
				{
					AddMine(mod, district, -2, null, gang.Id, "you let the " + name + " ride through " + district.Name);
					mod.GrudgeNotice("The " + name + " rode through " + district.Name + " and rode out again. People saw.");
					Event("letgo|" + text + "|" + Clean(district.Name) + "|" + gang.Id + "|" + Clean(name));
				}
			}
			else if (text2 == "done")
			{
				AddMine(mod, district, -5, null, gang.Id, "the " + name + " rode into " + district.Name + " while you were away");
				try
				{
					mod.ShiftControl(district, gang, Math.Max(0, -2), "rode into " + district.Name);
				}
				catch
				{
				}
				mod.GrudgeNotice("The " + name + " rode into " + district.Name + " while you were away. Your hold slips.");
				Event("overrun|" + text + "|" + Clean(district.Name) + "|" + gang.Id + "|" + Clean(name));
			}
			else
			{
				mod.GrudgeLog("TURF ride on " + district.Name + " by the " + name + " came to nothing (" + text2 + ")");
				Event("fizzled|" + text + "|" + Clean(district.Name) + "|" + gang.Id + "|" + Clean(name));
			}
			mod.SaveWorld();
		}
	}

	private static int Tier()
	{
		try
		{
			if (_tierSrc == null)
			{
				int tickCount = Environment.TickCount;
				if (tickCount - _nextTierLookup < 0)
				{
					return 0;
				}
				_nextTierLookup = tickCount + 5000;
				_tierSrc = AppDomain.CurrentDomain.GetData("OutfitMod.v1.RenownTier") as Func<int>;
			}
			return (_tierSrc != null) ? _tierSrc() : 0;
		}
		catch
		{
			_tierSrc = null;
			return 0;
		}
	}

	private static OutfitTurfPush PushOf(string key)
	{
		if (!_push.TryGetValue(key, out var value))
		{
			value = new OutfitTurfPush();
			value.Key = key;
			_push[key] = value;
		}
		return value;
	}

	private static string StageWord(int s)
	{
		if (s == 1)
		{
			return "noticed";
		}
		if (s == 2)
		{
			return "warned off";
		}
		if (s == 3)
		{
			return "leaning on you";
		}
		if (s >= 4)
		{
			return "riding on you";
		}
		return "";
	}

	private static void Heat(NemesisMod mod, District d, long gm)
	{
		PushOf(d.Key).StageAt -= 1440L;
		_stateDirty = true;
		mod.GrudgeLog("TURF word of your threats in " + d.Name + " reaches its owners");
	}

	private static NemesisRecord Boss(NemesisMod mod, Gang g, int minRank)
	{
		return Boss(mod, g, minRank, sendable: false);
	}

	private static NemesisRecord Boss(NemesisMod mod, Gang g, int minRank, bool sendable)
	{
		NemesisRecord nemesisRecord = null;
		List<NemesisRecord> roster = mod.Roster;
		for (int i = 0; i < roster.Count; i++)
		{
			NemesisRecord nemesisRecord2 = roster[i];
			if (nemesisRecord2 != null && !(nemesisRecord2.Gang != g.Id) && nemesisRecord2.IsAlive && !nemesisRecord2.PresumedDead && nemesisRecord2.Rank >= minRank && nemesisRecord2.CanHunt && mod.OffStage(nemesisRecord2) && (!sendable || !NemesisBossHome.Barred(nemesisRecord2)) && (nemesisRecord == null || nemesisRecord2.Rank > nemesisRecord.Rank))
			{
				nemesisRecord = nemesisRecord2;
			}
		}
		return nemesisRecord;
	}

	private static bool RidePending(NemesisMod mod)
	{
		List<Plan> plans = mod.Plans;
		for (int i = 0; i < plans.Count; i++)
		{
			if (Ours(plans[i]) && !plans[i].Done)
			{
				return true;
			}
		}
		return false;
	}

	private static void Pushback(NemesisMod mod, District[] ds, Dictionary<string, Dictionary<string, int>> map, long gm)
	{
		int num = Tier();
		bool rodeToday = false;
		foreach (District district in ds)
		{
			if (district == null || !map.TryGetValue(district.Key, out var value) || value == null)
			{
				continue;
			}
			int num2 = Hold(value, "vdl");
			int val;
			Gang gang = Gangs.ById(TopRival(mod, value, out val));
			OutfitTurfPush outfitTurfPush = PushOf(district.Key);
			if (outfitTurfPush.LastDay == gm / 1440)
			{
				continue;
			}
			outfitTurfPush.LastDay = gm / 1440;
			if (num2 < 5 || gang == null || !gang.HasCamps)
			{
				if (outfitTurfPush.Stage != 0)
				{
					mod.GrudgeLog("TURF " + district.Name + ": you're gone from it, the owners let it drop");
				}
				outfitTurfPush.Stage = 0;
				outfitTurfPush.MeAtWarn = 0;
			}
			else if (outfitTurfPush.Stage >= 2 && num2 < outfitTurfPush.MeAtWarn - 2)
			{
				outfitTurfPush.Stage = 1;
				outfitTurfPush.StageAt = gm;
				mod.GrudgeLog("TURF " + district.Name + ": you backed off after the warning");
			}
			else if (num > 1 && gm - outfitTurfPush.StageAt >= 4320 && _rng.Next(100) < 60)
			{
				OutfitTurfSpot s = SpotOf(district);
				Step(mod, district, gang, num2, val, outfitTurfPush, s, gm, num, ref rodeToday, force: false);
			}
		}
	}

	private static void Force(NemesisMod mod, District d, string what)
	{
		try
		{
			if (!int.TryParse(what, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result < 1 || result > 4)
			{
				return;
			}
			if (!mod.ControlMap.TryGetValue(d.Key, out var value) || value == null)
			{
				mod.GrudgeLog("TURF force: no control table for " + d.Name);
				return;
			}
			int val;
			Gang gang = Gangs.ById(TopRival(mod, value, out val));
			if (gang == null)
			{
				mod.GrudgeLog("TURF force: nobody else holds " + d.Name);
				return;
			}
			OutfitTurfPush outfitTurfPush = PushOf(d.Key);
			long num = mod.GameMinutesNow();
			outfitTurfPush.Stage = result - 1;
			outfitTurfPush.StageAt = num - 43200;
			if (outfitTurfPush.MeAtWarn == 0)
			{
				outfitTurfPush.MeAtWarn = Hold(value, "vdl");
			}
			bool rodeToday = false;
			bool flag = Step(mod, d, gang, Hold(value, "vdl"), val, outfitTurfPush, SpotOf(d), num, Tier(), ref rodeToday, force: true);
			if (flag && result == 4)
			{
				_lastRaidMin = num;
			}
			_stateDirty = true;
			mod.GrudgeLog("TURF force stage " + result + " in " + d.Name + " (" + gang.Name + "): " + (flag ? "done" : "failed"));
		}
		catch (Exception ex)
		{
			Err("Force", ex);
		}
	}

	private static bool Step(NemesisMod mod, District d, Gang g, int me, int tv, OutfitTurfPush p, OutfitTurfSpot s, long gm, int tier, ref bool rodeToday, bool force)
	{
		if (p.Stage == 0)
		{
			if (me < 8 && !force)
			{
				return false;
			}
			p.Stage = 1;
			p.StageAt = gm;
			mod.GrudgeNotice("The " + g.Name + " have noticed you around " + s.Town + ".");
			mod.GrudgeLog("TURF " + d.Name + ": the " + g.Name + " noticed you (you " + me + ", they " + tv + ")");
			Event("noticed|" + d.Key + "|" + Clean(d.Name) + "|" + g.Id + "|" + Clean(g.Name));
		}
		else if (p.Stage == 1)
		{
			NemesisRecord nemesisRecord = Boss(mod, g, 1);
			string text = ((nemesisRecord != null) ? (nemesisRecord.Name + " of the " + g.Name) : ("A " + g.Name + " man"));
			p.Stage = 2;
			p.StageAt = gm;
			p.MeAtWarn = me;
			mod.GrudgeNotice(text + " sends word: stay out of " + s.Town + ".");
			mod.GrudgeLog("TURF " + d.Name + ": WARNED by " + text + " (you " + me + ")");
			Event("warned|" + d.Key + "|" + Clean(d.Name) + "|" + g.Id + "|" + Clean(g.Name) + "|" + Clean(text));
		}
		else if (p.Stage == 2)
		{
			if (!force && (tier < 3 || me < p.MeAtWarn || gm - p.StageAt < 5760))
			{
				return false;
			}
			p.Stage = 3;
			p.StageAt = gm;
			p.MeAtWarn = me;
			AddMine(mod, d, -1, null, g.Id, "the " + g.Name + " leaned on your people in " + s.Town);
			mod.GrudgeNotice("You ignored the warning. The " + g.Name + " are leaning on your people in " + s.Town + ".");
			Event("lean|" + d.Key + "|" + Clean(d.Name) + "|" + g.Id + "|" + Clean(g.Name));
		}
		else if (p.Stage == 3)
		{
			if (!force && (((tier < 3 || me < p.MeAtWarn - 1 || gm - p.StageAt < 5760) | rodeToday) || RidePending(mod)))
			{
				return false;
			}
			long num = ((tier >= 4) ? 20160 : 43200);
			if (!force && _lastRaidMin != 0L && gm - _lastRaidMin < num)
			{
				return false;
			}
			NemesisRecord nemesisRecord2 = Boss(mod, g, 2);
			NemesisRecord nemesisRecord3 = Boss(mod, g, 2, sendable: true);
			if (nemesisRecord3 == null)
			{
				nemesisRecord3 = Boss(mod, g, 1, sendable: true);
			}
			if (nemesisRecord3 == null && nemesisRecord2 != null && NemesisBossHome.Goons)
			{
				nemesisRecord3 = NemesisBossHome.Goon(mod, nemesisRecord2, null);
			}
			if (nemesisRecord3 == null && force)
			{
				nemesisRecord3 = Boss(mod, g, 0, sendable: true);
			}
			if (nemesisRecord2 != null && nemesisRecord2 != nemesisRecord3 && NemesisBossHome.Barred(nemesisRecord2))
			{
				mod.GrudgeLog("BOSS HOME " + nemesisRecord2.Name + " (rank " + nemesisRecord2.Rank + ") stays home - " + ((nemesisRecord3 != null) ? (nemesisRecord3.Name + " (rank " + nemesisRecord3.Rank + ") leads the ride on " + d.Name) : ("nobody lower is free to ride on " + d.Name)));
			}
			if (nemesisRecord3 == null)
			{
				mod.GrudgeLog("TURF the " + g.Name + " have nobody free to ride on " + d.Name);
				return false;
			}
			Plan plan = new Plan();
			plan.Id = "turf" + mod.NewId(8);
			plan.Gang = g.Id;
			plan.Kind = "ride";
			plan.LeaderId = nemesisRecord3.Id;
			plan.Title = nemesisRecord3.Name + " rides on " + s.Town;
			plan.Place = "into " + s.Town;
			plan.X = s.X;
			plan.Y = s.Y;
			plan.Z = s.Z;
			plan.MadeAt = gm;
			plan.DueAt = (force ? (gm + 30) : (gm + (long)(12 + _rng.Next(25)) * 60L));
			plan.WindowMin = 180;
			plan.Crew = 2 + _rng.Next(3);
			if (NemesisBossHome.Goons)
			{
				int num2 = Math.Max(0, NemesisBossHome.GoonMin - 1);
				int num3 = Math.Max(num2, NemesisBossHome.GoonMax - 1);
				plan.Crew = num2 + _rng.Next(num3 - num2 + 1);
			}
			plan.Known = true;
			plan.ToldAbout = "turf:" + d.Key;
			mod.Plans.Add(plan);
			mod.SaveWorld();
			_lastRaidMin = gm;
			rodeToday = true;
			p.Stage = 4;
			p.StageAt = gm;
			mod.GrudgeLog("TURF PLAN ride: " + plan.Title + " (" + g.Name + ", crew " + plan.Crew + ") " + mod.WhenText(plan.DueAt) + " - warnings ignored in " + d.Name);
			mod.GrudgeNotice("You ignored them twice. " + nemesisRecord3.Name + " and the " + g.Name + " ride on " + s.Town + " " + mod.WhenText(plan.DueAt) + ".");
			Event("ride|" + d.Key + "|" + Clean(d.Name) + "|" + g.Id + "|" + Clean(g.Name) + "|" + Clean(nemesisRecord3.Name) + "|" + Clean(s.Town) + "|" + Clean(mod.WhenText(plan.DueAt)));
		}
		return true;
	}

	private static void Dampen(NemesisMod mod, District[] ds, Dictionary<string, Dictionary<string, int>> map, long gm)
	{
		long num = gm / 1440;
		if (num != _erodeDayKey)
		{
			_erodeDayKey = num;
			_erodedDay.Clear();
		}
		bool flag = false;
		foreach (District district in ds)
		{
			if (district == null || !map.TryGetValue(district.Key, out var value) || value == null)
			{
				continue;
			}
			int num2 = Hold(value, "vdl");
			if (!_lastMine.TryGetValue(district.Key, out var value2))
			{
				_lastMine[district.Key] = num2;
				continue;
			}
			if (num2 >= value2)
			{
				_lastMine[district.Key] = num2;
				continue;
			}
			_erodedDay.TryGetValue(district.Key, out var value3);
			int val = Math.Max(0, 1 - value3);
			int num3 = value2 - num2;
			int num4 = Math.Min(num3, val);
			_erodedDay[district.Key] = value3 + num4;
			int num5 = num3 - num4;
			if (num5 > 0)
			{
				value["vdl"] = num2 + num5;
				Squeeze(value, null);
				flag = true;
				mod.GrudgeLog("TURF " + district.Name + ": Nemesis growth took " + num3 + " of yours, held to " + num4 + " today");
			}
			_lastMine[district.Key] = Hold(value, "vdl");
		}
		if (flag)
		{
			mod.SaveWorld();
		}
	}

	private static string RideText(NemesisMod mod, string key)
	{
		List<Plan> plans = mod.Plans;
		for (int i = 0; i < plans.Count; i++)
		{
			Plan plan = plans[i];
			if (Ours(plan) && !plan.Done && KeyOf(plan) == key)
			{
				Gang gang = Gangs.ById(plan.Gang);
				return ((gang != null) ? gang.Name : "rivals") + " ride " + mod.WhenText(plan.DueAt);
			}
		}
		return "";
	}

	private static void BuildRows(NemesisMod mod, District[] ds, Dictionary<string, Dictionary<string, int>> map, long gm)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("V|").Append("nemesis-turf 1.6 (X-ray 2.8: 3 gangs per town - you + 2 rivals)").Append('\n');
		foreach (District district in ds)
		{
			if (district != null && map.TryGetValue(district.Key, out var value) && value != null)
			{
				int value2 = Hold(value, "vdl");
				int val;
				string text = TopRival(mod, value, out val);
				Gang gang = Gangs.ById(text);
				OutfitTurfSpot outfitTurfSpot = SpotOf(district);
				stringBuilder.Append("D|").Append(district.Key).Append('|')
					.Append(Clean(district.Name))
					.Append('|')
					.Append(value2)
					.Append('|')
					.Append(_owned.Contains(district.Key) ? "1" : "0")
					.Append('|')
					.Append(text ?? "")
					.Append('|')
					.Append(Clean((gang != null) ? gang.Name : "nobody"))
					.Append('|')
					.Append(val)
					.Append('|')
					.Append(Clean(RideText(mod, district.Key)))
					.Append('|')
					.Append(Clean(outfitTurfSpot.Town))
					.Append('|')
					.Append(_push.ContainsKey(district.Key) ? StageWord(_push[district.Key].Stage) : "")
					.Append('|')
					.Append(Clean(SharesText(value)))
					.Append('|')
					.Append(Clean(TurfCap.TrendText(district.Key, value)))
					.Append('|')
					.Append(Clean(TurfCap.IncumbentsText(district.Key)))
					.Append('\n');
			}
		}
		lock (_lock)
		{
			_rows = stringBuilder.ToString();
		}
	}

	private static string SharesText(Dictionary<string, int> c)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, int> item in c)
		{
			if (item.Value > 0)
			{
				list.Add(item.Key);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		while (list.Count > 0 && num < 5)
		{
			int index = 0;
			int num2 = -1;
			for (int i = 0; i < list.Count; i++)
			{
				int num3 = Hold(c, list[i]);
				if (num3 > num2)
				{
					num2 = num3;
					index = i;
				}
			}
			string text = list[index];
			list.RemoveAt(index);
			string text2;
			if (text == "vdl")
			{
				text2 = "YOU";
			}
			else
			{
				Gang gang = Gangs.ById(text);
				text2 = ((gang != null && !string.IsNullOrEmpty(gang.Name)) ? gang.Name : text);
			}
			if (text2.StartsWith("the ", StringComparison.OrdinalIgnoreCase))
			{
				text2 = text2.Substring(4);
			}
			if (text2.Length > 14)
			{
				text2 = text2.Substring(0, 13) + ".";
			}
			if (num > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(text2).Append(' ').Append(num2);
			num++;
		}
		return stringBuilder.ToString();
	}

	private static void Spot(string key, string town, float x, float y, float z)
	{
		OutfitTurfSpot outfitTurfSpot = new OutfitTurfSpot();
		outfitTurfSpot.Key = key;
		outfitTurfSpot.Town = town;
		outfitTurfSpot.X = x;
		outfitTurfSpot.Y = y;
		outfitTurfSpot.Z = z;
		_spots.Add(outfitTurfSpot);
	}

	private static void Spots()
	{
		_spots.Clear();
		Spot("heartlands", "Valentine", -324.63f, 803.98f, 117.88f);
		Spot("scarlett_meadows", "Rhodes", 1328.17f, -1293.22f, 77.02f);
		Spot("bayou_nwa", "Saint Denis", 2824.86f, -1319.7f, 46.75f);
		Spot("roanoke", "Annesburg", 2932.45f, 1302.07f, 44.48f);
		Spot("big_valley", "Strawberry", -1789.69f, -387.86f, 160.33f);
		Spot("great_plains", "Blackwater", -785.28f, -1323.79f, 44.88f);
		Spot("cholla_springs", "Armadillo", -3687.33f, -2622.47f, -13.43f);
		Spot("gaptooth_ridge", "Tumbleweed", -5485.73f, -2938.13f, -0.39f);
	}

	private static OutfitTurfSpot SpotOf(District d)
	{
		for (int i = 0; i < _spots.Count; i++)
		{
			if (_spots[i].Key == d.Key)
			{
				return _spots[i];
			}
		}
		return new OutfitTurfSpot
		{
			Key = d.Key,
			Town = d.Name,
			X = d.X,
			Y = d.Y,
			Z = 100f
		};
	}

	private static string OutfitRows()
	{
		try
		{
			if (_outfitRows == null && Environment.TickCount - _nextOutfitLookup >= 0)
			{
				_nextOutfitLookup = Environment.TickCount + 3000;
				_outfitRows = AppDomain.CurrentDomain.GetData("OutfitMod.v1.DistrictRows") as Func<string>;
			}
			return (_outfitRows != null) ? _outfitRows() : null;
		}
		catch
		{
			_outfitRows = null;
			return null;
		}
	}

	private static string[] OutfitRow(string all, string key)
	{
		if (string.IsNullOrEmpty(all))
		{
			return null;
		}
		string[] array = all.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			if (array2.Length >= 6 && array2[0] == "X" && array2[1] == key)
			{
				return array2;
			}
		}
		return null;
	}

	public static void DrawTerritory(float x, float y, float w, float h)
	{
		string text = Rows();
		float num = x + 0.018f;
		float num2 = y + 0.014f;
		string text2 = OutfitRows();
		Theme.Label("TERRITORY  -  every district, who holds it and everyone's share (Nemesis' own table)", num, num2, 0.24f);
		num2 += 0.032f;
		if (string.IsNullOrEmpty(text))
		{
			Theme.Body("Loading... (needs a few seconds after loading a save)", num, num2, 0.25f);
			return;
		}
		string[] array = text.Split('\n');
		List<string[]> list = new List<string[]>();
		int num3 = 0;
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			if (array2.Length >= 10 && !(array2[0] != "D") && !(array2[1] == "grizzlies"))
			{
				if (array2[4] == "1")
				{
					num3++;
				}
				list.Add(array2);
			}
		}
		Count = list.Count;
		float x2 = num;
		float x3 = num + 0.215f;
		float x4 = num + ((text2 != null) ? 0.53f : 0.6f);
		float x5 = num + 0.66f;
		float x6 = num + 0.74f;
		UiDraw.Text("District", x2, num2, 0.22f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		UiDraw.Text("Owner:  shares", x3, num2, 0.22f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		if (text2 != null)
		{
			UiDraw.Text("Men  /  protection", x4, num2, 0.22f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			UiDraw.Text("Respect", x5, num2, 0.22f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		UiDraw.Text("Pushback", x6, num2, 0.22f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		num2 += 0.028f;
		float num4 = 0.029f;
		int num5 = (int)((y + h - 0.075f - num2) / num4);
		if (num5 < 3)
		{
			num5 = 3;
		}
		int num6 = (UiDraw.TextSlotsLeft - 10) / 10;
		if (num6 < 3)
		{
			num6 = 3;
		}
		if (num5 > num6)
		{
			num5 = num6;
		}
		int num7 = list.Count - num5;
		if (num7 < 0)
		{
			num7 = 0;
		}
		if (Scroll > num7)
		{
			Scroll = num7;
		}
		if (Scroll < 0)
		{
			Scroll = 0;
		}
		for (int j = Scroll; j < list.Count && j < Scroll + num5; j++)
		{
			string[] array3 = list[j];
			bool flag = array3[4] == "1";
			int num8 = Int(array3[3]);
			int num9 = Int(array3[7]);
			string text3 = ((array3.Length > 10) ? array3[10] : "");
			string text4 = ((array3.Length > 11 && array3[11].Length > 0) ? array3[11] : (array3[6] + " " + num9 + ((num8 > 0) ? (", YOU " + num8) : "")));
			bool flag2 = !flag && num8 >= 10;
			(int, int, int) tuple = (flag ? Theme.Good : (flag2 ? Theme.Warn : Theme.Text));
			string text5 = array3[2] + ((array3[9] != array3[2] && array3[9].Length > 0) ? (" (" + array3[9] + ")") : "");
			string text6 = (flag ? "YOURS" : ((num9 > 0) ? array3[6] : "nobody"));
			if (text6.StartsWith("the ", StringComparison.OrdinalIgnoreCase))
			{
				text6 = text6.Substring(4);
			}
			UiDraw.Text(text5, x2, num2, 0.24f, tuple.Item1, tuple.Item2, tuple.Item3);
			UiDraw.Text(text6 + ":  " + text4, x3, num2 + 0.001f, 0.22f, tuple.Item1, tuple.Item2, tuple.Item3);
			string[] array4 = OutfitRow(text2, array3[1]);
			if (array4 != null)
			{
				UiDraw.Text(array4[2], x4, num2 + 0.001f, 0.22f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
				int num10 = Int(array4[3]);
				(int, int, int) tuple2 = ((num10 >= 10) ? Theme.Good : ((num10 <= -10) ? Theme.Warn : Theme.Dim));
				UiDraw.Text(((num10 > 0) ? "+" : "") + num10 + " " + array4[4] + ((array4[5] == "1") ? " *" : ""), x5, num2 + 0.001f, 0.22f, tuple2.Item1, tuple2.Item2, tuple2.Item3);
			}
			string text7 = ((array3[8].Length > 0) ? ("RAID: " + array3[8]) : ((text3.Length > 0) ? text3 : "-"));
			(int, int, int) tuple3 = ((array3[8].Length > 0 || text3.Length > 0) ? Theme.Warn : Theme.Dim);
			UiDraw.Text(text7, x6, num2 + 0.001f, 0.22f, tuple3.Item1, tuple3.Item2, tuple3.Item3);
			num2 += num4;
		}
		float num11 = y + h - 0.066f;
		string text8 = ((list.Count > num5) ? ("Rows " + (Scroll + 1) + "-" + Math.Min(list.Count, Scroll + num5) + " of " + list.Count + "  (Up/Down to scroll)") : (list.Count + " districts"));
		Theme.Body(text8 + "    Yours: " + num3 + "    YOU = your outfit    Pushback: noticed > warned off > leaning on you > RAID" + ((text2 != null) ? "    * = open favour" : ""), num, num11, 0.22f);
		if (num3 == 0)
		{
			Theme.Body("Ground moves slowly: days in a town, men stationed, storekeeper deals, paying off the law, favours (Respect). 20+ and ahead of the owners = yours.", num, num11 + 0.024f, 0.22f);
		}
	}

	private static string StatePath()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE", "outfit_turf.txt");
	}

	private static void LoadState()
	{
		_stateLoaded = true;
		try
		{
			string path = StatePath();
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				if (array2[0] == "G" && array2.Length > 1)
				{
					if (long.TryParse(array2[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						_lastRaidMin = result;
					}
				}
				else if (!(array2[0] != "P") && array2.Length >= 6)
				{
					OutfitTurfPush outfitTurfPush = PushOf(array2[1]);
					outfitTurfPush.Stage = Int(array2[2]);
					outfitTurfPush.MeAtWarn = Int(array2[3]);
					if (long.TryParse(array2[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
					{
						outfitTurfPush.StageAt = result2;
					}
					if (long.TryParse(array2[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
					{
						outfitTurfPush.LastDay = result2;
					}
				}
			}
			OutfitGang.Log("turf: pushback state loaded (" + _push.Count + " districts)");
		}
		catch (Exception ex)
		{
			Err("LoadState", ex);
		}
	}

	private static void SaveState()
	{
		_stateDirty = false;
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("G|").Append(_lastRaidMin.ToString(CultureInfo.InvariantCulture)).Append("\r\n");
			List<string> list = new List<string>(_push.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				OutfitTurfPush outfitTurfPush = _push[list[i]];
				stringBuilder.Append("P|").Append(outfitTurfPush.Key).Append('|')
					.Append(outfitTurfPush.Stage)
					.Append('|')
					.Append(outfitTurfPush.MeAtWarn)
					.Append('|')
					.Append(outfitTurfPush.StageAt.ToString(CultureInfo.InvariantCulture))
					.Append('|')
					.Append(outfitTurfPush.LastDay.ToString(CultureInfo.InvariantCulture))
					.Append("\r\n");
			}
			File.WriteAllText(StatePath(), stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			Err("SaveState", ex);
		}
	}

	private static int Int(string s)
	{
		if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static string Clean(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');
		}
		return "";
	}

	private static string Cap(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1);
		}
		return s;
	}

	private static void Err(string where, Exception ex)
	{
		if (++_errs <= 30)
		{
			OutfitGang.Log("turf error in " + where + ": " + ex.GetType().Name + ": " + ex.Message);
		}
	}
}

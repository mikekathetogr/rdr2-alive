using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Rats
{
	private static P4RatCfg _cfg = new P4RatCfg();

	private static bool _said;

	private static bool _loaded;

	private static int _at = -1000000;

	private static int _pendAt = -1000000;

	private static int _tensAt;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _dir;

	private static readonly Random Rng = new Random();

	internal static readonly List<P4Rat> Rats = new List<P4Rat>();

	internal static readonly Dictionary<string, long> ComingIntel = new Dictionary<string, long>();

	private static readonly List<P4RatNote> Pending = new List<P4RatNote>();

	private static long _lastCheck = -1L;

	internal static int Rolls;

	internal static int Turned;

	internal static int Found;

	internal static int Letters;

	internal static int Held;

	internal static string LastLine = "";

	private static Func<string> _page;

	private static bool _forceWrong;

	internal static bool HasComing(string gang, long now, int keepMin)
	{
		Load();
		if (gang != null && ComingIntel.TryGetValue(gang, out var value) && now - value >= 0)
		{
			return now - value <= keepMin;
		}
		return false;
	}

	private static void GiveIntel(P4Rat r, long now, string how)
	{
		if (r != null)
		{
			r.Intel = true;
			r.IntelAt = now;
			Log("[RATS] you now know " + r.Name + " is a rat (" + how + ") - you can spot him further off");
			Save();
		}
	}

	private static string Dir()
	{
		if (_dir == null)
		{
			_dir = Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE");
		}
		return _dir;
	}

	[SpecialName]
	internal static P4RatCfg get_Cfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 20000)
		{
			_at = tickCount;
			try
			{
				string path = Path.Combine(Dir(), "nemesis_phase4.ini");
				if (File.Exists(path))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
					if (lastWriteTimeUtc != _stamp)
					{
						_stamp = lastWriteTimeUtc;
						_cfg = P4RatRules.Parse(File.ReadAllLines(path));
						P4Log.Line("[RATS] settings read: " + (_cfg.Enabled ? "on" : "OFF") + " crew " + _cfg.CrewRats + " enemy " + _cfg.EnemyRats + " letters " + _cfg.Letters + " pressure " + _cfg.AttackPressure + " every " + _cfg.IntervalGameMin + " game min");
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4RatCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("rats ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[RATS] rats both ways (crew + every faction), background dice: " + (_cfg.Enabled ? "on" : "OFF"));
			}
		}
		return _cfg;
	}

	[SpecialName]
	internal static bool get_On()
	{
		return get_Cfg().Enabled;
	}

	private static void Log(string s)
	{
		LastLine = s;
		P4Log.Line(s);
	}

	private static void Load()
	{
		if (_loaded)
		{
			return;
		}
		_loaded = true;
		try
		{
			string path = Path.Combine(Dir(), "nemesis_rats.txt");
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				if (array2.Length >= 2 && array2[0] == "T")
				{
					long.TryParse(array2[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out _lastCheck);
				}
				else if (array2.Length >= 3 && array2[0] == "C")
				{
					if (long.TryParse(array2[2], out var result))
					{
						ComingIntel[array2[1]] = result;
					}
				}
				else if (array2.Length >= 12 && !(array2[0] != "R"))
				{
					P4Rat p4Rat = new P4Rat();
					p4Rat.Id = array2[1];
					p4Rat.Name = array2[2];
					p4Rat.Side = array2[3];
					p4Rat.Gang = array2[4];
					p4Rat.Handler = array2[5];
					p4Rat.State = array2[6];
					int.TryParse(array2[7], out p4Rat.Loyalty);
					int.TryParse(array2[8], out p4Rat.Smarts);
					long.TryParse(array2[9], out p4Rat.Since);
					p4Rat.KnowsCamp = array2[10] == "1";
					p4Rat.KnowsRoute = array2[11] == "1";
					if (array2.Length >= 14)
					{
						p4Rat.Intel = array2[12] == "1";
						long.TryParse(array2[13], out p4Rat.IntelAt);
					}
					Rats.Add(p4Rat);
				}
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("rats load", ex);
		}
	}

	private static void Save()
	{
		try
		{
			List<string> list = new List<string>();
			list.Add("T|" + _lastCheck.ToString(CultureInfo.InvariantCulture));
			for (int i = 0; i < Rats.Count; i++)
			{
				P4Rat p4Rat = Rats[i];
				list.Add("R|" + Clean(p4Rat.Id) + "|" + Clean(p4Rat.Name) + "|" + p4Rat.Side + "|" + Clean(p4Rat.Gang) + "|" + Clean(p4Rat.Handler) + "|" + p4Rat.State + "|" + p4Rat.Loyalty + "|" + p4Rat.Smarts + "|" + p4Rat.Since.ToString(CultureInfo.InvariantCulture) + "|" + (p4Rat.KnowsCamp ? "1" : "0") + "|" + (p4Rat.KnowsRoute ? "1" : "0") + "|" + (p4Rat.Intel ? "1" : "0") + "|" + p4Rat.IntelAt.ToString(CultureInfo.InvariantCulture));
			}
			foreach (KeyValuePair<string, long> item in ComingIntel)
			{
				list.Add("C|" + Clean(item.Key) + "|" + item.Value.ToString(CultureInfo.InvariantCulture));
			}
			File.WriteAllLines(Path.Combine(Dir(), "nemesis_rats.txt"), list.ToArray());
		}
		catch (Exception ex)
		{
			P4Log.Err("rats save", ex);
		}
	}

	private static string Clean(string s)
	{
		if (s != null)
		{
			return s.Replace("|", "/");
		}
		return "";
	}

	internal static P4Rat Find(string id)
	{
		Load();
		for (int i = 0; i < Rats.Count; i++)
		{
			if (Rats[i].Id == id)
			{
				return Rats[i];
			}
		}
		return null;
	}

	internal static int Count(string side)
	{
		int num = 0;
		for (int i = 0; i < Rats.Count; i++)
		{
			if (Rats[i].Side == side && Rats[i].State == "active")
			{
				num++;
			}
		}
		return num;
	}

	internal static int SmartsOf(NemesisRecord r)
	{
		if (r == null || !r.TraitsRolled)
		{
			return 1;
		}
		return (int)r.Smarts;
	}

	internal static bool ChildRec(NemesisRecord r)
	{
		if (r == null)
		{
			return false;
		}
		try
		{
			if (P4RatRules.ChildModel(r.PlainModel) || P4RatRules.ChildModel(r.LoreModel))
			{
				return true;
			}
			if (r.ModelHash != 0 && P4RatRules.ChildModel(Models.Name(r.ModelHash)))
			{
				return true;
			}
			if (r.LastHandleModel != 0 && P4RatRules.ChildModel(Models.Name(r.LastHandleModel)))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	internal static bool ChildPed(Ped p)
	{
		try
		{
			return p != null && p.Exists() && (PED._IS_PED_CHILD(p.Handle) || Kids.IsChild(p));
		}
		catch
		{
			return false;
		}
	}

	private static bool Adult(NemesisRecord r)
	{
		if (r != null && r.IsAlive && !r.PresumedDead)
		{
			return !ChildRec(r);
		}
		return false;
	}

	internal static List<string[]> CrewRows()
	{
		List<string[]> list = new List<string[]>();
		try
		{
			if (_page == null)
			{
				_page = AppDomain.CurrentDomain.GetData("OutfitMod.v1.GangPage") as Func<string>;
			}
			string text = ((_page == null) ? null : _page());
			if (string.IsNullOrEmpty(text))
			{
				return list;
			}
			string[] array = text.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].TrimEnd('\r').Split('|');
				if (array2.Length >= 17 && array2[0] == "M")
				{
					list.Add(array2);
				}
			}
		}
		catch (Exception ex)
		{
			_page = null;
			P4Log.Err("rats crew feed", ex);
		}
		return list;
	}

	internal static int CrewSmarts(NemesisMod m, string name, string traits)
	{
		try
		{
			for (int i = 0; i < m.Roster.Count; i++)
			{
				NemesisRecord nemesisRecord = m.Roster[i];
				if (nemesisRecord.Name == name && nemesisRecord.TraitsRolled)
				{
					return (int)nemesisRecord.Smarts;
				}
			}
		}
		catch
		{
		}
		string text = (traits ?? "").ToLowerInvariant();
		if (text.Contains("sharp") || text.Contains("smart") || text.Contains("clever") || text.Contains("cunning"))
		{
			return 2;
		}
		if (text.Contains("dim") || text.Contains("slow") || text.Contains("dull"))
		{
			return 0;
		}
		return 1;
	}

	private static bool CrewChild(string[] f)
	{
		string text = (f[2] + " " + f[12] + " " + f[13]).ToLowerInvariant();
		if (!text.Contains(" kid"))
		{
			return text.Contains("child");
		}
		return true;
	}

	private static string HandlerFor(NemesisMod m, string id)
	{
		Gang gang = null;
		int num = -1;
		List<Gang> list = new List<Gang>();
		Gang[] all = Gangs.All;
		if (all == null)
		{
			return null;
		}
		foreach (Gang gang2 in all)
		{
			if (gang2 != null && !m.IsDestroyed(gang2))
			{
				list.Add(gang2);
				int num2 = m.NotorietyOf(gang2);
				if (num2 > num)
				{
					num = num2;
					gang = gang2;
				}
			}
		}
		if (num <= 0 && list.Count > 0)
		{
			gang = list[(int)(P4RatRules.Hash(id + "|handler") % (uint)list.Count)];
		}
		return gang?.Id;
	}

	private static string RivalFor(string gang, string id)
	{
		List<Gang> list = new List<Gang>();
		Gang[] all = Gangs.All;
		if (all == null)
		{
			return null;
		}
		for (int i = 0; i < all.Length; i++)
		{
			if (all[i] != null && all[i].Id != gang)
			{
				list.Add(all[i]);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list[(int)(P4RatRules.Hash(id + "|rival|" + Rng.Next(1000)) % (uint)list.Count)].Id;
	}

	private static string GName(string id)
	{
		Gang gang = Gangs.ById(id);
		if (gang != null)
		{
			return gang.Name;
		}
		return id ?? "gang";
	}

	internal static bool Tick(NemesisMod m)
	{
		P4RatCfg cfg = get_Cfg();
		if (!cfg.Enabled)
		{
			return false;
		}
		Load();
		try
		{
			ProcessPending(m);
		}
		catch (Exception ex)
		{
			P4Log.Err("rats pending", ex);
		}
		long num = m.GameMinutesNow();
		if (_lastCheck < 0 || num < _lastCheck)
		{
			_lastCheck = num;
			Save();
		}
		if (num - _lastCheck >= cfg.IntervalGameMin)
		{
			_lastCheck = num;
			try
			{
				Background(m, cfg, num);
			}
			catch (Exception ex2)
			{
				P4Log.Err("rats background", ex2);
			}
			Save();
		}
		if (!cfg.EnemyRats)
		{
			return false;
		}
		return true;
	}

	internal static void Background(NemesisMod m, P4RatCfg c, long now)
	{
		Log("[RATS] background check at game min " + now + " (" + Rats.Count + " known rats)");
		bool flag = false;
		if (c.CrewRats)
		{
			CrewChecks(m, c, now);
		}
		if (c.EnemyRats)
		{
			flag = EnemyChecks(m, c, now);
		}
		if (flag)
		{
			m.SaveRoster();
			m.SaveWorld();
		}
	}

	internal static int GoneCheckNow(P4RatCfg c)
	{
		return GoneCheck(c, CrewRows());
	}

	private static int GoneCheck(P4RatCfg c, List<string[]> rows)
	{
		int num = 0;
		for (int i = 0; i < Rats.Count; i++)
		{
			P4Rat p4Rat = Rats[i];
			if (p4Rat.Side != "crew" || p4Rat.State != "active")
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < rows.Count; j++)
			{
				if (P4RatRules.CrewHere(rows[j][1], p4Rat.Id, c.CrewIdFix))
				{
					flag = true;
					break;
				}
			}
			if (!flag && rows.Count > 0)
			{
				p4Rat.State = "gone";
				num++;
				Log("[RATS] crew rat " + p4Rat.Name + " is no longer in the crew (expelled / dead) - his gang's extra attacks stop");
			}
		}
		return num;
	}

	private static void CrewChecks(NemesisMod m, P4RatCfg c, long now)
	{
		List<string[]> list = CrewRows();
		GoneCheck(c, list);
		for (int i = 0; i < list.Count; i++)
		{
			string[] array = list[i];
			if (CrewChild(array))
			{
				continue;
			}
			string id = "crew:" + array[1];
			int.TryParse(array[7], out var result);
			int smarts = CrewSmarts(m, array[2], array[13]);
			P4Rat p4Rat = Find(id);
			string text = (array[3] ?? "").ToLowerInvariant();
			bool flag = (array[14] ?? "").Length > 0 || text.Contains("camp");
			bool flag2 = text.Contains("rid") || text.Contains("follow") || text.Contains("with you");
			if (p4Rat != null && p4Rat.State == "active")
			{
				p4Rat.Loyalty = result;
				p4Rat.Smarts = smarts;
				p4Rat.KnowsCamp |= flag;
				p4Rat.KnowsRoute |= flag2;
				float bias = P4RatRules.FindBias(c, id);
				float pct = P4RatRules.FindPct(c, result, smarts, bias);
				float roll = (float)(Rng.NextDouble() * 100.0);
				Rolls++;
				bool flag3 = P4RatRules.Hit(pct, roll);
				Log("[RATS] DISCOVERY crew rat " + array[2] + " loyalty " + result + " smarts " + smarts + " tendency x" + bias.ToString("0.00") + " -> " + pct.ToString("0.0") + "% roll " + roll.ToString("0.0") + (flag3 ? " FOUND OUT" : " hidden"));
				if (flag3)
				{
					CrewFound(m, c, p4Rat, list);
				}
			}
			else
			{
				if (p4Rat != null || Count("crew") >= c.MaxCrewRats)
				{
					continue;
				}
				float bias2 = P4RatRules.TurnBias(c, id);
				float pct2 = P4RatRules.TurnPct(c, result, smarts, bias2);
				float roll2 = (float)(Rng.NextDouble() * 100.0);
				Rolls++;
				bool flag4 = P4RatRules.Hit(pct2, roll2);
				if (c.LogRolls || flag4)
				{
					Log("[RATS] TURN crew " + array[2] + " loyalty " + result + " smarts " + smarts + " tendency x" + bias2.ToString("0.00") + " -> " + pct2.ToString("0.0") + "% roll " + roll2.ToString("0.0") + (flag4 ? " TURNED" : " stays loyal"));
				}
				if (flag4)
				{
					P4Rat p4Rat2 = new P4Rat();
					p4Rat2.Id = id;
					p4Rat2.Name = array[2];
					p4Rat2.Side = "crew";
					p4Rat2.Gang = "outfit";
					p4Rat2.Handler = HandlerFor(m, id);
					p4Rat2.Loyalty = result;
					p4Rat2.Smarts = smarts;
					p4Rat2.Since = now;
					p4Rat2.KnowsCamp = flag;
					p4Rat2.KnowsRoute = flag2;
					if (p4Rat2.Handler != null)
					{
						Rats.Add(p4Rat2);
						Turned++;
						Log("[RATS] crew rat " + p4Rat2.Name + " now sells you to the " + GName(p4Rat2.Handler) + " (knows camp " + flag + ", rides with you " + flag2 + ")");
					}
				}
			}
		}
	}

	private static void CrewFound(NemesisMod m, P4RatCfg c, P4Rat rat, List<string[]> rows)
	{
		rat.State = "found";
		Found++;
		GiveIntel(rat, m.GameMinutesNow(), "found out");
		string text = null;
		for (int i = 0; i < rows.Count; i++)
		{
			if ("crew:" + rows[i][1] != rat.Id && Find("crew:" + rows[i][1]) == null && !CrewChild(rows[i]))
			{
				text = rows[i][2];
				break;
			}
		}
		P4RatNote p4RatNote = new P4RatNote();
		p4RatNote.Key = rat.Id;
		p4RatNote.Kind = "crewfound";
		p4RatNote.Who = rat.Name;
		p4RatNote.Gang = rat.Handler;
		p4RatNote.At = m.GameMinutesNow();
		p4RatNote.Text = ((text != null) ? (text + ": \"Boss, I seen " + rat.Name + " talking with " + GName(rat.Handler) + " riders. He's been selling us out.\"") : P4RatRules.Letter("a friend in town", rat.Name + " has been seen with the " + GName(rat.Handler) + ". He's selling you out."));
		Offer(m, c, p4RatNote);
	}

	private static bool EnemyChecks(NemesisMod m, P4RatCfg c, long now)
	{
		bool result = false;
		List<NemesisRecord> list = new List<NemesisRecord>(m.Roster);
		int num = Count("enemy");
		for (int i = 0; i < list.Count; i++)
		{
			NemesisRecord nemesisRecord = list[i];
			if (nemesisRecord.Gang == null || !Adult(nemesisRecord))
			{
				continue;
			}
			int loyalty = Mind.F(nemesisRecord, "Loyalty");
			int smarts = SmartsOf(nemesisRecord);
			string id = nemesisRecord.Id ?? nemesisRecord.Name;
			P4Rat p4Rat = Find(id);
			bool informant = nemesisRecord.Informant;
			if (informant || (p4Rat != null && p4Rat.State == "active"))
			{
				float bias = P4RatRules.FindBias(c, id);
				float pct = P4RatRules.FindPct(c, loyalty, smarts, bias);
				float roll = (float)(Rng.NextDouble() * 100.0);
				Rolls++;
				bool flag = m.OffStage(nemesisRecord) && P4RatRules.Hit(pct, roll);
				Log("[RATS] DISCOVERY " + nemesisRecord.Name + " (" + GName(nemesisRecord.Gang) + ", feeds " + (informant ? "you" : GName(p4Rat.Handler)) + ") loyalty " + loyalty + " smarts " + smarts + " tendency x" + bias.ToString("0.00") + " -> " + pct.ToString("0.0") + "% roll " + roll.ToString("0.0") + (flag ? " FOUND OUT" : " hidden"));
				if (flag)
				{
					EnemyFound(m, c, nemesisRecord, p4Rat, informant);
					result = true;
				}
				else if (informant && c.Letters && !RatNameLetter(m, c, nemesisRecord))
				{
					QueueLetter(m, c, nemesisRecord, "enemy", null);
				}
			}
			else
			{
				if (p4Rat != null || num >= c.MaxEnemyRats)
				{
					continue;
				}
				float bias2 = P4RatRules.TurnBias(c, id);
				float pct2 = P4RatRules.TurnPct(c, loyalty, smarts, bias2);
				float roll2 = (float)(Rng.NextDouble() * 100.0);
				Rolls++;
				bool flag2 = P4RatRules.Hit(pct2, roll2);
				if (c.LogRolls && flag2)
				{
					Log("[RATS] TURN " + nemesisRecord.Name + " (" + GName(nemesisRecord.Gang) + ") loyalty " + loyalty + " smarts " + smarts + " tendency x" + bias2.ToString("0.00") + " -> " + pct2.ToString("0.0") + "% roll " + roll2.ToString("0.0") + " TURNED");
				}
				if (!flag2)
				{
					continue;
				}
				num++;
				Turned++;
				if (Rng.Next(100) < c.FeedMikePct && nemesisRecord.HateTier != HateTier.Murderous)
				{
					nemesisRecord.Informant = true;
					nemesisRecord.InformedDay = NemesisMod.GameDayKey();
					result = true;
					m.History(nemesisRecord, "TURNED INFORMER for you - he sends word on his own", Theme.Warn);
					Log("[RATS] " + nemesisRecord.Name + " (" + GName(nemesisRecord.Gang) + ") now feeds YOU");
					continue;
				}
				P4Rat p4Rat2 = new P4Rat();
				p4Rat2.Id = id;
				p4Rat2.Name = nemesisRecord.Name;
				p4Rat2.Side = "enemy";
				p4Rat2.Gang = nemesisRecord.Gang;
				p4Rat2.Handler = RivalFor(nemesisRecord.Gang, id);
				p4Rat2.Loyalty = loyalty;
				p4Rat2.Smarts = smarts;
				p4Rat2.Since = now;
				if (p4Rat2.Handler != null)
				{
					Rats.Add(p4Rat2);
					Log("[RATS] " + nemesisRecord.Name + " (" + GName(nemesisRecord.Gang) + ") now feeds the " + GName(p4Rat2.Handler) + " (he carries their letters)");
				}
			}
		}
		return result;
	}

	internal static void ForceExpose(NemesisMod m, NemesisRecord r)
	{
		Load();
		EnemyFound(m, get_Cfg(), r, Find(r.Id ?? r.Name), informer: true);
		m.SaveRoster();
		m.SaveWorld();
		Save();
	}

	internal static void SaveNow()
	{
		Save();
	}

	internal static string ToldTip(NemesisMod m, NemesisRecord r, bool lie)
	{
		P4RatCfg cfg = get_Cfg();
		Load();
		P4Rat p4Rat = Find(r.Id ?? r.Name);
		string text = ((p4Rat != null && p4Rat.Side == "enemy") ? p4Rat.Handler : null);
		_forceWrong = lie;
		string text2;
		Plan markPlan;
		try
		{
			text2 = BuildLetter(m, cfg, r, r.Name, r.Gang, text, P4RatRules.Kind(Rng.Next(4), text != null), (!lie) ? 2 : 0, out markPlan);
		}
		finally
		{
			_forceWrong = false;
		}
		if (text2 == null)
		{
			return null;
		}
		string text3 = text2;
		int num = text3.IndexOf(": ");
		if (num >= 0 && num < 60)
		{
			text3 = text3.Substring(num + 2);
		}
		if (lie)
		{
			markPlan = null;
			Plan plan = null;
			Gang gang = Gangs.ById(r.Gang);
			if (gang != null)
			{
				plan = m.FactionJob(gang, create: false);
			}
			if (plan != null && !plan.Done && plan.DueAt > m.GameMinutesNow() && text3.Contains(plan.Title))
			{
				P4LetterJobs.LieTrap(m, r, plan);
			}
		}
		if (markPlan != null)
		{
			markPlan.Known = true;
			markPlan.ToldBy = r.Id;
			markPlan.ToldAbout = "turned (told you)";
			m.SaveWorld();
			m.RefreshPlanBlips();
		}
		Log("[RATS] TURNHIM told tip from " + r.Name + (lie ? " (a LIE, [Intel] ToldLieChance)" : "") + ": " + text3);
		return P4LetterRules.Told(r.Name, text3);
	}

	private static void EnemyFound(NemesisMod m, P4RatCfg c, NemesisRecord r, P4Rat rat, bool informer)
	{
		Found++;
		if (rat != null)
		{
			rat.State = "found";
		}
		Gang gang = Gangs.ById(r.Gang);
		long num = m.GameMinutesNow();
		string text = GName(r.Gang);
		bool flag = Rng.Next(100) < 70;
		if (informer)
		{
			r.Informant = false;
			if (gang != null)
			{
				m.AddNotoriety(gang, 5, "found out you turned " + r.Name);
			}
		}
		P4RatNote p4RatNote = new P4RatNote();
		p4RatNote.Key = r.Id;
		p4RatNote.Kind = "exposed";
		p4RatNote.Gang = r.Gang;
		p4RatNote.Who = r.Name;
		p4RatNote.At = num;
		if (flag)
		{
			WorldEvent worldEvent = m.NewEvent("FEUD", num);
			worldEvent.Gangs.Add(r.Gang ?? "");
			worldEvent.Place = "in camp";
			worldEvent.Title = "The " + text + " found out " + r.Name + " was a rat";
			WorldPart worldPart = m.PartFor(r, "FOUND OUT", "a rat");
			worldEvent.People.Add(worldPart);
			m.OffscreenDeath(r, worldEvent, worldPart, "his own gang", gun: true);
			worldEvent.Heard = informer;
			m.Chronicle.Events.Add(worldEvent);
			p4RatNote.Text = "The " + text + " found out " + r.Name + " was your informer.";
		}
		else
		{
			m.History(r, "FOUND OUT by his gang - he ran", Theme.Warn);
			Mind.SetGoal(r, new Goal
			{
				Type = "Settle",
				Text = "get away from his gang - out of this life",
				Since = num
			});
			p4RatNote.Text = r.Name + " is gone. The " + text + " found out he was talking to you.";
		}
		Log("[RATS] " + r.Name + " found out by the " + text + " -> " + (flag ? "killed" : "ran"));
		if (informer)
		{
			Offer(m, c, p4RatNote);
		}
	}

	internal static float PressureFor(string gang)
	{
		P4RatCfg cfg = get_Cfg();
		if (!cfg.Enabled || !cfg.CrewRats || !cfg.AttackPressure)
		{
			return 0f;
		}
		Load();
		float num = 0f;
		for (int i = 0; i < Rats.Count; i++)
		{
			P4Rat p4Rat = Rats[i];
			if (p4Rat.Side == "crew" && p4Rat.State == "active" && (gang == null || p4Rat.Handler == gang))
			{
				num += P4RatRules.Pressure(p4Rat.Loyalty, p4Rat.KnowsCamp, p4Rat.KnowsRoute);
			}
		}
		return num;
	}

	internal static void TensionAfter(NemesisMod m)
	{
		int tickCount = Environment.TickCount;
		int num = tickCount - _tensAt;
		_tensAt = tickCount;
		if (num <= 0 || num > 2000)
		{
			return;
		}
		P4RatCfg cfg = get_Cfg();
		if (!cfg.Enabled)
		{
			return;
		}
		float num2 = PressureFor(null);
		if (num2 <= 0f)
		{
			return;
		}
		float num3 = P4RatRules.TensionAdd(cfg, num2, (float)num / 60000f);
		if (!(num3 <= 0f))
		{
			float fireLevel = m.FireLevel;
			float num4 = m.Tension + num3;
			if (num4 > fireLevel)
			{
				num4 = ((m.Tension > fireLevel) ? m.Tension : fireLevel);
			}
			m.Tension = ((num4 > 100f) ? 100f : num4);
		}
	}

	internal static float SizeTerm(string gang)
	{
		float num = PressureFor(gang);
		if (num <= 0f)
		{
			return 0f;
		}
		float num2 = P4RatRules.SizeTerm(get_Cfg(), num);
		if (num2 > 0f)
		{
			Log("[RATS] squad from the " + GName(gang) + ": a rat in your crew adds +" + num2.ToString("0.00") + " to the threat score");
		}
		return num2;
	}

	internal static string BuildLetter(NemesisMod m, P4RatCfg c, NemesisRecord r, string from, string gang, string rival, string kind, int smarts, out Plan markPlan)
	{
		markPlan = null;
		long num = m.GameMinutesNow();
		bool oldRight = Rng.Next(100) < P4RatRules.AccPct(c, smarts);
		P4LetterCfg cfg = P4LetterJobs.get_Cfg();
		oldRight = P4LetterRules.LetterRight(cfg.IntelEnabled, Rng.Next(100), cfg.LetterLieChance, oldRight);
		if (_forceWrong)
		{
			oldRight = false;
		}
		string text = (oldRight ? "" : " I think. Can't swear to it.");
		Gang gang2 = Gangs.ById(gang);
		string text2 = GName(gang);
		if (kind == "rival" && rival != null)
		{
			Gang gang3 = Gangs.ById(rival);
			Plan plan = ((gang3 == null) ? null : m.FactionJob(gang3, create: false));
			if (plan != null && !P4Leads.Allowed(plan.X, plan.Y))
			{
				P4Log.Line("[LEADCAP] letter: the " + GName(rival) + "'s job is too far from you - not used");
				plan = null;
			}
			if (plan != null && !plan.Done && plan.DueAt > num)
			{
				if (oldRight)
				{
					markPlan = plan;
				}
				P4Leads.Picked("plan '" + plan.Title + "'", plan.X, plan.Y);
				return P4RatRules.Letter(from, "the " + GName(rival) + " mean to " + plan.Title + " - " + m.WhenShown(plan.DueAt) + "." + text);
			}
			kind = "plan";
		}
		if (kind == "camp")
		{
			CampSite campSite = null;
			CampSite campSite2 = null;
			CampSite[] gameGangCamps = Camps.GameGangCamps;
			int num2 = 0;
			while (gameGangCamps != null && num2 < gameGangCamps.Length)
			{
				string text3 = ((CampSite.OwnerOf != null) ? (CampSite.OwnerOf(gameGangCamps[num2]) ?? gameGangCamps[num2].Gang) : gameGangCamps[num2].Gang);
				if (text3 == gang && campSite == null)
				{
					campSite = gameGangCamps[num2];
				}
				else if (text3 != gang && campSite2 == null)
				{
					campSite2 = gameGangCamps[num2];
				}
				num2++;
			}
			if (P4Leads.get_On())
			{
				campSite = null;
				campSite2 = null;
				float num3 = float.MaxValue;
				float num4 = float.MaxValue;
				int num5 = 0;
				while (gameGangCamps != null && num5 < gameGangCamps.Length)
				{
					if (P4Leads.Allowed(gameGangCamps[num5].X, gameGangCamps[num5].Y))
					{
						P4Leads.Me(out var x, out var y);
						float num6 = P4LeadRules.Dist(x, y, gameGangCamps[num5].X, gameGangCamps[num5].Y);
						if (((CampSite.OwnerOf != null) ? (CampSite.OwnerOf(gameGangCamps[num5]) ?? gameGangCamps[num5].Gang) : gameGangCamps[num5].Gang) == gang)
						{
							if (num6 < num3)
							{
								num3 = num6;
								campSite = gameGangCamps[num5];
							}
						}
						else if (num6 < num4)
						{
							num4 = num6;
							campSite2 = gameGangCamps[num5];
						}
					}
					num5++;
				}
			}
			CampSite campSite3 = (oldRight ? campSite : (campSite2 ?? campSite));
			if (campSite3 != null)
			{
				P4Informants.NotePlace(campSite3.Label, campSite3.X, campSite3.Y, campSite3.Z);
			}
			if (campSite3 != null)
			{
				P4Leads.Picked("camp " + campSite3.Label, campSite3.X, campSite3.Y);
			}
			if (campSite3 != null)
			{
				return P4RatRules.Letter(from, "the " + text2 + " are camped at " + campSite3.Label + ((campSite3.Region != null) ? (" (" + campSite3.Region + ")") : "") + "." + text);
			}
			kind = "plan";
		}
		if (kind == "coming")
		{
			List<string> list = new List<string>();
			for (int i = 0; i < m.Roster.Count; i++)
			{
				if (list.Count >= 3)
				{
					break;
				}
				NemesisRecord nemesisRecord = m.Roster[i];
				if (!(nemesisRecord.Gang != gang) && Adult(nemesisRecord) && nemesisRecord.CanHunt && nemesisRecord != r && m.IntentOf(nemesisRecord) == Intent.Hunts && !(m.Config.ComingLetterSkipsBosses && NemesisBossHome.Barred(nemesisRecord)))
				{
					list.Add(nemesisRecord.Name);
				}
			}
			if (list.Count > 0)
			{
				if (!oldRight && list.Count > 1)
				{
					list.RemoveAt(list.Count - 1);
				}
				return P4RatRules.Letter(from, string.Join(", ", list.ToArray()) + " of the " + text2 + ((list.Count == 1) ? " is" : " are") + " coming for you." + text);
			}
			kind = "plan";
		}
		Plan plan2 = ((gang2 == null) ? null : m.FactionJob(gang2));
		if (plan2 == null || plan2.Done || plan2.DueAt <= num)
		{
			return null;
		}
		if (!P4Leads.Allowed(plan2.X, plan2.Y))
		{
			P4Leads.LettersHeld++;
			P4Log.Line("[LEADCAP] letter about the " + text2 + "'s job '" + plan2.Title + "' held: further than the cap from you (no letter now)");
			return null;
		}
		P4Leads.Picked("plan '" + plan2.Title + "'", plan2.X, plan2.Y);
		if (oldRight)
		{
			markPlan = plan2;
		}
		return P4RatRules.Letter(from, "the " + text2 + " mean to " + plan2.Title + " - " + m.WhenShown(plan2.DueAt) + "." + text);
	}

	private static bool RatNameLetter(NemesisMod m, P4RatCfg c, NemesisRecord inf)
	{
		if (Rng.Next(100) >= 30)
		{
			return false;
		}
		for (int i = 0; i < Rats.Count; i++)
		{
			P4Rat p4Rat = Rats[i];
			if (!(p4Rat.State != "active") && !p4Rat.Intel && !(p4Rat.Id == inf.Id))
			{
				string text = null;
				if (p4Rat.Side == "crew" && p4Rat.Handler == inf.Gang)
				{
					text = "your man " + p4Rat.Name + " has been selling you to the " + GName(p4Rat.Handler) + ".";
				}
				else if (p4Rat.Side == "enemy" && p4Rat.Gang == inf.Gang)
				{
					text = p4Rat.Name + " of the " + GName(p4Rat.Gang) + " is carrying word to the " + GName(p4Rat.Handler) + ".";
				}
				if (text != null)
				{
					P4RatNote p4RatNote = new P4RatNote();
					p4RatNote.Key = p4Rat.Id;
					p4RatNote.Kind = "ratname";
					p4RatNote.Who = inf.Name;
					p4RatNote.Gang = inf.Gang;
					p4RatNote.At = m.GameMinutesNow();
					p4RatNote.Text = P4RatRules.Letter(inf.Name, text);
					Log("[RATS] letter (rat named) from " + inf.Name + ": " + p4RatNote.Text);
					Offer(m, c, p4RatNote);
					return true;
				}
			}
		}
		return false;
	}

	private static void QueueLetter(NemesisMod m, P4RatCfg c, NemesisRecord r, string why, string kindWanted)
	{
		if (r == null || !Adult(r) || r.Gang == null)
		{
			return;
		}
		P4Rat p4Rat = Find(r.Id ?? r.Name);
		string text = ((p4Rat != null && p4Rat.Side == "enemy") ? p4Rat.Handler : null);
		string text2 = kindWanted ?? ((PressureFor(r.Gang) > 0f && Rng.Next(2) == 0) ? "coming" : P4RatRules.Kind(Rng.Next(4), text != null));
		Plan markPlan;
		string text3 = BuildLetter(m, c, r, r.Name, r.Gang, text, text2, SmartsOf(r), out markPlan);
		if (text3 == null)
		{
			Log("[RATS] no letter from " + r.Name + " (" + why + "): nothing he knows is open");
			return;
		}
		P4RatNote p4RatNote = new P4RatNote();
		p4RatNote.Key = r.Id;
		p4RatNote.Kind = ((text2 == "coming") ? "coming" : "letter");
		p4RatNote.Who = r.Name;
		p4RatNote.Gang = r.Gang;
		p4RatNote.At = m.GameMinutesNow();
		p4RatNote.Text = text3;
		if (markPlan != null)
		{
			markPlan.Known = true;
			markPlan.ToldBy = r.Id;
			markPlan.ToldAbout = "their orders (letter)";
			m.SaveWorld();
			m.RefreshPlanBlips();
		}
		Log("[RATS] letter (" + text2 + ", " + why + ") from " + r.Name + ": " + text3);
		Offer(m, c, p4RatNote);
	}

	internal static void ForceLetter(NemesisMod m, NemesisRecord r)
	{
		QueueLetter(m, get_Cfg(), r, "TESTBENCH forced", null);
	}

	internal static void Clear()
	{
		Load();
		Rats.Clear();
		Pending.Clear();
		Save();
	}

	internal static bool Messenger(NemesisMod m, P4RatCfg c, out string why)
	{
		why = null;
		Ped character = Game.Player.Character;
		if (character == null)
		{
			why = "no player";
			return true;
		}
		Vector3 position = character.Position;
		string text = m._currentTown ?? m.TownAt(position);
		if (text != null)
		{
			why = "in " + text;
			return true;
		}
		int handle = character.Handle;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			if (!(ped == null) && ped.Handle != handle && !((ped.Position - position).Length() > c.PersonM))
			{
				int handle2 = ped.Handle;
				if (!ped.IsDead && PED.IS_PED_HUMAN(handle2) && !PED.IS_PED_IN_COMBAT(handle2, handle))
				{
					why = "a person within " + c.PersonM.ToString("0") + " m";
					return true;
				}
			}
		}
		why = "alone";
		return false;
	}

	private static void Offer(NemesisMod m, P4RatCfg c, P4RatNote p)
	{
		string why = null;
		bool flag = true;
		if (c.IsolationGate)
		{
			try
			{
				flag = Messenger(m, c, out why);
			}
			catch (Exception ex)
			{
				P4Log.Err("rats isolation", ex);
				flag = true;
			}
		}
		if (flag)
		{
			Deliver(m, p);
			return;
		}
		Held++;
		for (int i = 0; i < Pending.Count; i++)
		{
			if (Pending[i].Key == p.Key && Pending[i].Kind == p.Kind)
			{
				Pending.RemoveAt(i);
				break;
			}
		}
		Pending.Add(p);
		while (Pending.Count > 8)
		{
			Pending.RemoveAt(0);
		}
		Log("[RATS] held back (" + why + "): " + p.Kind + " from " + p.Who);
	}

	private static void Deliver(NemesisMod m, P4RatNote p)
	{
		if (p.Kind == "exposed")
		{
			m.DeathNotice(p.Text);
		}
		else
		{
			m.ReplyNotice(p.Text);
		}
		if (p.Kind == "coming" && p.Gang != null)
		{
			ComingIntel[p.Gang] = m.GameMinutesNow();
			Save();
		}
		if (p.Kind == "ratname")
		{
			GiveIntel(Find(p.Key), m.GameMinutesNow(), "a letter named him");
		}
		Letters++;
		try
		{
			P4Informants.NoteLetter(m, p.Kind, p.Who, p.Gang, p.Key, p.Text);
		}
		catch (Exception ex)
		{
			P4Log.Err("informants note letter", ex);
		}
		Log("[RATS] shown (" + p.Kind + "): " + p.Text);
	}

	private static void ProcessPending(NemesisMod m)
	{
		if (Pending.Count == 0)
		{
			return;
		}
		int tickCount = Environment.TickCount;
		if (tickCount - _pendAt < 3000)
		{
			return;
		}
		_pendAt = tickCount;
		P4RatCfg cfg = get_Cfg();
		long num = m.GameMinutesNow();
		bool flag;
		try
		{
			flag = Messenger(m, cfg, out var _);
		}
		catch
		{
			flag = true;
		}
		for (int num2 = Pending.Count - 1; num2 >= 0; num2--)
		{
			P4RatNote p4RatNote = Pending[num2];
			if (num - p4RatNote.At > cfg.DeferMaxGameMin)
			{
				Pending.RemoveAt(num2);
				Log("[RATS] " + p4RatNote.Kind + " from " + p4RatNote.Who + " dropped (too old)");
			}
			else if (flag)
			{
				Pending.RemoveAt(num2);
				Deliver(m, p4RatNote);
			}
		}
	}

	private static bool CaptiveOk(NemesisMod.Interrogation it)
	{
		if (it == null || it.Rec == null || it.Rec.Gang == null || !Adult(it.Rec))
		{
			return false;
		}
		if (it.Ped != null && ChildPed(it.Ped))
		{
			return false;
		}
		return true;
	}

	private static bool Carries(P4RatCfg c, NemesisRecord r)
	{
		P4Rat p4Rat = Find(r.Id ?? r.Name);
		if (p4Rat != null && p4Rat.Side == "enemy" && p4Rat.State == "active")
		{
			return true;
		}
		return P4RatRules.U01(r.Id ?? r.Name, "carry", c.Seed) * 100f < (float)c.CarryNormalPct;
	}

	internal static void AddRow(NemesisMod m, NemesisMod.Convo c)
	{
		P4RatCfg cfg = get_Cfg();
		if (!cfg.Enabled || c == null || !CaptiveOk(c.It))
		{
			return;
		}
		if (cfg.FamilyThreat && !c.Used.Contains("iratfamily"))
		{
			NemesisMod.ConvoOption convoOption = new NemesisMod.ConvoOption();
			convoOption.Key = "iratfamily";
			convoOption.Text = Pron.Her("[Threaten his family]", NemesisMod.Fem(c.It.Rec));
			convoOption.Enabled = true;
			int num = -1;
			for (int i = 0; i < c.Options.Count; i++)
			{
				if (c.Options[i].Key == "ithreat")
				{
					num = i + 1;
					break;
				}
			}
			if (num < 0 || num > c.Options.Count)
			{
				c.Options.Add(convoOption);
			}
			else
			{
				c.Options.Insert(num, convoOption);
			}
		}
		if (!cfg.CarryLetter || c.Used.Contains("iratpapers") || !Carries(cfg, c.It.Rec))
		{
			return;
		}
		NemesisMod.ConvoOption convoOption2 = new NemesisMod.ConvoOption();
		convoOption2.Key = "iratpapers";
		convoOption2.Text = Pron.Her("[Go through his coat for papers]", NemesisMod.Fem(c.It.Rec));
		convoOption2.Enabled = true;
		int num2 = -1;
		for (int j = 0; j < c.Options.Count; j++)
		{
			if (c.Options[j].Key == "idone")
			{
				num2 = j;
				break;
			}
		}
		if (num2 < 0)
		{
			c.Options.Add(convoOption2);
		}
		else
		{
			c.Options.Insert(num2, convoOption2);
		}
	}

	internal static bool ChooseBefore(NemesisMod m, NemesisMod.Convo c, NemesisMod.ConvoOption o)
	{
		if (o != null && o.Key == "iratfamily")
		{
			Family(m, c);
			return true;
		}
		if (o == null || o.Key != "iratpapers")
		{
			return false;
		}
		P4RatCfg cfg = get_Cfg();
		c.Used.Add("iratpapers");
		NemesisRecord nemesisRecord = ((c.It == null) ? null : c.It.Rec);
		if (!cfg.Enabled || nemesisRecord == null || !CaptiveOk(c.It))
		{
			m.BuildOptions(c);
			return true;
		}
		P4Rat p4Rat = Find(nemesisRecord.Id ?? nemesisRecord.Name);
		string text = ((p4Rat != null && p4Rat.Side == "enemy") ? p4Rat.Handler : null);
		Plan markPlan;
		string text2 = BuildLetter(m, cfg, nemesisRecord, (text != null) ? ("the " + GName(text) + " to " + nemesisRecord.Name) : ("his boss to " + nemesisRecord.Name), text ?? nemesisRecord.Gang, text, (text != null) ? "rival" : "plan", SmartsOf(nemesisRecord), out markPlan);
		if (text != null && text2 != null)
		{
			text2 = text2.Replace("the " + GName(text) + " mean to", "we mean to");
		}
		if (text2 == null)
		{
			c.Line = "Ain't nothing in there but tobacco.";
			Log("[RATS] papers on " + nemesisRecord.Name + ": nothing open");
		}
		else
		{
			if (markPlan != null)
			{
				markPlan.Known = true;
				markPlan.ToldBy = nemesisRecord.Id;
				markPlan.ToldAbout = "a letter he carried";
				m.SaveWorld();
				m.RefreshPlanBlips();
			}
			c.Line = "That ain't yours to read.";
			Letters++;
			m.ReplyNotice(text2);
			try
			{
				P4Informants.NoteLetter(m, "papers", nemesisRecord.Name, text ?? nemesisRecord.Gang, nemesisRecord.Id, text2);
			}
			catch (Exception ex)
			{
				P4Log.Err("informants note papers", ex);
			}
			if (p4Rat != null)
			{
				m.History(nemesisRecord, "CAUGHT CARRYING letters for the " + GName(text), Theme.Warn);
				GiveIntel(p4Rat, m.GameMinutesNow(), "caught with papers");
			}
			Log("[RATS] papers on " + nemesisRecord.Name + ": " + text2);
		}
		m.BuildOptions(c);
		return true;
	}

	private static void Family(NemesisMod m, NemesisMod.Convo c)
	{
		P4RatCfg cfg = get_Cfg();
		c.Used.Add("iratfamily");
		NemesisMod.Interrogation it = c.It;
		NemesisRecord nemesisRecord = it?.Rec;
		if (!cfg.Enabled || !cfg.FamilyThreat || nemesisRecord == null || !CaptiveOk(it))
		{
			m.BuildOptions(c);
			return;
		}
		Personality valueOrDefault = it.Temper.GetValueOrDefault(Personality.Cold);
		bool flag = valueOrDefault == Personality.Proud || valueOrDefault == Personality.Loyal || valueOrDefault == Personality.Hothead;
		int loyalty = Mind.F(nemesisRecord, "Loyalty");
		int num = SmartsOf(nemesisRecord);
		float crackPct = P4RatRules.FamilyCrackPct(cfg, it.Terror, loyalty, num, flag);
		float roll = (float)(Rng.NextDouble() * 100.0);
		float num2 = (float)(Rng.NextDouble() * 100.0);
		Rolls++;
		string text = P4RatRules.FamilyOutcome(cfg, crackPct, roll, num2, flag);
		P4LetterCfg cfg2 = P4LetterJobs.get_Cfg();
		if (cfg2.IntelEnabled && text == "lie" && num2 >= (float)P4LetterRules.ToldCap(on: true, cfg.FamilyLiePct, cfg2.ToldLieChance))
		{
			text = "refuse";
		}
		Log("[RATS] FAMILY threat " + nemesisRecord.Name + " terror " + it.Terror.ToString("0") + " loyalty " + loyalty + " smarts " + num + (flag ? " tough" : "") + " -> crack " + crackPct.ToString("0.0") + "% roll " + roll.ToString("0.0") + " => " + text);
		bool woman = NemesisMod.Fem(nemesisRecord);
		if (text == "crack" || text == "lie")
		{
			P4Rat p4Rat = Find(nemesisRecord.Id ?? nemesisRecord.Name);
			string text2 = ((p4Rat != null && p4Rat.Side == "enemy") ? p4Rat.Handler : null);
			bool flag2 = (_forceWrong = text == "lie" && P4LetterJobs.get_Cfg().IntelEnabled);
			string text3;
			Plan markPlan;
			try
			{
				text3 = BuildLetter(m, cfg, nemesisRecord, nemesisRecord.Name, nemesisRecord.Gang, text2, P4RatRules.Kind(Rng.Next(4), text2 != null), (text == "crack") ? Math.Max(num, 2) : 0, out markPlan);
			}
			finally
			{
				_forceWrong = false;
			}
			if (flag2 && text3 != null)
			{
				string text4 = text3;
				int num3 = text4.IndexOf(": ");
				if (num3 >= 0 && num3 < 60)
				{
					text4 = text4.Substring(num3 + 2);
				}
				text3 = P4LetterRules.Told(nemesisRecord.Name, text4);
				Plan plan = null;
				Gang gang = Gangs.ById(nemesisRecord.Gang);
				if (gang != null)
				{
					plan = m.FactionJob(gang, create: false);
				}
				if (plan != null && !plan.Done && plan.DueAt > m.GameMinutesNow() && text3.Contains(plan.Title))
				{
					P4LetterJobs.LieTrap(m, nemesisRecord, plan);
				}
			}
			if (text == "lie")
			{
				markPlan = null;
			}
			if (text3 != null)
			{
				if (markPlan != null)
				{
					markPlan.Known = true;
					markPlan.ToldBy = nemesisRecord.Id;
					markPlan.ToldAbout = "threatened (letter)";
					m.SaveWorld();
					m.RefreshPlanBlips();
				}
				P4RatNote p4RatNote = new P4RatNote();
				p4RatNote.Key = nemesisRecord.Id;
				p4RatNote.Kind = "letter";
				p4RatNote.Who = nemesisRecord.Name;
				p4RatNote.Gang = nemesisRecord.Gang;
				p4RatNote.At = m.GameMinutesNow();
				p4RatNote.Text = text3;
				Offer(m, cfg, p4RatNote);
			}
			c.Line = ((text == "crack") ? "Leave them out of it! All right - I'll write it down. Everything." : "Fine. Fine! I'll tell you where they are.");
		}
		else
		{
			c.Line = InterroLines.Pick("threat_defy", it.Gang, valueOrDefault, Rng, null, null, m.LeaderOut(it.Gang, nemesisRecord), woman) ?? "You go near my family and they'll hang you from a tree.";
		}
		string text5 = null;
		try
		{
			text5 = Witness(m, cfg, it.Ped);
		}
		catch (Exception ex)
		{
			P4Log.Err("rats family witness", ex);
		}
		Gang gang2 = Gangs.ById(nemesisRecord.Gang);
		if (text5 != null && gang2 != null && cfg.FamilyNotoriety > 0)
		{
			m.AddNotoriety(gang2, cfg.FamilyNotoriety, "threatened " + nemesisRecord.Name + "'s family");
			Log("[RATS] family threat seen by " + text5 + " -> " + gang2.Name + " notoriety +" + cfg.FamilyNotoriety);
		}
		else
		{
			Log("[RATS] family threat: nobody saw it, no anger");
		}
		m.SaveRoster();
		m.BuildOptions(c);
	}

	internal static string Witness(NemesisMod m, P4RatCfg cfg, Ped captive)
	{
		Ped character = Game.Player.Character;
		if (character == null)
		{
			return null;
		}
		Vector3 position = character.Position;
		int handle = character.Handle;
		int num = ((!(captive == null)) ? captive.Handle : 0);
		int groupId = PLAYER.GET_PLAYER_GROUP(PLAYER.PLAYER_ID());
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			if (!(ped == null))
			{
				int handle2 = ped.Handle;
				if (handle2 != handle && handle2 != num && !ped.IsDead && PED.IS_PED_HUMAN(handle2) && !((ped.Position - position).Length() > cfg.PersonM) && !m.IsCompanionKiller(handle2) && !PED.IS_PED_GROUP_MEMBER(handle2, groupId, p2: false))
				{
					return "a person " + (ped.Position - position).Length().ToString("0") + " m away";
				}
			}
		}
		return null;
	}

	internal static void ChooseAfter(NemesisMod m, NemesisMod.Convo c, NemesisMod.ConvoOption o, bool wasInformant)
	{
		if (o == null)
		{
			return;
		}
		string key = o.Key;
		if (key != "ibribe" && key != "ithreat" && key != "irelease")
		{
			return;
		}
		P4RatCfg cfg = get_Cfg();
		if (!cfg.Enabled || c == null || !CaptiveOk(c.It))
		{
			return;
		}
		NemesisRecord rec = c.It.Rec;
		string id = rec.Id ?? rec.Name;
		int num = Mind.F(rec, "Loyalty");
		SmartsOf(rec);
		P4Rat p4Rat = Find(id);
		if (p4Rat != null && p4Rat.Side == "enemy" && p4Rat.State == "active" && key != "irelease")
		{
			float num2 = P4RatRules.TurnBias(cfg, id);
			float pct = (float)cfg.PressFlipPct * num2 * (1f + (100f - (float)num) / 200f);
			float roll = (float)(Rng.NextDouble() * 100.0);
			Rolls++;
			bool flag = P4RatRules.Hit(pct, roll);
			Log("[RATS] PRESS " + rec.Name + " (feeds the " + GName(p4Rat.Handler) + ") by " + key + ": " + pct.ToString("0.0") + "% roll " + roll.ToString("0.0") + (flag ? " -> sells out his handler, works for you" : " -> holds"));
			if (flag)
			{
				p4Rat.State = "flipped";
				rec.Informant = true;
				rec.InformedDay = NemesisMod.GameDayKey();
				m.History(rec, "SOLD OUT the " + GName(p4Rat.Handler) + " - works for you now", Theme.Warn);
				if (cfg.InterroLetters)
				{
					QueueLetter(m, cfg, rec, "sold out his handler", "rival");
				}
				Save();
				m.SaveRoster();
				return;
			}
		}
		if (cfg.InterroLetters && cfg.Letters && (wasInformant || !rec.Informant || !(key == "irelease")))
		{
			int num3 = P4RatRules.LetterPct(cfg, key, num);
			int num4 = Rng.Next(100);
			Rolls++;
			bool flag2 = num4 < num3;
			Log("[RATS] interrogation " + key + " " + rec.Name + " loyalty " + num + ": letter " + num3 + "% roll " + num4 + (flag2 ? " -> a letter" : " -> nothing"));
			if (flag2)
			{
				QueueLetter(m, cfg, rec, (key == "irelease") ? "let go, sent word later" : ((key == "ibribe") ? "paid" : "threatened"), null);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Informants
{
	internal const string TalkKey = "p4turn";

	internal const string InterroKey = "p4iturn";

	private static P4InfCfg _cfg = new P4InfCfg();

	private static int _at = -1000000;

	private static int _tick;

	private static int _stTick;

	private static int _bTick;

	private static int _bTry;

	private static DateTime _stamp = DateTime.MinValue;

	private static bool _loaded;

	private static bool _said;

	private static bool _up;

	private static string _dir;

	private static readonly Random Rng = new Random();

	internal static readonly List<P4Inf> Infs = new List<P4Inf>();

	internal static readonly List<P4RatLetter> RatLetters = new List<P4RatLetter>();

	internal static readonly List<string> News = new List<string>();

	internal static readonly List<string> Flips = new List<string>();

	internal static int FlipSeq;

	private static bool _flipUp;

	public const string FlipContract = "nemesis-informant-flips 1.0 (BUG-96): lines FL|1|<seq>|<ped handle>|<record id>|<name>, oldest first, last 20";

	private static readonly Dictionary<string, int> _saidNo = new Dictionary<string, int>();

	private static readonly Dictionary<string, float[]> _places = new Dictionary<string, float[]>();

	internal static string ForceNext;

	internal static string LastLine = "";

	internal static string BId;

	internal static string BName;

	internal static string BGang;

	internal static string BPhase = "";

	internal static string BEnd = "";

	internal static long BArmed;

	internal static long BStrikeAt;

	internal static long BWindowEnd;

	internal static long BNextWarn;

	internal static long LastBetray;

	internal static long BLastCheck = -1L;

	internal static int BWarns;

	internal static int BWarnDone;

	internal static int BPed;

	internal static int BReasserts;

	internal static int BFightAt;

	internal static int BFarSince;

	internal static bool BLieSaid;

	internal static bool BHeld;

	internal static bool BTest;

	private static string Dir()
	{
		if (_dir == null)
		{
			_dir = Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE");
		}
		return _dir;
	}

	[SpecialName]
	internal static P4InfCfg get_Cfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 20000 || tickCount < _at)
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
						_cfg = P4InfRules.Parse(File.ReadAllLines(path));
						Log("[INFORMANTS] settings read: " + (_cfg.Enabled ? "on" : "OFF") + " turn option " + _cfg.TurnOption + " crew betrayal " + _cfg.CrewBetrayal + " store rat letters " + _cfg.StoreRatLetters);
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4InfCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("informants ini", ex);
			}
			if (!_said)
			{
				_said = true;
				Log("[INFORMANTS] 2.63 turn him / your informants / crew betrayal / stored rat letters: " + (_cfg.Enabled ? "on" : "OFF"));
			}
		}
		return _cfg;
	}

	private static void Log(string s)
	{
		LastLine = s;
		P4Log.Line(s);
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

	private static long L(string s)
	{
		long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private static int I(string s)
	{
		int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private static float Fv(string s)
	{
		float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private static string S(long v)
	{
		return v.ToString(CultureInfo.InvariantCulture);
	}

	private static string S(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	internal static void Load()
	{
		if (_loaded)
		{
			return;
		}
		_loaded = true;
		try
		{
			string path = Path.Combine(Dir(), "nemesis_informants.txt");
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				if (array2[0] == "I" && array2.Length >= 7)
				{
					P4Inf p4Inf = new P4Inf();
					p4Inf.Id = array2[1];
					p4Inf.Name = array2[2];
					p4Inf.Gang = array2[3];
					p4Inf.State = array2[4];
					p4Inf.At = L(array2[5]);
					p4Inf.LastWord = L(array2[6]);
					Infs.Add(p4Inf);
				}
				else if (array2[0] == "N" && array2.Length >= 2)
				{
					News.Add(array[i].Substring(2));
				}
				else if (array2[0] == "L" && array2.Length >= 10)
				{
					P4RatLetter p4RatLetter = new P4RatLetter();
					p4RatLetter.At = L(array2[1]);
					p4RatLetter.Kind = array2[2];
					p4RatLetter.From = array2[3];
					p4RatLetter.Gang = array2[4];
					p4RatLetter.Place = array2[5];
					p4RatLetter.X = Fv(array2[6]);
					p4RatLetter.Y = Fv(array2[7]);
					p4RatLetter.Z = Fv(array2[8]);
					p4RatLetter.Text = array2[9];
					RatLetters.Add(p4RatLetter);
				}
				else if (array2[0] == "B" && array2.Length >= 2)
				{
					LastBetray = L(array2[1]);
				}
				else if (array2[0] == "X" && array2.Length >= 11)
				{
					BId = array2[1];
					BName = array2[2];
					BGang = array2[3];
					BPhase = array2[4];
					BArmed = L(array2[5]);
					BStrikeAt = L(array2[6]);
					BWindowEnd = L(array2[7]);
					BWarns = I(array2[8]);
					BWarnDone = I(array2[9]);
					BNextWarn = L(array2[10]);
					if (BPhase == "fight")
					{
						BPhase = "";
					}
				}
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("informants load", ex);
		}
	}

	internal static void Save()
	{
		try
		{
			List<string> list = new List<string>();
			list.Add("B|" + S(LastBetray));
			if (!string.IsNullOrEmpty(BPhase) && BPhase != "fight")
			{
				list.Add("X|" + P4InfRules.Clean(BId) + "|" + P4InfRules.Clean(BName) + "|" + P4InfRules.Clean(BGang) + "|" + BPhase + "|" + S(BArmed) + "|" + S(BStrikeAt) + "|" + S(BWindowEnd) + "|" + BWarns + "|" + BWarnDone + "|" + S(BNextWarn));
			}
			for (int i = 0; i < Infs.Count; i++)
			{
				P4Inf p4Inf = Infs[i];
				list.Add("I|" + P4InfRules.Clean(p4Inf.Id) + "|" + P4InfRules.Clean(p4Inf.Name) + "|" + P4InfRules.Clean(p4Inf.Gang) + "|" + p4Inf.State + "|" + S(p4Inf.At) + "|" + S(p4Inf.LastWord));
			}
			for (int j = 0; j < News.Count; j++)
			{
				list.Add("N|" + News[j]);
			}
			for (int k = 0; k < RatLetters.Count; k++)
			{
				P4RatLetter p4RatLetter = RatLetters[k];
				list.Add("L|" + S(p4RatLetter.At) + "|" + P4InfRules.Clean(p4RatLetter.Kind) + "|" + P4InfRules.Clean(p4RatLetter.From) + "|" + P4InfRules.Clean(p4RatLetter.Gang) + "|" + P4InfRules.Clean(p4RatLetter.Place) + "|" + S(p4RatLetter.X) + "|" + S(p4RatLetter.Y) + "|" + S(p4RatLetter.Z) + "|" + P4InfRules.Clean(p4RatLetter.Text));
			}
			File.WriteAllLines(Path.Combine(Dir(), "nemesis_informants.txt"), list.ToArray());
		}
		catch (Exception ex)
		{
			P4Log.Err("informants save", ex);
		}
	}

	internal static P4Inf FindInf(string id)
	{
		Load();
		for (int i = 0; i < Infs.Count; i++)
		{
			if (Infs[i].Id == id)
			{
				return Infs[i];
			}
		}
		return null;
	}

	private static NemesisRecord Rec(NemesisMod m, string id)
	{
		for (int i = 0; i < m.Roster.Count; i++)
		{
			NemesisRecord nemesisRecord = m.Roster[i];
			if ((nemesisRecord.Id ?? nemesisRecord.Name) == id)
			{
				return nemesisRecord;
			}
		}
		return null;
	}

	private static void AddNews(NemesisMod m, string line)
	{
		if (line != null)
		{
			News.Add(S(m.GameMinutesNow()) + "|" + P4InfRules.Clean(line));
			while (News.Count > 12)
			{
				News.RemoveAt(0);
			}
			Log("[INFORMANTS] news: " + line);
		}
	}

	internal static void NotePlace(string label, float x, float y, float z)
	{
		if (!string.IsNullOrEmpty(label))
		{
			float[] value = new float[3] { x, y, z };
			_places[label] = value;
			if (_places.Count > 40)
			{
				_places.Clear();
			}
		}
	}

	internal static void NoteLetter(NemesisMod m, string kind, string from, string gang, string key, string text)
	{
		P4InfCfg cfg = get_Cfg();
		if (!cfg.Enabled)
		{
			return;
		}
		Load();
		long num = m.GameMinutesNow();
		bool flag = false;
		for (int i = 0; i < Infs.Count; i++)
		{
			P4Inf p4Inf = Infs[i];
			if (p4Inf.Id == key || (from != null && p4Inf.Name == from))
			{
				p4Inf.LastWord = num;
				if (p4Inf.State == "quiet")
				{
					p4Inf.State = "reporting";
				}
				flag = true;
			}
		}
		if (cfg.StoreRatLetters && !string.IsNullOrEmpty(text))
		{
			P4RatLetter p4RatLetter = new P4RatLetter();
			p4RatLetter.At = num;
			p4RatLetter.Kind = kind ?? "letter";
			p4RatLetter.From = from ?? "";
			p4RatLetter.Gang = gang ?? "";
			p4RatLetter.Text = text;
			p4RatLetter.Place = "";
			foreach (KeyValuePair<string, float[]> place in _places)
			{
				if (text.Contains(place.Key))
				{
					p4RatLetter.Place = place.Key;
					p4RatLetter.X = place.Value[0];
					p4RatLetter.Y = place.Value[1];
					p4RatLetter.Z = place.Value[2];
					break;
				}
			}
			RatLetters.Add(p4RatLetter);
			while (RatLetters.Count > cfg.KeepLetters)
			{
				RatLetters.RemoveAt(0);
			}
			Log("[INFORMANTS] letter stored (" + p4RatLetter.Kind + ((p4RatLetter.Place.Length > 0) ? (", place " + p4RatLetter.Place) : "") + "): " + text);
			flag = true;
		}
		if (flag)
		{
			Save();
		}
	}

	private static string ReadInformants()
	{
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < Infs.Count; i++)
			{
				list.Add(P4InfRules.Row(Infs[i].Name, GName(Infs[i].Gang), Infs[i].State));
			}
			return string.Join("\n", list.ToArray());
		}
		catch
		{
			return "";
		}
	}

	private static string ReadNews()
	{
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < News.Count; i++)
			{
				list.Add("NW|1|" + News[i]);
			}
			return string.Join("\n", list.ToArray());
		}
		catch
		{
			return "";
		}
	}

	private static string ReadLetters()
	{
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < RatLetters.Count; i++)
			{
				P4RatLetter p4RatLetter = RatLetters[i];
				list.Add("RL|1|" + S(p4RatLetter.At) + "|" + P4InfRules.Clean(p4RatLetter.Kind) + "|" + P4InfRules.Clean(p4RatLetter.From) + "|" + P4InfRules.Clean(p4RatLetter.Gang) + "|" + P4InfRules.Clean(p4RatLetter.Place) + "|" + S(p4RatLetter.X) + "|" + S(p4RatLetter.Y) + "|" + S(p4RatLetter.Z) + "|" + P4InfRules.Clean(p4RatLetter.Text));
			}
			return string.Join("\n", list.ToArray());
		}
		catch
		{
			return "";
		}
	}

	private static string ReadTraitor()
	{
		if (string.IsNullOrEmpty(BPhase))
		{
			return "";
		}
		return "TR|1|" + P4InfRules.Clean(BName) + "|" + BPed + "|" + P4InfRules.Clean(BGang) + "|" + BPhase;
	}

	private static void BusUp(P4InfCfg c)
	{
		bool flag = c.Enabled && c.Bus;
		FlipBusUp(c);
		if (flag == _up)
		{
			return;
		}
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			if (flag)
			{
				currentDomain.SetData("NemesisMod.v1.Informants", new Func<string>(ReadInformants));
				currentDomain.SetData("NemesisMod.v1.Informants.Version", "nemesis-informants 1.0 (2.63): lines IN|1|<name>|<gang name>|<Reporting / Gone quiet / Exposed / Gone / Dead> - words only, no numbers");
				currentDomain.SetData("NemesisMod.v1.InformantNews", new Func<string>(ReadNews));
				currentDomain.SetData("NemesisMod.v1.InformantNews.Version", "nemesis-informant-news 1.0 (2.63): lines NW|1|<game minute>|<one words-only line for Reports> (exposure, betrayal), newest last, last 12");
				currentDomain.SetData("NemesisMod.v1.RatLetters", new Func<string>(ReadLetters));
				currentDomain.SetData("NemesisMod.v1.RatLetters.Version", "nemesis-rat-letters 1.0 (2.63): lines RL|1|<game minute>|<kind>|<from>|<gang id>|<place label or empty>|<x>|<y>|<z>|<text>, newest last, last 20 (x y z 0 when no place)");
				currentDomain.SetData("NemesisMod.v1.Traitor", new Func<string>(ReadTraitor));
				currentDomain.SetData("NemesisMod.v1.Traitor.Version", "nemesis-traitor 1.0 (2.63): lines TR|1|<crew name as YOUR GANG>|<ped handle>|<gang id>|<warned / fight>");
				Log("[INFORMANTS] bus up: NemesisMod.v1.Informants / InformantNews / RatLetters / Traitor (read only)");
			}
			else
			{
				currentDomain.SetData("NemesisMod.v1.Informants", null);
				currentDomain.SetData("NemesisMod.v1.InformantNews", null);
				currentDomain.SetData("NemesisMod.v1.RatLetters", null);
				currentDomain.SetData("NemesisMod.v1.Traitor", null);
				Log("[INFORMANTS] bus down");
			}
			_up = flag;
		}
		catch (Exception ex)
		{
			P4Log.Err("informants bus", ex);
		}
	}

	private static void FlipBusUp(P4InfCfg c)
	{
		bool flag = c.Enabled && c.FlipBus;
		if (flag == _flipUp)
		{
			return;
		}
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			if (flag)
			{
				currentDomain.SetData("NemesisMod.v1.InformantFlips", new Func<string>(ReadFlips));
				currentDomain.SetData("NemesisMod.v1.InformantFlips.Version", "nemesis-informant-flips 1.0 (BUG-96): lines FL|1|<seq>|<ped handle>|<record id>|<name>, oldest first, last 20");
				Log("[INFORMANTS] flip bus up: NemesisMod.v1.InformantFlips (read only)");
			}
			else
			{
				currentDomain.SetData("NemesisMod.v1.InformantFlips", null);
				currentDomain.SetData("NemesisMod.v1.InformantFlips.Version", null);
				Log("[INFORMANTS] flip bus down");
			}
			_flipUp = flag;
		}
		catch (Exception ex)
		{
			P4Log.Err("informant flip bus up", ex);
		}
	}

	private static string ReadFlips()
	{
		try
		{
			return string.Join("\n", Flips.ToArray());
		}
		catch
		{
			return "";
		}
	}

	internal static string FlipLine(int seq, int ped, string id, string name)
	{
		return "FL|1|" + S(seq) + "|" + ped.ToString(CultureInfo.InvariantCulture) + "|" + P4InfRules.Clean(id) + "|" + P4InfRules.Clean(name);
	}

	private static void NoteFlip(Ped p, string id, string name)
	{
		int ped = 0;
		try
		{
			if (p != null)
			{
				ped = p.Handle;
			}
		}
		catch
		{
		}
		FlipSeq++;
		Flips.Add(FlipLine(FlipSeq, ped, id, name));
		while (Flips.Count > 20)
		{
			Flips.RemoveAt(0);
		}
		Log("[INFORMANTS] flip published: " + (name ?? "?") + " ped=" + ped + " id=" + id + " (seq " + FlipSeq + ")");
	}

	internal static bool Conscious(Ped p)
	{
		try
		{
			return p != null && p.Exists() && !p.IsDead && !NemesisMod.LooksKnockedOut(p);
		}
		catch
		{
			return false;
		}
	}

	private static string Id(NemesisRecord r)
	{
		return r.Id ?? r.Name;
	}

	private static bool Eligible(NemesisRecord r, Ped p)
	{
		if (r == null || r.Gang == null || !r.IsAlive || r.PresumedDead || P4Rats.ChildRec(r))
		{
			return false;
		}
		if (p != null && (P4Rats.ChildPed(p) || !Conscious(p)))
		{
			return false;
		}
		try
		{
			if (p != null && OutfitGang.IsMember(p.Handle))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private static string Blocked(NemesisRecord r)
	{
		if (r.Informant)
		{
			return Pron.Her("he already sends you word", NemesisMod.Fem(r));
		}
		if (r.HateTier == HateTier.Murderous)
		{
			return Pron.Her("he hates you too much to ever work for you", NemesisMod.Fem(r));
		}
		if (_saidNo.TryGetValue(Id(r), out var value) && value == P4Clock.Day())
		{
			return Pron.Her("he said no today", NemesisMod.Fem(r));
		}
		return null;
	}

	private static bool IsCrewPed(Ped p)
	{
		try
		{
			return p != null && OutfitGang.IsMember(p.Handle);
		}
		catch
		{
			return false;
		}
	}

	private static bool DeadPed(Ped p)
	{
		try
		{
			return p == null || !p.Exists() || p.IsDead;
		}
		catch
		{
			return true;
		}
	}

	private static bool EligibleStand(NemesisRecord r, Ped p)
	{
		if (r == null || !r.IsAlive || r.PresumedDead || P4Rats.ChildRec(r))
		{
			return false;
		}
		if (p != null && (P4Rats.ChildPed(p) || !Conscious(p)))
		{
			return false;
		}
		if (IsCrewPed(p))
		{
			return false;
		}
		return true;
	}

	private static NemesisRecord Existing(NemesisMod m, int handle)
	{
		string text = P4StandReg.MadeId(handle);
		if (text == null)
		{
			return null;
		}
		return Rec(m, text);
	}

	private static NemesisRecord StandInterro(NemesisMod m, NemesisMod.Interrogation it, P4InfCfg cfg, out string idKey)
	{
		idKey = null;
		if (it == null || it.Ped == null)
		{
			return null;
		}
		Ped ped = it.Ped;
		bool knownGang = it.Gang != null && Gangs.ById(it.Gang.Id) != null;
		if (P4InfRules.StandRow(cfg.TurnStandIns, surfaceOn: true, it.Rec != null, knownGang, IsCrewPed(ped), P4Rats.ChildPed(ped), Conscious(ped), DeadPed(ped)).Length > 0)
		{
			return null;
		}
		NemesisRecord nemesisRecord = Existing(m, ped.Handle);
		if (nemesisRecord != null)
		{
			if (!EligibleStand(nemesisRecord, ped))
			{
				return null;
			}
			return nemesisRecord;
		}
		if (it.Stand == null || !EligibleStand(it.Stand, ped))
		{
			return null;
		}
		idKey = P4StandReg.Future(ped.Handle, m.NewId(12));
		return it.Stand;
	}

	private static NemesisRecord StandTalk(NemesisMod m, NemesisMod.Convo c, NemesisMod.TalkState s, P4InfCfg cfg, out string idKey)
	{
		idKey = null;
		Ped ped = c.Ped;
		if (ped == null || s == null || s.Acq == null || s.Me == null)
		{
			return null;
		}
		Gang gang = null;
		try
		{
			gang = Gangs.ForModel((uint)ped.Model.Hash);
		}
		catch
		{
		}
		if (P4InfRules.StandRow(cfg.TurnStandIns, cfg.TurnStandInTalk, s.Rec != null, gang != null, IsCrewPed(ped), P4Rats.ChildPed(ped), Conscious(ped), DeadPed(ped)).Length > 0)
		{
			return null;
		}
		NemesisRecord nemesisRecord = Existing(m, ped.Handle);
		if (nemesisRecord != null)
		{
			if (!EligibleStand(nemesisRecord, ped))
			{
				return null;
			}
			return nemesisRecord;
		}
		if (!EligibleStand(s.Me, ped))
		{
			return null;
		}
		idKey = P4StandReg.Future(ped.Handle, m.NewId(12));
		return s.Me;
	}

	private static bool NameTaken(NemesisMod m, string name)
	{
		for (int i = 0; i < m.Roster.Count; i++)
		{
			if (m.Roster[i].Name == name)
			{
				return true;
			}
		}
		Gang[] all = Gangs.All;
		int num = 0;
		while (all != null && num < all.Length)
		{
			if (all[num] != null && all[num].LeaderName != null && all[num].LeaderName.EndsWith(name))
			{
				return true;
			}
			num++;
		}
		return false;
	}

	private static NemesisRecord MakeRecord(NemesisMod m, Ped p, Gang g, NemesisRecord src, string name, string title, string bossId, bool interrogated, string how)
	{
		int handle = p.Handle;
		NemesisRecord nemesisRecord = m.NewRecord((uint)p.Model.Hash, "", g);
		string id = P4StandReg.Future(handle, nemesisRecord.Id);
		if (Rec(m, id) == null)
		{
			nemesisRecord.Id = id;
		}
		nemesisRecord.Gang = g.Id;
		nemesisRecord.FormerGang = null;
		nemesisRecord.Rank = 1;
		nemesisRecord.Origin = GrudgeOrigin.GangMember;
		nemesisRecord.SeedMember = true;
		nemesisRecord.TimesKilledPlayer = 0;
		nemesisRecord.KilledPlayerAt = DateTime.Now;
		if (!string.IsNullOrEmpty(name) && !NameTaken(m, name))
		{
			nemesisRecord.Name = name;
			nemesisRecord.Title = title ?? "";
		}
		else if (!string.IsNullOrEmpty(name))
		{
			Log("[TURNSTANDIN] the name " + name + " is already on file - he keeps the name " + nemesisRecord.Name);
		}
		if (src != null && src.TraitsRolled)
		{
			NemesisMod.CopyTraits(src, nemesisRecord);
		}
		if (src != null && src.Personality.HasValue)
		{
			nemesisRecord.Personality = src.Personality;
		}
		nemesisRecord.KinId = null;
		nemesisRecord.KinRelation = null;
		nemesisRecord.FriendIds = new List<string>();
		nemesisRecord.Hate = 30;
		nemesisRecord.BossId = bossId;
		nemesisRecord.PersonalityKnown = true;
		if (interrogated)
		{
			nemesisRecord.TimesInterrogated = 1;
		}
		try
		{
			m.GiveHomeTown(nemesisRecord, g);
		}
		catch (Exception ex)
		{
			P4Log.Err("turnstandin hometown", ex);
		}
		nemesisRecord.Touch();
		m.History(nemesisRecord, how, Theme.Dim);
		m.Roster.Add(nemesisRecord);
		try
		{
			if (!m._worldNemeses.ContainsKey(handle))
			{
				m._worldNemeses[handle] = nemesisRecord;
			}
		}
		catch (Exception ex2)
		{
			P4Log.Err("turnstandin bind", ex2);
		}
		try
		{
			m._bulletImpact.TagVictim(handle, nemesisRecord.Id, nemesisRecord.FullName ?? "");
		}
		catch (Exception ex3)
		{
			P4Log.Err("turnstandin tag", ex3);
		}
		try
		{
			m._named.Remove(handle);
			m.ForgetPerson(handle, nemesisRecord.Name);
		}
		catch (Exception ex4)
		{
			P4Log.Err("turnstandin forget", ex4);
		}
		try
		{
			m.KeepOutfit(p, nemesisRecord);
		}
		catch (Exception ex5)
		{
			P4Log.Err("turnstandin outfit", ex5);
		}
		P4StandReg.Made(handle, nemesisRecord.Id);
		m.SaveRoster();
		Log("[TURNSTANDIN] " + nemesisRecord.Name + " (" + g.Name + ") had no Nemesis record - put on file as " + nemesisRecord.Id + " (loyalty " + Mind.F(nemesisRecord, "Loyalty") + ", smarts " + P4Rats.SmartsOf(nemesisRecord) + ")");
		return nemesisRecord;
	}

	private static bool PromoteInterro(NemesisMod m, NemesisMod.Convo c, NemesisMod.Interrogation it)
	{
		try
		{
			P4InfCfg cfg = get_Cfg();
			Ped ped = it.Ped;
			string idKey;
			NemesisRecord nemesisRecord = StandInterro(m, it, cfg, out idKey);
			if (nemesisRecord == null)
			{
				return false;
			}
			NemesisRecord nemesisRecord2 = nemesisRecord;
			if (idKey != null)
			{
				Gang gang = Gangs.ById(it.Gang.Id);
				nemesisRecord2 = MakeRecord(m, ped, gang, it.Stand, it.Stand.Name, it.Stand.Title, it.Stand.BossId, interrogated: true, "ON FILE: interrogated as a stand-in - the Turn him row made him a real man of the " + gang.Name);
			}
			it.Rec = nemesisRecord2;
			it.Shown = nemesisRecord2;
			it.Temper = nemesisRecord2.Personality ?? it.Temper;
			return true;
		}
		catch (Exception ex)
		{
			P4Log.Err("turnstandin interro", ex);
			return false;
		}
	}

	private static bool PromoteTalk(NemesisMod m, NemesisMod.Convo c, NemesisMod.TalkState s)
	{
		try
		{
			P4InfCfg cfg = get_Cfg();
			Ped ped = c.Ped;
			string idKey;
			NemesisRecord nemesisRecord = StandTalk(m, c, s, cfg, out idKey);
			if (nemesisRecord == null)
			{
				return false;
			}
			NemesisRecord rec = nemesisRecord;
			if (idKey != null)
			{
				Gang gang = Gangs.ForModel((uint)ped.Model.Hash);
				rec = MakeRecord(m, ped, gang, s.Me, s.Name, null, null, interrogated: false, "ON FILE: talked to as a stranger - the Turn him row made him a real man of the " + gang.Name);
			}
			s.Rec = rec;
			return true;
		}
		catch (Exception ex)
		{
			P4Log.Err("turnstandin talk", ex);
			return false;
		}
	}

	private static float Pct(NemesisRecord r, float terror)
	{
		int loyalty = Mind.F(r, "Loyalty");
		int smarts = P4Rats.SmartsOf(r);
		return P4InfRules.TurnPct(get_Cfg(), loyalty, smarts, P4RatRules.TurnBias(P4Rats.get_Cfg(), Id(r)), terror);
	}

	private static float Pct(NemesisRecord r, float terror, string idKey)
	{
		if (idKey == null)
		{
			return Pct(r, terror);
		}
		int loyalty = Mind.F(r, "Loyalty");
		int smarts = P4Rats.SmartsOf(r);
		return P4InfRules.TurnPct(get_Cfg(), loyalty, smarts, P4RatRules.TurnBias(P4Rats.get_Cfg(), idKey), terror);
	}

	private static NemesisMod.ConvoOption Option(string key, string text, NemesisRecord r, float terror, string idKey)
	{
		NemesisMod.ConvoOption convoOption = new NemesisMod.ConvoOption();
		convoOption.Key = key;
		convoOption.Text = text;
		convoOption.Tag = "Turn him";
		string text2 = Blocked(r);
		if (text2 != null)
		{
			convoOption.Enabled = false;
			convoOption.Note = text2;
		}
		else
		{
			convoOption.Hint = Pron.Her(P4InfRules.Word(Pct(r, terror, idKey)), NemesisMod.Fem(r));
		}
		return convoOption;
	}

	private static NemesisMod.ConvoOption Option(string key, string text, NemesisRecord r, float terror)
	{
		NemesisMod.ConvoOption convoOption = new NemesisMod.ConvoOption();
		convoOption.Key = key;
		convoOption.Text = text;
		convoOption.Tag = "Turn him";
		string text2 = Blocked(r);
		if (text2 != null)
		{
			convoOption.Enabled = false;
			convoOption.Note = text2;
		}
		else
		{
			convoOption.Hint = Pron.Her(P4InfRules.Word(Pct(r, terror)), NemesisMod.Fem(r));
		}
		return convoOption;
	}

	internal static void AddTalkRow(NemesisMod m, NemesisMod.Convo c)
	{
		P4InfCfg cfg = get_Cfg();
		if (!cfg.Enabled || !cfg.TurnOption || !cfg.TurnInTalk || c == null)
		{
			return;
		}
		NemesisMod.TalkState talk = c.Talk;
		if (talk == null || talk.Picking || talk.Intro || talk.Asking != null || talk.Asked.Contains("p4turn"))
		{
			return;
		}
		string idKey = null;
		NemesisRecord nemesisRecord = talk.Rec;
		if (nemesisRecord == null)
		{
			nemesisRecord = StandTalk(m, c, talk, cfg, out idKey);
			if (nemesisRecord == null)
			{
				return;
			}
		}
		else if (!Eligible(nemesisRecord, c.Ped))
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < c.Options.Count; i++)
		{
			if (c.Options[i].Key == "p4turn")
			{
				return;
			}
			if (c.Options[i].Key == "tbye")
			{
				num = i;
			}
		}
		NemesisMod.ConvoOption item = Option("p4turn", "\"Work for me. Send me word on your gang.\"", nemesisRecord, 0f, idKey);
		if (num < 0)
		{
			c.Options.Add(item);
		}
		else
		{
			c.Options.Insert(num, item);
		}
	}

	internal static void AddInterroRow(NemesisMod m, NemesisMod.Convo c)
	{
		P4InfCfg cfg = get_Cfg();
		if (!cfg.Enabled || !cfg.TurnOption || !cfg.TurnInInterro || c == null || c.It == null || c.Used.Contains("p4iturn"))
		{
			return;
		}
		string idKey = null;
		NemesisRecord nemesisRecord = c.It.Rec;
		if (nemesisRecord == null)
		{
			nemesisRecord = StandInterro(m, c.It, cfg, out idKey);
			if (nemesisRecord == null)
			{
				return;
			}
		}
		else if (!Eligible(nemesisRecord, c.It.Ped))
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < c.Options.Count; i++)
		{
			if (c.Options[i].Key == "p4iturn")
			{
				return;
			}
			if (c.Options[i].Key == "irelease" || c.Options[i].Key == "idone")
			{
				num = i;
				break;
			}
		}
		NemesisMod.ConvoOption item = Option("p4iturn", Pron.Her("[Turn him - work for me, send word on his gang]", NemesisMod.Fem(nemesisRecord)), nemesisRecord, c.It.Terror, idKey);
		if (num < 0)
		{
			c.Options.Add(item);
		}
		else
		{
			c.Options.Insert(num, item);
		}
	}

	internal static bool ChooseTalk(NemesisMod m, NemesisMod.Convo c, NemesisMod.ConvoOption o)
	{
		if (o == null || o.Key != "p4turn")
		{
			return false;
		}
		NemesisMod.TalkState talk = c.Talk;
		talk?.Asked.Add("p4turn");
		if (!o.Enabled)
		{
			if (o.Note != null)
			{
				m.ShowNotification("Turn him: " + o.Note + ".");
			}
			m.BuildOptions(c);
			return true;
		}
		if (talk != null && talk.Rec == null && !PromoteTalk(m, c, talk))
		{
			m.BuildOptions(c);
			return true;
		}
		if (talk == null || talk.Rec == null || !Eligible(talk.Rec, c.Ped))
		{
			m.BuildOptions(c);
			return true;
		}
		Resolve(m, c, talk.Rec, c.Ped, 0f, captive: false);
		m.BuildOptions(c);
		c.Sel = 0;
		return true;
	}

	internal static bool ChooseInterro(NemesisMod m, NemesisMod.Convo c, NemesisMod.ConvoOption o)
	{
		if (o == null || o.Key != "p4iturn")
		{
			return false;
		}
		c.Used.Add("p4iturn");
		NemesisMod.Interrogation it = c.It;
		if (o.Enabled && it != null && it.Rec == null && !PromoteInterro(m, c, it))
		{
			m.BuildOptions(c);
			return true;
		}
		if (!o.Enabled || it == null || !Eligible(it.Rec, it.Ped))
		{
			if (!o.Enabled && o.Note != null)
			{
				m.ShowNotification("Turn him: " + o.Note + ".");
			}
			m.BuildOptions(c);
			return true;
		}
		if (Resolve(m, c, it.Rec, it.Ped, it.Terror, captive: true))
		{
			string line = c.Line;
			NemesisMod.ConvoOption convoOption = new NemesisMod.ConvoOption();
			convoOption.Key = "irelease";
			convoOption.Text = "let go (turned)";
			m.ChooseInterro__orig(c, convoOption);
			c.Line = line;
			return true;
		}
		m.BuildOptions(c);
		return true;
	}

	private static bool Resolve(NemesisMod m, NemesisMod.Convo c, NemesisRecord r, Ped p, float terror, bool captive)
	{
		P4InfCfg cfg = get_Cfg();
		Load();
		int num = Mind.F(r, "Loyalty");
		int num2 = P4Rats.SmartsOf(r);
		float pct = Pct(r, terror);
		float roll = (float)(Rng.NextDouble() * 100.0);
		string text = P4InfRules.Outcome(pct, roll, cfg.BadRollMargin);
		string forceNext = ForceNext;
		ForceNext = null;
		switch (forceNext)
		{
		case "yes":
		case "no":
		case "bad":
			text = forceNext;
			break;
		}
		bool female = NemesisMod.Fem(r);
		string text2 = GName(r.Gang);
		Log("[INFORMANTS] TURN HIM " + r.Name + " (" + text2 + ") " + (captive ? "captive" : "talk") + " loyalty " + num + " smarts " + num2 + " terror " + terror.ToString("0") + " -> " + pct.ToString("0.0") + "% roll " + roll.ToString("0.0") + " => " + text + ((forceNext != null) ? " (TESTBENCH forced)" : ""));
		if (text == "yes")
		{
			r.Informant = true;
			r.InformedDay = NemesisMod.GameDayKey();
			m.History(r, "TURNED - works for you now, sends word on the " + text2, Theme.Warn);
			m.Feed("TURNED " + r.Name + ": he'll send you word on the " + text2, Theme.Gold, r);
			P4Rat p4Rat = P4Rats.Find(Id(r));
			if (p4Rat != null && p4Rat.Side == "enemy" && p4Rat.State == "active")
			{
				p4Rat.State = "flipped";
				P4Rats.SaveNow();
			}
			P4Inf p4Inf = FindInf(Id(r));
			if (p4Inf == null)
			{
				p4Inf = new P4Inf();
				p4Inf.Id = Id(r);
				Infs.Add(p4Inf);
			}
			p4Inf.Name = r.Name;
			p4Inf.Gang = r.Gang;
			p4Inf.State = "reporting";
			p4Inf.At = m.GameMinutesNow();
			p4Inf.LastWord = p4Inf.At;
			m.SaveRoster();
			Save();
			if (cfg.FlipBus)
			{
				try
				{
					NoteFlip(p, Id(r), r.Name);
				}
				catch (Exception ex)
				{
					P4Log.Err("informant flip bus", ex);
				}
			}
			c.Line = (captive ? Pron.Her("...All right. I'll send word. Every job, before they ride. Now cut me loose and forget my face.", female) : Pron.Her("...Fine. I'll send word when I can. Don't come looking for me.", female));
			if (cfg.TellOnTurn)
			{
				bool lie = false;
				try
				{
					P4LetterCfg cfg2 = P4LetterJobs.get_Cfg();
					lie = cfg2.IntelEnabled && Rng.Next(100) < cfg2.ToldLieChance;
				}
				catch
				{
				}
				string text3 = null;
				try
				{
					text3 = P4Rats.ToldTip(m, r, lie);
				}
				catch (Exception ex2)
				{
					P4Log.Err("turnhim tip", ex2);
				}
				if (text3 != null)
				{
					m.ReplyNotice(text3);
					NoteLetter(m, "told", r.Name, r.Gang, Id(r), text3);
				}
			}
			return true;
		}
		_saidNo[Id(r)] = P4Clock.Day();
		c.Line = ((text == "bad") ? Pron.Her("You want me to sell out my own? I'd sooner eat my gun.", female) : Pron.Her("No. They'd hang me. Ask somebody else.", female));
		string text4 = null;
		try
		{
			text4 = P4Rats.Witness(m, P4Rats.get_Cfg(), p);
		}
		catch (Exception ex3)
		{
			P4Log.Err("turnhim witness", ex3);
		}
		int num3 = P4InfRules.SeenNotoriety(cfg, text, text4 != null);
		Gang gang = Gangs.ById(r.Gang);
		if (num3 > 0 && gang != null)
		{
			m.AddNotoriety(gang, num3, "tried to turn " + r.Name);
			Log("[INFORMANTS] turn him seen by " + text4 + " -> " + gang.Name + " notoriety +" + num3);
		}
		else
		{
			Log("[INFORMANTS] turn him refused: nobody saw it, no anger");
		}
		m.SaveRoster();
		return false;
	}

	internal static void Tick(NemesisMod m)
	{
		P4InfCfg cfg = get_Cfg();
		Load();
		BusUp(cfg);
		if (!cfg.Enabled)
		{
			return;
		}
		int tickCount = Environment.TickCount;
		if (tickCount - _stTick >= 5000 || tickCount < _stTick)
		{
			_stTick = tickCount;
			try
			{
				States(m, cfg);
			}
			catch (Exception ex)
			{
				P4Log.Err("informants states", ex);
			}
		}
		if (tickCount - _bTick < 1000 && tickCount >= _bTick)
		{
			return;
		}
		_bTick = tickCount;
		try
		{
			Betrayal(m, cfg);
		}
		catch (Exception ex2)
		{
			P4Log.Err("informants betrayal", ex2);
		}
	}

	internal static void States(NemesisMod m, P4InfCfg c)
	{
		long now = m.GameMinutesNow();
		bool flag = false;
		for (int i = 0; i < Infs.Count; i++)
		{
			P4Inf p4Inf = Infs[i];
			if (P4InfRules.Final(p4Inf.State))
			{
				continue;
			}
			NemesisRecord nemesisRecord = Rec(m, p4Inf.Id);
			if (nemesisRecord != null)
			{
				string text = P4InfRules.State(nemesisRecord.Informant, nemesisRecord.IsAlive && !nemesisRecord.PresumedDead, now, p4Inf.LastWord, c.QuietGameDays);
				if (!(text == p4Inf.State))
				{
					Log("[INFORMANTS] " + p4Inf.Name + " (" + GName(p4Inf.Gang) + "): " + P4InfRules.StateWord(p4Inf.State) + " -> " + P4InfRules.StateWord(text));
					p4Inf.State = text;
					flag = true;
					AddNews(m, P4InfRules.NewsFor(text, p4Inf.Name, GName(p4Inf.Gang)));
				}
			}
		}
		if (flag)
		{
			Save();
		}
	}

	private static Ped CrewPed(string text, string name)
	{
		int num = P4CrewRatRules.Handle(text, name);
		if (num == 0)
		{
			return null;
		}
		try
		{
			if (!ENTITY.DOES_ENTITY_EXIST(num) || PED.IS_PED_DEAD_OR_DYING(num, p1: true))
			{
				return null;
			}
			return new Ped(num);
		}
		catch
		{
			return null;
		}
	}

	private static bool InTown(NemesisMod m, Ped me)
	{
		try
		{
			return m._currentTown != null || m.TownAt(me.Position) != null;
		}
		catch
		{
			return true;
		}
	}

	internal static void Arm(NemesisMod m, P4InfCfg c, P4Rat rat, long now, bool test)
	{
		BId = rat.Id;
		BName = rat.Name;
		BGang = rat.Handler;
		BPhase = "warned";
		BArmed = now;
		BEnd = "";
		BTest = test;
		BLieSaid = false;
		BHeld = false;
		BReasserts = 0;
		BPed = 0;
		BWarns = P4InfRules.WarnCount(rat.Smarts, Rng.Next(100), c.BetrayWarnSharpPct);
		BWarnDone = 0;
		int num = (test ? 6 : c.BetrayWarnGameMin);
		BStrikeAt = now + num;
		BWindowEnd = BStrikeAt + (test ? 60 : c.BetrayStrikeWindowGameMin);
		BNextWarn = now + (test ? 1 : Math.Max(10, num / (BWarns + 1)));
		Log("[BETRAYAL] " + rat.Name + " (loyalty " + rat.Loyalty + ", smarts " + rat.Smarts + ") will sell you to the " + GName(rat.Handler) + ": " + BWarns + " warning(s), strike from game min " + BStrikeAt + (test ? " (TESTBENCH)" : ""));
		Save();
	}

	private static void Betrayal(NemesisMod m, P4InfCfg c)
	{
		Ped character = Game.Player.Character;
		if (character == null || !character.Exists())
		{
			return;
		}
		long num = m.GameMinutesNow();
		if (BPhase == "fight")
		{
			Fight(m, c, character, num);
			return;
		}
		if (!c.CrewBetrayal || !P4Rats.get_On() || !P4Rats.get_Cfg().CrewRats)
		{
			if (BPhase == "warned")
			{
				Log("[BETRAYAL] switched off - " + BName + " stands down");
				BPhase = "";
				Save();
			}
			return;
		}
		string text = P4CrewRatBlips.Text();
		if (text == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(BPhase))
		{
			if (BLastCheck < 0 || num < BLastCheck)
			{
				BLastCheck = num;
			}
			if (num - BLastCheck < c.BetrayCheckGameMin)
			{
				return;
			}
			BLastCheck = num;
			if (!P4InfRules.CooledDown(num, LastBetray, c.BetrayCooldownGameMin) || InTown(m, character))
			{
				return;
			}
			for (int i = 0; i < P4Rats.Rats.Count; i++)
			{
				P4Rat p4Rat = P4Rats.Rats[i];
				if (p4Rat.Side != "crew" || p4Rat.State != "active" || p4Rat.Handler == null)
				{
					continue;
				}
				Gang gang = Gangs.ById(p4Rat.Handler);
				if (gang == null || m.IsDestroyed(gang))
				{
					continue;
				}
				Ped ped = CrewPed(text, p4Rat.Name);
				if (ped == null || P4Rats.ChildPed(ped) || (ped.Position - character.Position).Length() > c.BetrayNearM)
				{
					continue;
				}
				float num2 = P4InfRules.BetrayPct(c, p4Rat.Loyalty);
				if (!(num2 <= 0f))
				{
					float num3 = (float)(Rng.NextDouble() * 100.0);
					bool flag = num3 < num2;
					Log("[BETRAYAL] check " + p4Rat.Name + " loyalty " + p4Rat.Loyalty + " -> " + num2.ToString("0.00") + "% roll " + num3.ToString("0.00") + (flag ? " SELLS YOU OUT" : " not today"));
					if (flag)
					{
						Arm(m, c, p4Rat, num, test: false);
						break;
					}
				}
			}
			return;
		}
		P4Rat p4Rat2 = P4Rats.Find(BId);
		if (p4Rat2 == null || p4Rat2.State != "active")
		{
			Log("[BETRAYAL] " + BName + " is no longer an active rat (found out / gone) - no ambush");
			BPhase = "";
			Save();
			return;
		}
		Ped ped2 = CrewPed(text, BName);
		if (BWarnDone < BWarns && num >= BNextWarn && ped2 != null)
		{
			Warn(m, c, text, ped2, character, BWarnDone);
			BWarnDone++;
			BNextWarn = num + (BTest ? 1 : Math.Max(10, c.BetrayWarnGameMin / (BWarns + 1)));
			Save();
		}
		if (!BLieSaid && ped2 != null && (ped2.Position - character.Position).Length() < 25f)
		{
			BLieSaid = true;
			int num4 = 0;
			try
			{
				P4LetterCfg cfg = P4LetterJobs.get_Cfg();
				num4 = (cfg.IntelEnabled ? cfg.ToldLieChance : 0);
			}
			catch
			{
			}
			if (Rng.Next(100) < num4)
			{
				string text2 = BName + ": \"Road's clear ahead, boss. Nobody out there.\"";
				m.ReplyNotice(text2);
				Log("[BETRAYAL] the rat's own told lie (ToldLieChance " + num4 + "%): " + text2);
			}
		}
		if (num > BWindowEnd)
		{
			Log("[BETRAYAL] the ambush never came together - " + BName + " waits (cooldown starts)");
			BPhase = "";
			LastBetray = num;
			Save();
		}
		else if (num >= BStrikeAt)
		{
			int tickCount = Environment.TickCount;
			if (tickCount - _bTry >= (BTest ? 3000 : 30000) || tickCount < _bTry)
			{
				_bTry = tickCount;
				Strike(m, c, character, ped2, num);
			}
		}
	}

	private static void Warn(NemesisMod m, P4InfCfg c, string text, Ped rat, Ped me, int n)
	{
		string text2 = null;
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			if (text2 != null)
			{
				break;
			}
			string[] array2 = array[i].Trim('\r').Split('|');
			if (array2.Length != 4 || array2[0] != "CH" || array2[2] == BName || !int.TryParse(array2[3], out var result) || result == 0)
			{
				continue;
			}
			try
			{
				if (ENTITY.DOES_ENTITY_EXIST(result) && !PED.IS_PED_DEAD_OR_DYING(result, p1: true) && (new Ped(result).Position - me.Position).Length() < 40f && !P4Rats.ChildPed(new Ped(result)))
				{
					text2 = array2[2];
				}
			}
			catch
			{
			}
		}
		if (n == 0 && text2 != null)
		{
			string text3 = text2 + ": \"Boss... " + BName + " keeps hanging back. Hardly said a word all day.\"";
			m.ReplyNotice(text3);
			NoteLetter(m, "told", text2, "outfit", "betray", text3);
			Log("[BETRAYAL] warning " + (n + 1) + " (crew remark): " + text3);
			return;
		}
		P4Inf p4Inf = null;
		for (int j = 0; j < Infs.Count; j++)
		{
			if (Infs[j].Gang == BGang && Infs[j].State == "reporting")
			{
				p4Inf = Infs[j];
				break;
			}
		}
		string why = null;
		bool flag = true;
		try
		{
			flag = P4Rats.Messenger(m, P4Rats.get_Cfg(), out why);
		}
		catch
		{
			flag = true;
		}
		if (p4Inf != null && flag)
		{
			bool flag2 = true;
			try
			{
				P4LetterCfg cfg = P4LetterJobs.get_Cfg();
				flag2 = P4LetterRules.LetterRight(cfg.IntelEnabled, Rng.Next(100), cfg.LetterLieChance, oldRight: true);
			}
			catch
			{
			}
			string body = (flag2 ? ("the " + GName(BGang) + " have a man inside your outfit. They mean to catch you out on the road, soon.") : ("the " + GName(BGang) + " are quiet. Nothing planned against you that I know of."));
			string text4 = P4RatRules.Letter(p4Inf.Name, body);
			m.ReplyNotice(text4);
			NoteLetter(m, "warning", p4Inf.Name, BGang, p4Inf.Id, text4);
			Log("[BETRAYAL] warning " + (n + 1) + " (letter" + (flag2 ? "" : ", a rare letter LIE") + "): " + text4);
		}
		else if (text2 != null)
		{
			string text5 = text2 + ": \"Something's off with " + BName + ". Keeps looking back down the trail.\"";
			m.ReplyNotice(text5);
			NoteLetter(m, "told", text2, "outfit", "betray", text5);
			Log("[BETRAYAL] warning " + (n + 1) + " (crew remark): " + text5);
		}
		else
		{
			Log("[BETRAYAL] warning " + (n + 1) + " lost: nobody near to see it and no informer in the " + GName(BGang) + (flag ? "" : (" (" + why + ")")));
		}
	}

	private static NemesisRecord Hunter(NemesisMod m)
	{
		NemesisRecord nemesisRecord = null;
		for (int i = 0; i < m.Roster.Count; i++)
		{
			NemesisRecord nemesisRecord2 = m.Roster[i];
			if (!(nemesisRecord2.Gang != BGang) && nemesisRecord2.CanHunt && nemesisRecord2.IsAlive && !nemesisRecord2.PresumedDead && !nemesisRecord2.Informant && !P4Rats.ChildRec(nemesisRecord2) && nemesisRecord2 != m.ActiveRecord && !m._worldNemeses.ContainsValue(nemesisRecord2))
			{
				if (nemesisRecord == null || m.IntentOf(nemesisRecord2) == Intent.Hunts)
				{
					nemesisRecord = nemesisRecord2;
				}
				if (m.IntentOf(nemesisRecord2) == Intent.Hunts)
				{
					break;
				}
			}
		}
		return nemesisRecord;
	}

	private static void Strike(NemesisMod m, P4InfCfg c, Ped me, Ped rp, long now)
	{
		string text = null;
		if (rp == null)
		{
			text = "he is not riding with you";
		}
		else if ((rp.Position - me.Position).Length() > c.BetrayNearM)
		{
			text = "he is too far from you";
		}
		else if (m._activeNemesisPed != null)
		{
			text = "another nemesis is already out for you";
		}
		else if (m._busy || Game.GameTime < m._quietUntil)
		{
			text = "Nemesis is busy / quiet";
		}
		else if (InTown(m, me))
		{
			text = "you are in town";
		}
		else
		{
			try
			{
				if (!PLAYER.IS_PLAYER_CONTROL_ON(Game.Player.Handle) || INTERIOR.GET_INTERIOR_FROM_ENTITY(me.Handle) != 0)
				{
					text = "indoors / no control";
				}
			}
			catch
			{
			}
		}
		NemesisRecord nemesisRecord = ((text == null) ? Hunter(m) : null);
		if (text == null && nemesisRecord == null)
		{
			text = "nobody in the " + GName(BGang) + " can ride";
		}
		if (text != null)
		{
			Log("[BETRAYAL] not yet: " + text);
			return;
		}
		Log("[BETRAYAL] STRIKE: " + nemesisRecord.Name + "'s riders of the " + GName(BGang) + " come for you; " + BName + " turns on you");
		m.SpawnEncounter(nemesisRecord, EncounterKind.Riders, me);
		if (m._activeNemesisPed == null)
		{
			Log("[BETRAYAL] the riders were not sent (no dry ground behind you?) - try again shortly");
			return;
		}
		BPed = rp.Handle;
		Flip(m, rp, me);
		BPhase = "fight";
		BFightAt = Environment.TickCount;
		BFarSince = 0;
		P4Rat p4Rat = P4Rats.Find(BId);
		if (p4Rat != null)
		{
			p4Rat.State = "turned";
			p4Rat.Intel = true;
			P4Rats.SaveNow();
		}
		Save();
	}

	private static void Flip(NemesisMod m, Ped p, Ped me)
	{
		int handle = p.Handle;
		PED.REMOVE_PED_FROM_GROUP(handle);
		PED.SET_PED_RELATIONSHIP_GROUP_HASH(handle, m.NemesisGroup());
		TASK.TASK_COMBAT_PED(handle, me.Handle, 0, 16);
		PED.SET_PED_KEEP_TASK(handle, toggle: true);
	}

	private static void Fight(NemesisMod m, P4InfCfg c, Ped me, long now)
	{
		int bPed = BPed;
		string text = null;
		bool flag = false;
		try
		{
			flag = bPed != 0 && ENTITY.DOES_ENTITY_EXIST(bPed);
		}
		catch
		{
		}
		if (!flag)
		{
			text = "ran";
		}
		else
		{
			Ped ped = new Ped(bPed);
			bool flag2 = false;
			try
			{
				flag2 = NemesisHeld.HeldReason(bPed) != null || ped.IsHogtied;
			}
			catch
			{
			}
			if (ped.IsDead)
			{
				text = "dead";
			}
			else if (flag2)
			{
				if (!BHeld)
				{
					Log("[BETRAYAL] " + BName + " is held / hands up - never re-armed from now on");
				}
				BHeld = true;
				text = "taken";
			}
			else
			{
				float num = (ped.Position - me.Position).Length();
				int tickCount = Environment.TickCount;
				if (num > 300f)
				{
					if (BFarSince == 0)
					{
						BFarSince = tickCount;
					}
					else if (tickCount - BFarSince > 20000)
					{
						text = "ran";
					}
				}
				else
				{
					BFarSince = 0;
				}
				if (text == null && tickCount - BFightAt > 900000)
				{
					text = "ran";
				}
				if (text == null && c.BetrayReassert && !BHeld && BReasserts < 10 && tickCount - BFightAt < 120000 && Conscious(ped))
				{
					int groupId = PLAYER.GET_PLAYER_GROUP(PLAYER.PLAYER_ID());
					if (PED.IS_PED_GROUP_MEMBER(bPed, groupId, p2: false))
					{
						BReasserts++;
						Flip(m, ped, me);
						Log("[BETRAYAL] " + BName + " was put back in your group (Outfit) - turned on you again (" + BReasserts + ")");
					}
				}
			}
		}
		if (text != null)
		{
			BEnd = text;
			BPhase = "";
			LastBetray = now;
			string text2 = P4InfRules.BetrayLine(BName, GName(BGang), text);
			m.ReplyNotice(text2);
			AddNews(m, text2);
			Log("[BETRAYAL] over: " + text);
			Save();
		}
	}

	internal static void Clear()
	{
		Load();
		BPhase = "";
		BEnd = "";
		LastBetray = 0L;
		BLastCheck = -1L;
		ForceNext = null;
		Save();
	}

	internal static string Status()
	{
		Load();
		return "informants " + Infs.Count + " (" + ReadInformants().Replace("\n", "; ") + "), betrayal phase '" + BPhase + "' rat " + (BName ?? "-") + " warnings " + BWarnDone + "/" + BWarns + " last end '" + BEnd + "', stored rat letters " + RatLetters.Count + ", news " + News.Count + ", last: " + LastLine;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4CrewThreat
{
	private static P4ThreatCfg _cfg = new P4ThreatCfg();

	private static bool _said;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static readonly List<P4AggrRec> _ledger = new List<P4AggrRec>();

	private static readonly Random _rng = new Random();

	private static NemesisMod _mod;

	private static NemesisRecord _rec;

	private static string _how;

	internal static bool TestForce;

	internal static int TestForceAt;

	internal static int ForceSeq;

	internal static int Dispatches;

	internal static int Scaled;

	internal static string LastGang;

	internal static string LastLine;

	internal static int LastCrew = -1;

	internal static int LastCurrent;

	internal static int LastFollowers;

	internal static int LastSquad;

	internal static int LastSeq;

	internal static float LastScore;

	internal static float LastRnd;

	internal static bool LastTown;

	internal static float LastAggr;

	internal static int LastRank;

	internal static int LastWar;

	internal static float LastStrength;

	internal static int LastField;

	[SpecialName]
	internal static P4ThreatCfg get_Cfg()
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
						_cfg = P4ThreatRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[CREWTHREAT] settings read: " + (_cfg.Enabled ? "on" : "OFF") + ", crew radius " + _cfg.CrewRadiusM.ToString("0") + " m, max squad " + _cfg.MaxSquad + ", war x" + _cfg.WarSquadMult.ToString("0.##") + (_cfg.UseWar ? "" : " (war off)"));
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4ThreatCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("crewthreat ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[CREWTHREAT] hit-squad size follows the threat (crew near you, a town your outfit holds, recent witnessed aggression, war): " + (_cfg.Enabled ? "on" : "OFF"));
			}
		}
		return _cfg;
	}

	internal static bool ForceActive()
	{
		if (!TestForce)
		{
			return false;
		}
		if (Environment.TickCount - TestForceAt > 90000)
		{
			TestForce = false;
			return false;
		}
		return true;
	}

	internal static void Record(NemesisMod mod, Gang g, int amount, string why)
	{
		if (g == null || amount <= 0 || mod == null)
		{
			return;
		}
		try
		{
			P4AggrRec p4AggrRec = new P4AggrRec();
			p4AggrRec.Gang = g.Id;
			p4AggrRec.Minute = mod.GameMinutesNow();
			p4AggrRec.Amount = amount;
			_ledger.Add(p4AggrRec);
			while (_ledger.Count > 200)
			{
				_ledger.RemoveAt(0);
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("crewthreat ledger", ex);
		}
	}

	internal static float Points(NemesisMod mod, string gang, int days)
	{
		if (string.IsNullOrEmpty(gang))
		{
			return 0f;
		}
		long num = 0L;
		try
		{
			num = mod.GameMinutesNow();
		}
		catch
		{
		}
		long num2 = num - (long)days * 1440L;
		float num3 = 0f;
		for (int i = 0; i < _ledger.Count; i++)
		{
			P4AggrRec p4AggrRec = _ledger[i];
			if (p4AggrRec.Gang == gang && p4AggrRec.Minute >= num2 && p4AggrRec.Minute <= num + 5)
			{
				num3 += (float)p4AggrRec.Amount;
			}
		}
		return num3;
	}

	internal static bool IsCrew(NemesisMod mod, int h, int grp)
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") is Func<int, bool> func && func(h))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			return mod.IsCompanionKiller(h) || PED.IS_PED_GROUP_MEMBER(h, grp, p2: false);
		}
		catch
		{
			return false;
		}
	}

	internal static int CountCrew(NemesisMod mod, float radius)
	{
		Ped character = Game.Player.Character;
		if (character == null)
		{
			return 0;
		}
		int handle = character.Handle;
		Vector3 position = character.Position;
		int grp = 0;
		try
		{
			grp = PLAYER.GET_PLAYER_GROUP(PLAYER.PLAYER_ID());
		}
		catch
		{
		}
		int num = 0;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			if (!(ped == null))
			{
				int handle2 = ped.Handle;
				if (handle2 != handle && !((ped.Position - position).Length() > radius) && !ped.IsDead && !PED.IS_PED_DEAD_OR_DYING(handle2, p1: true) && PED.IS_PED_HUMAN(handle2) && IsCrew(mod, handle2, grp))
				{
					num++;
				}
			}
		}
		return num;
	}

	internal static bool TownControlled(NemesisMod mod, out string where)
	{
		where = "wild";
		Ped character = Game.Player.Character;
		if (character == null)
		{
			return false;
		}
		string text = null;
		try
		{
			text = mod._currentTown ?? mod.TownAt(character.Position);
		}
		catch
		{
		}
		District district = null;
		try
		{
			district = mod.DistrictAt(character.Position);
		}
		catch
		{
		}
		if (district == null)
		{
			where = text ?? "wild";
			return false;
		}
		bool flag = false;
		try
		{
			flag = district.Key != null && OutfitTurf._owned.Contains(district.Key);
		}
		catch
		{
		}
		where = ((text != null) ? (text + " / ") : "") + district.Name + (flag ? " (yours)" : " (not yours)");
		return flag;
	}

	internal static int WarOf(string gang)
	{
		try
		{
			if (!get_Cfg().UseWar || string.IsNullOrEmpty(gang))
			{
				return -1;
			}
			if (get_Cfg().WarLinkFix)
			{
				float mult;
				return P4WarLink.WarOf(gang, get_Cfg().WarLinkMirror, get_Cfg().WarMultFromGangWar2, out mult);
			}
			object data = AppDomain.CurrentDomain.GetData("GangWar2.v1.WarState");
			if (data == null)
			{
				return -1;
			}
			if (data is Func<string, string> func)
			{
				return P4ThreatRules.ParseWar(func(gang), gang);
			}
			if (data is string v)
			{
				return P4ThreatRules.ParseWar(v, gang);
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("crewthreat war", ex);
		}
		return -1;
	}

	internal static void Begin(NemesisMod mod, NemesisRecord rec, string how)
	{
		_mod = mod;
		_rec = rec;
		_how = how;
	}

	internal static void End()
	{
		_rec = null;
		_how = null;
		if (TestForce && LastSeq == ForceSeq + 1)
		{
			TestForce = false;
		}
	}

	private static bool Attack()
	{
		if (ForceActive())
		{
			return true;
		}
		try
		{
			return NemesisBossHome._attack;
		}
		catch
		{
			return false;
		}
	}

	internal static int Scale(int followers, int named)
	{
		NemesisMod mod = _mod;
		NemesisRecord rec = _rec;
		if (mod == null || rec == null)
		{
			return followers;
		}
		P4ThreatCfg p4ThreatCfg = get_Cfg();
		if (!p4ThreatCfg.Enabled || !Attack())
		{
			return followers;
		}
		try
		{
			int num = followers + named;
			int num2 = CountCrew(mod, p4ThreatCfg.CrewRadiusM);
			string where;
			bool flag = TownControlled(mod, out where);
			float num3 = Points(mod, rec.Gang, p4ThreatCfg.AggrDays);
			Gang gang = null;
			try
			{
				gang = ((rec.Gang != null) ? Gangs.ById(rec.Gang) : null);
			}
			catch
			{
			}
			float num4 = 1f;
			int num5 = -1;
			if (gang != null)
			{
				try
				{
					int num6 = mod.MenStart(gang);
					if (num6 > 0)
					{
						num4 = (float)mod.MenOf(gang) / (float)num6;
					}
					num5 = mod.FieldCap(gang);
					if (num5 >= 900)
					{
						num5 = -1;
					}
				}
				catch
				{
				}
			}
			int num7 = WarOf(rec.Gang);
			if (num7 >= 0 && p4ThreatCfg.UseWar && p4ThreatCfg.WarLinkFix && P4WarLink.LastMult > 0f)
			{
				p4ThreatCfg = p4ThreatCfg.Copy();
				p4ThreatCfg.WarSquadMult = P4WarLink.LastMult;
			}
			float num8 = (float)_rng.NextDouble();
			float ratTerm = 0f;
			try
			{
				ratTerm = P4Rats.SizeTerm(rec.Gang);
			}
			catch (Exception ex)
			{
				P4Log.Err("crewthreat rat", ex);
			}
			P4ThreatOut p4ThreatOut = P4ThreatRules.Compute(p4ThreatCfg, num2, flag, num3, rec.Rank, num4, num7, num, num8, (num5 < 0) ? (-1) : num5, ratTerm);
			int num9 = p4ThreatOut.Followers - named;
			if (num9 < followers)
			{
				num9 = followers;
			}
			Dispatches++;
			if (num9 > followers)
			{
				Scaled++;
			}
			LastGang = rec.Gang;
			LastCrew = num2;
			LastCurrent = num;
			LastFollowers = p4ThreatOut.Followers;
			LastSquad = p4ThreatOut.Squad;
			LastScore = p4ThreatOut.Score;
			LastRnd = num8;
			LastTown = flag;
			LastAggr = num3;
			LastRank = rec.Rank;
			LastWar = num7;
			LastStrength = num4;
			LastField = num5;
			LastSeq++;
			string text = "[CREWTHREAT] " + rec.FullName + " (rank " + rec.Rank + ", " + (rec.Gang ?? "loner") + ") via " + _how + ": crew within " + p4ThreatCfg.CrewRadiusM.ToString("0") + " m = " + num2 + " (+" + p4ThreatOut.CrewTerm.ToString("0.0#") + "), " + where + " (+" + p4ThreatOut.TownTerm.ToString("0.0#") + "), witnessed aggression " + num3.ToString("0") + " pts in " + p4ThreatCfg.AggrDays + " d (+" + p4ThreatOut.AggrTerm.ToString("0.0#") + "), rank/resources x" + p4ThreatOut.Mult.ToString("0.00#") + " (gang strength " + num4.ToString("0.00") + ")" + ((p4ThreatOut.RatTerm > 0f) ? (", a rat in your crew (+" + p4ThreatOut.RatTerm.ToString("0.0#") + ")") : "") + ", war " + ((num7 < 0) ? "none" : (num7 + "% x" + p4ThreatOut.WarMult.ToString("0.00"))) + " => score " + p4ThreatOut.Score.ToString("0.00") + " -> +" + p4ThreatOut.Extra + " men (roll " + num8.ToString("0.00") + "), was " + (num + 1) + " in the squad, now " + p4ThreatOut.Squad + ((p4ThreatOut.Limit.Length > 0) ? (" [limited by " + p4ThreatOut.Limit + "]") : "") + (ForceActive() ? " [TESTBENCH forced]" : "");
			if (p4ThreatCfg.UseWar && p4ThreatCfg.WarLinkFix)
			{
				text = text + " [warlink " + P4WarLink.LastSource + ": " + P4WarLink.LastWhy + "]";
			}
			LastLine = text;
			P4Log.Line(text);
			try
			{
				mod.GrudgeLog("CREWTHREAT " + text.Substring(13));
			}
			catch
			{
			}
			return num9;
		}
		catch (Exception ex2)
		{
			P4Log.Err("crewthreat scale", ex2);
			return followers;
		}
	}
}

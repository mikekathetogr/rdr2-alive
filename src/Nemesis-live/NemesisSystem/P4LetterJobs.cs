using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4LetterJobs
{
	private static P4LetterCfg _cfg = new P4LetterCfg();

	private static int _cfgAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static string _heldPath;

	private static long _prev;

	private static long _jumpFrom;

	private static long _jumpTo;

	private static int _jumpSeenAt = -1000000;

	private static readonly Dictionary<string, bool> _held = new Dictionary<string, bool>();

	private static bool _heldLoaded;

	internal static P4LiveJob Live;

	private static int _pRide;

	private static int _pBack;

	private static int _pFor;

	internal static int Holds;

	internal static int Plays;

	internal static int Herds;

	internal static int Joins;

	internal static int Backs;

	internal static string LastLine = "none yet";

	[SpecialName]
	internal static P4LetterCfg get_Cfg()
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
						_cfg = P4LetterRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[LETTERJOBS] settings read: " + Describe(_cfg));
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_cfg = new P4LetterCfg();
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("letterjobs ini", ex);
			}
		}
		return _cfg;
	}

	private static string Dir()
	{
		return Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), "enRAGE");
	}

	internal static string Describe(P4LetterCfg c)
	{
		return "[LetterEvents] " + (c.Enabled ? "on" : "OFF") + " cattle " + c.Cattle + " " + c.MinCattle + "-" + c.MaxCattle + ", hold " + c.HoldOnTimeJump + ", join " + c.Join + " cut " + c.CutPct + "%, lie traps " + c.LieTraps + " | [Intel] " + (c.IntelEnabled ? "on" : "OFF") + " letter lies " + c.LetterLieChance + "%, told lies capped at " + c.ToldLieChance + "%";
	}

	private static void LoadHeld()
	{
		if (_heldLoaded)
		{
			return;
		}
		_heldLoaded = true;
		try
		{
			_heldPath = Path.Combine(Dir(), "nemesis_letterjobs.txt");
			if (!File.Exists(_heldPath))
			{
				return;
			}
			string[] array = File.ReadAllLines(_heldPath);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Trim().Length > 0)
				{
					_held[array[i].Trim()] = true;
				}
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("letterjobs held load", ex);
		}
	}

	private static void SaveHeld()
	{
		try
		{
			List<string> list = new List<string>(_held.Keys);
			File.WriteAllLines(_heldPath ?? Path.Combine(Dir(), "nemesis_letterjobs.txt"), list.ToArray());
		}
		catch (Exception ex)
		{
			P4Log.Err("letterjobs held save", ex);
		}
	}

	internal static void Before(NemesisMod m, Ped player)
	{
		P4LetterCfg cfg = get_Cfg();
		if (!cfg.Enabled)
		{
			return;
		}
		long num = m.GameMinutesNow();
		if (P4LetterRules.Jumped(_prev, num, cfg.JumpGameMin))
		{
			_jumpFrom = _prev;
			_jumpTo = num;
			_jumpSeenAt = Environment.TickCount;
			P4Log.Line("[LETTERJOBS] the clock jumped " + (num - _prev) + " game min (respawn / sleep / fast travel / load) - known plans whose window closed in it are held once");
		}
		else if (Environment.TickCount - _jumpSeenAt > 15000)
		{
			_jumpFrom = 0L;
			_jumpTo = 0L;
		}
		try
		{
			Tick(m, player, cfg);
		}
		catch (Exception ex)
		{
			P4Log.Err("letterjobs tick", ex);
		}
	}

	internal static void After(NemesisMod m)
	{
		try
		{
			_prev = m.GameMinutesNow();
		}
		catch
		{
		}
	}

	internal static bool Resolve(NemesisMod m, Plan p, Ped player)
	{
		P4LetterCfg cfg = get_Cfg();
		if (!cfg.Enabled || p == null)
		{
			return false;
		}
		LoadHeld();
		if (!p.Live && P4LetterRules.Hold(on: true, cfg.HoldOnTimeJump, p.Known, p.Kind, p.Id != null && _held.ContainsKey(p.Id), _jumpFrom, _jumpTo, p.DueAt + p.WindowMin))
		{
			long num = m.GameMinutesNow();
			p.DueAt = num + cfg.HoldLeadGameMin;
			if (p.Id != null)
			{
				_held[p.Id] = true;
				SaveHeld();
			}
			Holds++;
			m.SaveWorld();
			LastLine = "held '" + p.Title + "' once over the clock jump - it comes due again soon";
			P4Log.Line("[LETTERJOBS] " + LastLine);
			m.GrudgeLog("PLAN " + p.Kind + " " + p.Title + ": the clock jumped past its window - held once (2.62 [LetterEvents] HoldOnTimeJump)");
			return true;
		}
		if (p.Live && Live != null && Live.Id == p.Id)
		{
			Gang gang = Gangs.ById(p.Gang);
			string gang2 = gang?.Name;
			Ped activeNemesisPed = m._activeNemesisPed;
			bool flag = activeNemesisPed != null && activeNemesisPed.Exists() && !activeNemesisPed.IsDead;
			string text;
			if (Live.Joined && flag && !p.Engaged)
			{
				p.Done = true;
				p.Outcome = "done, you rode with them";
				int num2 = 0;
				if (gang != null && m.HasPurse(gang))
				{
					int num3 = m.PurseOf(gang);
					m.PurseForJob(gang, ok: true, youThere: false, p.Desperate);
					num2 = P4LetterRules.Cut(m.PurseOf(gang) - num3, cfg.CutPct);
					if (num2 > 0)
					{
						m.AddPurse(gang, -num2, "your share of the job");
						m.PayPlayer(num2 * 100);
					}
				}
				if (gang != null)
				{
					m.AddNotoriety(gang, -1, "you rode with them on a job");
				}
				text = "joined";
				m.SaveWorld();
				m.SaveRoster();
			}
			else
			{
				text = (Live.Joined ? "joinedfail" : ((Live.BackedOff && !p.Engaged) ? "backedoff" : ((p.Engaged || !flag) ? "fought" : "there")));
				m.ResolvePlan__orig(p, player);
			}
			string text2 = P4LetterRules.Outcome(text, gang2, p.Title);
			if (text == "joined" && (gang == null || !m.HasPurse(gang)))
			{
				text2 = text2.Replace(" They paid you a share.", "");
			}
			m.GrudgeNotice(text2);
			LastLine = "resolved on site (" + text + "): " + p.Title;
			P4Log.Line("[LETTERJOBS] " + LastLine);
			Cleanup("resolved");
			return true;
		}
		return false;
	}

	internal static void Played(NemesisMod m, Plan p, Ped player, bool ok)
	{
		P4LetterCfg cfg = get_Cfg();
		if (!cfg.Enabled || !ok || p == null || p.Kind == "habit" || p.Kind == "funeral")
		{
			return;
		}
		if (Live != null)
		{
			Cleanup("a new job started");
		}
		Live = new P4LiveJob();
		Live.Id = p.Id;
		Live.Gang = p.Gang;
		Live.Title = p.Title;
		Live.Since = Game.GameTime;
		Plays++;
		LastLine = "live: " + p.Title + " (" + p.Kind + ")";
		P4Log.Line("[LETTERJOBS] " + LastLine + " - lock on to the leader to ride with them or back off; fight them and it is Nemesis' own encounter");
		if (!cfg.Cattle || !(p.Kind == "job") || !P4LetterRules.IsCattle(p.Title))
		{
			return;
		}
		try
		{
			Herd(m, p, cfg);
		}
		catch (Exception ex)
		{
			P4Log.Err("letterjobs herd", ex);
		}
	}

	private unsafe static bool Wet(Vector3 at)
	{
		float num = 0f;
		if (WATER.GET_WATER_HEIGHT(at.X, at.Y, at.Z + 2f, &num))
		{
			return num > at.Z + 0.3f;
		}
		return false;
	}

	private unsafe static Vector3 Ground(Vector3 p)
	{
		float z = 0f;
		if (MISC.GET_GROUND_Z_FOR_3D_COORD(p.X, p.Y, p.Z + 100f, &z, p4: false))
		{
			p.Z = z;
		}
		return p;
	}

	private static void Herd(NemesisMod m, Plan p, P4LetterCfg c)
	{
		Ped activeNemesisPed = m._activeNemesisPed;
		Vector3 vector = ((activeNemesisPed != null && activeNemesisPed.Exists()) ? activeNemesisPed.Position : Ground(new Vector3(p.X, p.Y, p.Z)));
		int num = P4LetterRules.CattleCount(c.MinCattle, c.MaxCattle, new Random((p.Id != null) ? p.Id.GetHashCode() : 7).Next(1000));
		uint model = MISC.GET_HASH_KEY("a_c_cow");
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < num * 2; i++)
		{
			if (num2 >= num)
			{
				break;
			}
			double num4 = (double)i * 2.39996;
			float num5 = 8f + 2f * (float)(i % 4);
			Vector3 vector2 = Ground(new Vector3(vector.X + (float)(Math.Cos(num4) * (double)num5), vector.Y + (float)(Math.Sin(num4) * (double)num5), vector.Z));
			if (Wet(vector2))
			{
				num3++;
				continue;
			}
			Ped ped = NemesisMod.SpawnPed((PedHash)model, vector2, (float)(num4 * 57.2958));
			if (!(ped == null) && ped.Exists())
			{
				Live.Cattle.Add(ped.Handle);
				num2++;
				if (activeNemesisPed != null && activeNemesisPed.Exists())
				{
					TASK.TASK_FOLLOW_TO_OFFSET_OF_ENTITY(ped.Handle, activeNemesisPed.Handle, (float)(Math.Cos(num4) * 4.0), -6f - 2f * (float)(i % 4), 0f, 1.2f, -1, 3f, persistFollowing: true, p9: false, walkOnly: false, p11: false, p12: false, p13: false);
				}
			}
		}
		Herds++;
		P4Log.Line("[LETTERJOBS] herd for '" + p.Title + "': " + num2 + " of " + num + " cattle on dry ground" + ((num3 > 0) ? (", " + num3 + " wet spots skipped") : "") + ((activeNemesisPed != null) ? (", they trail " + ((m.ActiveRecord != null) ? m.ActiveRecord.Name : "the leader")) : ", no leader to trail"));
	}

	internal static void Cleanup(string why)
	{
		HidePrompts();
		if (Live != null)
		{
			DropCattle(why);
			Live = null;
		}
	}

	private unsafe static void DropCattle(string why)
	{
		if (Live == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < Live.Cattle.Count; i++)
		{
			int entity = Live.Cattle[i];
			if (ENTITY.DOES_ENTITY_EXIST(entity))
			{
				ENTITY.SET_ENTITY_AS_MISSION_ENTITY(entity, p1: true, p2: true);
				ENTITY.DELETE_ENTITY(&entity);
				num++;
			}
		}
		if (Live.Cattle.Count > 0)
		{
			P4Log.Line("[LETTERJOBS] clean-up (" + why + "): " + num + " cattle removed");
		}
		Live.Cattle.Clear();
	}

	private static void HidePrompts()
	{
		if (_pRide != 0)
		{
			HUD._UI_PROMPT_DELETE(_pRide);
			_pRide = 0;
		}
		if (_pBack != 0)
		{
			HUD._UI_PROMPT_DELETE(_pBack);
			_pBack = 0;
		}
		_pFor = 0;
	}

	private unsafe static void Tick(NemesisMod m, Ped player, P4LetterCfg c)
	{
		if (Live == null)
		{
			return;
		}
		Plan plan = null;
		List<Plan> plans = m.Plans;
		for (int i = 0; i < plans.Count; i++)
		{
			if (plans[i].Id == Live.Id)
			{
				plan = plans[i];
				break;
			}
		}
		if (plan == null || plan.Done)
		{
			Cleanup("the job is over");
		}
		else
		{
			if (player == null)
			{
				return;
			}
			Vector3 position = player.Position;
			float num = position.X - plan.X;
			float num2 = position.Y - plan.Y;
			if (Math.Sqrt(num * num + num2 * num2) > (double)c.CleanupM && Live.Cattle.Count > 0)
			{
				DropCattle("you rode off");
			}
			if (!c.Join || Live.Joined || Live.BackedOff)
			{
				HidePrompts();
				return;
			}
			Ped activeNemesisPed = m._activeNemesisPed;
			if (activeNemesisPed == null || !activeNemesisPed.Exists() || activeNemesisPed.IsDead || player.IsInCombat || PED.IS_PED_IN_COMBAT(activeNemesisPed.Handle, player.Handle) || plan.Engaged)
			{
				HidePrompts();
				return;
			}
			int num3 = 0;
			if (!PLAYER.GET_PLAYER_INTERACTION_TARGET_ENTITY(Game.Player.Handle, &num3, p2: false, p3: false) || num3 != activeNemesisPed.Handle || activeNemesisPed.Position.DistanceTo(position) > 8f)
			{
				HidePrompts();
				return;
			}
			int group = HUD._UI_PROMPT_GET_GROUP_ID_FOR_TARGET_ENTITY(activeNemesisPed.Handle);
			if (_pFor != activeNemesisPed.Handle || _pRide == 0)
			{
				HidePrompts();
				_pRide = NemesisMod.MakePrompt(eInputType.InteractOption1, "Ride with you", hold: true, group);
				_pBack = NemesisMod.MakePrompt(eInputType.InteractOption2, "Back off", hold: true, group);
				_pFor = activeNemesisPed.Handle;
			}
			HUD._UI_PROMPT_SET_VISIBLE(_pRide, toggle: true);
			HUD._UI_PROMPT_SET_ENABLED(_pRide, toggle: true);
			HUD._UI_PROMPT_SET_VISIBLE(_pBack, toggle: true);
			HUD._UI_PROMPT_SET_ENABLED(_pBack, toggle: true);
			if (HUD._UI_PROMPT_HAS_HOLD_MODE_COMPLETED(_pRide))
			{
				Live.Joined = true;
				Joins++;
				Calm(m, "you ride with them");
				m.GrudgeNotice("You ride with them. Stay close.");
				LastLine = "joined: " + plan.Title;
				P4Log.Line("[LETTERJOBS] " + LastLine);
				HidePrompts();
			}
			else if (HUD._UI_PROMPT_HAS_HOLD_MODE_COMPLETED(_pBack))
			{
				Live.BackedOff = true;
				Backs++;
				Calm(m, "you backed off");
				m.GrudgeNotice("You back off and let them work.");
				LastLine = "backed off: " + plan.Title;
				P4Log.Line("[LETTERJOBS] " + LastLine);
				HidePrompts();
			}
		}
	}

	private static void Calm(NemesisMod m, string why)
	{
		NemesisMod.Encounter enc = m._enc;
		if (enc != null)
		{
			enc.StandoffUntil = -1;
			enc.EngageAt = 0;
			enc.Spotted = false;
			enc.Calmed = true;
			enc.TalkedAt = Game.GameTime;
			m.GrudgeLog("ENCOUNTER job: " + why + " - the crew leave you be (only an attack starts it now) (2.62)");
		}
	}

	internal static void LieTrap(NemesisMod m, NemesisRecord teller, Plan real)
	{
		P4LetterCfg cfg = get_Cfg();
		if (cfg.Enabled && cfg.LieTraps && real != null && !real.Done)
		{
			Plan plan = m.MakeLie(spot: new Vector3(real.X, real.Y, real.Z), about: "what he told you", teller: teller, g: Gangs.ById(real.Gang), place: real.Place, dueAt: real.DueAt, title: real.Title);
			if (plan != null)
			{
				plan.Known = true;
				m.SaveWorld();
				m.RefreshPlanBlips();
				P4Log.Line("[LETTERJOBS] told lie from " + ((teller != null) ? teller.Name : "?") + " -> a " + plan.Kind + " at " + real.Place + " (no cash, loot or prices)");
			}
		}
	}

	internal static string Status()
	{
		P4LetterCfg cfg = get_Cfg();
		return Describe(cfg) + " | live " + ((Live != null) ? ("'" + Live.Title + "'" + (Live.Joined ? " joined" : (Live.BackedOff ? " backed off" : "")) + ", cattle " + Live.Cattle.Count) : "none") + " | held " + Holds + ", played " + Plays + ", herds " + Herds + ", joins " + Joins + ", back-offs " + Backs + " | last: " + LastLine;
	}

	internal static string Fake(NemesisMod m, string arg)
	{
		Ped character = Game.Player.Character;
		if (character == null)
		{
			return "no player";
		}
		bool flag = arg?.ToLowerInvariant().Contains("cattle") ?? false;
		string text = "laramie";
		if (arg != null)
		{
			string[] array = arg.Trim().Split(' ');
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length > 0 && array[i] != "cattle" && Gangs.ById(array[i]) != null)
				{
					text = array[i];
				}
			}
		}
		Vector3 forwardVector = character.ForwardVector;
		Vector3 at = Vector3.Zero;
		bool flag2 = false;
		for (int j = 0; j < 8; j++)
		{
			if (flag2)
			{
				break;
			}
			double num = Math.Atan2(forwardVector.Y, forwardVector.X) + (double)j * 0.785;
			at = Ground(new Vector3(character.Position.X + (float)(Math.Cos(num) * 140.0), character.Position.Y + (float)(Math.Sin(num) * 140.0), character.Position.Z));
			flag2 = !Wet(at);
		}
		if (!flag2)
		{
			return "no dry ground 140 m around you - move off the water and try again";
		}
		Plan plan = new Plan();
		plan.Id = "tb" + (Environment.TickCount & 0x7FFFFFFF).ToString("x", CultureInfo.InvariantCulture);
		plan.Gang = text;
		plan.Kind = "job";
		plan.Known = true;
		plan.ToldAbout = "TESTBENCH letterjob";
		plan.Title = (flag ? "run off cattle from a ranch near here" : "rob a traveller on the road near here");
		plan.Place = "near you (test)";
		plan.X = at.X;
		plan.Y = at.Y;
		plan.Z = at.Z;
		plan.DueAt = m.GameMinutesNow();
		plan.WindowMin = 180;
		plan.Crew = 3;
		m.Plans.Add(plan);
		m.SaveWorld();
		m.RefreshPlanBlips();
		P4Log.Line("[TESTBENCH-HOOK] letterjob " + (flag ? "cattle " : "") + text + " at " + at.X.ToString("0", CultureInfo.InvariantCulture) + "," + at.Y.ToString("0", CultureInfo.InvariantCulture));
		return "a known " + text + " job '" + plan.Title + "' is due now 140 m from you (map marker). Ride within 220 m: it plays live" + (flag ? " with a herd" : "") + ". Lock on to the leader: Ride with you / Back off. PASS = grudges.log 'is happening at' + nemesis_phase4.log [LETTERJOBS] live" + (flag ? " + herd" : "") + ", then one news line when it ends. letterjob status = " + Status();
	}
}

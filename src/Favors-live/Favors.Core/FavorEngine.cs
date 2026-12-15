using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Favors.Core;

internal sealed class FavorEngine
{
	public const string ModVersion = "0.1.13";

	public const string SaveFormat = "KATHETO.Favors.save";

	public readonly FavorsConfig Cfg;

	public readonly FavorSaveStore Store;

	public IWorldBus Bus;

	public Action<string, string> Log = delegate
	{
	};

	public FavorInstance Current;

	public int CooldownUntilDay;

	public int LastConsideredDay = -1;

	public int OffersMade;

	public int ResolvesMade;

	public string LastOfferedDef = "";

	public readonly List<string> RecentOffered = new List<string>();

	public string LastSiteId = "";

	public readonly List<TraceEntry> Trace = new List<TraceEntry>();

	public readonly List<string> LoadProblems = new List<string>();

	public string LoadSource = "fresh";

	public bool Dirty;

	public MissionPlan Mission;

	public RosterSnap Roster;

	public PaperRun Paper;

	public int ClockHour = -1;

	public long ClockMin;

	public Func<string, ManStats> CrewStats;

	public Func<string, int, string, string> Standing;

	public bool CrewHolds
	{
		get
		{
			if (Current != null && !string.IsNullOrEmpty(Current.CrewHeld))
			{
				if (Current.State != FavorState.Offered)
				{
					return Current.State == FavorState.Active;
				}
				return true;
			}
			return false;
		}
	}

	public FavorState State
	{
		get
		{
			if (Current != null)
			{
				return Current.State;
			}
			return FavorState.Idle;
		}
	}

	public bool MissionOpen
	{
		get
		{
			if (Mission != null && Current != null && Mission.FavorId == Current.Id)
			{
				if (Mission.Stage != MissionStage.Travel)
				{
					return Mission.Stage == MissionStage.Search;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanDoInPerson
	{
		get
		{
			if (Cfg.Missions.Enabled && Current != null && !CrewHolds && (Current.State == FavorState.Offered || Current.State == FavorState.Active) && MissionGen.Supports(Current.DefId))
			{
				return !MissionOpen;
			}
			return false;
		}
	}

	private string CrewCheck(string favorId, bool needHeld)
	{
		if (!Cfg.CrewEnabled)
		{
			return "crew favours are off ([Crew] Enabled=false)";
		}
		if (Current == null)
		{
			return "no open favour";
		}
		if (Current.State != FavorState.Offered && Current.State != FavorState.Active)
		{
			return "no open favour";
		}
		if (!string.IsNullOrEmpty(favorId) && !string.Equals(favorId, Current.Id, StringComparison.OrdinalIgnoreCase))
		{
			return "that favour is gone (now " + Current.Id + ")";
		}
		if (needHeld && string.IsNullOrEmpty(Current.CrewHeld))
		{
			return "your men do not have this one";
		}
		return null;
	}

	public string CrewCan()
	{
		string text = CrewCheck(null, needHeld: false);
		if (text != null)
		{
			return "no|" + text;
		}
		if (MissionOpen)
		{
			return "no|you are doing it yourself";
		}
		if (!string.IsNullOrEmpty(Current.CrewHeld))
		{
			return "no|your men already have it";
		}
		return "ok|" + Clean(Current.Id) + "|" + Clean(Current.Title) + "|" + Clean(Current.Town) + "|" + Clean(Current.DefId) + "|" + Clean(PlaceLine());
	}

	public string CrewTake(string favorId, string who)
	{
		string text = CrewCheck(favorId, needHeld: false);
		if (text != null)
		{
			return "no|" + text;
		}
		if (MissionOpen)
		{
			return "no|you are doing it yourself";
		}
		if (!string.IsNullOrEmpty(Current.CrewHeld))
		{
			return "no|your men already have it";
		}
		if (Current.State == FavorState.Offered)
		{
			Accept();
		}
		PaperGen.ParseWho(who, out var who2, out var _);
		Current.CrewHeld = (string.IsNullOrWhiteSpace(who2) ? "crew" : who2);
		if (Mission != null && Mission.FavorId == Current.Id && Mission.Stage == MissionStage.None)
		{
			Mission = null;
		}
		StartPaper(who);
		Dirty = true;
		Note(Current.OfferedOnDay, "CREW", "taken by " + Current.CrewHeld + ": " + Current.Title + (string.IsNullOrEmpty(PlaceLine()) ? "" : (" at " + PlaceLine())));
		BusNote(Current.Town, "FAVOR", "Your men took on " + Current.Title + " in " + Current.Town + (string.IsNullOrEmpty(PlaceLine()) ? "" : (", at " + PlaceLine())) + ".");
		return "ok|" + Clean(Current.Id);
	}

	public string CrewRelease(string favorId)
	{
		string text = CrewCheck(favorId, needHeld: true);
		if (text != null)
		{
			return "no|" + text;
		}
		Note(Current.OfferedOnDay, "CREW", "dropped by " + Current.CrewHeld + ": " + Current.Title);
		Current.CrewHeld = "";
		Paper = null;
		Dirty = true;
		return "ok|" + Clean(Current.Id);
	}

	public static string CrewWinBranch(FavorInstance f)
	{
		if (f == null)
		{
			return null;
		}
		string text = MissionGen.WinBranch(f.DefId);
		foreach (Branch branch in f.Branches)
		{
			if (text != null && string.Equals(branch.Id, text, StringComparison.OrdinalIgnoreCase))
			{
				return branch.Id;
			}
		}
		foreach (Branch branch2 in f.Branches)
		{
			if (!branch2.IsFail)
			{
				return branch2.Id;
			}
		}
		return null;
	}

	public ResolveResult CrewResolve(string favorId, bool won, string note)
	{
		string text = CrewCheck(favorId, needHeld: true);
		if (text != null)
		{
			return FailResult(text);
		}
		if (Current.State == FavorState.Offered)
		{
			Accept();
		}
		string crewHeld = Current.CrewHeld;
		ApplyPaperChoice(ref won, ref note);
		string text2 = (string.IsNullOrWhiteSpace(note) ? "" : (" (" + note.Trim() + ")"));
		if (won)
		{
			string text3 = ((Paper != null && !string.IsNullOrEmpty(Paper.BranchId)) ? Paper.BranchId : CrewWinBranch(Current));
			Branch branch = null;
			foreach (Branch branch2 in Current.Branches)
			{
				if (branch2.Id == text3)
				{
					branch = branch2;
					break;
				}
			}
			List<InfluenceDelta> list = new List<InfluenceDelta>();
			if (branch != null)
			{
				list.AddRange(branch.Effects);
			}
			string text4 = "Your men settled " + Current.Title + " in " + Current.Town + text2 + "." + ((branch != null && !string.IsNullOrEmpty(branch.ResolveText)) ? (" " + branch.ResolveText) : "");
			if (branch != null && branch.RevealsTwist && !string.IsNullOrEmpty(Current.Twist))
			{
				Current.TwistRevealed = true;
				text4 = text4 + " " + Current.Twist;
			}
			Note(Current.OfferedOnDay, "CREW", "done by " + crewHeld + ": " + Current.Title + " / " + (text3 ?? "none"));
			ResolveResult result = Finish("crew:" + (text3 ?? "none"), "resolved", text4, branch?.Reward ?? RewardKind.None, branch?.RewardDetail ?? "", list, failed: false);
			Current.CrewHeld = "";
			Paper = null;
			return result;
		}
		List<InfluenceDelta> list2 = new List<InfluenceDelta>();
		if (Cfg.Missions.ShareFail != 0)
		{
			list2.Add(new InfluenceDelta(Current.Town, "vdl", Cfg.Missions.ShareFail, "your men botched a favor")
			{
				Raw = true
			});
		}
		Note(Current.OfferedOnDay, "CREW", "failed by " + crewHeld + ": " + Current.Title);
		ResolveResult result2 = Finish("crew", "failed", "Your men botched " + Current.Title + " in " + Current.Town + text2 + ".", RewardKind.None, "", list2, failed: true);
		Current.CrewHeld = "";
		Paper = null;
		return result2;
	}

	public string CrewBus(string verb, string favorId, string arg)
	{
		try
		{
			switch ((verb ?? "").Trim().ToLowerInvariant())
			{
			case "can":
				return CrewCan();
			case "take":
				return CrewTake(favorId, arg);
			case "release":
				return CrewRelease(favorId);
			case "status":
			{
				string text = CrewCheck(favorId, needHeld: true);
				if (text != null)
				{
					return "no|" + text;
				}
				if (Paper == null)
				{
					return "ok|" + Clean(Current.Id) + "|" + Clean(PlaceLine()) + "|waiting";
				}
				string text2 = ((Paper.Pending == "orders") ? "choice" : ((Paper.Beat >= 4) ? "due" : "running"));
				return "ok|" + Clean(Current.Id) + "|" + Clean(Paper.SiteName) + "|" + text2 + "|" + Clean(Paper.LastToast) + "|" + Clean(Paper.Chosen);
			}
			case "choose":
			{
				string text3 = PaperChoose(arg);
				return (text3 != null) ? ("ok|" + Clean(arg) + "|" + Clean(text3)) : "no|no order waiting";
			}
			case "win":
			case "fail":
			{
				ResolveResult resolveResult = CrewResolve(favorId, verb.Trim().ToLowerInvariant() == "win", arg);
				return resolveResult.Ok ? ("ok|" + resolveResult.Outcome + "|" + Clean(resolveResult.Chronicle)) : ("no|" + Clean(resolveResult.Chronicle));
			}
			default:
				return "no|unknown verb '" + Clean(verb) + "'";
			}
		}
		catch (Exception ex)
		{
			return "no|error " + Clean(ex.Message);
		}
	}

	private static string Clean(string s)
	{
		return (s ?? "").Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');
	}

	public FavorEngine(FavorsConfig cfg, FavorSaveStore store)
	{
		Cfg = cfg;
		Store = store;
	}

	public void Load()
	{
		LoadProblems.Clear();
		string text = Store.Load(out LoadSource, LoadProblems);
		if (text == null)
		{
			LoadSource = "fresh";
			Note(-1, "SYSTEM", "fresh save");
			return;
		}
		try
		{
			FromJson(text);
			Note(-1, "SYSTEM", "loaded " + LoadSource + ((Current != null) ? (" (open " + Current.DefId + " " + Current.State.ToString() + ")") : ""));
		}
		catch (Exception ex)
		{
			LoadProblems.Add("parse failed: " + ex.Message);
			Current = null;
			LoadSource = "fresh";
			Note(-1, "SYSTEM", "save parse failed, starting fresh: " + ex.Message);
		}
	}

	public void Save(bool rotate)
	{
		if (Store != null && !Store.Write(ToJson(), rotate))
		{
			Log("ERROR", "SAVE failed: " + Store.LastError);
		}
		Dirty = false;
	}

	public bool Consider(WorldSnap snap, int roll, bool force)
	{
		if (snap == null)
		{
			return false;
		}
		if (Current != null && Current.State != FavorState.Resolved)
		{
			if (force)
			{
				Note(snap.Day, "SKIP", "force offer refused: " + Current.DefId + " is still " + Current.State);
			}
			return false;
		}
		if (!force && snap.Day > 0 && snap.Day < CooldownUntilDay)
		{
			if (LastConsideredDay != snap.Day)
			{
				LastConsideredDay = snap.Day;
				Note(snap.Day, "SKIP", "cooldown until day " + CooldownUntilDay);
			}
			return false;
		}
		if (!force && snap.Day > 0 && snap.Day == LastConsideredDay)
		{
			return false;
		}
		LastConsideredDay = snap.Day;
		FavorDef favorDef = null;
		List<FavorDef> list = Catalog.Active(Cfg);
		if (Cfg.RotateFavors)
		{
			favorDef = Rotation.PickBag(list, snap, RecentOffered, LastOfferedDef, Cfg.NoRepeatWithin);
			if (favorDef != null)
			{
				Note(snap.Day, "ROTATE", "rotation: last offered " + (string.IsNullOrEmpty(LastOfferedDef) ? "none" : LastOfferedDef) + " -> " + favorDef.Id + " of " + list.Count + (Catalog.Matches(favorDef, snap) ? " (trigger matches)" : " (no trigger match, its turn came)"));
			}
		}
		else if (force)
		{
			int num = OffersMade % list.Count;
			for (int i = 0; i < list.Count; i++)
			{
				FavorDef favorDef2 = list[(num + i) % list.Count];
				if (Catalog.Matches(favorDef2, snap))
				{
					favorDef = favorDef2;
					break;
				}
				if (favorDef == null)
				{
					favorDef = favorDef2;
				}
			}
		}
		else
		{
			foreach (FavorDef item in list)
			{
				if (Catalog.Matches(item, snap))
				{
					favorDef = item;
					break;
				}
			}
		}
		if (favorDef == null)
		{
			Note(snap.Day, "SKIP", "no catalog favor matches " + snap.Town + " control=" + snap.Control + " inf=" + InfluenceText(snap));
			return false;
		}
		Current = Catalog.Build(favorDef, snap, roll);
		Mission = null;
		OffersMade++;
		LastOfferedDef = favorDef.Id;
		RecentOffered.Add(favorDef.Id);
		while (RecentOffered.Count > 64)
		{
			RecentOffered.RemoveAt(0);
		}
		Dirty = true;
		Note(snap.Day, "OFFER", Current.Title + " in " + Current.Town + " (" + Current.DefId + ", vs " + Current.Faction + ")" + (string.IsNullOrEmpty(Current.Twist) ? "" : ", twist waiting"));
		BusNote(Current.Town, "FAVOR", "Offered: " + Current.Title + " — " + Current.Setup);
		return true;
	}

	public bool Accept()
	{
		if (Current == null || Current.State != FavorState.Offered)
		{
			return false;
		}
		Current.State = FavorState.Active;
		Dirty = true;
		Note(Current.OfferedOnDay, "ACCEPT", Current.Title);
		BusNote(Current.Town, "FAVOR", "Accepted: " + Current.Title + " in " + Current.Town + ".");
		return true;
	}

	public ResolveResult Decline()
	{
		if (Current == null || (Current.State != FavorState.Offered && Current.State != FavorState.Active))
		{
			return FailResult("nothing to decline");
		}
		if (MissionOpen)
		{
			MissionLogic.Fail(Mission, "you called off the job");
			Note(Current.OfferedOnDay, "MISSION", "called off: " + Current.Title);
		}
		return Finish(null, "declined", "You walked away from " + Current.Title + " in " + Current.Town + ".", RewardKind.None, "", new List<InfluenceDelta>(), failed: false);
	}

	public ResolveResult Choose(string branchId)
	{
		if (Current == null || Current.State != FavorState.Active)
		{
			return FailResult("no active favor");
		}
		Branch branch = null;
		foreach (Branch branch2 in Current.Branches)
		{
			if (string.Equals(branch2.Id, branchId, StringComparison.OrdinalIgnoreCase))
			{
				branch = branch2;
				break;
			}
		}
		if (branch == null)
		{
			return FailResult("unknown branch '" + branchId + "'");
		}
		string text = branch.ResolveText;
		if (branch.RevealsTwist && !string.IsNullOrEmpty(Current.Twist))
		{
			Current.TwistRevealed = true;
			text = text + " " + Current.Twist;
		}
		string outcome = (branch.IsFail ? "failed" : "resolved");
		return Finish(branch.Id, outcome, text, branch.Reward, branch.RewardDetail, branch.Effects, branch.IsFail);
	}

	public ResolveResult Fail(string why)
	{
		if (Current == null || (Current.State != FavorState.Offered && Current.State != FavorState.Active))
		{
			return FailResult("nothing to fail");
		}
		Branch branch = null;
		foreach (Branch branch2 in Current.Branches)
		{
			if (branch2.IsFail)
			{
				branch = branch2;
				break;
			}
		}
		if (branch != null)
		{
			return Choose(branch.Id);
		}
		string text = "The favor failed in " + Current.Town + (string.IsNullOrEmpty(why) ? "." : (": " + why + "."));
		return Finish("fail", "failed", text, RewardKind.None, "", new List<InfluenceDelta>(), failed: true);
	}

	public bool DropStale(string why)
	{
		if (Current == null || (Current.State != FavorState.Offered && Current.State != FavorState.Active))
		{
			return false;
		}
		if (Mission != null && Mission.FavorId == Current.Id && Mission.Stage != MissionStage.Done && Mission.Stage != MissionStage.Failed)
		{
			MissionLogic.Fail(Mission, why);
		}
		Current.State = FavorState.Resolved;
		Current.ChosenBranch = "";
		Current.Outcome = "dropped";
		Current.Reward = "None";
		Current.RewardDetail = "";
		Current.ResolvedOnDay = Math.Max(Current.OfferedOnDay, LastConsideredDay);
		Note(Current.ResolvedOnDay, "DROP", Current.Title + ": " + why + " (no pay, no standing change, no cooldown)");
		Dirty = true;
		return true;
	}

	public MissionPlan StartMission(int roll, long gameMin)
	{
		if (!CanDoInPerson)
		{
			return null;
		}
		if (Current.State == FavorState.Offered)
		{
			Accept();
		}
		MissionPlan missionPlan = ((Mission != null && Mission.FavorId == Current.Id && Mission.Stage == MissionStage.None) ? Mission : PlanJob(roll));
		if (missionPlan == null)
		{
			return null;
		}
		missionPlan.Stage = MissionStage.Travel;
		missionPlan.AcceptedMin = gameMin;
		missionPlan.ExpiresMin = ((gameMin > 0) ? (gameMin + (long)Math.Max(1, Cfg.Missions.Hours) * 60L) : 0);
		Mission = missionPlan;
		Dirty = true;
		Note(Current.OfferedOnDay, "MISSION", "in person: " + Current.Title + " - " + missionPlan.Mark + " at " + missionPlan.SiteName + " (" + missionPlan.FactionName + ", tell " + missionPlan.TellId + ")");
		BusNote(Current.Town, "FAVOR", "In person: " + Current.Title + ". The mark is at " + missionPlan.SiteName + ".");
		return missionPlan;
	}

	public MissionPlan PreviewMission(int roll)
	{
		if (Current == null || !MissionGen.Supports(Current.DefId) || !Cfg.Missions.Enabled)
		{
			return null;
		}
		if (Mission != null && Mission.FavorId == Current.Id)
		{
			if (Current.State == FavorState.Offered && Mission.Stage == MissionStage.None && ((Cfg.UseNemesisRoster && Roster != null && Roster.Loaded && string.IsNullOrEmpty(Mission.MarkSource)) || (Cfg.Missions.TargetsDailyLife && string.IsNullOrEmpty(Mission.LifeKind))))
			{
				Mission = PlanJob(roll);
				Dirty = true;
				if (Mission != null && !string.IsNullOrEmpty(Mission.RosterWhy))
				{
					Log("info", "[FAVOR] rebuilt offered plan: " + Mission.RosterWhy);
				}
			}
			return Mission;
		}
		Mission = PlanJob(roll);
		Dirty = true;
		if (Mission != null && !string.IsNullOrEmpty(Mission.RosterWhy))
		{
			Log("info", "[FAVOR] " + Mission.RosterWhy);
		}
		return Mission;
	}

	private MissionPlan PlanJob(int roll)
	{
		RosterSnap roster = (Cfg.UseNemesisRoster ? Roster : null);
		MissionPlan missionPlan = MissionGen.Plan(Current, roll, PlanCfg(), roster, ClockHour);
		if (missionPlan != null && !string.IsNullOrEmpty(missionPlan.SiteId))
		{
			LastSiteId = missionPlan.SiteId;
		}
		return missionPlan;
	}

	private MissionsConfig PlanCfgReadOnly()
	{
		MissionsConfig missions = Cfg.Missions;
		return new MissionsConfig
		{
			Enabled = missions.Enabled,
			Decoys = missions.Decoys,
			Guards = missions.Guards,
			Hours = missions.Hours,
			TargetsDailyLife = missions.TargetsDailyLife,
			PayDebt = missions.PayDebt,
			PayWitness = missions.PayWitness,
			PayDeserter = missions.PayDeserter,
			QuietBonus = missions.QuietBonus,
			RotateFavors = Cfg.RotateFavors,
			MaxTargetM = Cfg.MaxTargetM,
			AvoidSiteId = ""
		};
	}

	private MissionsConfig PlanCfg()
	{
		MissionsConfig missions = Cfg.Missions;
		missions.RotateFavors = Cfg.RotateFavors;
		missions.MaxTargetM = Cfg.MaxTargetM;
		missions.AvoidSiteId = (Cfg.RotateFavors ? LastSiteId : "");
		return missions;
	}

	public ResolveResult CompleteMission(MissionReward reward)
	{
		if (Mission == null || Current == null || Current.State != FavorState.Active || Mission.Stage != MissionStage.Done)
		{
			return FailResult("no finished job");
		}
		reward = reward ?? MissionLogic.Reward(Mission, Cfg.Missions);
		Branch branch = null;
		string b = ((Mission.TakenAlive && !string.IsNullOrEmpty(MissionGen.AliveBranch(Current.DefId))) ? MissionGen.AliveBranch(Current.DefId) : MissionGen.WinBranch(Current.DefId));
		foreach (Branch branch2 in Current.Branches)
		{
			if (string.Equals(branch2.Id, b, StringComparison.OrdinalIgnoreCase))
			{
				branch = branch2;
				break;
			}
		}
		List<InfluenceDelta> list = new List<InfluenceDelta>();
		if (branch != null)
		{
			foreach (InfluenceDelta effect in branch.Effects)
			{
				if (!WorldSnap.IsYou(effect.Faction))
				{
					list.Add(effect);
				}
			}
		}
		if (reward.Share != 0)
		{
			list.Add(new InfluenceDelta(Current.Town, "vdl", reward.Share, Mission.Quiet ? "a quiet favor done in person" : "a favor done in person")
			{
				Raw = true
			});
		}
		string text = MissionLogic.Story(Mission);
		if (branch != null && branch.RevealsTwist && !string.IsNullOrEmpty(Current.Twist))
		{
			Current.TwistRevealed = true;
			text = text + " " + Current.Twist;
		}
		text = text + " Paid " + reward.Line + ".";
		Note(Current.OfferedOnDay, "MISSION", "done: " + Mission.Outcome + ", " + reward.Line);
		return Finish("inperson", "resolved", text, branch?.Reward ?? RewardKind.None, branch?.RewardDetail ?? "", list, failed: false);
	}

	public ResolveResult FailMission(string why)
	{
		if (Current == null || Current.State != FavorState.Active)
		{
			return FailResult("no active favor");
		}
		if (Mission != null && Mission.Stage != MissionStage.Failed)
		{
			MissionLogic.Fail(Mission, why);
		}
		string text = MissionLogic.Story(Mission);
		if (Mission == null)
		{
			text = "In person: " + (why ?? "it went wrong") + ".";
		}
		Note(Current.OfferedOnDay, "MISSION", "failed: " + (Mission?.Outcome ?? why));
		List<InfluenceDelta> list = new List<InfluenceDelta>();
		if (Cfg.Missions.ShareFail != 0)
		{
			list.Add(new InfluenceDelta(Current.Town, "vdl", Cfg.Missions.ShareFail, "a favor gone wrong")
			{
				Raw = true
			});
		}
		return Finish("inperson", "failed", text, RewardKind.None, "", list, failed: true);
	}

	public static int ScaleStanding(int delta, double scale)
	{
		if (delta == 0)
		{
			return 0;
		}
		int num = (int)Math.Round((double)delta * scale, MidpointRounding.AwayFromZero);
		if (num != 0)
		{
			return num;
		}
		return Math.Sign(delta);
	}

	private ResolveResult Finish(string branchId, string outcome, string text, RewardKind reward, string rewardDetail, List<InfluenceDelta> effects, bool failed)
	{
		ResolveResult resolveResult = new ResolveResult
		{
			Ok = true,
			Outcome = outcome,
			Chronicle = text,
			Reward = reward.ToString(),
			RewardDetail = (rewardDetail ?? "")
		};
		Current.State = FavorState.Resolved;
		Current.ChosenBranch = branchId ?? "";
		Current.Outcome = outcome;
		Current.Reward = resolveResult.Reward;
		Current.RewardDetail = resolveResult.RewardDetail;
		Current.ResolvedOnDay = Math.Max(Current.OfferedOnDay, LastConsideredDay);
		CooldownUntilDay = Current.ResolvedOnDay + Math.Max(0, Cfg.CooldownDays);
		foreach (InfluenceDelta effect in effects)
		{
			Current.Applied.Add(effect);
			resolveResult.Effects.Add(effect);
			string item = ApplyInfluence(effect);
			resolveResult.AppliedNotes.Add(item);
		}
		string text2 = ((reward == RewardKind.None) ? "" : (" Reward: " + RewardLine(reward, rewardDetail)));
		BusNote(Current.Town, failed ? "FAVOR_FAIL" : "FAVOR", text + text2);
		Note(Current.ResolvedOnDay, failed ? "FAIL" : "RESOLVE", Current.Title + " / " + (branchId ?? "none") + " -> " + outcome + ". " + text + text2);
		ResolvesMade++;
		Dirty = true;
		return resolveResult;
	}

	private static string RewardLine(RewardKind k, string detail)
	{
		string text = k switch
		{
			RewardKind.CrewOffer => "a crew offer", 
			RewardKind.Safehouse => "a safehouse offered", 
			RewardKind.LawLooksAway => "the law looks away", 
			RewardKind.Intel => "intel", 
			_ => k.ToString(), 
		};
		if (!string.IsNullOrEmpty(detail))
		{
			return text + " — " + detail;
		}
		return text;
	}

	private string ApplyInfluence(InfluenceDelta d)
	{
		if (d == null)
		{
			return "no delta";
		}
		string text = null;
		if (Bus == null || !Bus.Available)
		{
			text = "bus down";
		}
		else
		{
			try
			{
				text = Bus.AddInfluence(d, "Favors");
				if (text == null || text == "ok")
				{
					return "applied " + d.Faction + " " + ((d.Delta >= 0) ? "+" : "") + d.Delta + " in " + d.Town;
				}
			}
			catch (Exception ex)
			{
				text = "bus error: " + ex.Message;
			}
		}
		if (WorldSnap.IsYou(d.Faction) && Standing != null)
		{
			int num = (d.Raw ? d.Delta : ScaleStanding(d.Delta, Cfg.Missions.StandingScale));
			string text2;
			try
			{
				text2 = Standing(d.Town, num, d.Reason ?? "favor") ?? "sent";
			}
			catch (Exception ex2)
			{
				text2 = "error " + ex2.Message;
			}
			Log("INFO", "[FAVOR] standing " + ((num >= 0) ? "+" : "") + num + " in " + d.Town + " (" + d.Reason + ") -> " + text2 + " (WorldSim: " + text + ")");
			return "standing " + ((num >= 0) ? "+" : "") + num + ": " + text2;
		}
		if (!(text == "bus down"))
		{
			return "refused: " + text;
		}
		return "bus down: kept local only (" + d.Faction + " " + ((d.Delta >= 0) ? "+" : "") + d.Delta + " in " + d.Town + ")";
	}

	private void BusNote(string place, string cat, string text)
	{
		try
		{
			Bus?.Note(place ?? "", cat ?? "FAVOR", text ?? "");
		}
		catch (Exception ex)
		{
			Log("ERROR", "bus Note: " + ex.Message);
		}
	}

	public void Note(int day, string kind, string text)
	{
		Trace.Add(new TraceEntry
		{
			Day = ((day >= 0) ? day : 0),
			Kind = (kind ?? "NOTE"),
			Text = (text ?? "")
		});
		while (Trace.Count > Math.Max(20, Cfg.ChronicleKept))
		{
			Trace.RemoveAt(0);
		}
		if (Cfg.LogVerbose)
		{
			Log("INFO", kind + " " + text);
		}
	}

	private static ResolveResult FailResult(string why)
	{
		return new ResolveResult
		{
			Ok = false,
			Outcome = "error",
			Chronicle = why
		};
	}

	public static string InfluenceText(WorldSnap s)
	{
		if (s == null || s.Influence.Count == 0)
		{
			return "-";
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, int> item in s.Influence)
		{
			if (item.Value > 0)
			{
				list.Add(item.Key + ":" + item.Value);
			}
		}
		list.Sort();
		if (list.Count != 0)
		{
			return string.Join(",", list);
		}
		return "-";
	}

	public string PlaceLine()
	{
		if (Current == null)
		{
			return "";
		}
		MissionPlan missionPlan = ((Mission != null && Mission.FavorId == Current.Id) ? Mission : null);
		if (missionPlan == null && MissionGen.Supports(Current.DefId))
		{
			missionPlan = MissionGen.Plan(Current, 1, PlanCfgReadOnly(), Cfg.UseNemesisRoster ? Roster : null);
		}
		return PaperGen.Where(Current, missionPlan);
	}

	public string PaperTick(long gameMin)
	{
		if (gameMin > 0)
		{
			ClockMin = gameMin;
		}
		if (Paper == null || !Cfg.UseTwoModes || !CrewHolds)
		{
			return null;
		}
		string text = PaperGen.Tick(Paper, ClockMin);
		if (text != null)
		{
			Dirty = true;
			Note((Current != null) ? Current.OfferedOnDay : 0, "PAPER", text);
			Log("info", "[FAVOR] paper: " + text);
		}
		return text;
	}

	public string PaperChoose(string choiceId)
	{
		if (Paper == null || !Cfg.UseTwoModes)
		{
			return null;
		}
		string text = PaperGen.Choose(Paper, choiceId);
		if (text != null)
		{
			Dirty = true;
			Note((Current != null) ? Current.OfferedOnDay : 0, "PAPER", text);
			Log("info", "[FAVOR] paper: " + text);
		}
		return text;
	}

	internal void StartPaper(string who)
	{
		if (!Cfg.UseTwoModes || Current == null)
		{
			Paper = null;
			return;
		}
		PaperGen.ParseWho(who, out var who2, out var stats);
		if (CrewStats != null)
		{
			try
			{
				ManStats manStats = CrewStats(who2);
				if (manStats != null)
				{
					if (manStats.Aim >= 0)
					{
						stats.Aim = manStats.Aim;
					}
					if (manStats.Nerve >= 0)
					{
						stats.Nerve = manStats.Nerve;
					}
					if (manStats.Loyalty >= 0)
					{
						stats.Loyalty = manStats.Loyalty;
					}
					if (!string.IsNullOrWhiteSpace(manStats.Name))
					{
						stats.Name = manStats.Name;
					}
				}
			}
			catch
			{
			}
		}
		MissionPlan plan = ((Mission != null && Mission.FavorId == Current.Id) ? Mission : (MissionGen.Supports(Current.DefId) ? MissionGen.Plan(Current, 1, PlanCfgReadOnly(), Cfg.UseNemesisRoster ? Roster : null) : null));
		long gameMin = ((ClockMin > 0) ? ClockMin : 1);
		Paper = PaperGen.Start(Current, plan, who2, gameMin, stats, Cfg.Missions.Hours);
		if (Paper != null)
		{
			Note(Current.OfferedOnDay, "PAPER", Paper.LastToast);
			Log("info", "[FAVOR] paper: " + Paper.LastToast);
		}
	}

	internal bool ApplyPaperChoice(ref bool won, ref string note)
	{
		if (Paper == null || !Cfg.UseTwoModes || !Paper.UsedChoices)
		{
			return false;
		}
		int roll = (int)(((ClockMin > 0) ? ClockMin : 0) + ((Current != null) ? (Current.OfferedOnDay * 17) : 0) + OffersMade * 13);
		PaperOutcome paperOutcome = PaperGen.Roll(Paper, roll);
		won = paperOutcome.Won;
		string text = paperOutcome.Text + ((paperOutcome.Fate != "ok" && paperOutcome.Fate != "") ? (" (" + paperOutcome.Fate + ")") : "") + " [" + paperOutcome.Roll + " vs " + paperOutcome.Chance + "%]";
		note = (string.IsNullOrWhiteSpace(note) ? text : (note.Trim() + "; " + text));
		Log("info", "[FAVOR] paper roll: " + text + (won ? (" -> win " + paperOutcome.BranchId) : " -> fail"));
		return true;
	}

	public string ToJson()
	{
		StringBuilder stringBuilder = new StringBuilder(2048);
		stringBuilder.Append("{\n  \"format\": ");
		MiniJson.Q(stringBuilder, "KATHETO.Favors.save");
		stringBuilder.Append(",\n  \"version\": ");
		MiniJson.Q(stringBuilder, "0.1.13");
		stringBuilder.Append(",\n  \"cooldownUntilDay\": ").Append(CooldownUntilDay);
		stringBuilder.Append(",\n  \"lastConsideredDay\": ").Append(LastConsideredDay);
		stringBuilder.Append(",\n  \"offersMade\": ").Append(OffersMade);
		stringBuilder.Append(",\n  \"resolvesMade\": ").Append(ResolvesMade);
		stringBuilder.Append(",\n  \"lastOfferedDef\": ");
		MiniJson.Q(stringBuilder, LastOfferedDef ?? "");
		stringBuilder.Append(",\n  \"recentOffered\": [");
		for (int i = 0; i < RecentOffered.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(", ");
			}
			MiniJson.Q(stringBuilder, RecentOffered[i]);
		}
		stringBuilder.Append("]");
		stringBuilder.Append(",\n  \"lastSiteId\": ");
		MiniJson.Q(stringBuilder, LastSiteId ?? "");
		stringBuilder.Append(",\n  \"current\": ");
		if (Current == null)
		{
			stringBuilder.Append("null");
		}
		else
		{
			WriteInst(stringBuilder, Current);
		}
		stringBuilder.Append(",\n  \"mission\": ");
		MissionLogic.Write(stringBuilder, Mission);
		stringBuilder.Append(",\n  \"paper\": ");
		PaperGen.Write(stringBuilder, Paper);
		stringBuilder.Append(",\n  \"trace\": [\n");
		for (int j = 0; j < Trace.Count; j++)
		{
			if (j > 0)
			{
				stringBuilder.Append(",\n");
			}
			stringBuilder.Append("    {\"day\": ").Append(Trace[j].Day).Append(", \"kind\": ");
			MiniJson.Q(stringBuilder, Trace[j].Kind);
			stringBuilder.Append(", \"text\": ");
			MiniJson.Q(stringBuilder, Trace[j].Text);
			stringBuilder.Append("}");
		}
		stringBuilder.Append("\n  ]\n}\n");
		return stringBuilder.ToString();
	}

	private static void WriteInst(StringBuilder sb, FavorInstance f)
	{
		sb.Append("{\n    \"id\": ");
		MiniJson.Q(sb, f.Id);
		sb.Append(",\n    \"defId\": ");
		MiniJson.Q(sb, f.DefId);
		sb.Append(",\n    \"title\": ");
		MiniJson.Q(sb, f.Title);
		sb.Append(",\n    \"town\": ");
		MiniJson.Q(sb, f.Town);
		sb.Append(",\n    \"setup\": ");
		MiniJson.Q(sb, f.Setup);
		sb.Append(",\n    \"faction\": ");
		MiniJson.Q(sb, f.Faction);
		sb.Append(",\n    \"state\": ");
		MiniJson.Q(sb, f.State.ToString());
		sb.Append(",\n    \"offeredOnDay\": ").Append(f.OfferedOnDay);
		sb.Append(",\n    \"resolvedOnDay\": ").Append(f.ResolvedOnDay);
		sb.Append(",\n    \"chosenBranch\": ");
		MiniJson.Q(sb, f.ChosenBranch ?? "");
		sb.Append(",\n    \"outcome\": ");
		MiniJson.Q(sb, f.Outcome ?? "");
		sb.Append(",\n    \"reward\": ");
		MiniJson.Q(sb, f.Reward ?? "");
		sb.Append(",\n    \"rewardDetail\": ");
		MiniJson.Q(sb, f.RewardDetail ?? "");
		sb.Append(",\n    \"twist\": ");
		MiniJson.Q(sb, f.Twist ?? "");
		sb.Append(",\n    \"twistRevealed\": ").Append(f.TwistRevealed ? "true" : "false");
		sb.Append(",\n    \"crewHeld\": ");
		MiniJson.Q(sb, f.CrewHeld ?? "");
		sb.Append(",\n    \"branches\": [\n");
		for (int i = 0; i < f.Branches.Count; i++)
		{
			Branch branch = f.Branches[i];
			if (i > 0)
			{
				sb.Append(",\n");
			}
			sb.Append("      {\"id\": ");
			MiniJson.Q(sb, branch.Id);
			sb.Append(", \"label\": ");
			MiniJson.Q(sb, branch.Label);
			sb.Append(", \"resolveText\": ");
			MiniJson.Q(sb, branch.ResolveText);
			sb.Append(", \"reward\": ");
			MiniJson.Q(sb, branch.Reward.ToString());
			sb.Append(", \"rewardDetail\": ");
			MiniJson.Q(sb, branch.RewardDetail ?? "");
			sb.Append(", \"isFail\": ").Append(branch.IsFail ? "true" : "false");
			sb.Append(", \"revealsTwist\": ").Append(branch.RevealsTwist ? "true" : "false");
			sb.Append(", \"effects\": [");
			for (int j = 0; j < branch.Effects.Count; j++)
			{
				if (j > 0)
				{
					sb.Append(", ");
				}
				InfluenceDelta influenceDelta = branch.Effects[j];
				sb.Append("{\"town\": ");
				MiniJson.Q(sb, influenceDelta.Town);
				sb.Append(", \"faction\": ");
				MiniJson.Q(sb, influenceDelta.Faction);
				sb.Append(", \"delta\": ").Append(influenceDelta.Delta).Append(", \"reason\": ");
				MiniJson.Q(sb, influenceDelta.Reason ?? "");
				sb.Append("}");
			}
			sb.Append("]}");
		}
		sb.Append("\n    ]\n  }");
	}

	private void FromJson(string text)
	{
		if (!(MiniJson.Parse(text) is Dictionary<string, object> dictionary))
		{
			throw new Exception("root is not an object");
		}
		string text2 = Str(dictionary, "format");
		if (!string.IsNullOrEmpty(text2) && text2 != "KATHETO.Favors.save")
		{
			throw new Exception("bad format " + text2);
		}
		CooldownUntilDay = Int(dictionary, "cooldownUntilDay");
		LastConsideredDay = Int(dictionary, "lastConsideredDay");
		OffersMade = Int(dictionary, "offersMade");
		ResolvesMade = Int(dictionary, "resolvesMade");
		LastOfferedDef = Str(dictionary, "lastOfferedDef") ?? "";
		LastSiteId = Str(dictionary, "lastSiteId") ?? "";
		RecentOffered.Clear();
		if (dictionary.TryGetValue("recentOffered", out var value) && value is List<object> list)
		{
			foreach (object item in list)
			{
				string text3 = item as string;
				if (!string.IsNullOrEmpty(text3))
				{
					RecentOffered.Add(text3);
				}
			}
		}
		Current = null;
		if (dictionary.TryGetValue("current", out var value2) && value2 is Dictionary<string, object> o)
		{
			Current = ReadInst(o);
		}
		Mission = null;
		if (dictionary.TryGetValue("mission", out var value3) && value3 is Dictionary<string, object> o2)
		{
			Mission = MissionLogic.Read(o2);
			MissionLogic.AfterLoad(Mission);
			if (Mission != null && (Current == null || Mission.FavorId != Current.Id))
			{
				Mission = null;
			}
		}
		if (string.IsNullOrEmpty(LastOfferedDef) && Current != null)
		{
			LastOfferedDef = Current.DefId ?? "";
		}
		if (RecentOffered.Count == 0 && !string.IsNullOrEmpty(LastOfferedDef))
		{
			RecentOffered.Add(LastOfferedDef);
		}
		Paper = null;
		if (dictionary.TryGetValue("paper", out var value4) && value4 is Dictionary<string, object> o3)
		{
			Paper = PaperGen.Read(o3);
			if (Paper != null && (Current == null || Paper.FavorId != Current.Id))
			{
				Paper = null;
			}
		}
		Trace.Clear();
		if (!dictionary.TryGetValue("trace", out var value5) || !(value5 is List<object> list2))
		{
			return;
		}
		foreach (object item2 in list2)
		{
			if (item2 is Dictionary<string, object> o4)
			{
				Trace.Add(new TraceEntry
				{
					Day = Int(o4, "day"),
					Kind = Str(o4, "kind"),
					Text = Str(o4, "text")
				});
			}
		}
	}

	private static FavorInstance ReadInst(Dictionary<string, object> o)
	{
		FavorInstance favorInstance = new FavorInstance
		{
			Id = Str(o, "id"),
			DefId = Str(o, "defId"),
			Title = Str(o, "title"),
			Town = Str(o, "town"),
			Setup = Str(o, "setup"),
			Faction = Str(o, "faction"),
			OfferedOnDay = Int(o, "offeredOnDay"),
			ResolvedOnDay = Int(o, "resolvedOnDay"),
			ChosenBranch = Str(o, "chosenBranch"),
			Outcome = Str(o, "outcome"),
			Reward = Str(o, "reward"),
			RewardDetail = Str(o, "rewardDetail"),
			Twist = Str(o, "twist"),
			TwistRevealed = Bool(o, "twistRevealed"),
			CrewHeld = Str(o, "crewHeld")
		};
		if (Enum.TryParse<FavorState>(Str(o, "state"), ignoreCase: true, out var result))
		{
			favorInstance.State = result;
		}
		if (o.TryGetValue("branches", out var value) && value is List<object> list)
		{
			foreach (object item in list)
			{
				if (!(item is Dictionary<string, object> dictionary))
				{
					continue;
				}
				Branch branch = new Branch
				{
					Id = Str(dictionary, "id"),
					Label = Str(dictionary, "label"),
					ResolveText = Str(dictionary, "resolveText"),
					RewardDetail = Str(dictionary, "rewardDetail"),
					IsFail = Bool(dictionary, "isFail"),
					RevealsTwist = Bool(dictionary, "revealsTwist")
				};
				if (Enum.TryParse<RewardKind>(Str(dictionary, "reward"), ignoreCase: true, out var result2))
				{
					branch.Reward = result2;
				}
				if (dictionary.TryGetValue("effects", out var value2) && value2 is List<object> list2)
				{
					foreach (object item2 in list2)
					{
						if (item2 is Dictionary<string, object> o2)
						{
							branch.Effects.Add(new InfluenceDelta(Str(o2, "town"), Str(o2, "faction"), Int(o2, "delta"), Str(o2, "reason")));
						}
					}
				}
				favorInstance.Branches.Add(branch);
			}
		}
		return favorInstance;
	}

	private static string Str(Dictionary<string, object> o, string k)
	{
		if (o == null || !o.TryGetValue(k, out var value) || value == null)
		{
			return "";
		}
		return Convert.ToString(value, CultureInfo.InvariantCulture);
	}

	private static int Int(Dictionary<string, object> o, string k)
	{
		if (o == null || !o.TryGetValue(k, out var value) || value == null)
		{
			return 0;
		}
		if (value is int)
		{
			return (int)value;
		}
		if (value is long num)
		{
			return (int)num;
		}
		int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
		return result;
	}

	private static bool Bool(Dictionary<string, object> o, string k)
	{
		if (o == null || !o.TryGetValue(k, out var value) || value == null)
		{
			return false;
		}
		if (value is bool)
		{
			return (bool)value;
		}
		return Convert.ToString(value, CultureInfo.InvariantCulture).Equals("true", StringComparison.OrdinalIgnoreCase);
	}
}

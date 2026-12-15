using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using DownedMod.Core;

namespace DownedMod;

internal sealed class Config
{
	private readonly Dictionary<string, string> _v = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, List<KeyValuePair<string, string>>> _sections = new Dictionary<string, List<KeyValuePair<string, string>>>(StringComparer.OrdinalIgnoreCase);

	public string Path;

	public bool FileFound;

	public bool Enabled = true;

	public bool DebugLog = true;

	public bool ShowHints = true;

	public bool DisableDuringMissions = true;

	public int MaxErrorsBeforeKill = 25;

	public KeyCombo KillSwitch = KeyCombo.Of(Keys.D, ctrl: true, shift: true);

	public bool DownOnLowHealth = true;

	public bool DownOnWrithe = true;

	public bool KoOneDown = true;

	public bool DownOnWoundsKo = true;

	public bool ForceDown = true;

	public bool IgnoreWhileDowned = true;

	public bool AloneBleedOut = true;

	public int DownedHealth = 100;

	public int RearmHealth = 130;

	public int RagdollDownedMs = 4000;

	public int RagdollDownedHealth = 175;

	public int ForcePoseAfterMs = 5000;

	public int ThreatPickDelayMs = 1500;

	public int AloneBleedOutSeconds = 150;

	public float ThreatRadius = 60f;

	public float HateRadius = 30f;

	public string PoseMode = "crawl";

	public bool SaveFromDeath = true;

	public bool SkipIfAlreadyInvincible = true;

	public int CriticalHealth = 30;

	public int FloorHealth = 15;

	public int GetUpGraceMs = 2000;

	public int AfterDeathDelayMs = 4000;

	public string AfterVanillaDeath = "doctor";

	public bool CrawlEnabled = true;

	public string CrawlDict = "mech_crawl@base";

	public string CrawlIdleAnim = "idle";

	public string CrawlMoveAnim = "onfront_fwd";

	public int CrawlAnimFlags = 1;

	public string CrawlNudge = "auto";

	public float CrawlNudgeSpeed = 0.45f;

	public float CrawlTurnRateDeg = 90f;

	public float CrawlMaxStep = 0.6f;

	public bool SelfTreatEnabled = true;

	public bool UseWoundsMod = true;

	public string TreatControl = "INPUT_WHISTLE";

	public int TreatStartHoldMs = 800;

	public int GetUpHealth = 150;

	public int WeakSeconds = 60;

	public string TreatDict = "ai_combat@damage@writhe@base";

	public string TreatAnim = "writhe_loop";

	public TreatTuning Treat = new TreatTuning();

	public bool PleadEnabled = true;

	public string PleadControl = "INPUT_INTERACT_OPTION1";

	public int PleadHoldMs = 1200;

	public bool VanillaHoldTiming = true;

	public string HoldTimingType = "MEDIUM_TIMED_EVENT";

	public int HoldFallbackMs = 1300;

	public string PromptStyle = "legacy";

	public string PromptPlacement = "auto";

	public int PromptCheckMs = 500;

	public string HintsOnScreen = "auto";

	public bool GiveUpEnabled = true;

	public string GiveUpControl = "INPUT_CONTEXT_X";

	public int GiveUpHoldMs = 500;

	public int GiveUpRequestMaxAgeMs = 1500;

	public float GiveUpAllyRadius = 150f;

	public int GiveUpCampHours = 2;

	public float GiveUpCampBedDist = 3.4f;

	public bool CleanEnabled = true;

	public bool CleanOnGiveUp = true;

	public bool CleanOnDeath = true;

	public bool CleanTakeCash = true;

	public bool CleanTakeValuables = true;

	public string CleanValuables = "PROVISION_BRACELET_GOLD,PROVISION_BRACELET_PLATINUM,PROVISION_BRACELET_SILVER,PROVISION_BUCKLE_GOLD,PROVISION_BUCKLE_PLATINUM,PROVISION_BUCKLE_SILVER,PROVISION_EARRING_GOLD,PROVISION_EARRING_PLATINUM,PROVISION_EARRING_SILVER,PROVISION_NECKLACE_GOLD,PROVISION_NECKLACE_PLATINUM,PROVISION_NECKLACE_SILVER,PROVISION_GOLDRING,PROVISION_RING_PLATINUM,PROVISION_RING_SILVER,PROVISION_GOLDTOOTH,PROVISION_GOLDBAR_LARGE,PROVISION_GOLDBAR_SMALL,PROVISION_GOLD_NUGGET,PROVISION_JEWELRYBAG_LG,PROVISION_JEWELRYBAG_SM,PROVISION_POCKET_WATCH_GOLD,PROVISION_POCKET_WATCH_PLATINUM,PROVISION_POCKET_WATCH_SILVER";

	public string CleanMessage = "They took everything but your knife and lasso.";

	public int CleanCampHours = 4;

	public int BloodZeroBleedOutSeconds = 20;

	public int LethalOrganBleedOutSeconds = 45;

	// 0.1.30: a Wounds blood-loss faint is a down with its own fate (see BledOut0130.cs).
	public bool DownOnWoundsBledOut = true;

	public bool CeasefireEndBus0131 = true;

	public bool BountyWipeOnce0132 = true;

	public bool WoundsFirstAid0133 = true;

	public bool VerifiedClear0134 = true;

	public int WakeHealthPct0134 = 80;

	public int NoDownSec0134 = 60;

	public int WantedOffSec0134 = 60;

	public bool WakeWatch0134 = true;

	public bool ChaseEnds0134 = true;

	public int LostSightSec0134 = 20;

	public bool OwnTownImmune0134 = true;

	public int OwnTownPct0134 = 30;

	public bool Pardon1213 = true;

	public bool ClearLawBus0135 = true;

	public bool GangWarNoBounty0136 = true;

	public bool Rules0136 = true;

	public bool CrewPickup0135 = true;

	public bool AvoidHostileTown0135 = true;

	public int BledOutAloneSeconds = 30;

	public float BledOutHelperRadius = 40f;

	public int BledOutDiePct = 50;

	public int BledOutWakeHealth = 60;

	public string LawRelGroups = "REL_COP,REL_PINKERTONS,REL_GUAMA_LAW,REL_BOUNTY_HUNTER";

	public TemperTuning Temper = new TemperTuning();

	public int ApproachTimeoutMs = 25000;

	public int ArrestWindowMs = 6000;

	public int RobWindowMs = 5000;

	public int PrisonerWindowMs = 6000;

	public int ExecuteWindowMs = 15000;

	public float StopDistance = 2f;

	public float LoseDeciderDistance = 90f;

	public string ExecutionOutcome = "doctor";

	public readonly Dictionary<string, int> Tempers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
	{
		{ "REL_GANG_ODRISCOLL", 70 },
		{ "REL_GANG_LEMOYNE_RAIDERS", 55 },
		{ "REL_GANG_MURFREE_BROOD", 92 },
		{ "REL_GANG_SKINNER_BROTHERS", 95 },
		{ "REL_GANG_LARAMIE_GANG", 50 },
		{ "REL_GANG_CREOLE", 55 },
		{ "REL_GANG_SMUGGLERS", 45 },
		{ "REL_UNICRIMINALS", 55 },
		{ "REL_CRIMINALS", 50 },
		{ "REL_TOWN_MOB", 60 },
		{ "REL_VANHORN_THUG", 45 },
		{ "REL_HILLBILLY", 65 },
		{ "REL_RE_ENEMY", 55 },
		{ "REL_PLAYER_ENEMY", 55 },
		{ "REL_GUNSLINGERS", 60 }
	};

	public int JailHours = 12;

	public int FineDollars = 10;

	public int ExtraHoursIfBroke = 12;

	public float FinePerBountyDollar = 1f;

	public bool ClearBounty = true;

	public int RobPercent = 60;

	public int RobHours = 2;

	public float RobWakeMinDist = 80f;

	public float RobWakeMaxDist = 150f;

	public float CampMinDist = 150f;

	public float CampMaxDist = 300f;

	public float CampListMaxDist = 1500f;

	public float GuardDistance = 12f;

	public float SpotDistance = 15f;

	public float StealthSpotFactor = 0.5f;

	public float SpotAngle = 70f;

	public float EscapeNearGuardRadius = 12f;

	public float FreeDistance = 70f;

	public int CampHours = 4;

	public int Guards = 2;

	public int EscapeBaseMs = 8000;

	public int EscapePerGuardMs = 3000;

	public int GuardCleanupDistance = 250;

	public bool UseCampList = true;

	public bool UseEngineCuffs;

	public bool SpawnGuards = true;

	public string TiedDict = "mech_loco_m@generic@handcuffed@unarmed@idle";

	public string TiedAnim = "idle";

	public string GuardWeapon = "WEAPON_REPEATER_CARBINE";

	public int TiedFlags = 31;

	public bool DoctorEnabled = true;

	public bool DoctorAllowDebt = true;

	public bool DoctorAutoCharge;

	public bool DoctorForgiveDebtWhenOff = true;

	public bool HealWithWoundsMod = true;

	public int BillDollars = 15;

	public int ExecutedExtraDollars = 10;

	public int BledOutExtraDollars = 5;

	public int DeathExtraDollars;

	public int DoctorHours = 6;

	public float WakeHealthFraction = 0.6f;

	public float DebtCollectRadius = 20f;

	public string AddReason = "ADD_REASON_DEFAULT";

	public int FadeOutMs = 1500;

	public int FadeInMs = 2000;

	public int LoadWaitMs = 2500;

	public int CollisionWaitMs = 6000;

	public float RoadNodeMaxDist = 150f;

	public int PostTransitionGraceMs = 8000;

	public bool UnderMapGuard = true;

	public List<Place> Doctors = new List<Place>();

	public List<Place> Jails = new List<Place>();

	public List<Place> Camps = new List<Place>();

	public const string DefaultWeapons = "WEAPON_REVOLVER_CATTLEMAN,WEAPON_REVOLVER_CATTLEMAN_JOHN,WEAPON_REVOLVER_CATTLEMAN_MEXICAN,WEAPON_REVOLVER_CATTLEMAN_PIG,WEAPON_REVOLVER_DOUBLEACTION,WEAPON_REVOLVER_DOUBLEACTION_EXOTIC,WEAPON_REVOLVER_DOUBLEACTION_GAMBLER,WEAPON_REVOLVER_DOUBLEACTION_MICAH,WEAPON_REVOLVER_LEMAT,WEAPON_REVOLVER_SCHOFIELD,WEAPON_REVOLVER_SCHOFIELD_GOLDEN,WEAPON_REVOLVER_SCHOFIELD_CALLOWAY,WEAPON_REVOLVER_NAVY,WEAPON_REVOLVER_NAVY_CROSSOVER,WEAPON_PISTOL_VOLCANIC,WEAPON_PISTOL_M1899,WEAPON_PISTOL_MAUSER,WEAPON_PISTOL_MAUSER_DRUNK,WEAPON_PISTOL_SEMIAUTO,WEAPON_REPEATER_CARBINE,WEAPON_REPEATER_WINCHESTER,WEAPON_REPEATER_WINCHESTER_JOHN,WEAPON_REPEATER_HENRY,WEAPON_REPEATER_EVANS,WEAPON_RIFLE_VARMINT,WEAPON_RIFLE_SPRINGFIELD,WEAPON_RIFLE_BOLTACTION,WEAPON_RIFLE_ELEPHANT,WEAPON_SNIPERRIFLE_ROLLINGBLOCK,WEAPON_SNIPERRIFLE_ROLLINGBLOCK_EXOTIC,WEAPON_SNIPERRIFLE_CARCANO,WEAPON_SHOTGUN_DOUBLEBARREL,WEAPON_SHOTGUN_DOUBLEBARREL_EXOTIC,WEAPON_SHOTGUN_SAWEDOFF,WEAPON_SHOTGUN_SEMIAUTO,WEAPON_SHOTGUN_PUMP,WEAPON_SHOTGUN_REPEATING,WEAPON_BOW,WEAPON_BOW_IMPROVED,WEAPON_MELEE_KNIFE,WEAPON_MELEE_KNIFE_JOHN,WEAPON_MELEE_MACHETE,WEAPON_MELEE_CLEAVER,WEAPON_MELEE_HATCHET,WEAPON_MELEE_HATCHET_HUNTER,WEAPON_MELEE_KNIFE_JAWBONE,WEAPON_THROWN_THROWING_KNIVES,WEAPON_THROWN_TOMAHAWK,WEAPON_THROWN_DYNAMITE,WEAPON_THROWN_MOLOTOV,WEAPON_THROWN_POISONBOTTLE";

	private static readonly string[] DefaultDoctors = new string[8] { "Valentine = -286.83, 806.38, 119.39, 280", "Saint Denis = 2725.10, -1230.73, 50.37, 90", "Strawberry = -1806.50, -430.50, 158.83, 330", "Rhodes = 1372.43, -1305.73, 77.97, 0", "Blackwater = -807.85, -1239.01, 43.56, 0", "Armadillo = -3650.37, -2645.63, -13.45, 0", "Annesburg = 2931.10, 1283.42, 44.65, 0", "Tumbleweed = -5517.38, -2936.82, -2.22, 0" };

	private static readonly string[] DefaultJails = new string[8] { "Valentine = -278.21, 807.05, 119.38, 0", "Rhodes = 1359.58, -1301.45, 77.77, 0", "Saint Denis = 2519.44, -1309.52, 48.98, 0", "Strawberry = -1809.93, -349.49, 164.66, 0", "Blackwater = -761.40, -1269.26, 44.07, 0", "Armadillo = -3621.78, -2603.33, -13.29, 0", "Tumbleweed = -5529.71, -2927.65, -1.36, 0", "Annesburg = 2906.60, 1312.02, 44.94, 0" };

	public bool AggroEnabled = true;

	public float AggroRadius = 150f;

	public float AggroHateRadius = 80f;

	public int AggroGraceMs = 180000;

	public bool AggroGuardNewPeds = true;

	public float AggroGuardRadius = 150f;

	public int AggroGuardTickMs = 500;

	public int AggroGuardScanMs = 1000;

	public int AggroScanCap = 400;

	public int AggroCalmBlockMs = 6000;

	public int AggroCalmRel = 3;

	public int AggroNeutralRel = 3;

	public bool AggroRestoreGroupsAfterGrace = true;

	public float AggroReleaseDist = 300f;

	public bool AggroClearWanted = true;

	public bool AggroLawDuringGrace = true;

	public bool AggroAimEndsCeasefire = true;

	public int AggroAimBreakMs = 1000;

	public bool AggroMeleeEndsCeasefire = true;

	public bool AggroShotEndsCeasefire = true;

	public bool AggroOnRespawn = true;

	public bool AggroFollowHostageK = true;

	public bool AggroLog = true;

	public KeyCombo PatchKey = KeyCombo.Of(Keys.T);

	public KeyCombo RopesKey = KeyCombo.Of(Keys.T);

	public int PromptShowDebounceMs = 120;

	public int PromptHideDebounceMs = 250;

	public bool KeysLog = true;

	public static Config Load(string path)
	{
		Config config = new Config
		{
			Path = path
		};
		try
		{
			if (File.Exists(path))
			{
				config.FileFound = true;
				string text = "";
				string[] array = File.ReadAllLines(path);
				for (int i = 0; i < array.Length; i++)
				{
					string text2 = array[i].Trim();
					if (text2.Length == 0 || text2[0] == ';' || text2[0] == '#')
					{
						continue;
					}
					if (text2[0] == '[' && text2.EndsWith("]"))
					{
						text = text2.Substring(1, text2.Length - 2).Trim();
						continue;
					}
					int num = text2.IndexOf('=');
					if (num > 0)
					{
						string text3 = text2.Substring(0, num).Trim();
						string text4 = text2.Substring(num + 1);
						int num2 = text4.IndexOf(';');
						if (num2 >= 0)
						{
							text4 = text4.Substring(0, num2);
						}
						text4 = text4.Trim();
						config._v[text + "." + text3] = text4;
						if (!config._sections.TryGetValue(text, out var value))
						{
							List<KeyValuePair<string, string>> list2 = (config._sections[text] = new List<KeyValuePair<string, string>>());
							value = list2;
						}
						value.Add(new KeyValuePair<string, string>(text3, text4));
					}
				}
			}
			else
			{
				Log.Info("Downed.ini not found at " + path + ", using defaults.");
			}
			config.Apply();
			try
			{
				config.LoadAggro();
			}
			catch (Exception ex)
			{
				Log.Error("aggro config: " + ex.Message);
			}
			try
			{
				config.LoadKeys0115();
			}
			catch (Exception ex2)
			{
				Log.Error("keys config: " + ex2.Message);
			}
		}
		catch (Exception ex3)
		{
			Log.Error("Config load failed, using defaults: " + ex3.Message);
			config.ApplyPlacesFallback();
		}
		return config;
	}

	private void Apply()
	{
		Enabled = B("General", "Enabled", Enabled);
		DebugLog = B("General", "DebugLog", DebugLog);
		ShowHints = B("General", "ShowHints", ShowHints);
		DisableDuringMissions = B("General", "DisableDuringMissions", DisableDuringMissions);
		MaxErrorsBeforeKill = Clamp(I("General", "MaxErrorsBeforeKill", MaxErrorsBeforeKill), 3, 1000);
		KillSwitch = K("General", "KillSwitch", KillSwitch);
		DownOnLowHealth = B("Downed", "DownOnLowHealth", DownOnLowHealth);
		DownOnWrithe = B("Downed", "DownOnWrithe", DownOnWrithe);
		DownOnWoundsKo = B("Downed", "DownOnWoundsKo", DownOnWoundsKo);
		KoOneDown = B("Downed", "KoOneDown", KoOneDown);
		ForceDown = B("Downed", "ForceDown", ForceDown);
		IgnoreWhileDowned = B("Downed", "IgnoreWhileDowned", IgnoreWhileDowned);
		AloneBleedOut = B("Downed", "AloneBleedOut", AloneBleedOut);
		DownedHealth = Clamp(I("Downed", "DownedHealth", DownedHealth), 5, 400);
		RearmHealth = Clamp(I("Downed", "RearmHealth", RearmHealth), DownedHealth + 1, 600);
		RagdollDownedMs = Clamp(I("Downed", "RagdollDownedMs", RagdollDownedMs), 0, 60000);
		RagdollDownedHealth = Clamp(I("Downed", "RagdollDownedHealth", RagdollDownedHealth), 0, 600);
		ForcePoseAfterMs = Clamp(I("Downed", "ForcePoseAfterMs", ForcePoseAfterMs), 500, 60000);
		ThreatPickDelayMs = Clamp(I("Downed", "ThreatPickDelayMs", ThreatPickDelayMs), 0, 20000);
		AloneBleedOutSeconds = Clamp(I("Downed", "AloneBleedOutSeconds", AloneBleedOutSeconds), 10, 3600);
		ThreatRadius = Fc("Downed", "ThreatRadius", ThreatRadius, 5f, 250f);
		HateRadius = Fc("Downed", "HateRadius", HateRadius, 0f, 250f);
		PoseMode = (S("Downed", "PoseMode", PoseMode) ?? "crawl").Trim().ToLowerInvariant();
		SaveFromDeath = B("Protect", "SaveFromDeath", SaveFromDeath);
		SkipIfAlreadyInvincible = B("Protect", "SkipIfAlreadyInvincible", SkipIfAlreadyInvincible);
		CriticalHealth = Clamp(I("Protect", "CriticalHealth", CriticalHealth), 1, 400);
		FloorHealth = Clamp(I("Protect", "FloorHealth", FloorHealth), 1, 400);
		GetUpGraceMs = Clamp(I("Protect", "GetUpGraceMs", GetUpGraceMs), 0, 30000);
		AfterDeathDelayMs = Clamp(I("Protect", "AfterDeathDelayMs", AfterDeathDelayMs), 0, 60000);
		AfterVanillaDeath = (S("Protect", "AfterVanillaDeath", AfterVanillaDeath) ?? "doctor").Trim().ToLowerInvariant();
		CrawlEnabled = B("Crawl", "Enabled", CrawlEnabled);
		CrawlDict = S("Crawl", "Dict", CrawlDict);
		CrawlIdleAnim = S("Crawl", "IdleAnim", CrawlIdleAnim);
		CrawlMoveAnim = S("Crawl", "MoveAnim", CrawlMoveAnim);
		CrawlAnimFlags = I("Crawl", "AnimFlags", CrawlAnimFlags);
		CrawlNudge = (S("Crawl", "Nudge", CrawlNudge) ?? "auto").Trim().ToLowerInvariant();
		CrawlNudgeSpeed = Fc("Crawl", "NudgeSpeed", CrawlNudgeSpeed, 0.05f, 3f);
		CrawlTurnRateDeg = Fc("Crawl", "TurnRateDeg", CrawlTurnRateDeg, 10f, 720f);
		CrawlMaxStep = Fc("Crawl", "MaxStepHeight", CrawlMaxStep, 0.1f, 3f);
		SelfTreatEnabled = B("SelfTreat", "Enabled", SelfTreatEnabled);
		UseWoundsMod = B("SelfTreat", "UseWoundsMod", UseWoundsMod);
		TreatControl = S("SelfTreat", "Control", TreatControl);
		TreatStartHoldMs = Clamp(I("SelfTreat", "StartHoldMs", TreatStartHoldMs), 100, 10000);
		GetUpHealth = Clamp(I("SelfTreat", "GetUpHealth", GetUpHealth), RearmHealth, 600);
		WeakSeconds = Clamp(I("SelfTreat", "WeakSeconds", WeakSeconds), 0, 3600);
		TreatDict = S("SelfTreat", "TreatDict", TreatDict);
		TreatAnim = S("SelfTreat", "TreatAnim", TreatAnim);
		Treat.OneTryBelow = Clamp(I("SelfTreat", "OneTryBelow", Treat.OneTryBelow), 0, 101);
		Treat.TwoTriesBelow = Clamp(I("SelfTreat", "TwoTriesBelow", Treat.TwoTriesBelow), Treat.OneTryBelow, 101);
		Treat.ThreeTriesBelow = Clamp(I("SelfTreat", "ThreeTriesBelow", Treat.ThreeTriesBelow), Treat.TwoTriesBelow, 101);
		Treat.BaseMs = Clamp(I("SelfTreat", "BaseMs", Treat.BaseMs), 500, 60000);
		Treat.MsPerSeverity = Clamp(I("SelfTreat", "MsPerSeverity", Treat.MsPerSeverity), 0, 1000);
		Treat.MaxMs = Clamp(I("SelfTreat", "MaxMs", Treat.MaxMs), Treat.BaseMs, 120000);
		PleadEnabled = B("Plead", "Enabled", PleadEnabled);
		PleadControl = S("Plead", "Control", PleadControl);
		PleadHoldMs = Clamp(I("Plead", "HoldMs", PleadHoldMs), 100, 10000);
		VanillaHoldTiming = B("Prompts", "VanillaHoldTiming", VanillaHoldTiming);
		HoldTimingType = S("Prompts", "HoldTimingType", HoldTimingType);
		HoldFallbackMs = Clamp(I("Prompts", "HoldFallbackMs", HoldFallbackMs), 300, 5000);
		PromptStyle = S("Prompts", "PromptStyle", PromptStyle).Trim().ToLowerInvariant();
		PromptPlacement = S("Prompts", "PromptPlacement", PromptPlacement).Trim().ToLowerInvariant();
		PromptCheckMs = Clamp(I("Prompts", "PromptCheckMs", PromptCheckMs), 100, 5000);
		HintsOnScreen = S("Prompts", "HintsOnScreen", HintsOnScreen).Trim().ToLowerInvariant();
		GiveUpEnabled = B("GiveUp", "GiveUpEnabled", GiveUpEnabled);
		GiveUpControl = S("GiveUp", "GiveUpControl", GiveUpControl);
		GiveUpHoldMs = Clamp(I("GiveUp", "GiveUpHoldMs", GiveUpHoldMs), 200, 10000);
		GiveUpRequestMaxAgeMs = Clamp(I("AuditFix", "GiveUpRequestMaxAgeMs", GiveUpRequestMaxAgeMs), 250, 5000);
		GiveUpAllyRadius = Fc("GiveUp", "GiveUpAllyRadius", GiveUpAllyRadius, 10f, 500f);
		GiveUpCampHours = Clamp(I("GiveUp", "GiveUpCampHours", GiveUpCampHours), 0, 48);
		GiveUpCampBedDist = Fc("GiveUp", "GiveUpCampBedDist", GiveUpCampBedDist, 0f, 20f);
		CleanEnabled = B("CleanRespawn", "Enabled", CleanEnabled);
		CleanOnGiveUp = B("CleanRespawn", "OnGiveUp", CleanOnGiveUp);
		CleanOnDeath = B("CleanRespawn", "OnDeath", CleanOnDeath);
		CleanTakeCash = B("CleanRespawn", "TakeCash", CleanTakeCash);
		CleanTakeValuables = B("CleanRespawn", "TakeValuables", CleanTakeValuables);
		CleanValuables = S("CleanRespawn", "Valuables", CleanValuables);
		CleanMessage = S("CleanRespawn", "Message", CleanMessage);
		CleanCampHours = Clamp(I("CleanRespawn", "CampHours", CleanCampHours), 0, 48);
		BloodZeroBleedOutSeconds = Clamp(I("Downed", "BloodZeroBleedOutSeconds", BloodZeroBleedOutSeconds), 3, 3600);
		LethalOrganBleedOutSeconds = Clamp(I("Downed", "LethalOrganBleedOutSeconds", LethalOrganBleedOutSeconds), 5, 3600);
		DownOnWoundsBledOut = B("Downed", "DownOnWoundsBledOut", DownOnWoundsBledOut);
		CeasefireEndBus0131 = B("Downed", "CeasefireEndBus", CeasefireEndBus0131);
		BountyWipeOnce0132 = B("Downed", "BountyWipeOnce", BountyWipeOnce0132);
		WoundsFirstAid0133 = B("Downed", "WoundsFirstAid", WoundsFirstAid0133);
		VerifiedClear0134 = B("Law", "VerifiedClear", VerifiedClear0134);
		WakeHealthPct0134 = Clamp(I("SafeWake", "WakeHealthPct", WakeHealthPct0134), 0, 100);
		NoDownSec0134 = Clamp(I("SafeWake", "NoDownSec", NoDownSec0134), 0, 600);
		WantedOffSec0134 = Clamp(I("SafeWake", "WantedOffSec", WantedOffSec0134), 0, 600);
		WakeWatch0134 = B("Law", "WakeWatch", WakeWatch0134);
		ChaseEnds0134 = B("Law", "ChaseEndsOnKillOrLost", ChaseEnds0134);
		LostSightSec0134 = Clamp(I("Law", "LostSightSec", LostSightSec0134), 5, 600);
		OwnTownImmune0134 = B("Law", "OwnTownImmune", OwnTownImmune0134);
		OwnTownPct0134 = Clamp(I("Law", "OwnTownPct", OwnTownPct0134), 1, 100);
		Pardon1213 = B("Downed", "Pardon1213", Pardon1213);
		ClearLawBus0135 = B("Law", "ClearLawBus", ClearLawBus0135);
		GangWarNoBounty0136 = B("Law", "GangWarNoBounty", GangWarNoBounty0136);
		Rules0136 = B("Rules", "Enabled", Rules0136);
		CrewPickup0135 = B("Downed", "CrewPickup", CrewPickup0135);
		AvoidHostileTown0135 = B("SafeWake", "AvoidHostileTown", AvoidHostileTown0135);
		BledOutAloneSeconds = Clamp(I("Downed", "BledOutAloneSeconds", BledOutAloneSeconds), 5, 600);
		BledOutHelperRadius = Fc("Downed", "BledOutHelperRadius", BledOutHelperRadius, 5f, 200f);
		BledOutDiePct = Clamp(I("Downed", "BledOutDiePct", BledOutDiePct), 0, 100);
		BledOutWakeHealth = Clamp(I("Downed", "BledOutWakeHealth", BledOutWakeHealth), 1, 300);
		LawRelGroups = S("Enemies", "LawRelGroups", LawRelGroups);
		TemperTuning temper = Temper;
		temper.DefaultGangTemper = Clamp(I("Enemies", "DefaultTemper", temper.DefaultGangTemper), 0, 100);
		temper.OtherTemper = Clamp(I("Enemies", "OtherTemper", temper.OtherTemper), 0, 100);
		temper.CouragePerRank = Clamp(I("Enemies", "CouragePerRank", temper.CouragePerRank), 0, 20);
		temper.PerFriendDead = Clamp(I("Enemies", "PerFriendDead", temper.PerFriendDead), 0, 50);
		temper.MaxFriendsCounted = Clamp(I("Enemies", "MaxFriendsCounted", temper.MaxFriendsCounted), 0, 20);
		temper.JitterRange = Clamp(I("Enemies", "JitterRange", temper.JitterRange), 0, 30);
		temper.RobBelow = Clamp(I("Enemies", "RobBelow", temper.RobBelow), 0, 101);
		temper.PrisonerBelow = Clamp(I("Enemies", "PrisonerBelow", temper.PrisonerBelow), temper.RobBelow, 101);
		temper.PleadDrop = Clamp(I("Enemies", "PleadDrop", temper.PleadDrop), 0, 100);
		temper.AllowArrest = B("Enemies", "AllowArrest", temper.AllowArrest);
		temper.AllowRob = B("Enemies", "AllowRob", temper.AllowRob);
		temper.AllowPrisoner = B("Enemies", "AllowPrisoner", temper.AllowPrisoner);
		temper.AllowExecute = B("Enemies", "AllowExecute", temper.AllowExecute);
		temper.LawEverExecutes = B("Enemies", "LawEverExecutes", temper.LawEverExecutes);
		temper.LawExecuteTemper = Clamp(I("Enemies", "LawExecuteTemper", temper.LawExecuteTemper), 0, 101);
		ApproachTimeoutMs = Clamp(I("Enemies", "ApproachTimeoutMs", ApproachTimeoutMs), 1000, 120000);
		ArrestWindowMs = Clamp(I("Enemies", "ArrestWindowMs", ArrestWindowMs), 0, 120000);
		RobWindowMs = Clamp(I("Enemies", "RobWindowMs", RobWindowMs), 0, 120000);
		PrisonerWindowMs = Clamp(I("Enemies", "PrisonerWindowMs", PrisonerWindowMs), 0, 120000);
		ExecuteWindowMs = Clamp(I("Enemies", "ExecuteWindowMs", ExecuteWindowMs), 3000, 120000);
		StopDistance = Fc("Enemies", "StopDistance", StopDistance, 0.8f, 15f);
		LoseDeciderDistance = Fc("Enemies", "LoseDeciderDistance", LoseDeciderDistance, 10f, 500f);
		ExecutionOutcome = (S("Enemies", "ExecutionOutcome", ExecutionOutcome) ?? "doctor").Trim().ToLowerInvariant();
		if (_sections.TryGetValue("Tempers", out var value))
		{
			foreach (KeyValuePair<string, string> item in value)
			{
				if (int.TryParse(item.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					Tempers[item.Key] = Clamp(result, 0, 100);
				}
			}
		}
		JailHours = Clamp(I("Jail", "Hours", JailHours), 0, 240);
		FineDollars = Clamp(I("Jail", "FineDollars", FineDollars), 0, 100000);
		FinePerBountyDollar = Fc("Jail", "FinePerBountyDollar", FinePerBountyDollar, 0f, 10f);
		ClearBounty = B("Jail", "ClearBounty", ClearBounty);
		ExtraHoursIfBroke = Clamp(I("Jail", "ExtraHoursIfBroke", ExtraHoursIfBroke), 0, 240);
		RobPercent = Clamp(I("Rob", "Percent", RobPercent), 0, 100);
		RobHours = Clamp(I("Rob", "Hours", RobHours), 0, 48);
		RobWakeMinDist = Fc("Rob", "WakeMinDist", RobWakeMinDist, 0f, 1000f);
		RobWakeMaxDist = Fc("Rob", "WakeMaxDist", RobWakeMaxDist, RobWakeMinDist, 2000f);
		CampMinDist = Fc("Prisoner", "CampMinDist", CampMinDist, 20f, 3000f);
		CampMaxDist = Fc("Prisoner", "CampMaxDist", CampMaxDist, CampMinDist, 5000f);
		CampListMaxDist = Fc("Prisoner", "CampListMaxDist", CampListMaxDist, 0f, 20000f);
		UseCampList = B("Prisoner", "UseCampList", UseCampList);
		CampHours = Clamp(I("Prisoner", "Hours", CampHours), 0, 48);
		SpawnGuards = B("Prisoner", "SpawnGuards", SpawnGuards);
		Guards = Clamp(I("Prisoner", "Guards", Guards), 0, 4);
		GuardDistance = Fc("Prisoner", "GuardDistance", GuardDistance, 3f, 50f);
		SpotDistance = Fc("Prisoner", "SpotDistance", SpotDistance, 0f, 100f);
		StealthSpotFactor = Fc("Prisoner", "StealthSpotFactor", StealthSpotFactor, 0f, 1f);
		SpotAngle = Fc("Prisoner", "SpotAngle", SpotAngle, 10f, 180f);
		EscapeBaseMs = Clamp(I("Prisoner", "EscapeBaseMs", EscapeBaseMs), 500, 120000);
		EscapePerGuardMs = Clamp(I("Prisoner", "EscapePerGuardMs", EscapePerGuardMs), 0, 60000);
		EscapeNearGuardRadius = Fc("Prisoner", "EscapeNearGuardRadius", EscapeNearGuardRadius, 0f, 100f);
		FreeDistance = Fc("Prisoner", "FreeDistance", FreeDistance, 10f, 1000f);
		GuardCleanupDistance = Clamp(I("Prisoner", "GuardCleanupDistance", GuardCleanupDistance), 50, 2000);
		UseEngineCuffs = B("Prisoner", "UseEngineCuffs", UseEngineCuffs);
		TiedDict = S("Prisoner", "TiedDict", TiedDict);
		TiedAnim = S("Prisoner", "TiedAnim", TiedAnim);
		TiedFlags = I("Prisoner", "TiedFlags", TiedFlags);
		GuardWeapon = S("Prisoner", "GuardWeapon", GuardWeapon);
		DoctorEnabled = B("Doctor", "Enabled", DoctorEnabled);
		DoctorAllowDebt = B("Doctor", "AllowDebt", DoctorAllowDebt);
		DoctorAutoCharge = B("Doctor", "AutoCharge", DoctorAutoCharge);
		DoctorForgiveDebtWhenOff = B("Doctor", "ForgiveDebtWhenOff", DoctorForgiveDebtWhenOff);
		HealWithWoundsMod = B("Doctor", "HealWithWoundsMod", HealWithWoundsMod);
		BillDollars = Clamp(I("Doctor", "BillDollars", BillDollars), 0, 100000);
		ExecutedExtraDollars = Clamp(I("Doctor", "ExecutedExtraDollars", ExecutedExtraDollars), 0, 100000);
		BledOutExtraDollars = Clamp(I("Doctor", "BledOutExtraDollars", BledOutExtraDollars), 0, 100000);
		DeathExtraDollars = Clamp(I("Doctor", "DeathExtraDollars", DeathExtraDollars), 0, 100000);
		DoctorHours = Clamp(I("Doctor", "Hours", DoctorHours), 0, 72);
		WakeHealthFraction = Fc("Doctor", "WakeHealthFraction", WakeHealthFraction, 0.05f, 1f);
		DebtCollectRadius = Fc("Doctor", "DebtCollectRadius", DebtCollectRadius, 0f, 200f);
		AddReason = S("Weapons", "AddReason", AddReason);
		FadeOutMs = Clamp(I("Fade", "FadeOutMs", FadeOutMs), 0, 10000);
		FadeInMs = Clamp(I("Fade", "FadeInMs", FadeInMs), 0, 10000);
		LoadWaitMs = Clamp(I("Fade", "LoadWaitMs", LoadWaitMs), 0, 20000);
		CollisionWaitMs = Clamp(I("SafeWake", "CollisionWaitMs", CollisionWaitMs), 0, 30000);
		RoadNodeMaxDist = Clamp(I("SafeWake", "RoadNodeMaxDist", (int)RoadNodeMaxDist), 0, 1000);
		PostTransitionGraceMs = Clamp(I("SafeWake", "PostTransitionGraceMs", PostTransitionGraceMs), 0, 60000);
		UnderMapGuard = B("SafeWake", "UnderMapGuard", UnderMapGuard);
		Doctors = ReadPlaces("Doctors", DefaultDoctors);
		Jails = ReadPlaces("Jails", DefaultJails);
		Camps = ReadPlaces("Camps", new string[0]);
	}

	private void ApplyPlacesFallback()
	{
		Doctors = ReadPlaces("", DefaultDoctors);
		Jails = ReadPlaces("", DefaultJails);
		Camps = new List<Place>();
	}

	private List<Place> ReadPlaces(string section, string[] defaults)
	{
		List<Place> list = new List<Place>();
		if (section.Length > 0 && _sections.TryGetValue(section, out var value) && value.Count > 0)
		{
			foreach (KeyValuePair<string, string> item in value)
			{
				Place place = Place.Parse(item.Key, item.Value);
				if (place != null)
				{
					list.Add(place);
					continue;
				}
				Log.Error("[" + section + "] bad entry '" + item.Key + " = " + item.Value + "' (want x, y, z[, heading])");
			}
			if (list.Count > 0 || section == "Camps")
			{
				return list;
			}
		}
		foreach (string text in defaults)
		{
			int num = text.IndexOf('=');
			Place place2 = Place.Parse(text.Substring(0, num), text.Substring(num + 1));
			if (place2 != null)
			{
				list.Add(place2);
			}
		}
		return list;
	}

	private static string Mode(string s)
	{
		s = (s ?? "stash").Trim().ToLowerInvariant();
		if (!(s == "lose") && !(s == "none"))
		{
			return "stash";
		}
		return s;
	}

	private string S(string sec, string key, string d)
	{
		if (!_v.TryGetValue(sec + "." + key, out var value))
		{
			return d;
		}
		return value;
	}

	private bool B(string sec, string key, bool d)
	{
		if (!_v.TryGetValue(sec + "." + key, out var value))
		{
			return d;
		}
		switch (value.Trim().ToLowerInvariant())
		{
		case "1":
		case "yes":
		case "on":
		case "true":
			return true;
		case "0":
		case "off":
		case "no":
		case "false":
			return false;
		default:
			return d;
		}
	}

	private int I(string sec, string key, int d)
	{
		if (!_v.TryGetValue(sec + "." + key, out var value) || !int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		return result;
	}

	private float Fc(string sec, string key, float d, float lo, float hi)
	{
		if (!_v.TryGetValue(sec + "." + key, out var value) || !float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			result = d;
		}
		return Math.Max(lo, Math.Min(hi, result));
	}

	private KeyCombo K(string sec, string key, KeyCombo d)
	{
		if (!_v.TryGetValue(sec + "." + key, out var value))
		{
			return d;
		}
		if (KeyCombo.TryParse(value, out var c))
		{
			return c;
		}
		if (value.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			return default(KeyCombo);
		}
		string[] obj = new string[8] { "[", sec, "] ", key, "='", value, "' is not a key, using ", null };
		KeyCombo keyCombo = d;
		obj[7] = keyCombo.ToString();
		Log.Error(string.Concat(obj));
		return d;
	}

	private static int Clamp(int v, int lo, int hi)
	{
		return Math.Max(lo, Math.Min(hi, v));
	}

	public string Summary()
	{
		string[] obj = new string[38]
		{
			"downedHp=",
			DownedHealth.ToString(),
			" rearm=",
			RearmHealth.ToString(),
			" critical=",
			CriticalHealth.ToString(),
			" floor=",
			FloorHealth.ToString(),
			" pose=",
			PoseMode,
			" crawl=",
			CrawlEnabled.ToString(),
			" treat=",
			SelfTreatEnabled.ToString(),
			"(",
			TreatControl,
			") plead=",
			PleadEnabled.ToString(),
			"(",
			PleadControl,
			") execOutcome=",
			ExecutionOutcome,
			" afterDeath=",
			AfterVanillaDeath,
			" jailConfiscate=",
			"never",
			" prisonerConfiscate=",
			"never",
			" doctors=",
			Doctors.Count.ToString(),
			" jails=",
			Jails.Count.ToString(),
			" camps=",
			Camps.Count.ToString(),
			" kill=",
			null,
			null,
			null
		};
		KeyCombo killSwitch = KillSwitch;
		obj[35] = killSwitch.ToString();
		obj[36] = " recall=";
		obj[37] = "none";
		return string.Concat(obj);
	}

	internal void LoadAggro()
	{
		AggroEnabled = B("AggroReset", "Enabled", AggroEnabled);
		AggroRadius = Fc("AggroReset", "Radius", AggroRadius, 20f, 500f);
		AggroHateRadius = Fc("AggroReset", "HateRadius", AggroHateRadius, 0f, 500f);
		AggroGraceMs = Clamp(I("AggroReset", "GraceMs", AggroGraceMs), 0, 1800000);
		AggroGuardNewPeds = B("AggroReset", "GuardNewPeds", AggroGuardNewPeds);
		AggroGuardRadius = Fc("AggroReset", "GuardRadius", AggroGuardRadius, 20f, 500f);
		AggroGuardTickMs = Clamp(I("AggroReset", "GuardTickMs", AggroGuardTickMs), 100, 5000);
		AggroGuardScanMs = Clamp(I("AggroReset", "GuardScanMs", AggroGuardScanMs), 250, 10000);
		AggroScanCap = Clamp(I("AggroReset", "ScanCap", AggroScanCap), 50, 1000);
		AggroCalmBlockMs = Clamp(I("AggroReset", "CalmBlockMs", AggroCalmBlockMs), 0, 60000);
		AggroCalmRel = Clamp(I("AggroReset", "CalmRel", AggroCalmRel), 0, 5);
		AggroNeutralRel = Clamp(I("AggroReset", "NeutralRel", AggroNeutralRel), 0, 5);
		AggroRestoreGroupsAfterGrace = B("AggroReset", "RestoreGroupsAfterGrace", AggroRestoreGroupsAfterGrace);
		AggroReleaseDist = Fc("AggroReset", "ReleaseDist", AggroReleaseDist, 50f, 2000f);
		AggroClearWanted = B("AggroReset", "ClearWanted", AggroClearWanted);
		AggroLawDuringGrace = B("AggroReset", "LawDuringGrace", AggroLawDuringGrace);
		AggroAimEndsCeasefire = B("AggroReset", "AimEndsCeasefire", AggroAimEndsCeasefire);
		AggroAimBreakMs = Clamp(I("AggroReset", "AimBreakMs", AggroAimBreakMs), 0, 10000);
		AggroMeleeEndsCeasefire = B("AggroReset", "MeleeEndsCeasefire", AggroMeleeEndsCeasefire);
		AggroShotEndsCeasefire = B("AggroReset", "ShotEndsCeasefire", AggroShotEndsCeasefire);
		AggroOnRespawn = B("AggroReset", "OnRespawn", AggroOnRespawn);
		AggroFollowHostageK = B("AggroReset", "FollowHostageK", AggroFollowHostageK);
		AggroLog = B("AggroReset", "Log", AggroLog);
	}

	internal void LoadKeys0115()
	{
		PatchKey = K("DownedKeys", "PatchKey", PatchKey);
		RopesKey = K("DownedKeys", "RopesKey", RopesKey);
		PromptShowDebounceMs = Clamp(I("DownedKeys", "ShowDebounceMs", PromptShowDebounceMs), 0, 2000);
		PromptHideDebounceMs = Clamp(I("DownedKeys", "HideDebounceMs", PromptHideDebounceMs), 0, 2000);
		KeysLog = B("DownedKeys", "Log", KeysLog);
	}
}


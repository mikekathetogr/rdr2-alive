using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using RDR2.Math;

namespace OutfitMod;

internal sealed class Config
{
	public bool BagGunsEnabled = true;

	public int BagGunsQuietMs = 8000;

	public int BagGunsWindowMs = 180000;

	public int BagGunsMaxPerFight = 8;

	public int BagGunsStepMs = 20000;

	public int BagGunsKneelMs = 1500;

	public int BagGunsChestAmmo = 30;

	public int BagGunsScanMs = 3000;

	public float BagGunsRangeM = 25f;

	public float BagGunsManReachM = 35f;

	public float BagGunsBodyM = 3f;

	public float BagGunsKeepNearYouM = 4f;

	public float BagGunsYouLootingM = 2.5f;

	public bool BagGunsLoose = true;

	public string BagGunsInto = "stockpile";

	public bool NemBossStayHome = true;

	public int NemBossMinRank = 2;

	public bool DeathKoGuard = true;

	public int DeathConfirmMs = 1500;

	public bool CampAutoCell = true;

	public int CampCellWalkMs = 12000;

	public int CampCellDelayMs = 1500;

	public float CampCellArriveM = 2.5f;

	public float CampCellWalkSpeed = 1f;

	public string Path;

	private readonly Dictionary<string, string> _v = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, string> _sec = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public bool Enabled = true;

	public bool DebugLog;

	public bool DisableDuringMissions = true;

	public bool ShowMessages = true;

	public Keys StatusKey = Keys.F2;

	public Keys KillSwitchKey = Keys.O;

	public bool KillSwitchCtrl = true;

	public bool KillSwitchShift = true;

	public string SaveDir = "";

	public bool UseNemesis = true;

	public bool IgnoreArmyAsHolder = true;

	public string NemesisDir = "";

	public int NemesisPollMs = 15000;

	public float EnemyScale = 1.4f;

	public float EnemyDriftPerPoll = 0.04f;

	public bool RecruitEnabled = true;

	public int RecruitBaseChance = 40;

	public int RecruitMin = 5;

	public int RecruitMax = 90;

	public int PosseCap = 4;

	public bool FollowersMountUp = true;

	public string FollowerHorseModel = "A_C_Horse_KentuckySaddle_Black";

	public string FollowerWeapon = "WEAPON_REPEATER_CARBINE";

	public string FollowerSidearm = "WEAPON_REVOLVER_CATTLEMAN";

	public float FollowerLeashM = 220f;

	public bool FollowerBlips = true;

	public float TakeoverAt = 60f;

	public float LoseAt = 35f;

	public float KillHolderGain = 2.5f;

	public float KillHolderHit = 2f;

	public float KillOtherGangGain = 1f;

	public float KillUnknownHostileGain = 0.5f;

	public float KillCivilianLoss = 1f;

	public float JailGain = 4f;

	public float JailHit = 3f;

	public float ExecuteGain = 2f;

	public float TreasuryGain = 15f;

	public float TreasuryHit = 10f;

	public float CampGain = 12f;

	public float CampHit = 8f;

	public float CollectGain = 3f;

	public int CollectBaseDollars = 6;

	public float CollectPerInfluence = 0.12f;

	public int DailyCutBase = 12;

	public float DailyCutPerInfluence = 0.25f;

	public float YourDecayPerHour = 0.25f;

	public float EnemyRegainPerHour = 0.5f;

	public float StationedStopsDecay = 1f;

	public bool LoungersEnabled = true;

	public int LoungersMax = 2;

	public string LoungerScenario = "WORLD_HUMAN_SMOKE";

	public float BusinessRadius = 9f;

	public float ShopkeeperRadius = 2.5f;

	public bool RaidsEnabled = true;

	public int RaidBaseChance = 8;

	public int RaidMaxChance = 35;

	public int RaidCooldownSec = 420;

	public int RaidMaxMen = 4;

	public float RaidMinInfluence = 15f;

	public float RaidMinEnemy = 10f;

	public float RaidSpawnMin = 75f;

	public float RaidSpawnMax = 110f;

	public float RaidWinGain = 5f;

	public float RaidFleeHit = 3f;

	public bool RaidBlips = true;

	public bool StakesEnabled = true;

	public float DeathInfluenceLoss = 15f;

	public float CaughtInfluenceLoss = 10f;

	public float DeathEnemyGain = 5f;

	public int DeathPurseLossPct = 50;

	public int CaughtPurseLossPct = 30;

	public int FollowerKilledPct = 35;

	public int FollowerCapturedPct = 35;

	public bool PrisonEnabled = true;

	public float HideoutRadius = 6f;

	public float JailRadius = 4.5f;

	public int InterrogateHours = 1;

	public int InterrogateCooldownHours = 3;

	public int RansomBase = 20;

	public int RansomPerRank = 30;

	public int BuyBackBase = 40;

	public bool InterrogateFade = true;

	public string HoldTimingType = "MEDIUM_TIMED_EVENT";

	public int HoldFallbackMs = 1300;

	public bool VanillaHoldTiming = true;

	public string Slot1Control = "INPUT_INTERACT_OPTION1";

	public string Slot2Control = "INPUT_CONTEXT_X";

	public string Slot3Control = "INPUT_OPEN_JOURNAL";

	public string Slot4Control = "INPUT_CONTEXT_A";

	public string RecruitControl = "INPUT_INTERACT_LOCKON_A";

	public string MemberOrderControl = "INPUT_INTERACT_OPTION1";

	public string MemberHomeControl = "INPUT_INTERACT_LOCKON_A";

	public bool PersonCirclesUnderLockOn = true;

	public float PersonAmbientRadius = 3f;

	public string PromptStyle = "legacy";

	public string PromptPlacement = "auto";

	public string PromptPageControl = "INPUT_PROMPT_PAGE_NEXT";

	public int PromptCheckMs = 500;

	public bool KeepLooks = true;

	public bool RescueEnabled = true;

	public int RescueGuardsMin = 2;

	public int RescueGuardsMax = 3;

	public float RescueSpawnRadius = 140f;

	public float RescueAreaRadius = 40f;

	public bool RescueFindHint = true;

	public float RescueFreeRadius = 2.6f;

	public bool HoldGroundEnabled = true;

	public float OffscreenRaidBaseChance = 3f;

	public float OffscreenRaidPerEnemy = 0.05f;

	public float OffscreenNoDefenderLoss = 6f;

	public float OffscreenWinGain = 2f;

	public float OffscreenLossYou = 5f;

	public int OffscreenWinDeathPct = 10;

	public int OffscreenLossDeathPct = 30;

	public int OffscreenLossCapturePct = 20;

	public bool HideoutAttacksEnabled = true;

	public int HideoutAttackChance = 12;

	public int HideoutAttackCooldownSec = 1200;

	public int HideoutAttackMen = 3;

	public int HideoutLeaderReward = 30;

	public int HideoutFleePursePct = 25;

	public int CuffedBreakoutPct = 25;

	public float HideoutAttackRange = 120f;

	public float HideoutAttackGain = 8f;

	public float HideoutFleeLoss = 6f;

	public bool CampEnabled = true;

	public bool CampFade = true;

	public bool RandomStats = true;

	public bool CampBlips = true;

	public string CampFireModel = "p_campfirecombined01x";

	public string CampPotModel = "p_cauldron01x";

	public string CampBedrollModel = "p_bedrollopen01x";

	public string CampTentModel = "p_ambtentoilskin01x";

	public string CampPoleModel = "p_gangpost01x";

	public int CampBedrolls = 3;

	public int CampTents = 1;

	public int CampEatCooldownMin = 120;

	public int CampEatCore = 50;

	public int CampStruggleChance = 35;

	public float CampSpawnRadius = 90f;

	public float CampDespawnRadius = 140f;

	public float CampPoleRadius = 3.5f;

	public float CampPotRadius = 2.2f;

	public float CampPoleBack = 0.3f;

	public float CampPoleDist = 5.5f;

	public float CampPoleAngle = 90f;

	public float CampPotDist = 1.1f;

	public float CampBedDist = 3.4f;

	public float CampTentDist = 7f;

	public string CampTiedDict = "amb_camp@world_camp_kieran_tied_up_tree@male_a@base";

	public string CampTiedAnim = "base";

	public int CampPoles = 2;

	public int CampCageCapacity = 2;

	public int CampWagonCapacity = 4;

	public int CampPoleSitAfterMin = 30;

	public float CampPoleSpread = 40f;

	public float CampCageDist = 8.5f;

	public float CampCageAngle = 90f;

	public float CampCageRadius = 3.8f;

	public float CampCageSitZ = 0.02f;

	public float CampWagonDist = 9.5f;

	public float CampWagonAngle = -90f;

	public float CampWagonRadius = 4.5f;

	public float CampWagonHeadingOffset = 90f;

	public float CampWagonSitZ = 0.15f;

	public float CampPoleSitBack = 0.2f;

	public float CampHoldRadius = 22f;

	public bool CampCageEnabled = true;

	public bool CampWagonEnabled = true;

	public bool CampShackles = true;

	public bool CampBoundAnkles = true;

	public bool CampCuffNatives = true;

	public string CampCageModel = "p_prisoncage01x";

	public string CampCageFallback = "p_prisoncage02x";

	public string CampWagonModel = "wagonprison01x";

	public string CampPoleSitDict = "amb_camp@world_camp_kieran_tied_up_tree@sit_ground@male_a@base";

	public string CampPoleSitAnim = "base";

	public string CampCageSitDict = "mech_hogtie@human@jail_dropoff";

	public string CampCageSitAnim = "jail_loop_male";

	public string CampCageSitDictAlt = "mech_loco@generic@handcuffed";

	public string CampCageSitAnimAlt = "sit";

	public string CampWagonIdleDict = "script_re@prison_wagon";

	public string CampWagonIdleAnim = "idle_one_prisoner";

	public string CampShackleWristL = "p_cs_shacklewrist02x";

	public string CampShackleWristR = "p_cs_shacklewrist01x";

	public string CampShackleAnkleL = "s_shacklel01x";

	public string CampShackleAnkleR = "s_shackler01x";

	public string CampShackleWristBoneL = "MH_L_Wrist";

	public string CampShackleWristBoneR = "MH_R_Wrist";

	public string CampShackleAnkleBoneL = "SKEL_L_Foot";

	public string CampShackleAnkleBoneR = "SKEL_R_Foot";

	public float CampShackleWristLX;

	public float CampShackleWristLY;

	public float CampShackleWristLZ;

	public float CampShackleWristLRotX;

	public float CampShackleWristLRotY;

	public float CampShackleWristLRotZ;

	public float CampShackleWristRX;

	public float CampShackleWristRY;

	public float CampShackleWristRZ;

	public float CampShackleWristRRotX;

	public float CampShackleWristRRotY;

	public float CampShackleWristRRotZ;

	public float CampShackleAnkleLX;

	public float CampShackleAnkleLY;

	public float CampShackleAnkleLZ;

	public float CampShackleAnkleLRotX;

	public float CampShackleAnkleLRotY;

	public float CampShackleAnkleLRotZ;

	public float CampShackleAnkleRX;

	public float CampShackleAnkleRY;

	public float CampShackleAnkleRZ;

	public float CampShackleAnkleRRotX;

	public float CampShackleAnkleRRotY;

	public float CampShackleAnkleRRotZ;

	public string CampShackleSitDict = "script_re@lone_prisoner@base";

	public string CampShackleSitAnim = "idle";

	public string CampShackleSitDictAlt = "mech_loco@generic@handcuffed";

	public string CampShackleSitAnimAlt = "sit";

	public string CampShackleWalkDict = "mech_loco_m@generic@special@unarmed@chain_gang_legs@walk";

	public string CampShackleWalkAnim = "move";

	public string CampShackleLocoType = "chain_gang_legs";

	public float CampShackleFollowDist = 2f;

	public bool GangEnabled = true;

	public bool RecruitNemesisOnly = true;

	public bool HonorGate = true;

	public bool OwnInterrogate;

	public bool UpkeepEnabled = true;

	public int RidingCap = 8;

	public int HonorGlobal = 11170;

	public int HonorLowAt = -34;

	public int HonorHighAt = 34;

	public int OverCapPenalty = 20;

	public int RenownKill = 2;

	public int RenownNamedKill = 15;

	public int RenownCamp = 25;

	public int RenownTreasury = 30;

	public int RenownTakeover = 40;

	public int RenownLost = 15;

	public int RenownCollect = 4;

	public int RenownHostage = 3;

	public int RenownExecute = 2;

	public int RenownRecruit = 5;

	public int RenownFallPct = 10;

	public int UpkeepBaseDollars = 1;

	public int XpPerKill = 10;

	public int XpPerNamedKill = 30;

	public int XpPerDayRiding = 5;

	public int XpPerLevel = 50;

	public bool FavoursEnabled = true;

	public float FavourAskRadius = 4f;

	public float FavourSpawnRadius = 160f;

	public float FavourDespawnRadius = 320f;

	public float FavourFarMin = 140f;

	public float FavourFarMax = 320f;

	public float FavourNearMin = 35f;

	public float FavourNearMax = 90f;

	public int FavourChancePct = 25;

	public int FavourMaxPerDay = 2;

	public int FavourMinGapMin = 240;

	public int FavourDistrictCooldownHours = 24;

	public int FavourExpireHours = 48;

	public int FavourHoldMs = 500;

	public bool FavourNemesisOnly = true;

	public bool FavourBlips = true;

	public Keys FavourTestKey = Keys.F4;

	public bool FavourTestCtrl = true;

	public bool FavourTestShift;

	public int RespectCharity = 5;

	public int RespectJustice = 10;

	public int RespectJusticeAliveBonus = 4;

	public int RespectScare = 8;

	public int RespectHorse = 10;

	public int RespectVolunteer;

	public int RespectDecline = 1;

	public int RespectExpire = 5;

	public int RespectBotched = 6;

	public int RespectKillLocal = 8;

	public int RespectHurtLocal = 2;

	public int RespectRobLocal = 5;

	public int RespectHoldupLocal = 2;

	public int RespectThreat = 3;

	public int RespectMsgCooldownSec = 20;

	public int RenownFavour = 2;

	public float FavourGroundGain = 1f;

	public float RespectCreepPerDay = 0.01f;

	public float RespectStationedBonus = 0.5f;

	public int RespectDealDiv = 4;

	public int RespectThreatDiv = 8;

	public int RespectRateDiv = 20;

	public int RespectRecruitDiv = 10;

	public int RespectVolunteerAt = 25;

	public int VolunteerChancePct = 30;

	public int VolunteerMaxPerDay = 1;

	public int CharityMin = 6;

	public int CharityMax = 20;

	public bool DistrictBlips = true;

	public bool DistrictBlipsAll;

	public float DistrictBlipRadius = 300f;

	public bool PostsEnabled = true;

	public bool PostAutoTalkOnTie;

	public float PostSpawnRadius = 250f;

	public float PostDespawnRadius = 350f;

	public float PostPerShare = 0.15f;

	public float PostCollectorGain = 1f;

	public bool PushScenesEnabled = true;

	public bool PostForce;

	public string PostForceGang = "";

	public int PushSceneDays = 3;

	public int PushCutPct = 50;

	public int PushCutDays = 7;

	public int PushLookSec = 60;

	public float PushRaidRadius = 160f;

	public Keys PushTestKey = Keys.F5;

	public bool PushTestCtrl = true;

	public bool PushTestShift;

	public int PostMaxPerTown = 5;

	public int PostMinShare = 3;

	public int PostRespawnHours = 12;

	public int PostTroublePct = 8;

	public int PostHelpPct = 4;

	public Dictionary<string, string> FactionModels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, string> FactionNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public string PersonActControl = "INPUT_CONTEXT_X";

	public string FixerWordFallbackControl = "INPUT_CONTEXT_X";

	public int PromptReleaseMs = 150;

	public int PersonStickyMs = 600;

	public bool PanelBeatsSoftTarget = true;

	public int TextPinGeneration = 1500;

	public float FollowRunAtM = 12f;

	public float FollowWalkSpeed = 2f;

	public float FollowRunSpeed = 3f;

	public float FollowStopM = 3f;

	public int FollowRecheckMs = 2000;

	public int FollowStuckChecks = 2;

	public float FollowStuckSpeed = 0.4f;

	public float FollowCatchUpM = 70f;

	public float FollowCatchUpToM = 30f;

	public float FollowBlockEventsBeyondM = 15f;

	public bool NemesisNameClaim = true;

	public int NameClaimMs = 2000;

	public int RecruitWhyTop = 3;

	public string AlwaysKeepWeapons = "WEAPON_LASSO_REINFORCED,WEAPON_MELEE_KNIFE";

	public string AlwaysKeepFallbacks = "WEAPON_LASSO_REINFORCED>WEAPON_LASSO,WEAPON_MELEE_KNIFE>WEAPON_MELEE_KNIFE_JAWBONE";

	public int KeepCheckMs = 10000;

	public int KeepMaxTries = 6;

	public bool HideForNemesisUi = true;

	public int NemesisUiGraceMs = 800;

	public float HeadcountM = 180f;

	public bool WhistleCallsMen = true;

	public bool WhistleCallsPosted;

	public float WhistleHearM = 250f;

	public int WhistleGapMs = 1500;

	public bool OnSightEnabled = true;

	public int OnSightRaidDays = 3;

	public int OnSightNamedDays = 7;

	public float OnSightRange = 28f;

	public bool TurnEnabled = true;

	public int TurnWeekMinutes = 10080;

	public int TurnBaseChance = 35;

	public int TurnLieutenantChance = 5;

	public int TurnPayBonusCap = 25;

	public int TurnInterrogateBonus = 15;

	public int TurnSpareBonus = 10;

	public int TurnStartLoyalty = 25;

	public float TreatSelfHarmScale = 0.25f;

	public int TreatMemberLoyalty = 8;

	public int TreatRespect = 3;

	public bool TreatBleedLoyalty = true;

	public bool ProtectTieAll = true;

	public bool PreBulletHold = true;

	public bool CrewSideArrest = true;

	public bool AutoTieAll = true;

	public int AutoTieQuietMs = 6000;

	public bool TransportAlwaysShow = true;

	public bool KeepTestRidersInMission = true;

	public bool RoeEnabled = true;

	public bool RoeReasons = true;

	public bool RoeNamesEnabled = true;

	public bool PoleShiftEnabled = true;

	public float PoleShiftRight = 0.7f;

	public bool CrewDownedCareEnabled = true;

	public bool DownedCheckEnabled = true;

	public bool PostFightGateEnabled = true;

	public bool ParleyEnabled = true;

	public float ParleyRange = 5f;

	public int ParleyHoldMs = 500;

	public int TributeBaseDollars = 8;

	public float TributeShareCoef = 0.6f;

	public float TributeGrudgeCoef = 0.25f;

	public float TributeRenownDiscount = 0.04f;

	public int TributeRespect = 4;

	public int TributeOnSightCutDays = 2;

	public int TruceBaseChance = 40;

	public int TruceCowardBonus = 20;

	public int TruceBravePenalty = 15;

	public float TruceLoyaltyCoef = 0.35f;

	public float TruceGrudgeCoef = 0.4f;

	public float TruceRenownCoef = 8f;

	public int TruceRespect = 5;

	public int TruceHostileBase = 25;

	public float TruceHostileGrudgeCoef = 0.3f;

	public int ParleyJobLoyaltyMax = 40;

	public int ParleyGangPayDollars = 2;

	public int ParleyJobPayDollars = 4;

	public float ParleyOutbidRatio = 1f;

	public int ParleyJobPayCents = 400;

	public int WarRespectHit = 2;

	public bool SeedOwners = true;

	public bool ParleyWar;

	public Dictionary<string, string> Seed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "heartlands", "laramie:42,odriscoll:12,army:6" },
		{ "cumberland", "odriscoll:30,laramie:15,army:15" },
		{ "big_valley", "laramie:30,odriscoll:18,skinners:10,army:6" },
		{ "great_plains", "laramie:32,delobo:10,army:10" },
		{ "tall_trees", "skinners:45,army:5" },
		{ "grizzlies_west", "skinners:30,army:6" },
		{ "grizzlies_east", "odriscoll:22,skinners:20,army:8" },
		{ "grizzlies", "skinners:25,army:8" },
		{ "roanoke", "murfree:50,lemoyneraiders:8,army:8" },
		{ "scarlett_meadows", "lemoyneraiders:50,klan:12,army:6" },
		{ "bluewater_marsh", "lemoyneraiders:38,nightfolk:18,klan:8,army:6" },
		{ "bayou_nwa", "bronte:55,lemoyneraiders:18,nightfolk:10,army:6" },
		{ "bluegill_marsh", "nightfolk:40,lemoyneraiders:14,army:4" },
		{ "hennigans_stead", "laramie:45,delobo:12,army:4" },
		{ "cholla_springs", "delobo:45,laramie:12,army:8" },
		{ "gaptooth_ridge", "delobo:50,army:6" },
		{ "rio_bravo", "delobo:48,army:4" }
	};

	public bool SeedReapplyV2 = true;

	public bool SeedGuard = true;

	public int SeedSettleMs = 20000;

	public string MemberBlipStyle = "BLIP_STYLE_FRIENDLY";

	public string MemberBlipModifier = "BLIP_MODIFIER_DEBUG_GREEN";

	public bool PostedBlips = true;

	public float PostedSpawnM = 180f;

	public float PostedDespawnM = 260f;

	public float PostedGuardRadius = 10f;

	public float CallSpawnMin = 35f;

	public float CallSpawnMax = 55f;

	public int CallComingTimeoutMs = 20000;

	public bool RecruitAnyCaptive = true;

	public bool RecruitHogtied = true;

	public int RecruitStrangerMod = -10;

	public int RecruitTiedMod = 5;

	public int RecruitHeldUpMod;

	public int RecruitHostageMod = 5;

	public bool FixerEnabled = true;

	public int FixerPerDay = 2;

	public int FixerHatedAt = -60;

	public float FixerTownRadius = 160f;

	public float FixerRange = 4f;

	public string FixerKinds = "justice,beater,horse,landlord,rent,doctor,feed";

	public string FixerWorkControl = "INPUT_INTERACT_OPTION1";

	public string FixerWordControl = "INPUT_INTERACT_OPTION2";

	public string FixerBartenderModels = "U_M_O_VALBARTENDER_01,U_M_M_VALBARTENDER_01,U_M_M_RHDBARTENDER_01,U_M_M_SDBARTENDER_01,U_M_M_BLWBARTENDER_01,U_M_M_STRBARTENDER_01,U_M_M_TUMBARTENDER_01,U_M_M_ARMBARTENDER_01,U_M_M_VANBARTENDER_01,U_M_M_NBXBARTENDER_01,U_M_M_SDTRAPPER_01";

	public bool LeadBlips = true;

	public float LeadAreaRadius = 120f;

	public float TrackArriveM = 60f;

	public string TrackColor = "COLOR_YELLOW";

	public bool AftermathBlips = true;

	public int AftermathBlipMax = 5;

	public float AftermathBlipRange = 2500f;

	public float AftermathHandOffM = 140f;

	public float AftermathBlipRadius = 50f;

	public string ParleyTalkControl = "INPUT_INTERACT_OPTION1";

	public RecruitScore.Weights Rec = new RecruitScore.Weights();

	public int RecruitFreshWaitMs = 3000;

	public bool AuditUnstickOnlyReleased = true;

	public bool AuditShopDoorHold;

	public bool ShopHub = true;

	public bool PersonHideOnDowned = true;

	public float ShopHubRadius = 3.5f;

	public bool NumpadKeys;

	public bool NumpadLabels;

	public string NumMain = "NUMPAD5";

	public string NumSecond = "NUMPAD6";

	public string NumThird = "NUMPAD4";

	public string NumFourth = "NUMPAD7";

	public string NumMore = "NUMPAD8";

	public string NumExtra = "NUMPAD9";

	public int NumpadReset;

	public bool TellNemesisDeaths = true;

	public bool StarterKit;

	public int StarterKitCents = 5000;

	public bool GoCampEnabled = true;

	public bool GoCampCarry = true;

	public bool GoCampUseHorse = true;

	public float GoCampRangeM = 40f;

	public float GoCampArriveM = 15f;

	public float GoCampPaperM = 200f;

	public float GoCampDropM = 5f;

	public int GoCampReachMs = 25000;

	public int GoCampPickupMs = 8000;

	public int GoCampTripMs = 900000;

	public int GoonSquadMin = 2;

	public int GoonSquadMax = 3;

	public bool GoonSquad = true;

	public bool CampCashBus = true;

	public bool Guardian = true;

	public int GuardianEveryMs = 3000;

	public float GuardianRadius = 40f;

	public int GuardianRepeatSec = 60;

	public bool HeadsUp = true;

	public bool HeadsUpScan = true;

	public int HeadsUpCooldownMs = 180000;

	public int HeadsUpGapMs = 6000;

	public int HeadsUpShowMs = 7000;

	public int HeadsUpScanMs = 1000;

	public float HeadsUpRange = 200f;

	public float HeadsUpHateRange = 120f;

	public float HeadsUpMinSpeed = 1.5f;

	public float HeadsUpNearM = 600f;

	public string HeadsUpStyle = "toast";

	public string HeadsUpIconDict = "inventory_items";

	public string HeadsUpIcon = "document_bounty_poster";

	public float PostRoamM = 70f;

	public float PostLeashMult = 1.4f;

	public float PostWanderMinLen = 6f;

	public float PostWanderPauseSec = 10f;

	public float PostTownM = 250f;

	public int PostRetaskMs = 6000;

	public int PostWanderRenewMs = 90000;

	public Keys PanelTabKey = Keys.Q;

	public float ClockScale = 0.5f;

	public int ClockBaseMsPerGameMinute = 2000;

	public bool ClockInMissions;

	public float PanelX = 0.015f;

	public float PanelY = 0.16f;

	public float PanelMaxW = 0.46f;

	public float PanelMinW = 0.3f;

	public float PanelPadX = 0.01f;

	public float PanelPadY = 0.008f;

	public float PanelCharW = 0.0175f;

	public float PanelLineH = 0.085f;

	public int PanelMaxLines = 24;

	public int PanelRosterMax = 10;

	public int PanelTurfMax = 9;

	public int PanelLeadsMax = 8;

	public int PanelReportsMax = 6;

	public int PanelAftermathMax = 5;

	public Keys MenuKey = Keys.F2;

	public bool StreetLevelOnly = true;

	public float StreetNodeMaxM = 45f;

	public float StreetMaxAboveM = 3f;

	public float RoofTolM = 1f;

	public int RoofCheckMs = 3000;

	public bool RivalPostBlips = true;

	public bool RivalNoIndoors = true;

	public string RivalBlipStyle = "BLIP_STYLE_ENEMY";

	public float RivalBlipScale = 0.6f;

	public int RivalAuditMs = 30000;

	public int RivalSpotPct = 75;

	public string RivalLongGun = "WEAPON_REPEATER_CARBINE";

	public int RivalLongGunAmmo = 24;

	public bool AllowStrangerRecruit = true;

	public string RideAskControl = "INPUT_CONTEXT_X";

	public float RideAskRange = 4f;

	public int RideAskPerTier = 5;

	public int RideAskMoneyMax = 10;

	public int RideAskStrangerMalus = 10;

	public float RideAskPerDollar = 0.1f;

	public bool RecoverEnabled = true;

	public float RecoverBaseHours = 6f;

	public float RecoverHoursPerSeverity = 18f;

	public float RecoverMinHours = 2f;

	public float RecoverMaxHours = 72f;

	public float RecoverBloodWeight = 1.5f;

	public float RecoverWoundWeight = 0.25f;

	public float RecoverHealthWeight = 1f;

	public float RecoverBloodBelow = 97f;

	public float RecoverHealthBelow = 0.85f;

	public int RecoverDoctorCostCents = 1500;

	public int RecoverMedsCostCents = 500;

	public float RecoverDoctorMult = 0.4f;

	public float RecoverMedsMult = 0.65f;

	public int RecoverOffscreenFatalPct = 25;

	public float RecoverOffscreenSevMin = 0.2f;

	public float RecoverOffscreenSevMax = 1.2f;

	public int PostTroubleBeatPct = 30;

	public int PostTroubleArmedPct = 15;

	public int PostTroubleBeatMs = 9000;

	public int PostTroubleThreatMs = 12000;

	public int PostRelToPlayer = 3;

	public float FightLogRadius = 40f;

	public float HitRideMps = 6f;

	public float HitArriveSlack = 1.6f;

	public int HitPhaseLogMs = 10000;

	public int HitStuckMs = 15000;

	public float RivalArmEconMin = 0.15f;

	public int RivalArmAmmoMin = 6;

	public int RivalArmAmmoMax = 30;

	public float TruceHostileCowardMult = 0.3f;

	public float TruceHostileNormalMult = 0.8f;

	public float TruceHostileBraveMult = 1.4f;

	public float RivalRoamM = 35f;

	public float PostKickMoveM = 0.6f;

	public int PostKickIdleMs = 20000;

	public int PostKickScenarioMs = 60000;

	public string RideTapControl = "INPUT_AIM_IN_AIR";

	public float RivalArmCostPts = 0.5f;

	public bool ParityEnabled = true;

	public bool ParityCanLose = true;

	public float RehireDays = 1.5f;

	public float RehireBrokeEcon = 0.25f;

	public float RehireBrokeMult = 2f;

	public float RehireCostPts = 2f;

	public float GangSpendDecayPerDay = 0.15f;

	public int TurfShiftPerDay = 1;

	public int TurfShiftMax = 2;

	public int TurfShiftBigDiff = 3;

	public bool HealGoodwillEnabled = true;

	public int HealPtsTreated = 1;

	public int HealPtsStabilized = 3;

	public int HealPtsSaved = 5;

	public int HealPtsRevived = 5;

	public float HealRespectPerPt = 1f;

	public float HealRespectCapPerDay = 6f;

	public float HealTalkHours = 24f;

	public int HealLoyalty = 2;

	public int HealLoyaltyCapPerDay = 6;

	public int HealOwesKeep = 30;

	public int HealGratefulW = 40;

	public int HealTurnsW = 25;

	public int HealJoinsW = 15;

	public int HealProudW = 20;

	public int HealGangGoodwill = 1;

	public int GoodwillMin = -5;

	public int GoodwillMax = 5;

	public float GoodwillHitDelayPerPt = 0.1f;

	public float RatTipHours = 18f;

	public int RatMax = 3;

	public int RatCaughtPct = 6;

	public int RatCaughtPerTipPct = 2;

	public float FavourHandRadius = 6f;

	public float FavourSheriffRadius = 12f;

	public float FavourLocalsRadius = 15f;

	public int FavourBountyMin = 15;

	public int FavourBountyMax = 60;

	public int FavourSheriffRespect = 3;

	public int FavourLocalsRespect = 6;

	public int FavourLocalsRenown = 2;

	public int FavourKillAfterLoss = 3;

	public string CampCageScenario = "WORLD_HUMAN_SIT_GROUND";

	public int CampCageScenarioTries = 4;

	public bool SplitCallEverybody = true;

	public bool HoldHereRow;

	public bool RowNineStay = true;

	public bool KeepDistrictRow;

	public bool KeepF2DistrictView;

	public bool ArmMenu;

	public bool RespectSurrender = true;

	// 0.7.439 E-01: F3 send-home row never acts on the Red alert target (Red alert only calls men in). false = 0.7.438
	public bool RedAlertNoSendHome = true;

	// 0.7.441 E-10: the Lawman / Pay off the law panel only shows when you lock on or aim at the lawman (right mouse), not when a passing or watching deputy is just the game's soft target. false = 0.7.440
	public bool LawPanelNeedsLockOn = true;

	// 0.7.442 E-12: a captive following you in irons is pulled out of any fight at once. false = 0.7.441
	public bool ShackledNeverFight = true;

	public bool DeathReaction = true;

	public float DeathReactM = 20f;

	public float DeathReactCampM = 60f;

	public int DeathReactMournMs = 8000;

	public bool TapHoldAll = true;

	public int TapHoldMs = 600;

	public bool F3EscortRow = true;

	public float F3EscortRangeM = 40f;

	public bool F3TieAll = true;

	public float F3TieAllRangeM = 40f;

	public bool SmartLawEnabled = true;

	public bool LawPaidOffLooksAway = true;

	public bool LawSuppressMinorCrime;

	public int LawTickMs = 500;

	public int LawShootoutMinShooters = 2;

	public int LawShootoutQuietMs = 60000;

	public int LawResponseDelayMs = 20000;

	public int LawTownCap = 4;

	public int LawCombatMovement = 1;

	public float LawScanRadius = 200f;

	public float LawShootoutRadius = 150f;

	public float LawCapRadius = 150f;

	public float LawCullMinDist = 80f;

	public float LawPaidOffDays = 7f;

	public double LawHeatCivilian = 2.0;

	public double LawHeatLawman = 4.0;

	public double LawHeatThreshold = 3.0;

	public double LawHeatDecayPerMin = 0.5;

	public double LawPaidOffHeatMult = 0.5;

	public bool CrewHostagesStandingBind = true;

	public bool CrewHostagesTieImmediately = true;

	public bool F3TieAllEveryMan = true;

	public bool HealCaptiveBleed = true;

	public bool BagGunsVanillaPickups = true;

	public bool GraveEnabled;

	public bool HoldFireNearby = true;

	public bool MissionFavoursEnabled = true;

	public bool FavourTargetFreeGun;

	public int MissionFavourPct = 65;

	public int MissionWRescue = 25;

	public int MissionWDebt = 30;

	public int MissionWWagon = 20;

	public int MissionWBringIn = 25;

	public int MissionGuardsMin = 2;

	public int MissionGuardsMax = 5;

	public int MissionDebtGuardsMin;

	public int MissionDebtGuardsMax = 2;

	public float MissionGuardEconWeight = 0.6f;

	public int MissionNightPct = 40;

	public int MissionDayFrom = 7;

	public int MissionDayTo = 20;

	public int MissionNightFrom = 20;

	public int MissionNightTo = 6;

	public int MissionCompNoneW = 30;

	public int MissionCompReinfW = 25;

	public int MissionCompRunnerW = 25;

	public int MissionCompBoltsW = 20;

	public int MissionDebtMin = 20;

	public int MissionDebtMax = 80;

	public int MissionDebtCutPct = 25;

	public int MissionDebtRunPct = 30;

	public int MissionThreatMs = 3000;

	public float MissionSpotRadius = 30f;

	public float MissionNightSpotMult = 0.55f;

	public float MissionStealthSpotMult = 0.6f;

	public float MissionHearRadius = 90f;

	public float MissionAbsentSayM = 60f;

	public float MissionGuardMinM = 3f;

	public float MissionGuardSpreadM = 12f;

	public float MissionFledM = 120f;

	public float MissionFreeRadius = 4f;

	public float MissionThreatRadius = 10f;

	public float MissionTargetEscapeM = 250f;

	public int MissionGuardAccuracy = 25;

	public int MissionNightRestPct = 50;

	public int MissionTickMs = 250;

	public string MissionDayScenario = "WORLD_HUMAN_GUARD_LANTERN";

	public string MissionNightScenario = "WORLD_HUMAN_SIT_GROUND";

	public int MissionExecutePct = 75;

	public int MissionExecuteDelayMs = 2500;

	public float MissionExecuteRangeM = 12f;

	public int MissionReinfDelayMs = 25000;

	public int MissionReinfMin = 2;

	public int MissionReinfMax = 4;

	public float MissionReinfDistM = 120f;

	public float MissionRunnerEscapeM = 150f;

	public string MissionWagonModels = "SUPPLYWAGON,WAGON02X,WAGON04X,WAGON05X,CART01";

	public float MissionWagonSpeed = 5f;

	public float MissionWagonFleeSpeed = 12f;

	public float MissionWagonStealM = 150f;

	public int MissionWagonDriveStyle = 786603;

	public int MissionRescueRespect = 10;

	public int MissionQuietBonus = 3;

	public int MissionRescueFailLoss = 8;

	public int MissionDebtRespect = 5;

	public int MissionDebtKillLoss = 4;

	public int MissionWagonRespect = 6;

	public int MissionWagonWreckRespect = 5;

	public int MissionWagonLootCash = 40;

	public int MissionBringRespect = 4;

	public int MissionBringKillLoss = 6;

	public int MissionAbandonLoss = 4;

	public float MissionWagonEconHit = 3f;

	public int MissionExpireHours = 72;

	public bool SrStaleEnabled = true;

	public bool LawTieEnabled = true;

	public bool TieMedicEnabled = true;

	public bool RemotePostEnabled = true;

	public int RemotePostMaxPlaces = 12;

	public int RemotePostResetMs = 20000;

	public int RemotePostMinMinutes = 20;

	public float PostTravelKmPerHour = 12f;

	public float RemotePostJitterM = 25f;

	public float RemotePostJumpPerKmPct = 0.5f;

	public int RemotePostJumpBasePct = 3;

	public int RemotePostJumpHostilePct = 8;

	public int RemotePostJumpOnSightPct = 12;

	public int RemotePostJumpMaxPct = 40;

	public int RemotePostJumpKillPct = 25;

	public int RemotePostJumpTakenPct = 30;

	public bool PostFightCaptivesAlways = true;

	public bool LootSparesMedics = true;

	public bool CampRaidsEnabled = true;

	public bool CampRaidWhenAlone;

	public int CampRaidCheckHours = 12;

	public int CampRaidCooldownHours = 72;

	public int CampRaidBasePct = 5;

	public int CampRaidEconPct = 15;

	public int CampRaidOnSightPct = 15;

	public int CampRaidMin = 3;

	public int CampRaidMax = 8;

	public float CampRaidPowerRef = 8f;

	public float CampRaidScale = 1f;

	public float CampRaidPowerPull = 0.3f;

	public float CampRaidDefWeight = 1.3f;

	public float CampRaidCampBonus = 1f;

	public int CampRaidWinKillPct = 50;

	public int CampRaidLossKillPct = 20;

	public int CampRaidDefLossPct = 35;

	public float CampRaidLossMult = 1.6f;

	public float CampRaidRaiderCostPts = 1f;

	public int CampRaidWinLoyalty = 4;

	public int CampRaidLossLoyalty = 3;

	public int CampRaidStealPct = 40;

	// 0.7.440 E-09: a camp raid your boys lose also takes this % of the purse (Mike: lose the purse to raids, not to dying). 0 = 0.7.439
	public int CampRaidPurseStealPct = 25;

	public int CampRaidGunStealPct = 50;

	public int CampRaidCapturePct = 30;

	public float CampRaidLiveRadius = 150f;

	public float CampRaidSpawnMin = 90f;

	public float CampRaidSpawnMax = 130f;

	public float CampRaidFledM = 220f;

	public float CampRaidAbandonM = 400f;

	public int CampRaidAccuracy = 25;

	public int CampRaidMaxMs = 600000;

	public bool ChronicleTab07384 = true;

	public bool ChronicleFeed07384 = true;

	public int ChronicleShow07384 = 40;

	public bool ExteriorOnly = true;

	public bool StandingEnabled = true;

	public bool GiveMoneyEnabled = true;

	public int GiveMoneyCents = 500;

	public int GiveRespect = 1;

	public int GiveRespectPoor = 3;

	public int GiveMoneyMaxPerDay = 3;

	public string PoorModels = "";

	public int RespectGangOff = 1;

	public int RespectGangOffMaxPerDay = 3;

	public int RespectFairProtection = 1;

	public double FearHoldup = 4.0;

	public double FearHurt = 5.0;

	public double FearRob = 6.0;

	public double FearKill = 12.0;

	public double FearThreat = 6.0;

	public double FearFadePerDay = 3.0;

	public double FearThreatPerPt = 0.25;

	public double StoreDiscountFromRespect = 20.0;

	public double StoreDiscountPerRespect = 0.2;

	public double StoreDiscountMaxPct = 15.0;

	public double LawRespectPerPt = 0.005;

	public double LawRespectMinMult = 0.6;

	public int TipRespectAt = 40;

	public double TipDefBonus = 2.0;

	public int WhisperPct = 15;

	public double RatFearAt = 50.0;

	public double RatRespectMax;

	public int RatOutPct = 20;

	public double RatOutHeat = 3.0;

	public int RatRaidPct = 10;

	public double RatRaidBoostHours = 24.0;

	public bool PostedRoofFix = true;

	public bool DeathPenaltyTrustMissionFlag;

	public int F3TargetKeepMs = 8000;

	public int F3TargetFollowSec = 120;

	public int F3TargetWatchSec = 120;

	public int F3TargetAttackMen = 2;

	public int F3TargetLeaveMs = 120000;

	public float F3TargetFollowGapM = 10f;

	public float F3TargetWatchRingM = 14f;

	public float F3TargetLoseM = 150f;

	public bool PostRefillVanished = true;

	public bool CaptiveNameSync = true;

	public bool CaptivesKeepEnabled = true;

	public bool CaptiveDealsEnabled = true;

	public bool SheriffDealEnabled = true;

	public bool RivalDealEnabled = true;

	public int CaptiveFoodCents = 50;

	public int CaptiveStarveDays = 4;

	public float CaptiveEscapeAwayM = 80f;

	public double EscBasePct = 2.0;

	public double EscPerDayHeld = 0.8;

	public double EscDaysCap = 10.0;

	public double EscHungryPct = 6.0;

	public double EscNervePct = 6.0;

	public double EscPerGuard = 1.5;

	public double EscHoldCage = -2.0;

	public double EscHoldPole;

	public double EscHoldWagon = 1.0;

	public double EscHoldLoose = 6.0;

	public double EscShackledBonus = 3.0;

	public double EscMinPct;

	public double EscMaxPct = 40.0;

	public double EscapeStandingDown = 3.0;

	public double RansomPerTrait = 10.0;

	public double RansomFamilyMult = 0.6;

	public double RansomEconMult = 0.5;

	public double RansomHours = 1.0;

	public double RansomStandingUp = 4.0;

	public double SheriffBase = 25.0;

	public double SheriffPerRank = 35.0;

	public double SheriffHours = 8.0;

	public double SheriffStandingDown = 8.0;

	public int SheriffRespect = 3;

	public int SheriffLoyaltyLoss = 2;

	public double RivalBase = 30.0;

	public double RivalPerRank = 40.0;

	public double RivalEconMult = 0.5;

	public double RivalHours = 10.0;

	public double RivalStandingUp = 6.0;

	public double RivalStandingDown = 12.0;

	public int RivalDealChoices = 2;

	public double DealBetrayBasePct = 8.0;

	public double DealBetrayPerStanding = 0.2;

	public double DealBetrayMaxPct = 40.0;

	public double DealBetrayStanding = 6.0;

	public double StandingOnSightAt = -40.0;

	public bool SeedFillV3 = true;

	public int SeedFillMinShare = 8;

	public bool Wave2Enabled = true;

	public int Wave2Pct = 40;

	public int W2WEscort = 25;

	public int W2WHideout = 25;

	public int W2WMessage = 25;

	public int W2WRat = 25;

	public int W2PayPerMan = 4;

	public int EscortPay = 25;

	public int EscortRespect = 7;

	public int EscortAmbushPct = 55;

	public int EscortAmbushMin = 2;

	public int EscortAmbushMax = 4;

	public int EscortAmbushTargetEscorteePct = 40;

	public int EscortRefollowMs = 6000;

	public int EscortStuckMs = 8000;

	public float EscortArriveM = 8f;

	public float EscortStuckM = 35f;

	public float EscortFollowSpeed = 2.2f;

	public float EscortAmbushFrom = 0.3f;

	public float EscortAmbushTo = 0.7f;

	public float EscortAmbushAheadM = 45f;

	public int HideoutPay = 30;

	public int HideoutRespect = 8;

	public int HideoutExtraMen = 2;

	public bool HideoutLivedIn = true;

	public bool MessageLivedIn = true;

	public bool EscortRoadblock = true;

	public bool RescueRobbery = true;

	public bool RatMeet = true;

	public float RatContactLeaveM = 15f;

	public int RescueRobberyPct = 50;

	public float EscortRoadblockSpawnM = 160f;

	public float EscortRoadblockSpringM = 35f;

	public int HideoutPropMax = 12;

	public float HideoutSpreadM = 14f;

	public double HideoutEconHit = 8.0;

	public double HideoutStandingDown = 6.0;

	public int MsgPay = 25;

	public int MsgRespect = 6;

	public int MsgKillRespect = 2;

	public int MsgFriendsMax = 2;

	public double MsgKillPayMult = 0.4;

	public float MsgShockAt = 30f;

	public float MsgBloodBelow = 70f;

	public int RatSuspects = 3;

	public int RatPay = 30;

	public int RatRespect = 8;

	public int RatKillRespectCut = 3;

	public int RatWrongLoss = 6;

	public int RatMaxWrong = 2;

	public int RatClueChancePct = 70;

	public int RatInterrogateTruthPct = 75;

	public double RatStandingDown = 4.0;

	public float RatSpreadMinM = 4f;

	public float RatSpreadMaxM = 16f;

	public float RatPromptM = 2.6f;

	public string RatScenario = "WORLD_HUMAN_SMOKE";

	public bool IntimEnabled = true;

	public int IntimScanMs = 300;

	public float IntimPromptM = 2.6f;

	public float KneelLeaveM = 25f;

	public float ExecWitnessM = 35f;

	public string KneelDict = "mini_hostage";

	public string KneelAnim = "gped_host_knl_idl";

	public double ExecFear = 10.0;

	public double ExecFearPerWitness = 0.15;

	public double LetGoFear = 2.0;

	public int ExecWitnessCap = 10;

	public int ExecRespectLoss = 3;

	public double ExecStandingDown = 15.0;

	public double ExecRetaliateBasePct = 40.0;

	public double DisplayFear = 8.0;

	public double DisplayExecutedMult = 1.5;

	public double DisplayStandingDown = 8.0;

	public double DisplayRetaliateBasePct = 30.0;

	public int DisplayMinShare = 10;

	public double ReactTemperBonusPct = 15.0;

	public double ReactQuirkBonusPct = 10.0;

	public double ReactFearDeterPerPt = 0.3;

	public double ReactMinPct = 5.0;

	public double ReactMaxPct = 85.0;

	public double ReactRaidBoostHours = 24.0;

	public int ReactBackoffShare = 2;

	public double FamilyCooldownHours = 48.0;

	public double FamilyQuietHours = 72.0;

	public double FamilyFear = 4.0;

	public double FamilyStandingDown = 5.0;

	public bool OpiumEnabled = true;

	public float OpiumBuyX = 2327.49f;

	public float OpiumBuyY = -1502.42f;

	public float OpiumBuyZ = 46.16f;

	public float OpiumBuyRadius = 8f;

	public int OpiumBuyUnits = 5;

	public int OpiumBuyCents = 400;

	public int OpiumMaxRaw = 30;

	public int OpiumPerManPerDay = 3;

	public int OpiumSellCents = 300;

	public int OpiumMinShare = 20;

	public int OpiumRivalNoticeUnits = 4;

	public int OpiumRivalPushPct = 30;

	public int OpiumBustRespect = 2;

	public double OpiumCutHours = 6.0;

	public double OpiumCutYield = 2.0;

	public double OpiumBustBasePct = 4.0;

	public double OpiumBustPerUnit = 2.0;

	public double OpiumBustMaxPct = 60.0;

	public double OpiumPaidLawMult = 0.4;

	public double OpiumPaidLawDays = 7.0;

	public double OpiumRespectHidePerPt = 0.1;

	public double OpiumBustHeat = 3.0;

	public double OpiumFearPricePerPt = 0.005;

	public double OpiumRespectPerUnit = 0.34;

	public double OpiumRivalStandingPerUnit = 0.5;

	public bool BizEnabled = true;

	public bool HouseEnabled = true;

	public double BizBase = 120.0;

	public double BizPerOtherShare = 4.0;

	public double BizRespectDiscountPerPt = 0.004;

	public double BizMinPriceMult = 0.6;

	public double BizPayEveryDays = 7.0;

	public double BizRespectIncomePerPt = 0.005;

	public int BizWeeklyCents = 4000;

	public int BizShareGain = 2;

	public int BizWeeklyShare = 1;

	public int BizLosePct = 35;

	public double HouseBase = 150.0;

	public double HousePerOtherShare = 2.0;

	public float HouseUseM = 6f;

	public string HouseBlipStyle = "BLIP_STYLE_CAMP";

	public bool FuneralsEnabled = true;

	public int FuneralTickMs = 2000;

	public int FuneralDigMs = 12000;

	public int FuneralGatherMs = 6000;

	public int FuneralStandMs = 15000;

	public int FuneralMournersMax = 8;

	public int FuneralListMax = 6;

	public int FuneralGravesKept = 24;

	public float FuneralPromptM = 2.2f;

	public float FuneralGatherM = 60f;

	public float FuneralStandM = 2.6f;

	public float FuneralAttendSlackM = 3f;

	public float FuneralNearCampM = 60f;

	public string FuneralDigScenario = "WORLD_HUMAN_GRAVEDIG";

	public string FuneralMournScenario = "WORLD_HUMAN_GRAVE_MOURNING";

	public float LoyaltyPerFuneral = 4f;

	public float FuneralDaysServedK = 0.05f;

	public float FuneralDaysCap = 30f;

	public float FuneralAttendeeK = 0.1f;

	public float FuneralLateMult = 0.5f;

	public float FuneralGraceHours = 48f;

	public float SkipFuneralLoyaltyLoss = 5f;

	public float FuneralLikedMult = 2f;

	public int FuneralLikedLoyalty = 70;

	public float FuneralLikedDays = 14f;

	public int FuneralNerveHit = 3;

	public float FuneralNerveEveryHours = 12f;

	public float FuneralNerveAfterHours = 6f;

	public float FuneralGraveAngle = 200f;

	public float FuneralGraveDist = 16f;

	public float FuneralGraveStep = 1.6f;

	public int FuneralGravesPerRow = 8;

	public string GraveModels = "p_gravemarker01x,p_gravecross01x,p_gravemarker02x";

	public bool UpgEnabled = true;

	public int UpgMaxTier = 3;

	public int UpgTickMs = 250;

	public int UpgPropMax = 14;

	public int GravePropMax = 8;

	public int UpgFlatTries = 7;

	public int UpgCostTents = 60;

	public int UpgCostLookout = 50;

	public int UpgCostCell = 70;

	public int UpgCostCot = 60;

	public int UpgCostHitch = 30;

	public float CostPerTierMult = 1.75f;

	public int UpkeepPerTierCents = 25;

	public int UpkeepGraceDays = 3;

	public int RaidDamagePct = 35;

	public int RaidDamageWinPct = 5;

	public float RepairCostPct = 35f;

	public float RelocateKeepPct = 50f;

	public float UpgRelocateM = 40f;

	public int TentMaxMenPerTier = 2;

	public float LookoutWarnSecPerTier = 20f;

	public float LookoutPaperDefPerTier = 0.5f;

	public float CellEscapePerTier = 5f;

	public float CotHealPerTier = 0.25f;

	public float HitchCorePerTier = 2f;

	public int HitchTickMs = 5000;

	public int HitchCoreMax = 100;

	public float HitchRangeMult = 2f;

	public float UpgRingM = 11f;

	public float UpgRingStartDeg = 30f;

	public float UpgTierSpacingM = 2.8f;

	public float UpgFlatProbeM = 1.2f;

	public float UpgFlatMaxM = 0.6f;

	public float UpgMaxDzM = 3f;

	public float UpgFlatStepDeg = 12f;

	public float CampRootAboveGroundM = 0.95f;

	public float LookoutStandM = 1.5f;

	public string LookoutScenario = "WORLD_HUMAN_GUARD_SCOUT";

	public string TentModels = "p_ambtentscrub01b,p_ambtentgrass01b,p_tentarmy01x";

	public string LookoutModels = "p_lantern05x,p_cratestack01x";

	public string CellModels = "p_gangpost01x,p_stake01x";

	public string CotModels = "p_bedrollopen01x,p_bedroll01x";

	public string HitchModels = "p_hitchingpost01x,p_haybale01x";

	public bool MedicsEnabled = true;

	public bool MedicAuto = true;

	public int MedicRollMin;

	public int MedicRollMax = 100;

	public int MedicAutoMinSkill = 35;

	public int MedicTickMs = 1000;

	public int MedicRenavMs = 2500;

	public int MedicJobTimeoutMs = 90000;

	public int MedicPatientCooldownMs = 60000;

	public int MedicAskListMax = 3;

	public float MedicGrowPerJob = 3f;

	public float MedicMinSeverity = 0.15f;

	public float MedicAskSevShare = 0.5f;

	public float MedicChainSevShare = 0.5f;

	public float MedicAutoRangeM = 45f;

	public float MedicReachM = 1.6f;

	public float MedicStopShare = 0.6f;

	public float MedicWalkBlend = 1f;

	public float MedicCotRangeMult = 2f;

	public float MedicNoMedsSkillCap = 0.35f;

	public float MedicPaperCutPct = 50f;

	public float MedicNoMedsPaperMult = 0.4f;

	public float MedicPaperCooldownHours = 12f;

	public int MedsPerJob = 1;

	public int MedsBuyUnits = 5;

	public int MedsBuyCents = 500;

	public bool IntimViaHostage = true;

	public int BridgeLookupMs = 2000;

	public int FightCheckMs = 500;

	public int FightGraceMs = 8000;

	public float FightScanM = 60f;

	public int MedicMaxChain = 3;

	public int MedicFutileCooldownMs = 600000;

	public float MedicMinSevDrop = 0.02f;

	public bool CampHelloNote = true;

	public int Page2ListRefreshMs = 300;

	public string ShackleControl = "INPUT_CONTEXT_A";

	public bool QList = true;

	public bool ShackleInHostageG = true;

	public bool QListPersonNeedsAim = true;

	public int QListHoldMs = 600;

	public bool SkipHostageHeld = true;

	public float PostTroubleLocalM = 25f;

	public bool TurfCapEnabled = true;

	public int TurfMaxRivals = 2;

	public int TurfEntryFloor = 5;

	public float TurfChallengeMult = 0.5f;

	public int TurfChallengeEntryShare = 3;

	public int TurfCreepDays = 7;

	public int TurfCreepPoints = 2;

	public int TurfCreepEven = 10;

	public bool TurfSkirmishLive = true;

	public int TurfSkirmishMenPerSide = 2;

	public int TurfSkirmishMaxPeds = 6;

	public int TurfSkirmishSkipIfOursOver = 20;

	public float TurfSkirmishMinM = 60f;

	public float TurfSkirmishMaxM = 140f;

	public float TurfSkirmishGapM = 15f;

	public float TurfSkirmishLeaveM = 260f;

	public int TurfSkirmishSwing = 1;

	public int TurfSkirmishLifeMs = 180000;

	public int TurfSkirmishAmmo = 24;

	public int TurfSharesWidth = 50;

	public bool DoctorMedsEnabled = true;

	public int DoctorCheckMs = 500;

	public int CampMedsMax = 30;

	public int RecoverMedsUnits = 1;

	public int MedicDoctorCooldownMs = 300000;

	public int CampRaidSkipGameMin = 20;

	public int CampRaidWakeGraceMs = 20000;

	public int CampRaidMinWarnMs = 20000;

	public int CampRaidMaxDeferMs = 300000;

	public int CampRaidHoldStepMs = 1000;

	public bool CampRaidSleepPaper;

	public bool CampRaidWarnShowSize = true;

	public bool CampRaidUnstick = true;

	public bool CampUnstickOnHit = true;

	public int CampRaidUnstickHardMs = 3000;

	public int CampRaidUnstickLogMs = 3000;

	public int CampRaidEmptyClearMs = 15000;

	public float CampRaidLeaveSlackM = 50f;

	public float CampRaidEdgeMinM = 40f;

	public float CampRaidEdgeMaxM = 70f;

	public float CampRaidEdgeSpreadDeg = 100f;

	public float CampRaidTownAvoidM = 90f;

	public int CampRaidEdgeTries = 12;

	public bool CampRaidCalmPosts = true;

	public bool CampRaidCeasefireEnds = true;

	public int CampRaidCalmAfterMs = 180000;

	public int CampRaidCalmActDelayMs = 20000;

	public int CampRaidCalmLogMs = 5000;

	public int CampRaidPostRaidRel = 1;

	public int CampRaidPostRaidRelAfter = 3;

	public float CampRaidCalmM = 250f;

	public bool FavourClaimName = true;

	public string FavourClaimNote = "favour target";

	public float FavourRespawnAwayM = 80f;

	public int FavourMaxRespawns = 3;

	public float PostCollectorRunOffM = 30f;

	public bool PostCollectorNeedsYou = true;

	public bool IntimStrangerTemper = true;

	public bool ReleaseEnabled = true;

	public bool DebtMergeHandlers = true;

	public bool HealSelfHarmNoDebt = true;

	public double HealDebtScore = 2.0;

	public double ReleaseBaseLetGo = 1.0;

	public double ReleaseBaseReleased = 1.0;

	public double ReleaseBaseKneel = 1.2;

	public double ReleaseBaseCell = 1.5;

	public double ReleaseBaseLapsedDistance = 0.2;

	public double ReleaseBaseLapsedUncovered = 0.1;

	public double ReleaseHurtWeight = 1.0;

	public double ReleaseSelfHarmMult = 1.5;

	public double ReleaseDownSeverity = 0.6;

	public double ReleaseRepeatMult = 0.5;

	public string ReleaseTraitMults = "loyal=1.2,coward=1.3,greedy=0.9,drifter=1.0,cold=0.8,proud=0.8,hothead=0.8";

	public Dictionary<string, double> ReleaseTraitMult = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public int ReleaseFarmWindowSec = 60;

	public double ReleaseFarmMinSeverity = 0.1;

	public double ReleaseFarmMult;

	public double ReleaseMinScore = 0.15;

	public double ReleaseOutcomeMinScore = 0.8;

	public double ReleaseGangCapPerDay = 4.0;

	public double DebtScoreMax = 10.0;

	public double OwesFullScore = 3.0;

	public int ReleaseDedupeMs = 60000;

	public int ReleaseCellWindowMs = 600000;

	public int DebtKeep = 300;

	public int ReleaseGratefulW = 50;

	public int ReleaseTurnsW = 15;

	public int ReleaseJoinsW = 10;

	public int ReleaseResentW;

	public int ReleaseResentTemperW = 25;

	public int ReleaseJoinsCowardW = 20;

	public int ReleaseTurnsGreedyW = 20;

	public int ReleaseGratefulLoyalW = 20;

	public int ReleaseJoinsDrifterW = 10;

	public double ReleaseTurnsPerFear = 0.1;

	public bool ReleaseOthersCanResent;

	public bool ReleaseLoyalNeverRats = true;

	public double ReleaseTownRespectPerPt = 1.0;

	public double ReleaseTownMinGain = 0.5;

	public int ReleaseTownWitnessCap = 3;

	public double ReleaseWordDelayHours = 24.0;

	public double ReleaseWordMult = 0.5;

	public double ReleaseGangGoodwillPerPt = 2.0;

	public double ReleaseGangStandingPerPt = 2.0;

	public double ReleaseResentMult = 1.0;

	public double ReleaseMinStandingStep = 0.5;

	public double ReleaseSafeDays = 3.0;

	public double ReleaseTakeBackHours = 24.0;

	public int ReleaseTakeBackGoodwill = 4;

	public double ReleaseTakeBackStanding = 6.0;

	public float ReleaseSpareFleeM = 80f;

	public float ReleaseHurtScanM = 30f;

	public int ReleaseHurtScanMs = 1000;

	public int ReleaseHurtKeep = 200;

	public int ReleaseSpareTickMs = 1000;

	public int ReleaseSlowTickMs = 5000;

	public bool ReleaseNemesisMercy = true;

	public bool ReleaseNemAllowLeave = true;

	public double ReleaseNemJoyPerPt = 15.0;

	public double ReleaseNemJoyMax = 60.0;

	public bool ReleaseWarnEnabled = true;

	public bool ReleasePaybackEnabled = true;

	public double ReleaseWarnMinScore = 1.0;

	public double ReleaseWarnLeadHours = 48.0;

	public double ReleasePayoffCooldownDays = 3.0;

	public double ReleasePaybackMinScore = 1.5;

	public double ReleasePaybackDays = 2.0;

	public double ReleasePaybackEconMult = 1.0;

	public int ReleasePaybackPct = 35;

	public int ReleasePaybackBaseCents = 1500;

	public bool RaidPostJoin = true;

	public bool RaidPostJoinStandDown = true;

	public float RaidPostJoinM = 60f;

	public int RaidPostJoinMax = 4;

	public bool WordEnabled = true;

	public bool WordDeferExecReaction = true;

	public float WordSeeM = 45f;

	public float WordNightSeeMult = 0.55f;

	public float WordHearM = 8f;

	public float WordTypeSeeMax = 1.2f;

	public float WordSeeMultGang = 1.2f;

	public float WordSeeMultLocal = 1f;

	public float WordSeeMultOther = 1f;

	public float WordSeeMultLaw = 1.1f;

	public double WordFacingDot = 0.15;

	public int WordScanMs = 400;

	public int WordTickMs = 500;

	public int WordMergeSec = 120;

	public int WordMaxWitnesses = 8;

	public int WordNotGangCacheMs = 10000;

	public int WordSaveMs = 5000;

	public float WordNearbyM = 80f;

	public float WordContactMinM = 5f;

	public float WordNoContactM = 600f;

	public float WordLiveNavMaxM = 400f;

	public float WordFleeM = 150f;

	public float WordFleeMoveBlend = 3f;

	public float WordWalkMoveBlend = 2f;

	public double WordWalkMps = 2.2;

	public double WordWalkTypeMultGang = 1.15;

	public double WordWalkTypeMultLocal = 1.0;

	public double WordWalkTypeMultOther = 1.0;

	public double WordWalkTypeMultLaw = 1.05;

	public double WordFleeSpeedMult = 1.25;

	public double WordNightWalkMult = 0.85;

	public double WordWildWalkMult = 0.8;

	public double WordTellSec = 20.0;

	public double WordTellTypeMultGang = 0.5;

	public double WordTellTypeMultLocal = 1.4;

	public double WordTellTypeMultOther = 1.1;

	public double WordTellTypeMultLaw = 0.8;

	public double WordFleeTellMult = 1.1;

	public double WordNightTellMult = 1.25;

	public double WordWildTellMult = 1.35;

	public double WordLoudPerSev = 0.6;

	public double WordTemperTellMultCoward = 0.85;

	public double WordTemperTellMultProud = 1.15;

	public double WordDelayMult = 5.5;

	public double WordDelayMinSec = 30.0;

	public double WordDelayMaxSec = 1800.0;

	public double WordTellBasePct = 35.0;

	public double WordTellTypeAddGang = 55.0;

	public double WordTellTypeAddLocal = 15.0;

	public double WordTellTypeAddOther = 25.0;

	public double WordTellTypeAddLaw = 40.0;

	public double WordTellTemperAddCoward = 10.0;

	public double WordTellTemperAddHothead = -10.0;

	public double WordTellFearDeterPerPt = 0.15;

	public double WordTellMinPct = 5.0;

	public double WordTellMaxPct = 98.0;

	public int WordGangFleePct = 60;

	public int WordLocalFleePct = 35;

	public float WordSilenceM = 25f;

	public int WordSilenceHoldMs = 3000;

	public double WordSevBeat = 0.25;

	public double WordSevGrab = 0.2;

	public double WordSevHold = 0.2;

	public double WordSevKidnap = 0.45;

	public double WordSevKill = 0.7;

	public double WordSevWitness = 0.05;

	public int WordSevWitnessCap = 6;

	public double WordPartyBase = 1.4;

	public double WordPartyPerNearby = 0.35;

	public double WordPartyPerSev = 0.8;

	public double WordPartyPerEcon = 0.4;

	public int WordPartyMin = 2;

	public int WordPartyMax = 4;

	public double WordPartyWalkMps = 2.4;

	public double WordPartyEtaSlack = 1.6;

	public int WordPartyEtaPadMs = 10000;

	public int WordPartySpawnTries = 6;

	public int WordSpawnTimeoutMs = 15000;

	public int WordRetaskMs = 4000;

	public int WordFreeTimeMs = 30000;

	public int WordAfterFreeMs = 15000;

	public float WordPartyLiveM = 250f;

	public float WordPartySpawnMinM = 70f;

	public float WordPartySpawnMaxM = 130f;

	public float WordPartyAwayFromYouM = 50f;

	public float WordPartySpreadM = 2f;

	public float WordPartyMoveBlend = 2f;

	public float WordInvestigateRadiusM = 35f;

	public float WordSpotM = 10f;

	public float WordFreeReachM = 2.5f;

	public float WordPartyLeaveM = 250f;

	public double WordSearchSec = 45.0;

	public double WordSearchPerSev = 0.5;

	public double WordSearchNightMult = 0.75;

	public double WordSearchMinSec = 20.0;

	public double WordSearchMaxSec = 180.0;

	public bool JumpInEnabled = true;

	public int JumpInMaxPerIncident = 3;

	public float JumpInM = 35f;

	public float JumpInOddsM = 40f;

	public double JumpInBasePct = 55.0;

	public double JumpInBraveAdd = 25.0;

	public double JumpInCowardAdd = -40.0;

	public double JumpInGrudgeAdd = 10.0;

	public double JumpInPerOdds = 8.0;

	public double JumpInKidnapAdd = 10.0;

	public double JumpInWoundPenalty = 70.0;

	public double JumpInFearDeterPerPt = 0.2;

	public double JumpInMinPct;

	public double JumpInMaxPct = 95.0;

	public int JumpInCowardRunPct = 70;

	public bool BodyDelayEnabled = true;

	public int BodyTickMs = 1000;

	public int BodyKeepMax = 3;

	public int BodyWitnessCap = 10;

	public float BodySeeM = 40f;

	public float BodyMovedM = 6f;

	public double BodyFindBaseSec = 120.0;

	public double BodyFindWalkMps = 1.2;

	public double BodyNightMult = 1.6;

	public double BodyPerWitness = 0.15;

	public double BodyFindMult = 1.0;

	public double BodySeenSec = 45.0;

	public double BodyFindMinSec = 30.0;

	public double BodyFindMaxSec = 2400.0;

	public double BodyNoContactM = 1200.0;

	public bool CampCaptivePersonPrompts = true;

	public bool CampCaptiveNoIntim = true;

	public bool CampLetOutKeepIrons = true;

	public bool CampLetOutFollows = true;

	public bool CampCageLonePrisoner = true;

	public float CampCaptivePromptM = 3.5f;

	public float CampCaptiveLockSlackM = 1.5f;

	public float CampLoosePromptM = 2.8f;

	public float CampLetOutFrontM = 1.2f;

	public float CampCageInsetM = 0.3f;

	public float CampCageMinClearM = 0.45f;

	public int CampLetOutFadeMs = 1500;

	public int CampLetOutDelayMs = 700;

	public int CampLetOutBusyMs = 600;

	public int CampCutLooseHandsUpMs = 4000;

	public int CampIronsCheckMs = 2000;

	public int CampIronsRefitMax = 3;

	public bool CampShackleWristAutoCenter = true;

	public bool CampShackleAnkleAutoCenter = true;

	public bool CampShackleWristAutoOrient = true;

	public bool CampShackleAnkleAutoOrient;

	public float CampShackleOrientDeg = 90f;

	public bool CampManOrders = true;

	public bool ShopSkipOurMen = true;

	public bool ShopSkipAtCamp = true;

	public bool HomeMenCountInTown;

	public int EtaMinutesBelow = 60;

	public int RemotePostConfirmMs = 1500;

	public bool DoctorTreatEnabled = true;

	public bool DoctorTreatAlwaysShow = true;

	public float DoctorTreatMinSeverity = 0.05f;

	public double DoctorTreatBaseCents = 300.0;

	public double DoctorTreatSevCents = 1200.0;

	public double DoctorTreatOrganCents = 500.0;

	public int DoctorTreatFadeMs = 1500;

	public int FavourNameRefreshMs = 1000;

	public bool NemStandoffNeedsRestraint = true;

	public bool NemStandoffPauseInInterro = true;

	public int NemStandoffGraceMs = 4000;

	public int NemTownWaitOutsideMin = 5;

	public int NemTownWaitOutsideMax = 90;

	public int NemTownWaitAwayBase = 15;

	public int NemTownWaitAwayMax = 40;

	public double NemTownWaitAwayPerKm = 4.0;

	public double NemTownWaitAwayUnknownKm = 2.0;

	public bool CampDiscoveryEnabled = true;

	public bool CampFindReport = true;

	public bool CampFindMigrateHolderKnown;

	public double CampFindMoveResetM = 400.0;

	public double CampScoutBasePct = 10.0;

	public double CampScoutEconPct = 15.0;

	public double CampScoutOnSightPct = 15.0;

	public double CampScoutHolderPct = 20.0;

	public double CampScoutRatPct = 15.0;

	public double CampFindReleasedPct = 35.0;

	public double CampFindGratefulMult = 0.4;

	public double CampFindResentMult = 1.6;

	public double CampFindReleaseNearM = 60.0;

	public double CampFindEscapedPct = 70.0;

	public double CampFindDealCrossPct = 100.0;

	public double CampFindHeldManPerDayPct = 15.0;

	public double CampFindRatPct = 40.0;

	public double CampFindFollowPct = 25.0;

	public double CampFindFollowCombatPct = 35.0;

	public double CampFindFollowRadiusM = 60.0;

	public double CampFindFollowSeenM = 80.0;

	public int CampFindFollowCheckMs = 1000;

	public int CampFindFollowWindowMs = 60000;

	public bool HomeMenPayOnlyPosted = true;

	public bool DoctorHintEnabled = true;

	public int DoctorHintDelayMs = 3500;

	public int DoctorHintCooldownMs = 120000;

	public int DoctorHintSubscribeRetryMs = 5000;

	public double DoctorHintMaxShowM = 5000.0;

	public bool DebtPreferPostRecord = true;

	public bool DebtMatchByName = true;

	public bool HurtPersistEnabled = true;

	public bool HurtFromWoundsSource = true;

	public bool PostNameClaim = true;

	public int HurtPersistMs = 10000;

	public int HurtWoundsSubscribeTries = 12;

	public int PostHeldRetryMs = 3000;

	public double HealHurtMemoryHours = 72.0;

	public double HealTurnsPerFear = 0.1;

	public double PostNameClaimM = 150.0;

	public string HealTraitWeights = "coward:J20 T10 P-15 | greedy:T25 | loyal:G20 T-15 J-10 | proud:P30 | hothead:P30 | cold:P10 T5 | drifter:J15";

	public int PostLiveTownCap = 4;

	public int PostIdlePct = 40;

	public int PostIdleMs = 30000;

	public string PostIdleScenarios = "WORLD_HUMAN_SMOKE, WORLD_HUMAN_GUARD_LAZY, WORLD_HUMAN_GUARD_SCOUT";

	public int PromptHideGraceMs = 150;

	public bool PersonYieldToHostage = true;

	public bool NemTelegraphYieldDowned = true;

	public bool NemAntagYieldDowned = true;

	public bool HostageOwnsGuard = true;

	public bool CampIdleRestore = true;

	public bool CampIdleAfterSleep = true;

	public int CampIdleCheckMs = 2500;

	public int CampIdleRetries = 1;

	public int CampIdleAfterSleepMs = 3000;

	public double CampIdleMovingMps = 0.5;

	public string CampIdleHealerDict = "amb_work@world_human_crouch_inspect@male_a@idle_a";

	public string CampIdleHealerClip = "idle_a";

	public bool WordKillEvent = true;

	public bool WordKillReroll = true;

	public bool WordKillInstant = true;

	public float WordKillHearM = 30f;

	public float WordKillNoLosM = 12f;

	public bool RadialEnabled = true;

	public bool RadialBlockFire = true;

	public Keys RadialKey = Keys.F3;

	public float RadialRadiusX = 0.19f;

	public float RadialAspect = 1.7777778f;

	public float RadialBoxW = 0.125f;

	public float RadialBoxH = 0.055f;

	public float RadialHubW = 0.175f;

	public float RadialHubH = 0.125f;

	public float RadialCharW = 0.0135f;

	public float RadialMouseGain = 1f;

	public float RadialDeadZone = 0.35f;

	public int RadialIdleMs = 30000;

	public int RadialSubChars = 34;

	public float RadialGoToMaxM = 60f;

	public float RadialLootRadiusM = 35f;

	public int RadialGoToTimeoutMs = 30000;

	public int RadialLootMaxBodies = 8;

	public int RadialLootKneelMs = 3500;

	public int RadialLootMinCents = 10;

	public int RadialLootMaxCents = 150;

	public int RadialLootEmptyPct = 20;

	public bool HogtieNeutral = true;

	public bool PosseSpareDowned = true;

	public int PosseGuardMs = 200;

	public int PosseGuardScanMs = 500;

	public int PosseSpareCooldownMs = 1200;

	public float PosseGuardRadiusM = 70f;

	public bool PanelArrows = true;

	public bool PanelPosseOnF3 = true;

	public bool LedgerRobberies = true;

	public bool CrewMatchYourGuns = true;

	public int PanelRumorsMax = 8;

	public int LedgerDaysKept = 14;

	public int LedgerRobSettleMs = 15000;

	public int CrewMatchCheckMs = 15000;

	public bool StageMissionsFromMods = true;

	public int StagedMissionHours = 6;

	public bool CaptiveMenu = true;

	public int CaptiveMenuIdleMs = 60000;

	public float CaptiveMenuMaxM = 5f;

	public float CaptiveMenuMouseGain = 1f;

	public float CaptiveMenuMouseStep = 0.35f;

	public float CaptiveMenuW = 0.46f;

	public float CaptiveMenuRowH = 0.036f;

	public float CaptiveMenuTop = 0.22f;

	public bool CampCageInstant = true;

	public float CampCageResnapM = 0.6f;

	public bool PostUniqueGuard = true;

	public int PostUniqueRetryMin = 60;

	public bool KneelExecEnabled = true;

	public double KneelExecStandingDown = 20.0;

	public double KneelExecPerWitness = 0.5;

	public double KneelExecMax = 30.0;

	public int KneelExecGraceMs = 2500;

	public float KneelExecScanM = 30f;

	public float EnemyAccuracyScale = 0.5f;

	public bool EnemyCapCombatAbility = true;

	public bool EnemyScalePostedRivals = true;

	public bool RadialUseCommandMode = true;

	public bool CommandMode = true;

	public bool CommandModeAutoClose = true;

	public bool CommandModeVoiceLines = true;

	public bool CommandModeShowMarker = true;

	public string RadialMode = "command";

	public int ShootConfirmWindowMs = 3000;

	public int CommandModeIdleMs = 60000;

	public int CommandFlankMs = 12000;

	public int CommandShootMaxMs = 90000;

	public float CommandShootMaxM = 80f;

	public float CommandShootRangeM = 65f;

	public float CommandShootCloseM = 40f;

	public float CommandFollowBackM = 80f;

	public float CommandLegendX = 0.02f;

	public float CommandLegendW = 0.17f;

	public float CommandLegendBottom = 0.93f;

	public bool DailyCapsEnabled = true;

	public int RansomDailyCap = 2;

	public int SellDailyCap = 2;

	public bool AffinityDecayEnabled = true;

	public double AffinityDecayPerDay = 0.3;

	public double LawDecayPerDay = 0.3;

	public double AffinityQuietVol = 5.0;

	public double AffinityBusyVol = 25.0;

	public int AffinityDecayMaxDays = 7;

	public bool LawAffinityEnabled = true;

	public double LawTrustedAt = 40.0;

	public double LawCleanAt = 10.0;

	public double LawHotAt = -20.0;

	public double LawMarkedAt = -60.0;

	public double LawSheriffSaleUp = 5.0;

	public double LawPayoffUp = 2.0;

	public double LawHurtCivilian = 2.0;

	public double LawHurtLawman = 6.0;

	public bool HeadsUpSkipCaptives = true;

	public bool HeadsUpSkipPosted = true;

	public bool SetbackEventsEnabled = true;

	public bool PositiveEventsEnabled = true;

	public int SetbackDailyPct = 30;

	public int PositiveDailyPct = 35;

	public int SetbackGapDays = 2;

	public int PositiveGapDays = 1;

	public int EventLogKept = 20;

	public bool GvgEnabled = true;

	public bool GvgCrewEngage = true;

	public float GvgRangeM = 35f;

	public float GvgScanRadius = 160f;

	public int GvgScanMs = 1500;

	public int GvgMaxPairs = 4;

	public int GvgHoldMs = 30000;

	public double GvgCrewMaxStanding = 10.0;

	public string GvgAllies = "";

	public bool WorkQuestsEnabled = true;

	public bool RelLogEnabled = true;

	public string WorkTypeWeights = "Legal:3,Illegal:2,Boring:2,Funny:1,Delivery:3,Assassination:1";

	public string WorkForceTemplate = "";

	public double WorkPayMult = 1.0;

	public double RelJobUp = 6.0;

	public double RelFailDown = 8.0;

	public int WorkExpireHoursPerTier = 8;

	public int WorkExpireHoursPerKm = 2;

	public int DilemmaWindowMs = 30000;

	public int RelLogLines = 8;

	public float WorkArriveM = 10f;

	public float WorkWatchRadius = 30f;

	public bool NoBulletTrailsByContent = true;

	public bool NoBulletTrails = true;

	public int NoBulletTrailsDelayMs = 8000;

	public int NoBulletTrailsRetries = 3;

	public int NoBulletTrailsRetryMs = 45000;

	public int NoBulletTrailsScanMB = 16384;

	public bool CrewArrestEnabled = true;

	public bool CrewArrestBlockFlee = true;

	public bool CrewArrestBlip = true;

	public bool CrewArrestHoldFirePrefers = true;

	public float CrewArrestRangeM = 28f;

	public float CrewArrestMinDistM = 2.5f;

	public float CrewArrestChallengeM = 14f;

	public float CrewArrestHoldMinM = 5f;

	public float CrewArrestHoldMaxM = 10f;

	public float CrewArrestPlayerLeaveM = 60f;

	public float CrewArrestHandoffAimM = 30f;

	public float CrewArrestHandoffNearM = 2.5f;

	public int CrewArrestRecentHitMs = 15000;

	public int CrewArrestTimeoutSec = 90;

	public int CrewArrestMaxSimultaneous = 2;

	public int CrewArrestSurrenderBasePct = 72;

	public int CrewArrestChaseMs = 25000;

	public int CrewArrestMaxChallenges = 2;

	public int CrewArrestScanMs = 500;

	public int CrewArrestHaltMs = 900;

	public int CrewArrestHandsUpMs = 4000;

	public int CrewArrestHandoffHandsUpMs = 6000;

	public int CrewArrestCooldownMs = 60000;

	public int CrewArrestCrewHitHp = 5;

	public bool RankPayEnabled = true;

	public double RankPayCaptainMult = 1.5;

	public double RankPayLieutenantMult = 2.0;

	public double RankPayBossMult = 2.5;

	public bool SelfHealEnabled = true;

	public bool SelfHealToast = true;

	public int SelfHealCalmMs = 8000;

	public int SelfHealMs = 6000;

	public int SelfHealCooldownMs = 90000;

	public int SelfHealPerDay = 2;

	public int SelfHealMaxAtOnce = 1;

	public int SelfHealHitHp = 5;

	public int SelfHealScanMs = 1000;

	public int SelfHealSeriousShock = 2;

	public float SelfHealHpBelow = 0.6f;

	public float SelfHealBloodBelow = 95f;

	public float SelfHealSeriousBloodBelow = 75f;

	public float SelfHealHpTo = 0.75f;

	public bool SelfHealNeedMeds = true;

	public int SelfHealPocketStart = 2;

	public int SelfHealCampUnits = 1;

	public string SelfHealDict = "amb_work@world_human_crouch_inspect@male_a@idle_a";

	public string SelfHealAnim = "idle_a";

	public string SelfHealDictFallback = "mech_inventory@item@stimulants@inject@quick";

	public string SelfHealAnimFallback = "quick_stimulant_inject_rhand";

	public bool RescueTiedEnabled = true;

	public string RescueTiedDict = "script_re@lone_prisoner@base";

	public string RescueTiedAnim = "idle";

	public string RescueTiedDictFallback = "mech_loco@generic@handcuffed";

	public string RescueTiedAnimFallback = "sit";

	public int RescueTiedFlags = 1;

	public int RescueTiedCheckMs = 1500;

	public int RescueTiedFallbackAfter = 8;

	public bool CrewNamesEnabled = true;

	public float CrewNamesRangeM = 25f;

	public float CrewNamesHeadZ = 1.05f;

	public int CrewNamesMax = 8;

	public int CrewNamesScanMs = 250;

	public bool ZeroPayWhy = true;

	public bool ZeroPayNoShopsMsg = true;

	public bool BandageRefillEnabled = true;

	public bool BandageRefillReport = true;

	public int BandageRefillCheckMs = 10000;

	public int BandageRefillKeepCamp;

	public bool SendAwayEnabled = true;

	public int SendAwayConfirmMs = 6000;

	public int SendAwayGrudgeThreshold = 60;

	public double SendAwayGrudgeBase = 35.0;

	public double SendAwayLikeCoef = 0.6;

	public double SendAwayPerDay = 1.0;

	public double SendAwayDayCap = 20.0;

	public bool PosseHorsesEnabled = true;

	public string PosseHorseModels = "A_C_Horse_KentuckySaddle_Black,A_C_Horse_KentuckySaddle_Grey,A_C_Horse_Morgan_Bay,A_C_Horse_Morgan_BayRoan,A_C_Horse_Morgan_FlaxenChestnut,A_C_Horse_TennesseeWalker_Chestnut,A_C_Horse_TennesseeWalker_BlackRabicano,A_C_Horse_KentuckySaddle_ChestnutPinto";

	public float PosseHorseTownRadiusM = 110f;

	public float PosseHorseOutOfTownM = 15f;

	public float PosseHorseSpawnMinM = 15f;

	public float PosseHorseSpawnMaxM = 25f;

	public bool TownAlertEnabled = true;

	public bool TownAlertLawmen = true;

	public double TownAlertDecayPerDay = 8.0;

	public double TownAlertPayoffExtra = 12.0;

	public double TownAlertCrimeMult = 1.0;

	public double TownAlertWitnessCoef = 0.15;

	public double TownAlertWitnessCap = 8.0;

	public double TownAlertReportMinMult = 0.4;

	public double TownAlertLawStart = 40.0;

	public double TownAlertLawTwo = 80.0;

	public int TownAlertLawCap = 2;

	public bool EconEnabled = true;

	public double EconDriftPerDay = 2.0;

	public double EconLongGunAt = 35.0;

	public double EconWellArmedAt = 70.0;

	public int EconWellAmmo = 40;

	public bool RankAwareEnabled = true;

	public bool RescueNewsEnabled = true;

	public int RescueNewsDelayMin = 480;

	public bool CrewEscortEnabled = true;

	public float EscortRangeM = 20f;

	public float EscortWalkM = 80f;

	public float EscortFlipM = 25f;

	public int EscortMinMinutes = 5;

	public int EscortFlipMs = 12000;

	public bool VestEnabled;

	public int VestCents = 4000;

	public float VestTorsoMult = 0.45f;

	public float VestCrewRangeM = 12f;

	public bool CrewCprEnabled = true;

	public float CrewCprRangeM = 12f;

	public int CrewCprMs = 8000;

	public int CrewCprCalmMs = 8000;

	public int CrewCprCooldownMs = 15000;

	public bool ParleyMenuEnabled = true;

	public bool ParleyOfferJob;

	public float ParleyCrewNearM = 15f;

	public float ParleyRivalsNearM = 25f;

	public float ParleyOutnumberRatio = 1.5f;

	public bool ParleyTradeEnabled = true;

	public bool ParleyTradeShowLieChance;

	public TradeCfg Trade = new TradeCfg();

	public bool ParleyRecruitEnabled = true;

	public bool ParleyRecruitMoodRoll = true;

	public bool ParleyRecruitShowRoll = true;

	public int ParleyRecruitMoodRange = 15;

	public int ParleyRecruitStandingCost = 10;

	public int ParleyRecruitBossGrudge = 15;

	public bool ParleyChallengeEnabled = true;

	public float ParleyChallengeLeashM = 30f;

	public DuelCfg Duel = new DuelCfg();

	public bool WagonEnabled = true;

	public int WagonPlaces = 4;

	public WagonCfg Wagon = new WagonCfg();

	public bool CrewHoldOnAim = true;

	public float HoldAimDelay = 0.4f;

	public int HoldMaxSeconds = 60;

	public bool PostUpGallop = true;

	public bool PostUpOffscreenSkip = true;

	public int PostUpMaxSeconds = 90;

	public bool CampRunEnabled = true;

	public float CampRunM = 40f;

	public float CampRunBlend = 3f;

	public int NoPostDays = 3;

	public bool OutpostsEnabled = true;

	public int RivalTierOutpostMin = 25;

	public int RivalTierWildMin = 50;

	public int OutpostMenRanch = 2;

	public int OutpostMenRanchHigh = 3;

	public int OutpostMenHighShare = 40;

	public int OutpostMenRoadCamp = 2;

	public int OutpostMenRoadCampHigh = 3;

	public int OutpostRoadCampHighShare = 60;

	public int OutpostMenLookout = 1;

	public int OutpostMenLookoutHigh = 2;

	public int OutpostLookoutHighShare = 70;

	public int LookoutMaxPerDistrict = 4;

	public int OutpostDistrictCap = 12;

	public int OutpostLiveMax = 6;

	public float OutpostSpreadM = 14f;

	public float OutpostMaxDz = 25f;

	public float OutpostSafeM = 30f;

	public float OutpostGiveUpM = 60f;

	public bool CampMenuEnabled = true;

	public int CampMenuIdleMs = 90000;

	public float CampMenuFireM = 6f;

	public string CampMenuFireModels = "p_campfirecombined01x,p_campfire01x";

	public bool DayTickGuard = true;

	public bool OutfitMenuEnabled = true;

	public float OutfitMenuX = 0.62f;

	public float OutfitMenuY = 0.16f;

	public float OutfitMenuW = 0.36f;

	public bool LedgerSubmenu = true;

	public int LedgerWrap = 44;

	public bool DeathGunsEnabled = true;

	public bool DeathGunsInMissions;

	public bool DeathGunsTakeBows;

	public int DeathGunsDelayMs = 3000;

	public bool HandGunsEnabled = true;

	public float HandGunM = 4f;

	public int HandGunAmmo = 60;

	public int HandGunMax = 4;

	public bool ChestGunsEnabled = true;

	public int ChestGunMax = 12;

	public bool GroundLootEnabled = true;

	public float GroundLootM = 40f;

	public int GroundLootQuietMs = 8000;

	public int GroundLootAmmo = 30;

	public bool EconPricesEnabled = true;

	public double EconPriceLow = 0.8;

	public double EconPriceHigh = 1.25;

	public double EconIncomeLow = 0.7;

	public double EconIncomeHigh = 1.3;

	public bool SquadsEnabled = true;

	public bool SquadNameFromNemesis = true;

	public bool SquadAllowPosted = true;

	public bool SquadDebugLines = true;

	public int SquadMax = 4;

	public int SquadSize = 5;

	public int SquadNameMaxLen = 24;

	public int SquadAutoDisbandEmptyDays;

	public int SquadSweepWaitSec = 30;

	public string SquadCustomNames = "";

	public bool GunCheckEnabled = true;

	public int GunCheckShopSec = 60;

	public string GunCarryPoints = "0,1,2,3,9,10";

	public bool DeathGunsCarriedOnly = true;

	public bool DeathGunsRepairOnce;

	public string DeathGunsRepairList = "WEAPON_REPEATER_CARBINE,WEAPON_REPEATER_HENRY,WEAPON_RIFLE_SPRINGFIELD,WEAPON_RIFLE_BOLTACTION,WEAPON_SHOTGUN_REPEATING";

	public int DeathGunsRepairAmmo = 12;

	public bool OnePanelEnabled = true;

	public bool MenuTopLeft = true;

	public bool MenuNonBlocking = true;

	public bool MenuOneRow = true;

	public float OutfitMenuCompactW = 0.3f;

	public float CampMenuCompactW = 0.36f;

	public bool ArmNoDrawEnabled = true;

	public string ArmHintKey = "N";

	public float ArmHintM = 4f;

	public float ArmHintZ = 1.25f;

	public bool CaptivesFixEnabled = true;

	public bool CaptiveRaidEnabled = true;

	public int CaptiveRaidPct = 10;

	public int CaptiveRaidPerDayPct = 5;

	public int CaptiveRaidMaxPct = 40;

	public bool TurfReasonsEnabled = true;

	public int HitWonCalmDays = 5;

	public double TurfHoldCalmHours = 48.0;

	public int TributeCalmDays = 3;

	public bool ShopSelfDrawEnabled = true;

	public string ShopHintKey = "N";

	public float ShopHintY = 0.895f;

	public bool ShopQuietEnabled = true;

	public bool TurfPostScaleEnabled = true;

	public double TurfPostFirst = 0.5;

	public double TurfPostExtra = 0.25;

	public double TurfPostCap = 1.5;

	public bool MenuReadable = true;

	public float MenuWidth = 0.5f;

	public int MenuAlpha = 185;

	public int DistrictViewAlpha = 185;

	public float MenuMaxH = 0.9f;

	public bool CampMenuReadable = true;

	public int MenuBgShade = 10;

	public bool KillLog = true;

	public bool KillLogFights = true;

	public float KillLogM = 60f;

	public int KillFightGapMs = 20000;

	public bool RescueSiteGuard = true;

	public bool CaptiveGuard = true;

	public float RescueTownM = 250f;

	public float RescueMinFromYouM = 250f;

	public float RescueMinSpawnM = 30f;

	public bool MenuDistrictLayout = true;

	public bool CaptiveListFix = true;

	public bool CallSpawnV2 = true;

	public int CallSpawnTries = 6;

	public int CallSpawnPerTry = 4;

	public bool CutLooseClear = true;

	public bool NameKeep = true;

	public int NameKeepMs = 1000;

	public bool GuardNames = true;

	public bool TurfPostDirect = true;

	public bool TurfNoSafeReason = true;

	public bool MenuFirstLayout = true;

	public bool MenuFirstTabsLine = true;

	public int ShopBusyDebounceMs = 600;

	public int ShopBusyProofMs = 90000;

	public bool ShopBusyNeedsProof = true;

	public bool ShopKeyLatch = true;

	public int ShopKeyPendMs = 600;

	public bool ShopRadiusMatch = true;

	public bool ShopControlGiveUp = true;

	public int ShopControlGiveUpSamples = 300;

	public bool HandTakeOne = true;

	public bool HandLastWarn = true;

	public int HandLastConfirmMs = 5000;

	public bool ClerkNames = true;

	public bool ClerkStranger = true;

	public bool ItemWhyEnabled = true;

	public bool PromptFailText = true;

	public bool CrewRatsEnabled = true;

	public bool CrewRatTestTurnNow;

	public int CrewRatLoyaltyBelow = 40;

	public int CrewRatLowDays = 1;

	public int CrewRatTurnBasePct = 10;

	public int CrewRatTurnPerPointPct = 1;

	public int CrewRatGreedyPct = 5;

	public int CrewRatTurncoatPct = 10;

	public int CrewRatUnpaidPct = 5;

	public int CrewRatTurnCapPct = 40;

	public int CrewRatMinCrew = 3;

	public int CrewRatStraightAt = 60;

	public int CrewRatSkimPct = 15;

	public int CrewRatSkimMinDollars = 5;

	public int CrewRatSkimMaxDollars = 40;

	public double CrewRatGraceDays = 1.0;

	public double CrewRatRunDays = 8.0;

	public double CrewRatCooldownDays = 3.0;

	public double CrewRatCampFindPct = 40.0;

	public int CrewRatWordPct = 60;

	public int CrewRatWhisperLoyalty = 45;

	public int CrewRatWhisperPct = 35;

	public float CrewRatNearM = 10f;

	public int CrewRatQuestionPct = 15;

	public int CrewRatBeatPct = 45;

	public int CrewRatPerCluePct = 10;

	public int CrewRatFalseConfessPct = 15;

	public int CrewRatTellPct = 70;

	public int CrewRatQuestionLoyalty = 2;

	public int CrewRatBeatLoyalty = 12;

	public int CrewRatBeatCrewLoyalty = 1;

	public int CrewRatCaughtLoyalty = 6;

	public int CrewRatExileLoyalty = 3;

	public int CrewRatWrongLoyalty = 6;

	public int CrewRatWrongKillLoyalty = 10;

	public int CrewRatForgiveRatLoyalty = 15;

	public int CrewRatForgiveCrewLoss = 2;

	public int CrewRatForgiveStraightPct = 50;

	public int CrewRatExecMs = 20000;

	public bool MenuRichLayout = true;

	public bool MenuRichTabStrip = true;

	public float MenuRichW = 0.7f;

	public int ReportMarkSec = 600;

	public bool RescueWordAll = true;

	public int RescueWordRepeatMin = 120;

	public bool NemFoeEnabled = true;

	public bool NemFoeNamed = true;

	public bool NemFoeHostileFirst = true;

	public int NemFoeMemoryMin = 30;

	public float NemFoeScanM = 120f;

	public bool FuneralLatePenalty;

	public float PatrolNearM = 120f;

	public float PatrolFarM = 220f;

	public bool PatrolPreferBehind = true;

	public bool SquadHitEnabled = true;

	public int SquadHitTowns = 5;

	public int SquadHitCamps = 3;

	public SquadHitCfg SquadHit = new SquadHitCfg();

	public bool MultiHitEnabled = true;

	public int SquadHitMaxOut = 3;

	public bool CrewJobEnabled = true;

	public CrewJobCfg CrewJob = new CrewJobCfg();

	public bool MultiCrewEnabled = true;

	public int CrewJobMaxOut = 3;

	public bool LawPowerEnabled = true;

	public LawPowerCfg LawPower = new LawPowerCfg();

	public bool EconBooksEnabled = true;

	public bool EconTurfIncome = true;

	public EconBooksCfg EconBooks = new EconBooksCfg();

	public bool CampBusEnabled = true;

	public bool FavorsCrewEnabled = true;

	public int FavorsCrewRisk = 35;

	public int FavorsCrewPay = 30;

	public bool SquadHitLive = true;

	public int SquadHitLiveMinDef = 3;

	public int SquadHitLiveMaxDef = 6;

	public int SquadHitLiveMaxSec = 240;

	public float SquadHitLiveGapM = 35f;

	public float SquadHitLiveFleeM = 120f;

	public float SquadHitLiveAbandonM = 400f;

	public bool CrewJobLive = true;

	public int CrewJobLiveMaxSec = 240;

	public float CrewJobLiveGapM = 30f;

	public float CrewJobLiveAbandonM = 400f;

	public bool SquadHitJobs = true;

	public int SquadHitJobCount = 2;

	public bool ArrestGiveUp = true;

	public int ArrestMaxBolts = 2;

	public int ArrestLoseSightSeconds = 10;

	public int ArrestTimeout = 45;

	public bool SquadLeash = true;

	public float SquadLeashMeters = 100f;

	public bool ManGunsList = true;

	public bool LootSaysWhy = true;

	public bool DesertEnabled = true;

	public DesertCfg Desert = new DesertCfg();

	public bool BooksAllIncome = true;

	public bool PostIncomeEnabled = true;

	public PostIncomeCfg PostIncome = new PostIncomeCfg();

	public bool WagesFromPocketEnabled = true;

	public int WagesPocketKeepDollars = 5;

	public bool RivalBooksEnabled = true;

	public bool ParleyNemesisMen = true;

	public bool F3Picker = true;

	public bool MedicCaptives = true;

	public bool MissionIncomeEnabled = true;

	public int MissionPurseDollars = 6;

	public bool MedsCostEnabled = true;

	public int MedsPerDayDollars = 3;

	public bool SuppliesCostEnabled = true;

	public int SuppliesCentsPer = 35;

	public bool ArmsCostEnabled = true;

	public int ArmsCentsPer = 17;

	public bool PostUpkeepCostEnabled = true;

	public int PostUpkeepCentsPer = 100;

	public bool HireCostEnabled = true;

	public int HireDollars = 10;

	public int HireShortLoyalty = 5;

	public bool MoneyChronEnabled = true;

	public int MoneyChronLowDays = 2;

	public int MoneyChronShow = 8;

	public bool DayTickNewSteps = true;

	public bool TimeSkipCatchUp = true;

	public int TimeSkipMaxDays = 7;

	public bool CaptiveTransport = true;

	public float TransportRiderM = 60f;

	public bool PostPatrol = true;

	public int PatrolPct = 35;

	public int PatrolLegMs = 30000;

	public float PatrolM = 85f;

	public bool CrewFleeEnabled = true;

	public int CrewFleeRollMs = 6000;

	public int CrewFleeMs = 20000;

	public int CrewFleeLoyalty = 2;

	public int CrewFleeCooldownMs = 120000;

	public float CrewFleeScanM = 45f;

	public bool CrewSurrenderEnabled = true;

	public int CrewSurrenderMs = 10000;

	public float CrewSurrenderYouFarM = 40f;

	public float CrewSurrenderSaveM = 15f;

	public bool SpyEnabled = true;

	public int SpyDays = 3;

	public int SpyCaughtPct = 7;

	public int SpyKilledPct = 40;

	public bool ArmsStockEnabled = true;

	public int ArmsStockMax = 40;

	public int ArmsStockSellDollars = 4;

	public float ArmsStockBodyM = 2.5f;

	public bool CrewGunLoot = true;

	public bool UniqueCrewNames = true;

	public bool GuardsWontJoin = true;

	public bool HealTargeted = true;

	public bool BreakCampOnlyAtCamp = true;

	public bool MakeCampAnywhere = true;

	public bool CampFireAnyVanilla = true;

	public bool CampsTabIsMine = true;

	public bool HideoutVisible = true;

	public bool HideoutFire = true;

	public bool GangRecruitCheck = true;

	// 0.7.466 strategy tent (paid camp upgrade): kill switch, cost, and where the tent sits (m from the fire, degrees from the camp's facing; -35 = front-left, clear of tents/posts/cage/wagon).
	public bool StratTent = true;

	public int UpgCostStrat = 80;

	public float StratTentM = 7.5f;

	public float StratTentDeg = -35f;

	// 0.7.467 armory (paid camp upgrade): men at camp arm themselves from the Arms stockpile. Kill switch + cost + rack props.
	public bool Armory = true;

	public int UpgCostArmory = 70;

	public string ArmoryModels = "p_gunrack02x,p_riflerack01x,p_gunrack04x";

	// 0.7.468 infirmary (paid camp upgrade): a doctor's counter at camp (Wounds 0.9.9.103+). Kill switch, cost, placement (front-right of the fire).
	public bool Infirmary = true;

	public int UpgCostInfirmary = 90;

	public float InfirmaryM = 7.5f;

	public float InfirmaryDeg = 35f;

	// 0.7.469 barricades (paid camp upgrade): 2 per tier in a ring BarricadeM out; paper raids: +BarricadeDefPerTier defenders and -BarricadeLossCutPct% defender losses per tier.
	public bool Barricades = true;

	public int UpgCostBarricades = 60;

	public float BarricadeM = 13f;

	public float BarricadeDefPerTier = 1f;

	public float BarricadeLossCutPct = 15f;

	// 0.7.470 hidden stash (paid camp upgrade): hides 40/70/100% of chest + purse from raid theft.
	public bool Stash = true;

	public int UpgCostStash = 50;

	public string StashModels = "p_strongbox_muddy_01x,p_strongbox01x,p_lockbox_med";

	// 0.7.471 bunkhouse (paid camp upgrade): +BunkMenPerTier recruit cap per tier (2 tiers), tent + bunks at BunkDeg/BunkM from the fire.
	public bool Bunkhouse = true;

	public int UpgCostBunkhouse = 75;

	public int BunkMenPerTier = 3;

	public float BunkM = 9.5f;

	public float BunkDeg = 150f;

	// 0.7.472 cook wagon (paid camp upgrade): +CookLoyaltyPerDay loyalty a day to men at camp; cook fire at CookDeg/CookM.
	public bool CookWagon = true;

	public int UpgCostCook = 80;

	public int CookLoyaltyPerDay = 2;

	public float CookM = 9.5f;

	public float CookDeg = -150f;

	// 0.7.473 corral (paid camp upgrade): a man whose horse died gets a spare after CorralSpareDelaySec; CorralSparesPerTier spares a day per tier.
	public bool Corral = true;

	public int UpgCostCorral = 70;

	public int CorralSparesPerTier = 2;

	public int CorralSpareDelaySec = 45;

	public float CorralM = 14f;

	public float CorralDeg = -120f;

	// 0.7.474 Q12: camp menu prompt only near the camp fire and steps aside for guns / pick-ups / bodies in reach.
	public bool CampPromptYield = true;

	public float CampPromptNearM = 6f;

	public float CampPromptYieldM = 2.5f;

	// 0.7.475 Q10/11/14: F3 loot also sweeps loose guns within LootAreaGunsM and rolls Wounds medical loot per searched body.
	public bool LootArea = true;

	public float LootAreaGunsM = 25f;

	// 0.7.476 Q8/Q9: own map icons for your camp and hideouts (vanilla camps keep the tent).
	public bool OwnBlipLook = true;

	public string CampBlipSprite = "blip_gang_savings";

	public string HideoutBlipSprite = "blip_robbery_home";

	public float CampBlipScale = 1.1f;

	public float HideoutBlipScale = 0.7f;

	// 0.7.477 Q3: on-sight text says where it applies.
	public bool OnSightClearWording = true;

	// 0.7.478 Q2: Chronicle tab colours by kind, folds repeats, fixes the '?' arrow.
	public bool ChronicleColour07478 = true;

	// 0.7.479 Q5: F2 'What happened?' tab - plain-words recap of the last few minutes.
	public bool WhatHappened07479 = true;

	public int WhatHappenedMin07479 = 5;

	// 0.7.480: your riders and camp men are named by their gang name, never 'Stranger'.
	public bool OwnMenNamed = true;

	// 0.7.481 B: Loot the area also gathers loose ammo pick-ups to your feet (vanilla amounts, you pick them up).
	public bool LootAreaAmmo = true;

	// 0.7.482: men run out of ammo (NPCs only; your ammo untouched).
	public bool AmmoReal = true;

	public bool AmmoRealCrew = true;

	public int AmmoRealReloadsMin = 3;

	public int AmmoRealReloadsMax = 5;

	public float AmmoRealRangeM = 150f;

	// 0.7.483: your looting of a tracked body gives at most what he had left.
	public bool AmmoLootCap = true;

	// 0.7.484: a dry enemy picks by temper and pain: give up, grab a fallen gun, knife, or run.
	public bool AmmoDryChoices = true;

	// 0.7.485: dying (or a respawn the death check missed) clears our law heat, like vanilla clears wanted on death.
	public bool LawClearOnDeath = true;

	// 0.7.486: the open favour shows at the top of F2 > Leads (Favors 0.1.15+); Ctrl+F7 then points here.
	public bool FavorsInF2 = true;

	// 0.7.487: a man's favour offer also shows in F2 > Leads and survives stepping away for FavourKeepSec real seconds.
	public bool FavourOfferInF2 = true;

	public int FavourKeepSec = 180;

	// 0.7.488: rival camps you found keep a map marker; the F2 'Rival camps' tab is gone.
	public bool RivalCampsOnMap = true;

	// 0.7.489: F2 'World' tab - wars now and the newest world events from Nemesis.
	public bool WorldTabInF2 = true;

	// 0.7.490: crew tie lawmen only on your order; a downed gang man counts as given up.
	public bool CrewTieLawOnOrder = true;

	public bool CrewTieDownedGang = true;

	public bool TabStripFit07492 = true;

	public bool OwnMenNeverWitness07493 = true;

	public bool SurrenderShield07494 = true;

	public bool LawDefendStaysGang07495 = true;

	public bool CaptiveNoWitness07539 = true;

	public bool RaidFair07539 = true;

	public bool AutoEscort07539 = true;

	public bool GangWarNoBounty07539 = true;

	public bool LootGunsSeen07539 = true;

	public bool TieSkipHeld07539 = true;

	public bool LetterNoChurn07539 = true;

	public bool CampSafeLaw07539 = true;

	public bool WalkIfNoPickup07539 = true;

	public bool TransitIsCaptive07539 = true;

	public bool TipGuardsEngage07539 = true;

	public bool TipPay07539 = true;

	public bool EscortLeaveSoon07539 = true;

	public bool CrossRaidsLive07539 = true;

	public bool CloseJobs07539 = true;

	public bool CellarUpgrade07539 = true;

	public bool BreakOverTime07539 = true;

	// Mike 14 Dec 02:48 "they wont go away from me even if i say go home": send home with Red alert picked sends everyone home.
	public bool GoHomeAlways07539 = true;

	public bool RaidLawCeasefireFix07496 = true;

	public bool JoinsReallyRecruit07497 = true;

	public bool CampMenPatchCaptives07498 = true;

	public bool CrewActsOnGrit07540 = true;

	public bool RivalsLeaveCamp07498 = true;

	public bool LetterDates07499 = true;

	public int LetterDays07499 = 3;

	public bool GangHistory07500 = true;

	public bool LawClockFix07501 = true;

	public bool CrewTieDownedCap07502 = true;

	public bool TabStripSqueeze07503 = true;

	public bool HideoutTearDown07504 = true;

	public bool LawTreatRespect07505 = true;

	public bool RivalCampTentIcon07506 = true;

	public bool LootWalkFix07507 = true;

	public bool FleeLawWithYou07508 = true;

	public bool SharedGangTimer07509 = true;

	public int SharedGangTimerMin07509 = 15;

	public bool DownStaysPut07510 = true;

	public bool RecruitRealName07511 = true;

	public bool OneLifeName07513 = true;

	public bool JoinFreesCaptive07514 = true;

	public bool CutLooseWalkOut07515 = true;

	public bool CampMedicFix07516 = true;

	public bool RecruitKeepsGuns07517 = true;

	public bool OwnFireOnly07518 = true;

	public bool CampChestTab07518 = true;

	public bool CampExplain07518 = true;

	public bool HubReadable07521 = true;

	public bool LedgerFold07538 = true;

	public float ProtectionPayMult07538 = 2f;

	public bool DuesPileUp07538 = true;

	public bool UpgStatus07538 = true;

	public bool NemSkipUnchanged07522 = true;

	public bool HeatKills07523 = true;

	public bool SlowerSave07524 = true;

	public bool CrewNoSnitch07525 = true;

	public bool EmptyCampsUnmarked07526 = true;

	public bool StockFromChest07527 = true;

	// 0.7.528 (Q23): IS_PLAYER_CONTROL_ON was called by its GTA V hash, which ScriptHookRDR2 doesn't know (2,400 'failed to find cmd' errors a session). Now the RDR2 wrapper.
	public bool RealControlNative07528 = true;

	public bool RescueIsYours07529 = true;

	public bool FoldSections07530 = true;

	public bool DarkerHub07530 = true;

	public bool HumanResources07531 = true;

	public bool HorseFromAnywhere07532 = true;

	public bool CampHereBus07533 = true;

	public bool AllBusinesses07534 = true;

	public bool TurfHours07535 = true;

	public bool RivalPush07536 = true;

	public bool BizZonesOnly07536 = true;

	public bool OneNameNemesis07537 = true;

	public bool EscortNeverDrop07537 = true;

	public bool NorwoodBack07537 = true;

	public bool TurfShareBus07537 = true;

	public bool OwnerNames07537 = true;

	public bool OwnerLaw07537 = true;

	public bool OwnerCaptives07537 = true;

	public bool CaptivesSection07537 = true;

	public bool OwnerBuses07537 = true;

	public bool BodyGuns07519 = true;

	public int BodyGunsCarry07519 = 4;

	public bool LawOnlyRealCrimes07520 = true;

	public bool FavourCard07512 = true;

	public int AmmoDrySurrenderPct = 45;

	public int CrewCarryGuns = 5;

	public bool RideDouble = true;

	public float RideDoubleM = 6f;

	public bool CrewPatrol = true;

	public int CrewPatrolMen = 2;

	public float CrewGunLootBodyM = 6f;

	public float ArmsStockKeepNearYouM = 4f;

	public bool FamilyEnabled = true;

	public bool FamilyLeverage = true;

	public int FamilyFailPct = 20;

	public int FamilyTributePct = 10;

	public int FamilyTributeCapDollars = 15;

	public int FamilyMen = 2;

	public bool CaravanEnabled = true;

	public int CaravanTipPct = 25;

	public int CaravanCarryPct = 20;

	public int CaravanMinDollars = 40;

	public int CaravanMaxDollars = 400;

	public int CaravanBaseGuards = 2;

	public int CaravanMen = 3;

	public int CaravanTipDays = 2;

	public bool InfightEnabled = true;

	public int InfightBelowDollars = 60;

	public int InfightBasePct = 8;

	public int InfightBleedPct = 10;

	public int InfightDefectPct = 30;

	public bool CrewSurrenderNoVanishInView = true;

	public float NoVanishFarM = 150f;

	public float NoVanishCaptorM = 30f;

	public bool ExchangeEnabled = true;

	public bool CageSwap07444 = true;

	public int ExchangeOfficerRank = 4;

	public int ExchangeOfficerMen = 2;

	public bool SnowEnabled = true;

	public int SnowTripSlowerPct = 50;

	public int SnowHitDelayMin = 720;

	public int SnowCaravanCutPct = 50;

	public bool SquadCallPage = true;

	public bool SquadCallSameAsF3 = true;

	public bool RenameGang = true;

	public bool GunStoreEnabled = true;

	public int GunStoreMax = 2;

	public bool HoldTimeline = true;

	public int HoldDemandHour = 24;

	public int HoldMoveHour = 72;

	public int HoldExecHour = 168;

	public int HoldStepGapHours = 24;

	public bool HoldNeeds = true;

	public int HoldFoodCents = 25;

	public int HoldEscapePct = 8;

	public bool SquadHitRecall = true;

	public bool SquadMapBlips = true;

	public string SquadMapStyle = "BLIP_STYLE_FRIENDLY";

	public bool SquadTakeAlive = true;

	public int TakeAliveBase = 25;

	public int TakeAlivePerMan = 8;

	public bool SquadHunt = true;

	public int HuntTargets = 3;

	public int HuntRankMinus = 8;

	public bool WaveGate = true;

	public int WaveEnterPct = 80;

	public int WaveExitPct = 75;

	public int WaveHoldDays = 2;

	public bool WavesOn = true;

	public double WaveBasePerDay = 6.0;

	public double WaveNoise = 0.4;

	public double WaveThreshold = 100.0;

	public double WaveMinEcon = 0.15;

	public int WaveGapDays = 4;

	public int WaveMinMen = 8;

	public int WaveMaxMen = 16;

	public int WaveFootholdDays = 5;

	public int WaveWinGround = 3;

	public int WaveLoseGround = 2;

	public int WaveHurtPct = 30;

	public bool RepostScaled = true;

	public int RepostStartPct = 50;

	public int RepostRampDays = 2;

	public bool PresenceOn = true;

	public double PresDecay = 1.0;

	public double PresKillPosted = 0.5;

	public double PresHitBeaten = 2.0;

	public double PresHitWins = 2.0;

	public double PresWaveWin = 6.0;

	public double PresWaveLose = 3.0;

	public double PresMikePerMan = 2.0;

	public double PresMikeCap = 10.0;

	public bool BurialEnabled = true;

	public bool BurialStrangers = true;

	public int BurialDigMs = 8000;

	public int BurialCoverMs = 5000;

	public int BurialSettleMs = 4000;

	public int BurialOpenMaxMs = 900000;

	public int BurialScanMs = 400;

	public int BurialWordsWindowMs = 120000;

	public int BurialWordsMs = 7000;

	public int BurialGravesKept = 40;

	public int BurialPropMax = 10;

	public int BurialWordsLoyalty = 2;

	public int BurialWordsStrangerLoyalty = 1;

	public float BurialPromptM = 2f;

	public float BurialAheadM = 1.4f;

	public float BurialDropM = 2.6f;

	public float BurialWalkOffM = 3f;

	public float BurialAbandonM = 150f;

	public float BurialAttendM = 15f;

	public float BurialWordsM = 4f;

	public float BurialFlatProbeM = 0.9f;

	public float BurialFlatMaxM = 0.7f;

	public float BurialPropM = 90f;

	public float BurialCrossM = 1.2f;

	public string BurialDigScenario = "WORLD_HUMAN_GRAVEDIG";

	public string BurialWordsScenario = "WORLD_HUMAN_GRAVE_MOURNING";

	public string BurialHoleModels = "p_gravediggingopen2x,p_gravedug03x,p_gravedug06x";

	public string BurialMoundModels = "p_gravefresh01x,p_gravemound01x,p_grave06x";

	public string BurialMarkerModels = "p_gravecross01x,p_gravemarker01x,p_gravemarker02x";

	public bool PosseCallFix = true;

	public int LogMaxLines = 20000;

	public bool CrewSortAlive = true;

	public bool CrewOneName = true;

	public bool CrewOneNameRemap = true;

	public bool CampSleep = true;

	public float CampSleepM = 2.5f;

	public int CampSleepHours = 6;

	public bool HandKeepYours = true;

	public bool F2SquadsTab = true;

	public bool F2DistrictsFix = true;

	public int DistrictsShortMax = 8;

	public int MenuTextBudget = 60;

	public bool ShopWhyOnce = true;

	public bool CmdGrey = true;

	public bool F3OldLook = true;

	public bool F3OldLookFrame;

	public bool ThreatWhy = true;

	public bool CrewHoldFightRelease = true;

	public int HoldFightCoolMs = 10000;

	public bool F3SquadCycle = true;

	public int F3SquadHoldMs = 600;

	public bool F2HeatIntelTabs = true;

	public bool BuyBackPage = true;

	public bool WipeBan = true;

	public int WipeBanMinDays = 15;

	public int WipeBanMaxDays = 20;

	public int WipeReturnPct = 20;

	public bool TestKeysEnabled = true;

	public Keys TestKeysKey = Keys.F12;

	public bool ShopBulkGuns = true;

	public bool ShopBulkOneEach = true;

	public bool ParleyIntelHint = true;

	public bool KillLogCrewName = true;

	public bool HandTrueTransfer = true;

	public bool DeathPenaltyOn = true;

	public bool DeathPenaltyInMissions;

	public int DeathCashPct = 100;

	public int DeathRespectPct = 25;

	public int DeathPowerPct = 25;

	public bool HeldCampOnly = true;

	public bool InterrogateAnywhere = true;

	public bool CrewTalk = true;

	public string CrewTalkControl = "INPUT_AIM_IN_AIR";

	public bool DoubleCupEnabled = true;

	public string DoubleCupModel = "p_cup01x";

	public int DoubleCupStack = 2;

	public string DoubleCupBone = "PH_R_Hand";

	public float DoubleCupX = 0.04f;

	public float DoubleCupY = 0.02f;

	public float DoubleCupZ = -0.04f;

	public float DoubleCupRX = 80f;

	public float DoubleCupRY;

	public float DoubleCupRZ;

	public float DoubleCupStackX;

	public float DoubleCupStackY;

	public float DoubleCupStackZ = 0.065f;

	public string DoubleCupAnimDict = "";

	public string DoubleCupAnimClip = "";

	public int DoubleCupAnimFlags = 16;

	public Keys DoubleCupKey;

	public bool DoubleCupCtrl;

	public bool DoubleCupShift;

	public bool CrewHostagesEnabled = true;

	public float CrewHostagesTieReachM = 1.6f;

	public float CrewHostagesCoverM = 4f;

	public int CrewHostagesJobSec = 90;

	public int CrewHostagesWalkSec = 30;

	public int CrewHostagesTickMs = 400;

	public bool CrewHostagesTreat = true;

	public bool CrewHostagesTieWhenIdle = true;

	public bool CrewHostagesCoverWhenEnemySeen = true;

	public bool CrewHostagesKillAllOption;

	public bool CrewHostagesTargetsArrest;

	public bool CrewHostagesHogtieOnly;

	public bool HealEnabled = true;

	public bool HealIncludeLaw = true;

	public bool HealSentHomeCrewHeal = true;

	internal static readonly HashSet<string> Sec1201;

	public bool LawInFight = true;

	public int LawInFightMin = 1;

	public bool DeadStayDead = true;

	public bool DeadNameBindDrop = true;

	public bool PatrolLog = true;

	public bool KillWeapon = true;

	public bool SnapLogLimit = true;

	public bool OneBodyGuard = true;

	public int OneBodySweepMs = 2000;

	public bool ParleyGuardTalk = true;

	public bool ParleyHandOver = true;

	public int HandOverBaseDollars = 40;

	public int HandOverPerGuardDollars = 15;

	public int HandOverPayRefusePct = 15;

	public int HandOverTalkPct = 35;

	public int HandOverCoolMs = 60000;

	public bool ArmOneRule = true;

	public bool ArmCheck = true;

	public int ArmCheckMs = 2500;

	public bool PatrolEnabled = true;

	public bool PatrolBlips;

	public int PatrolMinMen = 2;

	public int PatrolMaxMen = 4;

	public int PatrolEveryMinGameMin = 10;

	public int PatrolEveryMaxGameMin = 20;

	public int PatrolAmmo = 24;

	public int PatrolLifeMs = 360000;

	public float PatrolSpawnMinM = 300f;

	public float PatrolSpawnMaxM = 600f;

	public float PatrolDespawnM = 800f;

	public float PatrolNotInTownM = 250f;

	public float PatrolSpeed = 2f;

	public float CampUseM = 15f;

	public float HomeRideSpeed = 2f;

	public float HomeArriveM = 15f;

	public float HomeForgetM = 400f;

	public string WithdrawSteps = "10,50,100,0";

	public bool SendHomeRides = true;

	public bool CampMenEnabled = true;

	public int HomeRideTimeoutMs = 240000;

	public int CampMenMax = 4;

	public bool StoreDefenseEnabled = true;

	public float StoreDefenseInTownM = 130f;

	public float StoreDefensePostedRadiusM = 50f;

	public float StoreDefenseNearbyRadiusM = 60f;

	public float StoreDefenseSpotMinM = 35f;

	public float StoreDefenseSpotMaxM = 45f;

	public int StoreDefenseReactMinMs = 3000;

	public int StoreDefenseReactMaxMs = 5000;

	public float StoreDefenseFleeM = 80f;

	public int StoreDefenseApproachTimeoutMs = 45000;

	public int StoreDefenseLeaveMs = 20000;

	public int StoreDefenseFightMs = 180000;

	public int StoreDefenseRaidMen = 2;

	public int StoreDefenseBraveNerve = 60;

	public int StoreDefenseLeaveBasePct = 40;

	public int StoreDefenseLeavePerExtraPct = 15;

	public int StoreDefenseLeaveMinPct = 20;

	public int StoreDefenseLeaveMaxPct = 95;

	public double StoreDefenseBasePerMan = 1.0;

	public double StoreDefenseLoyaltyWeight = 1.0;

	public double StoreDefenseRaidPerMan = 1.0;

	public double StoreDefenseDiceWeight = 1.0;

	public double StoreDefenseHeldMinScore = 1.5;

	public double StoreDefenseSkirmishMinScore;

	public int StoreDefenseSkirmishLoyaltyDip = 5;

	public int StoreDefenseOverrunLoyaltyDip = 10;

	public int StoreDefenseFreezeDays = 2;

	public bool TestBenchHookEnabled = true;

	public bool VacEnabled = true;

	public int VacCheckMs = 5000;

	public int VacDealBonus = 15;

	public int VacShiftBonus = 2;

	public int VacShiftPerPosted = 1;

	public int VacShiftMax = 6;

	public int VacReturnMinMen = 1;

	public double VacPostedWeight = 1.0;

	public double VacReturnBase = 0.4;

	public double VacReturnEconW = 0.6;

	public double VacReturnMinFrac = 0.2;

	public double VacContestPerPosted = 0.15;

	public double VacContestPerShop = 0.1;

	public double VacContestDelayMult = 1.0;

	public double VacWeakSpendPerUnit = 1.0;

	public bool PublishInCampCare = true;

	public bool NemTelegraphYieldWounds = true;

	public bool WarEnabled = true;

	public bool HitFire = true;

	public bool HitLawIndoors = true;

	public bool HitClearWanted = true;

	public bool HitBlips = true;

	public bool SentryEnabled = true;

	public int HitTriggerPct = 15;

	public int WarScanMs = 5000;

	public int HitMinMen = 4;

	public int HitMaxMen = 9;

	public int HitStoreMen = 2;

	public int HitAccuracy = 30;

	public int HitAmmo = 60;

	public double HitDelayMinDays = 1.0;

	public double HitDelayMaxDays = 2.0;

	public double HitWaitHours = 24.0;

	public double HitRetryDays = 3.0;

	public double HitStoreDownDays = 1.0;

	public double DirtyStoreDownDays = 1.0;

	public float HitStartRadius = 200f;

	public float HitSpawnMinM = 220f;

	public float HitSpawnMaxM = 380f;

	public float HitMinFromYouM = 120f;

	public float HitArriveM = 30f;

	public float HitFleeM = 260f;

	public float HitAbandonM = 450f;

	public float HitRideSpeed = 3f;

	public float HitShootSpreadM = 4f;

	public float HitShootMinZ = 1.2f;

	public float HitShootMaxZ = 3.2f;

	public float HitFireMinM = 3f;

	public float HitFireMaxM = 7f;

	public float HitFireScale = 1f;

	public float HitKeeperRadius = 25f;

	public float HitSentryRadius = 140f;

	public float HitCombatRadius = 80f;

	public float HitLawRadius = 160f;

	public int HitMaxMs = 480000;

	public int HitMinRunMs = 20000;

	public int HitArriveTimeoutMs = 90000;

	public int HitDismountMs = 2500;

	public int HitShootMs = 6000;

	public int HitRoughMs = 9000;

	public int HitRetaskMs = 8000;

	public int HitFireChildren = 5;

	public int HitFireMs = 45000;

	public int HitKillKeeperPct = 35;

	public int HitDealBreakPct = 25;

	public int HitStoreRespectLoss = 6;

	public int HitWinGround = 6;

	public int HitLoseGround = 6;

	public int HitWinRespect = 8;

	public int RenownHitWon = 15;

	public int HitOffscreenKillPct = 30;

	public string HitLongGun = "WEAPON_REPEATER_CARBINE";

	public string HitSidearm = "WEAPON_REVOLVER_CATTLEMAN";

	public string HitPinStyle = "BLIP_STYLE_ENEMY";

	public float GangEconFullPoints = 300f;

	public float DirtyMinDays = 2f;

	public float DirtyMaxDays = 10f;

	public float DirtyBrokeEcon = 0.2f;

	public float DirtyBrokeMult = 2f;

	public float DirtyJitterPct = 25f;

	public float DirtyStartRadius = 200f;

	public float DirtyOffscreenHours = 24f;

	public int DirtyMinMen = 1;

	public int DirtyMaxMen = 4;

	public int DirtyPickMen = 2;

	public int DirtyMaxMs = 240000;

	public int DirtyLeaveMs = 45000;

	public int DrivebyShootMs = 12000;

	public int DirtyOffscreenPct = 50;

	public float SentryTownM = 160f;

	public float SentryTakenM = 2.5f;

	public float SentryArriveM = 2.5f;

	public int SentryRetaskMs = 8000;

	public int ProtectChancePerTier = 5;

	public double ProtectChancePerRespect = 0.15;

	public double ProtectPayPerTier = 0.1;

	public double ProtectPayPerRespect = 0.005;

	public Keys WarTestKey = Keys.F6;

	public bool WarTestCtrl = true;

	public bool WarTestShift;

	public Keys DirtyTestKey = Keys.F6;

	public bool DirtyTestCtrl = true;

	public bool DirtyTestShift = true;

	public Keys PosKey = Keys.F4;

	public bool PosCtrl;

	public bool PosShift = true;

	public Dictionary<string, List<SentrySpot>> Sentries = new Dictionary<string, List<SentrySpot>>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, Vector3> SheriffOffice = new Dictionary<string, Vector3>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, string> SentryDefaults;

	private static readonly Dictionary<string, string> SheriffDefaults;

	public bool UseCommandMode => CmdPolicy.UseCommandMode(RadialUseCommandMode, RadialMode, CommandMode);

	public int MenuRowWidth
	{
		get
		{
			if (!MenuOneRow)
			{
				return LedgerWrap;
			}
			return 0;
		}
	}

	private void Load315()
	{
		BagGunsEnabled = B("BagGuns.Enabled", BagGunsEnabled);
		BagGunsQuietMs = Math.Max(3000, Math.Min(60000, I("BagGuns.QuietMs", BagGunsQuietMs)));
		BagGunsWindowMs = Math.Max(20000, Math.Min(900000, I("BagGuns.WindowMs", BagGunsWindowMs)));
		BagGunsMaxPerFight = Math.Max(1, Math.Min(30, I("BagGuns.MaxPerFight", BagGunsMaxPerFight)));
		BagGunsStepMs = Math.Max(5000, Math.Min(60000, I("BagGuns.StepMs", BagGunsStepMs)));
		BagGunsScanMs = Math.Max(2000, Math.Min(5000, I("BagGuns.ScanMs", BagGunsScanMs)));
		BagGunsKneelMs = Math.Max(500, Math.Min(5000, I("BagGuns.KneelMs", BagGunsKneelMs)));
		BagGunsChestAmmo = Math.Max(0, Math.Min(200, I("BagGuns.ChestAmmo", BagGunsChestAmmo)));
		BagGunsRangeM = Math.Max(5f, Math.Min(40f, F("BagGuns.RangeM", BagGunsRangeM)));
		BagGunsManReachM = Math.Max(5f, Math.Min(60f, F("BagGuns.ManReachM", BagGunsManReachM)));
		BagGunsBodyM = Math.Max(0.5f, Math.Min(6f, F("BagGuns.BodyM", BagGunsBodyM)));
		BagGunsKeepNearYouM = Math.Max(1f, Math.Min(15f, F("BagGuns.KeepNearYouM", BagGunsKeepNearYouM)));
		BagGunsYouLootingM = Math.Max(1f, Math.Min(6f, F("BagGuns.YouLootingM", BagGunsYouLootingM)));
		BagGunsLoose = B("BagGuns.Loose", BagGunsLoose);
		BagGunsInto = BagGunsRules.Into(S("BagGuns.Into", BagGunsInto));
	}

	private void LoadBoss0747()
	{
		NemBossStayHome = B("NemBossStayHome", NemBossStayHome);
		NemBossMinRank = Math.Max(1, Math.Min(6, I("NemBossMinRank", NemBossMinRank)));
		DeathKoGuard = B("DeathKoGuard", DeathKoGuard);
		DeathConfirmMs = Math.Max(0, I("DeathConfirmMs", DeathConfirmMs));
	}

	private void LoadCell0747()
	{
		CampAutoCell = B("CampAutoCell", CampAutoCell);
		CampCellWalkMs = Math.Max(1000, I("CampCellWalkMs", CampCellWalkMs));
		CampCellDelayMs = Math.Max(0, I("CampCellDelayMs", CampCellDelayMs));
		CampCellArriveM = Math.Max(0.5f, F("CampCellArriveM", CampCellArriveM));
		CampCellWalkSpeed = Math.Max(0.5f, Math.Min(2f, F("CampCellWalkSpeed", CampCellWalkSpeed)));
	}

	public static Config Load(string path)
	{
		Config c = new Config
		{
			Path = path
		};
		try
		{
			if (File.Exists(path))
			{
				c.Parse(File.ReadAllLines(path));
			}
			else
			{
				Log.Info("Outfit.ini not found at " + path + ", using defaults");
			}
		}
		catch (Exception ex)
		{
			Log.Error("ini read failed: " + ex.Message + " (defaults used)");
		}
		c.Apply();
		return c;
	}

	private void Parse(string[] lines)
	{
		string sec = "";
		for (int k = 0; k < lines.Length; k++)
		{
			string j = lines[k];
			int sc = j.IndexOf(';');
			if (sc >= 0)
			{
				j = j.Substring(0, sc);
			}
			j = j.Trim();
			if (j.Length == 0)
			{
				continue;
			}
			if (j.StartsWith("[") && j.EndsWith("]"))
			{
				sec = j.Substring(1, j.Length - 2).Trim();
				continue;
			}
			int eq = j.IndexOf('=');
			if (eq <= 0)
			{
				continue;
			}
			string i = j.Substring(0, eq).Trim();
			string v = j.Substring(eq + 1).Trim();
			if (sec.Equals("Factions", StringComparison.OrdinalIgnoreCase))
			{
				if (i.EndsWith("Model", StringComparison.OrdinalIgnoreCase))
				{
					FactionModels[i.Substring(0, i.Length - 5)] = v;
				}
				else if (i.EndsWith("Name", StringComparison.OrdinalIgnoreCase))
				{
					FactionNames[i.Substring(0, i.Length - 4)] = v;
				}
			}
			else if (sec.Equals("CrewTalk", StringComparison.OrdinalIgnoreCase) && i.Equals("Enabled", StringComparison.OrdinalIgnoreCase))
			{
				_v["CrewTalk"] = v;
			}
			else if (sec.Equals("TestBenchHook", StringComparison.OrdinalIgnoreCase))
			{
				_v["TestBenchHook." + i] = v;
			}
			else if (sec.Equals("Squads", StringComparison.OrdinalIgnoreCase))
			{
				_v["Squads." + i] = v;
			}
			else if (Sec1201.Contains(sec))
			{
				_v[sec + "." + i] = v;
			}
			else if (sec.Equals("DoubleCup", StringComparison.OrdinalIgnoreCase))
			{
				_v["DoubleCup." + i] = v;
			}
			else if (sec.Equals("BagGuns", StringComparison.OrdinalIgnoreCase))
			{
				_v["BagGuns." + i] = v;
			}
			else if (sec.Equals("GoCamp", StringComparison.OrdinalIgnoreCase))
			{
				_v["GoCamp." + i] = v;
			}
			else if (sec.Equals("CrewHostages", StringComparison.OrdinalIgnoreCase))
			{
				_v["CrewHostages." + i] = v;
			}
			else if (sec.Equals("Heal", StringComparison.OrdinalIgnoreCase))
			{
				_v["Heal." + i] = v;
			}
			else if (sec.Equals("Camp", StringComparison.OrdinalIgnoreCase) && (i.Equals("DeathReaction", StringComparison.OrdinalIgnoreCase) || i.Equals("DeathReactM", StringComparison.OrdinalIgnoreCase) || i.Equals("DeathReactCampM", StringComparison.OrdinalIgnoreCase) || i.Equals("DeathReactMournMs", StringComparison.OrdinalIgnoreCase)))
			{
				_v["Camp." + i] = v;
			}
			else if (sec.Equals("Population", StringComparison.OrdinalIgnoreCase))
			{
				_v["Population." + i] = v;
			}
			else if (sec.Equals("Spawn", StringComparison.OrdinalIgnoreCase))
			{
				_v["Spawn." + i] = v;
			}
			else if (sec.Equals("LawHeat", StringComparison.OrdinalIgnoreCase))
			{
				_v["LawHeat." + i] = v;
			}
			else if (sec.Equals("IndoorWalk", StringComparison.OrdinalIgnoreCase))
			{
				_v["IndoorWalk." + i] = v;
			}
			else if (sec.Equals("GangCount", StringComparison.OrdinalIgnoreCase))
			{
				_v["GangCount." + i] = v;
			}
			else if (sec.Equals("Kidnap", StringComparison.OrdinalIgnoreCase))
			{
				_v["Kidnap." + i] = v;
			}
			else if (sec.Equals("Rescue", StringComparison.OrdinalIgnoreCase) && i.StartsWith("Abandon", StringComparison.OrdinalIgnoreCase))
			{
				_v["Rescue." + i] = v;
			}
			else if (sec.Equals("Letters", StringComparison.OrdinalIgnoreCase))
			{
				_v["Letters." + i] = v;
			}
			else if (sec.Equals("HoldCamp", StringComparison.OrdinalIgnoreCase))
			{
				_v["HoldCamp." + i] = v;
			}
			else if (sec.Equals("TipSites", StringComparison.OrdinalIgnoreCase))
			{
				_v["TipSites." + i] = v;
			}
			else if (sec.Equals("Informants", StringComparison.OrdinalIgnoreCase))
			{
				_v["Informants." + i] = v;
			}
			else if (sec.Equals("KidnapGuards", StringComparison.OrdinalIgnoreCase) || sec.Equals("CrewTie", StringComparison.OrdinalIgnoreCase))
			{
				_v[sec + "." + i] = v;
			}
			else if (sec.Equals("Crew", StringComparison.OrdinalIgnoreCase) && i.Equals("ArmFromChest", StringComparison.OrdinalIgnoreCase))
			{
				_v["Crew." + i] = v;
			}
			else if (sec.Equals("Tail", StringComparison.OrdinalIgnoreCase) || sec.Equals("FavourLaw", StringComparison.OrdinalIgnoreCase) || sec.Equals("HorseFavour", StringComparison.OrdinalIgnoreCase))
			{
				_v[sec + "." + i] = v;
			}
			else if (sec.Equals("DeathHold", StringComparison.OrdinalIgnoreCase) || sec.Equals("CampHeal", StringComparison.OrdinalIgnoreCase))
			{
				_v["DeathHold." + i] = v;
			}
			else if (sec.Equals("Bus", StringComparison.OrdinalIgnoreCase))
			{
				_v["Bus." + i] = v;
			}
			else if (sec.Equals("Warnings", StringComparison.OrdinalIgnoreCase) && i.StartsWith("ComingForYou", StringComparison.OrdinalIgnoreCase))
			{
				_v["Warnings." + i] = v;
			}
			else if (sec.Equals("Crew", StringComparison.OrdinalIgnoreCase) && (i.Equals("AllowExecuteOrder", StringComparison.OrdinalIgnoreCase) || i.StartsWith("HoldPosition", StringComparison.OrdinalIgnoreCase)))
			{
				_v["Crew." + i] = v;
			}
			else
			{
				_v[i] = v;
				if (sec.Length > 0)
				{
					_sec[sec + "." + i] = v;
				}
			}
		}
	}

	private bool IniTry07422(string k, out string s)
	{
		return IniKeys07422.TryGet(_v, _sec, k, out s);
	}

	private bool B(string k, bool d)
	{
		if (!IniTry07422(k, out var s))
		{
			return d;
		}
		switch (s.ToLowerInvariant())
		{
		default:
			return d;
		case "false":
		case "0":
		case "no":
		case "off":
			return false;
		case "true":
		case "1":
		case "yes":
		case "on":
			return true;
		}
	}

	private int I(string k, int d)
	{
		if (!IniTry07422(k, out var s) || !int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var r))
		{
			return d;
		}
		return r;
	}

	private float F(string k, float d)
	{
		if (!IniTry07422(k, out var s) || !float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var r))
		{
			return d;
		}
		return r;
	}

	private string S(string k, string d)
	{
		if (!IniTry07422(k, out var s))
		{
			return d;
		}
		return s;
	}

	private Keys K(string k, Keys d)
	{
		if (!IniTry07422(k, out var s) || string.IsNullOrWhiteSpace(s))
		{
			return d;
		}
		if (s.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			return Keys.None;
		}
		if (!Enum.TryParse<Keys>(s.Trim(), ignoreCase: true, out var r))
		{
			return d;
		}
		return r;
	}

	private void Apply()
	{
		Enabled = B("Enabled", Enabled);
		DebugLog = B("DebugLog", DebugLog);
		DisableDuringMissions = B("DisableDuringMissions", DisableDuringMissions);
		ShowMessages = B("ShowMessages", ShowMessages);
		StatusKey = K("StatusKey", StatusKey);
		SaveDir = S("SaveDir", SaveDir);
		string ks = S("KillSwitch", "Ctrl+Shift+O");
		try
		{
			KillSwitchCtrl = ks.IndexOf("ctrl", StringComparison.OrdinalIgnoreCase) >= 0;
			KillSwitchShift = ks.IndexOf("shift", StringComparison.OrdinalIgnoreCase) >= 0;
			if (Enum.TryParse<Keys>(ks.Substring(ks.LastIndexOf('+') + 1).Trim(), ignoreCase: true, out var kk))
			{
				KillSwitchKey = kk;
			}
		}
		catch
		{
		}
		UseNemesis = B("UseNemesis", UseNemesis);
		IgnoreArmyAsHolder = B("IgnoreArmyAsHolder", IgnoreArmyAsHolder);
		NemesisDir = S("NemesisDir", NemesisDir);
		NemesisPollMs = Math.Max(5000, I("NemesisPollMs", NemesisPollMs));
		EnemyScale = F("EnemyScale", EnemyScale);
		EnemyDriftPerPoll = F("EnemyDriftPerPoll", EnemyDriftPerPoll);
		RecruitEnabled = B("RecruitEnabled", RecruitEnabled);
		RecruitBaseChance = I("RecruitBaseChance", RecruitBaseChance);
		RecruitMin = I("RecruitMin", RecruitMin);
		RecruitMax = I("RecruitMax", RecruitMax);
		PosseCap = Math.Max(1, Math.Min(6, I("PosseCap", PosseCap)));
		FollowersMountUp = B("FollowersMountUp", FollowersMountUp);
		FollowerHorseModel = S("FollowerHorseModel", FollowerHorseModel);
		FollowerWeapon = S("FollowerWeapon", FollowerWeapon);
		FollowerSidearm = S("FollowerSidearm", FollowerSidearm);
		FollowerLeashM = F("FollowerLeashM", FollowerLeashM);
		FollowerBlips = B("FollowerBlips", FollowerBlips);
		TakeoverAt = F("TakeoverAt", TakeoverAt);
		LoseAt = F("LoseAt", LoseAt);
		KillHolderGain = F("KillHolderGain", KillHolderGain);
		KillHolderHit = F("KillHolderHit", KillHolderHit);
		KillOtherGangGain = F("KillOtherGangGain", KillOtherGangGain);
		KillUnknownHostileGain = F("KillUnknownHostileGain", KillUnknownHostileGain);
		KillCivilianLoss = F("KillCivilianLoss", KillCivilianLoss);
		JailGain = F("JailGain", JailGain);
		JailHit = F("JailHit", JailHit);
		ExecuteGain = F("ExecuteGain", ExecuteGain);
		TreasuryGain = F("TreasuryGain", TreasuryGain);
		TreasuryHit = F("TreasuryHit", TreasuryHit);
		CampGain = F("CampGain", CampGain);
		CampHit = F("CampHit", CampHit);
		CollectGain = F("CollectGain", CollectGain);
		CollectBaseDollars = I("CollectBaseDollars", CollectBaseDollars);
		CollectPerInfluence = F("CollectPerInfluence", CollectPerInfluence);
		DailyCutBase = I("DailyCutBase", DailyCutBase);
		DailyCutPerInfluence = F("DailyCutPerInfluence", DailyCutPerInfluence);
		YourDecayPerHour = F("YourDecayPerHour", YourDecayPerHour);
		EnemyRegainPerHour = F("EnemyRegainPerHour", EnemyRegainPerHour);
		StationedStopsDecay = F("StationedStopsDecay", StationedStopsDecay);
		LoungersEnabled = B("LoungersEnabled", LoungersEnabled);
		LoungersMax = Math.Max(0, Math.Min(3, I("LoungersMax", LoungersMax)));
		LoungerScenario = S("LoungerScenario", LoungerScenario);
		BusinessRadius = F("BusinessRadius", BusinessRadius);
		ShopkeeperRadius = F("ShopkeeperRadius", ShopkeeperRadius);
		RaidsEnabled = B("RaidsEnabled", RaidsEnabled);
		RaidBaseChance = I("RaidBaseChance", RaidBaseChance);
		RaidMaxChance = I("RaidMaxChance", RaidMaxChance);
		RaidCooldownSec = I("RaidCooldownSec", RaidCooldownSec);
		RaidMaxMen = Math.Max(1, Math.Min(6, I("RaidMaxMen", RaidMaxMen)));
		RaidMinInfluence = F("RaidMinInfluence", RaidMinInfluence);
		RaidMinEnemy = F("RaidMinEnemy", RaidMinEnemy);
		RaidSpawnMin = F("RaidSpawnMin", RaidSpawnMin);
		RaidSpawnMax = F("RaidSpawnMax", RaidSpawnMax);
		RaidWinGain = F("RaidWinGain", RaidWinGain);
		RaidFleeHit = F("RaidFleeHit", RaidFleeHit);
		RaidBlips = B("RaidBlips", RaidBlips);
		StakesEnabled = B("StakesEnabled", StakesEnabled);
		DeathInfluenceLoss = F("DeathInfluenceLoss", DeathInfluenceLoss);
		CaughtInfluenceLoss = F("CaughtInfluenceLoss", CaughtInfluenceLoss);
		DeathEnemyGain = F("DeathEnemyGain", DeathEnemyGain);
		DeathPurseLossPct = I("DeathPurseLossPct", DeathPurseLossPct);
		CaughtPurseLossPct = I("CaughtPurseLossPct", CaughtPurseLossPct);
		FollowerKilledPct = I("FollowerKilledPct", FollowerKilledPct);
		FollowerCapturedPct = I("FollowerCapturedPct", FollowerCapturedPct);
		PrisonEnabled = B("PrisonEnabled", PrisonEnabled);
		HideoutRadius = F("HideoutRadius", HideoutRadius);
		JailRadius = F("JailRadius", JailRadius);
		InterrogateHours = Math.Max(0, I("InterrogateHours", InterrogateHours));
		InterrogateCooldownHours = Math.Max(0, I("InterrogateCooldownHours", InterrogateCooldownHours));
		RansomBase = I("RansomBase", RansomBase);
		RansomPerRank = I("RansomPerRank", RansomPerRank);
		BuyBackBase = I("BuyBackBase", BuyBackBase);
		InterrogateFade = B("InterrogateFade", InterrogateFade);
		HoldTimingType = S("HoldTimingType", HoldTimingType);
		HoldFallbackMs = I("HoldFallbackMs", HoldFallbackMs);
		VanillaHoldTiming = B("VanillaHoldTiming", VanillaHoldTiming);
		Slot1Control = S("Slot1Control", Slot1Control);
		Slot2Control = S("Slot2Control", Slot2Control);
		Slot3Control = S("Slot3Control", Slot3Control);
		Slot4Control = S("Slot4Control", Slot4Control);
		RecruitControl = S("RecruitControl", RecruitControl);
		MemberOrderControl = S("MemberOrderControl", MemberOrderControl);
		MemberHomeControl = S("MemberHomeControl", MemberHomeControl);
		PromptStyle = S("PromptStyle", PromptStyle).Trim().ToLowerInvariant();
		PromptPlacement = S("PromptPlacement", PromptPlacement).Trim().ToLowerInvariant();
		PromptPageControl = S("PromptPageControl", PromptPageControl);
		PromptCheckMs = Math.Max(100, Math.Min(5000, I("PromptCheckMs", PromptCheckMs)));
		PersonCirclesUnderLockOn = B("PersonCirclesUnderLockOn", PersonCirclesUnderLockOn);
		PersonAmbientRadius = F("PersonAmbientRadius", PersonAmbientRadius);
		KeepLooks = B("KeepLooks", KeepLooks);
		RescueEnabled = B("RescueEnabled", RescueEnabled);
		RescueGuardsMin = Math.Max(0, I("RescueGuardsMin", RescueGuardsMin));
		RescueGuardsMax = Math.Max(RescueGuardsMin, Math.Min(5, I("RescueGuardsMax", RescueGuardsMax)));
		GuardSpread07428.Enabled = B("RescueGuardSpread", d: true);
		GuardSpread07428.MinSpacingM = GuardSpread07428.ClampSpacing(F("RescueGuardSpacingM", 2.5f));
		RescueSpawnRadius = F("RescueSpawnRadius", RescueSpawnRadius);
		RescueAreaRadius = Math.Max(15f, Math.Min(40f, F("RescueAreaRadius", RescueAreaRadius)));
		RescueFindHint = B("RescueFindHint", RescueFindHint);
		RescueFreeRadius = F("RescueFreeRadius", RescueFreeRadius);
		HoldGroundEnabled = B("HoldGroundEnabled", HoldGroundEnabled);
		OffscreenRaidBaseChance = F("OffscreenRaidBaseChance", OffscreenRaidBaseChance);
		OffscreenRaidPerEnemy = F("OffscreenRaidPerEnemy", OffscreenRaidPerEnemy);
		OffscreenNoDefenderLoss = F("OffscreenNoDefenderLoss", OffscreenNoDefenderLoss);
		OffscreenWinGain = F("OffscreenWinGain", OffscreenWinGain);
		OffscreenLossYou = F("OffscreenLossYou", OffscreenLossYou);
		OffscreenWinDeathPct = I("OffscreenWinDeathPct", OffscreenWinDeathPct);
		OffscreenLossDeathPct = I("OffscreenLossDeathPct", OffscreenLossDeathPct);
		OffscreenLossCapturePct = I("OffscreenLossCapturePct", OffscreenLossCapturePct);
		HideoutAttacksEnabled = B("HideoutAttacksEnabled", HideoutAttacksEnabled);
		HideoutAttackChance = I("HideoutAttackChance", HideoutAttackChance);
		HideoutAttackCooldownSec = I("HideoutAttackCooldownSec", HideoutAttackCooldownSec);
		HideoutAttackMen = Math.Max(1, Math.Min(5, I("HideoutAttackMen", HideoutAttackMen)));
		HideoutLeaderReward = I("HideoutLeaderReward", HideoutLeaderReward);
		HideoutFleePursePct = I("HideoutFleePursePct", HideoutFleePursePct);
		HideoutAttackRange = F("HideoutAttackRange", HideoutAttackRange);
		HideoutAttackGain = F("HideoutAttackGain", HideoutAttackGain);
		HideoutFleeLoss = F("HideoutFleeLoss", HideoutFleeLoss);
		CuffedBreakoutPct = Math.Max(0, Math.Min(100, I("CuffedBreakoutPct", CuffedBreakoutPct)));
		CampEnabled = B("CampEnabled", CampEnabled);
		CampFade = B("CampFade", CampFade);
		RandomStats = B("RandomStats", RandomStats);
		CampBlips = B("CampBlips", CampBlips);
		CampFireModel = S("CampFireModel", CampFireModel);
		CampPotModel = S("CampPotModel", CampPotModel);
		CampBedrollModel = S("CampBedrollModel", CampBedrollModel);
		CampTentModel = S("CampTentModel", CampTentModel);
		CampPoleModel = S("CampPoleModel", CampPoleModel);
		CampBedrolls = Math.Max(0, Math.Min(6, I("CampBedrolls", CampBedrolls)));
		CampTents = Math.Max(0, Math.Min(3, I("CampTents", CampTents)));
		CampEatCooldownMin = Math.Max(0, I("CampEatCooldownMin", CampEatCooldownMin));
		CampEatCore = Math.Max(0, Math.Min(100, I("CampEatCore", CampEatCore)));
		CampStruggleChance = Math.Max(0, Math.Min(100, I("CampStruggleChance", CampStruggleChance)));
		CampSpawnRadius = Math.Max(30f, F("CampSpawnRadius", CampSpawnRadius));
		CampDespawnRadius = Math.Max(CampSpawnRadius + 20f, F("CampDespawnRadius", CampDespawnRadius));
		CampPoleRadius = F("CampPoleRadius", CampPoleRadius);
		CampPotRadius = F("CampPotRadius", CampPotRadius);
		CampPoleBack = F("CampPoleBack", CampPoleBack);
		CampPoleDist = F("CampPoleDist", CampPoleDist);
		CampPoleAngle = F("CampPoleAngle", CampPoleAngle);
		CampPotDist = F("CampPotDist", CampPotDist);
		CampBedDist = F("CampBedDist", CampBedDist);
		CampTentDist = F("CampTentDist", CampTentDist);
		CampTiedDict = S("CampTiedDict", CampTiedDict);
		CampTiedAnim = S("CampTiedAnim", CampTiedAnim);
		CampPoles = Math.Max(1, Math.Min(6, I("CampPoles", CampPoles)));
		CampPoleSpread = F("CampPoleSpread", CampPoleSpread);
		CampPoleSitAfterMin = Math.Max(0, I("CampPoleSitAfterMin", CampPoleSitAfterMin));
		CampPoleSitBack = F("CampPoleSitBack", CampPoleSitBack);
		CampHoldRadius = Math.Max(8f, F("CampHoldRadius", CampHoldRadius));
		CampPoleSitDict = S("CampPoleSitDict", CampPoleSitDict);
		CampPoleSitAnim = S("CampPoleSitAnim", CampPoleSitAnim);
		CampCageEnabled = B("CampCageEnabled", CampCageEnabled);
		CampWagonEnabled = B("CampWagonEnabled", CampWagonEnabled);
		CampCageModel = S("CampCageModel", CampCageModel);
		CampCageFallback = S("CampCageFallback", CampCageFallback);
		CampCageDist = F("CampCageDist", CampCageDist);
		CampCageAngle = F("CampCageAngle", CampCageAngle);
		CampCageRadius = F("CampCageRadius", CampCageRadius);
		CampCageCapacity = Math.Max(1, Math.Min(6, I("CampCageCapacity", CampCageCapacity)));
		CampCageSitZ = F("CampCageSitZ", CampCageSitZ);
		CampCageSitDict = S("CampCageSitDict", CampCageSitDict);
		CampCageSitAnim = S("CampCageSitAnim", CampCageSitAnim);
		CampCageSitDictAlt = S("CampCageSitDictAlt", CampCageSitDictAlt);
		CampCageSitAnimAlt = S("CampCageSitAnimAlt", CampCageSitAnimAlt);
		CampWagonModel = S("CampWagonModel", CampWagonModel);
		CampWagonDist = F("CampWagonDist", CampWagonDist);
		CampWagonAngle = F("CampWagonAngle", CampWagonAngle);
		CampWagonRadius = F("CampWagonRadius", CampWagonRadius);
		CampWagonHeadingOffset = F("CampWagonHeadingOffset", CampWagonHeadingOffset);
		CampWagonSitZ = F("CampWagonSitZ", CampWagonSitZ);
		CampWagonCapacity = Math.Max(1, Math.Min(8, I("CampWagonCapacity", CampWagonCapacity)));
		CampWagonIdleDict = S("CampWagonIdleDict", CampWagonIdleDict);
		CampWagonIdleAnim = S("CampWagonIdleAnim", CampWagonIdleAnim);
		CampShackles = B("CampShackles", CampShackles);
		CampBoundAnkles = B("CampBoundAnkles", CampBoundAnkles);
		CampCuffNatives = B("CampCuffNatives", CampCuffNatives);
		CampShackleWristL = S("CampShackleWristL", CampShackleWristL);
		CampShackleWristR = S("CampShackleWristR", CampShackleWristR);
		CampShackleAnkleL = S("CampShackleAnkleL", CampShackleAnkleL);
		CampShackleAnkleR = S("CampShackleAnkleR", CampShackleAnkleR);
		CampShackleWristBoneL = S("CampShackleWristBoneL", CampShackleWristBoneL);
		CampShackleWristBoneR = S("CampShackleWristBoneR", CampShackleWristBoneR);
		CampShackleAnkleBoneL = S("CampShackleAnkleBoneL", CampShackleAnkleBoneL);
		CampShackleAnkleBoneR = S("CampShackleAnkleBoneR", CampShackleAnkleBoneR);
		CampShackleWristLX = F("CampShackleWristLX", CampShackleWristLX);
		CampShackleWristLY = F("CampShackleWristLY", CampShackleWristLY);
		CampShackleWristLZ = F("CampShackleWristLZ", CampShackleWristLZ);
		CampShackleWristLRotX = F("CampShackleWristLRotX", CampShackleWristLRotX);
		CampShackleWristLRotY = F("CampShackleWristLRotY", CampShackleWristLRotY);
		CampShackleWristLRotZ = F("CampShackleWristLRotZ", CampShackleWristLRotZ);
		CampShackleWristRX = F("CampShackleWristRX", CampShackleWristRX);
		CampShackleWristRY = F("CampShackleWristRY", CampShackleWristRY);
		CampShackleWristRZ = F("CampShackleWristRZ", CampShackleWristRZ);
		CampShackleWristRRotX = F("CampShackleWristRRotX", CampShackleWristRRotX);
		CampShackleWristRRotY = F("CampShackleWristRRotY", CampShackleWristRRotY);
		CampShackleWristRRotZ = F("CampShackleWristRRotZ", CampShackleWristRRotZ);
		CampShackleAnkleLX = F("CampShackleAnkleLX", CampShackleAnkleLX);
		CampShackleAnkleLY = F("CampShackleAnkleLY", CampShackleAnkleLY);
		CampShackleAnkleLZ = F("CampShackleAnkleLZ", CampShackleAnkleLZ);
		CampShackleAnkleLRotX = F("CampShackleAnkleLRotX", CampShackleAnkleLRotX);
		CampShackleAnkleLRotY = F("CampShackleAnkleLRotY", CampShackleAnkleLRotY);
		CampShackleAnkleLRotZ = F("CampShackleAnkleLRotZ", CampShackleAnkleLRotZ);
		CampShackleAnkleRX = F("CampShackleAnkleRX", CampShackleAnkleRX);
		CampShackleAnkleRY = F("CampShackleAnkleRY", CampShackleAnkleRY);
		CampShackleAnkleRZ = F("CampShackleAnkleRZ", CampShackleAnkleRZ);
		CampShackleAnkleRRotX = F("CampShackleAnkleRRotX", CampShackleAnkleRRotX);
		CampShackleAnkleRRotY = F("CampShackleAnkleRRotY", CampShackleAnkleRRotY);
		CampShackleAnkleRRotZ = F("CampShackleAnkleRRotZ", CampShackleAnkleRRotZ);
		CampShackleSitDict = S("CampShackleSitDict", CampShackleSitDict);
		CampShackleSitAnim = S("CampShackleSitAnim", CampShackleSitAnim);
		CampShackleSitDictAlt = S("CampShackleSitDictAlt", CampShackleSitDictAlt);
		CampShackleSitAnimAlt = S("CampShackleSitAnimAlt", CampShackleSitAnimAlt);
		CampShackleWalkDict = S("CampShackleWalkDict", CampShackleWalkDict);
		CampShackleWalkAnim = S("CampShackleWalkAnim", CampShackleWalkAnim);
		CampShackleLocoType = S("CampShackleLocoType", CampShackleLocoType);
		CampShackleFollowDist = Math.Max(1f, F("CampShackleFollowDist", CampShackleFollowDist));
		GangEnabled = B("GangEnabled", GangEnabled);
		RecruitNemesisOnly = B("RecruitNemesisOnly", RecruitNemesisOnly);
		HonorGate = B("HonorGate", HonorGate);
		OwnInterrogate = B("OwnInterrogate", OwnInterrogate);
		UpkeepEnabled = B("UpkeepEnabled", UpkeepEnabled);
		RidingCap = Math.Max(1, Math.Min(12, I("RidingCap", RidingCap)));
		HonorGlobal = I("HonorGlobal", HonorGlobal);
		HonorLowAt = I("HonorLowAt", HonorLowAt);
		HonorHighAt = I("HonorHighAt", HonorHighAt);
		OverCapPenalty = Math.Max(0, I("OverCapPenalty", OverCapPenalty));
		RenownKill = I("RenownKill", RenownKill);
		RenownNamedKill = I("RenownNamedKill", RenownNamedKill);
		RenownCamp = I("RenownCamp", RenownCamp);
		RenownTreasury = I("RenownTreasury", RenownTreasury);
		RenownTakeover = I("RenownTakeover", RenownTakeover);
		RenownLost = I("RenownLost", RenownLost);
		RenownCollect = I("RenownCollect", RenownCollect);
		RenownHostage = I("RenownHostage", RenownHostage);
		RenownExecute = I("RenownExecute", RenownExecute);
		RenownRecruit = I("RenownRecruit", RenownRecruit);
		RenownFallPct = Math.Max(0, Math.Min(100, I("RenownFallPct", RenownFallPct)));
		UpkeepBaseDollars = Math.Max(0, I("UpkeepBaseDollars", UpkeepBaseDollars));
		XpPerKill = I("XpPerKill", XpPerKill);
		XpPerNamedKill = I("XpPerNamedKill", XpPerNamedKill);
		XpPerDayRiding = I("XpPerDayRiding", XpPerDayRiding);
		XpPerLevel = Math.Max(10, I("XpPerLevel", XpPerLevel));
		FavoursEnabled = B("FavoursEnabled", FavoursEnabled);
		FavourAskRadius = Math.Max(1.5f, F("FavourAskRadius", FavourAskRadius));
		FavourSpawnRadius = Math.Max(60f, F("FavourSpawnRadius", FavourSpawnRadius));
		FavourDespawnRadius = Math.Max(FavourSpawnRadius + 60f, F("FavourDespawnRadius", FavourDespawnRadius));
		FavourFarMin = F("FavourFarMin", FavourFarMin);
		FavourFarMax = Math.Max(FavourFarMin + 10f, F("FavourFarMax", FavourFarMax));
		FavourNearMin = F("FavourNearMin", FavourNearMin);
		FavourNearMax = Math.Max(FavourNearMin + 5f, F("FavourNearMax", FavourNearMax));
		FavourChancePct = Math.Max(0, Math.Min(100, I("FavourChancePct", FavourChancePct)));
		FavourMaxPerDay = Math.Max(0, I("FavourMaxPerDay", FavourMaxPerDay));
		FavourMinGapMin = Math.Max(0, I("FavourMinGapMin", FavourMinGapMin));
		FavourDistrictCooldownHours = Math.Max(0, I("FavourDistrictCooldownHours", FavourDistrictCooldownHours));
		FavourExpireHours = Math.Max(2, I("FavourExpireHours", FavourExpireHours));
		FavourHoldMs = Math.Max(250, Math.Min(3000, I("FavourHoldMs", FavourHoldMs)));
		FavourNemesisOnly = B("FavourNemesisOnly", FavourNemesisOnly);
		FavourBlips = B("FavourBlips", FavourBlips);
		string ft = S("FavourTestKey", "Ctrl+F4");
		try
		{
			if (string.IsNullOrWhiteSpace(ft) || ft.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				FavourTestKey = Keys.None;
			}
			else
			{
				FavourTestCtrl = ft.IndexOf("ctrl", StringComparison.OrdinalIgnoreCase) >= 0;
				FavourTestShift = ft.IndexOf("shift", StringComparison.OrdinalIgnoreCase) >= 0;
				if (Enum.TryParse<Keys>(ft.Substring(ft.LastIndexOf('+') + 1).Trim(), ignoreCase: true, out var fk))
				{
					FavourTestKey = fk;
				}
			}
		}
		catch
		{
		}
		RespectCharity = I("RespectCharity", RespectCharity);
		RespectJustice = I("RespectJustice", RespectJustice);
		RespectJusticeAliveBonus = I("RespectJusticeAliveBonus", RespectJusticeAliveBonus);
		RespectScare = I("RespectScare", RespectScare);
		RespectHorse = I("RespectHorse", RespectHorse);
		RespectVolunteer = I("RespectVolunteer", RespectVolunteer);
		RespectDecline = I("RespectDecline", RespectDecline);
		RespectExpire = I("RespectExpire", RespectExpire);
		RespectBotched = I("RespectBotched", RespectBotched);
		RespectKillLocal = I("RespectKillLocal", RespectKillLocal);
		RespectHurtLocal = I("RespectHurtLocal", RespectHurtLocal);
		RespectRobLocal = I("RespectRobLocal", RespectRobLocal);
		RespectHoldupLocal = I("RespectHoldupLocal", RespectHoldupLocal);
		RespectThreat = I("RespectThreat", RespectThreat);
		RespectMsgCooldownSec = Math.Max(0, I("RespectMsgCooldownSec", RespectMsgCooldownSec));
		RenownFavour = I("RenownFavour", RenownFavour);
		FavourGroundGain = F("FavourGroundGain", FavourGroundGain);
		RespectCreepPerDay = F("RespectCreepPerDay", RespectCreepPerDay);
		RespectStationedBonus = F("RespectStationedBonus", RespectStationedBonus);
		RespectDealDiv = Math.Max(1, I("RespectDealDiv", RespectDealDiv));
		RespectThreatDiv = Math.Max(1, I("RespectThreatDiv", RespectThreatDiv));
		RespectRateDiv = Math.Max(1, I("RespectRateDiv", RespectRateDiv));
		RespectRecruitDiv = Math.Max(1, I("RespectRecruitDiv", RespectRecruitDiv));
		RespectVolunteerAt = I("RespectVolunteerAt", RespectVolunteerAt);
		VolunteerChancePct = Math.Max(0, Math.Min(100, I("VolunteerChancePct", VolunteerChancePct)));
		VolunteerMaxPerDay = Math.Max(0, I("VolunteerMaxPerDay", VolunteerMaxPerDay));
		DistrictBlips = B("DistrictBlips", DistrictBlips);
		DistrictBlipsAll = B("DistrictBlipsAll", DistrictBlipsAll);
		DistrictBlipRadius = Math.Max(50f, Math.Min(1500f, F("DistrictBlipRadius", DistrictBlipRadius)));
		PostsEnabled = B("PostsEnabled", PostsEnabled);
		PostAutoTalkOnTie = B("PostAutoTalkOnTie", PostAutoTalkOnTie);
		PostSpawnRadius = Math.Max(80f, F("PostSpawnRadius", PostSpawnRadius));
		PostDespawnRadius = Math.Max(PostSpawnRadius + 50f, F("PostDespawnRadius", PostDespawnRadius));
		PostPerShare = Math.Max(0f, F("PostPerShare", PostPerShare));
		PostCollectorGain = F("PostCollectorGain", PostCollectorGain);
		PostMaxPerTown = Math.Max(0, Math.Min(8, I("PostMaxPerTown", PostMaxPerTown)));
		PostMinShare = Math.Max(1, I("PostMinShare", PostMinShare));
		PostRespawnHours = Math.Max(0, I("PostRespawnHours", PostRespawnHours));
		PostTroublePct = Math.Max(0, Math.Min(50, I("PostTroublePct", PostTroublePct)));
		PostHelpPct = Math.Max(0, Math.Min(50, I("PostHelpPct", PostHelpPct)));
		PushScenesEnabled = B("PushScenesEnabled", PushScenesEnabled);
		PostForce = B("PostForce", PostForce);
		PostForceGang = (S("PostForceGang", PostForceGang) ?? "").Trim();
		PushSceneDays = Math.Max(1, I("PushSceneDays", PushSceneDays));
		PushCutPct = Math.Max(0, Math.Min(100, I("PushCutPct", PushCutPct)));
		PushCutDays = Math.Max(1, I("PushCutDays", PushCutDays));
		PushLookSec = Math.Max(10, I("PushLookSec", PushLookSec));
		PushRaidRadius = Math.Max(50f, F("PushRaidRadius", PushRaidRadius));
		Load073();
		Load074();
		Load075();
		Load077();
		Load079();
		Load0710();
		Load8e();
		string pk = S("PushTestKey", "Ctrl+F5");
		try
		{
			if (string.IsNullOrWhiteSpace(pk) || pk.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				PushTestKey = Keys.None;
			}
			else
			{
				PushTestCtrl = pk.IndexOf("ctrl", StringComparison.OrdinalIgnoreCase) >= 0;
				PushTestShift = pk.IndexOf("shift", StringComparison.OrdinalIgnoreCase) >= 0;
				if (Enum.TryParse<Keys>(pk.Substring(pk.LastIndexOf('+') + 1).Trim(), ignoreCase: true, out var pkk))
				{
					PushTestKey = pkk;
				}
			}
		}
		catch
		{
		}
		CharityMin = Math.Max(1, I("CharityMin", CharityMin));
		CharityMax = Math.Max(CharityMin, I("CharityMax", CharityMax));
		if (GangEnabled)
		{
			PosseCap = Math.Max(PosseCap, RidingCap);
		}
		string[][] array = new string[11][]
		{
			new string[3] { "odriscoll", "G_M_M_UNIDUSTER_01", "O'Driscolls" },
			new string[3] { "lemoyneraiders", "G_M_Y_UNIEXCONFEDS_01", "Lemoyne Raiders" },
			new string[3] { "murfree", "G_M_M_UNIINBRED_01", "Murfree Brood" },
			new string[3] { "skinners", "G_M_M_UNIMOUNTAINMEN_01", "Skinner Brothers" },
			new string[3] { "laramie", "G_M_M_UNIRANCHERS_01", "Laramie Gang" },
			new string[3] { "delobo", "G_M_M_UNIBANDITOS_01", "Del Lobos" },
			new string[3] { "nightfolk", "G_M_M_UNISWAMP_01", "Night Folk" },
			new string[3] { "bronte", "G_M_M_UNIBRONTEGOONS_01", "Bronte's men" },
			new string[3] { "klan", "G_M_M_UNICRIMINALS_01", "the Klan" },
			new string[3] { "army", "S_M_M_ARMY_01", "the Army" },
			new string[3] { "wapiti", "", "the Wapiti" }
		};
		foreach (string[] d in array)
		{
			if (!FactionModels.ContainsKey(d[0]))
			{
				FactionModels[d[0]] = d[1];
			}
			if (!FactionNames.ContainsKey(d[0]))
			{
				FactionNames[d[0]] = d[2];
			}
		}
	}

	public string FactionName(string f)
	{
		if (string.IsNullOrEmpty(f))
		{
			return "nobody";
		}
		string i;
		string n2 = (FactionNames.TryGetValue(f, out i) ? i : f);
		if (n2 != null && n2.StartsWith("the ", StringComparison.OrdinalIgnoreCase))
		{
			n2 = n2.Substring(4);
		}
		return n2;
	}

	private static bool IsF(string c)
	{
		string s = (c ?? "").Trim().ToUpperInvariant();
		switch (s)
		{
		default:
			return s == "INPUT_STOP_LEADING_ANIMAL";
		case "INPUT_CONTEXT_B":
		case "INPUT_MELEE_ATTACK":
		case "INPUT_MELEE_GRAPPLE":
			return true;
		}
	}

	private void Load0710()
	{
		RecruitWhyTop = Math.Max(1, Math.Min(6, I("RecruitWhyTop", RecruitWhyTop)));
		AlwaysKeepWeapons = S("AlwaysKeepWeapons", AlwaysKeepWeapons);
		AlwaysKeepFallbacks = S("AlwaysKeepFallbacks", AlwaysKeepFallbacks);
		KeepCheckMs = Math.Max(2000, I("KeepCheckMs", KeepCheckMs));
		KeepMaxTries = Math.Max(1, I("KeepMaxTries", KeepMaxTries));
		HideForNemesisUi = B("HideForNemesisUi", HideForNemesisUi);
		NemesisUiGraceMs = Math.Max(0, Math.Min(5000, I("NemesisUiGraceMs", NemesisUiGraceMs)));
		NemesisUi.GraceMs = NemesisUiGraceMs;
		PersonActControl = S("PersonActControl", PersonActControl);
		FixerWordFallbackControl = S("FixerWordFallbackControl", FixerWordFallbackControl);
		PromptReleaseMs = Math.Max(0, Math.Min(2000, I("PromptReleaseMs", PromptReleaseMs)));
		PersonStickyMs = Math.Max(0, Math.Min(3000, I("PersonStickyMs", PersonStickyMs)));
		PanelBeatsSoftTarget = B("PanelBeatsSoftTarget", PanelBeatsSoftTarget);
		TextPinGeneration = Math.Max(200, I("TextPinGeneration", TextPinGeneration));
		FollowRunAtM = Math.Max(3f, F("FollowRunAtM", FollowRunAtM));
		FollowWalkSpeed = Math.Max(1f, F("FollowWalkSpeed", FollowWalkSpeed));
		FollowRunSpeed = Math.Max(FollowWalkSpeed, F("FollowRunSpeed", FollowRunSpeed));
		FollowStopM = Math.Max(1f, F("FollowStopM", FollowStopM));
		FollowRecheckMs = Math.Max(500, I("FollowRecheckMs", FollowRecheckMs));
		FollowStuckChecks = Math.Max(1, I("FollowStuckChecks", FollowStuckChecks));
		FollowStuckSpeed = Math.Max(0.05f, F("FollowStuckSpeed", FollowStuckSpeed));
		FollowCatchUpM = Math.Max(30f, F("FollowCatchUpM", FollowCatchUpM));
		FollowCatchUpToM = Math.Max(10f, Math.Min(FollowCatchUpM - 10f, F("FollowCatchUpToM", FollowCatchUpToM)));
		FollowBlockEventsBeyondM = Math.Max(0f, F("FollowBlockEventsBeyondM", FollowBlockEventsBeyondM));
		NemesisNameClaim = B("NemesisNameClaim", NemesisNameClaim);
		NameClaimMs = Math.Max(500, I("NameClaimMs", NameClaimMs));
		if (IsH(FixerWordControl))
		{
			FixerWordControl = FixerWordFallbackControl;
		}
		if (IsH(PersonActControl))
		{
			PersonActControl = "INPUT_CONTEXT_X";
		}
		if (IsH(ParleyTalkControl))
		{
			ParleyTalkControl = "INPUT_INTERACT_OPTION1";
		}
		if (IsF(Slot3Control))
		{
			Slot3Control = "INPUT_OPEN_JOURNAL";
		}
		HeadcountM = Math.Max(30f, Math.Min(600f, F("HeadcountM", HeadcountM)));
		WhistleCallsMen = B("WhistleCallsMen", WhistleCallsMen);
		WhistleCallsPosted = B("WhistleCallsPosted", WhistleCallsPosted);
		WhistleHearM = Math.Max(20f, Math.Min(1000f, F("WhistleHearM", WhistleHearM)));
		WhistleGapMs = Math.Max(300, I("WhistleGapMs", WhistleGapMs));
		LoadPatrol();
	}

	private static bool IsH(string c)
	{
		string s = (c ?? "").Trim().ToUpperInvariant();
		if (!(s == "INPUT_INTERACT_OPTION2") && !(s == "INPUT_WHISTLE"))
		{
			return s == "INPUT_WHISTLE_HORSEBACK";
		}
		return true;
	}

	private void Load073()
	{
		OnSightEnabled = B("OnSightEnabled", OnSightEnabled);
		OnSightRaidDays = Math.Max(1, I("OnSightRaidDays", OnSightRaidDays));
		OnSightNamedDays = Math.Max(1, I("OnSightNamedDays", OnSightNamedDays));
		OnSightRange = Math.Max(8f, F("OnSightRange", OnSightRange));
		TurnEnabled = B("TurnEnabled", TurnEnabled);
		TurnWeekMinutes = Math.Max(60, I("TurnWeekMinutes", TurnWeekMinutes));
		TurnBaseChance = Math.Max(0, Math.Min(90, I("TurnBaseChance", TurnBaseChance)));
		TurnLieutenantChance = Math.Max(0, Math.Min(50, I("TurnLieutenantChance", TurnLieutenantChance)));
		TurnPayBonusCap = Math.Max(0, I("TurnPayBonusCap", TurnPayBonusCap));
		TurnInterrogateBonus = Math.Max(0, I("TurnInterrogateBonus", TurnInterrogateBonus));
		TurnSpareBonus = Math.Max(0, I("TurnSpareBonus", TurnSpareBonus));
		TurnStartLoyalty = Math.Max(1, Math.Min(60, I("TurnStartLoyalty", TurnStartLoyalty)));
		TreatSelfHarmScale = Math.Max(0f, Math.Min(1f, F("TreatSelfHarmScale", TreatSelfHarmScale)));
		TreatMemberLoyalty = Math.Max(0, I("TreatMemberLoyalty", TreatMemberLoyalty));
		TreatRespect = Math.Max(0, I("TreatRespect", TreatRespect));
		TreatBleedLoyalty = B("TreatBleedLoyalty", TreatBleedLoyalty);
	}

	private void Load07355()
	{
		ProtectTieAll = B("Posse.ProtectTieAll", d: true);
		PreBulletHold = B("Posse.PreBulletHold", d: true);
		CrewSideArrest = B("CrewHostages.CrewSideArrest", d: true);
	}

	private void Load07356()
	{
		AutoTieAll = B("Posse.AutoTieAll", d: true);
		AutoTieQuietMs = Math.Max(2000, Math.Min(60000, I("Posse.AutoTieQuietMs", 6000)));
		TransportAlwaysShow = B("Transport.AlwaysShow", d: true);
		Load07357();
	}

	private void Load07357()
	{
		KeepTestRidersInMission = B("Posse.KeepTestRidersInMission", d: true);
		MissionPosse.Enabled = KeepTestRidersInMission;
		Load07358();
	}

	private void Load07358()
	{
		RoeEnabled = B("Roe.Enabled", d: true);
		RoeReasons = B("Roe.Reasons", d: true);
		Roe.Enabled = RoeEnabled;
		Roe.Reasons = RoeReasons;
		Load07360();
		Load07430();
		LoadArmedSpare95();
		Load07361();
		Load07362();
		Load07363();
	}

	private void Load07363()
	{
		RoeNamesEnabled = B("Roe.Names", d: true);
		RoeNames.Enabled = RoeNamesEnabled;
		Load07364();
	}

	private void Load07364()
	{
		PoleShiftEnabled = B("PoleShift.Enabled", d: true);
		PoleShift.Enabled = PoleShiftEnabled;
		PoleShiftRight = PoleShift.ClampRight(F("PoleShift.Right", 0.7f));
		PoleShift.Right = PoleShiftRight;
		Load07365();
	}

	private void Load07365()
	{
		CrewDownedCareEnabled = B("CrewDownedCare.Enabled", d: true);
		DownedCare.Enabled = CrewDownedCareEnabled;
		DownedCare.DownedRetryMs = DownedCare.ClampRetry(I("CrewDownedCare.RetrySec", 15) * 1000);
		Load07366();
	}

	private void Load07366()
	{
		DownedCheckEnabled = B("DownedCheck.Enabled", d: true);
		DownedCheck.Enabled = DownedCheckEnabled;
		DownedCheck.IntervalMs = DownedCheck.ClampInterval(I("DownedCheck.IntervalSec", 30) * 1000);
		DownedCheck.SafeM = DownedCheck.ClampSafe(F("DownedCheck.SafeM", 25f));
		Load07367();
	}

	private void Load07367()
	{
		PostFightGateEnabled = B("PostFightGate.Enabled", d: true);
		PostFightGate.Enabled = PostFightGateEnabled;
		Load07368();
		PostFightGate.MaxWaitMs = PostFightGate.ClampWait(I("PostFightGate.MaxWaitSec", 25) * 1000);
	}

	private void Load07368()
	{
		CrewLabel.Enabled = B("CrewLabel.Enabled", d: true);
		Load07369();
	}

	private void Load07369()
	{
		PostFightCheck.Enabled = B("PostFightCheck.Enabled", d: true);
		PostFightCheck.DelayMs = PostFightCheck.ClampDelay(I("PostFightCheck.DelaySec", 5) * 1000);
		PostFightCheck.RepeatMs = PostFightCheck.ClampRepeat(I("PostFightCheck.RepeatSec", 10) * 1000);
		PostFightCheck.DurationMs = PostFightCheck.ClampDuration(I("PostFightCheck.DurationSec", 180) * 1000);
		Load07370();
	}

	private void Load074()
	{
		ParleyEnabled = B("ParleyEnabled", ParleyEnabled);
		ParleyRange = Math.Max(1.5f, F("ParleyRange", ParleyRange));
		ParleyHoldMs = Math.Max(200, Math.Min(2000, I("ParleyHoldMs", ParleyHoldMs)));
		TributeBaseDollars = Math.Max(0, I("TributeBaseDollars", TributeBaseDollars));
		TributeShareCoef = Math.Max(0f, F("TributeShareCoef", TributeShareCoef));
		TributeGrudgeCoef = Math.Max(0f, F("TributeGrudgeCoef", TributeGrudgeCoef));
		TributeRenownDiscount = Math.Max(0f, F("TributeRenownDiscount", TributeRenownDiscount));
		TributeRespect = Math.Max(0, I("TributeRespect", TributeRespect));
		TributeOnSightCutDays = Math.Max(0, I("TributeOnSightCutDays", TributeOnSightCutDays));
		TruceBaseChance = Math.Max(0, Math.Min(90, I("TruceBaseChance", TruceBaseChance)));
		TruceCowardBonus = Math.Max(0, I("TruceCowardBonus", TruceCowardBonus));
		TruceBravePenalty = Math.Max(0, I("TruceBravePenalty", TruceBravePenalty));
		TruceLoyaltyCoef = Math.Max(0f, F("TruceLoyaltyCoef", TruceLoyaltyCoef));
		TruceGrudgeCoef = Math.Max(0f, F("TruceGrudgeCoef", TruceGrudgeCoef));
		TruceRenownCoef = Math.Max(0f, F("TruceRenownCoef", TruceRenownCoef));
		TruceRespect = Math.Max(0, I("TruceRespect", TruceRespect));
		TruceHostileBase = Math.Max(0, Math.Min(90, I("TruceHostileBase", TruceHostileBase)));
		TruceHostileGrudgeCoef = Math.Max(0f, F("TruceHostileGrudgeCoef", TruceHostileGrudgeCoef));
		ParleyJobLoyaltyMax = Math.Max(1, Math.Min(80, I("ParleyJobLoyaltyMax", ParleyJobLoyaltyMax)));
		ParleyGangPayDollars = Math.Max(0, I("ParleyGangPayDollars", ParleyGangPayDollars));
		ParleyJobPayDollars = Math.Max(0, I("ParleyJobPayDollars", ParleyJobPayDollars));
		ParleyOutbidRatio = Math.Max(0.5f, F("ParleyOutbidRatio", ParleyOutbidRatio));
		ParleyJobPayCents = Math.Max(0, I("ParleyJobPayCents", ParleyJobPayCents));
	}

	private void Load075()
	{
		WarRespectHit = Math.Max(0, I("WarRespectHit", WarRespectHit));
	}

	private void Load077()
	{
		SeedOwners = B("SeedOwners", SeedOwners);
		ParleyWar = B("ParleyWar", ParleyWar);
		foreach (KeyValuePair<string, string> kv in _v)
		{
			if (kv.Key.StartsWith("Seed.", StringComparison.OrdinalIgnoreCase) && kv.Key.Length > 5)
			{
				Seed[kv.Key.Substring(5)] = kv.Value;
			}
		}
	}

	private void Load079()
	{
		ParleyTalkControl = S("ParleyTalkControl", ParleyTalkControl);
		SeedReapplyV2 = B("SeedReapplyV2", SeedReapplyV2);
		SeedGuard = B("SeedGuard", SeedGuard);
		SeedSettleMs = Math.Max(5000, I("SeedSettleMs", SeedSettleMs));
		MemberBlipStyle = S("MemberBlipStyle", MemberBlipStyle);
		MemberBlipModifier = S("MemberBlipModifier", MemberBlipModifier);
		PostedBlips = B("PostedBlips", PostedBlips);
		PostedSpawnM = Math.Max(60f, F("PostedSpawnM", PostedSpawnM));
		PostedDespawnM = Math.Max(PostedSpawnM + 40f, F("PostedDespawnM", PostedDespawnM));
		PostedGuardRadius = Math.Max(2f, F("PostedGuardRadius", PostedGuardRadius));
		CallSpawnMin = Math.Max(10f, F("CallSpawnMin", CallSpawnMin));
		CallSpawnMax = Math.Max(CallSpawnMin + 5f, F("CallSpawnMax", CallSpawnMax));
		CallComingTimeoutMs = Math.Max(5000, I("CallComingTimeoutMs", CallComingTimeoutMs));
		RecruitAnyCaptive = B("RecruitAnyCaptive", RecruitAnyCaptive);
		RecruitHogtied = B("RecruitHogtied", RecruitHogtied);
		RecruitStrangerMod = I("RecruitStrangerMod", RecruitStrangerMod);
		RecruitTiedMod = I("RecruitTiedMod", RecruitTiedMod);
		RecruitHeldUpMod = I("RecruitHeldUpMod", RecruitHeldUpMod);
		RecruitHostageMod = I("RecruitHostageMod", RecruitHostageMod);
		FixerEnabled = B("FixerEnabled", FixerEnabled);
		FixerPerDay = Math.Max(0, I("FixerPerDay", FixerPerDay));
		FixerHatedAt = I("FixerHatedAt", FixerHatedAt);
		FixerTownRadius = Math.Max(40f, F("FixerTownRadius", FixerTownRadius));
		FixerRange = Math.Max(1.5f, F("FixerRange", FixerRange));
		FixerKinds = S("FixerKinds", FixerKinds);
		FixerWorkControl = S("FixerWorkControl", FixerWorkControl);
		FixerWordControl = S("FixerWordControl", FixerWordControl);
		FixerBartenderModels = S("FixerBartenderModels", FixerBartenderModels);
		LeadBlips = B("LeadBlips", LeadBlips);
		LeadAreaRadius = Math.Max(30f, F("LeadAreaRadius", LeadAreaRadius));
		TrackArriveM = Math.Max(10f, F("TrackArriveM", TrackArriveM));
		TrackColor = S("TrackColor", TrackColor);
		AftermathBlips = B("AftermathBlips", AftermathBlips);
		AftermathBlipMax = Math.Max(0, Math.Min(20, I("AftermathBlipMax", AftermathBlipMax)));
		AftermathBlipRange = Math.Max(200f, F("AftermathBlipRange", AftermathBlipRange));
		AftermathHandOffM = Math.Max(0f, F("AftermathHandOffM", AftermathHandOffM));
		AftermathBlipRadius = Math.Max(15f, F("AftermathBlipRadius", AftermathBlipRadius));
	}

	private void Load8e()
	{
		RecruitScore.Weights w = new RecruitScore.Weights();
		w.Threshold = I("RecruitThreshold", w.Threshold);
		w.BaseOffset = I("RecruitBaseChance", 40) - 40 + I("RecruitBaseOffset", 0);
		w.LikeWeight = F("RecruitLikeWeight", w.LikeWeight);
		w.FearWeight = F("RecruitFearWeight", w.FearWeight);
		w.GrudgeWeight = F("RecruitGrudgeWeight", w.GrudgeWeight);
		w.RivalGangMalus = I("RecruitRivalGangMalus", w.RivalGangMalus);
		w.PerOwnedDistrict = I("RecruitPerOwnedDistrict", w.PerOwnedDistrict);
		w.PerRenownTier = I("RecruitPerRenownTier", I("RideAskPerTier", w.PerRenownTier));
		w.StrangerMalus = I("RecruitStrangerMalus", w.StrangerMalus);
		w.WritheBonus = I("RecruitWritheBonus", w.WritheBonus);
		w.PrisonerAskBonus = I("RecruitPrisonerAskBonus", w.PrisonerAskBonus);
		w.BraveMod = I("RecruitBraveMod", w.BraveMod);
		w.PerDollar = F("RecruitPerDollar", F("RideAskPerDollar", w.PerDollar));
		w.MoneyMax = I("RecruitMoneyMax", I("RideAskMoneyMax", w.MoneyMax));
		Rec = w;
		RecruitFreshWaitMs = Math.Max(0, Math.Min(10000, I("RecruitFreshWaitMs", RecruitFreshWaitMs)));
	}

	private void LoadAuditFix()
	{
		AuditUnstickOnlyReleased = B("AuditUnstickOnlyReleased", AuditUnstickOnlyReleased);
		AuditShopDoorHold = B("AuditShopDoorHold", AuditShopDoorHold);
		ShopHub = B("ShopHub", ShopHub);
		PersonHideOnDowned = B("PersonHideOnDowned", PersonHideOnDowned);
		ShopHubRadius = Math.Max(1f, Math.Min(6f, F("ShopHubRadius", ShopHubRadius)));
		NumpadKeys = B("NumpadKeys", NumpadKeys);
		NumpadLabels = B("NumpadLabels", NumpadLabels);
		NumMain = S("NumMain", NumMain);
		NumSecond = S("NumSecond", NumSecond);
		NumThird = S("NumThird", NumThird);
		NumFourth = S("NumFourth", NumFourth);
		NumMore = S("NumMore", NumMore);
		NumExtra = S("NumExtra", NumExtra);
		TellNemesisDeaths = B("TellNemesisDeaths", TellNemesisDeaths);
		StarterKit = B("StarterKit", StarterKit);
		StarterKitCents = Math.Max(0, Math.Min(100000, I("StarterKitCents", StarterKitCents)));
		Slot1Control = U(Slot1Control, "INPUT_INTERACT_OPTION1");
		Slot2Control = U(Slot2Control, "INPUT_CONTEXT_X");
		Slot3Control = U(Slot3Control, "INPUT_OPEN_JOURNAL");
		Slot4Control = U(Slot4Control, "INPUT_CONTEXT_A");
		RecruitControl = U(RecruitControl, "INPUT_INTERACT_LOCKON_A");
		MemberOrderControl = U(MemberOrderControl, "INPUT_INTERACT_OPTION1");
		MemberHomeControl = U(MemberHomeControl, "INPUT_INTERACT_LOCKON_A");
		PromptPageControl = U(PromptPageControl, "INPUT_PROMPT_PAGE_NEXT");
		FixerWorkControl = U(FixerWorkControl, "INPUT_INTERACT_OPTION1");
		FixerWordControl = U(FixerWordControl, "INPUT_INTERACT_OPTION2");
		ParleyTalkControl = U(ParleyTalkControl, "INPUT_INTERACT_OPTION1");
		PersonActControl = U(PersonActControl, "INPUT_CONTEXT_X");
		FixerWordFallbackControl = U(FixerWordFallbackControl, "INPUT_CONTEXT_X");
		RideAskControl = U(RideAskControl, "INPUT_CONTEXT_X");
		RideTapControl = U(RideTapControl, "INPUT_AIM_IN_AIR");
		ShackleControl = U(ShackleControl, "INPUT_CONTEXT_A");
		string U(string v, string d)
		{
			if (v != null && v.Trim().StartsWith("NUM", StringComparison.OrdinalIgnoreCase))
			{
				NumpadReset++;
				return d;
			}
			return v;
		}
	}

	private void LoadHealCancelCrewMedic()
	{
		CrewMedicCancelRule.Enabled = B("HealCancel.CrewMedic", CrewMedicCancelRule.Enabled);
	}

	static Config()
	{
		Sec1201 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"LawInFight", "DeadStayDead", "PatrolLog", "KillWeapon", "SnapLog", "Grave", "GraveAtCamp", "GangGunLabel", "WordNames", "LockOnFallback",
			"HandHint", "MedicWords", "DistrictsPanel", "ChestRows", "LawBroken", "CampMessage", "Call", "Posse", "F3", "Menu",
			"Talk", "RangeRaise", "PostFightCheck", "WitnessReact", "BleedFirst", "SpareUnarmed", "TieDiag", "AnyMeans", "SurrenderGuard"
		};
		SentryDefaults = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["heartlands"] = "Saloon porch:-307.7,802.9,119.0|Bank corner:-308.0,778.0,118.7|General store:-322.2,803.5,117.9|Station:-173.9,636.6,114.1",
			["scarlett_meadows"] = "Saloon porch:1349.4,-1376.5,80.5|Bank corner:1294.1,-1303.1,77.0|General store:1328.2,-1293.2,77.0|Station:1231.4,-1294.7,76.9",
			["great_plains"] = "Saloon porch:-814.1,-1318.7,43.7|Bank corner:-813.2,-1277.6,43.7|General store:-785.3,-1323.8,44.9|Station:-875.1,-1328.4,43.9?",
			["big_valley"] = "General store:-1789.7,-387.9,160.3|Main street:-1800.0,-370.0,162.0?",
			["bayou_nwa"] = "Saloon porch:2632.0,-1224.2,53.4|Bank corner:2644.1,-1292.2,52.3|General store:2824.9,-1319.7,46.8|Station:2742.7,-1397.1,46.2"
		};
		SheriffDefaults = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["heartlands"] = "-278.2,807.0,119.4",
			["scarlett_meadows"] = "1359.6,-1301.5,77.8",
			["great_plains"] = "-761.4,-1269.3,44.1",
			["big_valley"] = "-1809.9,-349.5,164.7",
			["bayou_nwa"] = "2519.4,-1309.5,49.0"
		};
		Sec1201.Add("Diplomacy");
		Sec1201.Add("Camps");
	}

	private void LoadDip07425()
	{
		Dip07425.Tab = B("Diplomacy.Tab", d: true);
		Dip07425.HideNumbers = B("Diplomacy.HideNumbers", d: true);
		Dip07425.BloodBelow = F("Diplomacy.BloodBelow", -70f);
		Dip07425.HostileBelow = F("Diplomacy.HostileBelow", -40f);
		Dip07425.WaryBelow = F("Diplomacy.WaryBelow", -10f);
		Dip07425.ToleratedAt = F("Diplomacy.ToleratedAt", 15f);
		Dip07425.FriendlyAt = F("Diplomacy.FriendlyAt", 35f);
		Dip07425.TrustedAt = F("Diplomacy.TrustedAt", 60f);
		if (!Dip07425.CutsOk())
		{
			try
			{
				Log.Info("[DIPLOMACY] band cut-points out of order in Outfit.ini - defaults used");
			}
			catch
			{
			}
			Dip07425.ResetCuts();
		}
		try
		{
			Log.Info(Dip07425.CfgLine());
		}
		catch
		{
		}
	}

	private void LoadDip07426()
	{
		DipSrc07426.Sources = B("Diplomacy.Sources", d: true);
		DipSrc07426.SelfDefenseRule = B("Diplomacy.SelfDefenseRule", d: true);
		DipSrc07426.AimCountsAsHostile = B("Diplomacy.AimCountsAsHostile", d: true);
		DipSrc07426.AimFallbackFacing = B("Diplomacy.AimFallbackFacing", d: false);
		DipSrc07426.KillDown = Math.Max(0f, F("Diplomacy.KillDown", 5f));
		DipSrc07426.HostageDown = Math.Max(0f, F("Diplomacy.HostageDown", 4f));
		DipSrc07426.HoldupDown = Math.Max(0f, F("Diplomacy.HoldupDown", 3f));
		DipSrc07426.GrabDown = Math.Max(0f, F("Diplomacy.GrabDown", 2f));
		DipSrc07426.TreasuryDown = Math.Max(0f, F("Diplomacy.TreasuryDown", 10f));
		DipSrc07426.RivalKillUp = Math.Max(0f, F("Diplomacy.RivalKillUp", 1.5f));
		DipSrc07426.RivalDayCap = Math.Max(0f, F("Diplomacy.RivalDayCap", 6f));
		DipSrc07426.UnknownMult = Math.Max(0f, Math.Min(1f, F("Diplomacy.UnknownMult", 0.5f)));
		DipSrc07426.WordDelayGameMin = Math.Max(0, I("Diplomacy.WordDelayGameMin", 60));
		DipSrc07426.AimM = Math.Max(3f, Math.Min(60f, F("Diplomacy.AimM", 25f)));
		DipSrc07426.AimFacingDeg = Math.Max(5f, Math.Min(90f, F("Diplomacy.AimFacingDeg", 35f)));
		try
		{
			Log.Info(DipSrc07426.CfgLine());
		}
		catch
		{
		}
	}

	private void Load316()
	{
		GoCampEnabled = B("GoCamp.Enabled", GoCampEnabled);
		GoCampCarry = B("GoCamp.Carry", GoCampCarry);
		GoCampUseHorse = B("GoCamp.UseHorse", GoCampUseHorse);
		GoCampRangeM = Math.Max(5f, Math.Min(80f, F("GoCamp.RangeM", GoCampRangeM)));
		GoCampArriveM = Math.Max(6f, Math.Min(40f, F("GoCamp.ArriveM", GoCampArriveM)));
		GoCampPaperM = Math.Max(80f, Math.Min(400f, F("GoCamp.PaperM", GoCampPaperM)));
		GoCampDropM = Math.Max(2f, Math.Min(15f, F("GoCamp.DropM", GoCampDropM)));
		GoCampReachMs = Math.Max(8000, Math.Min(60000, I("GoCamp.ReachMs", GoCampReachMs)));
		GoCampPickupMs = Math.Max(3000, Math.Min(20000, I("GoCamp.PickupMs", GoCampPickupMs)));
		GoCampTripMs = Math.Max(60000, Math.Min(3600000, I("GoCamp.TripMs", GoCampTripMs)));
	}

	private void LoadGoon0748()
	{
		GoonSquad = B("GoonSquad", GoonSquad);
		GoonSquadMin = Math.Max(1, Math.Min(8, I("GoonSquadMin", GoonSquadMin)));
		GoonSquadMax = Math.Max(GoonSquadMin, Math.Min(8, I("GoonSquadMax", GoonSquadMax)));
		CampCashBus = B("CampCashBus", CampCashBus);
	}

	private void LoadGuardian()
	{
		Guardian = B("Guardian", Guardian);
		GuardianEveryMs = Math.Max(2000, Math.Min(5000, I("GuardianEveryMs", GuardianEveryMs)));
		GuardianRadius = Math.Max(5f, Math.Min(150f, F("GuardianRadius", GuardianRadius)));
		GuardianRepeatSec = Math.Max(10, Math.Min(3600, I("GuardianRepeatSec", GuardianRepeatSec)));
	}

	private void LoadHeadsUp()
	{
		HeadsUp = B("HeadsUp", HeadsUp);
		HeadsUpScan = B("HeadsUpScan", HeadsUpScan);
		HeadsUpCooldownMs = Math.Max(10000, I("HeadsUpCooldownMs", HeadsUpCooldownMs));
		HeadsUpGapMs = Math.Max(1000, I("HeadsUpGapMs", HeadsUpGapMs));
		HeadsUpShowMs = Math.Max(2000, Math.Min(20000, I("HeadsUpShowMs", HeadsUpShowMs)));
		HeadsUpScanMs = Math.Max(250, I("HeadsUpScanMs", HeadsUpScanMs));
		HeadsUpRange = Math.Max(30f, Math.Min(400f, F("HeadsUpRange", HeadsUpRange)));
		HeadsUpHateRange = Math.Max(20f, Math.Min(HeadsUpRange, F("HeadsUpHateRange", HeadsUpHateRange)));
		HeadsUpMinSpeed = Math.Max(0.5f, F("HeadsUpMinSpeed", HeadsUpMinSpeed));
		HeadsUpNearM = Math.Max(50f, F("HeadsUpNearM", HeadsUpNearM));
		string st = (S("HeadsUpStyle", HeadsUpStyle) ?? "toast").Trim().ToLowerInvariant();
		HeadsUpStyle = ((st == "subtitle") ? "subtitle" : "toast");
		HeadsUpIconDict = S("HeadsUpIconDict", HeadsUpIconDict);
		HeadsUpIcon = S("HeadsUpIcon", HeadsUpIcon);
	}

	private void Load0714()
	{
		PostRoamM = Math.Max(10f, F("PostRoamM", PostRoamM));
		PostLeashMult = Math.Max(1.05f, F("PostLeashMult", PostLeashMult));
		PostWanderMinLen = Math.Max(0f, F("PostWanderMinLen", PostWanderMinLen));
		PostWanderPauseSec = Math.Max(0f, F("PostWanderPauseSec", PostWanderPauseSec));
		PostTownM = F("PostTownM", PostTownM);
		PostRetaskMs = Math.Max(2000, I("PostRetaskMs", PostRetaskMs));
		PostWanderRenewMs = Math.Max(10000, I("PostWanderRenewMs", PostWanderRenewMs));
		string tk = S("PanelTabKey", "Q");
		Keys kk;
		if (tk.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			PanelTabKey = Keys.None;
		}
		else if (Enum.TryParse<Keys>(tk.Trim(), ignoreCase: true, out kk))
		{
			PanelTabKey = kk;
		}
		ClockScale = Math.Max(0f, Math.Min(4f, F("ClockScale", ClockScale)));
		ClockBaseMsPerGameMinute = Math.Max(250, I("ClockBaseMsPerGameMinute", ClockBaseMsPerGameMinute));
		ClockInMissions = B("ClockInMissions", ClockInMissions);
		PanelX = F("PanelX", PanelX);
		PanelY = F("PanelY", PanelY);
		PanelMaxW = Math.Max(0.2f, Math.Min(0.9f, F("PanelMaxW", PanelMaxW)));
		PanelMinW = Math.Min(PanelMaxW, F("PanelMinW", PanelMinW));
		PanelPadX = F("PanelPadX", PanelPadX);
		PanelPadY = F("PanelPadY", PanelPadY);
		PanelCharW = Math.Max(0.005f, F("PanelCharW", PanelCharW));
		PanelLineH = Math.Max(0.03f, F("PanelLineH", PanelLineH));
		PanelMaxLines = Math.Max(8, I("PanelMaxLines", PanelMaxLines));
		PanelRosterMax = Math.Max(1, I("PanelRosterMax", PanelRosterMax));
		PanelTurfMax = Math.Max(1, I("PanelTurfMax", PanelTurfMax));
		PanelLeadsMax = Math.Max(1, I("PanelLeadsMax", PanelLeadsMax));
		PanelReportsMax = Math.Max(1, I("PanelReportsMax", PanelReportsMax));
		PanelAftermathMax = Math.Max(1, I("PanelAftermathMax", PanelAftermathMax));
	}

	private void Load0715()
	{
		if (Enum.TryParse<Keys>(S("MenuKey", "F2").Trim(), ignoreCase: true, out var i) && i != 0)
		{
			MenuKey = i;
		}
		if (MenuKey != 0)
		{
			Keys old = StatusKey;
			StatusKey = MenuKey;
			if (PosKey == old || PosKey == Keys.F4)
			{
				PosKey = MenuKey;
			}
			if (FavourTestKey == old || FavourTestKey == Keys.F4)
			{
				FavourTestKey = MenuKey;
			}
		}
		StreetLevelOnly = B("StreetLevelOnly", StreetLevelOnly);
		StreetNodeMaxM = Math.Max(10f, F("StreetNodeMaxM", StreetNodeMaxM));
		StreetMaxAboveM = Math.Max(1f, F("StreetMaxAboveM", StreetMaxAboveM));
		RoofTolM = Math.Max(0f, F("RoofTolM", RoofTolM));
		RoofCheckMs = Math.Max(1000, I("RoofCheckMs", RoofCheckMs));
		RivalPostBlips = B("RivalPostBlips", RivalPostBlips);
		RivalNoIndoors = B("RivalNoIndoors", RivalNoIndoors);
		RivalBlipStyle = S("RivalBlipStyle", RivalBlipStyle);
		RivalBlipScale = F("RivalBlipScale", RivalBlipScale);
		RivalAuditMs = Math.Max(5000, I("RivalAuditMs", RivalAuditMs));
		RivalSpotPct = Math.Max(0, Math.Min(100, I("RivalSpotPct", RivalSpotPct)));
		RivalLongGun = S("RivalLongGun", RivalLongGun);
		RivalLongGunAmmo = Math.Max(0, I("RivalLongGunAmmo", RivalLongGunAmmo));
		AllowStrangerRecruit = B("AllowStrangerRecruit", AllowStrangerRecruit);
		RideAskControl = S("RideAskControl", RideAskControl);
		RideAskRange = Math.Max(1.5f, F("RideAskRange", RideAskRange));
		if (IsH(RideAskControl) || IsF(RideAskControl))
		{
			RideAskControl = "INPUT_CONTEXT_X";
		}
		RideAskPerTier = I("RideAskPerTier", RideAskPerTier);
		RideAskMoneyMax = I("RideAskMoneyMax", RideAskMoneyMax);
		RideAskStrangerMalus = I("RideAskStrangerMalus", RideAskStrangerMalus);
		RideAskPerDollar = F("RideAskPerDollar", RideAskPerDollar);
		RecoverEnabled = B("RecoverEnabled", RecoverEnabled);
		RecoverBaseHours = F("RecoverBaseHours", RecoverBaseHours);
		RecoverHoursPerSeverity = F("RecoverHoursPerSeverity", RecoverHoursPerSeverity);
		RecoverMinHours = F("RecoverMinHours", RecoverMinHours);
		RecoverMaxHours = Math.Max(RecoverMinHours, F("RecoverMaxHours", RecoverMaxHours));
		RecoverBloodWeight = F("RecoverBloodWeight", RecoverBloodWeight);
		RecoverWoundWeight = F("RecoverWoundWeight", RecoverWoundWeight);
		RecoverHealthWeight = F("RecoverHealthWeight", RecoverHealthWeight);
		RecoverBloodBelow = F("RecoverBloodBelow", RecoverBloodBelow);
		RecoverHealthBelow = F("RecoverHealthBelow", RecoverHealthBelow);
		RecoverDoctorCostCents = Math.Max(0, I("RecoverDoctorCostCents", RecoverDoctorCostCents));
		RecoverMedsCostCents = Math.Max(0, I("RecoverMedsCostCents", RecoverMedsCostCents));
		RecoverDoctorMult = Math.Max(0.05f, F("RecoverDoctorMult", RecoverDoctorMult));
		RecoverMedsMult = Math.Max(0.05f, F("RecoverMedsMult", RecoverMedsMult));
		RecoverOffscreenFatalPct = Math.Max(0, Math.Min(100, I("RecoverOffscreenFatalPct", RecoverOffscreenFatalPct)));
		RecoverOffscreenSevMin = F("RecoverOffscreenSevMin", RecoverOffscreenSevMin);
		RecoverOffscreenSevMax = Math.Max(RecoverOffscreenSevMin, F("RecoverOffscreenSevMax", RecoverOffscreenSevMax));
		PostTroubleBeatPct = Math.Max(0, Math.Min(100, I("PostTroubleBeatPct", PostTroubleBeatPct)));
		PostTroubleArmedPct = Math.Max(0, Math.Min(100, I("PostTroubleArmedPct", PostTroubleArmedPct)));
		PostTroubleBeatMs = Math.Max(2000, I("PostTroubleBeatMs", PostTroubleBeatMs));
		PostTroubleThreatMs = Math.Max(2000, I("PostTroubleThreatMs", PostTroubleThreatMs));
		PostRelToPlayer = Math.Max(0, Math.Min(5, I("PostRelToPlayer", PostRelToPlayer)));
		FightLogRadius = Math.Max(10f, F("FightLogRadius", FightLogRadius));
		HitRideMps = Math.Max(1f, F("HitRideMps", HitRideMps));
		HitArriveSlack = Math.Max(1f, F("HitArriveSlack", HitArriveSlack));
		HitPhaseLogMs = Math.Max(2000, I("HitPhaseLogMs", HitPhaseLogMs));
		HitStuckMs = Math.Max(5000, I("HitStuckMs", HitStuckMs));
	}

	private void Load0715b()
	{
		RivalArmEconMin = Math.Max(0f, Math.Min(1f, F("RivalArmEconMin", RivalArmEconMin)));
		RivalArmAmmoMin = Math.Max(1, I("RivalArmAmmoMin", RivalArmAmmoMin));
		RivalArmAmmoMax = Math.Max(RivalArmAmmoMin, I("RivalArmAmmoMax", RivalArmAmmoMax));
		TruceHostileCowardMult = Math.Max(0f, F("TruceHostileCowardMult", TruceHostileCowardMult));
		TruceHostileNormalMult = Math.Max(0f, F("TruceHostileNormalMult", TruceHostileNormalMult));
		TruceHostileBraveMult = Math.Max(0f, F("TruceHostileBraveMult", TruceHostileBraveMult));
		RivalRoamM = Math.Max(8f, F("RivalRoamM", RivalRoamM));
		PostKickMoveM = Math.Max(0.1f, F("PostKickMoveM", PostKickMoveM));
		PostKickIdleMs = Math.Max(5000, I("PostKickIdleMs", PostKickIdleMs));
		PostKickScenarioMs = Math.Max(PostKickIdleMs, I("PostKickScenarioMs", PostKickScenarioMs));
		RideTapControl = S("RideTapControl", RideTapControl).Trim();
		string u = RideTapControl.ToUpperInvariant();
		if (u.Length != 0 && !IsH(u) && !IsF(u))
		{
			switch (u)
			{
			default:
				return;
			case "INPUT_CONTEXT_X":
			case "INPUT_RELOAD":
			case "INPUT_INTERACT_OPTION1":
			case "INPUT_OPEN_JOURNAL":
			case "INPUT_CONTEXT_Y":
			case "INPUT_ENTER":
			case "INPUT_PHOTO_MODE_EXPOSURE_DOWN":
				break;
			}
		}
		RideTapControl = "INPUT_AIM_IN_AIR";
	}

	private void Load0716()
	{
		RivalArmCostPts = Math.Max(0f, F("RivalArmCostPts", RivalArmCostPts));
		ParityEnabled = B("ParityEnabled", ParityEnabled);
		ParityCanLose = B("ParityCanLose", ParityCanLose);
		RehireDays = Math.Max(0.05f, F("RehireDays", RehireDays));
		RehireBrokeEcon = F("RehireBrokeEcon", RehireBrokeEcon);
		RehireBrokeMult = Math.Max(1f, F("RehireBrokeMult", RehireBrokeMult));
		RehireCostPts = Math.Max(0f, F("RehireCostPts", RehireCostPts));
		GangSpendDecayPerDay = Math.Max(0f, Math.Min(1f, F("GangSpendDecayPerDay", GangSpendDecayPerDay)));
		TurfShiftPerDay = Math.Max(0, I("TurfShiftPerDay", TurfShiftPerDay));
		TurfShiftMax = Math.Max(1, Math.Min(5, I("TurfShiftMax", TurfShiftMax)));
		TurfShiftBigDiff = Math.Max(1, I("TurfShiftBigDiff", TurfShiftBigDiff));
		HealGoodwillEnabled = B("HealGoodwillEnabled", HealGoodwillEnabled);
		HealPtsTreated = I("HealPtsTreated", HealPtsTreated);
		HealPtsStabilized = I("HealPtsStabilized", HealPtsStabilized);
		HealPtsSaved = I("HealPtsSaved", HealPtsSaved);
		HealPtsRevived = I("HealPtsRevived", HealPtsRevived);
		HealRespectPerPt = F("HealRespectPerPt", HealRespectPerPt);
		HealRespectCapPerDay = Math.Max(0f, F("HealRespectCapPerDay", HealRespectCapPerDay));
		HealTalkHours = Math.Max(0f, F("HealTalkHours", HealTalkHours));
		HealLoyalty = I("HealLoyalty", HealLoyalty);
		HealLoyaltyCapPerDay = I("HealLoyaltyCapPerDay", HealLoyaltyCapPerDay);
		HealOwesKeep = Math.Max(5, I("HealOwesKeep", HealOwesKeep));
		HealGratefulW = I("HealGratefulW", HealGratefulW);
		HealTurnsW = I("HealTurnsW", HealTurnsW);
		HealJoinsW = I("HealJoinsW", HealJoinsW);
		HealProudW = I("HealProudW", HealProudW);
		HealGangGoodwill = I("HealGangGoodwill", HealGangGoodwill);
		GoodwillMin = I("GoodwillMin", GoodwillMin);
		GoodwillMax = I("GoodwillMax", GoodwillMax);
		GoodwillHitDelayPerPt = F("GoodwillHitDelayPerPt", GoodwillHitDelayPerPt);
		RatTipHours = Math.Max(1f, F("RatTipHours", RatTipHours));
		RatMax = Math.Max(0, I("RatMax", RatMax));
		RatCaughtPct = Math.Max(0, Math.Min(100, I("RatCaughtPct", RatCaughtPct)));
		RatCaughtPerTipPct = Math.Max(0, I("RatCaughtPerTipPct", RatCaughtPerTipPct));
		FavourHandRadius = F("FavourHandRadius", FavourHandRadius);
		FavourSheriffRadius = F("FavourSheriffRadius", FavourSheriffRadius);
		FavourLocalsRadius = F("FavourLocalsRadius", FavourLocalsRadius);
		FavourBountyMin = Math.Max(0, I("FavourBountyMin", FavourBountyMin));
		FavourBountyMax = Math.Max(FavourBountyMin, I("FavourBountyMax", FavourBountyMax));
		FavourSheriffRespect = I("FavourSheriffRespect", FavourSheriffRespect);
		FavourLocalsRespect = I("FavourLocalsRespect", FavourLocalsRespect);
		FavourLocalsRenown = I("FavourLocalsRenown", FavourLocalsRenown);
		FavourKillAfterLoss = Math.Max(0, I("FavourKillAfterLoss", FavourKillAfterLoss));
		CampCageScenario = S("CampCageScenario", CampCageScenario);
		CampCageScenarioTries = Math.Max(1, I("CampCageScenarioTries", CampCageScenarioTries));
	}

	private void Load07300()
	{
		MedicWords.On = B("MedicWords.Enabled", d: true);
	}

	private void Load07301()
	{
		DistrictPanel.On = B("DistrictsPanel.Enabled", d: true);
	}

	private void Load07302()
	{
		ChestRows.On = B("ChestRows.OneRowPerGun", d: true);
	}

	private void Load07303()
	{
		LawBroken.On = B("LawBroken.Explain", d: true);
	}

	private void Load07304()
	{
		CampMessage.On = B("CampMessage.NotAtCamp", d: true);
	}

	private void Load07323()
	{
		SplitCallEverybody = B("Call.SplitCallEverybody", SplitCallEverybody);
	}

	private void Load07325()
	{
		HoldHereRow = B("Posse.HoldHereRow", HoldHereRow);
		CmdKeys.HoldHereRow = HoldHereRow;
	}

	private void Load07327()
	{
		RowNineStay = B("F3.RowNineStay", d: true);
	}

	private void Load07328()
	{
		KeepDistrictRow = B("Menu.KeepDistrictRow", d: false);
	}

	private void Load07329()
	{
		KeepF2DistrictView = B("Menu.KeepF2DistrictView", d: false);
	}

	private void Load07330()
	{
		ArmMenu = B("Talk.ArmMenu", d: false);
	}

	private void Load07331()
	{
		RespectSurrender = B("Posse.RespectSurrender", d: true);
		RedAlertNoSendHome = B("Posse.RedAlertNoSendHome", d: true);
		LawPanelNeedsLockOn = B("Posse.LawPanelNeedsLockOn", d: true);
		ShackledNeverFight = B("Posse.ShackledNeverFight", d: true);
		Load07355();
		Load07356();
	}

	private void Load07335()
	{
		DeathReaction = B("Camp.DeathReaction", DeathReaction);
		DeathReactM = Math.Max(5f, Math.Min(60f, F("Camp.DeathReactM", DeathReactM)));
		DeathReactCampM = Math.Max(10f, Math.Min(200f, F("Camp.DeathReactCampM", DeathReactCampM)));
		DeathReactMournMs = Math.Max(2000, Math.Min(30000, I("Camp.DeathReactMournMs", DeathReactMournMs)));
	}

	private void Load07336()
	{
		TapHoldAll = B("F3.TapHoldAll", d: true);
		TapHoldMs = Math.Max(250, Math.Min(2000, I("F3.TapHoldMs", TapHoldMs)));
	}

	private void Load07337()
	{
		F3EscortRow = B("F3.EscortRow", d: true);
		F3EscortRangeM = Math.Max(10f, Math.Min(120f, F("F3.EscortRangeM", F3EscortRangeM)));
		CmdKeys.EscortRow = F3EscortRow && CrewEscortEnabled;
	}

	private void Load07338()
	{
		KeepDownedTie.Enabled = B("CrewHostages.KeepDownedTie", d: true);
	}

	private void Load07339()
	{
		F3TieAll = B("F3.TieAll", d: true);
		F3TieAllRangeM = Math.Max(10f, Math.Min(120f, F("F3.TieAllRangeM", F3TieAllRangeM)));
		CmdKeys.TieAllRow = F3TieAll;
	}

	private void Load0734()
	{
		SmartLawEnabled = B("SmartLawEnabled", SmartLawEnabled);
		LawPaidOffLooksAway = B("LawPaidOffLooksAway", LawPaidOffLooksAway);
		LawSuppressMinorCrime = B("LawSuppressMinorCrime", LawSuppressMinorCrime);
		LawTickMs = Math.Max(100, I("LawTickMs", LawTickMs));
		LawShootoutMinShooters = Math.Max(1, I("LawShootoutMinShooters", LawShootoutMinShooters));
		LawShootoutQuietMs = Math.Max(1000, I("LawShootoutQuietMs", LawShootoutQuietMs));
		LawResponseDelayMs = Math.Max(0, I("LawResponseDelayMs", LawResponseDelayMs));
		LawTownCap = Math.Max(0, I("LawTownCap", LawTownCap));
		LawCombatMovement = I("LawCombatMovement", LawCombatMovement);
		LawScanRadius = F("LawScanRadius", LawScanRadius);
		LawShootoutRadius = F("LawShootoutRadius", LawShootoutRadius);
		LawCapRadius = F("LawCapRadius", LawCapRadius);
		LawCullMinDist = F("LawCullMinDist", LawCullMinDist);
		LawPaidOffDays = F("LawPaidOffDays", LawPaidOffDays);
		LawHeatCivilian = F("LawHeatCivilian", (float)LawHeatCivilian);
		LawHeatLawman = F("LawHeatLawman", (float)LawHeatLawman);
		LawHeatThreshold = F("LawHeatThreshold", (float)LawHeatThreshold);
		LawHeatDecayPerMin = F("LawHeatDecayPerMin", (float)LawHeatDecayPerMin);
		LawPaidOffHeatMult = F("LawPaidOffHeatMult", (float)LawPaidOffHeatMult);
	}

	private void Load07340()
	{
		CrewHostagesStandingBind = B("CrewHostages.StandingBind", CrewHostagesStandingBind);
	}

	private void Load07341()
	{
		CrewHostagesTieImmediately = B("CrewHostages.TieImmediately", CrewHostagesTieImmediately);
		TieImmediately.Enabled = CrewHostagesTieImmediately;
	}

	private void Load07342()
	{
		F3TieAllEveryMan = B("F3.TieAllEveryMan", F3TieAllEveryMan);
	}

	private void Load07343()
	{
	}

	private void Load07346()
	{
	}

	private void Load07347()
	{
		HealCaptiveBleed = B("Heal.CaptiveBleed", HealCaptiveBleed);
	}

	private void Load07348()
	{
		BagGunsVanillaPickups = B("BagGuns.VanillaPickups", BagGunsVanillaPickups);
	}

	private void Load07350()
	{
		GraveEnabled = B("Grave.Enabled", d: false);
	}

	private void Load07352()
	{
		HoldFireNearby = B("Posse.HoldFireNearby", d: true);
	}

	private void Load0736()
	{
		MissionFavoursEnabled = B("MissionFavoursEnabled", MissionFavoursEnabled);
		FavourTargetFreeGun = B("FavourTargetFreeGun", FavourTargetFreeGun);
		MissionFavourPct = Math.Max(0, Math.Min(100, I("MissionFavourPct", MissionFavourPct)));
		MissionWRescue = I("MissionWRescue", MissionWRescue);
		MissionWDebt = I("MissionWDebt", MissionWDebt);
		MissionWWagon = I("MissionWWagon", MissionWWagon);
		MissionWBringIn = I("MissionWBringIn", MissionWBringIn);
		MissionGuardsMin = Math.Max(0, I("MissionGuardsMin", MissionGuardsMin));
		MissionGuardsMax = Math.Max(MissionGuardsMin, I("MissionGuardsMax", MissionGuardsMax));
		MissionDebtGuardsMin = Math.Max(0, I("MissionDebtGuardsMin", MissionDebtGuardsMin));
		MissionDebtGuardsMax = Math.Max(MissionDebtGuardsMin, I("MissionDebtGuardsMax", MissionDebtGuardsMax));
		MissionGuardEconWeight = Math.Max(0f, Math.Min(1f, F("MissionGuardEconWeight", MissionGuardEconWeight)));
		MissionNightPct = I("MissionNightPct", MissionNightPct);
		MissionDayFrom = I("MissionDayFrom", MissionDayFrom);
		MissionDayTo = I("MissionDayTo", MissionDayTo);
		MissionNightFrom = I("MissionNightFrom", MissionNightFrom);
		MissionNightTo = I("MissionNightTo", MissionNightTo);
		MissionCompNoneW = I("MissionCompNoneW", MissionCompNoneW);
		MissionCompReinfW = I("MissionCompReinfW", MissionCompReinfW);
		MissionCompRunnerW = I("MissionCompRunnerW", MissionCompRunnerW);
		MissionCompBoltsW = I("MissionCompBoltsW", MissionCompBoltsW);
		MissionDebtMin = Math.Max(1, I("MissionDebtMin", MissionDebtMin));
		MissionDebtMax = Math.Max(MissionDebtMin, I("MissionDebtMax", MissionDebtMax));
		MissionDebtCutPct = Math.Max(0, Math.Min(100, I("MissionDebtCutPct", MissionDebtCutPct)));
		MissionDebtRunPct = I("MissionDebtRunPct", MissionDebtRunPct);
		MissionThreatMs = Math.Max(0, I("MissionThreatMs", MissionThreatMs));
		MissionSpotRadius = F("MissionSpotRadius", MissionSpotRadius);
		MissionNightSpotMult = F("MissionNightSpotMult", MissionNightSpotMult);
		MissionStealthSpotMult = F("MissionStealthSpotMult", MissionStealthSpotMult);
		MissionHearRadius = F("MissionHearRadius", MissionHearRadius);
		MissionAbsentSayM = F("MissionAbsentSayM", MissionAbsentSayM);
		MissionGuardMinM = F("MissionGuardMinM", MissionGuardMinM);
		MissionGuardSpreadM = Math.Max(MissionGuardMinM + 1f, F("MissionGuardSpreadM", MissionGuardSpreadM));
		MissionFledM = F("MissionFledM", MissionFledM);
		MissionFreeRadius = F("MissionFreeRadius", MissionFreeRadius);
		MissionThreatRadius = F("MissionThreatRadius", MissionThreatRadius);
		MissionTargetEscapeM = F("MissionTargetEscapeM", MissionTargetEscapeM);
		MissionGuardAccuracy = I("MissionGuardAccuracy", MissionGuardAccuracy);
		MissionNightRestPct = I("MissionNightRestPct", MissionNightRestPct);
		MissionTickMs = Math.Max(100, I("MissionTickMs", MissionTickMs));
		MissionDayScenario = S("MissionDayScenario", MissionDayScenario);
		MissionNightScenario = S("MissionNightScenario", MissionNightScenario);
		MissionExecutePct = I("MissionExecutePct", MissionExecutePct);
		MissionExecuteDelayMs = Math.Max(0, I("MissionExecuteDelayMs", MissionExecuteDelayMs));
		MissionExecuteRangeM = F("MissionExecuteRangeM", MissionExecuteRangeM);
		MissionReinfDelayMs = Math.Max(0, I("MissionReinfDelayMs", MissionReinfDelayMs));
		MissionReinfMin = Math.Max(0, I("MissionReinfMin", MissionReinfMin));
		MissionReinfMax = Math.Max(MissionReinfMin, I("MissionReinfMax", MissionReinfMax));
		MissionReinfDistM = F("MissionReinfDistM", MissionReinfDistM);
		MissionRunnerEscapeM = F("MissionRunnerEscapeM", MissionRunnerEscapeM);
		MissionWagonModels = S("MissionWagonModels", MissionWagonModels);
		MissionWagonSpeed = F("MissionWagonSpeed", MissionWagonSpeed);
		MissionWagonFleeSpeed = F("MissionWagonFleeSpeed", MissionWagonFleeSpeed);
		MissionWagonStealM = F("MissionWagonStealM", MissionWagonStealM);
		MissionWagonDriveStyle = I("MissionWagonDriveStyle", MissionWagonDriveStyle);
		MissionRescueRespect = I("MissionRescueRespect", MissionRescueRespect);
		MissionQuietBonus = I("MissionQuietBonus", MissionQuietBonus);
		MissionRescueFailLoss = I("MissionRescueFailLoss", MissionRescueFailLoss);
		MissionDebtRespect = I("MissionDebtRespect", MissionDebtRespect);
		MissionDebtKillLoss = I("MissionDebtKillLoss", MissionDebtKillLoss);
		MissionWagonRespect = I("MissionWagonRespect", MissionWagonRespect);
		MissionWagonWreckRespect = I("MissionWagonWreckRespect", MissionWagonWreckRespect);
		MissionWagonLootCash = Math.Max(0, I("MissionWagonLootCash", MissionWagonLootCash));
		MissionBringRespect = I("MissionBringRespect", MissionBringRespect);
		MissionBringKillLoss = I("MissionBringKillLoss", MissionBringKillLoss);
		MissionAbandonLoss = I("MissionAbandonLoss", MissionAbandonLoss);
		MissionWagonEconHit = Math.Max(0f, F("MissionWagonEconHit", MissionWagonEconHit));
		MissionExpireHours = Math.Max(4, I("MissionExpireHours", MissionExpireHours));
	}

	private void Load07360()
	{
		SrStaleEnabled = B("SrStale.Enabled", d: true);
		SrStale.Enabled = SrStaleEnabled;
	}

	private void Load07361()
	{
		LawTieEnabled = B("LawTie.Enabled", d: true);
		LawTie.Enabled = LawTieEnabled;
	}

	private void Load07362()
	{
		TieMedicEnabled = B("TieMedic.Enabled", d: true);
		TieMedic.Enabled = TieMedicEnabled;
		TieMedic.CapMs = TieMedic.ClampCapSeconds(I("TieMedic.CapSeconds", TieMedic.CapMs / 1000)) * 1000;
	}

	private void Load0737()
	{
		RemotePostEnabled = B("RemotePostEnabled", RemotePostEnabled);
		RemotePostMaxPlaces = Math.Max(1, I("RemotePostMaxPlaces", RemotePostMaxPlaces));
		RemotePostResetMs = Math.Max(3000, I("RemotePostResetMs", RemotePostResetMs));
		RemotePostMinMinutes = Math.Max(0, I("RemotePostMinMinutes", RemotePostMinMinutes));
		PostTravelKmPerHour = F("PostTravelKmPerHour", PostTravelKmPerHour);
		RemotePostJitterM = Math.Max(0f, F("RemotePostJitterM", RemotePostJitterM));
		RemotePostJumpPerKmPct = F("RemotePostJumpPerKmPct", RemotePostJumpPerKmPct);
		RemotePostJumpBasePct = I("RemotePostJumpBasePct", RemotePostJumpBasePct);
		RemotePostJumpHostilePct = I("RemotePostJumpHostilePct", RemotePostJumpHostilePct);
		RemotePostJumpOnSightPct = I("RemotePostJumpOnSightPct", RemotePostJumpOnSightPct);
		RemotePostJumpMaxPct = I("RemotePostJumpMaxPct", RemotePostJumpMaxPct);
		RemotePostJumpKillPct = I("RemotePostJumpKillPct", RemotePostJumpKillPct);
		RemotePostJumpTakenPct = I("RemotePostJumpTakenPct", RemotePostJumpTakenPct);
	}

	private void Load07370()
	{
		TieAllClipWait.Enabled = B("CrewHostages.TieAllClipWait", d: true);
		Load07371();
	}

	private void Load07371()
	{
		LightWounds.Enabled = B("Heal.TreatLightWounds", d: true);
		Load07372();
		Load07373();
	}

	private void Load07372()
	{
		PoleShiftLog.Enabled = B("PoleShiftLog.Enabled", d: true);
	}

	private void Load07373()
	{
		bool on = (RangeRaise.Enabled = B("RangeRaise.Enabled", d: true));
		if (!_v.ContainsKey("Heal.Radius"))
		{
			HealRules.RadiusM = (int)RangeRaise.Default(on, 40f, 50f);
		}
		if (!_v.ContainsKey("F3.TieAllRangeM"))
		{
			F3TieAllRangeM = RangeRaise.Default(on, 40f, 50f);
		}
		if (!_v.ContainsKey("F3.EscortRangeM"))
		{
			F3EscortRangeM = RangeRaise.Default(on, 40f, 50f);
		}
		PostFightCheck.RadiusM = RangeRaise.PostFight(on, F("PostFightCheck.Radius", 50f), HealRules.RadiusM);
		PostFightCaptivesAlways = B("PostFightCheck.CaptivesAlways", PostFightCaptivesAlways);
		LootSparesMedics = B("Heal.LootSparesMedics", LootSparesMedics);
		try
		{
			Log.Info(RangeRaise.CfgLine(on, HealRules.RadiusM, PostFightCheck.RadiusM, F3TieAllRangeM, F3EscortRangeM, PostFightCaptivesAlways, LootSparesMedics));
		}
		catch
		{
		}
		Load07374();
	}

	private void Load07374()
	{
		WitnessRescan.Enabled = true;
		int ms = I("WordRescanMs", WitnessRescan.RescanMs);
		WitnessRescan.RescanMs = ((WitnessRescan.Clamp(ms) != 0) ? WitnessRescan.Clamp(ms) : 0);
		WitnessRescan.Enabled = WitnessRescan.RescanMs > 0;
		try
		{
			Log.Info(WitnessRescan.CfgLine(WitnessRescan.Enabled, WitnessRescan.RescanMs));
		}
		catch
		{
		}
		Load07375();
	}

	private void Load07375()
	{
		WitnessReact.Enabled = B("WitnessReact.Enabled", d: false);
		WitnessReact.Pct = WitnessReact.ClampPct(I("WitnessReact.Pct", WitnessReact.Pct));
		WitnessReact.FaceMs = WitnessReact.ClampFace(I("WitnessReact.FaceMs", WitnessReact.FaceMs));
		WitnessReact.MaxPerEvent = WitnessReact.ClampMax(I("WitnessReact.MaxPerEvent", WitnessReact.MaxPerEvent));
		WitnessReact.RangeM = WitnessReact.ClampRange(F("WitnessReact.RangeM", WitnessReact.RangeM));
		try
		{
			Log.Info(WitnessReact.CfgLine(WitnessReact.Enabled));
		}
		catch
		{
		}
		Load07376();
	}

	private void Load07376()
	{
		HealRoe.Enabled = B("Heal.FollowRoe", d: true);
		try
		{
			Log.Info(HealRoe.CfgLine(HealRoe.Enabled));
		}
		catch
		{
		}
		Load07377();
	}

	private void Load07377()
	{
		BleedFirst.Enabled = B("BleedFirst.Enabled", d: true);
		BleedFirst.Severity = BleedFirst.ClampSev(F("BleedFirst.Severity", BleedFirst.Severity));
		try
		{
			Log.Info(BleedFirst.CfgLine(BleedFirst.Enabled, BleedFirst.Severity));
		}
		catch
		{
		}
		Load07378();
	}

	private void Load07378()
	{
		TieDiag.Enabled = B("TieDiag.Enabled", d: true);
		TieDiag.SettleEnabled = B("TieDiag.Settle", d: true);
		TieDiag.SettleMs = TieDiag.ClampSettle(I("TieDiag.SettleMs", TieDiag.SettleMs));
		try
		{
			Log.Info(TieDiag.CfgLine(TieDiag.Enabled, TieDiag.SettleEnabled, TieDiag.SettleMs));
		}
		catch
		{
		}
		Load07379();
	}

	private void Load07379()
	{
		SpareUnarmed.Enabled = B("Posse.SpareUnarmed", d: true);
		SpareUnarmed.GraceMs = SpareUnarmed.ClampGrace(I("Posse.SpareUnarmedGraceMs", SpareUnarmed.GraceMs));
		try
		{
			Log.Info(SpareUnarmed.CfgLine(SpareUnarmed.Enabled, SpareUnarmed.GraceMs));
		}
		catch
		{
		}
		Load07380();
	}

	private void Load0738()
	{
		CampRaidsEnabled = B("CampRaidsEnabled", CampRaidsEnabled);
		CampRaidWhenAlone = B("CampRaidWhenAlone", CampRaidWhenAlone);
		CampRaidCheckHours = Math.Max(1, I("CampRaidCheckHours", CampRaidCheckHours));
		CampRaidCooldownHours = Math.Max(1, I("CampRaidCooldownHours", CampRaidCooldownHours));
		CampRaidBasePct = I("CampRaidBasePct", CampRaidBasePct);
		CampRaidEconPct = I("CampRaidEconPct", CampRaidEconPct);
		CampRaidOnSightPct = I("CampRaidOnSightPct", CampRaidOnSightPct);
		CampRaidMin = Math.Max(1, I("CampRaidMin", CampRaidMin));
		CampRaidMax = Math.Max(CampRaidMin, I("CampRaidMax", CampRaidMax));
		CampRaidPowerRef = Math.Max(1f, F("CampRaidPowerRef", CampRaidPowerRef));
		CampRaidScale = F("CampRaidScale", CampRaidScale);
		CampRaidPowerPull = F("CampRaidPowerPull", CampRaidPowerPull);
		CampRaidDefWeight = F("CampRaidDefWeight", CampRaidDefWeight);
		CampRaidCampBonus = F("CampRaidCampBonus", CampRaidCampBonus);
		CampRaidWinKillPct = I("CampRaidWinKillPct", CampRaidWinKillPct);
		CampRaidLossKillPct = I("CampRaidLossKillPct", CampRaidLossKillPct);
		CampRaidDefLossPct = I("CampRaidDefLossPct", CampRaidDefLossPct);
		CampRaidLossMult = F("CampRaidLossMult", CampRaidLossMult);
		CampRaidRaiderCostPts = F("CampRaidRaiderCostPts", CampRaidRaiderCostPts);
		CampRaidWinLoyalty = I("CampRaidWinLoyalty", CampRaidWinLoyalty);
		CampRaidLossLoyalty = I("CampRaidLossLoyalty", CampRaidLossLoyalty);
		CampRaidStealPct = Math.Max(0, Math.Min(100, I("CampRaidStealPct", CampRaidStealPct)));
		CampRaidPurseStealPct = Math.Max(0, Math.Min(100, I("CampRaidPurseStealPct", CampRaidPurseStealPct)));
		CampRaidGunStealPct = I("CampRaidGunStealPct", CampRaidGunStealPct);
		CampRaidCapturePct = I("CampRaidCapturePct", CampRaidCapturePct);
		CampRaidLiveRadius = F("CampRaidLiveRadius", CampRaidLiveRadius);
		CampRaidSpawnMin = F("CampRaidSpawnMin", CampRaidSpawnMin);
		CampRaidSpawnMax = Math.Max(CampRaidSpawnMin + 5f, F("CampRaidSpawnMax", CampRaidSpawnMax));
		CampRaidFledM = F("CampRaidFledM", CampRaidFledM);
		CampRaidAbandonM = F("CampRaidAbandonM", CampRaidAbandonM);
		CampRaidAccuracy = I("CampRaidAccuracy", CampRaidAccuracy);
		CampRaidMaxMs = Math.Max(60000, I("CampRaidMaxMs", CampRaidMaxMs));
	}

	private void Load07380()
	{
		AnyMeansThreat.ThreatM = AnyMeansThreat.ClampM(F("CrewHostages.AnyMeansThreatM", AnyMeansThreat.ThreatM));
		try
		{
			Log.Info(AnyMeansThreat.CfgLine(AnyMeansThreat.ThreatM));
		}
		catch
		{
		}
		Load07381();
	}

	private void Load07381()
	{
		SurrenderGuard.Enabled = B("SurrenderGuard.Enabled", d: true);
		SurrenderGuard.FastMs = SurrenderGuard.ClampFast(I("SurrenderGuard.FastMs", SurrenderGuard.FastMs));
		SurrenderGuard.RecentMs = SurrenderGuard.ClampRecent(I("SurrenderGuard.RecentMs", SurrenderGuard.RecentMs));
		try
		{
			Log.Info(SurrenderGuard.CfgLine(SurrenderGuard.Enabled, SurrenderGuard.FastMs, SurrenderGuard.RecentMs));
		}
		catch
		{
		}
		Load07382();
		Load07383();
		Load07384();
		Load07385();
		Load07387();
		Load07386();
		Load07388();
		Load07398();
		Load07395();
		Load07392();
		Load07397();
		Load07399();
		Load07404();
		Load07405();
		Load07406();
		Load07420();
		Load07434b();
		Load07436();
		Load096();
		Load07424();
		Load098();
		Load07425();
		Load07431();
		Load07426();
		Load07421();
		Load07408();
		Load07409();
		Load07410();
		Load07411();
		Load07412();
		Load07413();
		Load07414();
		Load07415();
		Load07416();
		Load07417();
		Load07418();
		Load07419();
		LoadDip07425();
		Load07429();
		Load07434();
		Load07435();
		LoadBug90();
		LoadBug97();
		LoadBug97b();
		Load07433();
		try
		{
			LoadHealCancelCrewMedic();
		}
		catch
		{
		}
		Load07428();
		LoadDip07426();
		Load07427();
		LoadAlly07427();
	}

	private void Load07382()
	{
		Subdue.Enabled = B("Posse.SubdueAttackers", d: true);
		Subdue.UnarmedOnly = B("Posse.SubdueUnarmedOnly", d: true);
		Subdue.RangeM = Subdue.ClampRange(F("Posse.SubdueRangeM", Subdue.RangeM));
		Subdue.MaxSimultaneous = Subdue.ClampMax(I("Posse.SubdueMaxSimultaneous", Subdue.MaxSimultaneous));
		Subdue.MaxSec = Subdue.ClampSec(I("Posse.SubdueMaxSec", Subdue.MaxSec));
		Subdue.StopAtDaze = Subdue.NormStage(S("Posse.SubdueStopAtDaze", Subdue.StopAtDaze));
		Subdue.IncludeStubborn = B("Posse.SubdueIncludeStubborn", d: false);
		Subdue.HostageLimit = Subdue.ClampLimit(I("Posse.SubdueHostageLimit", Subdue.HostageLimit));
		try
		{
			Log.Info(Subdue.CfgLine(Subdue.Enabled, Subdue.UnarmedOnly, Subdue.RangeM, Subdue.MaxSimultaneous, Subdue.MaxSec, Subdue.StopAtDaze, Subdue.HostageLimit));
		}
		catch
		{
		}
	}

	private void Load07383()
	{
		Gw2Hooks.AddCampCash = B("GangWar2Hooks.AddCampCash", d: true);
		Gw2Hooks.NoRetask = B("GangWar2Hooks.NoRetask", d: true);
		Gw2Hooks.MaxHoldSec = Gw2Hooks.ClampHoldSec(I("GangWar2Hooks.MaxHoldSec", Gw2Hooks.MaxHoldSec));
		try
		{
			Log.Info(Gw2Hooks.CfgLine(Gw2Hooks.AddCampCash, Gw2Hooks.NoRetask, Gw2Hooks.MaxHoldSec));
		}
		catch
		{
		}
	}

	private void Load07384()
	{
		ChronicleTab07384 = B("Chronicle.Tab", d: true);
		ChronicleFeed07384 = B("Chronicle.Feed", d: true);
		ChronTab07384.Tab = ChronicleTab07384;
		ChronTab07384.Feed = ChronicleFeed07384;
		ChronicleShow07384 = ChronTab07384.ClampShow(I("Chronicle.Show", ChronicleShow07384));
		try
		{
			Log.Info(ChronTab07384.Cfg(ChronicleTab07384, ChronicleFeed07384, ChronicleShow07384));
		}
		catch
		{
		}
	}

	private void Load07385()
	{
		ParleyHold07385.Enabled = B("HoldDuringParley", d: true);
		ParleyHold07385.ReleaseM = ParleyHold07385.ClampRelease(F("ParleyHoldReleaseM", ParleyHold07385.ReleaseM));
		ParleyHold07385.ResumeMs = ParleyHold07385.ClampResume(I("ParleyHoldResumeMs", ParleyHold07385.ResumeMs));
		try
		{
			Log.Info(ParleyHold07385.CfgLine(ParleyHold07385.Enabled, ParleyHold07385.ReleaseM, ParleyHold07385.ResumeMs));
		}
		catch
		{
		}
	}

	private void Load07386()
	{
		KillToast07386.KillToasts = B("KillToasts", d: true);
		KillToast07386.HeadsUpToasts = B("HeadsUpToasts", d: true);
		KillToast07386.WitnessToasts = B("WitnessToasts", d: true);
		KillToast07386.OwnDeathToasts = B("OwnDeathToasts", d: true);
		KillToast07386.ScoreToasts = B("ScoreToasts", d: false);
		try
		{
			Log.Info(KillToast07386.CfgLine());
		}
		catch
		{
		}
		try
		{
			Log.Info("[SCORETOAST] cfg ScoreToasts=" + KillToast07386.ScoreToasts + (KillToast07386.ScoreToasts ? " (count shown on the heads-up card = 0.7.385)" : " (kill-count part dropped from the heads-up card, full text logged)"));
		}
		catch
		{
		}
	}

	private void Load07387()
	{
		WitnessOnly07387.Enabled = B("WitnessOnlyImpact", d: true);
		try
		{
			Log.Info(WitnessOnly07387.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07388()
	{
		WarEnd07388.Enabled = B("WarEndRules", d: true);
		WarEnd07388.DeathLoses = B("WarDeathLoses", d: true);
		WarEnd07388.VanishNoWin = B("WarVanishNoWin", d: true);
		Refist07391.Enabled = B("SubdueRefists", d: true);
		Refist07391.MaxRefists = Refist07391.Clamp(I("SubdueMaxRefists", Refist07391.MaxRefists));
		LawLabel07390.Enabled = B("KillLabelLaw", d: true);
		Load07393();
		Load07396();
		Load07437();
		try
		{
			Log.Info(WarEnd07388.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07392()
	{
		StanceLabel07392.Enabled = B("StanceLabelFromState", d: true);
	}

	private void Load07393()
	{
		ExecOrder.Enabled = B("Crew.AllowExecuteOrder", d: true);
		try
		{
			Log.Info(ExecOrder.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07395()
	{
		Isolation07395.Gate = B("IsolationGate", d: true);
		Isolation07395.Defer = B("DeferToTown", d: true);
		Isolation07395.CampM = Isolation07395.ClampM(F("IsolationCampM", Isolation07395.CampM), 5f, 500f);
		Isolation07395.PersonM = Isolation07395.ClampM(F("IsolationPersonM", Isolation07395.PersonM), 5f, 200f);
		Isolation07395.TownM = Isolation07395.ClampM(F("IsolationTownM", Isolation07395.TownM), 0f, 600f);
		Isolation07395.DeferMaxMs = Math.Max(10000, Math.Min(900000, I("DeferMaxMs", Isolation07395.DeferMaxMs)));
		try
		{
			Log.Info(Isolation07395.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07396()
	{
		HoldFire07396.Enabled = B("Crew.HoldPositionFire", d: true);
		HoldFire07396.RepositionM = Math.Max(0f, Math.Min(25f, F("Crew.HoldPositionRepositionM", HoldFire07396.RepositionM)));
		ExecOrder.WindowOverrideMs = (HoldFire07396.Enabled ? 45000 : 0);
		try
		{
			Log.Info(HoldFire07396.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07397()
	{
		CrewIntercept07397.Enabled = B("CrewInterceptEnabled", d: true);
		CrewIntercept07397.DefaultMen = Math.Max(1, Math.Min(6, I("CrewInterceptDefaultMen", CrewIntercept07397.DefaultMen)));
		CrewIntercept07397.MaxMen = Math.Max(1, Math.Min(6, I("CrewInterceptMaxMen", CrewIntercept07397.MaxMen)));
		CrewIntercept07397.FleePct = Math.Max(0, Math.Min(100, I("CrewInterceptFleePct", CrewIntercept07397.FleePct)));
		CrewIntercept07397.GuardsMin = Math.Max(1, Math.Min(6, I("CrewInterceptGuardsMin", CrewIntercept07397.GuardsMin)));
		CrewIntercept07397.GuardsMax = Math.Max(CrewIntercept07397.GuardsMin, Math.Min(8, I("CrewInterceptGuardsMax", CrewIntercept07397.GuardsMax)));
		CrewIntercept07397.MaxSec = Math.Max(60, Math.Min(900, I("CrewInterceptMaxSec", CrewIntercept07397.MaxSec)));
		CrewIntercept07397.SpawnMinM = Math.Max(120f, Math.Min(400f, F("CrewInterceptSpawnMinM", CrewIntercept07397.SpawnMinM)));
		CrewIntercept07397.SpawnMaxM = Math.Max(CrewIntercept07397.SpawnMinM + 40f, Math.Min(450f, F("CrewInterceptSpawnMaxM", CrewIntercept07397.SpawnMaxM)));
		CrewIntercept07397.MaxOrderM = Math.Max(300f, Math.Min(3000f, F("CrewInterceptMaxOrderM", CrewIntercept07397.MaxOrderM)));
		CrewIntercept07397.EscapeM = Math.Max(120f, Math.Min(600f, F("CrewInterceptEscapeM", CrewIntercept07397.EscapeM)));
		CrewIntercept07397.AbandonM = Math.Max(400f, Math.Min(1200f, F("CrewInterceptAbandonM", CrewIntercept07397.AbandonM)));
		CrewIntercept07397.WagonModels = S("CrewInterceptWagonModels", CrewIntercept07397.WagonModels);
		try
		{
			Log.Info(CrewIntercept07397.CfgLine());
		}
		catch
		{
		}
	}

	internal void Load07398()
	{
		Crowd07398.Reduce = B("Population.CrowdReduce", d: true);
		Crowd07398.HumanMult = Crowd07398.Clamp(F("Population.HumanMult", Crowd07398.HumanMult));
		Crowd07398.ScenarioMult = Crowd07398.Clamp(F("Population.ScenarioMult", Crowd07398.ScenarioMult));
		try
		{
			Log.Info(Crowd07398.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07399()
	{
		CampGuard07399.CampMen = B("Posse.CampMenGuard", d: true);
		CampGuard07399.Captives = B("Posse.ProtectCampCaptives", d: true);
		CampGuard07399.Neutral = B("Posse.CampCaptiveNeutral", d: true);
		CampGuard07399.HitLog = B("CrewHitPlayerLog", d: true);
		try
		{
			Log.Info(CampGuard07399.CfgLine());
		}
		catch
		{
		}
	}

	internal void Load07404()
	{
		CrewHandles07404.Enabled = B("Bus.CrewHandles", d: true);
		try
		{
			Log.Info(CrewHandles07404.CfgLine());
		}
		catch
		{
		}
	}

	internal void Load07405()
	{
		ComingForYou07405.Enabled = B("Warnings.ComingForYou", d: true); ComingForYou07405.SkipRat07443 = B("Warnings.ComingForYouSkipRat", d: true);
		ComingForYou07405.CrewM = ComingForYou07405.ClampM(F("Warnings.ComingForYouCrewM", ComingForYou07405.CrewM), 5f, 150f);
		ComingForYou07405.PersonM = ComingForYou07405.ClampM(F("Warnings.ComingForYouPersonM", ComingForYou07405.PersonM), 3f, 60f);
		ComingForYou07405.CooldownMs = Math.Max(30000, I("Warnings.ComingForYouCooldownMs", ComingForYou07405.CooldownMs));
		try
		{
			Log.Info(ComingForYou07405.CfgLine());
		}
		catch
		{
		}
	}

	internal void Load07406()
	{
		CallTier.Enabled = B("Call.ThreeTier", d: true);
		CallTier.On = CallTier.Enabled && SplitCallEverybody;
		try
		{
			Log.Info("[CALLTIER] three-tier call " + (CallTier.On ? "ON (Call squad / Call all = reserves / Red alert)" : "OFF (0.7.405 calls)"));
		}
		catch
		{
		}
	}

	internal void Load07408()
	{
		ExteriorOnly = B("Spawn.ExteriorOnly", d: true);
		try
		{
			Log.Info("[SPAWN] ExteriorOnly " + (ExteriorOnly ? "ON (gang men never spawn, walk to or stand in an interior)" : "OFF (0.7.407 behaviour)"));
		}
		catch
		{
		}
	}

	private void Load07409()
	{
		LawHeatWitness07409.Enabled = B("LawHeat.WitnessOnly", d: true);
		try
		{
			Log.Info(LawHeatWitness07409.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07410()
	{
		IndoorWalk07410.Enabled = B("IndoorWalk.AllowRun", d: true);
		IndoorWalk07410.BlendValue = IndoorWalk07410.Blend(F("IndoorWalk.Blend", 3f));
		try
		{
			Log.Info(IndoorWalk07410.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07411()
	{
		GangCount07411.ActiveMenCount = B("GangCount.ActiveMenCount", d: true);
		try
		{
			Log.Info(GangCount07411.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07412()
	{
		Kidnap07412.Enabled = B("Kidnap.Enabled", d: true);
		Kidnap07412.MaxHoldM = Math.Max(100f, Math.Min(5000f, F("Kidnap.MaxHoldM", 600f)));
		Kidnap07412.FixOld = B("Kidnap.FixOld", d: true);
		try
		{
			Log.Info(Kidnap07412.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07413()
	{
		Aftermath07413.Enabled = B("Aftermath.Enabled", d: true);
		Aftermath07413.MaxDistM = Math.Max(100f, Math.Min(1000f, F("Aftermath.MaxDistM", 1000f)));
		try
		{
			Log.Info(Aftermath07413.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07414()
	{
		Abandon07414.Enabled = B("Rescue.AbandonEnabled", d: true);
		Abandon07414.LoyaltyLoss = Math.Max(0, Math.Min(30, I("Rescue.AbandonLoyalty", 5)));
		try
		{
			Log.Info(Abandon07414.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07415()
	{
		Letters07415.Keep = B("Letters.Keep", d: true);
		Letters07415.Trackers = B("Letters.Trackers", d: true);
		try
		{
			Log.Info(Letters07415.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07416()
	{
		HoldCamp07416.Enabled = B("HoldCamp.Enabled", d: true);
		HoldCamp07416.VanillaCamps = B("HoldCamp.VanillaCamps", d: true);
		HoldCamp07416.OwnCamp = B("HoldCamp.OwnCamp", d: true);
		HoldCamp07416.ScaleGuards = B("HoldCamp.ScaleGuards", d: true);
		HoldCamp07416.GuardsMin = Math.Max(1, Math.Min(8, I("HoldCamp.GuardsMin", 2)));
		HoldCamp07416.GuardsMax = Math.Max(HoldCamp07416.GuardsMin, Math.Min(8, I("HoldCamp.GuardsMax", 5)));
		HoldCamp07416.Stash = B("HoldCamp.Stash", d: true);
		HoldCamp07416.StashModels = S("HoldCamp.StashModels", HoldCamp07416.StashModels);
		HoldCamp07416.Route = B("HoldCamp.Route", d: true);
		HoldCamp07416.SpawnCheck = B("HoldCamp.SpawnCheck", d: true);
		HoldCamp07416.FixOld = B("HoldCamp.FixOld", d: true);
		HoldCamp07416.OldAnchors = S("HoldCamp.OldAnchors", HoldCamp07416.OldAnchors);
		HoldCamp07416.NemesisCamps = B("HoldCamp.NemesisCamps", d: true);
		try
		{
			Log.Info(HoldCamp07416.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07417()
	{
		TipSites07417.Enabled = B("TipSites.Enabled", d: true);
		TipSites07417.Circle = B("TipSites.Circle", d: true);
		TipSites07417.Spawn = B("TipSites.Spawn", d: true);
		TipSites07417.ScaleGuards = B("TipSites.ScaleGuards", d: true);
		TipSites07417.GuardsMin = Math.Max(1, Math.Min(8, I("TipSites.GuardsMin", 2)));
		TipSites07417.GuardsMax = Math.Max(TipSites07417.GuardsMin, Math.Min(8, I("TipSites.GuardsMax", 5)));
		TipSites07417.Stash = B("TipSites.Stash", d: true);
		TipSites07417.StashModels = S("TipSites.StashModels", TipSites07417.StashModels);
		TipSites07417.RequireVerified = B("TipSites.RequireVerified", d: true);
		TipSites07417.TriggerM = Math.Max(60f, Math.Min(400f, F("TipSites.TriggerM", 150f)));
		TipSites07417.CircleR = Math.Max(40f, Math.Min(400f, F("TipSites.CircleR", 150f)));
		TipSites07417.CleanupM = Math.Max(150f, Math.Min(1500f, F("TipSites.CleanupM", 400f)));
		TipSites07417.CampGapM = Math.Max(30f, Math.Min(300f, F("TipSites.CampGapM", 80f)));
		try
		{
			Log.Info(TipSites07417.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07418()
	{
		Informants07418.Enabled = B("Informants.Enabled", d: true);
		Informants07418.Section = B("Informants.Section", d: true);
		Informants07418.News = B("Informants.News", d: true);
		Informants07418.RatLetters = B("Informants.RatLetters", d: true);
		Informants07418.TraitorGuard = B("Informants.TraitorGuard", d: true);
		try
		{
			Log.Info(Informants07418.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07419()
	{
		Leads07419.Enabled = B("Leads.MaxDistEnabled", d: true);
		Leads07419.MaxM = Leads07419.Cap(F("Leads.MaxLeadDistM", 1500f));
		try
		{
			Log.Info(Leads07419.CfgLine());
		}
		catch
		{
		}
	}

	private void Load0742()
	{
		StandingEnabled = B("StandingEnabled", StandingEnabled);
		GiveMoneyEnabled = B("GiveMoneyEnabled", GiveMoneyEnabled);
		GiveMoneyCents = Math.Max(1, I("GiveMoneyCents", GiveMoneyCents));
		GiveRespect = Math.Max(0, I("GiveRespect", GiveRespect));
		GiveRespectPoor = Math.Max(0, I("GiveRespectPoor", GiveRespectPoor));
		GiveMoneyMaxPerDay = Math.Max(0, I("GiveMoneyMaxPerDay", GiveMoneyMaxPerDay));
		PoorModels = S("PoorModels", PoorModels);
		RespectGangOff = Math.Max(0, I("RespectGangOff", RespectGangOff));
		RespectGangOffMaxPerDay = Math.Max(0, I("RespectGangOffMaxPerDay", RespectGangOffMaxPerDay));
		RespectFairProtection = I("RespectFairProtection", RespectFairProtection);
		FearHoldup = Math.Max(0.0, D("FearHoldup", FearHoldup));
		FearHurt = Math.Max(0.0, D("FearHurt", FearHurt));
		FearRob = Math.Max(0.0, D("FearRob", FearRob));
		FearKill = Math.Max(0.0, D("FearKill", FearKill));
		FearThreat = Math.Max(0.0, D("FearThreat", FearThreat));
		FearFadePerDay = Math.Max(0.0, D("FearFadePerDay", FearFadePerDay));
		FearThreatPerPt = Math.Max(0.0, D("FearThreatPerPt", FearThreatPerPt));
		StoreDiscountFromRespect = D("StoreDiscountFromRespect", StoreDiscountFromRespect);
		StoreDiscountPerRespect = Math.Max(0.0, D("StoreDiscountPerRespect", StoreDiscountPerRespect));
		StoreDiscountMaxPct = Math.Max(0.0, Math.Min(90.0, D("StoreDiscountMaxPct", StoreDiscountMaxPct)));
		LawRespectPerPt = Math.Max(0.0, D("LawRespectPerPt", LawRespectPerPt));
		LawRespectMinMult = Math.Max(0.0, Math.Min(1.0, D("LawRespectMinMult", LawRespectMinMult)));
		TipRespectAt = I("TipRespectAt", TipRespectAt);
		TipDefBonus = Math.Max(0.0, D("TipDefBonus", TipDefBonus));
		WhisperPct = Math.Max(0, Math.Min(100, I("WhisperPct", WhisperPct)));
		RatFearAt = D("RatFearAt", RatFearAt);
		RatRespectMax = D("RatRespectMax", RatRespectMax);
		RatOutPct = Math.Max(0, Math.Min(100, I("RatOutPct", RatOutPct)));
		RatOutHeat = Math.Max(0.0, D("RatOutHeat", RatOutHeat));
		RatRaidPct = Math.Max(0, I("RatRaidPct", RatRaidPct));
		RatRaidBoostHours = Math.Max(0.0, D("RatRaidBoostHours", RatRaidBoostHours));
	}

	private void Load07420()
	{
		PostedRoofFix = B("Posts.PostedRoofFix", d: true);
		PostRoof07420.Enabled = PostedRoofFix;
		PostRoof07420.NearM = Math.Max(30f, F("Posts.PostedRoofNearM", 150f));
		PostRoof07420.GapM = Math.Max(1f, F("Posts.PostedRoofGapM", 3f));
		try
		{
			Log.Info(PostRoof07420.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07421()
	{
		DeathPenaltyTrustMissionFlag = B("DeathPenaltyTrustMissionFlag", DeathPenaltyTrustMissionFlag);
		try
		{
			Log.Info("[DEATHPEN] cfg: DeathPenaltyTrustMissionFlag=" + DeathPenaltyTrustMissionFlag + (DeathPenaltyTrustMissionFlag ? " (old rule: mission flag skips the penalty)" : " (mission flag alone never skips the death penalty)") + ", DeathPenaltyInMissions=" + DeathPenaltyInMissions + ", DeathPenalty=" + DeathPenaltyOn);
		}
		catch
		{
		}
	}

	private void Load07424()
	{
		Pool07424.Guard = B("Spawn.PoolGuard", d: true);
		Pool07424.Max = Pool07424.ClampMax(I("Spawn.PoolGuardMax", 140));
		Pool07424.Tone = B("Population.PoolToneDown", d: true);
		Pool07424.ToneMult = Pool07424.ClampMult(F("Population.PoolToneMult", 0.5f));
		try
		{
			Log.Info(Pool07424.CfgLine(Crowd07398.HumanMult, Crowd07398.ScenarioMult));
		}
		catch
		{
		}
	}

	private void Load07425()
	{
		KidnapGuards07425.Enabled = B("KidnapGuards.Enabled", d: true);
		KidnapGuards07425.ArmOnBody = B("KidnapGuards.ArmOnBody", d: true);
		KidnapGuards07425.Warn = B("KidnapGuards.Warn", d: true);
		KidnapGuards07425.FightOnFree = B("KidnapGuards.FightOnFree", d: true);
		KidnapGuards07425.Names = B("KidnapGuards.Names", d: true);
		KidnapGuards07425.WarnM = KidnapGuards07425.ClampM(F("KidnapGuards.WarnM", 30f), 10f, 60f, 30f);
		KidnapGuards07425.DrawM = KidnapGuards07425.ClampM(F("KidnapGuards.DrawM", 20f), 5f, 40f, 20f);
		KidnapGuards07425.CaptiveM = KidnapGuards07425.ClampM(F("KidnapGuards.CaptiveM", 6f), 2f, 15f, 6f);
		Frisk07425.Enabled = B("CrewTie.FriskAfterTie", d: true);
		Frisk07425.CrewM = KidnapGuards07425.ClampM(F("CrewTie.FriskCrewM", 15f), 3f, 30f, 15f);
		ArmChest07425.Enabled = B("Crew.ArmFromChest", d: true);
		try
		{
			Log.Info(KidnapGuards07425.CfgLine());
			Log.Info(Frisk07425.CfgLine());
			Log.Info(ArmChest07425.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07426()
	{
		EscortTravel07426.On = B("Escort.VisibleTravel", d: true);
		EscortTravel07426.Speed = EscortTravel07426.ClampSpeed(F("Escort.TravelSpeed", 1.6f));
		EscortTravel07426.HopM = EscortTravel07426.ClampHop(F("Escort.HopM", 45f));
		EscortTravel07426.TripMs = EscortTravel07426.ClampTrip(I("Escort.TripMs", 420000));
		try
		{
			Log.Info(EscortTravel07426.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07427()
	{
		DipFx07427.Effects = B("Diplomacy.BandEffects", d: true);
		DipFx07427.IntelLetters = B("Diplomacy.IntelLetters", d: true);
		DipFx07427.TrustedWarnings = B("Diplomacy.TrustedWarnings", d: true);
		DipFx07427.IntelEveryHours = Math.Max(6f, F("Diplomacy.IntelEveryHours", 48f));
		DipFx07427.IntelAnyHours = Math.Max(1f, F("Diplomacy.IntelAnyHours", 12f));
		try
		{
			Log.Info(DipFx07427.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07428()
	{
		Fix07428.CampMenuBurial = B("Grave.CampMenuBurial", d: true);
		Fix07428.ArmFromTiedGuards = B("Rescue.ArmFromTiedGuards", d: true);
		try
		{
			Log.Info(Fix07428.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07429()
	{
		OpiumWagon07429.Enabled = B("OpiumWagon.Enabled", d: true);
		OpiumWagon07429.ExtraRaidPct = Math.Max(0, Math.Min(50, I("OpiumWagon.ExtraRaidPct", 10)));
		OpiumWagon07429.LawPct = Math.Max(0, Math.Min(100, I("OpiumWagon.LawPct", 30)));
		OpiumWagon07429.WitnessPct = Math.Max(0, Math.Min(100, I("OpiumWagon.WitnessPct", 35)));
		try
		{
			Log.Info(OpiumWagon07429.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07430()
	{
		SrKeep07430.Enabled = B("SrStale.KeepHeld", d: true);
		EscortFix07430.Disarm = B("Escort.Disarm", d: true);
		EscortFix07430.KeepNeutral = B("Escort.KeepNeutral", d: true);
		EscortFix07430.StandKneeler = B("Escort.StandKneeler", d: true);
		EscortFix07430.UnstickFast = B("Escort.UnstickFast", d: true);
		GvgSkip07430.SurrenderedRivals = B("Gvg.SkipSurrendered", d: true);
		ShotLog07430.NeedsTarget = B("SurrenderGuard.ShotLogNeedsTarget", d: true);
		UnarmedCharge07430.Enabled = B("Diplomacy.UnarmedCharge", d: true);
		TargetAudit07430.Enabled = B("Posse.TargetAudit", d: true);
		CaptiveRaidWitness07430.WitnessedOnly = B("CampRaid.CaptiveRaidWitnessedOnly", d: true);
		DefendLeader07430.Enabled = B("Crew.DefendLeader", d: true);
		DefendLeader07430.RangeM = DefendLeader07430.ClampRange(F("Crew.DefendLeaderRangeM", 60f));
	}

	private void Load07431()
	{
		Perf07431.Throttle = B("Perf.PromptThrottle", d: true);
		Perf07431.CacheMs = Perf07431.ClampInt(I("Perf.PromptCacheMs", 250), 50, 1000);
		Perf07431.Spread = Perf07431.ClampInt(I("Perf.PromptSpreadFrames", 3), 1, 6);
		Perf07431.ShopScanMs = Perf07431.ClampInt(I("Perf.ShopScanMs", 250), 100, 1000);
		Perf07431.RelevantOnly = B("Perf.RelevantPedsOnly", d: true);
		Perf07431.RelevantM = Perf07431.ClampRange(F("Perf.RelevantRangeM", 30f), 15f, 70f, 30f);
		Perf07431.DensityOn = B("Perf.AmbientDensityOn", d: true);
		Perf07431.Density = Perf07431.ClampDensity(F("Perf.AmbientPedDensity", 0.6f));
		Perf07431.HumansOnly = B("Perf.PoolGuardHumans", d: true);
		Perf07431.CullOn = B("Perf.PoolCull", d: true);
		Perf07431.CullM = Perf07431.ClampRange(F("Perf.PoolCullM", 150f), 100f, 400f, 150f);
		Perf07431.CullMax = Perf07431.ClampInt(I("Perf.PoolCullMax", 4), 1, 10);
		try
		{
			Log.Info(Perf07431.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07433()
	{
		Letters07433.NoteKeyByText = B("Letters.NoteKeyByText", d: true);
		Letters07433.FromLetters = B("TipSites.FromLetters", d: true);
		Letters07433.DoneKeyByPlace = B("TipSites.DoneKeyByPlace", d: true);
		Letters07433.StaleDays = Math.Max(0f, Math.Min(14f, F("TipSites.LetterStaleDays", 3f)));
		try
		{
			Log.Info(Letters07433.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07434()
	{
		TargetCmd.Enabled = B("F3Target.Enabled", d: true);
		F3TargetKeepMs = Math.Max(1000, Math.Min(60000, I("F3Target.KeepMs", F3TargetKeepMs)));
		F3TargetFollowSec = Math.Max(10, Math.Min(600, I("F3Target.FollowSec", F3TargetFollowSec)));
		F3TargetWatchSec = Math.Max(10, Math.Min(600, I("F3Target.WatchSec", F3TargetWatchSec)));
		F3TargetAttackMen = Math.Max(1, Math.Min(4, I("F3Target.AttackMen", F3TargetAttackMen)));
		F3TargetLeaveMs = Math.Max(10000, Math.Min(600000, I("F3Target.LeaveMs", F3TargetLeaveMs)));
		F3TargetFollowGapM = Math.Max(4f, Math.Min(30f, F("F3Target.FollowGapM", F3TargetFollowGapM)));
		F3TargetWatchRingM = Math.Max(6f, Math.Min(40f, F("F3Target.WatchRingM", F3TargetWatchRingM)));
		if (!TargetCmd.Enabled)
		{
			CmdKeys.TargetRows = false;
		}
	}

	private void Load07434b()
	{
		PostRefillVanished = B("Posts.RefillVanished", d: true);
		PostRefill07434b.Enabled = PostRefillVanished;
		try
		{
			Log.Info(PostRefill07434b.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07435()
	{
		Bug07435.LawShield = B("FavourLaw.Enabled", d: true);
		Bug07435.NoTail = B("FavourLaw.NoTail", d: true);
		Bug07435.GraceMs = (int)(Math.Max(0f, Math.Min(300f, F("FavourLaw.GraceSeconds", 30f))) * 1000f);
		Bug07435.TailShake = B("Tail.Enabled", d: true);
		Bug07435.ShakeDistance = Math.Max(0f, Math.Min(1000f, F("Tail.ShakeDistance", 120f)));
		Bug07435.ShakeLosSeconds = Math.Max(0, Math.Min(300, I("Tail.ShakeLosSeconds", 20)));
		Bug07435.HorseGuide = B("HorseFavour.Guide", d: true);
		Bug07435.RespawnAfterMs = Math.Max(10, Math.Min(600, I("HorseFavour.RespawnAfterSeconds", 90))) * 1000;
		Bug07435.MaxRespawns = Math.Max(0, Math.Min(3, I("HorseFavour.MaxRespawns", 1)));
		try
		{
			Log.Info("[FAVOURLAW] cfg FavourLaw.Enabled=" + Bug07435.LawShield + " NoTail=" + Bug07435.NoTail + " Grace=" + Bug07435.GraceMs / 1000 + "s | Tail.Enabled=" + Bug07435.TailShake + " ShakeDistance=" + Bug07435.ShakeDistance + " ShakeLosSeconds=" + Bug07435.ShakeLosSeconds + " | HorseFavour.Guide=" + Bug07435.HorseGuide + " RespawnAfter=" + Bug07435.RespawnAfterMs / 1000 + "s MaxRespawns=" + Bug07435.MaxRespawns);
		}
		catch
		{
		}
	}

	private void Load07436()
	{
		CaptiveNameSync = B("Names.CaptiveNameSync", d: true);
		NameSync07436.Enabled = CaptiveNameSync;
		try
		{
			Log.Info(NameSync07436.CfgLine());
		}
		catch
		{
		}
	}

	private void Load07437()
	{
		ExecOnOrder.Enabled = B("Posse.ExecuteOnOrder", d: true);
		ExecOnOrder.HoldMs = ExecOnOrder.ClampHold(I("Posse.ExecuteHoldMs", 1200));
		try
		{
			Log.Info(ExecOnOrder.CfgLine());
		}
		catch
		{
		}
	}

	private void Load0744()
	{
		CaptivesKeepEnabled = B("CaptivesKeepEnabled", CaptivesKeepEnabled);
		CaptiveDealsEnabled = B("CaptiveDealsEnabled", CaptiveDealsEnabled);
		SheriffDealEnabled = B("SheriffDealEnabled", SheriffDealEnabled);
		RivalDealEnabled = B("RivalDealEnabled", RivalDealEnabled);
		CaptiveFoodCents = Math.Max(0, I("CaptiveFoodCents", CaptiveFoodCents));
		CaptiveStarveDays = Math.Max(0, I("CaptiveStarveDays", CaptiveStarveDays));
		CaptiveEscapeAwayM = Math.Max(10f, F("CaptiveEscapeAwayM", CaptiveEscapeAwayM));
		EscBasePct = D("EscBasePct", EscBasePct);
		EscPerDayHeld = D("EscPerDayHeld", EscPerDayHeld);
		EscDaysCap = Math.Max(0.0, D("EscDaysCap", EscDaysCap));
		EscHungryPct = D("EscHungryPct", EscHungryPct);
		EscNervePct = D("EscNervePct", EscNervePct);
		EscPerGuard = D("EscPerGuard", EscPerGuard);
		EscHoldCage = D("EscHoldCage", EscHoldCage);
		EscHoldPole = D("EscHoldPole", EscHoldPole);
		EscHoldWagon = D("EscHoldWagon", EscHoldWagon);
		EscHoldLoose = D("EscHoldLoose", EscHoldLoose);
		EscShackledBonus = D("EscShackledBonus", EscShackledBonus);
		EscMinPct = Math.Max(0.0, D("EscMinPct", EscMinPct));
		EscMaxPct = Math.Max(EscMinPct, Math.Min(100.0, D("EscMaxPct", EscMaxPct)));
		EscapeStandingDown = Math.Max(0.0, D("EscapeStandingDown", EscapeStandingDown));
		RansomPerTrait = Math.Max(0.0, D("RansomPerTrait", RansomPerTrait));
		RansomFamilyMult = Math.Max(0.0, D("RansomFamilyMult", RansomFamilyMult));
		RansomEconMult = Math.Max(0.0, D("RansomEconMult", RansomEconMult));
		RansomHours = Math.Max(0.0, D("RansomHours", RansomHours));
		RansomStandingUp = D("RansomStandingUp", RansomStandingUp);
		SheriffBase = Math.Max(0.0, D("SheriffBase", SheriffBase));
		SheriffPerRank = Math.Max(0.0, D("SheriffPerRank", SheriffPerRank));
		SheriffHours = Math.Max(0.0, D("SheriffHours", SheriffHours));
		SheriffStandingDown = Math.Max(0.0, D("SheriffStandingDown", SheriffStandingDown));
		SheriffRespect = I("SheriffRespect", SheriffRespect);
		SheriffLoyaltyLoss = Math.Max(0, I("SheriffLoyaltyLoss", SheriffLoyaltyLoss));
		RivalBase = Math.Max(0.0, D("RivalBase", RivalBase));
		RivalPerRank = Math.Max(0.0, D("RivalPerRank", RivalPerRank));
		RivalEconMult = Math.Max(0.0, D("RivalEconMult", RivalEconMult));
		RivalHours = Math.Max(0.0, D("RivalHours", RivalHours));
		RivalStandingUp = D("RivalStandingUp", RivalStandingUp);
		RivalStandingDown = Math.Max(0.0, D("RivalStandingDown", RivalStandingDown));
		RivalDealChoices = Math.Max(0, Math.Min(4, I("RivalDealChoices", RivalDealChoices)));
		DealBetrayBasePct = Math.Max(0.0, D("DealBetrayBasePct", DealBetrayBasePct));
		DealBetrayPerStanding = Math.Max(0.0, D("DealBetrayPerStanding", DealBetrayPerStanding));
		DealBetrayMaxPct = Math.Max(0.0, Math.Min(100.0, D("DealBetrayMaxPct", DealBetrayMaxPct)));
		DealBetrayStanding = Math.Max(0.0, D("DealBetrayStanding", DealBetrayStanding));
		StandingOnSightAt = D("StandingOnSightAt", StandingOnSightAt);
	}

	private void Load0745()
	{
		SeedFillV3 = B("SeedFillV3", SeedFillV3);
		SeedFillMinShare = Math.Max(0, I("SeedFillMinShare", SeedFillMinShare));
	}

	private void Load0746()
	{
		Wave2Enabled = B("Wave2Enabled", Wave2Enabled);
		Wave2Pct = Math.Max(0, Math.Min(100, I("Wave2Pct", Wave2Pct)));
		W2WEscort = I("W2WEscort", W2WEscort);
		W2WHideout = I("W2WHideout", W2WHideout);
		W2WMessage = I("W2WMessage", W2WMessage);
		W2WRat = I("W2WRat", W2WRat);
		W2PayPerMan = Math.Max(0, I("W2PayPerMan", W2PayPerMan));
		EscortPay = Math.Max(0, I("EscortPay", EscortPay));
		EscortRespect = I("EscortRespect", EscortRespect);
		EscortAmbushPct = Math.Max(0, Math.Min(100, I("EscortAmbushPct", EscortAmbushPct)));
		EscortAmbushMin = Math.Max(1, I("EscortAmbushMin", EscortAmbushMin));
		EscortAmbushMax = Math.Max(EscortAmbushMin, I("EscortAmbushMax", EscortAmbushMax));
		EscortAmbushTargetEscorteePct = Math.Max(0, Math.Min(100, I("EscortAmbushTargetEscorteePct", EscortAmbushTargetEscorteePct)));
		EscortRefollowMs = Math.Max(1000, I("EscortRefollowMs", EscortRefollowMs));
		EscortStuckMs = Math.Max(2000, I("EscortStuckMs", EscortStuckMs));
		EscortArriveM = Math.Max(2f, F("EscortArriveM", EscortArriveM));
		EscortStuckM = Math.Max(10f, F("EscortStuckM", EscortStuckM));
		EscortFollowSpeed = Math.Max(1f, F("EscortFollowSpeed", EscortFollowSpeed));
		EscortAmbushFrom = F("EscortAmbushFrom", EscortAmbushFrom);
		EscortAmbushTo = F("EscortAmbushTo", EscortAmbushTo);
		EscortAmbushAheadM = F("EscortAmbushAheadM", EscortAmbushAheadM);
		HideoutPay = Math.Max(0, I("HideoutPay", HideoutPay));
		HideoutRespect = I("HideoutRespect", HideoutRespect);
		HideoutExtraMen = Math.Max(0, I("HideoutExtraMen", HideoutExtraMen));
		HideoutLivedIn = B("HideoutLivedIn", HideoutLivedIn); global::OutfitMod.HideoutLived07446.Enabled = HideoutLivedIn;
		MessageLivedIn = B("MessageLivedIn", MessageLivedIn); global::OutfitMod.MessageLived07447.Enabled = MessageLivedIn;
		EscortRoadblock = B("EscortRoadblock", EscortRoadblock); global::OutfitMod.EscortRoad07448.Enabled = EscortRoadblock;
		RescueRobbery = B("RescueRobbery", RescueRobbery); global::OutfitMod.Robbery07449.Enabled = RescueRobbery;
		RatMeet = B("RatMeet", RatMeet); global::OutfitMod.RatMeet07450.Enabled = RatMeet;
		CrewGunLoot = B("CrewGunLoot", CrewGunLoot); global::OutfitMod.CrewGunLoot07452.Enabled = CrewGunLoot;
		CrewGunLootBodyM = Math.Max(2f, Math.Min(15f, F("CrewGunLootBodyM", CrewGunLootBodyM)));
		UniqueCrewNames = B("UniqueCrewNames", UniqueCrewNames);
		GuardsWontJoin = B("GuardsWontJoin", GuardsWontJoin);
		HealTargeted = B("HealTargeted", HealTargeted);
		BreakCampOnlyAtCamp = B("BreakCampOnlyAtCamp", BreakCampOnlyAtCamp);
		MakeCampAnywhere = B("MakeCampAnywhere", MakeCampAnywhere);
		CampFireAnyVanilla = B("CampFireAnyVanilla", CampFireAnyVanilla);
		CampsTabIsMine = B("CampsTabIsMine", CampsTabIsMine);
		HideoutVisible = B("HideoutVisible", HideoutVisible);
		HideoutFire = B("HideoutFire", HideoutFire);
		GangRecruitCheck = B("GangRecruitCheck", GangRecruitCheck);
		StratTent = B("StratTent", StratTent);
		UpgCostStrat = Math.Max(0, I("UpgCostStrat", UpgCostStrat));
		StratTentM = Math.Max(4f, Math.Min(20f, F("StratTentM", StratTentM)));
		StratTentDeg = F("StratTentDeg", StratTentDeg);
		Armory = B("Armory", Armory);
		UpgCostArmory = Math.Max(0, I("UpgCostArmory", UpgCostArmory));
		ArmoryModels = S("ArmoryModels", ArmoryModels);
		Infirmary = B("Infirmary", Infirmary);
		UpgCostInfirmary = Math.Max(0, I("UpgCostInfirmary", UpgCostInfirmary));
		InfirmaryM = Math.Max(4f, Math.Min(20f, F("InfirmaryM", InfirmaryM)));
		InfirmaryDeg = F("InfirmaryDeg", InfirmaryDeg);
		Barricades = B("Barricades", Barricades);
		UpgCostBarricades = Math.Max(0, I("UpgCostBarricades", UpgCostBarricades));
		BarricadeM = Math.Max(8f, Math.Min(30f, F("BarricadeM", BarricadeM)));
		BarricadeDefPerTier = Math.Max(0f, F("BarricadeDefPerTier", BarricadeDefPerTier));
		BarricadeLossCutPct = Math.Max(0f, Math.Min(30f, F("BarricadeLossCutPct", BarricadeLossCutPct)));
		Stash = B("Stash", Stash);
		UpgCostStash = Math.Max(0, I("UpgCostStash", UpgCostStash));
		StashModels = S("StashModels", StashModels);
		Bunkhouse = B("Bunkhouse", Bunkhouse);
		UpgCostBunkhouse = Math.Max(0, I("UpgCostBunkhouse", UpgCostBunkhouse));
		BunkMenPerTier = Math.Max(0, Math.Min(10, I("BunkMenPerTier", BunkMenPerTier)));
		BunkM = Math.Max(5f, Math.Min(25f, F("BunkM", BunkM)));
		BunkDeg = F("BunkDeg", BunkDeg);
		CookWagon = B("CookWagon", CookWagon);
		UpgCostCook = Math.Max(0, I("UpgCostCook", UpgCostCook));
		CookLoyaltyPerDay = Math.Max(0, Math.Min(10, I("CookLoyaltyPerDay", CookLoyaltyPerDay)));
		CookM = Math.Max(5f, Math.Min(25f, F("CookM", CookM)));
		CookDeg = F("CookDeg", CookDeg);
		Corral = B("Corral", Corral);
		UpgCostCorral = Math.Max(0, I("UpgCostCorral", UpgCostCorral));
		CorralSparesPerTier = Math.Max(0, Math.Min(10, I("CorralSparesPerTier", CorralSparesPerTier)));
		CorralSpareDelaySec = Math.Max(5, Math.Min(600, I("CorralSpareDelaySec", CorralSpareDelaySec)));
		CorralM = Math.Max(8f, Math.Min(30f, F("CorralM", CorralM)));
		CorralDeg = F("CorralDeg", CorralDeg);
		CampPromptYield = B("CampPromptYield", CampPromptYield);
		CampPromptNearM = Math.Max(2f, Math.Min(40f, F("CampPromptNearM", CampPromptNearM)));
		CampPromptYieldM = Math.Max(0.5f, Math.Min(6f, F("CampPromptYieldM", CampPromptYieldM)));
		LootArea = B("LootArea", LootArea);
		LootAreaGunsM = Math.Max(5f, Math.Min(50f, F("LootAreaGunsM", LootAreaGunsM)));
		OwnBlipLook = B("OwnBlipLook", OwnBlipLook);
		CampBlipSprite = S("CampBlipSprite", CampBlipSprite);
		HideoutBlipSprite = S("HideoutBlipSprite", HideoutBlipSprite);
		CampBlipScale = Math.Max(0.4f, Math.Min(2f, F("CampBlipScale", CampBlipScale)));
		HideoutBlipScale = Math.Max(0.4f, Math.Min(2f, F("HideoutBlipScale", HideoutBlipScale)));
		OnSightClearWording = B("OnSightClearWording", OnSightClearWording);
		OnSight07427.ClearWording07477 = OnSightClearWording;
		ChronicleColour07478 = B("Chronicle.Colour", d: true);
		ChronColour07478.On = ChronicleColour07478;
		WhatHappened07479 = B("WhatHappened", WhatHappened07479);
		WhatHappenedMin07479 = Math.Max(1, Math.Min(30, I("WhatHappenedMinutes", WhatHappenedMin07479)));
		Recap07479.On = WhatHappened07479;
		Recap07479.Minutes = WhatHappenedMin07479;
		OwnMenNamed = B("OwnMenNamed", OwnMenNamed);
		LootAreaAmmo = B("LootAreaAmmo", LootAreaAmmo);
		AmmoReal = B("AmmoReal", AmmoReal);
		AmmoRealCrew = B("AmmoRealCrew", AmmoRealCrew);
		AmmoRealReloadsMin = Math.Max(1, Math.Min(20, I("AmmoRealReloadsMin", AmmoRealReloadsMin)));
		AmmoRealReloadsMax = Math.Max(AmmoRealReloadsMin, Math.Min(30, I("AmmoRealReloadsMax", AmmoRealReloadsMax)));
		AmmoRealRangeM = Math.Max(30f, Math.Min(300f, F("AmmoRealRangeM", AmmoRealRangeM)));
		AmmoLootCap = B("AmmoLootCap", AmmoLootCap);
		AmmoDryChoices = B("AmmoDryChoices", AmmoDryChoices);
		LawClearOnDeath = B("LawClearOnDeath", LawClearOnDeath);
		FavorsInF2 = B("FavorsInF2", FavorsInF2);
		FavourOfferInF2 = B("FavourOfferInF2", FavourOfferInF2);
		FavourKeepSec = Math.Max(10, Math.Min(1800, I("FavourKeepSec", FavourKeepSec)));
		RivalCampsOnMap = B("RivalCampsOnMap", RivalCampsOnMap);
		WorldTabInF2 = B("WorldTabInF2", WorldTabInF2);
		CrewTieLawOnOrder = B("CrewTieLawOnOrder", CrewTieLawOnOrder);
		CrewTieDownedGang = B("CrewTieDownedGang", CrewTieDownedGang);
		TabStripFit07492 = B("TabStripFit", TabStripFit07492);
		OwnMenNeverWitness07493 = B("OwnMenNeverWitness", OwnMenNeverWitness07493);
		SurrenderShield07494 = B("SurrenderShield", SurrenderShield07494);
		LawDefendStaysGang07495 = B("LawDefendStaysGang", LawDefendStaysGang07495);
		CaptiveNoWitness07539 = B("CaptiveNoWitness", CaptiveNoWitness07539);
		RaidFair07539 = B("RaidFair", RaidFair07539);
		AutoEscort07539 = B("AutoEscort", AutoEscort07539);
		GangWarNoBounty07539 = B("GangWarNoBounty", GangWarNoBounty07539);
		LootGunsSeen07539 = B("LootGunsSeen", LootGunsSeen07539);
		TieSkipHeld07539 = B("TieSkipHeld", TieSkipHeld07539);
		LetterNoChurn07539 = B("LetterNoChurn", LetterNoChurn07539);
		CampSafeLaw07539 = B("CampSafeLaw", CampSafeLaw07539);
		WalkIfNoPickup07539 = B("WalkIfNoPickup", WalkIfNoPickup07539);
		TransitIsCaptive07539 = B("TransitIsCaptive", TransitIsCaptive07539);
		TipGuardsEngage07539 = B("TipGuardsEngage", TipGuardsEngage07539);
		TipPay07539 = B("TipPay", TipPay07539);
		EscortLeaveSoon07539 = B("EscortLeaveSoon", EscortLeaveSoon07539);
		CrossRaidsLive07539 = B("CrossRaidsLive", CrossRaidsLive07539);
		CloseJobs07539 = B("CloseJobs", CloseJobs07539);
		CellarUpgrade07539 = B("CellarUpgrade", CellarUpgrade07539);
		BreakOverTime07539 = B("BreakOverTime", BreakOverTime07539);
		QuestGen.CloseJobs07539 = CloseJobs07539;
		GoHomeAlways07539 = B("GoHomeAlways", GoHomeAlways07539);
		RaidLawCeasefireFix07496 = B("RaidLawCeasefireFix", RaidLawCeasefireFix07496);
		JoinsReallyRecruit07497 = B("JoinsReallyRecruit", JoinsReallyRecruit07497);
		CampMenPatchCaptives07498 = B("CampMenPatchCaptives", CampMenPatchCaptives07498);
		CrewActsOnGrit07540 = B("CrewActsOnGrit", CrewActsOnGrit07540);
		RivalsLeaveCamp07498 = B("RivalsLeaveCamp", RivalsLeaveCamp07498);
		LetterDates07499 = B("LetterDates", LetterDates07499);
		LetterDays07499 = Math.Max(1, Math.Min(30, I("LetterDays", LetterDays07499)));
		GangHistory07500 = B("GangHistory", GangHistory07500);
		LawClockFix07501 = B("LawClockFix", LawClockFix07501);
		CrewTieDownedCap07502 = B("CrewTieDownedCap", CrewTieDownedCap07502);
		TabStripSqueeze07503 = B("TabStripSqueeze", TabStripSqueeze07503);
		HideoutTearDown07504 = B("HideoutTearDown", HideoutTearDown07504);
		LawTreatRespect07505 = B("LawTreatRespect", LawTreatRespect07505);
		RivalCampTentIcon07506 = B("RivalCampTentIcon", RivalCampTentIcon07506);
		LootWalkFix07507 = B("LootWalkFix", LootWalkFix07507);
		FleeLawWithYou07508 = B("FleeLawWithYou", FleeLawWithYou07508);
		SharedGangTimer07509 = B("SharedGangTimer", SharedGangTimer07509);
		SharedGangTimerMin07509 = I("SharedGangTimerMin", SharedGangTimerMin07509);
		DownStaysPut07510 = B("DownStaysPut", DownStaysPut07510);
		RecruitRealName07511 = B("RecruitRealName", RecruitRealName07511);
		OneLifeName07513 = B("OneLifeName", OneLifeName07513);
		JoinFreesCaptive07514 = B("JoinFreesCaptive", JoinFreesCaptive07514);
		CutLooseWalkOut07515 = B("CutLooseWalkOut", CutLooseWalkOut07515);
		CampMedicFix07516 = B("CampMedicFix", CampMedicFix07516);
		RecruitKeepsGuns07517 = B("RecruitKeepsGuns", RecruitKeepsGuns07517);
		OwnFireOnly07518 = B("OwnFireOnly", OwnFireOnly07518);
		CampChestTab07518 = B("CampChestTab", CampChestTab07518);
		CampExplain07518 = B("CampExplain", CampExplain07518);
		HubReadable07521 = B("HubReadable", HubReadable07521);
		LedgerFold07538 = B("LedgerFold", LedgerFold07538);
		ProtectionPayMult07538 = F("ProtectionPayMult", ProtectionPayMult07538);
		DuesPileUp07538 = B("DuesPileUp", DuesPileUp07538);
		UpgStatus07538 = B("UpgStatus", UpgStatus07538);
		NemSkipUnchanged07522 = B("NemSkipUnchanged", NemSkipUnchanged07522);
		HeatKills07523 = B("HeatKills", HeatKills07523);
		SlowerSave07524 = B("SlowerSave", SlowerSave07524);
		CrewNoSnitch07525 = B("CrewNoSnitch", CrewNoSnitch07525);
		EmptyCampsUnmarked07526 = B("EmptyCampsUnmarked", EmptyCampsUnmarked07526);
		StockFromChest07527 = B("StockFromChest", StockFromChest07527);
		RealControlNative07528 = B("RealControlNative", RealControlNative07528);
		RescueIsYours07529 = B("RescueIsYours", RescueIsYours07529);
		FoldSections07530 = B("FoldSections", FoldSections07530);
		DarkerHub07530 = B("DarkerHub", DarkerHub07530);
		HumanResources07531 = B("HumanResources", HumanResources07531);
		HorseFromAnywhere07532 = B("HorseFromAnywhere", HorseFromAnywhere07532);
		CampHereBus07533 = B("CampHereBus", CampHereBus07533);
		AllBusinesses07534 = B("AllBusinesses", AllBusinesses07534);
		TurfHours07535 = B("TurfHours", TurfHours07535);
		RivalPush07536 = B("RivalPush", RivalPush07536);
		BizZonesOnly07536 = B("BizZonesOnly", BizZonesOnly07536);
		OneNameNemesis07537 = B("OneNameNemesis", OneNameNemesis07537);
		EscortNeverDrop07537 = B("EscortNeverDrop", EscortNeverDrop07537);
		NorwoodBack07537 = B("NorwoodBack", NorwoodBack07537);
		TurfShareBus07537 = B("TurfShareBus", TurfShareBus07537);
		OwnerNames07537 = B("OwnerNames", OwnerNames07537);
		OwnerLaw07537 = B("OwnerLaw", OwnerLaw07537);
		OwnerCaptives07537 = B("OwnerCaptives", OwnerCaptives07537);
		CaptivesSection07537 = B("CaptivesSection", CaptivesSection07537);
		OwnerBuses07537 = B("OwnerBuses", OwnerBuses07537);
		OutfitScript.AllBusinesses07534 = AllBusinesses07534;
		MenuFold07530.On = FoldSections07530;
		MenuFold07530.Darker = DarkerHub07530;
		Store.SaveGapMs07524 = SlowerSave07524 ? 20000 : 4000;
		BodyGuns07519 = B("BodyGuns", BodyGuns07519);
		BodyGunsCarry07519 = Math.Max(1, Math.Min(6, I("BodyGunsCarry", BodyGunsCarry07519)));
		LawOnlyRealCrimes07520 = B("LawOnlyRealCrimes", LawOnlyRealCrimes07520);
		FavourCard07512 = B("FavourCard", FavourCard07512);
		AmmoDrySurrenderPct = Math.Max(5, Math.Min(95, I("AmmoDrySurrenderPct", AmmoDrySurrenderPct)));
		CrewCarryGuns = Math.Max(0, Math.Min(20, I("CrewCarryGuns", CrewCarryGuns)));
		RideDouble = B("RideDouble", RideDouble);
		RideDoubleM = Math.Max(2f, Math.Min(15f, F("RideDoubleM", RideDoubleM)));
		CrewPatrol = B("CrewPatrol", CrewPatrol);
		CrewPatrolMen = Math.Max(1, Math.Min(4, I("CrewPatrolMen", CrewPatrolMen)));
		RatContactLeaveM = Math.Max(5f, Math.Min(60f, F("RatContactLeaveM", RatContactLeaveM)));
		RescueRobberyPct = Math.Max(0, Math.Min(100, I("RescueRobberyPct", RescueRobberyPct)));
		EscortRoadblockSpawnM = Math.Max(60f, Math.Min(300f, F("EscortRoadblockSpawnM", EscortRoadblockSpawnM)));
		EscortRoadblockSpringM = Math.Max(10f, Math.Min(80f, F("EscortRoadblockSpringM", EscortRoadblockSpringM)));
		HideoutPropMax = Math.Max(0, Math.Min(20, I("HideoutPropMax", HideoutPropMax)));
		HideoutSpreadM = Math.Max(4f, F("HideoutSpreadM", HideoutSpreadM));
		HideoutEconHit = Math.Max(0.0, D("HideoutEconHit", HideoutEconHit));
		HideoutStandingDown = Math.Max(0.0, D("HideoutStandingDown", HideoutStandingDown));
		MsgPay = Math.Max(0, I("MsgPay", MsgPay));
		MsgRespect = I("MsgRespect", MsgRespect);
		MsgKillRespect = I("MsgKillRespect", MsgKillRespect);
		MsgFriendsMax = Math.Max(0, I("MsgFriendsMax", MsgFriendsMax));
		MsgKillPayMult = Math.Max(0.0, D("MsgKillPayMult", MsgKillPayMult));
		MsgShockAt = F("MsgShockAt", MsgShockAt);
		MsgBloodBelow = F("MsgBloodBelow", MsgBloodBelow);
		RatSuspects = Math.Max(2, Math.Min(5, I("RatSuspects", RatSuspects)));
		RatPay = Math.Max(0, I("RatPay", RatPay));
		RatRespect = I("RatRespect", RatRespect);
		RatKillRespectCut = I("RatKillRespectCut", RatKillRespectCut);
		RatWrongLoss = Math.Max(0, I("RatWrongLoss", RatWrongLoss));
		RatMaxWrong = Math.Max(1, I("RatMaxWrong", RatMaxWrong));
		RatClueChancePct = Math.Max(0, Math.Min(100, I("RatClueChancePct", RatClueChancePct)));
		RatInterrogateTruthPct = Math.Max(0, Math.Min(100, I("RatInterrogateTruthPct", RatInterrogateTruthPct)));
		RatStandingDown = Math.Max(0.0, D("RatStandingDown", RatStandingDown));
		RatSpreadMinM = F("RatSpreadMinM", RatSpreadMinM);
		RatSpreadMaxM = Math.Max(RatSpreadMinM + 1f, F("RatSpreadMaxM", RatSpreadMaxM));
		RatPromptM = F("RatPromptM", RatPromptM);
		RatScenario = S("RatScenario", RatScenario);
	}

	private void Load0747()
	{
		IntimEnabled = B("IntimEnabled", IntimEnabled);
		IntimScanMs = Math.Max(100, I("IntimScanMs", IntimScanMs));
		IntimPromptM = F("IntimPromptM", IntimPromptM);
		KneelLeaveM = F("KneelLeaveM", KneelLeaveM);
		ExecWitnessM = F("ExecWitnessM", ExecWitnessM);
		KneelDict = S("KneelDict", KneelDict);
		KneelAnim = S("KneelAnim", KneelAnim);
		ExecFear = D("ExecFear", ExecFear);
		ExecFearPerWitness = D("ExecFearPerWitness", ExecFearPerWitness);
		LetGoFear = D("LetGoFear", LetGoFear);
		ExecWitnessCap = Math.Max(0, I("ExecWitnessCap", ExecWitnessCap));
		ExecRespectLoss = I("ExecRespectLoss", ExecRespectLoss);
		ExecStandingDown = D("ExecStandingDown", ExecStandingDown);
		ExecRetaliateBasePct = D("ExecRetaliateBasePct", ExecRetaliateBasePct);
		DisplayFear = D("DisplayFear", DisplayFear);
		DisplayExecutedMult = D("DisplayExecutedMult", DisplayExecutedMult);
		DisplayStandingDown = D("DisplayStandingDown", DisplayStandingDown);
		DisplayRetaliateBasePct = D("DisplayRetaliateBasePct", DisplayRetaliateBasePct);
		DisplayMinShare = I("DisplayMinShare", DisplayMinShare);
		ReactTemperBonusPct = D("ReactTemperBonusPct", ReactTemperBonusPct);
		ReactQuirkBonusPct = D("ReactQuirkBonusPct", ReactQuirkBonusPct);
		ReactFearDeterPerPt = D("ReactFearDeterPerPt", ReactFearDeterPerPt);
		ReactMinPct = D("ReactMinPct", ReactMinPct);
		ReactMaxPct = D("ReactMaxPct", ReactMaxPct);
		ReactRaidBoostHours = D("ReactRaidBoostHours", ReactRaidBoostHours);
		ReactBackoffShare = I("ReactBackoffShare", ReactBackoffShare);
		FamilyCooldownHours = D("FamilyCooldownHours", FamilyCooldownHours);
		FamilyQuietHours = D("FamilyQuietHours", FamilyQuietHours);
		FamilyFear = D("FamilyFear", FamilyFear);
		FamilyStandingDown = D("FamilyStandingDown", FamilyStandingDown);
	}

	private void Load0748()
	{
		OpiumEnabled = B("OpiumEnabled", OpiumEnabled);
		OpiumBuyX = F("OpiumBuyX", OpiumBuyX);
		OpiumBuyY = F("OpiumBuyY", OpiumBuyY);
		OpiumBuyZ = F("OpiumBuyZ", OpiumBuyZ);
		OpiumBuyRadius = Math.Max(1f, F("OpiumBuyRadius", OpiumBuyRadius));
		OpiumBuyUnits = Math.Max(1, I("OpiumBuyUnits", OpiumBuyUnits));
		OpiumBuyCents = Math.Max(0, I("OpiumBuyCents", OpiumBuyCents));
		OpiumMaxRaw = Math.Max(1, I("OpiumMaxRaw", OpiumMaxRaw));
		OpiumPerManPerDay = Math.Max(0, I("OpiumPerManPerDay", OpiumPerManPerDay));
		OpiumSellCents = Math.Max(0, I("OpiumSellCents", OpiumSellCents));
		OpiumMinShare = I("OpiumMinShare", OpiumMinShare);
		OpiumRivalNoticeUnits = I("OpiumRivalNoticeUnits", OpiumRivalNoticeUnits);
		OpiumRivalPushPct = Math.Max(0, Math.Min(100, I("OpiumRivalPushPct", OpiumRivalPushPct)));
		OpiumBustRespect = I("OpiumBustRespect", OpiumBustRespect);
		OpiumCutHours = Math.Max(0.0, D("OpiumCutHours", OpiumCutHours));
		OpiumCutYield = Math.Max(0.0, D("OpiumCutYield", OpiumCutYield));
		OpiumBustBasePct = D("OpiumBustBasePct", OpiumBustBasePct);
		OpiumBustPerUnit = D("OpiumBustPerUnit", OpiumBustPerUnit);
		OpiumBustMaxPct = D("OpiumBustMaxPct", OpiumBustMaxPct);
		OpiumPaidLawMult = D("OpiumPaidLawMult", OpiumPaidLawMult);
		OpiumPaidLawDays = D("OpiumPaidLawDays", OpiumPaidLawDays);
		OpiumRespectHidePerPt = D("OpiumRespectHidePerPt", OpiumRespectHidePerPt);
		OpiumBustHeat = D("OpiumBustHeat", OpiumBustHeat);
		OpiumFearPricePerPt = D("OpiumFearPricePerPt", OpiumFearPricePerPt);
		OpiumRespectPerUnit = Math.Max(0.0, D("OpiumRespectPerUnit", OpiumRespectPerUnit));
		OpiumRivalStandingPerUnit = Math.Max(0.0, D("OpiumRivalStandingPerUnit", OpiumRivalStandingPerUnit));
		BizEnabled = B("BizEnabled", BizEnabled);
		HouseEnabled = B("HouseEnabled", HouseEnabled);
		BizBase = D("BizBase", BizBase);
		BizPerOtherShare = D("BizPerOtherShare", BizPerOtherShare);
		BizRespectDiscountPerPt = D("BizRespectDiscountPerPt", BizRespectDiscountPerPt);
		BizMinPriceMult = D("BizMinPriceMult", BizMinPriceMult);
		BizPayEveryDays = Math.Max(1.0, D("BizPayEveryDays", BizPayEveryDays));
		BizRespectIncomePerPt = D("BizRespectIncomePerPt", BizRespectIncomePerPt);
		BizWeeklyCents = Math.Max(0, I("BizWeeklyCents", BizWeeklyCents));
		BizShareGain = I("BizShareGain", BizShareGain);
		BizWeeklyShare = I("BizWeeklyShare", BizWeeklyShare);
		BizLosePct = Math.Max(0, Math.Min(100, I("BizLosePct", BizLosePct)));
		HouseBase = D("HouseBase", HouseBase);
		HousePerOtherShare = D("HousePerOtherShare", HousePerOtherShare);
		HouseUseM = Math.Max(2f, F("HouseUseM", HouseUseM));
		HouseBlipStyle = S("HouseBlipStyle", HouseBlipStyle);
	}

	private void Load0749()
	{
		FuneralsEnabled = B("FuneralsEnabled", FuneralsEnabled);
		FuneralTickMs = Math.Max(500, I("FuneralTickMs", FuneralTickMs));
		FuneralDigMs = Math.Max(2000, I("FuneralDigMs", FuneralDigMs));
		FuneralGatherMs = Math.Max(0, I("FuneralGatherMs", FuneralGatherMs));
		FuneralStandMs = Math.Max(1000, I("FuneralStandMs", FuneralStandMs));
		FuneralMournersMax = Math.Max(0, I("FuneralMournersMax", FuneralMournersMax));
		FuneralListMax = Math.Max(1, I("FuneralListMax", FuneralListMax));
		FuneralGravesKept = Math.Max(1, I("FuneralGravesKept", FuneralGravesKept));
		FuneralPromptM = Math.Max(0.5f, F("FuneralPromptM", FuneralPromptM));
		FuneralGatherM = F("FuneralGatherM", FuneralGatherM);
		FuneralStandM = Math.Max(1f, F("FuneralStandM", FuneralStandM));
		FuneralAttendSlackM = F("FuneralAttendSlackM", FuneralAttendSlackM);
		FuneralNearCampM = F("FuneralNearCampM", FuneralNearCampM);
		FuneralDigScenario = S("FuneralDigScenario", FuneralDigScenario);
		FuneralMournScenario = S("FuneralMournScenario", FuneralMournScenario);
		LoyaltyPerFuneral = F("LoyaltyPerFuneral", LoyaltyPerFuneral);
		FuneralDaysServedK = F("FuneralDaysServedK", FuneralDaysServedK);
		FuneralDaysCap = Math.Max(0f, F("FuneralDaysCap", FuneralDaysCap));
		FuneralAttendeeK = F("FuneralAttendeeK", FuneralAttendeeK);
		FuneralLateMult = F("FuneralLateMult", FuneralLateMult);
		FuneralGraceHours = Math.Max(1f, F("FuneralGraceHours", FuneralGraceHours));
		SkipFuneralLoyaltyLoss = F("SkipFuneralLoyaltyLoss", SkipFuneralLoyaltyLoss);
		FuneralLikedMult = F("FuneralLikedMult", FuneralLikedMult);
		FuneralLikedLoyalty = I("FuneralLikedLoyalty", FuneralLikedLoyalty);
		FuneralLikedDays = F("FuneralLikedDays", FuneralLikedDays);
		FuneralNerveHit = Math.Max(0, I("FuneralNerveHit", FuneralNerveHit));
		FuneralNerveEveryHours = Math.Max(1f, F("FuneralNerveEveryHours", FuneralNerveEveryHours));
		FuneralNerveAfterHours = F("FuneralNerveAfterHours", FuneralNerveAfterHours);
		FuneralGraveAngle = F("FuneralGraveAngle", FuneralGraveAngle);
		FuneralGraveDist = F("FuneralGraveDist", FuneralGraveDist);
		FuneralGraveStep = F("FuneralGraveStep", FuneralGraveStep);
		FuneralGravesPerRow = Math.Max(1, I("FuneralGravesPerRow", FuneralGravesPerRow));
		GraveModels = S("GraveModels", GraveModels);
	}

	private void Load0750()
	{
		UpgEnabled = B("UpgEnabled", UpgEnabled);
		UpgMaxTier = Math.Max(1, I("UpgMaxTier", UpgMaxTier));
		UpgTickMs = Math.Max(100, I("UpgTickMs", UpgTickMs));
		UpgPropMax = Math.Max(0, I("UpgPropMax", UpgPropMax));
		GravePropMax = Math.Max(0, I("GravePropMax", GravePropMax));
		UpgFlatTries = Math.Max(1, I("UpgFlatTries", UpgFlatTries));
		UpgCostTents = I("UpgCostTents", UpgCostTents);
		UpgCostLookout = I("UpgCostLookout", UpgCostLookout);
		UpgCostCell = I("UpgCostCell", UpgCostCell);
		UpgCostCot = I("UpgCostCot", UpgCostCot);
		UpgCostHitch = I("UpgCostHitch", UpgCostHitch);
		CostPerTierMult = Math.Max(1f, F("CostPerTierMult", CostPerTierMult));
		UpkeepPerTierCents = Math.Max(0, I("UpkeepPerTierCents", UpkeepPerTierCents));
		UpkeepGraceDays = Math.Max(1, I("UpkeepGraceDays", UpkeepGraceDays));
		RaidDamagePct = I("RaidDamagePct", RaidDamagePct);
		RaidDamageWinPct = I("RaidDamageWinPct", RaidDamageWinPct);
		RepairCostPct = F("RepairCostPct", RepairCostPct);
		RelocateKeepPct = Math.Max(0f, Math.Min(100f, F("RelocateKeepPct", RelocateKeepPct)));
		UpgRelocateM = F("UpgRelocateM", UpgRelocateM);
		TentMaxMenPerTier = I("TentMaxMenPerTier", TentMaxMenPerTier);
		LookoutWarnSecPerTier = F("LookoutWarnSecPerTier", LookoutWarnSecPerTier);
		LookoutPaperDefPerTier = F("LookoutPaperDefPerTier", LookoutPaperDefPerTier);
		CellEscapePerTier = F("CellEscapePerTier", CellEscapePerTier);
		CotHealPerTier = F("CotHealPerTier", CotHealPerTier);
		HitchCorePerTier = F("HitchCorePerTier", HitchCorePerTier);
		HitchTickMs = Math.Max(1000, I("HitchTickMs", HitchTickMs));
		HitchCoreMax = I("HitchCoreMax", HitchCoreMax);
		HitchRangeMult = F("HitchRangeMult", HitchRangeMult);
		UpgRingM = F("UpgRingM", UpgRingM);
		UpgRingStartDeg = F("UpgRingStartDeg", UpgRingStartDeg);
		UpgTierSpacingM = F("UpgTierSpacingM", UpgTierSpacingM);
		UpgFlatProbeM = F("UpgFlatProbeM", UpgFlatProbeM);
		UpgFlatMaxM = F("UpgFlatMaxM", UpgFlatMaxM);
		UpgMaxDzM = F("UpgMaxDzM", UpgMaxDzM);
		UpgFlatStepDeg = F("UpgFlatStepDeg", UpgFlatStepDeg);
		CampRootAboveGroundM = F("CampRootAboveGroundM", CampRootAboveGroundM);
		LookoutStandM = F("LookoutStandM", LookoutStandM);
		LookoutScenario = S("LookoutScenario", LookoutScenario);
		TentModels = S("TentModels", TentModels);
		LookoutModels = S("LookoutModels", LookoutModels);
		CellModels = S("CellModels", CellModels);
		CotModels = S("CotModels", CotModels);
		HitchModels = S("HitchModels", HitchModels);
	}

	private void Load0751()
	{
		MedicsEnabled = B("MedicsEnabled", MedicsEnabled);
		MedicAuto = B("MedicAuto", MedicAuto);
		MedicRollMin = Math.Max(0, Math.Min(100, I("MedicRollMin", MedicRollMin)));
		MedicRollMax = Math.Max(MedicRollMin, Math.Min(100, I("MedicRollMax", MedicRollMax)));
		MedicAutoMinSkill = I("MedicAutoMinSkill", MedicAutoMinSkill);
		MedicTickMs = Math.Max(250, I("MedicTickMs", MedicTickMs));
		MedicRenavMs = Math.Max(500, I("MedicRenavMs", MedicRenavMs));
		MedicJobTimeoutMs = Math.Max(10000, I("MedicJobTimeoutMs", MedicJobTimeoutMs));
		MedicPatientCooldownMs = Math.Max(0, I("MedicPatientCooldownMs", MedicPatientCooldownMs));
		MedicAskListMax = Math.Max(1, I("MedicAskListMax", MedicAskListMax));
		MedicGrowPerJob = F("MedicGrowPerJob", MedicGrowPerJob);
		MedicMinSeverity = F("MedicMinSeverity", MedicMinSeverity);
		MedicAskSevShare = F("MedicAskSevShare", MedicAskSevShare);
		MedicChainSevShare = F("MedicChainSevShare", MedicChainSevShare);
		MedicAutoRangeM = F("MedicAutoRangeM", MedicAutoRangeM);
		MedicReachM = Math.Max(0.5f, Math.Min(1.95f, F("MedicReachM", MedicReachM)));
		MedicStopShare = F("MedicStopShare", MedicStopShare);
		MedicWalkBlend = F("MedicWalkBlend", MedicWalkBlend);
		MedicCotRangeMult = F("MedicCotRangeMult", MedicCotRangeMult);
		MedicNoMedsSkillCap = F("MedicNoMedsSkillCap", MedicNoMedsSkillCap);
		MedicPaperCutPct = F("MedicPaperCutPct", MedicPaperCutPct);
		MedicNoMedsPaperMult = F("MedicNoMedsPaperMult", MedicNoMedsPaperMult);
		MedicPaperCooldownHours = F("MedicPaperCooldownHours", MedicPaperCooldownHours);
		MedsPerJob = Math.Max(0, I("MedsPerJob", MedsPerJob));
		MedsBuyUnits = Math.Max(1, I("MedsBuyUnits", MedsBuyUnits));
		MedsBuyCents = Math.Max(0, I("MedsBuyCents", MedsBuyCents));
	}

	private void Load0752()
	{
		IntimViaHostage = B("IntimViaHostage", IntimViaHostage);
		BridgeLookupMs = Math.Max(250, I("BridgeLookupMs", BridgeLookupMs));
		FightCheckMs = Math.Max(100, I("FightCheckMs", FightCheckMs));
		FightGraceMs = Math.Max(0, I("FightGraceMs", FightGraceMs));
		FightScanM = Math.Max(0f, F("FightScanM", FightScanM));
		MedicMaxChain = Math.Max(1, I("MedicMaxChain", MedicMaxChain));
		MedicMinSevDrop = Math.Max(0f, F("MedicMinSevDrop", MedicMinSevDrop));
		MedicFutileCooldownMs = Math.Max(0, I("MedicFutileCooldownMs", MedicFutileCooldownMs));
	}

	private void Load0753()
	{
		CampHelloNote = B("CampHelloNote", CampHelloNote);
		Page2ListRefreshMs = Math.Max(0, I("Page2ListRefreshMs", Page2ListRefreshMs));
		ShackleControl = S("ShackleControl", ShackleControl);
		QList = B("QList", QList);
		ShackleInHostageG = B("ShackleInHostageG", ShackleInHostageG);
		QListHoldMs = Math.Max(250, Math.Min(2000, I("QListHoldMs", QListHoldMs)));
		QListPersonNeedsAim = B("QListPersonNeedsAim", QListPersonNeedsAim);
		string u = (ShackleControl ?? "").Trim().ToUpperInvariant();
		if (u.Length != 0)
		{
			switch (u)
			{
			default:
				return;
			case "INPUT_OPEN_JOURNAL":
			case "INPUT_CONTEXT_X":
			case "INPUT_RELOAD":
			case "INPUT_INTERACT_OPTION1":
			case "INPUT_ENTER":
			case "INPUT_MELEE_ATTACK":
			case "INPUT_MELEE_GRAPPLE":
			case "INPUT_WHISTLE":
				break;
			}
		}
		ShackleControl = "INPUT_CONTEXT_A";
	}

	private void Load0754()
	{
		SkipHostageHeld = B("SkipHostageHeld", SkipHostageHeld);
		PostTroubleLocalM = Math.Max(5f, F("PostTroubleLocalM", PostTroubleLocalM));
	}

	private void Load0755()
	{
		TurfCapEnabled = B("TurfCapEnabled", TurfCapEnabled);
		TurfMaxRivals = Math.Max(1, Math.Min(3, I("TurfMaxRivals", TurfMaxRivals)));
		TurfEntryFloor = Math.Max(0, Math.Min(50, I("TurfEntryFloor", TurfEntryFloor)));
		TurfChallengeMult = Math.Max(0f, Math.Min(2f, F("TurfChallengeMult", TurfChallengeMult)));
		TurfChallengeEntryShare = Math.Max(0, Math.Min(30, I("TurfChallengeEntryShare", TurfChallengeEntryShare)));
		TurfCreepDays = Math.Max(1, Math.Min(60, I("TurfCreepDays", TurfCreepDays)));
		TurfCreepPoints = Math.Max(0, Math.Min(20, I("TurfCreepPoints", TurfCreepPoints)));
		TurfCreepEven = Math.Max(0, Math.Min(100, I("TurfCreepEven", TurfCreepEven)));
		TurfSkirmishLive = B("TurfSkirmishLive", TurfSkirmishLive);
		TurfSkirmishMenPerSide = Math.Max(1, Math.Min(4, I("TurfSkirmishMenPerSide", TurfSkirmishMenPerSide)));
		TurfSkirmishMaxPeds = Math.Max(2, Math.Min(8, I("TurfSkirmishMaxPeds", TurfSkirmishMaxPeds)));
		TurfSkirmishSkipIfOursOver = Math.Max(0, I("TurfSkirmishSkipIfOursOver", TurfSkirmishSkipIfOursOver));
		TurfSkirmishMinM = Math.Max(30f, F("TurfSkirmishMinM", TurfSkirmishMinM));
		TurfSkirmishMaxM = Math.Max(TurfSkirmishMinM + 10f, F("TurfSkirmishMaxM", TurfSkirmishMaxM));
		TurfSkirmishGapM = Math.Max(6f, Math.Min(40f, F("TurfSkirmishGapM", TurfSkirmishGapM)));
		TurfSkirmishLeaveM = Math.Max(TurfSkirmishMaxM + 20f, F("TurfSkirmishLeaveM", TurfSkirmishLeaveM));
		TurfSkirmishSwing = Math.Max(0, Math.Min(3, I("TurfSkirmishSwing", TurfSkirmishSwing)));
		TurfSkirmishLifeMs = Math.Max(30000, I("TurfSkirmishLifeMs", TurfSkirmishLifeMs));
		TurfSkirmishAmmo = Math.Max(6, I("TurfSkirmishAmmo", TurfSkirmishAmmo));
		TurfSharesWidth = Math.Max(36, Math.Min(70, I("TurfSharesWidth", TurfSharesWidth)));
	}

	private void Load0756()
	{
		DoctorMedsEnabled = B("DoctorMedsEnabled", DoctorMedsEnabled);
		DoctorCheckMs = Math.Max(100, I("DoctorCheckMs", DoctorCheckMs));
		CampMedsMax = Math.Max(0, I("CampMedsMax", CampMedsMax));
		RecoverMedsUnits = Math.Max(0, I("RecoverMedsUnits", RecoverMedsUnits));
		MedicDoctorCooldownMs = Math.Max(10000, I("MedicDoctorCooldownMs", MedicDoctorCooldownMs));
	}

	private void Load0757()
	{
		CampRaidSkipGameMin = Math.Max(5, I("CampRaidSkipGameMin", CampRaidSkipGameMin));
		CampRaidWakeGraceMs = Math.Max(0, I("CampRaidWakeGraceMs", CampRaidWakeGraceMs));
		CampRaidMinWarnMs = Math.Max(0, I("CampRaidMinWarnMs", CampRaidMinWarnMs));
		CampRaidMaxDeferMs = Math.Max(30000, I("CampRaidMaxDeferMs", CampRaidMaxDeferMs));
		CampRaidHoldStepMs = Math.Max(250, I("CampRaidHoldStepMs", CampRaidHoldStepMs));
		CampRaidSleepPaper = B("CampRaidSleepPaper", CampRaidSleepPaper);
		CampRaidWarnShowSize = B("CampRaidWarnShowSize", CampRaidWarnShowSize);
		CampRaidUnstick = B("CampRaidUnstick", CampRaidUnstick);
		CampUnstickOnHit = B("CampUnstickOnHit", CampUnstickOnHit);
		CampRaidUnstickHardMs = Math.Max(500, I("CampRaidUnstickHardMs", CampRaidUnstickHardMs));
		CampRaidUnstickLogMs = Math.Max(500, I("CampRaidUnstickLogMs", CampRaidUnstickLogMs));
		CampRaidEmptyClearMs = Math.Max(1000, I("CampRaidEmptyClearMs", CampRaidEmptyClearMs));
		CampRaidLeaveSlackM = Math.Max(0f, F("CampRaidLeaveSlackM", CampRaidLeaveSlackM));
		CampRaidEdgeMinM = Math.Max(10f, F("CampRaidEdgeMinM", CampRaidEdgeMinM));
		CampRaidEdgeMaxM = Math.Max(CampRaidEdgeMinM + 5f, F("CampRaidEdgeMaxM", CampRaidEdgeMaxM));
		CampRaidEdgeSpreadDeg = Math.Max(0f, Math.Min(360f, F("CampRaidEdgeSpreadDeg", CampRaidEdgeSpreadDeg)));
		CampRaidTownAvoidM = Math.Max(0f, F("CampRaidTownAvoidM", CampRaidTownAvoidM));
		CampRaidEdgeTries = Math.Max(1, I("CampRaidEdgeTries", CampRaidEdgeTries));
		CampRaidCalmPosts = B("CampRaidCalmPosts", CampRaidCalmPosts);
		CampRaidCeasefireEnds = B("CampRaidCeasefireEnds", CampRaidCeasefireEnds);
		CampRaidCalmAfterMs = Math.Max(0, I("CampRaidCalmAfterMs", CampRaidCalmAfterMs));
		CampRaidCalmActDelayMs = Math.Max(0, I("CampRaidCalmActDelayMs", CampRaidCalmActDelayMs));
		CampRaidCalmLogMs = Math.Max(500, I("CampRaidCalmLogMs", CampRaidCalmLogMs));
		CampRaidPostRaidRel = Math.Max(0, Math.Min(5, I("CampRaidPostRaidRel", CampRaidPostRaidRel)));
		CampRaidPostRaidRelAfter = Math.Max(0, Math.Min(5, I("CampRaidPostRaidRelAfter", CampRaidPostRaidRelAfter)));
		CampRaidCalmM = Math.Max(10f, F("CampRaidCalmM", CampRaidCalmM));
		FavourClaimName = B("FavourClaimName", FavourClaimName);
		FavourClaimNote = S("FavourClaimNote", FavourClaimNote);
		FavourRespawnAwayM = Math.Max(0f, F("FavourRespawnAwayM", FavourRespawnAwayM));
		FavourMaxRespawns = Math.Max(0, I("FavourMaxRespawns", FavourMaxRespawns));
		PostCollectorRunOffM = Math.Max(2f, F("PostCollectorRunOffM", PostCollectorRunOffM));
		PostCollectorNeedsYou = B("PostCollectorNeedsYou", PostCollectorNeedsYou);
		IntimStrangerTemper = B("IntimStrangerTemper", IntimStrangerTemper);
	}

	private double Dd(string k, double d)
	{
		if (!IniTry07422(k, out var s) || !double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var r))
		{
			return d;
		}
		return r;
	}

	private void Load0758()
	{
		ReleaseEnabled = B("ReleaseEnabled", ReleaseEnabled);
		DebtMergeHandlers = B("DebtMergeHandlers", DebtMergeHandlers);
		HealSelfHarmNoDebt = B("HealSelfHarmNoDebt", HealSelfHarmNoDebt);
		HealDebtScore = Math.Max(0.0, Dd("HealDebtScore", HealDebtScore));
		ReleaseBaseLetGo = Math.Max(0.0, Dd("ReleaseBaseLetGo", ReleaseBaseLetGo));
		ReleaseBaseReleased = Math.Max(0.0, Dd("ReleaseBaseReleased", ReleaseBaseReleased));
		ReleaseBaseKneel = Math.Max(0.0, Dd("ReleaseBaseKneel", ReleaseBaseKneel));
		ReleaseBaseCell = Math.Max(0.0, Dd("ReleaseBaseCell", ReleaseBaseCell));
		ReleaseBaseLapsedDistance = Math.Max(0.0, Dd("ReleaseBaseLapsedDistance", ReleaseBaseLapsedDistance));
		ReleaseBaseLapsedUncovered = Math.Max(0.0, Dd("ReleaseBaseLapsedUncovered", ReleaseBaseLapsedUncovered));
		ReleaseHurtWeight = Math.Max(0.0, Dd("ReleaseHurtWeight", ReleaseHurtWeight));
		ReleaseSelfHarmMult = Math.Max(0.0, Dd("ReleaseSelfHarmMult", ReleaseSelfHarmMult));
		ReleaseDownSeverity = Math.Max(0.0, Math.Min(1.0, Dd("ReleaseDownSeverity", ReleaseDownSeverity)));
		ReleaseRepeatMult = Math.Max(0.0, Math.Min(1.0, Dd("ReleaseRepeatMult", ReleaseRepeatMult)));
		ReleaseTraitMults = S("ReleaseTraitMults", ReleaseTraitMults);
		ReleaseTraitMult.Clear();
		string[] array = (ReleaseTraitMults ?? "").Split(',');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq > 0 && double.TryParse(part.Substring(eq + 1).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
			{
				ReleaseTraitMult[part.Substring(0, eq).Trim()] = Math.Max(0.0, v);
			}
		}
		ReleaseFarmWindowSec = Math.Max(0, I("ReleaseFarmWindowSec", ReleaseFarmWindowSec));
		ReleaseFarmMinSeverity = Math.Max(0.0, Dd("ReleaseFarmMinSeverity", ReleaseFarmMinSeverity));
		ReleaseFarmMult = Math.Max(0.0, Math.Min(1.0, Dd("ReleaseFarmMult", ReleaseFarmMult)));
		ReleaseMinScore = Math.Max(0.0, Dd("ReleaseMinScore", ReleaseMinScore));
		ReleaseOutcomeMinScore = Math.Max(0.0, Dd("ReleaseOutcomeMinScore", ReleaseOutcomeMinScore));
		ReleaseGangCapPerDay = Math.Max(0.0, Dd("ReleaseGangCapPerDay", ReleaseGangCapPerDay));
		DebtScoreMax = Math.Max(0.1, Dd("DebtScoreMax", DebtScoreMax));
		OwesFullScore = Math.Max(0.1, Dd("OwesFullScore", OwesFullScore));
		ReleaseDedupeMs = Math.Max(0, I("ReleaseDedupeMs", ReleaseDedupeMs));
		ReleaseCellWindowMs = Math.Max(0, I("ReleaseCellWindowMs", ReleaseCellWindowMs));
		DebtKeep = Math.Max(10, I("DebtKeep", DebtKeep));
		ReleaseGratefulW = I("ReleaseGratefulW", ReleaseGratefulW);
		ReleaseTurnsW = I("ReleaseTurnsW", ReleaseTurnsW);
		ReleaseJoinsW = I("ReleaseJoinsW", ReleaseJoinsW);
		ReleaseResentW = I("ReleaseResentW", ReleaseResentW);
		ReleaseResentTemperW = I("ReleaseResentTemperW", ReleaseResentTemperW);
		ReleaseJoinsCowardW = I("ReleaseJoinsCowardW", ReleaseJoinsCowardW);
		ReleaseTurnsGreedyW = I("ReleaseTurnsGreedyW", ReleaseTurnsGreedyW);
		ReleaseGratefulLoyalW = I("ReleaseGratefulLoyalW", ReleaseGratefulLoyalW);
		ReleaseJoinsDrifterW = I("ReleaseJoinsDrifterW", ReleaseJoinsDrifterW);
		ReleaseTurnsPerFear = Math.Max(0.0, Dd("ReleaseTurnsPerFear", ReleaseTurnsPerFear));
		ReleaseOthersCanResent = B("ReleaseOthersCanResent", ReleaseOthersCanResent);
		ReleaseLoyalNeverRats = B("ReleaseLoyalNeverRats", ReleaseLoyalNeverRats);
		ReleaseTownRespectPerPt = Math.Max(0.0, Dd("ReleaseTownRespectPerPt", ReleaseTownRespectPerPt));
		ReleaseTownMinGain = Math.Max(0.0, Dd("ReleaseTownMinGain", ReleaseTownMinGain));
		ReleaseTownWitnessCap = Math.Max(0, I("ReleaseTownWitnessCap", ReleaseTownWitnessCap));
		ReleaseWordDelayHours = Math.Max(0.0, Dd("ReleaseWordDelayHours", ReleaseWordDelayHours));
		ReleaseWordMult = Math.Max(0.0, Dd("ReleaseWordMult", ReleaseWordMult));
		ReleaseGangGoodwillPerPt = Math.Max(0.0, Dd("ReleaseGangGoodwillPerPt", ReleaseGangGoodwillPerPt));
		ReleaseGangStandingPerPt = Math.Max(0.0, Dd("ReleaseGangStandingPerPt", ReleaseGangStandingPerPt));
		ReleaseResentMult = Math.Max(0.0, Dd("ReleaseResentMult", ReleaseResentMult));
		ReleaseMinStandingStep = Math.Max(0.0, Dd("ReleaseMinStandingStep", ReleaseMinStandingStep));
		ReleaseSafeDays = Math.Max(0.0, Dd("ReleaseSafeDays", ReleaseSafeDays));
		ReleaseTakeBackHours = Math.Max(0.0, Dd("ReleaseTakeBackHours", ReleaseTakeBackHours));
		ReleaseTakeBackGoodwill = Math.Max(0, I("ReleaseTakeBackGoodwill", ReleaseTakeBackGoodwill));
		ReleaseTakeBackStanding = Math.Max(0.0, Dd("ReleaseTakeBackStanding", ReleaseTakeBackStanding));
		ReleaseSpareFleeM = Math.Max(10f, F("ReleaseSpareFleeM", ReleaseSpareFleeM));
		ReleaseHurtScanM = Math.Max(5f, F("ReleaseHurtScanM", ReleaseHurtScanM));
		ReleaseHurtScanMs = Math.Max(250, I("ReleaseHurtScanMs", ReleaseHurtScanMs));
		ReleaseHurtKeep = Math.Max(20, I("ReleaseHurtKeep", ReleaseHurtKeep));
		ReleaseSpareTickMs = Math.Max(250, I("ReleaseSpareTickMs", ReleaseSpareTickMs));
		ReleaseSlowTickMs = Math.Max(1000, I("ReleaseSlowTickMs", ReleaseSlowTickMs));
		ReleaseNemesisMercy = B("ReleaseNemesisMercy", ReleaseNemesisMercy);
		ReleaseNemAllowLeave = B("ReleaseNemAllowLeave", ReleaseNemAllowLeave);
		ReleaseNemJoyPerPt = Math.Max(0.0, Dd("ReleaseNemJoyPerPt", ReleaseNemJoyPerPt));
		ReleaseNemJoyMax = Math.Max(0.0, Math.Min(100.0, Dd("ReleaseNemJoyMax", ReleaseNemJoyMax)));
		ReleaseWarnEnabled = B("ReleaseWarnEnabled", ReleaseWarnEnabled);
		ReleasePaybackEnabled = B("ReleasePaybackEnabled", ReleasePaybackEnabled);
		ReleaseWarnMinScore = Math.Max(0.0, Dd("ReleaseWarnMinScore", ReleaseWarnMinScore));
		ReleaseWarnLeadHours = Math.Max(1.0, Dd("ReleaseWarnLeadHours", ReleaseWarnLeadHours));
		ReleasePayoffCooldownDays = Math.Max(0.0, Dd("ReleasePayoffCooldownDays", ReleasePayoffCooldownDays));
		ReleasePaybackMinScore = Math.Max(0.0, Dd("ReleasePaybackMinScore", ReleasePaybackMinScore));
		ReleasePaybackDays = Math.Max(0.0, Dd("ReleasePaybackDays", ReleasePaybackDays));
		ReleasePaybackEconMult = Math.Max(0.0, Dd("ReleasePaybackEconMult", ReleasePaybackEconMult));
		ReleasePaybackPct = Math.Max(0, Math.Min(100, I("ReleasePaybackPct", ReleasePaybackPct)));
		ReleasePaybackBaseCents = Math.Max(0, I("ReleasePaybackBaseCents", ReleasePaybackBaseCents));
	}

	private void Load0759()
	{
		RaidPostJoin = B("RaidPostJoin", RaidPostJoin);
		RaidPostJoinStandDown = B("RaidPostJoinStandDown", RaidPostJoinStandDown);
		RaidPostJoinM = Math.Max(0f, F("RaidPostJoinM", RaidPostJoinM));
		RaidPostJoinMax = Math.Max(0, I("RaidPostJoinMax", RaidPostJoinMax));
		WordEnabled = B("WordEnabled", WordEnabled);
		WordDeferExecReaction = B("WordDeferExecReaction", WordDeferExecReaction);
		WordSeeM = Math.Max(1f, F("WordSeeM", WordSeeM));
		WordNightSeeMult = Math.Max(0.05f, F("WordNightSeeMult", WordNightSeeMult));
		WordHearM = Math.Max(0f, F("WordHearM", WordHearM));
		WordTypeSeeMax = Math.Max(1f, F("WordTypeSeeMax", WordTypeSeeMax));
		WordSeeMultGang = Math.Max(0.1f, F("WordSeeMultGang", WordSeeMultGang));
		WordSeeMultLocal = Math.Max(0.1f, F("WordSeeMultLocal", WordSeeMultLocal));
		WordSeeMultOther = Math.Max(0.1f, F("WordSeeMultOther", WordSeeMultOther));
		WordSeeMultLaw = Math.Max(0.1f, F("WordSeeMultLaw", WordSeeMultLaw));
		WordTypeSeeMax = Math.Max(WordTypeSeeMax, Math.Max(Math.Max(WordSeeMultGang, WordSeeMultLocal), Math.Max(WordSeeMultOther, WordSeeMultLaw)));
		WordFacingDot = Math.Max(-1.0, Math.Min(1.0, D("WordFacingDot", WordFacingDot)));
		WordScanMs = Math.Max(100, I("WordScanMs", WordScanMs));
		WordTickMs = Math.Max(100, I("WordTickMs", WordTickMs));
		WordMergeSec = Math.Max(5, I("WordMergeSec", WordMergeSec));
		WordMaxWitnesses = Math.Max(1, I("WordMaxWitnesses", WordMaxWitnesses));
		WordNotGangCacheMs = Math.Max(1000, I("WordNotGangCacheMs", WordNotGangCacheMs));
		WordSaveMs = Math.Max(1000, I("WordSaveMs", WordSaveMs));
		WordNearbyM = Math.Max(5f, F("WordNearbyM", WordNearbyM));
		WordContactMinM = Math.Max(0f, F("WordContactMinM", WordContactMinM));
		WordNoContactM = Math.Max(10f, F("WordNoContactM", WordNoContactM));
		WordLiveNavMaxM = Math.Max(0f, F("WordLiveNavMaxM", WordLiveNavMaxM));
		WordFleeM = Math.Max(10f, F("WordFleeM", WordFleeM));
		WordFleeMoveBlend = Math.Max(1f, Math.Min(3f, F("WordFleeMoveBlend", WordFleeMoveBlend)));
		WordWalkMoveBlend = Math.Max(1f, Math.Min(3f, F("WordWalkMoveBlend", WordWalkMoveBlend)));
		WordWalkMps = Math.Max(0.2, D("WordWalkMps", WordWalkMps));
		WordWalkTypeMultGang = D("WordWalkTypeMultGang", WordWalkTypeMultGang);
		WordWalkTypeMultLocal = D("WordWalkTypeMultLocal", WordWalkTypeMultLocal);
		WordWalkTypeMultOther = D("WordWalkTypeMultOther", WordWalkTypeMultOther);
		WordWalkTypeMultLaw = D("WordWalkTypeMultLaw", WordWalkTypeMultLaw);
		WordFleeSpeedMult = D("WordFleeSpeedMult", WordFleeSpeedMult);
		WordNightWalkMult = D("WordNightWalkMult", WordNightWalkMult);
		WordWildWalkMult = D("WordWildWalkMult", WordWildWalkMult);
		WordTellSec = Math.Max(0.0, D("WordTellSec", WordTellSec));
		WordTellTypeMultGang = D("WordTellTypeMultGang", WordTellTypeMultGang);
		WordTellTypeMultLocal = D("WordTellTypeMultLocal", WordTellTypeMultLocal);
		WordTellTypeMultOther = D("WordTellTypeMultOther", WordTellTypeMultOther);
		WordTellTypeMultLaw = D("WordTellTypeMultLaw", WordTellTypeMultLaw);
		WordFleeTellMult = D("WordFleeTellMult", WordFleeTellMult);
		WordNightTellMult = D("WordNightTellMult", WordNightTellMult);
		WordWildTellMult = D("WordWildTellMult", WordWildTellMult);
		WordLoudPerSev = D("WordLoudPerSev", WordLoudPerSev);
		WordTemperTellMultCoward = D("WordTemperTellMultCoward", WordTemperTellMultCoward);
		WordTemperTellMultProud = D("WordTemperTellMultProud", WordTemperTellMultProud);
		WordDelayMult = Math.Max(0.01, D("WordDelayMult", WordDelayMult));
		WordDelayMinSec = Math.Max(0.0, D("WordDelayMinSec", WordDelayMinSec));
		WordDelayMaxSec = Math.Max(WordDelayMinSec, D("WordDelayMaxSec", WordDelayMaxSec));
		WordTellBasePct = D("WordTellBasePct", WordTellBasePct);
		WordTellTypeAddGang = D("WordTellTypeAddGang", WordTellTypeAddGang);
		WordTellTypeAddLocal = D("WordTellTypeAddLocal", WordTellTypeAddLocal);
		WordTellTypeAddOther = D("WordTellTypeAddOther", WordTellTypeAddOther);
		WordTellTypeAddLaw = D("WordTellTypeAddLaw", WordTellTypeAddLaw);
		WordTellTemperAddCoward = D("WordTellTemperAddCoward", WordTellTemperAddCoward);
		WordTellTemperAddHothead = D("WordTellTemperAddHothead", WordTellTemperAddHothead);
		WordTellFearDeterPerPt = D("WordTellFearDeterPerPt", WordTellFearDeterPerPt);
		WordTellMinPct = Math.Max(0.0, D("WordTellMinPct", WordTellMinPct));
		WordTellMaxPct = Math.Max(WordTellMinPct, Math.Min(100.0, D("WordTellMaxPct", WordTellMaxPct)));
		WordGangFleePct = Math.Max(0, Math.Min(100, I("WordGangFleePct", WordGangFleePct)));
		WordLocalFleePct = Math.Max(0, Math.Min(100, I("WordLocalFleePct", WordLocalFleePct)));
		WordSilenceM = Math.Max(1f, F("WordSilenceM", WordSilenceM));
		WordSilenceHoldMs = Math.Max(0, I("WordSilenceHoldMs", WordSilenceHoldMs));
		WordSevBeat = D("WordSevBeat", WordSevBeat);
		WordSevGrab = D("WordSevGrab", WordSevGrab);
		WordSevHold = D("WordSevHold", WordSevHold);
		WordSevKidnap = D("WordSevKidnap", WordSevKidnap);
		WordSevKill = D("WordSevKill", WordSevKill);
		WordSevWitness = D("WordSevWitness", WordSevWitness);
		WordSevWitnessCap = Math.Max(0, I("WordSevWitnessCap", WordSevWitnessCap));
		WordPartyBase = D("WordPartyBase", WordPartyBase);
		WordPartyPerNearby = D("WordPartyPerNearby", WordPartyPerNearby);
		WordPartyPerSev = D("WordPartyPerSev", WordPartyPerSev);
		WordPartyPerEcon = D("WordPartyPerEcon", WordPartyPerEcon);
		WordPartyMin = Math.Max(1, I("WordPartyMin", WordPartyMin));
		WordPartyMax = Math.Max(WordPartyMin, Math.Min(8, I("WordPartyMax", WordPartyMax)));
		WordPartyWalkMps = Math.Max(0.2, D("WordPartyWalkMps", WordPartyWalkMps));
		WordPartyEtaSlack = Math.Max(1.0, D("WordPartyEtaSlack", WordPartyEtaSlack));
		WordPartyEtaPadMs = Math.Max(0, I("WordPartyEtaPadMs", WordPartyEtaPadMs));
		WordPartySpawnTries = Math.Max(1, I("WordPartySpawnTries", WordPartySpawnTries));
		WordSpawnTimeoutMs = Math.Max(2000, I("WordSpawnTimeoutMs", WordSpawnTimeoutMs));
		WordRetaskMs = Math.Max(1000, I("WordRetaskMs", WordRetaskMs));
		WordFreeTimeMs = Math.Max(0, I("WordFreeTimeMs", WordFreeTimeMs));
		WordAfterFreeMs = Math.Max(0, I("WordAfterFreeMs", WordAfterFreeMs));
		WordPartyLiveM = Math.Max(10f, F("WordPartyLiveM", WordPartyLiveM));
		WordPartySpawnMinM = Math.Max(10f, F("WordPartySpawnMinM", WordPartySpawnMinM));
		WordPartySpawnMaxM = Math.Max(WordPartySpawnMinM + 5f, F("WordPartySpawnMaxM", WordPartySpawnMaxM));
		WordPartyAwayFromYouM = Math.Max(0f, F("WordPartyAwayFromYouM", WordPartyAwayFromYouM));
		WordPartySpreadM = Math.Max(0.5f, F("WordPartySpreadM", WordPartySpreadM));
		WordPartyMoveBlend = Math.Max(1f, Math.Min(3f, F("WordPartyMoveBlend", WordPartyMoveBlend)));
		WordInvestigateRadiusM = Math.Max(5f, F("WordInvestigateRadiusM", WordInvestigateRadiusM));
		WordSpotM = Math.Max(0f, F("WordSpotM", WordSpotM));
		WordFreeReachM = Math.Max(1f, F("WordFreeReachM", WordFreeReachM));
		WordPartyLeaveM = Math.Max(20f, F("WordPartyLeaveM", WordPartyLeaveM));
		WordSearchSec = Math.Max(0.0, D("WordSearchSec", WordSearchSec));
		WordSearchPerSev = D("WordSearchPerSev", WordSearchPerSev);
		WordSearchNightMult = D("WordSearchNightMult", WordSearchNightMult);
		WordSearchMinSec = Math.Max(0.0, D("WordSearchMinSec", WordSearchMinSec));
		WordSearchMaxSec = Math.Max(WordSearchMinSec, D("WordSearchMaxSec", WordSearchMaxSec));
		JumpInEnabled = B("JumpInEnabled", JumpInEnabled);
		JumpInMaxPerIncident = Math.Max(0, I("JumpInMaxPerIncident", JumpInMaxPerIncident));
		JumpInM = Math.Max(0f, F("JumpInM", JumpInM));
		JumpInOddsM = Math.Max(1f, F("JumpInOddsM", JumpInOddsM));
		JumpInBasePct = D("JumpInBasePct", JumpInBasePct);
		JumpInBraveAdd = D("JumpInBraveAdd", JumpInBraveAdd);
		JumpInCowardAdd = D("JumpInCowardAdd", JumpInCowardAdd);
		JumpInGrudgeAdd = D("JumpInGrudgeAdd", JumpInGrudgeAdd);
		JumpInPerOdds = D("JumpInPerOdds", JumpInPerOdds);
		JumpInKidnapAdd = D("JumpInKidnapAdd", JumpInKidnapAdd);
		JumpInWoundPenalty = D("JumpInWoundPenalty", JumpInWoundPenalty);
		JumpInFearDeterPerPt = D("JumpInFearDeterPerPt", JumpInFearDeterPerPt);
		JumpInMinPct = Math.Max(0.0, D("JumpInMinPct", JumpInMinPct));
		JumpInMaxPct = Math.Max(JumpInMinPct, Math.Min(100.0, D("JumpInMaxPct", JumpInMaxPct)));
		JumpInCowardRunPct = Math.Max(0, Math.Min(100, I("JumpInCowardRunPct", JumpInCowardRunPct)));
	}

	private void Load0760()
	{
		BodyDelayEnabled = B("BodyDelayEnabled", BodyDelayEnabled);
		BodyTickMs = Math.Max(250, I("BodyTickMs", BodyTickMs));
		BodyKeepMax = Math.Max(0, I("BodyKeepMax", BodyKeepMax));
		BodyWitnessCap = Math.Max(0, I("BodyWitnessCap", BodyWitnessCap));
		BodySeeM = Math.Max(0f, F("BodySeeM", BodySeeM));
		BodyMovedM = Math.Max(1f, F("BodyMovedM", BodyMovedM));
		BodyFindBaseSec = Math.Max(0.0, D("BodyFindBaseSec", BodyFindBaseSec));
		BodyFindWalkMps = Math.Max(0.1, D("BodyFindWalkMps", BodyFindWalkMps));
		BodyNightMult = Math.Max(0.1, D("BodyNightMult", BodyNightMult));
		BodyPerWitness = Math.Max(0.0, D("BodyPerWitness", BodyPerWitness));
		BodyFindMult = Math.Max(0.01, D("BodyFindMult", BodyFindMult));
		BodySeenSec = Math.Max(0.0, D("BodySeenSec", BodySeenSec));
		BodyFindMinSec = Math.Max(0.0, D("BodyFindMinSec", BodyFindMinSec));
		BodyFindMaxSec = Math.Max(BodyFindMinSec, D("BodyFindMaxSec", BodyFindMaxSec));
		BodyNoContactM = Math.Max(10.0, D("BodyNoContactM", BodyNoContactM));
	}

	private void Load0761()
	{
		CampCaptivePersonPrompts = B("CampCaptivePersonPrompts", CampCaptivePersonPrompts);
		CampCaptiveNoIntim = B("CampCaptiveNoIntim", CampCaptiveNoIntim);
		CampLetOutKeepIrons = B("CampLetOutKeepIrons", CampLetOutKeepIrons);
		CampLetOutFollows = B("CampLetOutFollows", CampLetOutFollows);
		CampCageLonePrisoner = B("CampCageLonePrisoner", CampCageLonePrisoner);
		CampCaptivePromptM = Math.Max(1f, F("CampCaptivePromptM", CampCaptivePromptM));
		CampCaptiveLockSlackM = Math.Max(0f, F("CampCaptiveLockSlackM", CampCaptiveLockSlackM));
		CampLoosePromptM = Math.Max(1f, F("CampLoosePromptM", CampLoosePromptM));
		CampLetOutFrontM = Math.Max(0.5f, F("CampLetOutFrontM", CampLetOutFrontM));
		CampCageInsetM = Math.Max(0f, F("CampCageInsetM", CampCageInsetM));
		CampCageMinClearM = Math.Max(0f, F("CampCageMinClearM", CampCageMinClearM));
		CampLetOutFadeMs = Math.Max(0, I("CampLetOutFadeMs", CampLetOutFadeMs));
		CampLetOutDelayMs = Math.Max(0, I("CampLetOutDelayMs", CampLetOutDelayMs));
		CampLetOutBusyMs = Math.Max(0, I("CampLetOutBusyMs", CampLetOutBusyMs));
		CampCutLooseHandsUpMs = Math.Max(0, I("CampCutLooseHandsUpMs", CampCutLooseHandsUpMs));
		CampIronsCheckMs = Math.Max(0, I("CampIronsCheckMs", CampIronsCheckMs));
		CampIronsRefitMax = Math.Max(0, I("CampIronsRefitMax", CampIronsRefitMax));
		CampShackleWristAutoCenter = B("CampShackleWristAutoCenter", CampShackleWristAutoCenter);
		CampShackleAnkleAutoCenter = B("CampShackleAnkleAutoCenter", CampShackleAnkleAutoCenter);
		CampShackleWristAutoOrient = B("CampShackleWristAutoOrient", CampShackleWristAutoOrient);
		CampShackleAnkleAutoOrient = B("CampShackleAnkleAutoOrient", CampShackleAnkleAutoOrient);
		CampShackleOrientDeg = F("CampShackleOrientDeg", CampShackleOrientDeg);
	}

	private void Load0762()
	{
		CampManOrders = B("CampManOrders", CampManOrders);
		ShopSkipOurMen = B("ShopSkipOurMen", ShopSkipOurMen);
		ShopSkipAtCamp = B("ShopSkipAtCamp", ShopSkipAtCamp);
		HomeMenCountInTown = B("HomeMenCountInTown", HomeMenCountInTown);
		EtaMinutesBelow = Math.Max(1, I("EtaMinutesBelow", EtaMinutesBelow));
		RemotePostConfirmMs = Math.Max(0, I("RemotePostConfirmMs", RemotePostConfirmMs));
		DoctorTreatEnabled = B("DoctorTreatEnabled", DoctorTreatEnabled);
		DoctorTreatAlwaysShow = B("DoctorTreatAlwaysShow", DoctorTreatAlwaysShow);
		DoctorTreatMinSeverity = Math.Max(0f, F("DoctorTreatMinSeverity", DoctorTreatMinSeverity));
		DoctorTreatBaseCents = Math.Max(0.0, D("DoctorTreatBaseCents", DoctorTreatBaseCents));
		DoctorTreatSevCents = Math.Max(0.0, D("DoctorTreatSevCents", DoctorTreatSevCents));
		DoctorTreatOrganCents = Math.Max(0.0, D("DoctorTreatOrganCents", DoctorTreatOrganCents));
		DoctorTreatFadeMs = Math.Max(0, I("DoctorTreatFadeMs", DoctorTreatFadeMs));
		FavourNameRefreshMs = Math.Max(0, I("FavourNameRefreshMs", FavourNameRefreshMs));
		NemStandoffNeedsRestraint = B("NemStandoffNeedsRestraint", NemStandoffNeedsRestraint);
		NemStandoffPauseInInterro = B("NemStandoffPauseInInterro", NemStandoffPauseInInterro);
		NemStandoffGraceMs = Math.Max(0, I("NemStandoffGraceMs", NemStandoffGraceMs));
		NemTownWaitOutsideMin = Math.Max(0, Math.Min(100, I("NemTownWaitOutsideMin", NemTownWaitOutsideMin)));
		NemTownWaitOutsideMax = Math.Max(NemTownWaitOutsideMin, Math.Min(100, I("NemTownWaitOutsideMax", NemTownWaitOutsideMax)));
		NemTownWaitAwayBase = I("NemTownWaitAwayBase", NemTownWaitAwayBase);
		NemTownWaitAwayMax = Math.Max(0, I("NemTownWaitAwayMax", NemTownWaitAwayMax));
		NemTownWaitAwayPerKm = Math.Max(0.0, D("NemTownWaitAwayPerKm", NemTownWaitAwayPerKm));
		NemTownWaitAwayUnknownKm = Math.Max(0.0, D("NemTownWaitAwayUnknownKm", NemTownWaitAwayUnknownKm));
	}

	private void Load0763()
	{
		CampDiscoveryEnabled = B("CampDiscoveryEnabled", CampDiscoveryEnabled);
		CampFindReport = B("CampFindReport", CampFindReport);
		CampFindMigrateHolderKnown = B("CampFindMigrateHolderKnown", CampFindMigrateHolderKnown);
		CampFindMoveResetM = Math.Max(0.0, D("CampFindMoveResetM", CampFindMoveResetM));
		CampScoutBasePct = D("CampScoutBasePct", CampScoutBasePct);
		CampScoutEconPct = D("CampScoutEconPct", CampScoutEconPct);
		CampScoutOnSightPct = D("CampScoutOnSightPct", CampScoutOnSightPct);
		CampScoutHolderPct = D("CampScoutHolderPct", CampScoutHolderPct);
		CampScoutRatPct = D("CampScoutRatPct", CampScoutRatPct);
		CampFindReleasedPct = D("CampFindReleasedPct", CampFindReleasedPct);
		CampFindGratefulMult = Math.Max(0.0, D("CampFindGratefulMult", CampFindGratefulMult));
		CampFindResentMult = Math.Max(0.0, D("CampFindResentMult", CampFindResentMult));
		CampFindReleaseNearM = Math.Max(0.0, D("CampFindReleaseNearM", CampFindReleaseNearM));
		CampFindEscapedPct = D("CampFindEscapedPct", CampFindEscapedPct);
		CampFindDealCrossPct = D("CampFindDealCrossPct", CampFindDealCrossPct);
		CampFindHeldManPerDayPct = D("CampFindHeldManPerDayPct", CampFindHeldManPerDayPct);
		CampFindRatPct = D("CampFindRatPct", CampFindRatPct);
		CampFindFollowPct = D("CampFindFollowPct", CampFindFollowPct);
		CampFindFollowCombatPct = D("CampFindFollowCombatPct", CampFindFollowCombatPct);
		CampFindFollowRadiusM = Math.Max(1.0, D("CampFindFollowRadiusM", CampFindFollowRadiusM));
		CampFindFollowSeenM = Math.Max(1.0, D("CampFindFollowSeenM", CampFindFollowSeenM));
		CampFindFollowCheckMs = Math.Max(0, I("CampFindFollowCheckMs", CampFindFollowCheckMs));
		CampFindFollowWindowMs = Math.Max(0, I("CampFindFollowWindowMs", CampFindFollowWindowMs));
		HomeMenPayOnlyPosted = B("HomeMenPayOnlyPosted", HomeMenPayOnlyPosted);
		DoctorHintEnabled = B("DoctorHintEnabled", DoctorHintEnabled);
		DoctorHintDelayMs = Math.Max(0, I("DoctorHintDelayMs", DoctorHintDelayMs));
		DoctorHintCooldownMs = Math.Max(0, I("DoctorHintCooldownMs", DoctorHintCooldownMs));
		DoctorHintSubscribeRetryMs = Math.Max(500, I("DoctorHintSubscribeRetryMs", DoctorHintSubscribeRetryMs));
		DoctorHintMaxShowM = Math.Max(0.0, D("DoctorHintMaxShowM", DoctorHintMaxShowM));
	}

	private void Load0764()
	{
		DebtPreferPostRecord = B("DebtPreferPostRecord", DebtPreferPostRecord);
		DebtMatchByName = B("DebtMatchByName", DebtMatchByName);
		HurtPersistEnabled = B("HurtPersistEnabled", HurtPersistEnabled);
		HurtFromWoundsSource = B("HurtFromWoundsSource", HurtFromWoundsSource);
		PostNameClaim = B("PostNameClaim", PostNameClaim);
		HurtPersistMs = Math.Max(0, I("HurtPersistMs", HurtPersistMs));
		HurtWoundsSubscribeTries = Math.Max(1, I("HurtWoundsSubscribeTries", HurtWoundsSubscribeTries));
		PostHeldRetryMs = Math.Max(250, I("PostHeldRetryMs", PostHeldRetryMs));
		HealHurtMemoryHours = Math.Max(0.0, D("HealHurtMemoryHours", HealHurtMemoryHours));
		HealTurnsPerFear = Math.Max(0.0, D("HealTurnsPerFear", HealTurnsPerFear));
		PostNameClaimM = Math.Max(0.0, D("PostNameClaimM", PostNameClaimM));
		if (_v.TryGetValue("HealTraitWeights", out var tw) && !string.IsNullOrWhiteSpace(tw))
		{
			HealTraitWeights = tw.Trim();
		}
	}

	private void Load0764b()
	{
		PromptHideGraceMs = Math.Max(0, Math.Min(400, I("PromptHideGraceMs", PromptHideGraceMs)));
		PersonYieldToHostage = B("PersonYieldToHostage", PersonYieldToHostage);
		NemTelegraphYieldDowned = B("NemTelegraphYieldDowned", NemTelegraphYieldDowned);
		NemAntagYieldDowned = B("NemAntagYieldDowned", NemAntagYieldDowned);
		PostLiveTownCap = Math.Max(0, I("PostLiveTownCap", PostLiveTownCap));
		PostIdlePct = Math.Max(0, Math.Min(100, I("PostIdlePct", PostIdlePct)));
		PostIdleMs = Math.Max(5000, Math.Min(Math.Max(5000, PostKickScenarioMs - 5000), I("PostIdleMs", PostIdleMs)));
		if (_v.TryGetValue("PostIdleScenarios", out var s) && s != null)
		{
			PostIdleScenarios = s.Trim();
		}
	}

	private void Load0764c()
	{
		HostageOwnsGuard = B("HostageOwnsGuard", HostageOwnsGuard);
	}

	private void Load0764d()
	{
		CampIdleRestore = B("CampIdleRestore", CampIdleRestore);
		CampIdleAfterSleep = B("CampIdleAfterSleep", CampIdleAfterSleep);
		CampIdleCheckMs = Math.Max(500, I("CampIdleCheckMs", CampIdleCheckMs));
		CampIdleRetries = Math.Max(0, Math.Min(3, I("CampIdleRetries", CampIdleRetries)));
		CampIdleAfterSleepMs = Math.Max(0, I("CampIdleAfterSleepMs", CampIdleAfterSleepMs));
		CampIdleMovingMps = Math.Max(0.0, D("CampIdleMovingMps", CampIdleMovingMps));
		if (_v.TryGetValue("CampIdleHealerDict", out var hd) && hd != null)
		{
			CampIdleHealerDict = hd.Trim();
		}
		if (_v.TryGetValue("CampIdleHealerClip", out var hc) && hc != null)
		{
			CampIdleHealerClip = hc.Trim();
		}
	}

	private void Load0770()
	{
		WordKillEvent = B("WordKillEvent", WordKillEvent);
		WordKillReroll = B("WordKillReroll", WordKillReroll);
		WordKillInstant = B("WordKillInstant", WordKillInstant);
		WordKillHearM = Math.Max(0f, F("WordKillHearM", WordKillHearM));
		WordKillNoLosM = Math.Max(0f, F("WordKillNoLosM", WordKillNoLosM));
	}

	private void Load0772()
	{
		RadialEnabled = B("RadialEnabled", RadialEnabled);
		RadialBlockFire = B("RadialBlockFire", RadialBlockFire);
		RadialKey = K("RadialKey", RadialKey);
		if (RadialKey == Keys.F4 || RadialKey == StatusKey)
		{
			RadialKey = Keys.F3;
		}
		RadialRadiusX = Math.Max(0.08f, Math.Min(0.3f, F("RadialRadiusX", RadialRadiusX)));
		RadialAspect = Math.Max(1f, Math.Min(3f, F("RadialAspect", RadialAspect)));
		RadialBoxW = Math.Max(0.05f, F("RadialBoxW", RadialBoxW));
		RadialBoxH = Math.Max(0.02f, F("RadialBoxH", RadialBoxH));
		RadialHubW = Math.Max(0.08f, F("RadialHubW", RadialHubW));
		RadialHubH = Math.Max(0.05f, F("RadialHubH", RadialHubH));
		RadialCharW = Math.Max(0.005f, F("RadialCharW", RadialCharW));
		RadialMouseGain = Math.Max(0.05f, Math.Min(20f, F("RadialMouseGain", RadialMouseGain)));
		RadialDeadZone = Math.Max(0.05f, Math.Min(0.9f, F("RadialDeadZone", RadialDeadZone)));
		RadialIdleMs = Math.Max(5000, I("RadialIdleMs", RadialIdleMs));
		RadialSubChars = Math.Max(16, I("RadialSubChars", RadialSubChars));
		RadialGoToMaxM = Math.Max(8f, Math.Min(150f, F("RadialGoToMaxM", RadialGoToMaxM)));
		RadialLootRadiusM = Math.Max(5f, Math.Min(80f, F("RadialLootRadiusM", RadialLootRadiusM)));
		RadialGoToTimeoutMs = Math.Max(5000, I("RadialGoToTimeoutMs", RadialGoToTimeoutMs));
		RadialLootMaxBodies = Math.Max(1, Math.Min(20, I("RadialLootMaxBodies", RadialLootMaxBodies)));
		RadialLootKneelMs = Math.Max(1000, Math.Min(10000, I("RadialLootKneelMs", RadialLootKneelMs)));
		RadialLootMinCents = Math.Max(0, I("RadialLootMinCents", RadialLootMinCents));
		RadialLootMaxCents = Math.Max(RadialLootMinCents, I("RadialLootMaxCents", RadialLootMaxCents));
		RadialLootEmptyPct = Math.Max(0, Math.Min(100, I("RadialLootEmptyPct", RadialLootEmptyPct)));
	}

	private void Load0773()
	{
		HogtieNeutral = B("HogtieNeutral", HogtieNeutral);
		PosseSpareDowned = B("PosseSpareDowned", PosseSpareDowned);
		PosseGuardMs = Math.Max(100, Math.Min(2000, I("PosseGuardMs", PosseGuardMs)));
		PosseGuardScanMs = Math.Max(250, Math.Min(3000, I("PosseGuardScanMs", PosseGuardScanMs)));
		PosseSpareCooldownMs = Math.Max(300, Math.Min(10000, I("PosseSpareCooldownMs", PosseSpareCooldownMs)));
		PosseGuardRadiusM = Math.Max(15f, Math.Min(150f, F("PosseGuardRadiusM", PosseGuardRadiusM)));
	}

	private void Load0774()
	{
		PanelArrows = B("PanelArrows", PanelArrows);
		PanelPosseOnF3 = B("PanelPosseOnF3", PanelPosseOnF3);
		LedgerRobberies = B("LedgerRobberies", LedgerRobberies);
		CrewMatchYourGuns = B("CrewMatchYourGuns", CrewMatchYourGuns);
		PanelRumorsMax = Math.Max(2, Math.Min(20, I("PanelRumorsMax", PanelRumorsMax)));
		LedgerDaysKept = Math.Max(3, Math.Min(60, I("LedgerDaysKept", LedgerDaysKept)));
		LedgerRobSettleMs = Math.Max(3000, Math.Min(60000, I("LedgerRobSettleMs", LedgerRobSettleMs)));
		CrewMatchCheckMs = Math.Max(3000, Math.Min(120000, I("CrewMatchCheckMs", CrewMatchCheckMs)));
	}

	private void Load0774b()
	{
		StageMissionsFromMods = B("StageMissionsFromMods", StageMissionsFromMods);
		StagedMissionHours = Math.Max(1, Math.Min(72, I("StagedMissionHours", StagedMissionHours)));
	}

	private void Load0778()
	{
		CaptiveMenu = B("CaptiveMenu", CaptiveMenu);
		CaptiveMenuIdleMs = Math.Max(0, I("CaptiveMenuIdleMs", CaptiveMenuIdleMs));
		CaptiveMenuMaxM = Math.Max(2f, F("CaptiveMenuMaxM", CaptiveMenuMaxM));
		CaptiveMenuMouseGain = Math.Max(0.05f, Math.Min(20f, F("CaptiveMenuMouseGain", CaptiveMenuMouseGain)));
		CaptiveMenuMouseStep = Math.Max(0.05f, F("CaptiveMenuMouseStep", CaptiveMenuMouseStep));
		CaptiveMenuW = Math.Max(0.25f, Math.Min(0.9f, F("CaptiveMenuW", CaptiveMenuW)));
		CaptiveMenuRowH = Math.Max(0.02f, F("CaptiveMenuRowH", CaptiveMenuRowH));
		CaptiveMenuTop = Math.Max(0f, Math.Min(0.6f, F("CaptiveMenuTop", CaptiveMenuTop)));
		CampCageInstant = B("CampCageInstant", CampCageInstant);
		CampCageResnapM = Math.Max(0.1f, F("CampCageResnapM", CampCageResnapM));
		PostUniqueGuard = B("PostUniqueGuard", PostUniqueGuard);
		PostUniqueRetryMin = Math.Max(30, I("PostUniqueRetryMin", PostUniqueRetryMin));
		KneelExecEnabled = B("KneelExecEnabled", KneelExecEnabled);
		KneelExecStandingDown = Math.Max(0.0, D("KneelExecStandingDown", KneelExecStandingDown));
		KneelExecPerWitness = Math.Max(0.0, D("KneelExecPerWitness", KneelExecPerWitness));
		KneelExecMax = Math.Max(0.0, D("KneelExecMax", KneelExecMax));
		KneelExecGraceMs = Math.Max(0, I("KneelExecGraceMs", KneelExecGraceMs));
		KneelExecScanM = Math.Max(5f, F("KneelExecScanM", KneelExecScanM));
	}

	private void Load0778b()
	{
		EnemyAccuracyScale = Math.Max(0f, Math.Min(1f, F("EnemyAccuracyScale", EnemyAccuracyScale)));
		EnemyCapCombatAbility = B("EnemyCapCombatAbility", EnemyCapCombatAbility);
		EnemyScalePostedRivals = B("EnemyScalePostedRivals", EnemyScalePostedRivals);
	}

	private void Load0779()
	{
		RadialUseCommandMode = B("RadialUseCommandMode", RadialUseCommandMode);
		CommandMode = B("CommandMode", CommandMode);
		RadialMode = S("RadialMode", RadialMode);
		CommandModeAutoClose = B("CommandModeAutoClose", CommandModeAutoClose);
		CommandModeVoiceLines = B("CommandModeVoiceLines", CommandModeVoiceLines);
		CommandModeShowMarker = B("CommandModeShowMarker", CommandModeShowMarker);
		if (S("CommandModeKey", null) != null)
		{
			RadialKey = K("CommandModeKey", RadialKey);
			if (RadialKey == Keys.F4 || RadialKey == StatusKey)
			{
				RadialKey = Keys.F3;
			}
		}
		ShootConfirmWindowMs = Math.Max(1000, Math.Min(10000, I("ShootConfirmWindowMs", ShootConfirmWindowMs)));
		CommandModeIdleMs = Math.Max(10000, I("CommandModeIdleMs", CommandModeIdleMs));
		CommandFlankMs = Math.Max(3000, Math.Min(60000, I("CommandFlankMs", CommandFlankMs)));
		CommandShootMaxMs = Math.Max(15000, I("CommandShootMaxMs", CommandShootMaxMs));
		CommandShootMaxM = Math.Max(15f, Math.Min(150f, F("CommandShootMaxM", CommandShootMaxM)));
		CommandShootRangeM = Math.Max(10f, Math.Min(150f, F("CommandShootRangeM", CommandShootRangeM)));
		CommandShootCloseM = Math.Max(8f, Math.Min(CommandShootRangeM, F("CommandShootCloseM", CommandShootCloseM)));
		CommandFollowBackM = Math.Max(10f, Math.Min(500f, F("CommandFollowBackM", CommandFollowBackM)));
		CommandLegendX = Math.Max(0f, Math.Min(0.8f, F("CommandLegendX", CommandLegendX)));
		CommandLegendW = Math.Max(0.1f, Math.Min(0.4f, F("CommandLegendW", CommandLegendW)));
		CommandLegendBottom = Math.Max(0.3f, Math.Min(1f, F("CommandLegendBottom", CommandLegendBottom)));
	}

	private void Load0780()
	{
		DailyCapsEnabled = B("DailyCapsEnabled", DailyCapsEnabled);
		RansomDailyCap = Math.Max(0, I("RansomDailyCap", RansomDailyCap));
		SellDailyCap = Math.Max(0, I("SellDailyCap", SellDailyCap));
		AffinityDecayEnabled = B("AffinityDecayEnabled", AffinityDecayEnabled);
		AffinityDecayPerDay = Math.Max(0.0, Math.Min(50.0, D("AffinityDecayPerDay", AffinityDecayPerDay)));
		LawDecayPerDay = Math.Max(0.0, Math.Min(50.0, D("LawDecayPerDay", LawDecayPerDay)));
		AffinityQuietVol = Math.Max(0.0, D("AffinityQuietVol", AffinityQuietVol));
		AffinityBusyVol = Math.Max(AffinityQuietVol + 1.0, D("AffinityBusyVol", AffinityBusyVol));
		AffinityDecayMaxDays = Math.Max(1, Math.Min(30, I("AffinityDecayMaxDays", AffinityDecayMaxDays)));
		LawAffinityEnabled = B("LawAffinityEnabled", LawAffinityEnabled);
		LawTrustedAt = D("LawTrustedAt", LawTrustedAt);
		LawCleanAt = Math.Min(LawTrustedAt, D("LawCleanAt", LawCleanAt));
		LawHotAt = Math.Min(LawCleanAt, D("LawHotAt", LawHotAt));
		LawMarkedAt = Math.Min(LawHotAt, D("LawMarkedAt", LawMarkedAt));
		LawSheriffSaleUp = D("LawSheriffSaleUp", LawSheriffSaleUp);
		LawPayoffUp = D("LawPayoffUp", LawPayoffUp);
		LawHurtCivilian = Math.Max(0.0, D("LawHurtCivilian", LawHurtCivilian));
		LawHurtLawman = Math.Max(0.0, D("LawHurtLawman", LawHurtLawman));
		HeadsUpSkipCaptives = B("HeadsUpSkipCaptives", HeadsUpSkipCaptives);
		HeadsUpSkipPosted = B("HeadsUpSkipPosted", HeadsUpSkipPosted);
	}

	private void Load0781()
	{
		SetbackEventsEnabled = B("SetbackEventsEnabled", SetbackEventsEnabled);
		PositiveEventsEnabled = B("PositiveEventsEnabled", PositiveEventsEnabled);
		SetbackDailyPct = Math.Max(0, Math.Min(100, I("SetbackDailyPct", SetbackDailyPct)));
		PositiveDailyPct = Math.Max(0, Math.Min(100, I("PositiveDailyPct", PositiveDailyPct)));
		SetbackGapDays = Math.Max(0, I("SetbackGapDays", SetbackGapDays));
		PositiveGapDays = Math.Max(0, I("PositiveGapDays", PositiveGapDays));
		EventLogKept = Math.Max(5, Math.Min(100, I("EventLogKept", EventLogKept)));
		GvgEnabled = B("GvgEnabled", GvgEnabled);
		GvgCrewEngage = B("GvgCrewEngage", GvgCrewEngage);
		GvgRangeM = Math.Max(5f, Math.Min(120f, F("GvgRangeM", GvgRangeM)));
		GvgScanRadius = Math.Max(40f, F("GvgScanRadius", GvgScanRadius));
		GvgScanMs = Math.Max(500, I("GvgScanMs", GvgScanMs));
		GvgMaxPairs = Math.Max(0, Math.Min(12, I("GvgMaxPairs", GvgMaxPairs)));
		GvgHoldMs = Math.Max(5000, I("GvgHoldMs", GvgHoldMs));
		GvgCrewMaxStanding = D("GvgCrewMaxStanding", GvgCrewMaxStanding);
		GvgAllies = S("GvgAllies", GvgAllies) ?? "";
		WorkQuestsEnabled = B("WorkQuestsEnabled", WorkQuestsEnabled);
		RelLogEnabled = B("RelLogEnabled", RelLogEnabled);
		WorkTypeWeights = S("WorkTypeWeights", WorkTypeWeights) ?? WorkTypeWeights;
		WorkForceTemplate = S("WorkForceTemplate", WorkForceTemplate) ?? "";
		WorkPayMult = Math.Max(0.1, Math.Min(10.0, D("WorkPayMult", WorkPayMult)));
		RelJobUp = D("RelJobUp", RelJobUp);
		RelFailDown = Math.Max(0.0, D("RelFailDown", RelFailDown));
		WorkExpireHoursPerTier = Math.Max(1, I("WorkExpireHoursPerTier", WorkExpireHoursPerTier));
		WorkExpireHoursPerKm = Math.Max(0, I("WorkExpireHoursPerKm", WorkExpireHoursPerKm));
		DilemmaWindowMs = Math.Max(5000, I("DilemmaWindowMs", DilemmaWindowMs));
		RelLogLines = Math.Max(1, Math.Min(30, I("RelLogLines", RelLogLines)));
		WorkArriveM = Math.Max(3f, F("WorkArriveM", WorkArriveM));
		WorkWatchRadius = Math.Max(8f, F("WorkWatchRadius", WorkWatchRadius));
	}

	private void Load0782()
	{
		NoBulletTrails = B("NoBulletTrails", NoBulletTrails);
		NoBulletTrailsByContent = B("NoBulletTrailsByContent", NoBulletTrailsByContent);
		NoBulletTrailsDelayMs = Math.Max(1000, Math.Min(600000, I("NoBulletTrailsDelayMs", NoBulletTrailsDelayMs)));
		NoBulletTrailsRetries = Math.Max(0, Math.Min(10, I("NoBulletTrailsRetries", NoBulletTrailsRetries)));
		NoBulletTrailsRetryMs = Math.Max(5000, Math.Min(600000, I("NoBulletTrailsRetryMs", NoBulletTrailsRetryMs)));
		NoBulletTrailsScanMB = Math.Max(256, Math.Min(65536, I("NoBulletTrailsScanMB", NoBulletTrailsScanMB)));
	}

	private void Load0783()
	{
		CrewArrestEnabled = B("CrewArrestEnabled", CrewArrestEnabled);
		CrewArrestBlockFlee = B("CrewArrestBlockFlee", CrewArrestBlockFlee);
		CrewArrestBlip = B("CrewArrestBlip", CrewArrestBlip);
		CrewArrestHoldFirePrefers = B("CrewArrestHoldFirePrefers", CrewArrestHoldFirePrefers);
		CrewArrestRangeM = Math.Max(5f, Math.Min(80f, F("CrewArrestRangeM", CrewArrestRangeM)));
		CrewArrestMinDistM = Math.Max(0f, Math.Min(10f, F("CrewArrestMinDistM", CrewArrestMinDistM)));
		CrewArrestChallengeM = Math.Max(4f, Math.Min(40f, F("CrewArrestChallengeM", CrewArrestChallengeM)));
		CrewArrestHoldMinM = Math.Max(2f, Math.Min(15f, F("CrewArrestHoldMinM", CrewArrestHoldMinM)));
		CrewArrestHoldMaxM = Math.Max(CrewArrestHoldMinM + 1f, Math.Min(25f, F("CrewArrestHoldMaxM", CrewArrestHoldMaxM)));
		CrewArrestPlayerLeaveM = Math.Max(20f, Math.Min(300f, F("CrewArrestPlayerLeaveM", CrewArrestPlayerLeaveM)));
		CrewArrestHandoffAimM = Math.Max(5f, Math.Min(100f, F("CrewArrestHandoffAimM", CrewArrestHandoffAimM)));
		CrewArrestHandoffNearM = Math.Max(1f, Math.Min(6f, F("CrewArrestHandoffNearM", CrewArrestHandoffNearM)));
		CrewArrestRecentHitMs = Math.Max(1000, Math.Min(120000, I("CrewArrestRecentHitMs", CrewArrestRecentHitMs)));
		CrewArrestTimeoutSec = Math.Max(10, Math.Min(900, I("CrewArrestTimeoutSec", CrewArrestTimeoutSec)));
		CrewArrestMaxSimultaneous = Math.Max(0, Math.Min(8, I("CrewArrestMaxSimultaneous", CrewArrestMaxSimultaneous)));
		CrewArrestSurrenderBasePct = Math.Max(0, Math.Min(100, I("CrewArrestSurrenderBasePct", CrewArrestSurrenderBasePct)));
		CrewArrestChaseMs = Math.Max(5000, Math.Min(120000, I("CrewArrestChaseMs", CrewArrestChaseMs)));
		CrewArrestMaxChallenges = Math.Max(1, Math.Min(5, I("CrewArrestMaxChallenges", CrewArrestMaxChallenges)));
		CrewArrestScanMs = Math.Max(250, Math.Min(5000, I("CrewArrestScanMs", CrewArrestScanMs)));
		CrewArrestHaltMs = Math.Max(0, Math.Min(5000, I("CrewArrestHaltMs", CrewArrestHaltMs)));
		CrewArrestHandsUpMs = Math.Max(2000, Math.Min(20000, I("CrewArrestHandsUpMs", CrewArrestHandsUpMs)));
		CrewArrestHandoffHandsUpMs = Math.Max(0, Math.Min(20000, I("CrewArrestHandoffHandsUpMs", CrewArrestHandoffHandsUpMs)));
		CrewArrestCooldownMs = Math.Max(0, Math.Min(600000, I("CrewArrestCooldownMs", CrewArrestCooldownMs)));
		CrewArrestCrewHitHp = Math.Max(1, Math.Min(100, I("CrewArrestCrewHitHp", CrewArrestCrewHitHp)));
	}

	private void Load0784()
	{
		RankPayEnabled = B("RankPayEnabled", RankPayEnabled);
		RankPayCaptainMult = Math.Max(0.1, Math.Min(10.0, D("RankPayCaptainMult", RankPayCaptainMult)));
		RankPayLieutenantMult = Math.Max(0.1, Math.Min(10.0, D("RankPayLieutenantMult", RankPayLieutenantMult)));
		RankPayBossMult = Math.Max(0.1, Math.Min(10.0, D("RankPayBossMult", RankPayBossMult)));
	}

	private void Load0785()
	{
		SelfHealEnabled = B("SelfHealEnabled", SelfHealEnabled);
		SelfHealToast = B("SelfHealToast", SelfHealToast);
		SelfHealCalmMs = Math.Max(0, Math.Min(120000, I("SelfHealCalmMs", SelfHealCalmMs)));
		SelfHealMs = Math.Max(1000, Math.Min(30000, I("SelfHealMs", SelfHealMs)));
		SelfHealCooldownMs = Math.Max(0, Math.Min(3600000, I("SelfHealCooldownMs", SelfHealCooldownMs)));
		SelfHealPerDay = Math.Max(0, Math.Min(20, I("SelfHealPerDay", SelfHealPerDay)));
		SelfHealMaxAtOnce = Math.Max(0, Math.Min(8, I("SelfHealMaxAtOnce", SelfHealMaxAtOnce)));
		SelfHealHitHp = Math.Max(1, Math.Min(100, I("SelfHealHitHp", SelfHealHitHp)));
		SelfHealScanMs = Math.Max(250, Math.Min(10000, I("SelfHealScanMs", SelfHealScanMs)));
		SelfHealSeriousShock = Math.Max(1, Math.Min(4, I("SelfHealSeriousShock", SelfHealSeriousShock)));
		SelfHealHpBelow = Math.Max(0f, Math.Min(1f, F("SelfHealHpBelow", SelfHealHpBelow)));
		SelfHealBloodBelow = Math.Max(0f, Math.Min(100f, F("SelfHealBloodBelow", SelfHealBloodBelow)));
		SelfHealSeriousBloodBelow = Math.Max(0f, Math.Min(SelfHealBloodBelow, F("SelfHealSeriousBloodBelow", SelfHealSeriousBloodBelow)));
		SelfHealHpTo = Math.Max(0.1f, Math.Min(1f, F("SelfHealHpTo", SelfHealHpTo)));
		SelfHealDict = S("SelfHealDict", SelfHealDict);
		SelfHealAnim = S("SelfHealAnim", SelfHealAnim);
		SelfHealNeedMeds = B("SelfHealNeedMeds", SelfHealNeedMeds);
		SelfHealPocketStart = Math.Max(0, Math.Min(20, I("SelfHealPocketStart", SelfHealPocketStart)));
		SelfHealCampUnits = Math.Max(1, Math.Min(10, I("SelfHealCampUnits", SelfHealCampUnits)));
		SelfHealDictFallback = S("SelfHealDictFallback", SelfHealDictFallback);
		SelfHealAnimFallback = S("SelfHealAnimFallback", SelfHealAnimFallback);
	}

	private void Load0789()
	{
		RescueTiedEnabled = B("RescueTiedEnabled", RescueTiedEnabled);
		RescueTiedDict = S("RescueTiedDict", RescueTiedDict);
		RescueTiedAnim = S("RescueTiedAnim", RescueTiedAnim);
		RescueTiedDictFallback = S("RescueTiedDictFallback", RescueTiedDictFallback);
		RescueTiedAnimFallback = S("RescueTiedAnimFallback", RescueTiedAnimFallback);
		RescueTiedFlags = I("RescueTiedFlags", RescueTiedFlags);
		RescueTiedCheckMs = Math.Max(500, Math.Min(10000, I("RescueTiedCheckMs", RescueTiedCheckMs)));
		RescueTiedFallbackAfter = Math.Max(1, Math.Min(40, I("RescueTiedFallbackAfter", RescueTiedFallbackAfter)));
	}

	private void Load0790()
	{
		CrewNamesEnabled = B("CrewNamesEnabled", CrewNamesEnabled);
		CrewNamesRangeM = Math.Max(3f, Math.Min(80f, F("CrewNamesRangeM", CrewNamesRangeM)));
		CrewNamesHeadZ = Math.Max(0f, Math.Min(3f, F("CrewNamesHeadZ", CrewNamesHeadZ)));
		CrewNamesMax = Math.Max(0, Math.Min(20, I("CrewNamesMax", CrewNamesMax)));
		CrewNamesScanMs = Math.Max(100, Math.Min(2000, I("CrewNamesScanMs", CrewNamesScanMs)));
	}

	private void Load0791()
	{
		ZeroPayWhy = B("ZeroPayWhy", ZeroPayWhy);
		ZeroPayNoShopsMsg = B("ZeroPayNoShopsMsg", ZeroPayNoShopsMsg);
	}

	private void Load0792()
	{
		BandageRefillEnabled = B("BandageRefillEnabled", BandageRefillEnabled);
		BandageRefillReport = B("BandageRefillReport", BandageRefillReport);
		BandageRefillCheckMs = Math.Max(2000, Math.Min(600000, I("BandageRefillCheckMs", BandageRefillCheckMs)));
		BandageRefillKeepCamp = Math.Max(0, Math.Min(30, I("BandageRefillKeepCamp", BandageRefillKeepCamp)));
	}

	private void Load0793()
	{
		SendAwayEnabled = B("SendAwayEnabled", SendAwayEnabled);
		SendAwayConfirmMs = Math.Max(2000, Math.Min(20000, I("SendAwayConfirmMs", SendAwayConfirmMs)));
		SendAwayGrudgeThreshold = Math.Max(0, Math.Min(100, I("SendAwayGrudgeThreshold", SendAwayGrudgeThreshold)));
		SendAwayGrudgeBase = D("SendAwayGrudgeBase", SendAwayGrudgeBase);
		SendAwayLikeCoef = D("SendAwayLikeCoef", SendAwayLikeCoef);
		SendAwayPerDay = D("SendAwayPerDay", SendAwayPerDay);
		SendAwayDayCap = D("SendAwayDayCap", SendAwayDayCap);
	}

	private void Load0794()
	{
		PosseHorsesEnabled = B("PosseHorsesEnabled", PosseHorsesEnabled);
		PosseHorseModels = S("PosseHorseModels", PosseHorseModels);
		PosseHorseTownRadiusM = Math.Max(0f, Math.Min(400f, F("PosseHorseTownRadiusM", PosseHorseTownRadiusM)));
		PosseHorseOutOfTownM = Math.Max(0f, Math.Min(200f, F("PosseHorseOutOfTownM", PosseHorseOutOfTownM)));
		PosseHorseSpawnMinM = Math.Max(3f, Math.Min(60f, F("PosseHorseSpawnMinM", PosseHorseSpawnMinM)));
		PosseHorseSpawnMaxM = Math.Max(PosseHorseSpawnMinM, Math.Min(80f, F("PosseHorseSpawnMaxM", PosseHorseSpawnMaxM)));
	}

	private void Load0795()
	{
	}

	private void Load0796()
	{
	}

	private void Load0797()
	{
		TownAlertEnabled = B("TownAlertEnabled", TownAlertEnabled);
		TownAlertLawmen = B("TownAlertLawmen", TownAlertLawmen);
		TownAlertDecayPerDay = Math.Max(0.0, D("TownAlertDecayPerDay", TownAlertDecayPerDay));
		TownAlertPayoffExtra = Math.Max(0.0, D("TownAlertPayoffExtra", TownAlertPayoffExtra));
		TownAlertCrimeMult = Math.Max(0.0, D("TownAlertCrimeMult", TownAlertCrimeMult));
		TownAlertWitnessCoef = Math.Max(0.0, D("TownAlertWitnessCoef", TownAlertWitnessCoef));
		TownAlertWitnessCap = Math.Max(0.0, D("TownAlertWitnessCap", TownAlertWitnessCap));
		TownAlertReportMinMult = Math.Max(0.15, Math.Min(1.0, D("TownAlertReportMinMult", TownAlertReportMinMult)));
		TownAlertLawStart = Math.Max(0.0, D("TownAlertLawStart", TownAlertLawStart));
		TownAlertLawTwo = Math.Max(TownAlertLawStart, D("TownAlertLawTwo", TownAlertLawTwo));
		TownAlertLawCap = Math.Max(0, Math.Min(2, I("TownAlertLawCap", TownAlertLawCap)));
	}

	private void Load0798()
	{
		EconEnabled = B("EconEnabled", EconEnabled);
		EconDriftPerDay = Math.Max(0.0, D("EconDriftPerDay", EconDriftPerDay));
		EconLongGunAt = Math.Max(0.0, D("EconLongGunAt", EconLongGunAt));
		EconWellArmedAt = Math.Max(EconLongGunAt, D("EconWellArmedAt", EconWellArmedAt));
		EconWellAmmo = Math.Max(0, I("EconWellAmmo", EconWellAmmo));
	}

	private void Load0799()
	{
		RankAwareEnabled = B("RankAwareEnabled", RankAwareEnabled);
	}

	private void Load0800()
	{
		RescueNewsEnabled = B("RescueNewsEnabled", RescueNewsEnabled);
		RescueNewsDelayMin = Math.Max(0, I("RescueNewsDelayMin", RescueNewsDelayMin));
	}

	private void Load0801()
	{
		CrewEscortEnabled = B("CrewEscortEnabled", CrewEscortEnabled);
		EscortRangeM = Math.Max(8f, F("EscortRangeM", EscortRangeM));
		EscortWalkM = Math.Max(20f, F("EscortWalkM", EscortWalkM));
		EscortFlipM = Math.Max(8f, F("EscortFlipM", EscortFlipM));
		EscortMinMinutes = Math.Max(1, I("EscortMinMinutes", EscortMinMinutes));
		EscortFlipMs = Math.Max(4000, I("EscortFlipMs", EscortFlipMs));
	}

	private void Load0802()
	{
		VestEnabled = B("VestEnabled", VestEnabled);
		VestCents = Math.Max(0, I("VestCents", VestCents));
		VestTorsoMult = Math.Max(0.05f, Math.Min(1f, F("VestTorsoMult", VestTorsoMult)));
		VestCrewRangeM = Math.Max(4f, F("VestCrewRangeM", VestCrewRangeM));
	}

	private void Load0803()
	{
		CrewCprEnabled = B("CrewCprEnabled", CrewCprEnabled);
		CrewCprRangeM = Math.Max(4f, F("CrewCprRangeM", CrewCprRangeM));
		CrewCprMs = Math.Max(2000, I("CrewCprMs", CrewCprMs));
		CrewCprCalmMs = Math.Max(0, I("CrewCprCalmMs", CrewCprCalmMs));
		CrewCprCooldownMs = Math.Max(0, I("CrewCprCooldownMs", CrewCprCooldownMs));
	}

	private void Load0804()
	{
		ParleyMenuEnabled = B("ParleyMenuEnabled", ParleyMenuEnabled);
		ParleyOfferJob = B("ParleyOfferJob", ParleyOfferJob);
		ParleyCrewNearM = Math.Max(3f, F("ParleyCrewNearM", ParleyCrewNearM));
		ParleyRivalsNearM = Math.Max(3f, F("ParleyRivalsNearM", ParleyRivalsNearM));
		ParleyOutnumberRatio = Math.Max(1f, F("ParleyOutnumberRatio", ParleyOutnumberRatio));
	}

	private void Load0805()
	{
		ParleyTradeEnabled = B("ParleyTradeEnabled", ParleyTradeEnabled);
		ParleyTradeShowLieChance = B("ParleyTradeShowLieChance", ParleyTradeShowLieChance);
		TradeCfg t = new TradeCfg();
		t.BossDollars = Math.Max(1, I("ParleyTradeBossDollars", t.BossDollars));
		t.LtDollars = Math.Max(1, I("ParleyTradeLtDollars", t.LtDollars));
		t.CaravanDollars = Math.Max(1, I("ParleyTradeCaravanDollars", t.CaravanDollars));
		t.LieBase = I("ParleyTradeLieBase", t.LieBase);
		t.LieMin = Math.Max(0, I("ParleyTradeLieMin", t.LieMin));
		t.LieMax = Math.Min(100, I("ParleyTradeLieMax", t.LieMax));
		t.RankStep = F("ParleyTradeRankStep", t.RankStep);
		Trade = t;
	}

	private void Load0806()
	{
		ParleyRecruitEnabled = B("ParleyRecruitEnabled", ParleyRecruitEnabled);
		ParleyRecruitMoodRoll = B("ParleyRecruitMoodRoll", ParleyRecruitMoodRoll);
		ParleyRecruitShowRoll = B("ParleyRecruitShowRoll", ParleyRecruitShowRoll);
		ParleyRecruitMoodRange = Math.Max(0, Math.Min(50, I("ParleyRecruitMoodRange", ParleyRecruitMoodRange)));
		ParleyRecruitStandingCost = Math.Max(0, I("ParleyRecruitStandingCost", ParleyRecruitStandingCost));
		ParleyRecruitBossGrudge = Math.Max(0, Math.Min(100, I("ParleyRecruitBossGrudge", ParleyRecruitBossGrudge)));
	}

	private void Load0807()
	{
		ParleyChallengeEnabled = B("ParleyChallengeEnabled", ParleyChallengeEnabled);
		ParleyChallengeLeashM = Math.Max(8f, F("ParleyChallengeLeashM", ParleyChallengeLeashM));
		DuelCfg d = new DuelCfg();
		d.WinRespect = Math.Max(0, I("ParleyChallengeWinRespect", d.WinRespect));
		d.LossRespect = Math.Max(0, I("ParleyChallengeLossRespect", d.LossRespect));
		d.LikeShift = Math.Max(0, I("ParleyChallengeLikeShift", d.LikeShift));
		d.FearShift = Math.Max(0, I("ParleyChallengeFearShift", d.FearShift));
		d.LoseHpPct = Math.Max(5, Math.Min(90, I("ParleyChallengeLoseHpPct", d.LoseHpPct)));
		d.TimeoutMs = Math.Max(15000, I("ParleyChallengeTimeoutMs", d.TimeoutMs));
		Duel = d;
	}

	private void Load0808()
	{
		WagonEnabled = B("WagonEnabled", WagonEnabled);
		WagonPlaces = Math.Max(1, Math.Min(8, I("WagonPlaces", WagonPlaces)));
		WagonCfg c = new WagonCfg();
		c.CargoDollars = Math.Max(1, I("WagonCargoDollars", c.CargoDollars));
		c.RaidBase = I("WagonRaidBase", c.RaidBase);
		c.RaidPerEscort = I("WagonRaidPerEscort", c.RaidPerEscort);
		c.EscortMax = Math.Max(0, I("WagonEscortMax", c.EscortMax));
		c.Respect = I("WagonRespect", c.Respect);
		c.TurfShare = I("WagonTurfShare", c.TurfShare);
		c.CooldownMin = Math.Max(0, I("WagonCooldownMin", c.CooldownMin));
		c.ProfitMult = F("WagonProfitMult", (float)c.ProfitMult);
		c.MinPerKm = Math.Max(1f, F("WagonMinPerKm", (float)c.MinPerKm));
		Wagon = c;
	}

	private void Load0809()
	{
		CrewHoldOnAim = B("CrewHoldOnAim", CrewHoldOnAim);
		HoldAimDelay = Math.Max(0f, Math.Min(5f, F("HoldAimDelay", HoldAimDelay)));
		HoldMaxSeconds = Math.Max(5, Math.Min(300, I("HoldMaxSeconds", HoldMaxSeconds)));
	}

	private void Load0815()
	{
		PostUpGallop = B("PostUpGallop", PostUpGallop);
		PostUpOffscreenSkip = B("PostUpOffscreenSkip", PostUpOffscreenSkip);
		PostUpMaxSeconds = PostTrip.ClampSec(I("PostUpMaxSeconds", PostUpMaxSeconds));
	}

	private void Load0816()
	{
	}

	private void Load0818()
	{
		CampRunEnabled = B("CampRunEnabled", CampRunEnabled);
		CampRunM = Math.Max(4f, Math.Min(120f, F("CampRunM", CampRunM)));
		CampRunBlend = CampRun.Blend(F("CampRunBlend", CampRunBlend));
	}

	private void Load0819()
	{
		NoPostDays = Math.Max(1, I("NoPostDays", NoPostDays));
	}

	private void Load0822()
	{
		OutpostsEnabled = B("OutpostsEnabled", OutpostsEnabled);
		RivalTierOutpostMin = Math.Max(1, Math.Min(100, I("RivalTierOutpostMin", RivalTierOutpostMin)));
		RivalTierWildMin = Math.Max(RivalTierOutpostMin, Math.Min(100, I("RivalTierWildMin", RivalTierWildMin)));
		OutpostMenRanch = Math.Max(1, Math.Min(5, I("OutpostMenRanch", OutpostMenRanch)));
		OutpostMenRanchHigh = Math.Max(OutpostMenRanch, Math.Min(5, I("OutpostMenRanchHigh", OutpostMenRanchHigh)));
		OutpostMenHighShare = Math.Max(1, I("OutpostMenHighShare", OutpostMenHighShare));
		OutpostMenRoadCamp = Math.Max(1, Math.Min(5, I("OutpostMenRoadCamp", OutpostMenRoadCamp)));
		OutpostMenRoadCampHigh = Math.Max(OutpostMenRoadCamp, Math.Min(5, I("OutpostMenRoadCampHigh", OutpostMenRoadCampHigh)));
		OutpostRoadCampHighShare = Math.Max(1, I("OutpostRoadCampHighShare", OutpostRoadCampHighShare));
		OutpostMenLookout = Math.Max(1, Math.Min(3, I("OutpostMenLookout", OutpostMenLookout)));
		OutpostMenLookoutHigh = Math.Max(OutpostMenLookout, Math.Min(3, I("OutpostMenLookoutHigh", OutpostMenLookoutHigh)));
		OutpostLookoutHighShare = Math.Max(1, I("OutpostLookoutHighShare", OutpostLookoutHighShare));
		LookoutMaxPerDistrict = Math.Max(0, Math.Min(4, I("LookoutMaxPerDistrict", LookoutMaxPerDistrict)));
		OutpostDistrictCap = Math.Max(0, Math.Min(20, I("OutpostDistrictCap", OutpostDistrictCap)));
		OutpostLiveMax = Math.Max(0, Math.Min(12, I("OutpostLiveMax", OutpostLiveMax)));
		OutpostSpreadM = Math.Max(4f, Math.Min(40f, F("OutpostSpreadM", OutpostSpreadM)));
	}

	private void Load0826()
	{
		CampMenuEnabled = B("CampMenuEnabled", CampMenuEnabled);
		CampMenuIdleMs = Math.Max(5000, I("CampMenuIdleMs", CampMenuIdleMs));
		CampMenuFireM = Math.Max(2f, Math.Min(30f, F("CampMenuFireM", CampMenuFireM)));
		CampMenuFireModels = S("CampMenuFireModels", CampMenuFireModels);
	}

	private void Load0827()
	{
		DayTickGuard = B("DayTickGuard", DayTickGuard);
	}

	private void Load0828()
	{
		OutfitMenuEnabled = B("OutfitMenuEnabled", OutfitMenuEnabled);
		OutfitMenuX = Math.Max(0f, Math.Min(0.9f, F("OutfitMenuX", OutfitMenuX)));
		OutfitMenuY = Math.Max(0f, Math.Min(0.8f, F("OutfitMenuY", OutfitMenuY)));
		OutfitMenuW = Math.Max(0.2f, Math.Min(0.6f, F("OutfitMenuW", OutfitMenuW)));
	}

	private void Load0829()
	{
		LedgerSubmenu = B("LedgerSubmenu", LedgerSubmenu);
		LedgerWrap = Math.Max(20, Math.Min(90, I("LedgerWrap", LedgerWrap)));
	}

	private void Load0830()
	{
		DeathGunsEnabled = B("DeathGunsEnabled", DeathGunsEnabled);
		DeathGunsInMissions = B("DeathGunsInMissions", DeathGunsInMissions);
		DeathGunsTakeBows = B("DeathGunsTakeBows", DeathGunsTakeBows);
		DeathGunsDelayMs = Math.Max(500, Math.Min(30000, I("DeathGunsDelayMs", DeathGunsDelayMs)));
	}

	private void Load0831()
	{
		HandGunsEnabled = B("HandGunsEnabled", HandGunsEnabled);
		HandGunM = Math.Max(1.5f, Math.Min(15f, F("HandGunM", HandGunM)));
		HandGunAmmo = Math.Max(6, Math.Min(500, I("HandGunAmmo", HandGunAmmo)));
		HandGunMax = Math.Max(1, Math.Min(4, I("HandGunMax", HandGunMax)));
	}

	private void Load0832()
	{
		ChestGunsEnabled = B("ChestGunsEnabled", ChestGunsEnabled);
		ChestGunMax = Math.Max(1, Math.Min(40, I("ChestGunMax", ChestGunMax)));
	}

	private void Load0833()
	{
		GroundLootEnabled = B("GroundLootEnabled", GroundLootEnabled);
		GroundLootM = Math.Max(5f, Math.Min(120f, F("GroundLootM", GroundLootM)));
		GroundLootQuietMs = Math.Max(2000, Math.Min(60000, I("GroundLootQuietMs", GroundLootQuietMs)));
		GroundLootAmmo = Math.Max(6, Math.Min(200, I("GroundLootAmmo", GroundLootAmmo)));
	}

	private void Load0835()
	{
		EconPricesEnabled = B("EconPricesEnabled", EconPricesEnabled);
		EconPriceLow = Math.Max(0.1, Math.Min(1.0, D("EconPriceLow", EconPriceLow)));
		EconPriceHigh = Math.Max(1.0, Math.Min(5.0, D("EconPriceHigh", EconPriceHigh)));
		EconIncomeLow = Math.Max(0.1, Math.Min(1.0, D("EconIncomeLow", EconIncomeLow)));
		EconIncomeHigh = Math.Max(1.0, Math.Min(5.0, D("EconIncomeHigh", EconIncomeHigh)));
	}

	private void Load0836()
	{
		SquadsEnabled = B("Squads.Enabled", B("SquadsEnabled", SquadsEnabled));
		SquadMax = SquadCore.ClampSquads(I("Squads.MaxSquads", SquadMax));
		SquadSize = SquadCore.ClampMen(I("Squads.MaxMenPerSquad", SquadSize));
		SquadNameFromNemesis = B("Squads.NameFromNemesis", SquadNameFromNemesis);
		SquadNameMaxLen = Math.Max(8, Math.Min(40, I("Squads.NameMaxLen", SquadNameMaxLen)));
		SquadCustomNames = S("Squads.CustomNames", SquadCustomNames) ?? "";
		SquadAllowPosted = B("Squads.AllowPostedMen", SquadAllowPosted);
		SquadAutoDisbandEmptyDays = Math.Max(0, I("Squads.AutoDisbandEmptyDays", SquadAutoDisbandEmptyDays));
		SquadSweepWaitSec = Math.Max(5, Math.Min(300, I("Squads.SweepOnLoadWaitSec", SquadSweepWaitSec)));
		SquadDebugLines = B("Squads.DebugLines", SquadDebugLines);
	}

	private void Load0837()
	{
		GunCheckEnabled = B("GunCheckEnabled", GunCheckEnabled);
		GunCheckShopSec = Math.Max(10, Math.Min(600, I("GunCheckShopSec", GunCheckShopSec)));
		GunCarryPoints = S("GunCarryPoints", GunCarryPoints);
		DeathGunsCarriedOnly = B("DeathGunsCarriedOnly", DeathGunsCarriedOnly);
		DeathGunsRepairOnce = B("DeathGunsRepairOnce", DeathGunsRepairOnce);
		DeathGunsRepairList = S("DeathGunsRepairList", DeathGunsRepairList);
		DeathGunsRepairAmmo = Math.Max(0, Math.Min(200, I("DeathGunsRepairAmmo", DeathGunsRepairAmmo)));
	}

	private void Load0838()
	{
		OnePanelEnabled = B("OnePanelEnabled", OnePanelEnabled);
	}

	private void Load0839()
	{
		MenuTopLeft = B("MenuTopLeft", MenuTopLeft);
		MenuNonBlocking = B("MenuNonBlocking", MenuNonBlocking);
		MenuOneRow = B("MenuOneRow", MenuOneRow);
		OutfitMenuCompactW = Math.Max(0.2f, Math.Min(0.6f, F("OutfitMenuCompactW", OutfitMenuCompactW)));
		CampMenuCompactW = Math.Max(0.24f, Math.Min(0.6f, F("CampMenuCompactW", CampMenuCompactW)));
	}

	private void Load0840()
	{
		ArmNoDrawEnabled = B("ArmNoDrawEnabled", ArmNoDrawEnabled);
		ArmHintKey = S("ArmHintKey", ArmHintKey);
		ArmHintM = Math.Max(1.5f, Math.Min(10f, F("ArmHintM", ArmHintM)));
		ArmHintZ = Math.Max(0.3f, Math.Min(2.5f, F("ArmHintZ", ArmHintZ)));
	}

	private void Load0841()
	{
		CaptivesFixEnabled = B("CaptivesFixEnabled", CaptivesFixEnabled);
		CaptiveRaidEnabled = B("CaptiveRaidEnabled", CaptiveRaidEnabled);
		CaptiveRaidPct = Math.Max(0, Math.Min(50, I("CaptiveRaidPct", CaptiveRaidPct)));
		CaptiveRaidPerDayPct = Math.Max(0, Math.Min(25, I("CaptiveRaidPerDayPct", CaptiveRaidPerDayPct)));
		CaptiveRaidMaxPct = Math.Max(0, Math.Min(80, I("CaptiveRaidMaxPct", CaptiveRaidMaxPct)));
	}

	private void Load0842()
	{
		TurfReasonsEnabled = B("TurfReasonsEnabled", TurfReasonsEnabled);
		HitWonCalmDays = Math.Max(1, Math.Min(30, I("HitWonCalmDays", HitWonCalmDays)));
		TurfHoldCalmHours = Math.Max(0.0, Math.Min(240.0, D("TurfHoldCalmHours", TurfHoldCalmHours)));
		TributeCalmDays = Math.Max(0, Math.Min(14, I("TributeCalmDays", TributeCalmDays)));
	}

	private void Load0843()
	{
		ShopSelfDrawEnabled = B("ShopSelfDrawEnabled", ShopSelfDrawEnabled);
		ShopHintKey = S("ShopHintKey", ShopHintKey);
		ShopHintY = Math.Max(0.05f, Math.Min(0.97f, F("ShopHintY", ShopHintY)));
	}

	private void Load0844()
	{
		ShopQuietEnabled = B("ShopQuietEnabled", ShopQuietEnabled);
	}

	private void Load0845()
	{
		TurfPostScaleEnabled = B("TurfPostScaleEnabled", TurfPostScaleEnabled);
		TurfPostFirst = Math.Max(0.0, Math.Min(5.0, D("TurfPostFirst", TurfPostFirst)));
		TurfPostExtra = Math.Max(0.0, Math.Min(5.0, D("TurfPostExtra", TurfPostExtra)));
		TurfPostCap = Math.Max(0.0, Math.Min(10.0, D("TurfPostCap", TurfPostCap)));
	}

	private void Load0847()
	{
		MenuReadable = B("MenuReadable", MenuReadable);
		MenuWidth = Math.Max(0.26f, Math.Min(0.6f, F("MenuWidth", MenuWidth)));
		MenuAlpha = Math.Max(60, Math.Min(255, I("MenuAlpha", MenuAlpha)));
		DistrictViewAlpha = Math.Max(60, Math.Min(255, I("DistrictViewAlpha", DistrictViewAlpha)));
		MenuMaxH = Math.Max(0.4f, Math.Min(0.95f, F("MenuMaxH", MenuMaxH)));
		CampMenuReadable = B("CampMenuReadable", CampMenuReadable);
		MenuBgShade = Math.Max(0, Math.Min(200, I("MenuBgShade", MenuBgShade)));
	}

	private void Load0849()
	{
		KillLog = B("KillLog", KillLog);
		KillLogFights = B("KillLogFights", KillLogFights);
		KillLogM = Math.Max(15f, Math.Min(200f, F("KillLogM", KillLogM)));
		KillFightGapMs = Math.Max(5000, Math.Min(120000, I("KillFightGapMs", KillFightGapMs)));
	}

	private void Load0850()
	{
		RescueSiteGuard = B("RescueSiteGuard", RescueSiteGuard);
		CaptiveGuard = B("CaptiveGuard", CaptiveGuard);
		RescueTownM = Math.Max(60f, Math.Min(800f, F("RescueTownM", RescueTownM)));
		RescueMinFromYouM = Math.Max(80f, Math.Min(1500f, F("RescueMinFromYouM", RescueMinFromYouM)));
		RescueMinSpawnM = Math.Max(30f, Math.Min(30f, F("RescueMinSpawnM", RescueMinSpawnM)));
	}

	private void Load0851()
	{
		MenuDistrictLayout = B("MenuDistrictLayout", MenuDistrictLayout);
	}

	private void Load0853()
	{
		CaptiveListFix = B("CaptiveListFix", CaptiveListFix);
	}

	private void Load0852()
	{
		CallSpawnV2 = B("CallSpawnV2", CallSpawnV2);
		CallSpawnTries = Math.Max(1, Math.Min(12, I("CallSpawnTries", CallSpawnTries)));
		CallSpawnPerTry = Math.Max(1, Math.Min(8, I("CallSpawnPerTry", CallSpawnPerTry)));
	}

	private void Load0854()
	{
		CutLooseClear = B("CutLooseClear", CutLooseClear);
	}

	private void Load0855()
	{
		NameKeep = B("NameKeep", NameKeep);
		NameKeepMs = Math.Max(250, Math.Min(10000, I("NameKeepMs", NameKeepMs)));
	}

	private void Load0856()
	{
		GuardNames = B("GuardNames", GuardNames);
	}

	private void Load0857()
	{
		TurfPostDirect = B("TurfPostDirect", TurfPostDirect);
	}

	private void Load0858()
	{
		TurfNoSafeReason = B("TurfNoSafeReason", TurfNoSafeReason);
	}

	private void Load0863()
	{
		MenuFirstLayout = B("MenuFirstLayout", MenuFirstLayout);
		MenuFirstTabsLine = B("MenuFirstTabsLine", MenuFirstTabsLine);
		MenuKeys.NoDigits = MenuFirstLayout;
	}

	private void Load0864()
	{
		ShopBusyDebounceMs = Math.Max(0, Math.Min(5000, I("ShopBusyDebounceMs", ShopBusyDebounceMs)));
		ShopBusyProofMs = Math.Max(1000, Math.Min(600000, I("ShopBusyProofMs", ShopBusyProofMs)));
		ShopBusyNeedsProof = B("ShopBusyNeedsProof", ShopBusyNeedsProof);
		ShopKeyLatch = B("ShopKeyLatch", ShopKeyLatch);
		ShopKeyPendMs = Math.Max(100, Math.Min(2000, I("ShopKeyPendMs", ShopKeyPendMs)));
		ShopRadiusMatch = B("ShopRadiusMatch", ShopRadiusMatch);
		ShopControlGiveUp = B("ShopControlGiveUp", ShopControlGiveUp);
		ShopControlGiveUpSamples = Math.Max(20, Math.Min(100000, I("ShopControlGiveUpSamples", ShopControlGiveUpSamples)));
	}

	private void Load0865()
	{
		HandTakeOne = B("HandTakeOne", HandTakeOne);
		HandLastWarn = B("HandLastWarn", HandLastWarn);
		HandLastConfirmMs = Math.Max(1000, Math.Min(20000, I("HandLastConfirmMs", HandLastConfirmMs)));
	}

	private void Load0866()
	{
		ClerkNames = B("ClerkNames", ClerkNames);
	}

	private void Load0886()
	{
		ClerkStranger = B("ClerkStranger", ClerkStranger);
	}

	private void Load0887()
	{
		ItemWhyEnabled = B("ItemWhy", ItemWhyEnabled);
	}

	private void Load0888()
	{
		PromptFailText = B("PromptFailText", PromptFailText);
		PromptDraw.FailText = PromptFailText;
	}

	private static int Pc(int v)
	{
		return Math.Max(0, Math.Min(100, v));
	}

	private void Load0868()
	{
		CrewRatsEnabled = B("CrewRatsEnabled", CrewRatsEnabled);
		CrewRatTestTurnNow = B("CrewRatTestTurnNow", CrewRatTestTurnNow);
		CrewRatLoyaltyBelow = Pc(I("CrewRatLoyaltyBelow", CrewRatLoyaltyBelow));
		CrewRatLowDays = Math.Max(0, I("CrewRatLowDays", CrewRatLowDays));
		CrewRatTurnBasePct = Pc(I("CrewRatTurnBasePct", CrewRatTurnBasePct));
		CrewRatTurnPerPointPct = Math.Max(0, I("CrewRatTurnPerPointPct", CrewRatTurnPerPointPct));
		CrewRatGreedyPct = Pc(I("CrewRatGreedyPct", CrewRatGreedyPct));
		CrewRatTurncoatPct = Pc(I("CrewRatTurncoatPct", CrewRatTurncoatPct));
		CrewRatUnpaidPct = Pc(I("CrewRatUnpaidPct", CrewRatUnpaidPct));
		CrewRatTurnCapPct = Pc(I("CrewRatTurnCapPct", CrewRatTurnCapPct));
		CrewRatMinCrew = Math.Max(2, I("CrewRatMinCrew", CrewRatMinCrew));
		CrewRatStraightAt = Pc(I("CrewRatStraightAt", CrewRatStraightAt));
		CrewRatSkimPct = Pc(I("CrewRatSkimPct", CrewRatSkimPct));
		CrewRatSkimMinDollars = Math.Max(1, I("CrewRatSkimMinDollars", CrewRatSkimMinDollars));
		CrewRatSkimMaxDollars = Math.Max(CrewRatSkimMinDollars, I("CrewRatSkimMaxDollars", CrewRatSkimMaxDollars));
		CrewRatGraceDays = Math.Max(0.0, D("CrewRatGraceDays", CrewRatGraceDays));
		CrewRatRunDays = Math.Max(1.0, D("CrewRatRunDays", CrewRatRunDays));
		CrewRatCooldownDays = Math.Max(0.0, D("CrewRatCooldownDays", CrewRatCooldownDays));
		CrewRatCampFindPct = Math.Max(0.0, Math.Min(100.0, D("CrewRatCampFindPct", CrewRatCampFindPct)));
		CrewRatWordPct = Pc(I("CrewRatWordPct", CrewRatWordPct));
		CrewRatWhisperLoyalty = Pc(I("CrewRatWhisperLoyalty", CrewRatWhisperLoyalty));
		CrewRatWhisperPct = Pc(I("CrewRatWhisperPct", CrewRatWhisperPct));
		CrewRatNearM = Math.Max(2f, Math.Min(40f, F("CrewRatNearM", CrewRatNearM)));
		CrewRatQuestionPct = Pc(I("CrewRatQuestionPct", CrewRatQuestionPct));
		CrewRatBeatPct = Pc(I("CrewRatBeatPct", CrewRatBeatPct));
		CrewRatPerCluePct = Pc(I("CrewRatPerCluePct", CrewRatPerCluePct));
		CrewRatFalseConfessPct = Pc(I("CrewRatFalseConfessPct", CrewRatFalseConfessPct));
		CrewRatTellPct = Pc(I("CrewRatTellPct", CrewRatTellPct));
		CrewRatQuestionLoyalty = Pc(I("CrewRatQuestionLoyalty", CrewRatQuestionLoyalty));
		CrewRatBeatLoyalty = Pc(I("CrewRatBeatLoyalty", CrewRatBeatLoyalty));
		CrewRatBeatCrewLoyalty = Pc(I("CrewRatBeatCrewLoyalty", CrewRatBeatCrewLoyalty));
		CrewRatCaughtLoyalty = Pc(I("CrewRatCaughtLoyalty", CrewRatCaughtLoyalty));
		CrewRatExileLoyalty = Pc(I("CrewRatExileLoyalty", CrewRatExileLoyalty));
		CrewRatWrongLoyalty = Pc(I("CrewRatWrongLoyalty", CrewRatWrongLoyalty));
		CrewRatWrongKillLoyalty = Pc(I("CrewRatWrongKillLoyalty", CrewRatWrongKillLoyalty));
		CrewRatForgiveRatLoyalty = Pc(I("CrewRatForgiveRatLoyalty", CrewRatForgiveRatLoyalty));
		CrewRatForgiveCrewLoss = Pc(I("CrewRatForgiveCrewLoss", CrewRatForgiveCrewLoss));
		CrewRatForgiveStraightPct = Pc(I("CrewRatForgiveStraightPct", CrewRatForgiveStraightPct));
		CrewRatExecMs = Math.Max(5000, Math.Min(60000, I("CrewRatExecMs", CrewRatExecMs)));
	}

	private void Load0869()
	{
		MenuRichLayout = B("MenuRichLayout", MenuRichLayout);
		MenuRichTabStrip = B("MenuRichTabStrip", MenuRichTabStrip);
		MenuRichW = Math.Max(0.45f, Math.Min(0.97f, F("MenuRichW", MenuRichW)));
		ReportMarkSec = Math.Max(30, Math.Min(7200, I("ReportMarkSec", ReportMarkSec)));
	}

	private void Load0870()
	{
		RescueWordAll = B("RescueWordAll", RescueWordAll);
		RescueWordRepeatMin = Math.Max(0, Math.Min(2880, I("RescueWordRepeatMin", RescueWordRepeatMin)));
	}

	private void Load0872()
	{
		NemFoeEnabled = B("NemFoeEnabled", NemFoeEnabled);
		NemFoeNamed = B("NemFoeNamed", NemFoeNamed);
		NemFoeHostileFirst = B("NemFoeHostileFirst", NemFoeHostileFirst);
		NemFoeMemoryMin = Math.Max(1, Math.Min(240, I("NemFoeMemoryMin", NemFoeMemoryMin)));
		NemFoeScanM = Math.Max(20f, Math.Min(200f, F("NemFoeScanM", NemFoeScanM)));
	}

	private void Load0873()
	{
		FuneralLatePenalty = B("FuneralLatePenalty", FuneralLatePenalty);
	}

	private void Load0874()
	{
		float i = F("PatrolNearM", PatrolNearM);
		float f = F("PatrolFarM", PatrolFarM);
		PatrolRing.Clamp(ref i, ref f);
		PatrolNearM = i;
		PatrolFarM = f;
		PatrolPreferBehind = B("PatrolPreferBehind", PatrolPreferBehind);
		if (PatrolDespawnM < PatrolFarM + 100f)
		{
			PatrolDespawnM = PatrolFarM + 100f;
		}
	}

	private void Load0875()
	{
		SquadHitEnabled = B("SquadHit.Enabled", SquadHitEnabled);
		SquadHitTowns = Math.Max(1, Math.Min(10, I("SquadHit.Towns", SquadHitTowns)));
		SquadHitCamps = Math.Max(0, Math.Min(6, I("SquadHit.Camps", SquadHitCamps)));
		SquadHitCfg c = new SquadHitCfg();
		c.MinMen = Math.Max(1, Math.Min(5, I("SquadHit.MinMen", c.MinMen)));
		c.MaxMen = Math.Max(c.MinMen, Math.Min(5, I("SquadHit.MaxMen", c.MaxMen)));
		c.MinPerKm = Math.Max(1f, F("SquadHit.MinPerKm", (float)c.MinPerKm));
		c.MinMinutes = Math.Max(10f, F("SquadHit.MinMinutes", (float)c.MinMinutes));
		c.MaxMinutes = Math.Max(c.MinMinutes, F("SquadHit.MaxMinutes", (float)c.MaxMinutes));
		c.WinBase = I("SquadHit.WinBase", c.WinBase);
		c.WinPerMan = I("SquadHit.WinPerMan", c.WinPerMan);
		c.NearBonus = I("SquadHit.NearBonus", c.NearBonus);
		c.CampMinus = I("SquadHit.CampMinus", c.CampMinus);
		c.WinMin = Math.Max(0, Math.Min(100, I("SquadHit.WinMin", c.WinMin)));
		c.WinMax = Math.Max(c.WinMin, Math.Min(100, I("SquadHit.WinMax", c.WinMax)));
		c.WinDeathPct = Math.Max(0, I("SquadHit.WinDeathPct", c.WinDeathPct));
		c.LossDeathPct = Math.Max(0, I("SquadHit.LossDeathPct", c.LossDeathPct));
		c.WinHurtPct = Math.Max(0, I("SquadHit.WinHurtPct", c.WinHurtPct));
		c.LossHurtPct = Math.Max(0, I("SquadHit.LossHurtPct", c.LossHurtPct));
		c.LootMin = Math.Max(0, I("SquadHit.LootMin", c.LootMin));
		c.LootMax = Math.Max(c.LootMin, I("SquadHit.LootMax", c.LootMax));
		c.CampLootBonus = Math.Max(0, I("SquadHit.CampLootBonus", c.CampLootBonus));
		c.WinGround = F("SquadHit.WinGround", (float)c.WinGround);
		c.LoseGround = F("SquadHit.LoseGround", (float)c.LoseGround);
		c.StandingWin = F("SquadHit.StandingWin", (float)c.StandingWin);
		c.StandingLoss = F("SquadHit.StandingLoss", (float)c.StandingLoss);
		c.SpendPts = Math.Max(0f, F("SquadHit.SpendPts", (float)c.SpendPts));
		c.NearM = Math.Max(50f, F("SquadHit.NearM", c.NearM));
		c.CooldownMin = Math.Max(0, I("SquadHit.CooldownMin", c.CooldownMin));
		SquadHit = c;
	}

	private void Load0883()
	{
		MultiHitEnabled = B("SquadHit.Multi", MultiHitEnabled);
		SquadHitMaxOut = Math.Max(1, Math.Min(6, I("SquadHit.MaxOut", SquadHitMaxOut)));
	}

	private void Load0876()
	{
		CrewJobEnabled = B("CrewFavour.Enabled", CrewJobEnabled);
		CrewJobCfg c = new CrewJobCfg();
		c.MinMen = Math.Max(1, Math.Min(5, I("CrewFavour.MinMen", c.MinMen)));
		c.MaxMen = Math.Max(c.MinMen, Math.Min(5, I("CrewFavour.MaxMen", c.MaxMen)));
		c.TargetWin = Math.Max(0, Math.Min(100, I("CrewFavour.TargetWin", c.TargetWin)));
		c.MinPerKm = Math.Max(1f, F("CrewFavour.MinPerKm", (float)c.MinPerKm));
		c.MinMinutes = Math.Max(10f, F("CrewFavour.MinMinutes", (float)c.MinMinutes));
		c.MaxMinutes = Math.Max(c.MinMinutes, F("CrewFavour.MaxMinutes", (float)c.MaxMinutes));
		c.WinBase = I("CrewFavour.WinBase", c.WinBase);
		c.WinPerMan = I("CrewFavour.WinPerMan", c.WinPerMan);
		c.NearBonus = I("CrewFavour.NearBonus", c.NearBonus);
		c.RiskWeight = Math.Max(0f, F("CrewFavour.RiskWeight", (float)c.RiskWeight));
		c.WinMin = Math.Max(0, Math.Min(100, I("CrewFavour.WinMin", c.WinMin)));
		c.WinMax = Math.Max(c.WinMin, Math.Min(100, I("CrewFavour.WinMax", c.WinMax)));
		c.WinDeathPct = Math.Max(0, I("CrewFavour.WinDeathPct", c.WinDeathPct));
		c.WinHurtPct = Math.Max(0, I("CrewFavour.WinHurtPct", c.WinHurtPct));
		c.LossDeathPct = Math.Max(0, I("CrewFavour.LossDeathPct", c.LossDeathPct));
		c.LossHurtPct = Math.Max(0, I("CrewFavour.LossHurtPct", c.LossHurtPct));
		c.ThanksMin = Math.Max(0, I("CrewFavour.ThanksMin", c.ThanksMin));
		c.ThanksMax = Math.Max(c.ThanksMin, I("CrewFavour.ThanksMax", c.ThanksMax));
		c.FailRespect = Math.Max(0, I("CrewFavour.FailRespect", c.FailRespect));
		c.LoyaltyWin = I("CrewFavour.LoyaltyWin", c.LoyaltyWin);
		c.LoyaltyLoss = I("CrewFavour.LoyaltyLoss", c.LoyaltyLoss);
		c.NearM = Math.Max(50f, F("CrewFavour.NearM", c.NearM));
		c.CooldownMin = Math.Max(0, I("CrewFavour.CooldownMin", c.CooldownMin));
		c.ExpiryPadMin = Math.Max(0, I("CrewFavour.ExpiryPadMin", c.ExpiryPadMin));
		CrewJob = c;
	}

	private void Load0884()
	{
		MultiCrewEnabled = B("CrewFavour.Multi", MultiCrewEnabled);
		CrewJobMaxOut = Math.Max(1, Math.Min(6, I("CrewFavour.MaxOut", CrewJobMaxOut)));
	}

	private void Load0877()
	{
		LawPowerEnabled = B("LawPower.Enabled", LawPowerEnabled);
		LawPowerCfg c = new LawPowerCfg();
		c.OnPct = Math.Max(1, Math.Min(100, I("LawPower.OnPct", c.OnPct)));
		c.OffPct = Math.Max(0, Math.Min(c.OnPct, I("LawPower.OffPct", c.OffPct)));
		c.HoldDays = Math.Max(0.0, Math.Min(30.0, D("LawPower.HoldDays", c.HoldDays)));
		c.BreakDays = Math.Max(0.0, Math.Min(30.0, D("LawPower.BreakDays", c.BreakDays)));
		c.HeatMult = Math.Max(0.0, Math.Min(1.0, D("LawPower.HeatMult", c.HeatMult)));
		c.CapFrac = Math.Max(0.0, Math.Min(1.0, D("LawPower.CapFrac", c.CapFrac)));
		c.DelayMult = Math.Max(1.0, Math.Min(10.0, D("LawPower.DelayMult", c.DelayMult)));
		c.PayMult = Math.Max(0.05, Math.Min(1.0, D("LawPower.PayMult", c.PayMult)));
		c.PayCooldownDays = Math.Max(0.0, Math.Min(7.0, D("LawPower.PayCooldownDays", c.PayCooldownDays)));
		LawPower = c;
	}

	private void Load0878()
	{
		EconBooksEnabled = B("Econ.Books", EconBooksEnabled);
		EconTurfIncome = B("Econ.TurfIncome", EconTurfIncome);
		EconBooksCfg c = new EconBooksCfg();
		c.TurfPerSharePoint = Math.Max(0.0, Math.Min(10.0, D("Econ.TurfPerSharePoint", D("TurfPerSharePoint", c.TurfPerSharePoint))));
		c.MinSharePct = Math.Max(0, Math.Min(100, I("Econ.MinSharePct", c.MinSharePct)));
		c.BigSwingDollars = Math.Max(1, I("Econ.BigSwingDollars", c.BigSwingDollars));
		c.KeepDays = Math.Max(1, Math.Min(30, I("Econ.KeepDays", c.KeepDays)));
		EconBooks = c;
	}

	private void Load0879()
	{
		CampBusEnabled = B("CampBus.Enabled", CampBusEnabled);
	}

	private void Load0880()
	{
		FavorsCrewEnabled = B("FavorsCrew.Enabled", FavorsCrewEnabled);
		FavorsCrewRisk = Math.Max(5, Math.Min(90, I("FavorsCrew.Risk", FavorsCrewRisk)));
		FavorsCrewPay = Math.Max(0, Math.Min(500, I("FavorsCrew.Pay", FavorsCrewPay)));
	}

	private void Load0881()
	{
		SquadHitLive = B("SquadHit.Live", SquadHitLive);
		SquadHitLiveMinDef = Math.Max(1, Math.Min(8, I("SquadHit.LiveMinDefenders", SquadHitLiveMinDef)));
		SquadHitLiveMaxDef = Math.Max(SquadHitLiveMinDef, Math.Min(8, I("SquadHit.LiveMaxDefenders", SquadHitLiveMaxDef)));
		SquadHitLiveMaxSec = Math.Max(60, Math.Min(900, I("SquadHit.LiveMaxSec", SquadHitLiveMaxSec)));
		SquadHitLiveGapM = Math.Max(15f, Math.Min(80f, F("SquadHit.LiveGapM", SquadHitLiveGapM)));
		SquadHitLiveFleeM = Math.Max(60f, Math.Min(300f, F("SquadHit.LiveFleeM", SquadHitLiveFleeM)));
		SquadHitLiveAbandonM = Math.Max(250f, Math.Min(1000f, F("SquadHit.LiveAbandonM", SquadHitLiveAbandonM)));
	}

	private void Load0882()
	{
		CrewJobLive = B("CrewFavour.Live", CrewJobLive);
		CrewJobLiveMaxSec = Math.Max(60, Math.Min(900, I("CrewFavour.LiveMaxSec", CrewJobLiveMaxSec)));
		CrewJobLiveGapM = Math.Max(10f, Math.Min(80f, F("CrewFavour.LiveGapM", CrewJobLiveGapM)));
		CrewJobLiveAbandonM = Math.Max(250f, Math.Min(1000f, F("CrewFavour.LiveAbandonM", CrewJobLiveAbandonM)));
	}

	private void Load0885()
	{
		SquadHitJobs = B("SquadHit.Jobs", SquadHitJobs);
		SquadHitJobCount = Math.Max(0, Math.Min(5, I("SquadHit.JobCount", SquadHitJobCount)));
	}

	private void Load0889()
	{
		ArrestGiveUp = B("ArrestGiveUp", ArrestGiveUp);
		ArrestMaxBolts = Math.Max(0, Math.Min(10, I("ArrestMaxBolts", ArrestMaxBolts)));
		ArrestLoseSightSeconds = Math.Max(0, Math.Min(120, I("ArrestLoseSightSeconds", ArrestLoseSightSeconds)));
		ArrestTimeout = Math.Max(0, Math.Min(900, I("ArrestTimeout", ArrestTimeout)));
	}

	private void Load0890()
	{
		SquadLeash = B("SquadLeash", SquadLeash);
		SquadLeashMeters = Math.Max(0f, Math.Min(400f, F("SquadLeashMeters", SquadLeashMeters)));
	}

	private void Load0891()
	{
		ManGunsList = B("ManGunsList", ManGunsList);
	}

	private void Load0892()
	{
		LootSaysWhy = B("LootSaysWhy", LootSaysWhy);
	}

	private void Load0894()
	{
		DesertEnabled = B("Desert.Enabled", DesertEnabled);
		Desert.AfterDays = Math.Max(1, Math.Min(30, I("Desert.AfterDays", Desert.AfterDays)));
		Desert.MaxLoyalty = Math.Max(0, Math.Min(99, I("Desert.MaxLoyalty", Desert.MaxLoyalty)));
		Desert.PerDay = Math.Max(0, Math.Min(5, I("Desert.PerDay", Desert.PerDay)));
	}

	private void Load0895()
	{
		BooksAllIncome = B("Econ.BooksAllIncome", BooksAllIncome);
	}

	private void Load0896()
	{
		PostIncomeEnabled = B("Econ.PostIncome", PostIncomeEnabled);
		PostIncome.PerManDollars = Math.Max(0.0, Math.Min(50.0, D("Econ.PostPerManDollars", PostIncome.PerManDollars)));
		PostIncome.MaxMenPerTown = Math.Max(0, Math.Min(10, I("Econ.PostMaxMenPerTown", PostIncome.MaxMenPerTown)));
	}

	private void Load0897()
	{
		WagesFromPocketEnabled = B("Econ.WagesFromPocket", WagesFromPocketEnabled);
		WagesPocketKeepDollars = Math.Max(0, Math.Min(1000, I("Econ.WagesPocketKeepDollars", WagesPocketKeepDollars)));
	}

	private void Load0898()
	{
		RivalBooksEnabled = B("Econ.RivalBooks", RivalBooksEnabled);
	}

	private void Load0899()
	{
		ParleyNemesisMen = B("ParleyNemesisMen", ParleyNemesisMen);
	}

	private void Load0900()
	{
		F3Picker = B("F3Picker", F3Picker);
	}

	private void Load0901()
	{
		MedicCaptives = B("MedicCaptives", MedicCaptives);
	}

	private void Load0902()
	{
		MissionIncomeEnabled = B("Econ.MissionIncome", MissionIncomeEnabled);
		MissionPurseDollars = Math.Max(0, Math.Min(100, I("Econ.MissionPurseDollars", MissionPurseDollars)));
	}

	private void Load0903()
	{
		MedsCostEnabled = B("Econ.MedsCost", MedsCostEnabled);
		MedsPerDayDollars = Math.Max(0, Math.Min(50, I("Econ.MedsPerDay", MedsPerDayDollars)));
	}

	private void Load0904()
	{
		SuppliesCostEnabled = B("Econ.SuppliesCost", SuppliesCostEnabled);
		SuppliesCentsPer = Math.Max(0, Math.Min(1000, I("Econ.SuppliesCentsPerMan", SuppliesCentsPer)));
	}

	private void Load0905()
	{
		ArmsCostEnabled = B("Econ.ArmsCost", ArmsCostEnabled);
		ArmsCentsPer = Math.Max(0, Math.Min(1000, I("Econ.ArmsCentsPerMan", ArmsCentsPer)));
	}

	private void Load0906()
	{
		PostUpkeepCostEnabled = B("Econ.PostUpkeep", PostUpkeepCostEnabled);
		PostUpkeepCentsPer = Math.Max(0, Math.Min(1000, I("Econ.PostUpkeepCentsPerMan", PostUpkeepCentsPer)));
	}

	private void Load0907()
	{
		HireCostEnabled = B("Econ.HireCost", HireCostEnabled);
		HireDollars = Math.Max(0, Math.Min(500, I("Econ.HireDollars", HireDollars)));
		HireShortLoyalty = Math.Max(0, Math.Min(30, I("Econ.HireShortLoyalty", HireShortLoyalty)));
	}

	private void Load0908()
	{
		MoneyChronEnabled = B("Econ.Chronicle", MoneyChronEnabled);
		MoneyChronLowDays = Math.Max(0, Math.Min(14, I("Econ.ChronicleLowDays", MoneyChronLowDays)));
		MoneyChronShow = Math.Max(1, Math.Min(30, I("Econ.ChronicleShow", MoneyChronShow)));
	}

	private void Load0909()
	{
		DayTickNewSteps = B("DayTick.NewSteps", DayTickNewSteps);
	}

	private void Load0910()
	{
		TimeSkipCatchUp = B("TimeSkip.CatchUp", TimeSkipCatchUp);
		TimeSkipMaxDays = Math.Max(1, Math.Min(30, I("TimeSkip.MaxDays", TimeSkipMaxDays)));
	}

	private void Load0911()
	{
		CaptiveTransport = B("CaptiveTransport", CaptiveTransport);
		TransportRiderM = Math.Max(5f, Math.Min(300f, F("TransportRiderM", TransportRiderM)));
	}

	private void Load0912()
	{
		PostPatrol = B("PostPatrol", PostPatrol);
		PatrolPct = Math.Max(0, Math.Min(100, I("PatrolPct", PatrolPct)));
		PatrolLegMs = Math.Max(5000, I("PatrolLegMs", PatrolLegMs));
		PatrolM = Math.Max(10f, F("PatrolM", PatrolM));
	}

	private void Load0913()
	{
		CrewFleeEnabled = B("CrewFlee", CrewFleeEnabled);
		CrewFleeRollMs = Math.Max(2000, I("CrewFleeRollMs", CrewFleeRollMs));
		CrewFleeMs = Math.Max(5000, I("CrewFleeMs", CrewFleeMs));
		CrewFleeLoyalty = Math.Max(0, I("CrewFleeLoyalty", CrewFleeLoyalty));
		CrewFleeCooldownMs = Math.Max(10000, I("CrewFleeCooldownMs", CrewFleeCooldownMs));
		CrewFleeScanM = Math.Max(15f, F("CrewFleeScanM", CrewFleeScanM));
	}

	private void Load0914()
	{
		CrewSurrenderEnabled = B("CrewSurrender", CrewSurrenderEnabled);
		CrewSurrenderMs = Math.Max(3000, I("CrewSurrenderMs", CrewSurrenderMs));
		CrewSurrenderYouFarM = Math.Max(10f, F("CrewSurrenderYouFarM", CrewSurrenderYouFarM));
		CrewSurrenderSaveM = Math.Max(3f, F("CrewSurrenderSaveM", CrewSurrenderSaveM));
	}

	private void Load0915()
	{
		SpyEnabled = B("Spy.Enabled", SpyEnabled);
		SpyDays = Math.Max(1, Math.Min(14, I("Spy.Days", SpyDays)));
		SpyCaughtPct = Math.Max(0, Math.Min(40, I("Spy.CaughtPct", SpyCaughtPct)));
		SpyKilledPct = Math.Max(0, Math.Min(100, I("Spy.KilledPct", SpyKilledPct)));
	}

	private void Load0916()
	{
		ArmsStockEnabled = B("ArmsStock.Enabled", ArmsStockEnabled);
		ArmsStockMax = Math.Max(1, I("ArmsStock.Max", ArmsStockMax));
		ArmsStockSellDollars = Math.Max(0, I("ArmsStock.SellDollars", ArmsStockSellDollars));
		ArmsStockBodyM = Math.Max(0.5f, Math.Min(6f, F("ArmsStock.BodyM", ArmsStockBodyM)));
		ArmsStockKeepNearYouM = Math.Max(1f, F("ArmsStock.KeepNearYouM", ArmsStockKeepNearYouM));
	}

	private void Load0917()
	{
		FamilyEnabled = B("Family.Enabled", FamilyEnabled);
	}

	private void Load0918()
	{
		FamilyLeverage = B("Family.Leverage", FamilyLeverage);
		FamilyFailPct = Math.Max(0, Math.Min(90, I("Family.FailPct", FamilyFailPct)));
		FamilyTributePct = Math.Max(0, Math.Min(100, I("Family.TributePct", FamilyTributePct)));
		FamilyTributeCapDollars = Math.Max(0, I("Family.TributeCapDollars", FamilyTributeCapDollars));
		FamilyMen = Math.Max(1, Math.Min(4, I("Family.Men", FamilyMen)));
	}

	private void Load0919()
	{
		CaravanEnabled = B("Caravan.Enabled", CaravanEnabled);
		CaravanTipPct = Math.Max(0, Math.Min(100, I("Caravan.TipPct", CaravanTipPct)));
		CaravanCarryPct = Math.Max(1, Math.Min(100, I("Caravan.CarryPct", CaravanCarryPct)));
		CaravanMinDollars = Math.Max(0, I("Caravan.MinDollars", CaravanMinDollars));
		CaravanMaxDollars = Math.Max(1, I("Caravan.MaxDollars", CaravanMaxDollars));
		CaravanBaseGuards = Math.Max(1, Math.Min(8, I("Caravan.BaseGuards", CaravanBaseGuards)));
		CaravanMen = Math.Max(1, Math.Min(6, I("Caravan.Men", CaravanMen)));
		CaravanTipDays = Math.Max(1, Math.Min(7, I("Caravan.TipDays", CaravanTipDays)));
	}

	private void Load0920()
	{
		InfightEnabled = B("Infight.Enabled", InfightEnabled);
		InfightBelowDollars = Math.Max(0, I("Infight.BelowDollars", InfightBelowDollars));
		InfightBasePct = Math.Max(0, Math.Min(60, I("Infight.BasePct", InfightBasePct)));
		InfightBleedPct = Math.Max(0, Math.Min(50, I("Infight.BleedPct", InfightBleedPct)));
		InfightDefectPct = Math.Max(0, Math.Min(100, I("Infight.DefectPct", InfightDefectPct)));
	}

	private void Load0921()
	{
		CrewSurrenderNoVanishInView = B("CrewSurrender.NoVanishInView", CrewSurrenderNoVanishInView);
		NoVanishFarM = Math.Max(40f, F("CrewSurrender.NoVanishFarM", NoVanishFarM));
		NoVanishCaptorM = Math.Max(5f, F("CrewSurrender.NoVanishCaptorM", NoVanishCaptorM));
	}

	private void Load0922()
	{
		ExchangeEnabled = B("Exchange.Enabled", ExchangeEnabled); CageSwap07444 = B("Exchange.CageSwap", CageSwap07444);
		ExchangeOfficerRank = Math.Max(2, Math.Min(6, I("Exchange.OfficerRank", ExchangeOfficerRank)));
		ExchangeOfficerMen = Math.Max(1, Math.Min(4, I("Exchange.OfficerMen", ExchangeOfficerMen)));
	}

	private void Load0923()
	{
		SnowEnabled = B("Snow.Enabled", SnowEnabled);
		SnowTripSlowerPct = Math.Max(0, Math.Min(300, I("Snow.TripSlowerPct", SnowTripSlowerPct)));
		SnowHitDelayMin = Math.Max(0, Math.Min(2880, I("Snow.HitDelayMin", SnowHitDelayMin)));
		SnowCaravanCutPct = Math.Max(0, Math.Min(100, I("Snow.CaravanCutPct", SnowCaravanCutPct)));
	}

	private void Load0924()
	{
		SquadCallPage = B("SquadCall.Page", SquadCallPage);
	}

	private void Load0975()
	{
		SquadCallSameAsF3 = B("SquadCallSameAsF3", SquadCallSameAsF3);
	}

	private void Load0925()
	{
		RenameGang = B("Rename.Gang", RenameGang);
	}

	private void Load0926()
	{
		GunStoreEnabled = B("GunStore.Enabled", GunStoreEnabled);
		GunStoreMax = Math.Max(1, Math.Min(6, I("GunStore.Max", GunStoreMax)));
	}

	private void Load0927()
	{
		HoldTimeline = B("Hold.Timeline", HoldTimeline);
		HoldDemandHour = Math.Max(1, I("Hold.RansomHour", HoldDemandHour));
		HoldMoveHour = Math.Max(HoldDemandHour, I("Hold.MoveHour", HoldMoveHour));
		HoldExecHour = Math.Max(HoldMoveHour, I("Hold.ExecHour", HoldExecHour));
		HoldStepGapHours = Math.Max(0, Math.Min(72, I("Hold.StepGapHours", HoldStepGapHours)));
	}

	private void Load0928()
	{
		HoldNeeds = B("Hold.Needs", HoldNeeds);
		HoldFoodCents = Math.Max(0, Math.Min(1000, I("Hold.FoodCents", HoldFoodCents)));
		HoldEscapePct = Math.Max(0, Math.Min(50, I("Hold.EscapePct", HoldEscapePct)));
	}

	private void Load0932()
	{
		SquadHitRecall = B("SquadHit.Recall", SquadHitRecall);
	}

	private void Load0933()
	{
		SquadMapBlips = B("SquadMap.Blips", SquadMapBlips);
		SquadMapStyle = S("SquadMap.Style", SquadMapStyle);
	}

	private void Load0934()
	{
		SquadTakeAlive = B("SquadHit.TakeAlive", SquadTakeAlive);
		TakeAliveBase = Math.Max(0, Math.Min(90, I("SquadHit.TakeAliveBase", TakeAliveBase)));
		TakeAlivePerMan = Math.Max(0, Math.Min(30, I("SquadHit.TakeAlivePerMan", TakeAlivePerMan)));
	}

	private void Load0935()
	{
		SquadHunt = B("SquadHit.Hunt", SquadHunt);
		HuntTargets = Math.Max(0, Math.Min(8, I("SquadHit.HuntTargets", HuntTargets)));
		HuntRankMinus = Math.Max(0, Math.Min(30, I("SquadHit.HuntRankMinus", HuntRankMinus)));
	}

	private void Load0936()
	{
		WaveGate = B("PostGate.WaveMode", WaveGate);
		WaveEnterPct = Math.Max(50, Math.Min(100, I("PostGate.WaveEnterPct", WaveEnterPct)));
		WaveExitPct = Math.Max(30, Math.Min(WaveEnterPct, I("PostGate.WaveExitPct", WaveExitPct)));
		WaveHoldDays = Math.Max(1, Math.Min(7, I("PostGate.HoldDays", WaveHoldDays)));
	}

	private void Load0937()
	{
		WavesOn = B("PostGate.Waves", WavesOn);
		WaveBasePerDay = Math.Max(0f, Math.Min(50f, F("PostGate.TensionPerDay", (float)WaveBasePerDay)));
		WaveGapDays = Math.Max(1, I("PostGate.WaveGapDays", WaveGapDays));
		WaveFootholdDays = Math.Max(1, I("PostGate.FootholdDays", WaveFootholdDays));
		WaveHurtPct = Math.Max(0, Math.Min(100, I("PostGate.WaveHurtPct", WaveHurtPct)));
	}

	private void Load0938()
	{
		RepostScaled = B("PostGate.ScaledRepost", RepostScaled);
		RepostStartPct = Math.Max(10, Math.Min(100, I("PostGate.RepostStartPct", RepostStartPct)));
		RepostRampDays = Math.Max(0, Math.Min(7, I("PostGate.RepostRampDays", RepostRampDays)));
	}

	private void Load0939()
	{
		PresenceOn = B("PostGate.Presence", PresenceOn);
		PresDecay = Math.Max(0f, Math.Min(10f, F("PostGate.PresenceDecayPerDay", (float)PresDecay)));
		PresMikeCap = Math.Max(0f, Math.Min(30f, F("PostGate.PresenceMikeCap", (float)PresMikeCap)));
	}

	private void Load0940()
	{
		BurialEnabled = B("BurialEnabled", BurialEnabled);
		BurialStrangers = B("BurialStrangers", BurialStrangers);
		BurialDigMs = Math.Max(2000, Math.Min(60000, I("BurialDigMs", BurialDigMs)));
		BurialCoverMs = Math.Max(1000, Math.Min(60000, I("BurialCoverMs", BurialCoverMs)));
		BurialSettleMs = Math.Max(1000, I("BurialSettleMs", BurialSettleMs));
		BurialOpenMaxMs = Math.Max(60000, I("BurialOpenMaxMs", BurialOpenMaxMs));
		BurialScanMs = Math.Max(150, I("BurialScanMs", BurialScanMs));
		BurialWordsWindowMs = Math.Max(10000, I("BurialWordsWindowMs", BurialWordsWindowMs));
		BurialWordsMs = Math.Max(2000, Math.Min(30000, I("BurialWordsMs", BurialWordsMs)));
		BurialGravesKept = Math.Max(1, I("BurialGravesKept", BurialGravesKept));
		BurialPropMax = Math.Max(0, Math.Min(30, I("BurialPropMax", BurialPropMax)));
		BurialWordsLoyalty = Math.Max(0, I("BurialWordsLoyalty", BurialWordsLoyalty));
		BurialWordsStrangerLoyalty = Math.Max(0, I("BurialWordsStrangerLoyalty", BurialWordsStrangerLoyalty));
		BurialPromptM = Math.Max(0.8f, Math.Min(4f, F("BurialPromptM", BurialPromptM)));
		BurialAheadM = Math.Max(0.6f, F("BurialAheadM", BurialAheadM));
		BurialDropM = Math.Max(1f, Math.Min(5f, F("BurialDropM", BurialDropM)));
		BurialWalkOffM = Math.Max(1f, F("BurialWalkOffM", BurialWalkOffM));
		BurialAbandonM = Math.Max(30f, F("BurialAbandonM", BurialAbandonM));
		BurialAttendM = Math.Max(0f, F("BurialAttendM", BurialAttendM));
		BurialWordsM = Math.Max(1.5f, F("BurialWordsM", BurialWordsM));
		BurialFlatProbeM = Math.Max(0.3f, F("BurialFlatProbeM", BurialFlatProbeM));
		BurialFlatMaxM = Math.Max(0.1f, F("BurialFlatMaxM", BurialFlatMaxM));
		BurialPropM = Math.Max(20f, F("BurialPropM", BurialPropM));
		BurialCrossM = F("BurialCrossM", BurialCrossM);
		BurialDigScenario = S("BurialDigScenario", BurialDigScenario);
		BurialWordsScenario = S("BurialWordsScenario", BurialWordsScenario);
		BurialHoleModels = S("BurialHoleModels", BurialHoleModels);
		BurialMoundModels = S("BurialMoundModels", BurialMoundModels);
		BurialMarkerModels = S("BurialMarkerModels", BurialMarkerModels);
	}

	private void Load0950()
	{
		PosseCallFix = B("PosseCallFix", PosseCallFix);
		LogMaxLines = Math.Max(5000, Math.Min(100000, I("LogMaxLines", LogMaxLines)));
		Log.MaxLines = (PosseCallFix ? LogMaxLines : 5000);
	}

	private void Load0951()
	{
		CrewSortAlive = B("CrewSortAlive", CrewSortAlive);
	}

	private void Load0952()
	{
		CrewOneName = B("CrewOneName", CrewOneName);
		CrewOneNameRemap = CrewOneName && B("CrewOneNameRemap", CrewOneNameRemap);
	}

	private void Load0953()
	{
		CampSleep = B("CampSleep", CampSleep);
		CampSleepM = Math.Max(1.5f, Math.Min(6f, F("CampSleepM", CampSleepM)));
		CampSleepHours = Math.Max(1, Math.Min(12, I("CampSleepHours", CampSleepHours)));
	}

	private void Load0954()
	{
		HandKeepYours = B("HandKeepYours", HandKeepYours);
	}

	private void Load0955()
	{
		F2SquadsTab = B("F2SquadsTab", F2SquadsTab);
	}

	private void Load0956()
	{
		F2DistrictsFix = B("F2DistrictsFix", F2DistrictsFix);
		DistrictsShortMax = Math.Max(1, I("DistrictsShortMax", DistrictsShortMax));
		MenuTextBudget = Math.Max(20, I("MenuTextBudget", MenuTextBudget));
	}

	private void Load0957()
	{
		ShopWhyOnce = B("ShopWhyOnce", ShopWhyOnce);
	}

	private void Load0958()
	{
		CmdGrey = B("CmdGrey", CmdGrey);
		F3OldLook = B("F3OldLook", F3OldLook);
		F3OldLookFrame = B("F3OldLookFrame", F3OldLookFrame);
	}

	private void Load0959()
	{
		ThreatWhy = B("ThreatWhy", ThreatWhy);
	}

	private void Load096()
	{
		FlipFree096.Enabled = B("Informants.FlipFreesCaptive", d: true);
		try
		{
			Log.Info(FlipFree096.CfgLine());
		}
		catch
		{
		}
	}

	private void Load0960()
	{
		CrewHoldFightRelease = B("CrewHoldFightRelease", CrewHoldFightRelease);
		HoldFightCoolMs = Math.Max(0, I("HoldFightCoolMs", HoldFightCoolMs));
	}

	private void Load0961()
	{
		F3SquadCycle = B("F3SquadCycle", F3SquadCycle);
		F3SquadHoldMs = Math.Max(250, Math.Min(2000, I("F3SquadHoldMs", F3SquadHoldMs)));
	}

	private void Load0962()
	{
		F2HeatIntelTabs = B("F2HeatIntelTabs", F2HeatIntelTabs);
	}

	private void Load0963()
	{
		BuyBackPage = B("BuyBackPage", BuyBackPage);
	}

	private void Load0964()
	{
		WipeBan = B("WipeBan", WipeBan);
		WipeBanMinDays = Math.Max(1, Math.Min(60, I("WipeBanMinDays", WipeBanMinDays)));
		WipeBanMaxDays = Math.Max(WipeBanMinDays, Math.Min(60, I("WipeBanMaxDays", WipeBanMaxDays)));
		WipeReturnPct = Math.Max(10, Math.Min(100, I("WipeReturnPct", WipeReturnPct)));
	}

	private void Load0965()
	{
		TestKeysEnabled = B("TestKeys.Enabled", TestKeysEnabled);
		Keys i = K("TestKeys.Key", TestKeysKey);
		TestKeysKey = (TestKeys.KeyAllowed((int)i) ? i : Keys.F12);
	}

	private void Load0970()
	{
		ShopBulkGuns = B("ShopBulkGuns", ShopBulkGuns); global::OutfitMod.ShopBulkGuns.BundleOn = B("ShopBulkBundle", global::OutfitMod.ShopBulkGuns.BundleOn); global::OutfitMod.ShopBulkGuns.BundlePerExtraPct = Math.Max(0, Math.Min(30, I("ShopBulkBundlePerExtraPct", global::OutfitMod.ShopBulkGuns.BundlePerExtraPct))); global::OutfitMod.ShopBulkGuns.BundleMaxPct = Math.Max(0, Math.Min(50, I("ShopBulkBundleMaxPct", global::OutfitMod.ShopBulkGuns.BundleMaxPct)));
	}

	private void Load0978()
	{
		ShopBulkOneEach = B("ShopBulkOneEach", ShopBulkOneEach);
	}

	private void Load0972()
	{
		ParleyIntelHint = B("ParleyIntelHint", ParleyIntelHint);
	}

	private void Load0973()
	{
		KillLogCrewName = B("KillLogCrewName", KillLogCrewName);
	}

	private void Load0974()
	{
		HandTrueTransfer = B("HandTrueTransfer", HandTrueTransfer);
	}

	private void Load0977()
	{
		DeathPenaltyOn = B("DeathPenalty", DeathPenaltyOn);
		DeathPenaltyInMissions = B("DeathPenaltyInMissions", DeathPenaltyInMissions);
		DeathCashPct = I("DeathCashPct", DeathCashPct);
		DeathRespectPct = I("DeathRespectPct", DeathRespectPct);
		DeathPowerPct = I("DeathPowerPct", DeathPowerPct);
	}

	private void Load0979()
	{
		HeldCampOnly = B("HeldCampOnly", HeldCampOnly);
	}

	private void Load098()
	{
		InterrogateAnywhere = B("Captive.InterrogateAnywhere", d: true);
		InterrogateAnywhere098.Enabled = InterrogateAnywhere;
		try
		{
			Log.Info(InterrogateAnywhere098.CfgLine());
		}
		catch
		{
		}
	}

	private void Load0980()
	{
		CrewTalk = B("CrewTalk", CrewTalk);
		string c = S("CrewTalkControl", CrewTalkControl).Trim();
		if (!OutfitMod.CrewTalk.KeyOk(c))
		{
			c = "INPUT_AIM_IN_AIR";
		}
		CrewTalkControl = c;
	}

	private void Load0982()
	{
		DoubleCupEnabled = B("DoubleCup.Enabled", DoubleCupEnabled);
		DoubleCupModel = S("DoubleCup.Model", DoubleCupModel);
		DoubleCupStack = DoubleCupLogic.StackCount(I("DoubleCup.Stack", DoubleCupStack));
		DoubleCupBone = S("DoubleCup.Bone", DoubleCupBone);
		DoubleCupX = F("DoubleCup.X", DoubleCupX);
		DoubleCupY = F("DoubleCup.Y", DoubleCupY);
		DoubleCupZ = F("DoubleCup.Z", DoubleCupZ);
		DoubleCupRX = F("DoubleCup.RX", DoubleCupRX);
		DoubleCupRY = F("DoubleCup.RY", DoubleCupRY);
		DoubleCupRZ = F("DoubleCup.RZ", DoubleCupRZ);
		DoubleCupStackX = F("DoubleCup.StackX", DoubleCupStackX);
		DoubleCupStackY = F("DoubleCup.StackY", DoubleCupStackY);
		DoubleCupStackZ = F("DoubleCup.StackZ", DoubleCupStackZ);
		DoubleCupAnimDict = S("DoubleCup.AnimDict", DoubleCupAnimDict);
		DoubleCupAnimClip = S("DoubleCup.AnimClip", DoubleCupAnimClip);
		DoubleCupAnimFlags = I("DoubleCup.AnimFlags", DoubleCupAnimFlags);
		string kn = S("DoubleCup.Key", "none");
		if (string.IsNullOrWhiteSpace(kn) || kn.Trim().Equals("none", StringComparison.OrdinalIgnoreCase) || !DoubleCupLogic.KeyAllowed(kn))
		{
			DoubleCupKey = Keys.None;
		}
		else
		{
			Keys i = K("DoubleCup.Key", Keys.None);
			DoubleCupKey = (DoubleCupLogic.KeyAllowed(i.ToString()) ? i : Keys.None);
		}
		DoubleCupCtrl = B("DoubleCup.Ctrl", DoubleCupCtrl);
		DoubleCupShift = B("DoubleCup.Shift", DoubleCupShift);
		if (DoubleCupKey != 0)
		{
			Log.Info("[DOUBLECUP] optional key " + (DoubleCupCtrl ? "Ctrl+" : "") + (DoubleCupShift ? "Shift+" : "") + DoubleCupKey);
		}
	}

	private void Load0983()
	{
		CrewHostagesEnabled = B("CrewHostages.Enabled", CrewHostagesEnabled);
		CrewHostagesTieReachM = Math.Max(1f, Math.Min(2.4f, F("CrewHostages.TieReachM", CrewHostagesTieReachM)));
		CrewHostagesCoverM = Math.Max(2f, Math.Min(10f, F("CrewHostages.CoverM", CrewHostagesCoverM)));
		CrewHostagesJobSec = Math.Max(20, I("CrewHostages.JobSec", CrewHostagesJobSec));
		CrewHostagesWalkSec = Math.Max(5, I("CrewHostages.WalkSec", CrewHostagesWalkSec));
		CrewHostagesTickMs = Math.Max(100, I("CrewHostages.TickMs", CrewHostagesTickMs));
		CrewHostagesTreat = B("CrewHostages.Treat", CrewHostagesTreat);
		B("CrewHostages.KillThemAllOption", d: false);
		CrewHostagesKillAllOption = false;
		CrewHostagesTargetsArrest = B("CrewHostages.TargetsArrest", CrewHostagesTargetsArrest);
		CrewHostagesTieWhenIdle = B("CrewHostages.TieWhenIdle", CrewHostagesTieWhenIdle);
		CrewHostagesCoverWhenEnemySeen = B("CrewHostages.CoverWhenEnemySeen", CrewHostagesCoverWhenEnemySeen);
		CoverFirst.Enabled = B("CrewHostages.CoverWhileThreat", d: true);
		HogtieOnly.Enabled = B("CrewHostages.HogtieOnly", d: false);
		AnyMeans.Option = B("CrewHostages.AnyMeansOption", d: true);
		AnyMeans.IniOn = B("CrewHostages.AnyMeans", d: false);
		GrabRules.GrabThreshold = F("CrewHostages.GrabThreshold", GrabRules.GrabThreshold);
		GrabRules.ThreatWeight = Math.Max(0f, F("CrewHostages.ThreatWeight", GrabRules.ThreatWeight));
		GrabRules.ExposureWeight = Math.Max(0f, F("CrewHostages.ExposureWeight", GrabRules.ExposureWeight));
		GrabRules.LosRangeM = Math.Max(5f, Math.Min(80f, F("CrewHostages.LosRange", GrabRules.LosRangeM)));
		GrabRules.EyesRadiusM = Math.Max(3f, Math.Min(30f, F("CrewHostages.EyesRadius", GrabRules.EyesRadiusM)));
		GrabRules.ReclaimSeconds = Math.Max(0, Math.Min(120, I("CrewHostages.ReclaimSeconds", GrabRules.ReclaimSeconds)));
		GrabRules.FreeGunBonus = F("CrewHostages.FreeGunBonus", GrabRules.FreeGunBonus);
		GrabRules.HealthWeight = Math.Max(0f, F("CrewHostages.HealthWeight", GrabRules.HealthWeight));
		GrabRules.CowardPenalty = Math.Max(0f, F("CrewHostages.CowardPenalty", GrabRules.CowardPenalty));
		GrabRules.DistWeight = Math.Max(0f, F("CrewHostages.DistWeight", GrabRules.DistWeight));
		GrabRules.MaxDistM = Math.Max(5f, Math.Min(60f, F("CrewHostages.MaxDist", GrabRules.MaxDistM)));
		GrabRules.AloneBonus = F("CrewHostages.AloneBonus", GrabRules.AloneBonus);
		GrabRules.MateCoverBonus = F("CrewHostages.MateCoverBonus", GrabRules.MateCoverBonus);
		GrabRules.ExposureRadiusM = Math.Max(1f, Math.Min(10f, F("CrewHostages.ExposureRadius", GrabRules.ExposureRadiusM)));
		GrabRules.BreakOffMargin = Math.Max(0f, F("CrewHostages.BreakOffMargin", GrabRules.BreakOffMargin));
		GrabRules.RecheckMs = Math.Max(500, Math.Min(10000, I("CrewHostages.RecheckMs", GrabRules.RecheckMs)));
	}

	private void Load0985()
	{
		HealEnabled = B("Heal.Enabled", HealEnabled);
		HealIncludeLaw = B("Heal.IncludeLaw", HealIncludeLaw);
		HealRules.Offered[0] = B("Heal.GangChoice", d: true);
		HealRules.Offered[1] = B("Heal.HostagesChoice", d: true);
		HealRules.Offered[2] = B("Heal.EveryoneChoice", d: true);
		HealRules.Default = Math.Max(0, Math.Min(2, I("Heal.Default", HealRules.Default)));
		HealRules.MaxHealers = Math.Max(1, Math.Min(4, I("Heal.MaxHealers", HealRules.MaxHealers)));
		HealRules.RadiusM = Math.Max(10, Math.Min(80, I("Heal.Radius", HealRules.RadiusM)));
		HealRules.ClearMs = Math.Max(0, Math.Min(60000, I("Heal.QuietSeconds", HealRules.ClearMs / 1000) * 1000));
		HealRules.JobSec = Math.Max(20, Math.Min(300, I("Heal.JobSec", HealRules.JobSec)));
		HealSentHomeCrewHeal = B("Heal.SentHomeCrewHeal", HealSentHomeCrewHeal);
	}

	private void Load0990()
	{
		LawInFight = B("LawInFight.Enabled", LawInFight);
		LawInFightMin = Math.Max(1, I("LawInFight.MinLawmen", LawInFightMin));
	}

	private void Load0991()
	{
		DeadStayDead = B("DeadStayDead.Enabled", DeadStayDead);
		DeadNameBindDrop = B("DeadStayDead.DropNameBind", DeadNameBindDrop);
	}

	private void Load0992()
	{
		PatrolLog = B("PatrolLog.Enabled", PatrolLog);
	}

	private void Load0993()
	{
		KillWeapon = B("KillWeapon.Enabled", KillWeapon);
	}

	private void Load0994()
	{
		SnapLogLimit = B("SnapLog.Enabled", SnapLogLimit);
	}

	private void Load0995()
	{
		GraveCamp.On = B("GraveAtCamp.Enabled", d: true);
		GraveCamp.RadiusM = Math.Max(10f, Math.Min(300f, F("GraveAtCamp.RadiusM", 35f)));
	}

	private void Load0996()
	{
		GangGuns.On = B("GangGunLabel.Enabled", d: true);
	}

	private void Load0997()
	{
		WordNames.On = B("WordNames.Enabled", d: true);
	}

	private void Load0998()
	{
		LockOnFast.On = B("LockOnFallback.Enabled", d: true);
		LockOnFast.WindowMs = Math.Max(10, Math.Min(600, I("LockOnFallback.RememberSec", 120))) * 1000;
	}

	private void Load0999()
	{
		HandHint.On = B("HandHint.NewGunsOnly", d: true);
	}

	private void LoadAlly07427()
	{
		Ally07427.Alliances = B("Diplomacy.Alliances", d: true);
		Ally07427.ArmyAlliance = B("Diplomacy.ArmyAlliance", d: true);
		Ally07427.AllyLoyalty = B("Diplomacy.AllyLoyalty", d: true);
		Ally07427.AllyTurf = B("Diplomacy.AllyTurf", d: true);
		Ally07427.Storyteller = B("Diplomacy.Storyteller", d: true);
		Ally07427.AllyRivalCost = B("Diplomacy.AllyRivalCost", d: true);
		Ally07427.TributeGang = Math.Max(0, I("Diplomacy.TributeGang", 250));
		Ally07427.TributeArmy = Math.Max(0, I("Diplomacy.TributeArmy", 500));
		Ally07427.ProbationDays = Math.Max(1, I("Diplomacy.ProbationDays", 7));
		Ally07427.StoryEveryDays = Math.Max(1, I("Diplomacy.StoryEveryDays", 3));
		OnSight07427.Enabled = B("Diplomacy.HeatOnSight", d: true);
		Camps07427.Tab = B("Camps.Tab", d: true);
		Camps07427.Marks = B("Camps.Marks", d: true);
		try
		{
			Log.Info(Ally07427.CfgLine());
			Log.Info("[CAMPS] Tab " + (Camps07427.Tab ? "on" : "off") + ", Marks " + (Camps07427.Marks ? "on" : "off") + " (found camps only, never hideouts, within 1.5 km)");
		}
		catch
		{
		}
	}

	private void LoadArmedSpare95()
	{
		ArmedSpare95.Enabled = B("Posse.ArmedAwareSpare", d: true);
		ArmedSpare95.ConfirmMs = Math.Max(200, Math.Min(5000, I("Posse.ArmedConfirmMs", 800)));
	}

	private void LoadBug90()
	{
		Bug90Perf.DrawCache = B("Perf.CmdDrawCache", d: true);
		Bug90Perf.DrawCacheMs = Bug90Perf.ClampInt(I("Perf.CmdDrawCacheMs", 250), 50, 1000);
		Bug90Perf.CullGateOn = B("Law.CullGate", d: true);
		Bug90Perf.CullSettleMs = Bug90Perf.ClampInt(I("Law.CullSettleMs", 3000), 0, 60000);
		Bug90Perf.CullMinIntervalMs = Bug90Perf.ClampInt(I("Law.CullMinIntervalMs", 10000), 1000, 300000);
		Bug90Perf.CullLoopMax = Bug90Perf.ClampInt(I("Law.CullLoopMax", 3), 1, 20);
		Bug90Perf.CullLoopPauseMs = Bug90Perf.ClampInt(I("Law.CullLoopPauseMs", 120000), 10000, 1800000);
		Bug90Perf.StallLog = B("Perf.StallLog", d: true);
		Bug90Perf.StallMs = Bug90Perf.ClampInt(I("Perf.StallMs", 50), 10, 5000);
		Bug90Perf.StallGapMs = Bug90Perf.ClampInt(I("Perf.StallGapMs", 250), 50, 60000);
		try
		{
			Log.Info(Bug90Perf.CfgLine());
		}
		catch
		{
		}
	}

	private void LoadBug97()
	{
		DeathHold0997.Enabled = B("DeathHold.Enabled", d: true);
		DeathHold0997.MaxHoldMs = DeathHold0997.ClampMax(I("DeathHold.MaxHoldSeconds", 90) * 1000);
		DeathHold0997.GraceMs = DeathHold0997.ClampGrace(I("DeathHold.GraceMs", 4000));
		try
		{
			Log.Info("[BUG97] cfg: DeathHold=" + DeathHold0997.Enabled + " (max " + DeathHold0997.MaxHoldMs / 1000 + " s, grace " + DeathHold0997.GraceMs + " ms)");
		}
		catch
		{
		}
	}

	private void LoadBug97b()
	{
		CampHeal0997.Enabled = B("CampHeal.Enabled", d: true);
		try
		{
			Log.Info("[BUG97] cfg: CampHeal=" + CampHeal0997.Enabled);
		}
		catch
		{
		}
	}

	private void LoadOneBody()
	{
		OneBodyGuard = B("OneBodyGuard", OneBodyGuard);
		OneBodySweepMs = Math.Max(0, I("OneBodySweepMs", OneBodySweepMs));
	}

	private void LoadP16()
	{
		ParleyGuardTalk = B("ParleyGuardTalk", ParleyGuardTalk);
		ParleyHandOver = B("ParleyHandOver", ParleyHandOver);
		HandOverBaseDollars = Math.Max(1, Math.Min(2000, I("HandOverBaseDollars", HandOverBaseDollars)));
		HandOverPerGuardDollars = Math.Max(0, Math.Min(500, I("HandOverPerGuardDollars", HandOverPerGuardDollars)));
		HandOverPayRefusePct = Math.Max(0, Math.Min(45, I("HandOverPayRefusePct", HandOverPayRefusePct)));
		HandOverTalkPct = Math.Max(5, Math.Min(80, I("HandOverTalkPct", HandOverTalkPct)));
		HandOverCoolMs = Math.Max(5000, Math.Min(600000, I("HandOverCoolMs", HandOverCoolMs)));
	}

	private void LoadP19()
	{
		ArmOneRule = B("ArmOneRule", ArmOneRule);
		ArmCheck = B("ArmCheck", ArmCheck);
		ArmCheckMs = Math.Max(500, Math.Min(10000, I("ArmCheckMs", ArmCheckMs)));
	}

	private void LoadPatrol()
	{
		PatrolEnabled = B("PatrolEnabled", PatrolEnabled);
		PatrolBlips = B("PatrolBlips", PatrolBlips);
		PatrolMinMen = Math.Max(1, Math.Min(6, I("PatrolMinMen", PatrolMinMen)));
		PatrolMaxMen = Math.Max(PatrolMinMen, Math.Min(6, I("PatrolMaxMen", PatrolMaxMen)));
		PatrolEveryMinGameMin = Math.Max(1, I("PatrolEveryMinGameMin", PatrolEveryMinGameMin));
		PatrolEveryMaxGameMin = Math.Max(PatrolEveryMinGameMin, I("PatrolEveryMaxGameMin", PatrolEveryMaxGameMin));
		PatrolAmmo = Math.Max(0, I("PatrolAmmo", PatrolAmmo));
		PatrolLifeMs = Math.Max(60000, I("PatrolLifeMs", PatrolLifeMs));
		PatrolSpawnMinM = Math.Max(100f, F("PatrolSpawnMinM", PatrolSpawnMinM));
		PatrolSpawnMaxM = Math.Max(PatrolSpawnMinM + 50f, F("PatrolSpawnMaxM", PatrolSpawnMaxM));
		PatrolDespawnM = Math.Max(PatrolSpawnMaxM + 100f, F("PatrolDespawnM", PatrolDespawnM));
		PatrolNotInTownM = Math.Max(0f, F("PatrolNotInTownM", PatrolNotInTownM));
		PatrolSpeed = Math.Max(1f, Math.Min(3f, F("PatrolSpeed", PatrolSpeed)));
		CampUseM = Math.Max(4f, Math.Min(60f, F("CampUseM", CampUseM)));
		HomeRideSpeed = Math.Max(1f, Math.Min(3f, F("HomeRideSpeed", HomeRideSpeed)));
		HomeArriveM = Math.Max(5f, F("HomeArriveM", HomeArriveM));
		HomeForgetM = Math.Max(150f, F("HomeForgetM", HomeForgetM));
		WithdrawSteps = S("WithdrawSteps", WithdrawSteps);
		SendHomeRides = B("SendHomeRides", SendHomeRides);
		CampMenEnabled = B("CampMenEnabled", CampMenEnabled);
		HomeRideTimeoutMs = Math.Max(30000, I("HomeRideTimeoutMs", HomeRideTimeoutMs));
		CampMenMax = Math.Max(0, Math.Min(6, I("CampMenMax", CampMenMax)));
		LoadWar();
	}

	private void LoadStoreDefense()
	{
		StoreDefenseEnabled = B("StoreDefenseEnabled", StoreDefenseEnabled);
		StoreDefenseInTownM = Math.Max(40f, F("StoreDefenseInTownM", StoreDefenseInTownM));
		StoreDefensePostedRadiusM = Math.Max(10f, F("StoreDefensePostedRadiusM", StoreDefensePostedRadiusM));
		StoreDefenseNearbyRadiusM = Math.Max(StoreDefensePostedRadiusM, F("StoreDefenseNearbyRadiusM", StoreDefenseNearbyRadiusM));
		StoreDefenseSpotMinM = Math.Max(10f, F("StoreDefenseSpotMinM", StoreDefenseSpotMinM));
		StoreDefenseSpotMaxM = Math.Max(StoreDefenseSpotMinM, F("StoreDefenseSpotMaxM", StoreDefenseSpotMaxM));
		StoreDefenseReactMinMs = Math.Max(500, I("StoreDefenseReactMinMs", StoreDefenseReactMinMs));
		StoreDefenseReactMaxMs = Math.Max(StoreDefenseReactMinMs, I("StoreDefenseReactMaxMs", StoreDefenseReactMaxMs));
		StoreDefenseFleeM = Math.Max(20f, F("StoreDefenseFleeM", StoreDefenseFleeM));
		StoreDefenseApproachTimeoutMs = Math.Max(8000, I("StoreDefenseApproachTimeoutMs", StoreDefenseApproachTimeoutMs));
		StoreDefenseLeaveMs = Math.Max(4000, I("StoreDefenseLeaveMs", StoreDefenseLeaveMs));
		StoreDefenseFightMs = Math.Max(30000, I("StoreDefenseFightMs", StoreDefenseFightMs));
		StoreDefenseRaidMen = Math.Max(1, Math.Min(8, I("StoreDefenseRaidMen", StoreDefenseRaidMen)));
		StoreDefenseBraveNerve = Math.Max(0, Math.Min(100, I("StoreDefenseBraveNerve", StoreDefenseBraveNerve)));
		StoreDefenseLeaveBasePct = Math.Max(0, Math.Min(100, I("StoreDefenseLeaveBasePct", StoreDefenseLeaveBasePct)));
		StoreDefenseLeavePerExtraPct = Math.Max(0, Math.Min(50, I("StoreDefenseLeavePerExtraPct", StoreDefenseLeavePerExtraPct)));
		StoreDefenseLeaveMinPct = Math.Max(0, Math.Min(100, I("StoreDefenseLeaveMinPct", StoreDefenseLeaveMinPct)));
		StoreDefenseLeaveMaxPct = Math.Max(StoreDefenseLeaveMinPct, Math.Min(100, I("StoreDefenseLeaveMaxPct", StoreDefenseLeaveMaxPct)));
		StoreDefenseBasePerMan = D("StoreDefenseBasePerMan", StoreDefenseBasePerMan);
		StoreDefenseLoyaltyWeight = D("StoreDefenseLoyaltyWeight", StoreDefenseLoyaltyWeight);
		StoreDefenseRaidPerMan = D("StoreDefenseRaidPerMan", StoreDefenseRaidPerMan);
		StoreDefenseDiceWeight = D("StoreDefenseDiceWeight", StoreDefenseDiceWeight);
		StoreDefenseHeldMinScore = D("StoreDefenseHeldMinScore", StoreDefenseHeldMinScore);
		StoreDefenseSkirmishMinScore = D("StoreDefenseSkirmishMinScore", StoreDefenseSkirmishMinScore);
		StoreDefenseSkirmishLoyaltyDip = Math.Max(0, I("StoreDefenseSkirmishLoyaltyDip", StoreDefenseSkirmishLoyaltyDip));
		StoreDefenseOverrunLoyaltyDip = Math.Max(0, I("StoreDefenseOverrunLoyaltyDip", StoreDefenseOverrunLoyaltyDip));
		StoreDefenseFreezeDays = Math.Max(1, I("StoreDefenseFreezeDays", StoreDefenseFreezeDays));
	}

	private void LoadTbHook()
	{
		TestBenchHookEnabled = B("TestBenchHook.Enabled", TestBenchHookEnabled);
	}

	internal bool IniValue07422(string k, out string v)
	{
		return IniTry07422(k, out v);
	}

	private void LoadVac()
	{
		VacEnabled = B("VacEnabled", VacEnabled);
		VacCheckMs = Math.Max(1000, I("VacCheckMs", VacCheckMs));
		VacDealBonus = Math.Max(0, Math.Min(60, I("VacDealBonus", VacDealBonus)));
		VacShiftBonus = Math.Max(0, I("VacShiftBonus", VacShiftBonus));
		VacShiftPerPosted = Math.Max(0, I("VacShiftPerPosted", VacShiftPerPosted));
		VacShiftMax = Math.Max(1, I("VacShiftMax", VacShiftMax));
		VacReturnMinMen = Math.Max(0, I("VacReturnMinMen", VacReturnMinMen));
		VacPostedWeight = Math.Max(0.0, D("VacPostedWeight", VacPostedWeight));
		VacReturnBase = D("VacReturnBase", VacReturnBase);
		VacReturnEconW = D("VacReturnEconW", VacReturnEconW);
		VacReturnMinFrac = Math.Max(0.0, Math.Min(1.0, D("VacReturnMinFrac", VacReturnMinFrac)));
		VacContestPerPosted = Math.Max(0.0, D("VacContestPerPosted", VacContestPerPosted));
		VacContestPerShop = Math.Max(0.0, D("VacContestPerShop", VacContestPerShop));
		VacContestDelayMult = Math.Max(0.1, D("VacContestDelayMult", VacContestDelayMult));
		VacWeakSpendPerUnit = Math.Max(0.0, D("VacWeakSpendPerUnit", VacWeakSpendPerUnit));
	}

	private void LoadCampCare()
	{
		PublishInCampCare = B("PublishInCampCare", PublishInCampCare);
		NemTelegraphYieldWounds = B("NemTelegraphYieldWounds", NemTelegraphYieldWounds);
	}

	private static bool ParseVec(string s, out Vector3 v, out bool unsure)
	{
		v = default(Vector3);
		unsure = false;
		if (string.IsNullOrWhiteSpace(s))
		{
			return false;
		}
		s = s.Trim();
		if (s.EndsWith("?"))
		{
			unsure = true;
			s = s.TrimEnd('?').Trim();
		}
		string[] p = s.Split(',');
		if (p.Length < 3)
		{
			return false;
		}
		if (!float.TryParse(p[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var x) || !float.TryParse(p[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var y) || !float.TryParse(p[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var z))
		{
			return false;
		}
		v = new Vector3(x, y, z);
		return true;
	}

	private void Combo(string key, string def, ref Keys k, ref bool ctrl, ref bool shift)
	{
		string s = S(key, def);
		if (string.IsNullOrWhiteSpace(s) || s.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			k = Keys.None;
			return;
		}
		ctrl = s.IndexOf("ctrl", StringComparison.OrdinalIgnoreCase) >= 0;
		shift = s.IndexOf("shift", StringComparison.OrdinalIgnoreCase) >= 0;
		if (Enum.TryParse<Keys>(s.Substring(s.LastIndexOf('+') + 1).Trim(), ignoreCase: true, out var kk))
		{
			k = kk;
		}
	}

	private double D(string k, double d)
	{
		if (!IniTry07422(k, out var s) || !double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var r))
		{
			return d;
		}
		return r;
	}

	private void LoadWar()
	{
		WarEnabled = B("WarEnabled", WarEnabled);
		HitFire = B("HitFire", HitFire);
		HitLawIndoors = B("HitLawIndoors", HitLawIndoors);
		HitClearWanted = B("HitClearWanted", HitClearWanted);
		HitBlips = B("HitBlips", HitBlips);
		SentryEnabled = B("SentryEnabled", SentryEnabled);
		HitTriggerPct = Math.Max(1, Math.Min(100, I("HitTriggerPct", HitTriggerPct)));
		WarScanMs = Math.Max(1000, I("WarScanMs", WarScanMs));
		HitMinMen = Math.Max(1, Math.Min(12, I("HitMinMen", HitMinMen)));
		HitMaxMen = Math.Max(HitMinMen, Math.Min(14, I("HitMaxMen", HitMaxMen)));
		HitStoreMen = Math.Max(0, I("HitStoreMen", HitStoreMen));
		HitAccuracy = Math.Max(0, Math.Min(100, I("HitAccuracy", HitAccuracy)));
		HitAmmo = Math.Max(1, I("HitAmmo", HitAmmo));
		HitDelayMinDays = Math.Max(0.05, D("HitDelayMinDays", HitDelayMinDays));
		HitDelayMaxDays = Math.Max(HitDelayMinDays, D("HitDelayMaxDays", HitDelayMaxDays));
		HitWaitHours = Math.Max(1.0, D("HitWaitHours", HitWaitHours));
		HitRetryDays = Math.Max(0.1, D("HitRetryDays", HitRetryDays));
		HitStoreDownDays = Math.Max(0.0, D("HitStoreDownDays", HitStoreDownDays));
		DirtyStoreDownDays = Math.Max(0.0, D("DirtyStoreDownDays", DirtyStoreDownDays));
		HitStartRadius = F("HitStartRadius", HitStartRadius);
		HitSpawnMinM = F("HitSpawnMinM", HitSpawnMinM);
		HitSpawnMaxM = Math.Max(HitSpawnMinM + 20f, F("HitSpawnMaxM", HitSpawnMaxM));
		HitMinFromYouM = F("HitMinFromYouM", HitMinFromYouM);
		HitArriveM = F("HitArriveM", HitArriveM);
		HitFleeM = F("HitFleeM", HitFleeM);
		HitAbandonM = Math.Max(HitFleeM, F("HitAbandonM", HitAbandonM));
		HitRideSpeed = Math.Max(1f, Math.Min(3f, F("HitRideSpeed", HitRideSpeed)));
		HitShootSpreadM = F("HitShootSpreadM", HitShootSpreadM);
		HitShootMinZ = F("HitShootMinZ", HitShootMinZ);
		HitShootMaxZ = Math.Max(HitShootMinZ, F("HitShootMaxZ", HitShootMaxZ));
		HitFireMinM = F("HitFireMinM", HitFireMinM);
		HitFireMaxM = Math.Max(HitFireMinM + 0.5f, F("HitFireMaxM", HitFireMaxM));
		HitFireScale = F("HitFireScale", HitFireScale);
		HitKeeperRadius = F("HitKeeperRadius", HitKeeperRadius);
		HitSentryRadius = F("HitSentryRadius", HitSentryRadius);
		HitCombatRadius = F("HitCombatRadius", HitCombatRadius);
		HitLawRadius = F("HitLawRadius", HitLawRadius);
		HitMaxMs = Math.Max(60000, I("HitMaxMs", HitMaxMs));
		HitMinRunMs = Math.Max(5000, I("HitMinRunMs", HitMinRunMs));
		HitArriveTimeoutMs = Math.Max(10000, I("HitArriveTimeoutMs", HitArriveTimeoutMs));
		HitDismountMs = Math.Max(0, I("HitDismountMs", HitDismountMs));
		HitShootMs = Math.Max(1000, I("HitShootMs", HitShootMs));
		HitRoughMs = Math.Max(1000, I("HitRoughMs", HitRoughMs));
		HitRetaskMs = Math.Max(2000, I("HitRetaskMs", HitRetaskMs));
		HitFireChildren = Math.Max(0, Math.Min(25, I("HitFireChildren", HitFireChildren)));
		HitFireMs = Math.Max(5000, I("HitFireMs", HitFireMs));
		HitKillKeeperPct = Math.Max(0, Math.Min(100, I("HitKillKeeperPct", HitKillKeeperPct)));
		HitDealBreakPct = Math.Max(0, Math.Min(100, I("HitDealBreakPct", HitDealBreakPct)));
		HitStoreRespectLoss = Math.Max(0, I("HitStoreRespectLoss", HitStoreRespectLoss));
		HitWinGround = Math.Max(0, I("HitWinGround", HitWinGround));
		HitLoseGround = Math.Max(0, I("HitLoseGround", HitLoseGround));
		HitWinRespect = Math.Max(0, I("HitWinRespect", HitWinRespect));
		RenownHitWon = Math.Max(0, I("RenownHitWon", RenownHitWon));
		HitOffscreenKillPct = Math.Max(0, Math.Min(100, I("HitOffscreenKillPct", HitOffscreenKillPct)));
		HitLongGun = S("HitLongGun", HitLongGun);
		HitSidearm = S("HitSidearm", HitSidearm);
		HitPinStyle = S("HitPinStyle", HitPinStyle);
		GangEconFullPoints = Math.Max(1f, F("GangEconFullPoints", GangEconFullPoints));
		DirtyMinDays = Math.Max(0.1f, F("DirtyMinDays", DirtyMinDays));
		DirtyMaxDays = Math.Max(DirtyMinDays, F("DirtyMaxDays", DirtyMaxDays));
		DirtyBrokeEcon = F("DirtyBrokeEcon", DirtyBrokeEcon);
		DirtyBrokeMult = Math.Max(1f, F("DirtyBrokeMult", DirtyBrokeMult));
		DirtyJitterPct = Math.Max(0f, Math.Min(90f, F("DirtyJitterPct", DirtyJitterPct)));
		DirtyStartRadius = F("DirtyStartRadius", DirtyStartRadius);
		DirtyOffscreenHours = Math.Max(1f, F("DirtyOffscreenHours", DirtyOffscreenHours));
		DirtyMinMen = Math.Max(1, I("DirtyMinMen", DirtyMinMen));
		DirtyMaxMen = Math.Max(DirtyMinMen, I("DirtyMaxMen", DirtyMaxMen));
		DirtyPickMen = Math.Max(1, I("DirtyPickMen", DirtyPickMen));
		DirtyMaxMs = Math.Max(30000, I("DirtyMaxMs", DirtyMaxMs));
		DirtyLeaveMs = Math.Max(10000, I("DirtyLeaveMs", DirtyLeaveMs));
		DrivebyShootMs = Math.Max(2000, I("DrivebyShootMs", DrivebyShootMs));
		DirtyOffscreenPct = Math.Max(0, Math.Min(100, I("DirtyOffscreenPct", DirtyOffscreenPct)));
		SentryTownM = F("SentryTownM", SentryTownM);
		SentryTakenM = F("SentryTakenM", SentryTakenM);
		SentryArriveM = Math.Max(1f, F("SentryArriveM", SentryArriveM));
		SentryRetaskMs = Math.Max(2000, I("SentryRetaskMs", SentryRetaskMs));
		ProtectChancePerTier = Math.Max(0, I("ProtectChancePerTier", ProtectChancePerTier));
		ProtectChancePerRespect = Math.Max(0.0, D("ProtectChancePerRespect", ProtectChancePerRespect));
		ProtectPayPerTier = Math.Max(0.0, D("ProtectPayPerTier", ProtectPayPerTier));
		ProtectPayPerRespect = Math.Max(0.0, D("ProtectPayPerRespect", ProtectPayPerRespect));
		Combo("WarTestKey", "Ctrl+F6", ref WarTestKey, ref WarTestCtrl, ref WarTestShift);
		Combo("DirtyTestKey", "Ctrl+Shift+F6", ref DirtyTestKey, ref DirtyTestCtrl, ref DirtyTestShift);
		NoF6_07389.Enabled = B("NoF6Keys", d: true);
		Keys w0 = WarTestKey;
		Keys d2 = DirtyTestKey;
		WarTestKey = (Keys)NoF6_07389.Guard(NoF6_07389.Enabled, (int)WarTestKey);
		DirtyTestKey = (Keys)NoF6_07389.Guard(NoF6_07389.Enabled, (int)DirtyTestKey);
		try
		{
			Log.Info("[NOF6] NoF6Keys=" + NoF6_07389.Enabled + " war test key " + ((w0 != WarTestKey) ? (w0.ToString() + " ignored (unbound)") : WarTestKey.ToString()) + ", dirty test key " + ((d2 != DirtyTestKey) ? (d2.ToString() + " ignored (unbound)") : DirtyTestKey.ToString()) + " - test hits via TestBench warforce / warforcedirty");
		}
		catch
		{
		}
		Combo("PositionKey", "Shift+F4", ref PosKey, ref PosCtrl, ref PosShift);
		Sentries.Clear();
		SheriffOffice.Clear();
		foreach (DistrictDef d in Districts.All)
		{
			SentryDefaults.TryGetValue(d.Key, out var defS);
			string text = S("Sentries_" + d.Key, defS ?? "");
			List<SentrySpot> list = new List<SentrySpot>();
			string[] array = text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string part in array)
			{
				int c = part.IndexOf(':');
				if (c > 0 && ParseVec(part.Substring(c + 1), out var v, out var un))
				{
					list.Add(new SentrySpot
					{
						Name = part.Substring(0, c).Trim(),
						At = v,
						Idx = list.Count,
						Unsure = un
					});
				}
			}
			if (list.Count > 0)
			{
				Sentries[d.Key] = list;
			}
			SheriffDefaults.TryGetValue(d.Key, out var defO);
			if (ParseVec(S("SheriffOffice_" + d.Key, defO ?? ""), out var o, out var _))
			{
				SheriffOffice[d.Key] = o;
			}
		}
		Load0714();
		Load0715();
		Load0715b();
		Load0716();
		Load0736();
		Load0734();
		Load0738();
		Load0737();
		Load0742();
		Load0744();
		Load0745();
		Load0746();
		Load0747();
		Load0748();
		Load0749();
		Load0750();
		Load0751();
		Load0752();
		Load0753();
		Load0754();
		Load0755();
		Load0756();
		Load0757();
		Load0758();
		Load0759();
		Load0760();
		Load0761();
		Load0762();
		Load0763();
		Load0764();
		Load0764b();
		Load0764c();
		Load0764d();
		LoadVac();
		LoadCampCare();
		LoadOneBody();
		LoadBoss0747();
		LoadCell0747();
		LoadGoon0748();
		LoadHeadsUp();
		LoadAuditFix();
		LoadGuardian();
		Load0770();
		Load0772();
		Load0773();
		Load0774();
		Load0774b();
		LoadStoreDefense();
		Load0778();
		Load0778b();
		Load0779();
		Load0780();
		Load0781();
		Load0782();
		Load0783();
		Load0784();
		Load0785();
		Load0789();
		Load0790();
		Load0791();
		Load0792();
		Load0793();
		Load0794();
		Load0795();
		Load0796();
		Load0797();
		Load0798();
		Load0799();
		Load0800();
		Load0801();
		Load0802();
		Load0803();
		Load0804();
		Load0805();
		Load0806();
		Load0807();
		Load0808();
		Load0815();
		Load0816();
		Load0818();
		Load0819();
		Load0822();
		Load0826();
		Load0827();
		Load0828();
		Load0829();
		Load0830();
		Load0831();
		Load0832();
		Load0833();
		Load0835();
		Load0836();
		Load0837();
		Load0838();
		Load0839();
		Load0840();
		Load0841();
		Load0842();
		Load0843();
		Load0844();
		Load0845();
		Load0809();
		Load0847();
		Load0849();
		Load0850();
		Load0851();
		Load0852();
		Load0853();
		Load0854();
		Load0855();
		Load0856();
		Load0857();
		Load0858();
		LoadP19();
		LoadP16();
		Load0863();
		Load0864();
		Load0865();
		Load0866();
		Load0868();
		Load0869();
		Load0870();
		Load0872();
		Load0873();
		Load0874();
		Load0875();
		Load0876();
		Load0877();
		Load0878();
		Load0879();
		Load0880();
		Load0881();
		Load0882();
		Load0883();
		Load0884();
		Load0885();
		Load0886();
		Load0887();
		Load0888();
		Load0889();
		Load0890();
		Load0891();
		Load0892();
		Load0894();
		Load0895();
		Load0896();
		Load0897();
		Load0898();
		Load0899();
		Load0900();
		Load0901();
		Load0902();
		Load0903();
		Load0904();
		Load0905();
		Load0906();
		Load0907();
		Load0908();
		Load0909();
		Load0910();
		Load0911();
		Load0912();
		Load0913();
		Load0914();
		Load0915();
		Load0916();
		Load0917();
		Load0918();
		Load0919();
		Load0920();
		Load0921();
		Load0922();
		Load0923();
		Load0924();
		Load0925();
		Load0926();
		Load0927();
		Load0928();
		Load0932();
		Load0933();
		Load0934();
		Load0935();
		Load0936();
		Load0937();
		Load0938();
		Load0939();
		Load0940();
		Load0950();
		Load0951();
		Load0952();
		Load0953();
		Load0954();
		Load0955();
		Load0956();
		Load0957();
		Load0958();
		Load0959();
		Load0960();
		Load0961();
		Load0962();
		Load0963();
		Load0964();
		Load0965();
		Load0970();
		Load0972();
		Load0973();
		Load0974();
		Load0975();
		Load0977();
		Load0978();
		Load0979();
		Load0980();
		Load0982();
		Load315();
		Load316();
		Load0990();
		Load0991();
		Load0992();
		Load0993();
		Load0994();
		Load0995();
		Load0996();
		Load0997();
		Load0998();
		Load0999();
		Load07300();
		Load07301();
		Load07302();
		Load07303();
		Load07304();
		Load0983();
		Load0985();
		Load07323();
		Load07325();
		Load07327();
		Load07328();
		Load07329();
		Load07330();
		Load07331();
		Load07335();
		Load07336();
		Load07337();
		Load07338();
		Load07339();
		Load07340();
		Load07341();
		Load07342();
		Load07343();
		Load07346();
		Load07347();
		Load07348();
		Load07350();
		Load07352();
		LoadTbHook();
		foreach (KeyValuePair<string, List<SentrySpot>> kv in Sentries)
		{
			foreach (SentrySpot s in kv.Value.Where((SentrySpot x) => x.Unsure))
			{
				Log.Info("SENTRY coord UNSURE (check with Shift+" + PosKey.ToString() + " and fix Sentries_" + kv.Key + " in Outfit.ini): " + kv.Key + " " + s.Name + " " + s.At.X.ToString("0.0", CultureInfo.InvariantCulture) + "," + s.At.Y.ToString("0.0", CultureInfo.InvariantCulture) + "," + s.At.Z.ToString("0.0", CultureInfo.InvariantCulture));
			}
		}
	}
}










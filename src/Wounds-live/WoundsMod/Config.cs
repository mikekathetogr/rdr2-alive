using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace WoundsMod;

internal sealed class Config
{
	private readonly Dictionary<string, string> _v = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public string Path;

	public bool Enabled = true;

	public int LogicIntervalMs = 250;

	public int MaxPatients = 32;

	public int MaxHitsPerFrame = 6;

	public float CleanupDistance = 250f;

	public int MaxErrorsBeforeKill = 25;

	public bool DebugLog;

	public bool DebugHits;

	public int DedupeMs = 150;

	public bool DetectGunBlows = true;

	public bool NoFalseWhip = true;

	public float GunBlowRange = 1.8f;

	public int GunBlowShotWindowMs = 250;

	public bool UseAimRay = true;

	public bool BluntGuard = true;

	public int BluntHeadCap = 7;

	public int BluntBodyCap = 3;

	public float BluntFloorFraction = 0.2f;

	public int BluntKnockoutHeadBlows = 4;

	public int BluntKillHeadBlows = 10;

	public int BluntHeadBlowForgetSec = 90;

	public bool BluntSoftRestore = true;

	public int BluntSoftRagdollMs = 1200;

	public bool ShopEnabled = true;

	public bool ShopHideUnderVanillaUi = true;

	public float ShopRadius = 4.5f;

	public int ShopHoldMs = 500;

	public KeyCombo ShopMenuKey = KeyCombo.Of(Keys.N);

	public int PriceBandage = 10;

	public int PriceTourniquet = 50;

	public int PriceSplint = 25;

	public int PriceChestSeal = 50;

	public int PriceDisinfect = 25;

	public int PriceStimulant = 100;

	public List<string> ShopList = new List<string>
	{
		"Valentine doctor = -286.83, 806.38, 119.39, doctor", "Saint Denis doctor = 2725.10, -1230.73, 50.37, doctor", "Strawberry doctor = -1806.50, -430.50, 158.83, doctor", "Rhodes doctor = 1372.43, -1305.73, 77.97, doctor", "Blackwater doctor = -807.85, -1239.01, 43.56, doctor", "Armadillo doctor = -3650.37, -2645.63, -13.45, doctor", "Valentine general store = -324.14, 803.51, 117.88, store", "Rhodes general store = 1329.80, -1294.37, 77.02, store", "Strawberry general store = -1789.78, -388.15, 160.33, store", "Annesburg general store = 2930.97, 1365.38, 45.20, store",
		"Saint Denis general store = 2859.36, -1202.19, 49.59, store", "Tumbleweed general store = -5486.04, -2937.99, -0.40, store", "Armadillo general store = -3687.35, -2623.34, -13.43, store", "Blackwater general store = -784.77, -1322.15, 43.88, store", "Van Horn general store = 3025.60, 562.29, 44.72, store"
	};

	public bool BluntNoLethalMelee = true;

	public bool BluntPreventTakedowns;

	public bool BluntNoVanillaKnockout = true;

	public bool BluntAllowChoke = true;

	// 0.9.9.82 E-11: a cuffed or hogtied captive is never a lethal choke target. false = 0.9.9.81
	public bool ChokeSparesCaptives = true;

	public bool BrainKillNeedsGun = true;

	public bool TonicRevertNotFall = true;

	public bool MeleeDisarm = true;

	public bool MeleeDisarmKeepHolstered = true;

	public float BluntChokeBehindAngle = 110f;

	public float BluntChokeRangeM = 2f;

	public bool BluntKoRagdoll = true;

	public int BluntKoMinSec = 120;

	public int BluntKoMaxSec = 300;

	public int BluntHoldResetMs = 400;

	public int BluntHoldSliceMs = 2000;

	public bool PublishBluntKoOnQuery = true;

	public bool BluntKoUseVanillaTask = true;

	public bool BluntKoAllowHogtie = true;

	public bool BluntKoAllowCarry = true;

	public int PromptDebounceMs = 400;

	public bool NeverDisableReload = true;

	public bool BlockExternalDeaths = true;

	public bool BlockExternalDeathsNonLethal = true;

	public float PinWipeMinDmg = 400f;

	public float LethalBleedPerSec = 0.3f;

	public bool XrayReconcile = true;

	public bool XrayReclassify;

	public int DeadExamHoldMs = 30000;

	public bool PublishVerdicts = true;

	public string XrayLogPath = "";

	public int XrayPollMs = 1500;

	public float XrayMatchSeconds = 1.5f;

	public bool UseSatchel = true;

	public string SatchelBandageItems = "CONSUMABLE_MEDICINE,CONSUMABLE_POTENT_MEDICINE";

	public string SatchelDisinfectItems = "CONSUMABLE_MOONSHINE,CONSUMABLE_WHISKEY,CONSUMABLE_GIN,CONSUMABLE_RUM,CONSUMABLE_BRANDY";

	public string SatchelSplintItems = "";

	public string SatchelTourniquetItems = "";

	public string SatchelChestSealItems = "";

	public bool ImprovisedSplint = true;

	public bool PulseIndicator = true;

	public float PulseX = 0.015f;

	public float PulseY = 0.3f;

	public bool HudShowBlood;

	public int ConcussionHeadBlows = 2;

	public bool LeftForDead = true;

	public int LfdWakeMinSec = 60;

	public int LfdWakeMaxSec = 300;

	public int LfdWakeChance = 60;

	public int LfdDieChance = 70;

	public int LfdExtraBlowPenalty = 5;

	public float LfdHealthFraction = 0.08f;

	public bool LfdWakeWander = true;

	public bool WakeReleaseHostagePose = true;

	public bool AllowSelfHealOnH;

	public bool DeadCardIgnoresAim = true;

	public bool HorseGuard = true;

	public float HorseBumpRadius = 2.2f;

	public int HorseKickCap = 35;

	public float HorseFloorFraction = 0.25f;

	public float HorseConcussionDamage = 60f;

	public bool PlayerHealthFollowsWounds = true;

	public float PlayerHealthDrainPerSec = 0.03f;

	public int TonicMinHeal = 40;

	public int TonicReliefSeconds = 300;

	public float TonicBloodRestore = 25f;

	public bool BandagedFleshLegRuns = true;

	public bool HideUnderOtherPanels = true;

	public bool CleanDeathCause = true;

	public bool HandOffToDowned = true;

	public int HandOffHealth = 90;

	public int HandOffTimeoutMs = 8000;

	public float DownedPatchTimerFraction = 0.5f;

	public bool RegenGate = true;

	public bool RegenBlockWhileBleeding = true;

	public bool RegenBlockInCombat = true;

	public float RegenFreeMult = 1f;

	public float NpcWeaponDamageMult;

	public int PlayerHealthWriteMinMs = 500;

	public bool HideCores = true;

	public bool ShowNpcHitPopups;

	public KeyCombo NpcHitPopupKey = KeyCombo.Of(Keys.I, ctrl: true, shift: true);

	public int MaxConfirmedPlayerFistDamage = 8;

	public bool ShowHints = true;

	public bool AffectPlayer = true;

	public bool AffectNpcs = true;

	public bool PollFallback = true;

	public int EventFailsBeforeDisable = 4;

	public float LateDiscoveryRadius = 25f;

	public int LateDiscoverySeconds = 20;

	public int PollMinHealthDrop = 5;

	public int PollIntervalMs = 150;

	public int PedScanMs = 500;

	public int PinTickMs = 500;

	public int FlagReassertMs = 5000;

	public int ShopScanMs = 500;

	public float PollRadius = 80f;

	public int PollMaxPeds = 96;

	public bool UseDamageEvents = true;

	public bool UsePrompts = true;

	public string TreatControl = "INPUT_WHISTLE";

	public string NextControl = "";

	public string PromptGroupMode = "auto";

	public bool BlockWhistle = true;

	public string AltControl = "";

	public string ScrollNextControl = "None";

	public string ScrollPrevControl = "None";

	public int TreatHoldMs = 500;

	public bool BlockWhistleOnSelfHold;

	public int NextHoldMs = 500;

	public int ListTimeoutMs = 15000;

	public float SelfTreatCalmSeconds = 8f;

	public float SelfTreatMaxSpeed = 0.3f;

	public bool SuppressConflictingControls = true;

	public bool HideWhenGameUsesControl;

	public int PromptScanIntervalMs = 100;

	public int NearbyScanIntervalMs = 600;

	public float WoundNotifySeconds = 6f;

	public KeyCombo SelfTreatKey = KeyCombo.Of(Keys.T);

	public KeyCombo KillSwitchKey = KeyCombo.Of(Keys.W, ctrl: true, shift: true);

	public bool AvoidHostagePeds = true;

	public bool ExamineAlwaysOnRestrained = true;

	public bool ExamineCarriedNoAnim = true;

	public bool IgnoreHWhenTalkPrompt = true;

	public bool TalkYieldLockOn = true;

	public string TalkControls = "INPUT_INTERACT_OPTION2";

	public int TalkGraceMs = 1500;

	public bool TalkTreatableWins = true;

	public float TalkTreatableBloodLossPct = 3f;

	public int TalkStickyMs = 1000;

	public int TalkStickyMaxMs = 15000;

	public bool HoldNeedsVisibleWholeTime = true;

	public bool HTapExamine;

	public int KillMoveLfdPct = 25;

	public int KillMoveLfdDelayMs = 3500;

	public float KillMoveMinDamage = 500f;

	public bool LabelFollowsBody = true;

	public bool KnifeFromHeld = true;

	public bool HTapWhistle = true;

	public bool HOnePrompt = true;

	public bool DoctorDropEnabled = true;

	public float DoctorDropRadius = 12f;

	public int DoctorFeeBaseCents = 1000;

	public int DoctorFeePerWoundCents = 300;

	public bool DoctorDeferFee = true;

	public bool DoctorUseCampTreasury = true;

	public float DoctorFeePerBloodPctCents = 10f;

	public float DoctorHealBaseSec = 90f;

	public float DoctorHealPerWoundSec = 30f;

	public float DoctorHealPerBloodPctSec = 2f;

	public float DownCarryNearM = 4f;

	public int CorpseRecordMax = 512;

	public int CorpseGoneConfirmMs = 5000;

	public float CorpseMatchRadius = 1.5f;

	public bool CorpseNoRebuild = true;

	public bool SelfTScheme = true;

	public bool MenuKeysEnabled;

	public string MenuNextControl = "INPUT_SWITCH_SHOULDER";

	public string MenuUseControl = "INPUT_CONTEXT_Y";

	public int HTapMaxMs = 350;

	public string HLabelTarget = "Check & treat";

	public string HLabelSelf = "Examine yourself & treat";

	public string HMenuTagHint = "  tap H: next, hold H: use";

	public bool BlockLockOnOnHurt;

	public bool ApiConcussionNeedsHeadHit = true;

	public int HeadImpactWindowMs = 2500;

	public bool LfdConcussionNeedsHeadHit = true;

	public float FallHeadConcussMinDamage = 25f;

	public float FallHeadConcussPerDamage = 0.02f;

	public float FallHeadConcussMaxChance = 0.9f;

	public float MeleeHeadImpactMinDamage;

	public KeyCombo WoundListKey = KeyCombo.Of(Keys.K);

	public KeyCombo TreatKey = KeyCombo.Of(Keys.T);

	public KeyCombo HogtieKey;

	public Keys MenuUp = Keys.Up;

	public Keys MenuDown = Keys.Down;

	public Keys MenuSelect = Keys.Return;

	public Keys MenuBack = Keys.Back;

	public bool NumberKeysSelect = true;

	public bool KillNpcs = true;

	public bool KillPlayer = true;

	public string SpineMode = "defer";

	public bool PlayerLegEffects = true;

	public bool NpcLegEffects = true;

	public bool ArmEffects = true;

	public bool BreathEffects = true;

	public bool ScreenEffects = true;

	public bool PauseWritheOnStabilize = true;

	public float StabilizeHealthFraction = 0.8f;

	public string StabilizedBehavior = "down";

	public int StabilizedDownSeconds = 120;

	public bool HoldWounded = true;

	public float HoldRadius = 100f;

	public float HoldReleaseDist = 150f;

	public float HoldDeadSec = 300f;

	public int HoldMax = 20;

	public bool CprPinOnlyWhileCpr = true;

	public bool PickupWatch = true;

	public bool GunDiag = true;

	public bool PinCorpsesForCpr = true;

	public float CprPinRadius = 40f;

	public float ReviveHealthFraction = 0.25f;

	public bool IgnoreMissionPeds = true;

	public bool ProtectMissionPeds = true;

	public bool IncludeAnimals;

	public bool HonorOnSave = true;

	public float TreatRange = 2.8f;

	public bool HAnyPed = true;

	public float HAnyPedRange = 3f;

	public float HStandOverM = 2f;

	public bool HHintEnabled = true;

	public float HHintRangeM = 2.5f;

	public float HHintY = 0.79f;

	public float MenuRangeM = 15f;

	public float HMenuWidth = 0.36f;

	public float HMenuX = 0.03f;

	public float HMenuY = 0.16f;

	public float HMenuTextScale = 0.29f;

	public float HMenuRowH = 0.028f;

	public bool HCardClassic = true;

	public int HCardAlpha = 175;

	public int HCardShade;

	public bool ShowPromptText = true;

	public int PromptTextFallbackMs = 1500;

	public string PromptStyle = "legacy";

	public string PromptPlacement = "auto";

	public int PromptCheckMs = 500;

	public bool PromptLegacyText;

	public bool ShowFeelText;

	public bool VanillaHoldTiming = true;

	public string HoldTimingType = "MEDIUM_TIMED_EVENT";

	public int HoldFallbackMs = 1300;

	public bool MenuOptionList;

	public bool AllowSelfStabilize = true;

	public bool SkipExamine;

	public int ExamineMs = 2500;

	public int ExamineSelfMs = 2000;

	public string ExamineDict = "amb_work@world_human_crouch_inspect@male_a@idle_a";

	public string ExamineAnim = "idle_a";

	public float SelfStabilizeTimeMult = 1.5f;

	public float CancelMoveDistance = 1.5f;

	public Treatment.Durations Durations = new Treatment.Durations();

	public string TreatOtherDict = "mech_revive@unapproved";

	public string TreatOtherAnim = "revive";

	public string TreatOtherDictFallback = "amb_work@world_human_crouch_inspect@male_a@idle_a";

	public string TreatOtherAnimFallback = "idle_a";

	public string TreatSelfDict = "amb_work@world_human_crouch_inspect@male_a@idle_a";

	public string TreatSelfAnim = "idle_a";

	public string TreatSelfDictFallback = "mech_inventory@item@stimulants@inject@quick";

	public string TreatSelfAnimFallback = "quick_stimulant_inject_rhand";

	public bool InfiniteSupplies;

	public int Bandages = 8;

	public int Tourniquets = 2;

	public int Splints = 2;

	public int ChestSeals = 2;

	public int Disinfectant = 3;

	public bool PersistSupplies = true;

	public bool LootRestock = true;

	public int BandagePerLoots = 3;

	public int TourniquetPerLoots = 8;

	public int SplintPerLoots = 10;

	public int ChestSealPerLoots = 12;

	public int DisinfectPerLoots = 6;

	public int MaxCarry = 20;

	public bool LootRoll0989 = true;

	public bool GrazeKnockdown0990 = true;

	public bool FoodFromCore0991 = true;

	public bool HogtieEnabled;

	public float HogtieRange = 2.5f;

	public int HogtieVerifyMs = 1500;

	public bool HogtieNeverEscapes = true;

	public bool HogtiePausesWrithe = true;

	public bool KeepHogtiedThroughCare = true;

	public AnatomyTuning Anatomy = new AnatomyTuning();

	public CaliberTable Calibers = CaliberTable.Default();

	public Rules Rules = Rules.Default();

	public Realism Org = new Realism();

	public float PlayerBleedMult = 1f;

	public float NpcBleedMult = 1f;

	public float PlayerMaxBleedPerSec = 1.5f;

	public bool BloodEnabled = true;

	public float BloodIntensity = 1f;

	public bool BloodSpurts = true;

	public bool BloodDrips = true;

	public bool BloodGravityDrips;

	public int BloodGravityDripMax = 8;

	public float BloodGravityDripNearM = 22f;

	public float BloodGravityDripFarM = 40f;

	public float BloodGravityDripStepM = 0.035f;

	public float BloodGravityDripInwardM = 0.08f;

	public float BloodGravityDripSpeed = 0.55f;

	public float BloodGravityFallGravity = 9.8f;

	public float BloodGravityStainStepM = 0.18f;

	public int BloodGravityStainCapPed = 8;

	public int BloodGravitySpawnMinMs = 400;

	public int BloodGravitySpawnMaxMs = 1800;

	public bool TestBenchHookEnabled = true;

	public bool BloodTrail = true;

	public bool BloodPool = true;

	public bool BloodSoak = true;

	public bool BloodOnPlayer = true;

	public bool BloodChestVesselsSpurt = true;

	public int BloodMaxSpurts = 6;

	public int BloodMaxDrips = 4;

	public int BloodMaxPeds = 12;

	public float BloodSpurtMaxDist = 40f;

	public float BloodFxMaxDist = 30f;

	public float BloodDecalMaxDist = 45f;

	public bool BloodOnScreenOnly = true;

	public int BloodScanMs = 500;

	public int BloodSoakTickMs = 2000;

	public int BloodPoolTickMs = 2500;

	public int BloodTrailTickMs = 200;

	public string BloodSpurtFx = "anm_blood:ent_anim_blood_spurt_small, anm_blood:ent_anim_blood_spurt@loop, scr_odr3:scr_odr3_blood_spurt@loop";

	public string BloodDripFx = "anm_blood:ent_anim_blood_drips, anm_blood:ent_anim_stab_blood_drips, core:ped_blood_drips";

	public float BloodSpurtScale = 1.6f;

	public float BloodDripScale = 1.6f;

	public int BloodSpurtLoopMs = 220;

	public string BloodSpurtAxis = "Z";

	public int BloodHeartRestBpm = 75;

	public int BloodHeartMaxBpm = 140;

	public float BloodTrailMinBleed = 0.08f;

	public float BloodTrailStepM = 0.5f;

	public string BloodTrailMode = "both";

	public float BloodPoolMinBleed = 0.05f;

	public float BloodPoolMaxSize = 2f;

	public float BloodPoolAfterDeathSec = 40f;

	public string BloodPoolMode = "both";

	public float BloodDripAfterDeathSec = 12f;

	public string BloodSoakName = "BulletLarge";

	public int BloodSoakMaxLayers = 8;

	public float BloodSoakLayerPct = 0.25f;

	public float BloodSoakBaseScale = 0.45f;

	public float BloodSoakStepScale = 0.15f;

	public float BloodSoakRunDown = 0.03f;

	public float BloodSoakPackAtPct = 1.5f;

	public float BloodSoakPackDamage = 100f;

	public float BloodSoakPackMult = 1f;

	public string BloodPackLeftArm = "PD_Blood_Soak_Left_Arm_Murder_for_Hire_Bump";

	public string BloodPackRightArm = "PD_Blood_Soak_Right_Arm_Murder_for_Hire_Bump";

	public string BloodPackRightLeg = "PD_Mob4_Bitten_Leg_Blood_Soak_R";

	public string BloodPackLeftLeg = "";

	public string BloodPackNeck = "PD_Blood_throat_chest";

	public string BloodPackChest = "PD_Blood_Spray_FRONT_V1";

	public string BloodPackBack = "PD_Dead_John_bloody_back_vic";

	public string BloodPackHead = "";

	public bool BloodLogFx = true;

	public bool PropsEnabled = true;

	public int PropMaxActive = 24;

	public float PropDeleteAfterDeathSec = 60f;

	public bool PropClearBlood;

	public float PropTourniquetAboveM = 0.06f;

	public string PropBandage = "p_cs_bandage01x, p_bandage01x, p_cs_rag01x";

	public string PropTourniquet = "p_cs_tourniquet01x, p_cs_tourniquet02x, p_cs_rag02x";

	public string PropChestSeal = "p_cs_bandage02x, p_bandage02x, p_rag02x";

	public string PropSplint = "p_cs_tourniquetstick01x, p_stick01x, p_stick02x";

	public string PropLimbRot = "0,90,0";

	public string PropTorsoRot = "0,0,0";

	public string HoleMode = "Vanilla";

	public float EntryHoleScale = 0.3f;

	public float ExitHoleScale = 0.9f;

	public float PelletHoleScale = 0.2f;

	public string EntryHoleName = "BulletSmall";

	public string ExitHoleName = "BulletLarge";

	public string PelletHoleName = "ShotgunSmall";

	public int HoleRepaintDelayMs = 60;

	public KeyCombo HoleTestKey = KeyCombo.Of(Keys.None);

	public bool ShortHold = true;

	public int PromptMaxChars = 40;

	public bool CareAnims = true;

	public string TendDict = "script_story@mob4@ig@ig16_tend_wound_ext";

	public string TendAnim = "ig16_tend_wound_ext_success_pi_arthur";

	public bool TendPatientAnim = true;

	public string TendPatientClip = "ig16_tend_wound_ext_success_pi_jules";

	public string TourniquetDict = "mini_games@story@mob4@heal_jules@bandage@arthur";

	public string TourniquetAnim = "tourniquet_slow";

	public string TourniquetEndAnim = "tourniquet_end";

	public int TourniquetEndMs = 1600;

	public bool TourniquetSelfAnim = true;

	public bool StimulantEnabled = true;

	public string StimulantDict = "mech_inventory@item@stimulants@inject@quick";

	public string StimulantAnim = "quick_stimulant_inject_lhand_rifle";

	public string StimulantAnimUnarmed = "quick_stimulant_inject_lhand";

	public int StimulantMs = 2200;

	public int StimulantSeconds = 90;

	public float StimulantShockMask = 10f;

	public float StimulantBleedMult = 1.15f;

	public int StimulantCrashSeconds = 60;

	public float StimulantStamina = 40f;

	public KeyCombo StimulantKey = KeyCombo.Of(Keys.H, ctrl: true);

	public bool ReviveEnabled = true;

	public string ReviveDict = "mech_revive@mp@crouched";

	public int ReviveMs = 4500;

	public bool ReviveUsesStimulant = true;

	public float ReviveMaskLoss = 10f;

	public int ReviveSeconds = 240;

	public float ReviveMaxLoss = 55f;

	public float ReviveMaxExternalBleed = 0.1f;

	public float PartialTimerRelief = 0.25f;

	public bool PosseFirst = true;

	public int Stimulants = 5;

	public bool TopUpOnce;

	public int TopUpBandages = 6;

	public int TopUpTourniquets = 3;

	public int TopUpChestSeals = 3;

	public int TopUpStimulants = 5;

	public bool ArrowHeadRule = true;

	public float ArrowSkullPenEnergy = 40f;

	public int KoMaxReissues = 2;

	public bool HubClaimOnlyOutCold = true;

	public bool DoctorChestFirst = true;

	public bool KeepLockOnHurt = true;

	public bool MuteTalkOnOut = true;

	public bool LockPlacement = true;

	public bool KoKeepDown = true;

	public int KoKeepDownMs = 2500;

	public bool KoEarlyWake = true;

	public int KoEarlyWakeGraceMs = 1500;

	public bool PinWipeNeedsDown = true;

	public bool HoldReleaseDead = true;

	public bool DeadVerdictFinal = true;

	public bool KoCarryFlags = true;

	public int HoldFarGraceMs = 60000;

	public bool NoRecordAwake = true;

	public bool BleedVisualAllLocations = true;

	public int BleedVisualMinLayers = 1;

	public bool BloodRegenSkipCatchUp = true;

	public float BloodRegenSkipDetectGameMin = 5f;

	public float BloodRegenSkipMaxGameHours = 12f;

	public float BloodRegenSkipMaxPct = 25f;

	public bool BloodRegenSkipApplyToNpcs = true;

	public float BloodRegenOpenWoundMult = 0.5f;

	public float BloodRegenBleedingMult;

	public float BloodRegenOrganMult = 0.4f;

	public float BloodRegenRestMult = 1.5f;

	public float BloodRegenRestMinGameMin = 60f;

	public int BloodRegenLogMs = 15000;

	public bool SkipNoPlayerDeath = true;

	public bool CardClose = true;

	public float CardCloseDistance = 5f;

	public int CardAutoCloseSeconds = 8;

	public bool DeadGunDrop = true;

	public bool DeadNeverKo = true;

	public bool DelayedLethalIsNotInstant = true;

	public int DelayedLethalUndoTries = 3;

	public bool PinMissionPedsOnHit = true;

	public DragTuning Drag = new DragTuning();

	public bool VanillaExitHoles = true;

	public FallTuning Falls = new FallTuning();

	public bool FatalFirst = true;

	public bool CampCanRepairOrgans;

	public int CampOrganRepairSec = 120;

	public bool FieldStabilizeStopsWorsening = true;

	public bool FieldHintNeedsDoctor = true;

	public FistRules Fist = new FistRules();

	public bool FleshMergeSamePart = true;

	public float FleshRestabAdd = 0.5f;

	public float FleshRestabDim = 0.5f;

	public float FleshRestabMaxMult = 3f;

	public bool FleshDropInvalidAttacker = true;

	public float FleshMeleeReachM = 2.5f;

	public int FleshTinyDebounceMs = 2000;

	public float FleshTinyMaxDmg = 8f;

	public float FleshForceRefDmg = 50f;

	public float FleshForceMinMult = 0.25f;

	public float FleshForceMaxMult = 1f;

	public float FleshDepthRef = 1f;

	public float FleshDepthMinMult = 0.8f;

	public float FleshDepthMaxMult = 1.3f;

	public float FleshDepthZeroMult = 1f;

	public float FleshPartTorso = 1f;

	public float FleshPartLimb = 0.8f;

	public float FleshPartNeck = 1.3f;

	public float FleshPartHead = 1.1f;

	public float FleshPartDefault = 1f;

	public float FleshWeaponKnife = 1.2f;

	public float FleshWeaponArrow = 1f;

	public float FleshWeaponMelee = 0.8f;

	public float FleshWeaponDefault = 1f;

	public bool GunClear = true;

	public float GunClearOnGunM = 1f;

	public float GunClearToM = 1.4f;

	public float GunClearNearYouM = 4f;

	public bool HeadBrainOnlyInstantKill = true;

	public float HeadBrainRadius = 0.075f;

	public KnifeFixRules Knife = new KnifeFixRules();

	public KnifeCutRules KnifeCut = new KnifeCutRules();

	public bool KnifeLoot = true;

	public bool KnifeLootReleaseMission = true;

	public bool KoStatus8NotRunning = true;

	public bool KillMoveReviveFix = true;

	public bool LowBloodRunSoft = true;

	public bool LowBloodVisionSoft = true;

	public float LowBloodRunCapBlood = 25f;

	public float LowBloodVisionBlood = 25f;

	public bool HitPointBlankDrop;

	public bool HitForceKnock;

	public bool HealerEnabled = true;

	public float HealerBaseEff = 0.55f;

	public float HealerSkillEffMult = 0.45f;

	public float HealerBadPatchMaxPct = 35f;

	public float HealerBadPatchCut = 0.6f;

	public float HealerTimeBase = 8f;

	public float HealerTimeSkillMult = 0.5f;

	public float HealerTimeStopBleedMult = 1f;

	public float HealerTimeBandageMult = 1f;

	public float HealerTimeSplintMult = 1.25f;

	public float HealerTimeFieldPatchMult = 2f;

	public float HealerRangeM = 2f;

	public float HealerCancelExtraM = 0.75f;

	public bool HealerFieldPatchStabilize = true;

	public float HealerStabilizeMinEff = 0.75f;

	public string HealerDict = "amb_work@world_human_crouch_inspect@male_a@idle_a";

	public string HealerAnim = "idle_a";

	public int HealerMaxJobs = 4;

	public float SevBloodWeight = 0.5f;

	public float SevShockWeight = 0.25f;

	public float SevOrganWeight = 0.35f;

	public float SevOrganCap = 2f;

	public bool PlayerKoOwnTimer = true;

	public int PlayerKoMinSec = 10;

	public int PlayerKoMaxSec = 25;

	public bool PostEnabled = true;

	public bool PostNpcOnly = true;

	public int PostMaxConcurrent = 4;

	public bool PostDebugLog = true;

	public KeyCombo PostDebugKey = KeyCombo.Of(Keys.F7, ctrl: true, shift: true);

	public string PostSetFenceLeft = "wounds_fence_l";

	public string PostSetFenceRight = "wounds_fence_r";

	public string PostSetBearHug = "wounds_bearhug";

	public string PostSetDecerebrate = "wounds_decerebrate";

	public string PostSetFlaccid = "wounds_flaccid";

	public int PostRagdollType;

	public string PostMarkerFile = "WoundsPosture.marker";

	public bool PostRequireMarker = true;

	public int PostBlockFlags = 129;

	public int PostFlaccidMs = 1500;

	public bool FenceNeedsKnockout = true;

	public bool FenceFromFallHorse = true;

	public float FenceThresholdRatio = 1.6f;

	public float KoForceMelee = 25f;

	public float KoForceGunBlow = 25f;

	public float KoForceFall = 25f;

	public float KoForceHorse = 60f;

	public float GunBlowForce = 40f;

	public float PunchForce = 8f;

	public float ForceDamageCap = 150f;

	public float LocBack = 1.4f;

	public float LocSide = 1.2f;

	public float LocFront = 1.1f;

	public float LocTop = 1f;

	public float RotationalGain = 0.3f;

	public float StackPerConcussion = 0.25f;

	public float BulletBluntPerFtLb = 0.15f;

	public float PedToleranceSpread = 0.15f;

	public float SideThreshold = 0.35f;

	public float FenceBaseSec = 6.3f;

	public float FenceMinSec = 2f;

	public float FenceMaxSec = 16f;

	public float FenceDurExp = 1f;

	public bool DecerebrateEnabled = true;

	public bool PostTestEveryHeadshot = true;

	public float PostTestSec = 5f;

	public float MedullaTop = 0.03f;

	public float PonsTop = 0.055f;

	public float MidbrainTop = 0.075f;

	public float StemDepth = -0.01f;

	public float MedullaRadius = 0.012f;

	public float StemRadius = 0.015f;

	public float CavityRadiusPerSqrtFtLb = 0.0012f;

	public float DecerebrateBaseSec = 6f;

	public float DecerebrateMinSec = 1.5f;

	public float DecerebrateMaxSec = 8f;

	public bool RespawnNoFall = true;

	public bool RespawnClear = true;

	public int RespawnGraceMs = 6000;

	public bool ShopControlProof = true;

	public int ShopControlDebounceMs = 600;

	public int ShopControlProofMs = 90000;

	public bool ShopStepAside = true;

	public bool ShopOpenApi = true;

	// 0.9.9.103: Outfit's camp Infirmary (OutfitMod.v1.InfirmaryAt) is a doctor's counter for the buy menu only. [Shop] CampInfirmary=false turns it off.
	public bool ShopCampInfirmary = true;

	// 0.9.9.104 (Mike Q14 12 Dec): a body your men loot for you (Outfit crew loot) rolls the same medical loot as one you loot yourself, supplies to you. [Supplies] CrewLootMeds=false turns it off.
	public bool CrewLootMeds = true;

	public bool ShopControlGiveUp = true;

	public int ShopControlGiveUpSamples = 300;

	public int ShopOpenRetryMs = 1200;

	public bool SkKoStateMachine = true;

	public bool SkNoGlobalYield = true;

	public bool SkPlaceNeedsPage = true;

	public bool SkKoPermanent = true;

	public bool SkKoBlockCombat = true;

	public bool SkNoHoldLying = true;

	public bool SmallEntryWounds = true;

	public float EntryWoundScale = 0.2f;

	public bool SmallEntryHoles = true;

	public int SmallEntrySecondPassMs = 350;

	public bool ThroatSlitFinisher = true;

	public bool TonicsEnabled = true;

	public int TonicPollMs = 200;

	public bool TonicNeutralizeVanillaHp = true;

	public string PainkillerItems = "CONSUMABLE_POTENT_MEDICINE,CONSUMABLE_SPECIAL_MEDICINE,CONSUMABLE_SPECIAL_MEDICINE_CRAFTED,CONSUMABLE_TONIC,CONSUMABLE_POTENT_TONIC";

	public int PainkillerSeconds = 180;

	public float PainkillerShockMask = 20f;

	public bool PainkillerNoLimp = true;

	public bool PainkillerSteadyAim = true;

	public bool PainkillerHidePoorFx = true;

	public string WhiskeyItems = "CONSUMABLE_WHISKEY,CONSUMABLE_GIN,CONSUMABLE_RUM,CONSUMABLE_BRANDY,CONSUMABLE_MOONSHINE,CONSUMABLE_AGED_PIRATE_RUM,CONSUMABLE_RESTORATIVE,CONSUMABLE_POTENT_RESTORATIVE";

	public int WhiskeyPainSeconds = 90;

	public float WhiskeyShockMask = 10f;

	public float WhiskeyBleedMult = 1.4f;

	public int WhiskeyBleedSeconds = 180;

	public string StaminaItems = "CONSUMABLE_COFFEE,CONSUMABLE_COFFEE_USED,CONSUMABLE_GINSENG_ELIXIER,CONSUMABLE_CHEWING_TOBACCO,CONSUMABLE_POTENT_CHEWING_TOBACCO,CONSUMABLE_COCAINE_CHEWING_GUM";

	public int StaminaResistSeconds = 120;

	public float StaminaBlackoutResist = 0.35f;

	public bool StaminaItemsWork0992 = true;

	public float StaminaTonicPerSec = 1.5f;

	public float StaminaTonicBleedMult = 1.15f;

	public bool DrugsEnabled = true;

	public bool DrugsHabit = true;

	public bool DrugsOverdose = true;

	public bool DrugsCanKill0998 = true;

	public bool DoctorDrugs0999 = true;

	public bool DoctorUsesDrugs09100 = true;

	public bool DrugTonicAnim09101 = true;

	public bool DrugBodyLoad09102 = true;

	public bool DoctorCheckup09102 = true;

	public int CheckupCents09102 = 100;

	public float CheckupClearPct09102 = 33f;

	public float OdDeathGameMin0998 = 60f;

	public float DtsDep0998 = 3.5f;

	public float DtsAfterGameHours0998 = 48f;

	public bool DrugsGameClock0995 = true;

	public bool DrugsRealism0996 = true;

	public bool FaintEnabled0994 = true;

	public bool FaintFade0994 = true;

	public bool FaintOwnFadeKeepsBleed = true;

	// 0.9.9.107: a blood-loss faint hands your fate to Downed 0.1.30 (hostage / doctor / die / wake hurt).
	public bool FaintHandToDowned099107 = true;

	// 0.9.9.108 trauma kit (doctor only): price in cents, carry max, use time ms.
	public bool TraumaKit108 = true;

	// 0.9.9.109: no big blood-soak stains (body soak + knife soak packs); bullet wound decals stay.
	public bool BigStainsOff099109 = true;

	public bool PlayerSkullShotKills099110 = true;

	public bool FallVaultSafe099111 = true;

	public bool CarryNoWrithe099112 = true;

	public bool HHideOtherMenus099113 = true;

	public bool HHideCardBus099124 = true;

	public bool IgnorePhantomDownHits099114 = true;

	public bool NoTreatCorpse099115 = true;

	public bool HideBlockedRows099116 = true;

	public bool FistNoBehindKill099117 = true;

	public bool HoldNearBodies099118 = true;

	// 0.9.9.119 (Q23): IS_PLAYER_CONTROL_ON by its RDR2 wrapper instead of the GTA V hash ScriptHookRDR2 rejects.
	public bool RealControlNative099119 = true;

	public bool FirstAidButton099120 = true;

	public bool FirstAidAll099124 = true;

	public bool StickyDead099125 = true;

	public bool BlockWhistle099125 = true;

	public bool CardTidy099125 = true;

	public bool NoKnockback099125 = true;

	public bool Rules099125 = true;

	public bool VerdictIsDead099125 = true;

	public bool HungerHeals099121 = true;

	public bool KnitOverDays099122 = true;

	public bool CampMedic099122 = true;

	public float KnitDays099122 = 3f;

	public float FallMinRealDrop099111 = 2f;

	public int PriceTraumaKit108 = 1500;

	public int TraumaKitMaxCarry108 = 1;

	public int TraumaKitMs108 = 20000;

	public float FaintBlood0994 = 15f;

	public float FaintWarnBlood0994 = 22f;

	public int FaintOutSec0994 = 25;

	public int FaintMaxOutSec0994 = 90;

	public string AdrenalineItems = "CONSUMABLE_SNAKE_OIL,CONSUMABLE_POTENT_SNAKE_OIL,CONSUMABLE_SPECIAL_SNAKE_OIL_CRAFTED,CONSUMABLE_SPECIAL_TONIC_CRAFTED";

	public int AdrenalineUpSeconds = 60;

	public int AdrenalineCrashSeconds = 45;

	public float AdrenalineCrashBleedMult = 1.6f;

	public float AdrenalineCrashShockExtra = 15f;

	public bool NeedsBloodRegen = true;

	public float NeedsFedAt = 50f;

	public float NeedsDryBelow = 20f;

	public float NeedsFedRegenMult = 1.4f;

	public float NeedsDryRegenMult = 0.5f;

	public float NeedsStarvedRegenMult = 0.35f;

	public int NeedsCacheMs = 1000;

	public string MedicineItems = "CONSUMABLE_MEDICINE,CONSUMABLE_MEDICINE_USED";

	public int MedicineBandages = 1;

	public bool VestBusEnabled = true;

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
						string text3 = text2.Substring(num + 1);
						int num2 = text3.IndexOf(';');
						if (num2 >= 0)
						{
							text3 = text3.Substring(0, num2);
						}
						config._v[text + "." + text2.Substring(0, num).Trim()] = text3.Trim();
					}
				}
			}
			else
			{
				Log.Info("Wounds.ini not found at " + path + ", using defaults.");
			}
			config.Apply();
			config.Org.Load(config);
		}
		catch (Exception ex)
		{
			Log.Error("Config load failed, using defaults: " + ex.Message);
		}
		try
		{
			config.LoadPosture();
		}
		catch
		{
		}
		try
		{
			config.LoadNpcHealer();
		}
		catch
		{
		}
		try
		{
			config.LoadFieldCare();
		}
		catch
		{
		}
		try
		{
			config.LoadTonics();
		}
		catch
		{
		}
		try
		{
			config.LoadBloodRegen();
		}
		catch
		{
		}
		try
		{
			config.LoadFleshStack();
		}
		catch
		{
		}
		try
		{
			config.LoadAuditFix();
		}
		catch
		{
		}
		try
		{
			config.LoadVest();
		}
		catch
		{
		}
		try
		{
			config.LoadSkeleton();
		}
		catch
		{
		}
		try
		{
			config.LoadFist();
		}
		catch
		{
		}
		try
		{
			config.LoadShopN();
		}
		catch
		{
		}
		try
		{
			config.LoadKnife();
		}
		catch
		{
		}
		try
		{
			config.LoadFalls();
		}
		catch
		{
		}
		try
		{
			config.LoadDrag();
		}
		catch
		{
		}
		try
		{
			config.LoadCardClose();
		}
		catch
		{
		}
		try
		{
			config.LoadGunClear();
		}
		catch
		{
		}
		try
		{
			config.LoadExitHole();
		}
		catch
		{
		}
		try
		{
			config.LoadLowBlood();
		}
		catch
		{
		}
		try
		{
			config.LoadSmallEntry();
		}
		catch
		{
		}
		try
		{
			config.LoadLfdRevive();
		}
		catch
		{
		}
		try
		{
			config.LoadHeadBrain();
		}
		catch
		{
		}
		try
		{
			config.LoadBleedVisual();
		}
		catch
		{
		}
		try
		{
			config.LoadDelayedLethal();
		}
		catch
		{
		}
		try
		{
			config.LoadDeadGunDrop();
		}
		catch
		{
		}
		try
		{
			config.LoadKnifeLoot();
		}
		catch
		{
		}
		try
		{
			config.LoadThroatSlit();
		}
		catch
		{
		}
		try
		{
			config.LoadFatalFirst();
		}
		catch
		{
		}
		try
		{
			config.LoadKoStatus();
		}
		catch
		{
		}
		try
		{
			config.LoadDeadNeverKo();
		}
		catch
		{
		}
		try
		{
			config.LoadPlayerKo();
		}
		catch
		{
		}
		try
		{
			config.LoadRespawnFall();
		}
		catch
		{
		}
		try
		{
			config.LoadNoKnock();
		}
		catch
		{
		}
		try
		{
			config.LoadArrowHead();
		}
		catch
		{
		}
		try
		{
			config.LoadBlast();
		}
		catch
		{
		}
		try
		{
			config.LoadPotions();
		}
		catch
		{
		}
		try
		{
			config.LoadGrabCut();
		}
		catch
		{
		}
		try
		{
			config.LoadGunBlow();
		}
		catch
		{
		}
		try
		{
			config.LoadDressing09974();
		}
		catch
		{
		}
		try
		{
			config.LoadWhipFix09976();
		}
		catch
		{
		}
		try
		{
			config.LoadHealCancel09977();
		}
		catch
		{
		}
		try
		{
			config.Load09980();
		}
		catch
		{
		}
		try
		{
			config.Load09981();
		}
		catch
		{
		}
		try
		{
			config.LoadLeftovers09979();
		}
		catch
		{
		}
		try
		{
			config.LoadHealerCancelApi09978();
		}
		catch
		{
		}
		return config;
	}

	private void Apply()
	{
		Enabled = B("General", "Enabled", Enabled);
		LogicIntervalMs = Clamp(I("General", "LogicIntervalMs", LogicIntervalMs), 50, 2000);
		MaxPatients = Clamp(I("General", "MaxPatients", MaxPatients), 4, 64);
		MaxHitsPerFrame = Clamp(I("General", "MaxHitsPerFrame", MaxHitsPerFrame), 1, 16);
		CleanupDistance = F("General", "CleanupDistance", CleanupDistance);
		MaxErrorsBeforeKill = I("General", "MaxErrorsBeforeKill", MaxErrorsBeforeKill);
		DebugLog = B("General", "DebugLog", DebugLog);
		DebugHits = B("General", "DebugHits", DebugHits);
		DedupeMs = Clamp(I("Hits", "DedupeMs", DedupeMs), 0, 1000);
		DetectGunBlows = B("Hits", "DetectGunBlows", DetectGunBlows);
		NoFalseWhip = B("Hits", "NoFalseWhip", NoFalseWhip);
		GunBlowRange = F("Hits", "GunBlowRange", GunBlowRange);
		GunBlowShotWindowMs = I("Hits", "GunBlowShotWindowMs", GunBlowShotWindowMs);
		UseAimRay = B("Hits", "UseAimRay", UseAimRay);
		BluntGuard = B("Blunt", "Guard", BluntGuard);
		BluntHeadCap = Clamp(I("Blunt", "HeadBlowCap", BluntHeadCap), 1, 200);
		BluntBodyCap = Clamp(I("Blunt", "BodyBlowCap", BluntBodyCap), 1, 200);
		BluntFloorFraction = F("Blunt", "HealthFloorFraction", BluntFloorFraction);
		BluntKnockoutHeadBlows = I("Blunt", "KnockoutHeadBlows", BluntKnockoutHeadBlows);
		BluntKillHeadBlows = Clamp(I("Blunt", "KillHeadBlows", BluntKillHeadBlows), 1, 100);
		BluntHeadBlowForgetSec = Clamp(I("Blunt", "HeadBlowForgetSec", BluntHeadBlowForgetSec), 0, 3600);
		BluntSoftRestore = B("Blunt", "SoftRestore", BluntSoftRestore);
		BluntSoftRagdollMs = Clamp(I("Blunt", "SoftRestoreRagdollMs", BluntSoftRagdollMs), 0, 10000);
		BluntNoLethalMelee = B("Blunt", "NoLethalMelee", BluntNoLethalMelee);
		BluntPreventTakedowns = B("Blunt", "PreventTakedowns", BluntPreventTakedowns);
		BluntNoVanillaKnockout = B("Blunt", "NoVanillaKnockout", BluntNoVanillaKnockout);
		BluntAllowChoke = B("Blunt", "AllowChoke", BluntAllowChoke);
		ChokeSparesCaptives = B("Blunt", "ChokeSparesCaptives", ChokeSparesCaptives);
		BrainKillNeedsGun = B("Player", "BrainKillNeedsGun", BrainKillNeedsGun);
		TonicRevertNotFall = B("Player", "TonicRevertNotFall", TonicRevertNotFall);
		MeleeDisarm = B("Player", "MeleeDisarm", MeleeDisarm);
		MeleeDisarmKeepHolstered = B("Player", "MeleeDisarmKeepHolstered", MeleeDisarmKeepHolstered);
		BluntChokeBehindAngle = Clamp(F("Blunt", "ChokeBehindAngle", BluntChokeBehindAngle), 90f, 180f);
		BluntChokeRangeM = Clamp(F("Blunt", "ChokeRangeM", BluntChokeRangeM), 0.5f, 4f);
		BluntKoRagdoll = B("Blunt", "KoRagdoll", BluntKoRagdoll);
		BluntKoMinSec = Clamp(I("Blunt", "KoMinSec", BluntKoMinSec), 2, 600);
		BluntKoMaxSec = Clamp(I("Blunt", "KoMaxSec", BluntKoMaxSec), 2, 900);
		BluntHoldResetMs = Clamp(I("Blunt", "HoldResetMs", BluntHoldResetMs), 100, 2000);
		BluntHoldSliceMs = Clamp(I("Blunt", "HoldSliceMs", BluntHoldSliceMs), 500, 10000);
		PublishBluntKoOnQuery = B("Blunt", "PublishBluntKoOnQuery", PublishBluntKoOnQuery);
		BluntKoUseVanillaTask = B("Blunt", "UseVanillaKoTask", BluntKoUseVanillaTask);
		BluntKoAllowHogtie = B("Blunt", "AllowHogtie", BluntKoAllowHogtie);
		BluntKoAllowCarry = B("Blunt", "AllowCarry", BluntKoAllowCarry);
		PromptDebounceMs = Clamp(I("Talk", "PromptDebounceMs", PromptDebounceMs), 0, 5000);
		NeverDisableReload = B("Talk", "NeverDisableReload", NeverDisableReload);
		BlockExternalDeaths = B("Guard", "BlockExternalDeaths", BlockExternalDeaths);
		BlockExternalDeathsNonLethal = B("Guard", "BlockWhenNoLethalWound", BlockExternalDeathsNonLethal);
		PinWipeMinDmg = F("Guard", "PinWipeMinDmg", PinWipeMinDmg);
		LethalBleedPerSec = F("Guard", "LethalBleedPerSec", LethalBleedPerSec);
		XrayReconcile = B("Xray", "Reconcile", XrayReconcile);
		XrayReclassify = B("Xray", "Reclassify", XrayReclassify);
		PublishVerdicts = B("Xray", "PublishVerdicts", PublishVerdicts);
		DeadExamHoldMs = Math.Max(0, I("Examine", "DeadExamHoldMs", DeadExamHoldMs));
		XrayLogPath = S("Xray", "LogPath", XrayLogPath);
		XrayPollMs = Clamp(I("Xray", "PollMs", XrayPollMs), 500, 10000);
		XrayMatchSeconds = F("Xray", "MatchSeconds", XrayMatchSeconds);
		UseSatchel = B("Supplies", "UseSatchel", UseSatchel);
		SatchelBandageItems = S("Supplies", "SatchelBandageItems", SatchelBandageItems);
		SatchelDisinfectItems = S("Supplies", "SatchelDisinfectItems", SatchelDisinfectItems);
		SatchelSplintItems = S("Supplies", "SatchelSplintItems", SatchelSplintItems);
		SatchelTourniquetItems = S("Supplies", "SatchelTourniquetItems", SatchelTourniquetItems);
		SatchelChestSealItems = S("Supplies", "SatchelChestSealItems", SatchelChestSealItems);
		ImprovisedSplint = B("Supplies", "ImprovisedSplint", ImprovisedSplint);
		PulseIndicator = B("HUD", "PulseIndicator", PulseIndicator);
		PulseX = F("HUD", "PulseX", PulseX);
		PulseY = F("HUD", "PulseY", PulseY);
		HudShowBlood = B("HUD", "ShowBloodNumbers", HudShowBlood);
		ConcussionHeadBlows = Clamp(I("Blunt", "ConcussionHeadBlows", ConcussionHeadBlows), 1, 50);
		LeftForDead = B("LeftForDead", "Enabled", LeftForDead);
		LfdWakeMinSec = Clamp(I("LeftForDead", "WakeMinSeconds", LfdWakeMinSec), 5, 3600);
		LfdWakeMaxSec = Clamp(I("LeftForDead", "WakeMaxSeconds", LfdWakeMaxSec), 5, 3600);
		LfdWakeChance = Clamp(I("LeftForDead", "WakeChance", LfdWakeChance), 0, 100);
		LfdDieChance = Clamp(I("LeftForDead", "DieChanceIfNotWoken", LfdDieChance), 0, 100);
		LfdExtraBlowPenalty = Clamp(I("LeftForDead", "ExtraBlowPenalty", LfdExtraBlowPenalty), 0, 50);
		LfdHealthFraction = F("LeftForDead", "HealthFraction", LfdHealthFraction);
		LfdWakeWander = B("LeftForDead", "StaggerOffOnWake", LfdWakeWander);
		WakeReleaseHostagePose = B("LeftForDead", "WakeReleaseHostagePose", WakeReleaseHostagePose);
		AllowSelfHealOnH = B("Talk", "AllowSelfHealOnH", AllowSelfHealOnH);
		DeadCardIgnoresAim = B("Examine", "DeadCardIgnoresAim", DeadCardIgnoresAim);
		HorseGuard = B("Horse", "Guard", HorseGuard);
		HorseBumpRadius = F("Horse", "BumpRadius", HorseBumpRadius);
		HorseKickCap = Clamp(I("Horse", "KickCap", HorseKickCap), 1, 1000);
		HorseFloorFraction = F("Horse", "HealthFloorFraction", HorseFloorFraction);
		HorseConcussionDamage = F("Horse", "ConcussionDamage", HorseConcussionDamage);
		PlayerHealthFollowsWounds = B("Player", "HealthFollowsWounds", PlayerHealthFollowsWounds);
		PlayerHealthDrainPerSec = F("Player", "HealthDrainPerSec", PlayerHealthDrainPerSec);
		TonicMinHeal = I("Player", "TonicMinHeal", TonicMinHeal);
		TonicReliefSeconds = Clamp(I("Player", "TonicReliefSeconds", TonicReliefSeconds), 0, 3600);
		TonicBloodRestore = F("Player", "TonicBloodRestore", TonicBloodRestore);
		BandagedFleshLegRuns = B("Player", "BandagedFleshLegRuns", BandagedFleshLegRuns);
		HideUnderOtherPanels = B("HUD", "HideUnderOtherPanels", HideUnderOtherPanels);
		CleanDeathCause = B("Guard", "CleanDeathCause", CleanDeathCause);
		HandOffToDowned = B("Player", "HandOffToDowned", HandOffToDowned);
		HandOffHealth = Clamp(I("Player", "HandOffHealth", HandOffHealth), 1, 600);
		HandOffTimeoutMs = Clamp(I("Player", "HandOffTimeoutMs", HandOffTimeoutMs), 1000, 60000);
		DownedPatchTimerFraction = F("Player", "DownedPatchTimerFraction", DownedPatchTimerFraction);
		RegenGate = B("Player", "RegenGate", RegenGate);
		RegenBlockWhileBleeding = B("Player", "RegenBlockWhileBleeding", RegenBlockWhileBleeding);
		RegenBlockInCombat = B("Player", "RegenBlockInCombat", RegenBlockInCombat);
		RegenFreeMult = Math.Max(0f, Math.Min(5f, RF("Player", "RegenFreeMult", RegenFreeMult)));
		NpcWeaponDamageMult = Math.Max(0f, Math.Min(5f, RF("Player", "NpcWeaponDamageMult", NpcWeaponDamageMult)));
		PlayerHealthWriteMinMs = Clamp(I("Player", "HealthWriteMinMs", PlayerHealthWriteMinMs), 0, 5000);
		HideCores = B("Player", "HideCores", HideCores);
		ShowNpcHitPopups = B("General", "ShowNpcHitPopups", ShowNpcHitPopups);
		NpcHitPopupKey = K("General", "NpcHitPopupKey", NpcHitPopupKey);
		MaxConfirmedPlayerFistDamage = Clamp(I("General", "MaxConfirmedPlayerFistDamage", MaxConfirmedPlayerFistDamage), 0, 200);
		ShowHints = B("General", "ShowHints", ShowHints);
		AffectPlayer = B("General", "AffectPlayer", AffectPlayer);
		AffectNpcs = B("General", "AffectNpcs", AffectNpcs);
		PollFallback = B("General", "PollFallback", PollFallback);
		EventFailsBeforeDisable = Clamp(I("General", "EventFailsBeforeDisable", EventFailsBeforeDisable), 1, 1000);
		LateDiscoveryRadius = F("General", "LateDiscoveryRadius", LateDiscoveryRadius);
		LateDiscoverySeconds = Clamp(I("General", "LateDiscoverySeconds", LateDiscoverySeconds), 0, 600);
		PollMinHealthDrop = Clamp(I("General", "PollMinHealthDrop", PollMinHealthDrop), 1, 200);
		PollIntervalMs = Clamp(I("General", "PollIntervalMs", PollIntervalMs), 50, 1000);
		PedScanMs = Clamp(I("Performance", "PedScanMs", PedScanMs), 150, 3000);
		PinTickMs = Clamp(I("Performance", "PinTickMs", PinTickMs), 150, 3000);
		FlagReassertMs = Clamp(I("Performance", "FlagReassertMs", FlagReassertMs), 1000, 60000);
		ShopScanMs = Clamp(I("Performance", "ShopScanMs", ShopScanMs), 200, 3000);
		PollRadius = F("General", "PollRadius", PollRadius);
		if (PollRadius < 10f)
		{
			PollRadius = 10f;
		}
		if (PollRadius > 250f)
		{
			PollRadius = 250f;
		}
		PollMaxPeds = Clamp(I("General", "PollMaxPeds", PollMaxPeds), 8, 256);
		UseDamageEvents = B("General", "UseDamageEvents", UseDamageEvents);
		UsePrompts = B("Controls", "UsePrompts", UsePrompts);
		TreatControl = S("Controls", "TreatControl", TreatControl);
		NextControl = S("Controls", "NextControl", NextControl);
		AltControl = S("Controls", "AltControl", AltControl);
		PromptGroupMode = (S("Controls", "PromptGroupMode", PromptGroupMode) ?? "auto").Trim().ToLowerInvariant();
		BlockWhistle = B("Controls", "BlockWhistle", BlockWhistle);
		ScrollNextControl = S("Controls", "ScrollNextControl", ScrollNextControl);
		ScrollPrevControl = S("Controls", "ScrollPrevControl", ScrollPrevControl);
		TreatHoldMs = Clamp(I("Controls", "TreatHoldMs", TreatHoldMs), 100, 5000);
		BlockWhistleOnSelfHold = B("Controls", "BlockWhistleOnSelfHold", BlockWhistleOnSelfHold);
		NextHoldMs = Clamp(I("Controls", "NextHoldMs", NextHoldMs), 100, 5000);
		ListTimeoutMs = Math.Max(3000, I("Controls", "ListTimeoutMs", ListTimeoutMs));
		SelfTreatCalmSeconds = F("Controls", "SelfTreatCalmSeconds", SelfTreatCalmSeconds);
		SelfTreatMaxSpeed = F("Controls", "SelfTreatMaxSpeed", SelfTreatMaxSpeed);
		SuppressConflictingControls = B("Controls", "SuppressConflictingControls", SuppressConflictingControls);
		HideWhenGameUsesControl = B("Controls", "HideWhenGameUsesControl", HideWhenGameUsesControl);
		PromptScanIntervalMs = Clamp(I("Controls", "PromptScanIntervalMs", PromptScanIntervalMs), 50, 1000);
		NearbyScanIntervalMs = Clamp(I("Controls", "NearbyScanIntervalMs", NearbyScanIntervalMs), 250, 5000);
		WoundNotifySeconds = F("Controls", "WoundNotifySeconds", WoundNotifySeconds);
		SelfTreatKey = K("Controls", "SelfTreatKey", SelfTreatKey);
		KillSwitchKey = K("Controls", "KillSwitch", KillSwitchKey);
		AvoidHostagePeds = B("Controls", "AvoidHostagePeds", AvoidHostagePeds);
		ExamineAlwaysOnRestrained = B("Examine", "ExamineAlwaysOnRestrained", ExamineAlwaysOnRestrained);
		ExamineCarriedNoAnim = B("Examine", "ExamineCarriedNoAnim", ExamineCarriedNoAnim);
		IgnoreHWhenTalkPrompt = B("Talk", "IgnoreHWhenTalkPrompt", IgnoreHWhenTalkPrompt);
		TalkYieldLockOn = B("Talk", "TalkYieldLockOn", TalkYieldLockOn);
		TalkControls = S("Talk", "TalkControls", TalkControls);
		TalkGraceMs = Clamp(I("Talk", "TalkGraceMs", TalkGraceMs), 0, 10000);
		TalkTreatableWins = B("Talk", "TalkTreatableWins", TalkTreatableWins);
		TalkTreatableBloodLossPct = F("Talk", "TalkTreatableBloodLossPct", TalkTreatableBloodLossPct);
		TalkStickyMs = Clamp(I("Talk", "TalkStickyMs", TalkStickyMs), 0, 10000);
		TalkStickyMaxMs = Clamp(I("Talk", "TalkStickyMaxMs", TalkStickyMaxMs), 1000, 120000);
		HoldNeedsVisibleWholeTime = B("Talk", "HoldNeedsVisibleWholeTime", HoldNeedsVisibleWholeTime);
		HTapExamine = B("Talk", "HTapExamine", HTapExamine);
		HTapWhistle = B("Talk", "HTapWhistle", HTapWhistle);
		KnifeFromHeld = B("Melee", "KnifeFromHeld", KnifeFromHeld);
		LabelFollowsBody = B("Talk", "LabelFollowsBody", LabelFollowsBody);
		KillMoveMinDamage = Math.Max(0f, F("Melee", "KillMoveMinDamage", KillMoveMinDamage));
		KillMoveLfdPct = Math.Max(0, Math.Min(100, I("Melee", "KillMoveLfdPct", KillMoveLfdPct)));
		KillMoveLfdDelayMs = Math.Max(2500, I("Melee", "KillMoveLfdDelayMs", KillMoveLfdDelayMs));
		HOnePrompt = B("Talk", "HOnePrompt", HOnePrompt);
		SelfTScheme = B("Talk", "SelfTOnly", SelfTScheme);
		DoctorDropEnabled = B("Doctor", "DoctorDropEnabled", DoctorDropEnabled);
		DoctorDropRadius = F("Doctor", "DoctorDropRadius", DoctorDropRadius);
		DoctorFeeBaseCents = Clamp(I("Doctor", "DoctorFeeBaseCents", DoctorFeeBaseCents), 0, 1000000);
		DoctorFeePerWoundCents = Clamp(I("Doctor", "DoctorFeePerWoundCents", DoctorFeePerWoundCents), 0, 100000);
		DoctorFeePerBloodPctCents = F("Doctor", "DoctorFeePerBloodPctCents", DoctorFeePerBloodPctCents);
		DoctorDeferFee = B("Doctor", "DoctorDeferFee", DoctorDeferFee);
		DoctorUseCampTreasury = B("Doctor", "DoctorUseCampTreasury", DoctorUseCampTreasury);
		DoctorHealBaseSec = F("Doctor", "DoctorHealBaseSec", DoctorHealBaseSec);
		DoctorHealPerWoundSec = F("Doctor", "DoctorHealPerWoundSec", DoctorHealPerWoundSec);
		DoctorHealPerBloodPctSec = F("Doctor", "DoctorHealPerBloodPctSec", DoctorHealPerBloodPctSec);
		DownCarryNearM = F("Carry", "DownCarryNearM", DownCarryNearM);
		CorpseRecordMax = Clamp(I("Corpses", "CorpseRecordMax", CorpseRecordMax), 16, 4096);
		CorpseGoneConfirmMs = Clamp(I("Corpses", "CorpseGoneConfirmMs", CorpseGoneConfirmMs), 1000, 60000);
		CorpseMatchRadius = F("Corpses", "CorpseMatchRadius", CorpseMatchRadius);
		CorpseNoRebuild = B("Corpses", "CorpseNoRebuild", CorpseNoRebuild);
		MenuKeysEnabled = B("Talk", "MenuKeysEnabled", MenuKeysEnabled);
		MenuNextControl = S("Talk", "MenuNextControl", MenuNextControl);
		MenuUseControl = S("Talk", "MenuUseControl", MenuUseControl);
		HTapMaxMs = Clamp(I("Talk", "HTapMaxMs", HTapMaxMs), 100, 1000);
		HLabelTarget = S("Talk", "HLabelTarget", HLabelTarget);
		HLabelSelf = S("Talk", "HLabelSelf", HLabelSelf);
		HMenuTagHint = S("Talk", "HMenuTagHint", HMenuTagHint);
		BlockLockOnOnHurt = B("Talk", "BlockLockOnOnHurt", BlockLockOnOnHurt);
		ApiConcussionNeedsHeadHit = B("Concussion", "ApiConcussionNeedsHeadHit", ApiConcussionNeedsHeadHit);
		HeadImpactWindowMs = Clamp(I("Concussion", "HeadImpactWindowMs", HeadImpactWindowMs), 100, 60000);
		LfdConcussionNeedsHeadHit = B("Concussion", "LfdConcussionNeedsHeadHit", LfdConcussionNeedsHeadHit);
		FallHeadConcussMinDamage = Math.Max(0f, F("Concussion", "FallHeadConcussMinDamage", FallHeadConcussMinDamage));
		FallHeadConcussPerDamage = Math.Max(0f, F("Concussion", "FallHeadConcussPerDamage", FallHeadConcussPerDamage));
		FallHeadConcussMaxChance = Math.Max(0f, Math.Min(1f, F("Concussion", "FallHeadConcussMaxChance", FallHeadConcussMaxChance)));
		MeleeHeadImpactMinDamage = Math.Max(0f, F("Concussion", "MeleeHeadImpactMinDamage", MeleeHeadImpactMinDamage));
		WoundListKey = K("Keys", "WoundList", WoundListKey);
		TreatKey = K("Keys", "Treat", TreatKey);
		HogtieKey = K("Keys", "Hogtie", HogtieKey);
		MenuUp = K("Keys", "MenuUp", KeyCombo.Of(MenuUp)).Key;
		MenuDown = K("Keys", "MenuDown", KeyCombo.Of(MenuDown)).Key;
		MenuSelect = K("Keys", "MenuSelect", KeyCombo.Of(MenuSelect)).Key;
		MenuBack = K("Keys", "MenuBack", KeyCombo.Of(MenuBack)).Key;
		NumberKeysSelect = B("Keys", "NumberKeysSelect", NumberKeysSelect);
		KillNpcs = B("Compat", "KillNpcs", KillNpcs);
		KillPlayer = B("Compat", "KillPlayer", KillPlayer);
		SpineMode = S("Compat", "SpineMode", SpineMode).ToLowerInvariant();
		PlayerLegEffects = B("Compat", "PlayerLegEffects", PlayerLegEffects);
		NpcLegEffects = B("Compat", "NpcLegEffects", NpcLegEffects);
		ArmEffects = B("Compat", "ArmEffects", ArmEffects);
		BreathEffects = B("Compat", "BreathEffects", BreathEffects);
		ScreenEffects = B("Compat", "ScreenEffects", ScreenEffects);
		PauseWritheOnStabilize = B("Compat", "PauseWritheOnStabilize", PauseWritheOnStabilize);
		StabilizeHealthFraction = Clamp01(F("Compat", "StabilizeHealthFraction", StabilizeHealthFraction));
		StabilizedBehavior = S("Compat", "StabilizedBehavior", StabilizedBehavior).ToLowerInvariant();
		StabilizedDownSeconds = I("Compat", "StabilizedDownSeconds", StabilizedDownSeconds);
		PinCorpsesForCpr = B("Compat", "PinCorpsesForCpr", PinCorpsesForCpr);
		CprPinOnlyWhileCpr = B("Compat", "CprPinOnlyWhileCpr", CprPinOnlyWhileCpr);
		PickupWatch = B("Compat", "PickupWatch", PickupWatch);
		GunDiag = B("Compat", "GunDiag", GunDiag);
		CprPinRadius = F("Compat", "CprPinRadius", CprPinRadius);
		HoldWounded = B("Compat", "HoldWounded", HoldWounded);
		HoldRadius = F("Compat", "HoldRadius", HoldRadius);
		HoldReleaseDist = Math.Max(HoldRadius + 10f, F("Compat", "HoldReleaseDist", HoldReleaseDist));
		HoldDeadSec = F("Compat", "HoldDeadSec", HoldDeadSec);
		HoldMax = Clamp(I("Compat", "HoldMax", HoldMax), 0, 60);
		ReviveHealthFraction = Clamp01(F("Compat", "ReviveHealthFraction", ReviveHealthFraction));
		IgnoreMissionPeds = B("Compat", "IgnoreMissionPeds", IgnoreMissionPeds);
		ProtectMissionPeds = B("Compat", "ProtectMissionPeds", ProtectMissionPeds);
		IncludeAnimals = B("Compat", "IncludeAnimals", IncludeAnimals);
		HonorOnSave = B("Compat", "HonorOnSave", HonorOnSave);
		TreatRange = F("Treatment", "TreatRange", TreatRange);
		HAnyPed = B("HCheck", "AnyPed", HAnyPed);
		HAnyPedRange = Math.Max(1f, Math.Min(6f, F("HCheck", "AnyPedRange", HAnyPedRange)));
		HStandOverM = Math.Max(0f, Math.Min(4f, F("HCheck", "StandOverM", HStandOverM)));
		HHintEnabled = B("HCheck", "HintEnabled", HHintEnabled);
		HHint.DeadTag = B("HCheck", "HintDeadTag", HHint.DeadTag);
		NotHurtRule.Enabled = B("HCheck", "NotHurtToast", NotHurtRule.Enabled);
		DisarmDropRule.Enabled = B("Hits", "DisarmDrop", DisarmDropRule.Enabled);
		BodyShotRule.Enabled = B("BodyShot", "StaggerFirst", BodyShotRule.Enabled);
		CardTextRule.Enabled = B("CardText", "Enabled", CardTextRule.Enabled);
		PlayerHitLog.On = B("PlayerHitLog", "Enabled", PlayerHitLog.On);
		TorsoShotLog.On = B("Anatomy", "TorsoShotLog", TorsoShotLog.On);
		BodyShotRule.SpineDownHits = I("BodyShot", "SpineDownHits", BodyShotRule.SpineDownHits);
		BodyShotRule.SpineDownBloodPct = F("BodyShot", "SpineDownBloodPct", BodyShotRule.SpineDownBloodPct);
		BodyShotRule.StaggerMinMs = I("BodyShot", "StaggerMinMs", BodyShotRule.StaggerMinMs);
		BodyShotRule.StaggerMaxMs = I("BodyShot", "StaggerMaxMs", BodyShotRule.StaggerMaxMs);
		HHintRangeM = Math.Max(1f, Math.Min(6f, F("HCheck", "HintRangeM", HHintRangeM)));
		HHintY = Math.Max(0.3f, Math.Min(0.95f, F("HCheck", "HintY", HHintY)));
		MenuRangeM = Math.Max(3f, Math.Min(40f, F("HMenu", "MenuRangeM", MenuRangeM)));
		HMenuWidth = Math.Max(0.18f, Math.Min(0.4f, F("HMenu", "MenuWidth", HMenuWidth)));
		HMenuX = F("HMenu", "MenuX", HMenuX);
		HMenuY = F("HMenu", "MenuY", HMenuY);
		HMenuTextScale = Math.Max(0.22f, Math.Min(0.5f, F("HMenu", "MenuTextScale", HMenuTextScale)));
		HMenuRowH = Math.Max(0.022f, Math.Min(0.05f, F("HMenu", "MenuRowH", HMenuRowH)));
		HCardClassic = B("HMenu", "CardClassic", HCardClassic);
		HCardAlpha = Math.Max(60, Math.Min(255, I("HMenu", "CardAlpha", HCardAlpha)));
		HCardShade = Math.Max(0, Math.Min(120, I("HMenu", "CardShade", HCardShade)));
		ShowPromptText = B("Prompts", "ShowPromptText", ShowPromptText);
		PromptTextFallbackMs = Clamp(I("Prompts", "PromptTextFallbackMs", PromptTextFallbackMs), 0, 10000);
		PromptStyle = S("Prompts", "PromptStyle", PromptStyle).Trim().ToLowerInvariant();
		PromptPlacement = S("Prompts", "PromptPlacement", PromptPlacement).Trim().ToLowerInvariant();
		PromptCheckMs = Clamp(I("Prompts", "PromptCheckMs", PromptCheckMs), 100, 5000);
		PromptLegacyText = B("Prompts", "PromptLegacyText", PromptLegacyText);
		ShowFeelText = B("HUD", "ShowFeelText", ShowFeelText);
		VanillaHoldTiming = B("Prompts", "VanillaHoldTiming", VanillaHoldTiming);
		HoldTimingType = S("Prompts", "HoldTimingType", HoldTimingType);
		HoldFallbackMs = Clamp(I("Prompts", "HoldFallbackMs", HoldFallbackMs), 300, 5000);
		MenuOptionList = B("Prompts", "MenuOptionList", MenuOptionList);
		AllowSelfStabilize = B("Treatment", "AllowSelfStabilize", AllowSelfStabilize);
		SkipExamine = B("Examine", "SkipExamine", SkipExamine);
		ExamineMs = Clamp(I("Examine", "ExamineMs", ExamineMs), 500, 10000);
		ExamineSelfMs = Clamp(I("Examine", "ExamineSelfMs", ExamineSelfMs), 500, 10000);
		ExamineDict = S("Examine", "ExamineDict", ExamineDict);
		ExamineAnim = S("Examine", "ExamineAnim", ExamineAnim);
		SelfStabilizeTimeMult = F("Treatment", "SelfStabilizeTimeMult", SelfStabilizeTimeMult);
		CancelMoveDistance = F("Treatment", "CancelMoveDistance", CancelMoveDistance);
		Treatment.Durations durations = Durations;
		durations.Bandage = I("Treatment", "BandageMs", durations.Bandage);
		durations.Tourniquet = I("Treatment", "TourniquetMs", durations.Tourniquet);
		Treatment.OneDressingPerLimb = B("Treatment", "OneDressingPerLimb", d: true);
		durations.Splint = I("Treatment", "SplintMs", durations.Splint);
		durations.ChestSeal = I("Treatment", "ChestSealMs", durations.ChestSeal);
		durations.Disinfect = I("Treatment", "DisinfectMs", durations.Disinfect);
		durations.Stabilize = I("Treatment", "StabilizeMs", durations.Stabilize);
		durations.Cpr = I("Treatment", "CprMs", durations.Cpr);
		TreatOtherDict = S("Treatment", "TreatOtherDict", TreatOtherDict);
		TreatOtherAnim = S("Treatment", "TreatOtherAnim", TreatOtherAnim);
		TreatOtherDictFallback = S("Treatment", "TreatOtherDictFallback", TreatOtherDictFallback);
		TreatOtherAnimFallback = S("Treatment", "TreatOtherAnimFallback", TreatOtherAnimFallback);
		TreatSelfDict = S("Treatment", "TreatSelfDict", TreatSelfDict);
		TreatSelfAnim = S("Treatment", "TreatSelfAnim", TreatSelfAnim);
		TreatSelfDictFallback = S("Treatment", "TreatSelfDictFallback", TreatSelfDictFallback);
		TreatSelfAnimFallback = S("Treatment", "TreatSelfAnimFallback", TreatSelfAnimFallback);
		InfiniteSupplies = B("Supplies", "Infinite", InfiniteSupplies);
		Bandages = I("Supplies", "Bandages", Bandages);
		Tourniquets = I("Supplies", "Tourniquets", Tourniquets);
		Splints = I("Supplies", "Splints", Splints);
		ChestSeals = I("Supplies", "ChestSeals", ChestSeals);
		Disinfectant = I("Supplies", "Disinfectant", Disinfectant);
		PersistSupplies = B("Supplies", "PersistSupplies", PersistSupplies);
		LootRestock = B("Supplies", "LootRestock", LootRestock);
		BandagePerLoots = I("Supplies", "BandagePerLoots", BandagePerLoots);
		TourniquetPerLoots = I("Supplies", "TourniquetPerLoots", TourniquetPerLoots);
		SplintPerLoots = I("Supplies", "SplintPerLoots", SplintPerLoots);
		ChestSealPerLoots = I("Supplies", "ChestSealPerLoots", ChestSealPerLoots);
		DisinfectPerLoots = I("Supplies", "DisinfectPerLoots", DisinfectPerLoots);
		MaxCarry = I("Supplies", "MaxCarry", MaxCarry);
		LootRoll0989 = B("Supplies", "LootRoll", LootRoll0989);
		GrazeKnockdown0990 = B("Head", "GrazeKnockdown", GrazeKnockdown0990);
		FoodFromCore0991 = B("Needs", "FoodFromHealthCore", FoodFromCore0991);
		HogtieEnabled = B("Hogtie", "Enabled", HogtieEnabled);
		HogtieRange = F("Hogtie", "Range", HogtieRange);
		HogtieVerifyMs = I("Hogtie", "VerifyMs", HogtieVerifyMs);
		HogtieNeverEscapes = B("Hogtie", "NeverEscapes", HogtieNeverEscapes);
		HogtiePausesWrithe = B("Hogtie", "PauseWritheBleedout", HogtiePausesWrithe);
		KeepHogtiedThroughCare = B("Hogtie", "KeepHogtiedThroughCare", KeepHogtiedThroughCare);
		AnatomyTuning anatomy = Anatomy;
		anatomy.Scale = F("Anatomy", "OrganScale", anatomy.Scale);
		anatomy.MaxImpactDistance = F("Anatomy", "MaxImpactDistance", anatomy.MaxImpactDistance);
		anatomy.BulletPenetration = F("Anatomy", "BulletPenetration", anatomy.BulletPenetration);
		anatomy.MeleePenetration = F("Anatomy", "MeleePenetration", anatomy.MeleePenetration);
		anatomy.ArteryRadius = F("Anatomy", "ArteryRadius", anatomy.ArteryRadius);
		anatomy.AortaRadius = F("Anatomy", "AortaRadius", anatomy.AortaRadius);
		anatomy.VenaCavaRadius = F("Anatomy", "VenaCavaRadius", anatomy.VenaCavaRadius);
		anatomy.SvcRadius = F("Anatomy", "SvcRadius", anatomy.SvcRadius);
		anatomy.CarotidRadius = F("Anatomy", "CarotidRadius", anatomy.CarotidRadius);
		anatomy.JugularRadius = F("Anatomy", "JugularRadius", anatomy.JugularRadius);
		anatomy.BrachialRadius = F("Anatomy", "BrachialRadius", anatomy.BrachialRadius);
		anatomy.FemoralArteryRadius = F("Anatomy", "FemoralArteryRadius", anatomy.FemoralArteryRadius);
		anatomy.FemurRadius = F("Anatomy", "FemurRadius", anatomy.FemurRadius);
		Calibers = CaliberTable.Default(anatomy.BulletPenetration);
		Calibers.Enabled = B("Calibers", "Enabled", d: true);
		foreach (Caliber value in Enum.GetValues(typeof(Caliber)))
		{
			if (value != 0)
			{
				string text = S("Calibers", value.ToString(), null);
				if (text != null && !Calibers.ParseProfile(value, text))
				{
					Log.Error("Bad [Calibers] " + value.ToString() + " = " + text + " (want: penetration, boneMult, bleedMult[, ...])");
				}
			}
		}
		foreach (KeyValuePair<string, string> item in _v)
		{
			if (item.Key.StartsWith("CaliberWeapons.", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = item.Key.Substring("CaliberWeapons.".Length);
				if (CaliberTable.TryWeaponHash(text2, out var h) && Enum.TryParse<Caliber>(item.Value.Trim(), ignoreCase: true, out var result))
				{
					Calibers.Weapons[h] = result;
				}
				else
				{
					Log.Error("Bad [CaliberWeapons] " + text2 + " = " + item.Value);
				}
			}
		}
		Rules rules = Rules;
		rules.ShockBlood = F("Timers", "ShockBlood", rules.ShockBlood);
		rules.BloodRegenPerGameHour = F("Timers", "BloodRegenPerGameHour", rules.BloodRegenPerGameHour);
		rules.InfectionGameHours = F("Timers", "InfectionGameHours", rules.InfectionGameHours);
		rules.InfectionLethalGameHours = F("Timers", "InfectionLethalGameHours", rules.InfectionLethalGameHours);
		rules.InfectionKills = B("Timers", "InfectionKills", rules.InfectionKills);
		rules.TourniquetLimbLossGameHours = F("Timers", "TourniquetLimbLossGameHours", rules.TourniquetLimbLossGameHours);
		rules.GutStabilizeCures = B("Timers", "GutStabilizeCures", rules.GutStabilizeCures);
		rules.HeadKills = B("Timers", "HeadKills", rules.HeadKills);
		rules.HeartTreatable = B("Timers", "HeartTreatable", rules.HeartTreatable);
		rules.CprWindowSeconds = F("Timers", "CprWindowSeconds", rules.CprWindowSeconds);
		rules.CprMinBlood = F("Timers", "CprMinBlood", rules.CprMinBlood);
		rules.W[WoundType.Heart].DeathSeconds = F("Timers", "HeartDeathSeconds", rules.W[WoundType.Heart].DeathSeconds);
		rules.W[WoundType.Aorta].DeathSeconds = F("Timers", "AortaDeathSeconds", rules.W[WoundType.Aorta].DeathSeconds);
		rules.W[WoundType.Lung].DeathSeconds = F("Timers", "LungDeathSeconds", rules.W[WoundType.Lung].DeathSeconds);
		rules.W[WoundType.Stomach].DeathGameHours = F("Timers", "StomachDeathGameHours", rules.W[WoundType.Stomach].DeathGameHours);
		rules.W[WoundType.Gut].DeathGameHours = F("Timers", "GutDeathGameHours", rules.W[WoundType.Gut].DeathGameHours);
		foreach (WoundType value2 in Enum.GetValues(typeof(WoundType)))
		{
			WoundRule woundRule = rules.R(value2);
			woundRule.BleedPerSec = F("Bleeding", value2.ToString() + "PerSec", woundRule.BleedPerSec);
			woundRule.BandageMult = F("Bleeding", value2.ToString() + "BandageMult", woundRule.BandageMult);
		}
		PlayerBleedMult = F("Bleeding", "PlayerMult", PlayerBleedMult);
		NpcBleedMult = F("Bleeding", "NpcMult", NpcBleedMult);
		PlayerMaxBleedPerSec = Math.Max(0f, F("Bleeding", "PlayerMaxPerSec", PlayerMaxBleedPerSec));
		rules.PlayerMaxBleedPerSec = PlayerMaxBleedPerSec;
		rules.NpcMaxBleedPerSec = Math.Max(0f, F("Bleeding", "NpcMaxPerSec", rules.NpcMaxBleedPerSec));
		ShopEnabled = B("Shop", "Enabled", ShopEnabled);
		ShopHideUnderVanillaUi = B("Shop", "HideUnderVanillaUi", ShopHideUnderVanillaUi);
		ShopRadius = F("Shop", "Radius", ShopRadius);
		ShopHoldMs = Clamp(I("Shop", "HoldMs", ShopHoldMs), 100, 3000);
		ShopMenuKey = K("Shop", "MenuKey", ShopMenuKey);
		PriceBandage = Clamp(I("Shop", "PriceBandage", PriceBandage), 0, 100000);
		PriceTourniquet = Clamp(I("Shop", "PriceTourniquet", PriceTourniquet), 0, 100000);
		PriceSplint = Clamp(I("Shop", "PriceSplint", PriceSplint), 0, 100000);
		PriceChestSeal = Clamp(I("Shop", "PriceChestSeal", PriceChestSeal), 0, 100000);
		PriceDisinfect = Clamp(I("Shop", "PriceDisinfect", PriceDisinfect), 0, 100000);
		PriceStimulant = Clamp(I("Shop", "PriceStimulant", PriceStimulant), 0, 100000);
		List<string> list = new List<string>();
		for (int i = 1; i <= 60; i++)
		{
			string text3 = S("Shop", "Counter" + i, null);
			if (!string.IsNullOrWhiteSpace(text3))
			{
				list.Add(text3);
			}
		}
		if (list.Count > 0)
		{
			ShopList = list;
		}
		DeadNameCore.Enabled = B("DeadName", "Enabled", DeadNameCore.Enabled);
		DeadNameCore.NemesisFirst = B("DeadName", "NemesisFirst", DeadNameCore.NemesisFirst);
		ShooterIdLog.Enabled = B("ShooterId", "Enabled", ShooterIdLog.Enabled);
		LimbHitRule.Enabled = B("LimbHit", "Enabled", LimbHitRule.Enabled);
		LimbHitRule.DownSec = LimbHitRule.ClampSec(I("LimbHit", "DownSec", 20));
		BloodEnabled = B("Blood", "Enabled", BloodEnabled);
		BloodIntensity = Math.Max(0f, Math.Min(2f, F("Blood", "Intensity", BloodIntensity)));
		BloodSpurts = B("Blood", "ArterySpurts", BloodSpurts);
		BloodDrips = B("Blood", "Drips", BloodDrips);
		BloodGravityDrips = B("Blood", "GravityDrips", BloodGravityDrips);
		BloodGravityDripMax = Clamp(I("Blood", "GravityDripMax", BloodGravityDripMax), 0, 24);
		BloodGravityDripNearM = Math.Max(1f, F("Blood", "GravityDripNearM", BloodGravityDripNearM));
		BloodGravityDripFarM = Math.Max(BloodGravityDripNearM, F("Blood", "GravityDripFarM", BloodGravityDripFarM));
		BloodGravityDripStepM = Math.Max(0.005f, F("Blood", "GravityDripStepM", BloodGravityDripStepM));
		BloodGravityDripInwardM = Math.Max(0f, F("Blood", "GravityDripInwardM", BloodGravityDripInwardM));
		BloodGravityDripSpeed = Math.Max(0.05f, F("Blood", "GravityDripSpeed", BloodGravityDripSpeed));
		BloodGravityFallGravity = Math.Max(0f, F("Blood", "GravityFallGravity", BloodGravityFallGravity));
		BloodGravityStainStepM = Math.Max(0.04f, F("Blood", "GravityStainStepM", BloodGravityStainStepM));
		BloodGravityStainCapPed = Clamp(I("Blood", "GravityStainCapPed", BloodGravityStainCapPed), 0, 16);
		BloodGravitySpawnMinMs = Clamp(I("Blood", "GravitySpawnMinMs", BloodGravitySpawnMinMs), 50, 10000);
		BloodGravitySpawnMaxMs = Clamp(I("Blood", "GravitySpawnMaxMs", BloodGravitySpawnMaxMs), BloodGravitySpawnMinMs, 20000);
		TestBenchHookEnabled = B("TestBenchHook", "Enabled", TestBenchHookEnabled);
		BloodTrail = B("Blood", "Trail", BloodTrail);
		BloodPool = B("Blood", "Pool", BloodPool);
		BloodSoak = B("Blood", "ClothSoak", BloodSoak);
		BloodOnPlayer = B("Blood", "OnPlayer", BloodOnPlayer);
		BloodChestVesselsSpurt = B("Blood", "ChestVesselsSpurt", BloodChestVesselsSpurt);
		BloodMaxSpurts = Clamp(I("Blood", "MaxSpurts", BloodMaxSpurts), 0, 24);
		BloodMaxDrips = Clamp(I("Blood", "MaxDrips", BloodMaxDrips), 0, 24);
		BloodMaxPeds = Clamp(I("Blood", "MaxPeds", BloodMaxPeds), 1, 64);
		BloodSpurtMaxDist = F("Blood", "SpurtMaxDist", BloodSpurtMaxDist);
		BloodFxMaxDist = F("Blood", "FxMaxDist", BloodFxMaxDist);
		BloodDecalMaxDist = F("Blood", "DecalMaxDist", BloodDecalMaxDist);
		BloodOnScreenOnly = B("Blood", "OnScreenOnly", BloodOnScreenOnly);
		BloodScanMs = Clamp(I("Blood", "ScanMs", BloodScanMs), 100, 5000);
		BloodSoakTickMs = Clamp(I("Blood", "SoakTickMs", BloodSoakTickMs), 500, 60000);
		BloodPoolTickMs = Clamp(I("Blood", "PoolTickMs", BloodPoolTickMs), 500, 60000);
		BloodTrailTickMs = Clamp(I("Blood", "TrailTickMs", BloodTrailTickMs), 50, 2000);
		BloodSpurtFx = S("Blood", "SpurtFx", BloodSpurtFx);
		BloodDripFx = S("Blood", "DripFx", BloodDripFx);
		BloodSpurtScale = F("Blood", "SpurtScale", BloodSpurtScale);
		BloodDripScale = F("Blood", "DripScale", BloodDripScale);
		BloodSpurtLoopMs = Clamp(I("Blood", "SpurtLoopMs", BloodSpurtLoopMs), 50, 1000);
		BloodSpurtAxis = S("Blood", "SpurtAxis", BloodSpurtAxis);
		BloodHeartRestBpm = Clamp(I("Blood", "HeartRestBpm", BloodHeartRestBpm), 30, 200);
		BloodHeartMaxBpm = Clamp(I("Blood", "HeartMaxBpm", BloodHeartMaxBpm), 30, 220);
		BloodTrailMinBleed = F("Blood", "TrailMinBleed", BloodTrailMinBleed);
		BloodTrailStepM = Math.Max(0.2f, F("Blood", "TrailStepM", BloodTrailStepM));
		BloodTrailMode = S("Blood", "TrailMode", BloodTrailMode);
		BloodPoolMinBleed = F("Blood", "PoolMinBleed", BloodPoolMinBleed);
		BloodPoolMaxSize = F("Blood", "PoolMaxSize", BloodPoolMaxSize);
		BloodPoolAfterDeathSec = F("Blood", "PoolAfterDeathSec", BloodPoolAfterDeathSec);
		BloodPoolMode = S("Blood", "PoolMode", BloodPoolMode);
		BloodDripAfterDeathSec = F("Blood", "DripAfterDeathSec", BloodDripAfterDeathSec);
		BloodSoakName = S("Blood", "SoakBloodName", BloodSoakName);
		BloodSoakMaxLayers = Clamp(I("Blood", "SoakMaxLayers", BloodSoakMaxLayers), 0, 20);
		BloodSoakLayerPct = Math.Max(0.05f, F("Blood", "SoakLayerPct", BloodSoakLayerPct));
		BloodSoakBaseScale = F("Blood", "SoakBaseScale", BloodSoakBaseScale);
		BloodSoakStepScale = F("Blood", "SoakStepScale", BloodSoakStepScale);
		BloodSoakRunDown = F("Blood", "SoakRunDown", BloodSoakRunDown);
		BloodSoakPackAtPct = F("Blood", "SoakPackAtPct", BloodSoakPackAtPct);
		BloodSoakPackDamage = F("Blood", "SoakPackDamage", BloodSoakPackDamage);
		BloodSoakPackMult = F("Blood", "SoakPackMult", BloodSoakPackMult);
		BloodPackLeftArm = S("Blood", "PackLeftArm", BloodPackLeftArm);
		BloodPackRightArm = S("Blood", "PackRightArm", BloodPackRightArm);
		BloodPackRightLeg = S("Blood", "PackRightLeg", BloodPackRightLeg);
		BloodPackLeftLeg = S("Blood", "PackLeftLeg", BloodPackLeftLeg);
		BloodPackNeck = S("Blood", "PackNeck", BloodPackNeck);
		BloodPackChest = S("Blood", "PackChest", BloodPackChest);
		BloodPackBack = S("Blood", "PackBack", BloodPackBack);
		BloodPackHead = S("Blood", "PackHead", BloodPackHead);
		BloodLogFx = B("Blood", "LogFx", BloodLogFx);
		PropsEnabled = B("Props", "Enabled", PropsEnabled);
		PropMaxActive = Clamp(I("Props", "MaxActive", PropMaxActive), 0, 200);
		PropDeleteAfterDeathSec = F("Props", "DeleteAfterDeathSec", PropDeleteAfterDeathSec);
		PropClearBlood = B("Props", "ClearBloodOnDress", PropClearBlood);
		PropTourniquetAboveM = F("Props", "TourniquetAboveM", PropTourniquetAboveM);
		PropBandage = S("Props", "Bandage", PropBandage);
		PropTourniquet = S("Props", "Tourniquet", PropTourniquet);
		PropChestSeal = S("Props", "ChestSeal", PropChestSeal);
		PropSplint = S("Props", "Splint", PropSplint);
		PropLimbRot = S("Props", "LimbRot", PropLimbRot);
		PropTorsoRot = S("Props", "TorsoRot", PropTorsoRot);
		HoleMode = S("Decals", "HoleMode", HoleMode);
		EntryHoleScale = F("Decals", "EntryHoleScale", EntryHoleScale);
		ExitHoleScale = F("Decals", "ExitHoleScale", ExitHoleScale);
		PelletHoleScale = F("Decals", "PelletHoleScale", PelletHoleScale);
		EntryHoleName = S("Decals", "EntryHoleName", EntryHoleName);
		ExitHoleName = S("Decals", "ExitHoleName", ExitHoleName);
		PelletHoleName = S("Decals", "PelletHoleName", PelletHoleName);
		HoleRepaintDelayMs = Clamp(I("Decals", "RepaintDelayMs", HoleRepaintDelayMs), 0, 2000);
		HoleTestKey = K("Decals", "TestKey", HoleTestKey);
		ShortHold = B("Care", "ShortHold", ShortHold);
		PromptMaxChars = Clamp(I("Care", "PromptMaxChars", PromptMaxChars), 20, 90);
		CareAnims = B("Care", "Anims", CareAnims);
		TendDict = S("Care", "TendDict", TendDict);
		TendAnim = S("Care", "TendAnim", TendAnim);
		TendPatientAnim = B("Care", "TendPatientAnim", TendPatientAnim);
		TendPatientClip = S("Care", "TendPatientClip", TendPatientClip);
		TourniquetDict = S("Care", "TourniquetDict", TourniquetDict);
		TourniquetAnim = S("Care", "TourniquetAnim", TourniquetAnim);
		TourniquetEndAnim = S("Care", "TourniquetEndAnim", TourniquetEndAnim);
		TourniquetEndMs = Clamp(I("Care", "TourniquetEndMs", TourniquetEndMs), 0, 5000);
		TourniquetSelfAnim = B("Care", "TourniquetSelfAnim", TourniquetSelfAnim);
		StimulantEnabled = B("Care", "StimulantEnabled", StimulantEnabled);
		StimulantDict = S("Care", "StimulantDict", StimulantDict);
		StimulantAnim = S("Care", "StimulantAnim", StimulantAnim);
		StimulantAnimUnarmed = S("Care", "StimulantAnimUnarmed", StimulantAnimUnarmed);
		StimulantMs = Clamp(I("Care", "StimulantMs", StimulantMs), 500, 8000);
		StimulantSeconds = Clamp(I("Care", "StimulantSeconds", StimulantSeconds), 5, 1800);
		StimulantShockMask = F("Care", "StimulantShockMask", StimulantShockMask);
		StimulantBleedMult = F("Care", "StimulantBleedMult", StimulantBleedMult);
		StimulantCrashSeconds = Clamp(I("Care", "StimulantCrashSeconds", StimulantCrashSeconds), 0, 1800);
		StimulantStamina = F("Care", "StimulantStamina", StimulantStamina);
		StimulantKey = K("Care", "StimulantKey", StimulantKey);
		ReviveEnabled = B("Care", "ReviveEnabled", ReviveEnabled);
		ReviveDict = S("Care", "ReviveDict", ReviveDict);
		ReviveMs = Clamp(I("Care", "ReviveMs", ReviveMs), 1000, 15000);
		ReviveUsesStimulant = B("Care", "ReviveUsesStimulant", ReviveUsesStimulant);
		ReviveMaskLoss = F("Care", "ReviveMaskLoss", ReviveMaskLoss);
		ReviveSeconds = Clamp(I("Care", "ReviveSeconds", ReviveSeconds), 10, 3600);
		ReviveMaxLoss = F("Care", "ReviveMaxLoss", ReviveMaxLoss);
		ReviveMaxExternalBleed = F("Care", "ReviveMaxExternalBleed", ReviveMaxExternalBleed);
		PartialTimerRelief = Clamp01(F("Care", "PartialTimerRelief", PartialTimerRelief));
		PosseFirst = B("Care", "PosseFirst", PosseFirst);
		Stimulants = Clamp(I("Supplies", "Stimulants", Stimulants), 0, 99);
		TopUpOnce = B("Care", "TopUpOnce", TopUpOnce);
		TopUpBandages = Clamp(I("Care", "TopUpBandages", TopUpBandages), 0, 99);
		TopUpTourniquets = Clamp(I("Care", "TopUpTourniquets", TopUpTourniquets), 0, 99);
		TopUpChestSeals = Clamp(I("Care", "TopUpChestSeals", TopUpChestSeals), 0, 99);
		TopUpStimulants = Clamp(I("Care", "TopUpStimulants", TopUpStimulants), 0, 99);
	}

	private static int Clamp(int v, int lo, int hi)
	{
		if (v >= lo)
		{
			if (v <= hi)
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	private static float Clamp(float v, float lo, float hi)
	{
		if (v < lo)
		{
			return lo;
		}
		if (v > hi)
		{
			return hi;
		}
		return v;
	}

	private static float Clamp01(float v)
	{
		if (!(v < 0f))
		{
			if (!(v > 1f))
			{
				return v;
			}
			return 1f;
		}
		return 0f;
	}

	internal string RS(string s, string k, string d)
	{
		return S(s, k, d);
	}

	internal bool RB(string s, string k, bool d)
	{
		return B(s, k, d);
	}

	internal int RI(string s, string k, int d)
	{
		return I(s, k, d);
	}

	internal float RF(string s, string k, float d)
	{
		return F(s, k, d);
	}

	internal List<KeyValuePair<string, string>> Section(string sec)
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		string text = sec + ".";
		foreach (KeyValuePair<string, string> item in _v)
		{
			if (item.Key.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(new KeyValuePair<string, string>(item.Key.Substring(text.Length), item.Value));
			}
		}
		return list;
	}

	private string S(string s, string k, string d)
	{
		if (!_v.TryGetValue(s + "." + k, out var value))
		{
			return d;
		}
		return value;
	}

	private bool B(string s, string k, bool d)
	{
		if (!_v.TryGetValue(s + "." + k, out var value))
		{
			return d;
		}
		switch (value.ToLowerInvariant())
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

	private int I(string s, string k, int d)
	{
		if (!_v.TryGetValue(s + "." + k, out var value) || !int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		return result;
	}

	private float F(string s, string k, float d)
	{
		if (!_v.TryGetValue(s + "." + k, out var value) || !float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		return result;
	}

	private KeyCombo K(string s, string k, KeyCombo d)
	{
		if (!_v.TryGetValue(s + "." + k, out var value))
		{
			return d;
		}
		if (string.IsNullOrWhiteSpace(value) || value.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			return default(KeyCombo);
		}
		if (KeyCombo.TryParse(value, out var c))
		{
			return c;
		}
		Log.Error("Bad key name for " + s + "." + k + ": " + value);
		return d;
	}

	public static string ReservedOwner(KeyCombo k)
	{
		if (k.Key == Keys.None)
		{
			return null;
		}
		if (k.Ctrl && k.Shift && !k.Alt)
		{
			if (k.Key == Keys.K)
			{
				return "TLIML (Ctrl+Shift+K)";
			}
			if (k.Key == Keys.H)
			{
				return "the Hostage mod (Ctrl+Shift+H)";
			}
			return null;
		}
		if (k.Ctrl || k.Shift || k.Alt)
		{
			return null;
		}
		switch (k.Key)
		{
		case Keys.Insert:
			return "ScriptHookRDR2 .NET";
		case Keys.Q:
			return "Drag NPCs Forcibly";
		case Keys.F1:
		case Keys.F2:
		case Keys.F3:
		case Keys.F4:
		case Keys.F6:
		case Keys.F7:
		case Keys.F8:
		case Keys.F12:
			return "an F-key (Mike wants none; TLIML/Hostage/.NET hook use several)";
		case Keys.F10:
			return "PDOR";
		case Keys.F11:
			return "the Nemesis mod";
		case Keys.End:
		case Keys.Y:
			return "RedCallouts";
		default:
			return null;
		case Keys.X:
		case Keys.F5:
		case Keys.F9:
			return "the Rampage trainer";
		case Keys.Tab:
		case Keys.Escape:
		case Keys.Space:
		case Keys.A:
		case Keys.B:
		case Keys.C:
		case Keys.D:
		case Keys.E:
		case Keys.F:
		case Keys.G:
		case Keys.H:
		case Keys.I:
		case Keys.J:
		case Keys.L:
		case Keys.M:
		case Keys.N:
		case Keys.P:
		case Keys.R:
		case Keys.S:
		case Keys.U:
		case Keys.V:
		case Keys.W:
		case Keys.Z:
			return "the base game";
		}
	}

	internal void Load09980()
	{
		Arrows09980.HeadRealism = B("Arrows", "HeadRealism", Arrows09980.HeadRealism);
		Arrows09980.LodgedDown = B("Arrows", "LodgedDown", Arrows09980.LodgedDown);
		Arrows09980.LodgeMaxMissM = Math.Max(0.02f, Math.Min(0.3f, F("Arrows", "LodgeMaxMissM", Arrows09980.LodgeMaxMissM)));
		Arrows09980.HeadBleed = Arrows09980.Bleed(F("Arrows", "HeadBleed", Arrows09980.HeadBleed));
		Blast09980.Scaled = B("Blast", "Scaled", Blast09980.Scaled);
		Blast09980.FarEdgeMult = Math.Max(0.1f, Math.Min(1f, F("Blast", "FarEdgeMult", Blast09980.FarEdgeMult)));
		Blast09980.BurnSeverity = Math.Max(0.1f, Math.Min(2f, F("Blast", "BurnSeverity", Blast09980.BurnSeverity)));
		Potions09980.BloodRestore = B("Potions", "BloodRestore", Potions09980.BloodRestore);
		Potions09980.RegularBlood = Math.Max(0f, Math.Min(30f, F("Potions", "RegularBlood", Potions09980.RegularBlood)));
		Potions09980.RegularBloodSec = Math.Max(1f, Math.Min(3600f, F("Potions", "RegularBloodSeconds", Potions09980.RegularBloodSec)));
	}

	internal void Load09981()
	{
		PlayerMelee09981.RestoreOnDrop = B("PlayerMelee", "RestoreOnDrop", PlayerMelee09981.RestoreOnDrop);
		PlayerMelee09981.MaxHitFraction = Math.Max(0f, Math.Min(1f, F("PlayerMelee", "MaxHitFraction", PlayerMelee09981.MaxHitFraction)));
		NameSync09981.Enabled = B("Names", "UseSharedTable", NameSync09981.Enabled);
	}

	internal void LoadArrowHead()
	{
		ArrowHeadRule = B("Arrow", "HeadRule", ArrowHeadRule);
		ArrowSkullPenEnergy = F("Arrow", "SkullPenEnergy", ArrowSkullPenEnergy);
		ArrowHeadRule0968.Enabled = ArrowHeadRule;
		ArrowHeadRule0968.SkullPen = ArrowHeadRule0968.ClampPen(ArrowSkullPenEnergy);
	}

	internal void LoadAuditFix()
	{
		HoldReleaseDead = B("AuditFix", "HoldReleaseDead", HoldReleaseDead);
		DeadVerdictFinal = B("AuditFix", "DeadVerdictFinal", DeadVerdictFinal);
		NoRecordAwake = B("AuditFix", "NoRecordAwake", NoRecordAwake);
		KoCarryFlags = B("AuditFix", "KoCarryFlags", KoCarryFlags);
		HoldFarGraceMs = Clamp(I("AuditFix", "HoldFarGraceMs", HoldFarGraceMs), 0, 600000);
		KoEarlyWake = B("AuditFix", "KoEarlyWake", KoEarlyWake);
		KoKeepDown = B("AuditFix", "KoKeepDown", KoKeepDown);
		KoKeepDownMs = Clamp(I("AuditFix", "KoKeepDownMs", KoKeepDownMs), 500, 20000);
		KoEarlyWakeGraceMs = Clamp(I("AuditFix", "KoEarlyWakeGraceMs", KoEarlyWakeGraceMs), 0, 20000);
		PinWipeNeedsDown = B("AuditFix", "PinWipeNeedsDown", PinWipeNeedsDown);
		KoMaxReissues = Clamp(I("AuditFix", "KoMaxReissues", KoMaxReissues), -1, 50);
		HubClaimOnlyOutCold = B("AuditFix", "HubClaimOnlyOutCold", HubClaimOnlyOutCold);
		DoctorChestFirst = B("AuditFix", "DoctorChestFirst", DoctorChestFirst);
		KeepLockOnHurt = B("AuditFix", "KeepLockOnHurt", KeepLockOnHurt);
		MuteTalkOnOut = B("AuditFix", "MuteTalkOnOut", MuteTalkOnOut);
		LockPlacement = B("AuditFix", "LockPlacement", LockPlacement);
	}

	internal void LoadBlast()
	{
		BlastRule0969.Enabled = B("Blast", "Enabled", BlastRule0969.Enabled);
		BlastRule0969.Throw = B("Blast", "Throw", BlastRule0969.Throw);
		BlastRule0969.Molotov = B("Blast", "Molotov", BlastRule0969.Molotov);
		BlastRule0969.CloseM = Math.Max(0.5f, Math.Min(30f, F("Blast", "CloseM", BlastRule0969.CloseM)));
		BlastRule0969.MidM = Math.Max(BlastRule0969.CloseM, Math.Min(40f, F("Blast", "MidM", BlastRule0969.MidM)));
		BlastRule0969.CloseShrapMin = I("Blast", "CloseShrapMin", BlastRule0969.CloseShrapMin);
		BlastRule0969.CloseShrapMax = I("Blast", "CloseShrapMax", BlastRule0969.CloseShrapMax);
		BlastRule0969.MidShrapMin = I("Blast", "MidShrapMin", BlastRule0969.MidShrapMin);
		BlastRule0969.MidShrapMax = I("Blast", "MidShrapMax", BlastRule0969.MidShrapMax);
		BlastRule0969.CloseBleed = F("Blast", "CloseBleed", BlastRule0969.CloseBleed);
		BlastRule0969.MidBleed = F("Blast", "MidBleed", BlastRule0969.MidBleed);
		BlastRule0969.CloseFracturePct = I("Blast", "CloseFracturePct", BlastRule0969.CloseFracturePct);
		BlastRule0969.CloseDownSec = Math.Max(3, Math.Min(120, I("Blast", "CloseDownSec", BlastRule0969.CloseDownSec)));
		BlastRule0969.FallbackCloseDmg = F("Blast", "FallbackCloseDmg", BlastRule0969.FallbackCloseDmg);
		BlastRule0969.FallbackMidDmg = F("Blast", "FallbackMidDmg", BlastRule0969.FallbackMidDmg);
	}

	internal void LoadBleedVisual()
	{
		BleedVisualAllLocations = B("Blood", "BleedVisualAllLocations", BleedVisualAllLocations);
		BleedVisualMinLayers = BleedVisualRules0957.ClampMinLayers(I("Blood", "BleedVisualMinLayers", BleedVisualMinLayers));
		BleedVisualRules0957.Enabled = BleedVisualAllLocations;
	}

	internal void LoadBloodRegen()
	{
		BloodRegenSkipCatchUp = B("BloodRegen", "SkipCatchUp", BloodRegenSkipCatchUp);
		BloodRegenSkipDetectGameMin = Math.Max(1f, F("BloodRegen", "SkipDetectGameMin", BloodRegenSkipDetectGameMin));
		BloodRegenSkipMaxGameHours = Math.Max(1f, F("BloodRegen", "SkipMaxGameHours", BloodRegenSkipMaxGameHours));
		BloodRegenSkipMaxPct = Math.Max(1f, Math.Min(100f, F("BloodRegen", "SkipMaxPct", BloodRegenSkipMaxPct)));
		BloodRegenSkipApplyToNpcs = B("BloodRegen", "SkipApplyToNpcs", BloodRegenSkipApplyToNpcs);
		BloodRegenOpenWoundMult = Math.Max(0f, F("BloodRegen", "OpenWoundMult", BloodRegenOpenWoundMult));
		BloodRegenBleedingMult = Math.Max(0f, F("BloodRegen", "BleedingMult", BloodRegenBleedingMult));
		BloodRegenOrganMult = Math.Max(0f, F("BloodRegen", "OrganMult", BloodRegenOrganMult));
		BloodRegenRestMult = Math.Max(0f, F("BloodRegen", "RestMult", BloodRegenRestMult));
		BloodRegenRestMinGameMin = Math.Max(1f, F("BloodRegen", "RestMinGameMin", BloodRegenRestMinGameMin));
		BloodRegenLogMs = Clamp(I("BloodRegen", "LogMs", BloodRegenLogMs), 1000, 120000);
		SkipNoPlayerDeath = B("BloodRegen", "SkipNoPlayerDeath", SkipNoPlayerDeath);
	}

	internal void LoadCardClose()
	{
		CardClose = B("HMenu", "CardClose", CardClose);
		CardCloseDistance = Math.Max(0f, Math.Min(40f, F("HMenu", "CardCloseDistance", CardCloseDistance)));
		CardAutoCloseSeconds = Math.Max(0, Math.Min(120, I("HMenu", "CardAutoCloseSeconds", CardAutoCloseSeconds)));
	}

	internal void LoadDeadGunDrop()
	{
		DeadGunDrop = B("Loot", "DeadGunDrop", DeadGunDrop);
		DeadGunDropRule0959.Enabled = DeadGunDrop;
	}

	internal void LoadDeadNeverKo()
	{
		DeadNeverKo = B("Card", "DeadNeverKo", DeadNeverKo);
		DeadNeverKoRule0963.Enabled = DeadNeverKo;
	}

	internal void LoadDelayedLethal()
	{
		DelayedLethalIsNotInstant = B("Guard", "DelayedLethalIsNotInstant", DelayedLethalIsNotInstant);
		DelayedLethalUndoTries = DelayedLethalRule0958.ClampTries(I("Guard", "DelayedLethalUndoTries", DelayedLethalUndoTries));
		PinMissionPedsOnHit = B("Guard", "PinMissionPedsOnHit", PinMissionPedsOnHit);
		DelayedLethalRule0958.Enabled = DelayedLethalIsNotInstant;
		DelayedLethalRule0958.Tries = DelayedLethalUndoTries;
		DelayedLethalRule0958.PinMission = PinMissionPedsOnHit;
	}

	internal void LoadDrag()
	{
		DragTuning drag = Drag;
		drag.Enabled = B("Drag", "Enabled", drag.Enabled);
		drag.Npcs = B("Drag", "Npcs", drag.Npcs);
		drag.MinSpeed = Math.Max(0.5f, Math.Min(10f, F("Drag", "MinSpeed", drag.MinSpeed)));
		drag.StartMs = Math.Max(0, Math.Min(5000, I("Drag", "StartMs", drag.StartMs)));
		drag.DosePerScrape = Math.Max(2f, Math.Min(200f, F("Drag", "DosePerScrape", drag.DosePerScrape)));
		drag.ScrapeSeverity = Math.Max(0.05f, Math.Min(2f, F("Drag", "ScrapeSeverity", drag.ScrapeSeverity)));
		drag.MaxScrapeSeverity = Math.Max(drag.ScrapeSeverity, Math.Min(5f, F("Drag", "MaxScrapeSeverity", drag.MaxScrapeSeverity)));
		drag.FastSpeed = Math.Max(2f, Math.Min(20f, F("Drag", "FastSpeed", drag.FastSpeed)));
		drag.KnockChance = Math.Max(0f, Math.Min(1f, F("Drag", "KnockChance", drag.KnockChance)));
		drag.BreakChance = Math.Max(0f, Math.Min(1f, F("Drag", "BreakChance", drag.BreakChance)));
		drag.NpcRadiusM = Math.Max(5f, Math.Min(120f, F("Drag", "NpcRadiusM", drag.NpcRadiusM)));
		drag.MaxNpcs = Math.Max(0, Math.Min(32, I("Drag", "MaxNpcs", drag.MaxNpcs)));
	}

	internal void LoadDressing09974()
	{
		DressingRule09974.ShowDressings = B("Props", "ShowDressings", DressingRule09974.ShowDressings);
		DressingRule09974.Sanity = B("Props", "DressingSanity", DressingRule09974.Sanity);
		DressingRule09974.MaxBoneM = F("Props", "DressingMaxBoneM", DressingRule09974.MaxBoneM);
		if (DressingRule09974.MaxBoneM < 0.2f)
		{
			DressingRule09974.MaxBoneM = 0.2f;
		}
		if (DressingRule09974.MaxBoneM > 3f)
		{
			DressingRule09974.MaxBoneM = 3f;
		}
	}

	internal void LoadExitHole()
	{
		VanillaExitHoles = B("Decals", "VanillaExitHoles", VanillaExitHoles);
	}

	internal void LoadFalls()
	{
		FallTuning falls = Falls;
		falls.Enabled = B("Falls", "Enabled", falls.Enabled);
		falls.Npcs = B("Falls", "Npcs", falls.Npcs);
		falls.MinSpeed = Math.Max(2f, Math.Min(20f, F("Falls", "MinSpeed", falls.MinSpeed)));
		falls.RefSpeed = Math.Max(falls.MinSpeed + 1f, Math.Min(40f, F("Falls", "RefSpeed", falls.RefSpeed)));
		falls.HorizWeight = Math.Max(0f, Math.Min(1f, F("Falls", "HorizWeight", falls.HorizWeight)));
		falls.FractureBase = Math.Max(0f, Math.Min(1f, F("Falls", "FractureBase", falls.FractureBase)));
		falls.FractureK = Math.Max(0f, Math.Min(3f, F("Falls", "FractureK", falls.FractureK)));
		falls.FractureMax = Math.Max(0f, Math.Min(1f, F("Falls", "FractureMax", falls.FractureMax)));
		falls.ConcussBase = Math.Max(0f, Math.Min(1f, F("Falls", "ConcussBase", falls.ConcussBase)));
		falls.ConcussK = Math.Max(0f, Math.Min(3f, F("Falls", "ConcussK", falls.ConcussK)));
		falls.SpineMinIndex = Math.Max(0.2f, Math.Min(3f, F("Falls", "SpineMinIndex", falls.SpineMinIndex)));
		falls.SpineK = Math.Max(0f, Math.Min(1f, F("Falls", "SpineK", falls.SpineK)));
		falls.SpineMax = Math.Max(0f, Math.Min(1f, F("Falls", "SpineMax", falls.SpineMax)));
		falls.NpcRadiusM = Math.Max(5f, Math.Min(100f, F("Falls", "NpcRadiusM", falls.NpcRadiusM)));
		falls.MaxNpcs = Math.Max(0, Math.Min(32, I("Falls", "MaxNpcs", falls.MaxNpcs)));
	}

	internal void LoadFatalFirst()
	{
		FatalFirst = B("Card", "FatalFirst", FatalFirst);
		CardOrder0961.Enabled = FatalFirst;
	}

	internal void LoadFieldCare()
	{
		CampCanRepairOrgans = B("FieldCare", "CampCanRepairOrgans", CampCanRepairOrgans);
		CampOrganRepairSec = Clamp(I("FieldCare", "CampOrganRepairSec", CampOrganRepairSec), 10, 3600);
		FieldStabilizeStopsWorsening = B("FieldCare", "StabilizeStopsWorsening", FieldStabilizeStopsWorsening);
		FieldHintNeedsDoctor = B("FieldCare", "HintNeedsDoctor", FieldHintNeedsDoctor);
	}

	internal void LoadFist()
	{
		FistRules fist = Fist;
		fist.Enabled = B("Fist", "Enabled", fist.Enabled);
		fist.LegacyHeadHitsToKO = Math.Max(1, Math.Min(30, I("Fist", "LegacyHeadHitsToKO", fist.LegacyHeadHitsToKO)));
		fist.WeightForce = Math.Max(0f, Math.Min(1f, F("Fist", "WeightForce", fist.WeightForce)));
		fist.WeightAccuracy = Math.Max(0f, Math.Min(1f, F("Fist", "WeightAccuracy", fist.WeightAccuracy)));
		fist.QMax = Math.Max(0.5f, Math.Min(3f, F("Fist", "QMax", fist.QMax)));
		fist.ZoneMultChin = Math.Max(0f, Math.Min(4f, F("Fist", "ZoneMultChin", fist.ZoneMultChin)));
		fist.ZoneMultHead = Math.Max(0f, Math.Min(4f, F("Fist", "ZoneMultHead", fist.ZoneMultHead)));
		fist.ZoneMultBody = Math.Max(0f, Math.Min(4f, F("Fist", "ZoneMultBody", fist.ZoneMultBody)));
		fist.ZoneMultLimb = Math.Max(0f, Math.Min(4f, F("Fist", "ZoneMultLimb", fist.ZoneMultLimb)));
		fist.GlancingAccuracy = Math.Max(0.05f, Math.Min(1f, F("Fist", "GlancingAccuracy", fist.GlancingAccuracy)));
		fist.DazePerQ = Math.Max(1f, Math.Min(200f, F("Fist", "DazePerQ", fist.DazePerQ)));
		fist.BodyDazeFactor = Math.Max(0f, Math.Min(2f, F("Fist", "BodyDazeFactor", fist.BodyDazeFactor)));
		fist.BodyMaxDazePerHit = Math.Max(0.1f, Math.Min(50f, F("Fist", "BodyMaxDazePerHit", fist.BodyMaxDazePerHit)));
		fist.LimbDazeFactor = Math.Max(0f, Math.Min(2f, F("Fist", "LimbDazeFactor", fist.LimbDazeFactor)));
		fist.StageLight = F("Fist", "StageLight", fist.StageLight);
		fist.StageDizzy = F("Fist", "StageDizzy", fist.StageDizzy);
		fist.StageHeavy = F("Fist", "StageHeavy", fist.StageHeavy);
		fist.StageKO = F("Fist", "StageKO", fist.StageKO);
		if (fist.FixStageOrder())
		{
			Log.Info("[FIST] ini: stage thresholds out of order (need Light < Dizzy < Heavy < KO) - defaults 25/50/75/100 used");
		}
		fist.ToughnessJitter = Math.Max(0f, Math.Min(0.5f, F("Fist", "ToughnessJitter", fist.ToughnessJitter)));
		fist.DizzyMissChance = Math.Max(0f, Math.Min(1f, F("Fist", "DizzyMissChance", fist.DizzyMissChance)));
		fist.DazeRecoverDelaySec = Math.Max(0f, Math.Min(120f, F("Fist", "DazeRecoverDelaySec", fist.DazeRecoverDelaySec)));
		fist.DazeDecayPerSec = Math.Max(0f, Math.Min(100f, F("Fist", "DazeDecayPerSec", fist.DazeDecayPerSec)));
		fist.ChinMinQ = Math.Max(0f, Math.Min(3f, F("Fist", "ChinMinQ", fist.ChinMinQ)));
		fist.ChinBaseChance = Math.Max(0f, Math.Min(1f, F("Fist", "ChinBaseChance", fist.ChinBaseChance)));
		fist.ChinPerQ = Math.Max(0f, Math.Min(5f, F("Fist", "ChinPerQ", fist.ChinPerQ)));
		fist.ChinMaxChance = Math.Max(0f, Math.Min(1f, F("Fist", "ChinMaxChance", fist.ChinMaxChance)));
		fist.KoWakeDaze = Math.Max(0f, Math.Min(fist.StageKO - 1f, F("Fist", "KoWakeDaze", fist.KoWakeDaze)));
		fist.KoSeconds = Math.Max(0, Math.Min(600, I("Fist", "KoSeconds", fist.KoSeconds)));
		fist.AppliesToPlayer = B("Fist", "AppliesToPlayer", fist.AppliesToPlayer);
		fist.StaggerFx = B("Fist", "StaggerFx", fist.StaggerFx);
		fist.ChinKoEnabled = B("Fist", "ChinKoEnabled", fist.ChinKoEnabled);
		fist.ChinDazeAsHead = B("Fist", "ChinDazeAsHead", fist.ChinDazeAsHead);
		fist.UpperEnabled = B("Fist", "UpperEnabled", fist.UpperEnabled);
		fist.UpperKoEnabled = B("Fist", "UpperKoEnabled", fist.UpperKoEnabled);
		fist.UpperWindowMs = Math.Max(100, Math.Min(1000, I("Fist", "UpperWindowMs", fist.UpperWindowMs)));
		fist.UpperMinRiseM = Math.Max(0.02f, Math.Min(1.5f, F("Fist", "UpperMinRiseM", fist.UpperMinRiseM)));
		fist.UpperMinUpShare = Math.Max(0f, Math.Min(1f, F("Fist", "UpperMinUpShare", fist.UpperMinUpShare)));
		fist.UpperFrontCos = Math.Max(-1f, Math.Min(1f, F("Fist", "UpperFrontCos", fist.UpperFrontCos)));
		fist.UpperMaxDistM = Math.Max(0.05f, Math.Min(2f, F("Fist", "UpperMaxDistM", fist.UpperMaxDistM)));
		fist.UpperDzMin = F("Fist", "UpperDzMin", fist.UpperDzMin);
		fist.UpperDzMax = Math.Max(fist.UpperDzMin, F("Fist", "UpperDzMax", fist.UpperDzMax));
		fist.UpperZoneMult = Math.Max(0f, Math.Min(4f, F("Fist", "UpperZoneMult", fist.UpperZoneMult)));
		fist.UpperDazeMult = Math.Max(0f, Math.Min(4f, F("Fist", "UpperDazeMult", fist.UpperDazeMult)));
		fist.UpperBaseChance = Math.Max(0f, Math.Min(1f, F("Fist", "UpperBaseChance", fist.UpperBaseChance)));
		fist.UpperPerF = Math.Max(0f, Math.Min(2f, F("Fist", "UpperPerF", fist.UpperPerF)));
		fist.UpperMaxChance = Math.Max(0f, Math.Min(1f, F("Fist", "UpperMaxChance", fist.UpperMaxChance)));
		fist.DebugLines = B("Fist", "DebugLines", fist.DebugLines);
		fist.Placement = B("Fist", "Placement", fist.Placement);
		fist.AdrenalineBodyFactor = Math.Max(0f, Math.Min(1f, F("Fist", "AdrenalineBodyFactor", fist.AdrenalineBodyFactor)));
		fist.LiverFoldMs = Math.Max(500, Math.Min(10000, I("Fist", "LiverFoldMs", fist.LiverFoldMs)));
		fist.StaggerMs = Math.Max(200, Math.Min(5000, I("Fist", "StaggerMs", fist.StaggerMs)));
		fist.DizzyMs = Math.Max(300, Math.Min(6000, I("Fist", "DizzyMs", fist.DizzyMs)));
		fist.HeavyMs = Math.Max(300, Math.Min(8000, I("Fist", "HeavyMs", fist.HeavyMs)));
		fist.StaggerGapMs = Math.Max(0, I("Fist", "StaggerGapMs", fist.StaggerGapMs));
		fist.DizzyGapMs = Math.Max(0, I("Fist", "DizzyGapMs", fist.DizzyGapMs));
		fist.HeavyGapMs = Math.Max(0, I("Fist", "HeavyGapMs", fist.HeavyGapMs));
		fist.RefDamage = Math.Max(1f, F("Fist", "RefDamage", fist.RefDamage));
		fist.CleanRadiusM = Math.Max(0.01f, F("Fist", "CleanRadiusM", fist.CleanRadiusM));
		fist.GlanceRadiusM = Math.Max(fist.CleanRadiusM + 0.01f, F("Fist", "GlanceRadiusM", fist.GlanceRadiusM));
		fist.ChinZMin = F("Fist", "ChinZMin", fist.ChinZMin);
		fist.ChinZMax = Math.Max(fist.ChinZMin, F("Fist", "ChinZMax", fist.ChinZMax));
		fist.ChinMaxDistM = Math.Max(0.05f, F("Fist", "ChinMaxDistM", fist.ChinMaxDistM));
		fist.ChinFrontCos = Math.Max(-1f, Math.Min(1f, F("Fist", "ChinFrontCos", fist.ChinFrontCos)));
		if (fist.Enabled)
		{
			BluntKillHeadBlows = Math.Max(BluntKillHeadBlows, 16);
		}
	}

	internal void LoadFleshStack()
	{
		FleshMergeSamePart = B("FleshStack", "MergeSamePart", FleshMergeSamePart);
		FleshRestabAdd = Math.Max(0f, F("FleshStack", "RestabAdd", FleshRestabAdd));
		FleshRestabDim = Math.Max(0f, Math.Min(1f, F("FleshStack", "RestabDim", FleshRestabDim)));
		FleshRestabMaxMult = Math.Max(1f, F("FleshStack", "RestabMaxMult", FleshRestabMaxMult));
		FleshDropInvalidAttacker = B("FleshStack", "DropInvalidAttacker", FleshDropInvalidAttacker);
		FleshMeleeReachM = Math.Max(0.5f, F("FleshStack", "MeleeReachM", FleshMeleeReachM));
		FleshTinyDebounceMs = Clamp(I("FleshStack", "TinyDebounceMs", FleshTinyDebounceMs), 0, 15000);
		FleshTinyMaxDmg = Math.Max(0f, F("FleshStack", "TinyMaxDmg", FleshTinyMaxDmg));
		FleshForceRefDmg = Math.Max(1f, F("FleshStack", "ForceRefDmg", FleshForceRefDmg));
		FleshForceMinMult = Math.Max(0f, F("FleshStack", "ForceMinMult", FleshForceMinMult));
		FleshForceMaxMult = Math.Max(0f, F("FleshStack", "ForceMaxMult", FleshForceMaxMult));
		FleshDepthRef = Math.Max(0.01f, F("FleshStack", "DepthRef", FleshDepthRef));
		FleshDepthMinMult = Math.Max(0f, F("FleshStack", "DepthMinMult", FleshDepthMinMult));
		FleshDepthMaxMult = Math.Max(0f, F("FleshStack", "DepthMaxMult", FleshDepthMaxMult));
		FleshDepthZeroMult = Math.Max(0f, F("FleshStack", "DepthZeroMult", FleshDepthZeroMult));
		FleshPartTorso = Math.Max(0f, F("FleshStack", "PartTorso", FleshPartTorso));
		FleshPartLimb = Math.Max(0f, F("FleshStack", "PartLimb", FleshPartLimb));
		FleshPartNeck = Math.Max(0f, F("FleshStack", "PartNeck", FleshPartNeck));
		FleshPartHead = Math.Max(0f, F("FleshStack", "PartHead", FleshPartHead));
		FleshPartDefault = Math.Max(0f, F("FleshStack", "PartDefault", FleshPartDefault));
		FleshWeaponKnife = Math.Max(0f, F("FleshStack", "WeaponKnife", FleshWeaponKnife));
		FleshWeaponArrow = Math.Max(0f, F("FleshStack", "WeaponArrow", FleshWeaponArrow));
		FleshWeaponMelee = Math.Max(0f, F("FleshStack", "WeaponMelee", FleshWeaponMelee));
		FleshWeaponDefault = Math.Max(0f, F("FleshStack", "WeaponDefault", FleshWeaponDefault));
	}

	internal void LoadGrabCut()
	{
		GrabCutRule09971.Enabled = B("Melee", "UnarmedNoCuts", GrabCutRule09971.Enabled);
		GrabCutRule09971.GroundMs = Clamp(I("Melee", "GrabGroundMs", GrabCutRule09971.GroundMs), 100, 5000);
		GrabCutRule09971.LinkMs = Clamp(I("Melee", "GrabLinkMs", GrabCutRule09971.LinkMs), 300, 10000);
		GrabCutRule09971.TailMs = Clamp(I("Melee", "GrabTailMs", GrabCutRule09971.TailMs), 300, 10000);
	}

	internal void LoadGunBlow()
	{
		GunBlowNeedsMelee09973.Enabled = B("Hits", "GunBlowNeedsMelee", GunBlowNeedsMelee09973.Enabled);
	}

	internal void LoadGunClear()
	{
		GunClear = B("Pickup", "GunClear", GunClear);
		GunClearOnGunM = Math.Max(0.3f, Math.Min(2.5f, F("Pickup", "GunClearOnGunM", GunClearOnGunM)));
		GunClearToM = Math.Max(0.8f, Math.Min(3f, F("Pickup", "GunClearToM", GunClearToM)));
		GunClearNearYouM = Math.Max(1f, Math.Min(10f, F("Pickup", "GunClearNearYouM", GunClearNearYouM)));
	}

	internal void LoadHeadBrain()
	{
		HeadBrainOnlyInstantKill = B("Head", "BrainOnlyInstantKill", HeadBrainOnlyInstantKill);
		HeadBrainRadius = F("Head", "BrainRadius", HeadBrainRadius);
		HeadBrainRule0956.Enabled = HeadBrainOnlyInstantKill;
		HeadBrainRule0956.Radius = HeadBrainRadius;
	}

	internal void LoadHealCancel09977()
	{
		HealCancelRule09977.SelfKey = B("HealCancel", "SelfKey", HealCancelRule09977.SelfKey);
		HealCancelRule09977.HTreatKey = B("HealCancel", "HTreatKey", HealCancelRule09977.HTreatKey);
		HealCancelRule09977.MoveKey = B("HealCancel", "MoveKey", HealCancelRule09977.MoveKey);
		HealCancelRule09977.Prompt = B("HealCancel", "Prompt", HealCancelRule09977.Prompt);
		ChestHoleRule09977.NoWipe = B("Decals", "ChestHoleGuard", ChestHoleRule09977.NoWipe);
		ChestHoleRule09977.EntryPaint = B("Decals", "ChestEntryPaint", ChestHoleRule09977.EntryPaint);
		ChestHoleRule09977.EntryScale = ChestHoleRule09977.ClampScale(F("Decals", "ChestEntryScale", ChestHoleRule09977.EntryScale));
		string text = S("Decals", "ChestEntryName", ChestHoleRule09977.EntryName);
		if (!string.IsNullOrWhiteSpace(text))
		{
			ChestHoleRule09977.EntryName = text.Trim();
		}
	}

	internal void LoadKnife()
	{
		KnifeFixRules knife = Knife;
		knife.Enabled = B("Knife", "Enabled", knife.Enabled);
		knife.MinBleedPerSec = Math.Max(0f, Math.Min(2f, F("Knife", "MinBleedPerSec", knife.MinBleedPerSec)));
		knife.MaxSeverity = Math.Max(1f, Math.Min(200f, F("Knife", "MaxSeverity", knife.MaxSeverity)));
		knife.DepthWhenUnknown = Math.Max(0.1f, Math.Min(3f, F("Knife", "DepthWhenUnknown", knife.DepthWhenUnknown)));
		knife.BoneHeight = B("Knife", "BoneHeight", knife.BoneHeight);
		knife.Decals = B("Knife", "Decals", knife.Decals);
		knife.DebugLines = B("Knife", "DebugLines", knife.DebugLines);
		KnifeCutRules knifeCut = KnifeCut;
		knifeCut.Enabled = B("Knife", "CutStab", knifeCut.Enabled);
		knifeCut.WindowMs = Math.Max(100, Math.Min(800, I("Knife", "CutStabWindowMs", knifeCut.WindowMs)));
		knifeCut.ThrustRatio = Math.Max(0.1f, Math.Min(0.95f, F("Knife", "ThrustRatio", knifeCut.ThrustRatio)));
		knifeCut.MinTravelM = Math.Max(0.02f, Math.Min(1f, F("Knife", "CutStabMinTravelM", knifeCut.MinTravelM)));
		knifeCut.DefaultMove = S("Knife", "CutStabDefault", knifeCut.DefaultMove);
		knifeCut.SlashSev = Math.Max(0.2f, Math.Min(10f, F("Knife", "SlashSeverity", knifeCut.SlashSev)));
		knifeCut.HelplessMult = Math.Max(1f, Math.Min(3f, F("Knife", "SlashHelplessMult", knifeCut.HelplessMult)));
	}

	internal void LoadKnifeLoot()
	{
		KnifeLoot = B("KnifeLoot", "Enabled", KnifeLoot);
		KnifeLootReleaseMission = B("KnifeLoot", "ReleaseMission", KnifeLootReleaseMission);
		KnifeLootRule0972.Enabled = KnifeLoot;
		KnifeLootRule0972.ReleaseMission = KnifeLootReleaseMission;
	}

	internal void LoadKoStatus()
	{
		KoStatus8NotRunning = B("Body", "KoStatus8NotRunning", KoStatus8NotRunning);
		KoStatusRule0962.Enabled = KoStatus8NotRunning;
	}

	internal void LoadLfdRevive()
	{
		KillMoveReviveFix = B("LeftForDead", "KillMoveReviveFix", KillMoveReviveFix);
		LfdReviveRules0955.Enabled = KillMoveReviveFix;
	}

	internal void LoadLowBlood()
	{
		LowBloodRunSoft = B("LowBlood", "RunCap", LowBloodRunSoft);
		LowBloodVisionSoft = B("LowBlood", "Vision", LowBloodVisionSoft);
		LowBloodRunCapBlood = Math.Max(1f, Math.Min(100f, F("LowBlood", "RunCapBlood", LowBloodRunCapBlood)));
		LowBloodVisionBlood = Math.Max(1f, Math.Min(100f, F("LowBlood", "VisionBlood", LowBloodVisionBlood)));
	}

	internal void LoadNoKnock()
	{
		HitPointBlankDrop = B("Hit", "PointBlankDrop", HitPointBlankDrop);
		HitForceKnock = B("Hit", "ForceKnock", HitForceKnock);
		NoKnockRule0967.PointBlankDrop = HitPointBlankDrop;
		NoKnockRule0967.ForceKnock = HitForceKnock;
	}

	internal void LoadNpcHealer()
	{
		HealerEnabled = B("NpcHealer", "Enabled", HealerEnabled);
		HealerBaseEff = Clamp01(F("NpcHealer", "BaseEff", HealerBaseEff));
		HealerSkillEffMult = Math.Max(0f, F("NpcHealer", "SkillEffMult", HealerSkillEffMult));
		HealerBadPatchMaxPct = Math.Max(0f, Math.Min(100f, F("NpcHealer", "BadPatchMaxPct", HealerBadPatchMaxPct)));
		HealerBadPatchCut = Clamp01(F("NpcHealer", "BadPatchCut", HealerBadPatchCut));
		HealerTimeBase = Math.Max(1f, F("NpcHealer", "TimeBase", HealerTimeBase));
		HealerTimeSkillMult = Clamp01(F("NpcHealer", "TimeSkillMult", HealerTimeSkillMult));
		HealerTimeStopBleedMult = Math.Max(0.1f, F("NpcHealer", "TimeStopBleedMult", HealerTimeStopBleedMult));
		HealerTimeBandageMult = Math.Max(0.1f, F("NpcHealer", "TimeBandageMult", HealerTimeBandageMult));
		HealerTimeSplintMult = Math.Max(0.1f, F("NpcHealer", "TimeSplintMult", HealerTimeSplintMult));
		HealerTimeFieldPatchMult = Math.Max(0.1f, F("NpcHealer", "TimeFieldPatchMult", HealerTimeFieldPatchMult));
		HealerRangeM = Math.Max(0.8f, Math.Min(6f, F("NpcHealer", "RangeM", HealerRangeM)));
		HealerCancelExtraM = Math.Max(0.2f, F("NpcHealer", "CancelExtraM", HealerCancelExtraM));
		HealerFieldPatchStabilize = B("NpcHealer", "FieldPatchStabilize", HealerFieldPatchStabilize);
		HealerStabilizeMinEff = Clamp01(F("NpcHealer", "StabilizeMinEff", HealerStabilizeMinEff));
		HealerDict = S("NpcHealer", "Dict", HealerDict).Trim();
		HealerAnim = S("NpcHealer", "Anim", HealerAnim).Trim();
		HealerMaxJobs = Math.Max(1, Math.Min(12, I("NpcHealer", "MaxJobs", HealerMaxJobs)));
		SevBloodWeight = Math.Max(0f, F("NpcHealer", "SevBloodWeight", SevBloodWeight));
		SevShockWeight = Math.Max(0f, F("NpcHealer", "SevShockWeight", SevShockWeight));
		SevOrganWeight = Math.Max(0f, F("NpcHealer", "SevOrganWeight", SevOrganWeight));
		SevOrganCap = Math.Max(0.5f, F("NpcHealer", "SevOrganCap", SevOrganCap));
	}

	internal void LoadPlayerKo()
	{
		PlayerKoOwnTimer = B("Blunt", "PlayerKoOwnTimer", PlayerKoOwnTimer);
		PlayerKoMinSec = PlayerKoRule0965.ClampSec(I("Blunt", "PlayerKoMinSec", PlayerKoMinSec));
		PlayerKoMaxSec = PlayerKoRule0965.ClampSec(I("Blunt", "PlayerKoMaxSec", PlayerKoMaxSec));
		PlayerKoRule0965.Enabled = PlayerKoOwnTimer;
		PlayerKoRule0965.MinSec = PlayerKoMinSec;
		PlayerKoRule0965.MaxSec = PlayerKoMaxSec;
	}

	internal void LoadPosture()
	{
		PostEnabled = B("Posturing", "Enabled", PostEnabled);
		PostNpcOnly = B("Posturing", "NpcOnly", PostNpcOnly);
		PostMaxConcurrent = Math.Max(0, Math.Min(12, I("Posturing", "MaxConcurrent", PostMaxConcurrent)));
		PostDebugLog = B("Posturing", "DebugLog", PostDebugLog);
		PostDebugKey = K("Posturing", "DebugKey", PostDebugKey);
		PostSetFenceLeft = S("Posturing", "SetFenceLeft", PostSetFenceLeft).Trim();
		PostSetFenceRight = S("Posturing", "SetFenceRight", PostSetFenceRight).Trim();
		PostSetBearHug = S("Posturing", "SetBearHug", PostSetBearHug).Trim();
		PostSetDecerebrate = S("Posturing", "SetDecerebrate", PostSetDecerebrate).Trim();
		PostSetFlaccid = S("Posturing", "SetFlaccid", PostSetFlaccid).Trim();
		PostRagdollType = Math.Max(0, Math.Min(3, I("Posturing", "RagdollType", PostRagdollType)));
		PostMarkerFile = S("Posturing", "MarkerFile", PostMarkerFile).Trim();
		PostRequireMarker = B("Posturing", "RequireMarker", PostRequireMarker);
		PostBlockFlags = Math.Max(0, I("Posturing", "BlockFlags", PostBlockFlags));
		PostFlaccidMs = Math.Max(300, Math.Min(10000, I("Posturing", "FlaccidMs", PostFlaccidMs)));
		FenceNeedsKnockout = B("Posturing", "FenceNeedsKnockout", FenceNeedsKnockout);
		FenceFromFallHorse = B("Posturing", "FenceFromFallHorse", FenceFromFallHorse);
		FenceThresholdRatio = Math.Max(0.1f, F("Posturing", "FenceThresholdRatio", FenceThresholdRatio));
		KoForceMelee = Math.Max(1f, F("Posturing", "KoForceMelee", KoForceMelee));
		KoForceGunBlow = Math.Max(1f, F("Posturing", "KoForceGunBlow", KoForceGunBlow));
		KoForceFall = Math.Max(1f, F("Posturing", "KoForceFall", (FallHeadConcussMinDamage > 0f) ? FallHeadConcussMinDamage : KoForceFall));
		KoForceHorse = Math.Max(1f, F("Posturing", "KoForceHorse", (HorseConcussionDamage > 0f) ? HorseConcussionDamage : KoForceHorse));
		GunBlowForce = Math.Max(0f, F("Posturing", "GunBlowForce", GunBlowForce));
		PunchForce = Math.Max(0f, F("Posturing", "PunchForce", PunchForce));
		ForceDamageCap = Math.Max(10f, F("Posturing", "ForceDamageCap", ForceDamageCap));
		LocBack = Math.Max(0f, F("Posturing", "LocBack", LocBack));
		LocSide = Math.Max(0f, F("Posturing", "LocSide", LocSide));
		LocFront = Math.Max(0f, F("Posturing", "LocFront", LocFront));
		LocTop = Math.Max(0f, F("Posturing", "LocTop", LocTop));
		RotationalGain = Math.Max(0f, F("Posturing", "RotationalGain", RotationalGain));
		StackPerConcussion = Math.Max(0f, F("Posturing", "StackPerConcussion", StackPerConcussion));
		BulletBluntPerFtLb = Math.Max(0f, F("Posturing", "BulletBluntPerFtLb", BulletBluntPerFtLb));
		PedToleranceSpread = Math.Max(0f, Math.Min(0.9f, F("Posturing", "PedToleranceSpread", PedToleranceSpread)));
		SideThreshold = Math.Max(0f, Math.Min(1f, F("Posturing", "SideThreshold", SideThreshold)));
		FenceBaseSec = Math.Max(0.5f, F("Posturing", "FenceBaseSec", FenceBaseSec));
		FenceMinSec = Math.Max(0.5f, F("Posturing", "FenceMinSec", FenceMinSec));
		FenceMaxSec = Math.Max(FenceMinSec, F("Posturing", "FenceMaxSec", FenceMaxSec));
		FenceDurExp = Math.Max(0f, F("Posturing", "FenceDurExp", FenceDurExp));
		DecerebrateEnabled = B("Posturing", "DecerebrateEnabled", DecerebrateEnabled);
		PostTestEveryHeadshot = B("Posturing", "TestEveryHeadshot", PostTestEveryHeadshot);
		PostTestSec = Math.Max(1f, Math.Min(15f, F("Posturing", "TestSec", PostTestSec)));
		MedullaTop = F("Posturing", "MedullaTop", MedullaTop);
		PonsTop = Math.Max(MedullaTop, F("Posturing", "PonsTop", PonsTop));
		MidbrainTop = Math.Max(PonsTop, F("Posturing", "MidbrainTop", MidbrainTop));
		StemDepth = F("Posturing", "StemDepth", StemDepth);
		MedullaRadius = Math.Max(0f, F("Posturing", "MedullaRadius", MedullaRadius));
		StemRadius = Math.Max(0f, F("Posturing", "StemRadius", StemRadius));
		CavityRadiusPerSqrtFtLb = Math.Max(0f, F("Posturing", "CavityRadiusPerSqrtFtLb", CavityRadiusPerSqrtFtLb));
		DecerebrateBaseSec = Math.Max(0.5f, F("Posturing", "DecerebrateBaseSec", DecerebrateBaseSec));
		DecerebrateMinSec = Math.Max(0.2f, F("Posturing", "DecerebrateMinSec", DecerebrateMinSec));
		DecerebrateMaxSec = Math.Max(DecerebrateMinSec, F("Posturing", "DecerebrateMaxSec", DecerebrateMaxSec));
	}

	internal void LoadPotions()
	{
		PotionRule0970.Enabled = B("Potions", "Enabled", PotionRule0970.Enabled);
		PotionRule0970.RegularItems = S("Potions", "RegularItems", PotionRule0970.RegularItems);
		PotionRule0970.PotentItems = S("Potions", "PotentItems", PotionRule0970.PotentItems);
		PotionRule0970.RegularMult = Math.Max(1f, Math.Min(20f, F("Potions", "RegularRegenMult", PotionRule0970.RegularMult)));
		PotionRule0970.PotentMult = Math.Max(1f, Math.Min(20f, F("Potions", "PotentRegenMult", PotionRule0970.PotentMult)));
		PotionRule0970.RegularHours = Math.Max(0.5f, Math.Min(240f, F("Potions", "RegularHours", PotionRule0970.RegularHours)));
		PotionRule0970.PotentHours = Math.Max(0.5f, Math.Min(240f, F("Potions", "PotentHours", PotionRule0970.PotentHours)));
		PotionRule0970.PotentBlood = Math.Max(0f, Math.Min(60f, F("Potions", "PotentBlood", PotionRule0970.PotentBlood)));
		PotionRule0970.PotentBloodSec = Math.Max(1f, Math.Min(3600f, F("Potions", "PotentBloodSeconds", PotionRule0970.PotentBloodSec)));
		PotionRule0970.PotentBloodWaitSec = Clamp(I("Potions", "PotentBloodWaitSeconds", PotionRule0970.PotentBloodWaitSec), 5, 7200);
		PotionRule0970.BloodOnlyWhenNotBleeding = B("Potions", "BloodOnlyWhenNotBleeding", PotionRule0970.BloodOnlyWhenNotBleeding);
		PotionRule0970.OldBandageBonus = B("Potions", "OldBandageBonus", PotionRule0970.OldBandageBonus);
		PotionRule0970.PotentPainkiller = B("Potions", "PotentPainkiller", PotionRule0970.PotentPainkiller);
		PotionRule0970.IgnoreSatchelTreatmentUse = B("Potions", "IgnoreSatchelTreatmentUse", PotionRule0970.IgnoreSatchelTreatmentUse);
		PotionRule0970.IgnoreWindowMs = Clamp(I("Potions", "IgnoreWindowMs", PotionRule0970.IgnoreWindowMs), 500, 30000);
		PotionRule0970.TonicReliefSec = Clamp(I("Potions", "TonicReliefSeconds", PotionRule0970.TonicReliefSec), 0, 3600);
		PotionRule0970.TonicReliefItems = S("Potions", "TonicReliefItems", PotionRule0970.TonicReliefItems);
	}

	internal void LoadRespawnFall()
	{
		RespawnNoFall = B("Guard", "RespawnNoFall", RespawnNoFall);
		RespawnClear = B("Guard", "RespawnClear", RespawnClear);
		RespawnGraceMs = RespawnFallRule0966.ClampGrace(I("Guard", "RespawnGraceMs", RespawnGraceMs));
		RespawnFallRule0966.Enabled = RespawnNoFall;
		RespawnFallRule0966.GraceMs = RespawnGraceMs;
	}

	internal void LoadShopN()
	{
		ShopControlProof = B("Shop", "ControlProof", ShopControlProof);
		ShopControlDebounceMs = Math.Max(0, Math.Min(5000, I("Shop", "ControlDebounceMs", ShopControlDebounceMs)));
		ShopControlProofMs = Math.Max(1000, Math.Min(600000, I("Shop", "ControlProofMs", ShopControlProofMs)));
		ShopStepAside = B("Shop", "StepAsideForOutfit", ShopStepAside);
		ShopOpenApi = B("Shop", "OpenShopApi", ShopOpenApi);
		ShopCampInfirmary = B("Shop", "CampInfirmary", ShopCampInfirmary);
		CrewLootMeds = B("Supplies", "CrewLootMeds", CrewLootMeds);
		ShopControlGiveUp = B("Shop", "ControlGiveUp", ShopControlGiveUp);
		ShopControlGiveUpSamples = Math.Max(20, Math.Min(100000, I("Shop", "ControlGiveUpSamples", ShopControlGiveUpSamples)));
		ShopOpenRetryMs = Math.Max(100, Math.Min(5000, I("Shop", "OpenShopRetryMs", ShopOpenRetryMs)));
	}

	internal void LoadSkeleton()
	{
		SkKoStateMachine = B("Skeleton", "KoStateMachine", SkKoStateMachine);
		SkNoGlobalYield = B("Skeleton", "NoGlobalYield", SkNoGlobalYield);
		SkPlaceNeedsPage = B("Skeleton", "PlaceNeedsPage", SkPlaceNeedsPage);
		SkKoPermanent = B("Skeleton", "KoPermanent", SkKoPermanent);
		SkKoBlockCombat = B("Skeleton", "KoBlockCombat", SkKoBlockCombat);
		SkNoHoldLying = B("Skeleton", "NoHoldLying", SkNoHoldLying);
	}

	internal void LoadSmallEntry()
	{
		SmallEntryWounds = B("Decals", "SmallEntryWounds", SmallEntryWounds);
		EntryWoundScale = SmallEntryRules0953.ClampScale(F("Decals", "EntryWoundScale", EntryWoundScale));
		SmallEntryHoles = B("Decals", "SmallEntryHoles", SmallEntryHoles);
		SmallEntrySecondPassMs = SmallEntryRules0953.ClampSecondPass(I("Decals", "SmallEntrySecondPassMs", SmallEntrySecondPassMs));
		SmallEntryRules0953.Enabled = SmallEntryWounds;
	}

	internal void LoadThroatSlit()
	{
		ThroatSlitFinisher = B("Knife", "ThroatSlitFinisher", ThroatSlitFinisher);
		ThroatSlitRule0960.Enabled = ThroatSlitFinisher;
	}

	internal void LoadTonics()
	{
		TonicsEnabled = B("Tonics", "Enabled", TonicsEnabled);
		TonicPollMs = Clamp(I("Tonics", "PollMs", TonicPollMs), 100, 2000);
		TonicNeutralizeVanillaHp = B("Tonics", "NeutralizeVanillaHp", TonicNeutralizeVanillaHp);
		PainkillerItems = S("Tonics", "PainkillerItems", PainkillerItems);
		PainkillerSeconds = Clamp(I("Tonics", "PainkillerSeconds", PainkillerSeconds), 10, 3600);
		PainkillerShockMask = Math.Max(0f, F("Tonics", "PainkillerShockMask", PainkillerShockMask));
		PainkillerNoLimp = B("Tonics", "PainkillerNoLimp", PainkillerNoLimp);
		PainkillerSteadyAim = B("Tonics", "PainkillerSteadyAim", PainkillerSteadyAim);
		PainkillerHidePoorFx = B("Tonics", "PainkillerHidePoorFx", PainkillerHidePoorFx);
		WhiskeyItems = S("Tonics", "WhiskeyItems", WhiskeyItems);
		WhiskeyPainSeconds = Clamp(I("Tonics", "WhiskeyPainSeconds", WhiskeyPainSeconds), 5, 3600);
		WhiskeyShockMask = Math.Max(0f, F("Tonics", "WhiskeyShockMask", WhiskeyShockMask));
		WhiskeyBleedMult = Math.Max(1f, F("Tonics", "WhiskeyBleedMult", WhiskeyBleedMult));
		WhiskeyBleedSeconds = Clamp(I("Tonics", "WhiskeyBleedSeconds", WhiskeyBleedSeconds), 5, 3600);
		StaminaItems = S("Tonics", "StaminaItems", StaminaItems);
		StaminaResistSeconds = Clamp(I("Tonics", "StaminaResistSeconds", StaminaResistSeconds), 5, 3600);
		StaminaBlackoutResist = Clamp01(F("Tonics", "StaminaBlackoutResist", StaminaBlackoutResist));
		StaminaItemsWork0992 = B("Tonics", "StaminaItemsWork", StaminaItemsWork0992);
		StaminaTonicPerSec = Math.Max(0f, Math.Min(10f, F("Tonics", "StaminaTonicPerSec", StaminaTonicPerSec)));
		StaminaTonicBleedMult = Math.Max(1f, Math.Min(2f, F("Tonics", "StaminaTonicBleedMult", StaminaTonicBleedMult)));
		DrugsEnabled = B("Drugs", "Enabled", DrugsEnabled);
		DrugsHabit = B("Drugs", "Habit", DrugsHabit);
		DrugsOverdose = B("Drugs", "Overdose", DrugsOverdose);
		DrugsCanKill0998 = B("Drugs", "CanKill", DrugsCanKill0998);
		DoctorDrugs0999 = B("Drugs", "DoctorDrugs", DoctorDrugs0999);
		DoctorUsesDrugs09100 = B("Drugs", "DoctorUsesDrugs", DoctorUsesDrugs09100);
		DrugTonicAnim09101 = B("Drugs", "TonicAnim", DrugTonicAnim09101);
		DrugBodyLoad09102 = B("Drugs", "BodyLoad", DrugBodyLoad09102);
		DoctorCheckup09102 = B("Drugs", "DoctorCheckup", DoctorCheckup09102);
		CheckupCents09102 = I("Drugs", "CheckupCents", CheckupCents09102);
		CheckupClearPct09102 = F("Drugs", "CheckupClearPct", CheckupClearPct09102);
		OdDeathGameMin0998 = Math.Max(10f, Math.Min(240f, F("Drugs", "OverdoseDeathGameMin", OdDeathGameMin0998)));
		DtsDep0998 = Math.Max(2f, Math.Min(10f, F("Drugs", "DtsDependency", DtsDep0998)));
		DtsAfterGameHours0998 = Math.Max(6f, Math.Min(168f, F("Drugs", "DtsAfterGameHours", DtsAfterGameHours0998)));
		DrugsGameClock0995 = B("Drugs", "GameClock", DrugsGameClock0995);
		DrugsRealism0996 = B("Drugs", "Realism", DrugsRealism0996);
		FaintEnabled0994 = B("Faint", "Enabled", FaintEnabled0994);
		FaintFade0994 = B("Faint", "FadeScreen", FaintFade0994);
		FaintOwnFadeKeepsBleed = B("Faint", "OwnFadeKeepsBleed", FaintOwnFadeKeepsBleed);
		FaintHandToDowned099107 = B("Faint", "HandToDowned", FaintHandToDowned099107);
		TraumaKit108 = B("TraumaKit", "Enabled", TraumaKit108);
		BigStainsOff099109 = B("Blood", "BigStainsOff", BigStainsOff099109);
		PlayerSkullShotKills099110 = B("Realism", "PlayerSkullShotKills", PlayerSkullShotKills099110);
		FallVaultSafe099111 = B("Realism", "FallVaultSafe", FallVaultSafe099111);
		CarryNoWrithe099112 = B("Realism", "CarryNoWrithe", CarryNoWrithe099112);
		HHideOtherMenus099113 = B("HCheck", "HideOtherMenus", HHideOtherMenus099113);
		HHideCardBus099124 = B("HCheck", "HideOnNemesisCards", HHideCardBus099124);
		IgnorePhantomDownHits099114 = B("Hits", "IgnorePhantomDownHits", IgnorePhantomDownHits099114);
		NoTreatCorpse099115 = B("Treat", "NoTreatCorpse", NoTreatCorpse099115);
		HideBlockedRows099116 = B("Treat", "HideBlockedRows", HideBlockedRows099116);
		FistNoBehindKill099117 = B("Melee", "FistNoBehindKill", FistNoBehindKill099117);
		HoldNearBodies099118 = B("Bodies", "HoldNearBodies", HoldNearBodies099118);
		RealControlNative099119 = B("Hud", "RealControlNative", RealControlNative099119);
		FirstAidButton099120 = B("Treat", "FirstAidButton", FirstAidButton099120);
		FirstAidAll099124 = B("Treat", "FirstAidAll", FirstAidAll099124);
		StickyDead099125 = B("Treat", "StickyDead", StickyDead099125);
		Patient.StickyDead099125 = StickyDead099125;
		BlockWhistle099125 = B("HCheck", "BlockWhistle", BlockWhistle099125);
		CardTidy099125 = B("HCheck", "CardTidy", CardTidy099125);
		NoKnockback099125 = B("Reactions", "NoKnockback", NoKnockback099125);
		Rules099125 = B("Rules", "Enabled", Rules099125);
		VerdictIsDead099125 = B("Owner", "VerdictIsDead", VerdictIsDead099125);
		HungerHeals099121 = B("Food", "HungerHeals", HungerHeals099121);
		KnitOverDays099122 = B("Bones", "KnitOverDays", KnitOverDays099122);
		CampMedic099122 = B("Bones", "CampMedic", CampMedic099122);
		KnitDays099122 = Math.Max(0.25f, F("Bones", "KnitDays", KnitDays099122));
		PriceTraumaKit108 = Clamp(I("TraumaKit", "PriceCents", PriceTraumaKit108), 0, 100000);
		TraumaKitMaxCarry108 = Clamp(I("TraumaKit", "MaxCarry", TraumaKitMaxCarry108), 1, 20);
		TraumaKitMs108 = Clamp(I("TraumaKit", "UseMs", TraumaKitMs108), 3000, 120000);
		Treatment.TraumaKitOn = TraumaKit108;
		Treatment.TraumaKitMs = TraumaKitMs108;
		FaintBlood0994 = Math.Max(1f, Math.Min(34f, F("Faint", "FaintBlood", FaintBlood0994)));
		FaintWarnBlood0994 = Math.Max(FaintBlood0994, Math.Min(40f, F("Faint", "WarnBlood", FaintWarnBlood0994)));
		FaintOutSec0994 = Math.Max(5, Math.Min(120, I("Faint", "OutSec", FaintOutSec0994)));
		FaintMaxOutSec0994 = Math.Max(FaintOutSec0994, Math.Min(300, I("Faint", "MaxOutSec", FaintMaxOutSec0994)));
		AdrenalineItems = S("Tonics", "AdrenalineItems", AdrenalineItems);
		AdrenalineUpSeconds = Clamp(I("Tonics", "AdrenalineUpSeconds", AdrenalineUpSeconds), 5, 600);
		AdrenalineCrashSeconds = Clamp(I("Tonics", "AdrenalineCrashSeconds", AdrenalineCrashSeconds), 5, 600);
		AdrenalineCrashBleedMult = Math.Max(1f, F("Tonics", "AdrenalineCrashBleedMult", AdrenalineCrashBleedMult));
		AdrenalineCrashShockExtra = Math.Max(0f, F("Tonics", "AdrenalineCrashShockExtra", AdrenalineCrashShockExtra));
		NeedsBloodRegen = B("Tonics", "NeedsBloodRegen", NeedsBloodRegen);
		NeedsFedAt = Math.Max(1f, Math.Min(100f, F("Tonics", "NeedsFedAt", NeedsFedAt)));
		NeedsDryBelow = Math.Max(0f, Math.Min(100f, F("Tonics", "NeedsDryBelow", NeedsDryBelow)));
		NeedsFedRegenMult = Math.Max(0.1f, F("Tonics", "NeedsFedRegenMult", NeedsFedRegenMult));
		NeedsDryRegenMult = Math.Max(0.05f, F("Tonics", "NeedsDryRegenMult", NeedsDryRegenMult));
		NeedsStarvedRegenMult = Math.Max(0.05f, F("Tonics", "NeedsStarvedRegenMult", NeedsStarvedRegenMult));
		NeedsCacheMs = Clamp(I("Tonics", "NeedsCacheMs", NeedsCacheMs), 200, 10000);
		MedicineItems = S("Tonics", "MedicineItems", MedicineItems);
		MedicineBandages = Clamp(I("Tonics", "MedicineBandages", MedicineBandages), 1, 10);
	}

	internal void LoadWhipFix09976()
	{
		WhipFixRule09976.BulletOnly = B("BodyShot", "BulletOnly", WhipFixRule09976.BulletOnly);
		WhipFixRule09976.BulletWindowMs = Math.Max(250, Math.Min(20000, I("BodyShot", "BulletWindowMs", WhipFixRule09976.BulletWindowMs)));
		WhipFixRule09976.NoWhipKill = B("Blunt", "NoWhipKill", WhipFixRule09976.NoWhipKill);
		WhipFixRule09976.PhysicsCheck = B("Falls", "PhysicsCheck", WhipFixRule09976.PhysicsCheck);
		WhipFixRule09976.MinDropShare = Math.Max(0.05f, Math.Min(1f, F("Falls", "MinDropShare", WhipFixRule09976.MinDropShare)));
	}

	internal void LoadHealerCancelApi09978()
	{
		HealerCancelApi09978.Enabled = B("HealCancel", "MedicApi", HealerCancelApi09978.Enabled);
	}

	internal void LoadLeftovers09979()
	{
		Leftovers09979.PollBoneBullet = B("Hits", "PollBoneBullet", Leftovers09979.PollBoneBullet);
		Leftovers09979.ChestOnTop = B("Decals", "ChestHoleOnTop", Leftovers09979.ChestOnTop);
		Leftovers09979.OrphanSweep = B("Props", "OrphanSweep", Leftovers09979.OrphanSweep);
	}

	internal void LoadVest()
	{
		VestBusEnabled = B("Vest", "VestBusEnabled", VestBusEnabled);
	}
}


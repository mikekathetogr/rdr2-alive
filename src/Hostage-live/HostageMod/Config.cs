using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace HostageMod;

internal sealed class Config
{
	private readonly Dictionary<string, string> _v = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public string Path;

	public bool Enabled = true;

	public int MaxHostages = 12;

	public int LogicIntervalMs = 250;

	public int AllyScanIntervalMs = 2000;

	public bool BlockNewCapturesDuringMissions = true;

	public bool ReleaseAllOnPlayerDeath = true;

	public int MaxErrorsBeforeKill = 25;

	public bool DebugLog = true;

	public bool ShowHints = true;

	public bool UsePrompts = true;

	public string PromptControl = "INPUT_INTERACT_OPTION1";

	public string PromptFallbackControl = "INPUT_INTERACT_OPTION1";

	public int CaptureHoldMs = 900;

	public int OrdersHoldMs = 600;

	public int OrderNextKeyVk = 221;

	public int OrderPrevKeyVk = 219;

	public string OrderNextControl = "None";

	public string OrderPrevControl = "None";

	public string OrderNextControlAlt = "None";

	public string OrderPrevControlAlt = "None";

	public float OrdersRadius = 3f;

	public int OrderListTimeoutMs = 12000;

	public bool HideWhenGameUsesControl = true;

	public bool AttachToLockonPrompts = true;

	public int PromptScanIntervalMs = 100;

	public int NearbyScanIntervalMs = 600;

	public Keys KillSwitchCombo = Keys.H | Keys.Shift | Keys.Control;

	public Keys TestCircleCombo = Keys.F12 | Keys.Shift | Keys.Control;

	public Keys SpawnRobberCombo = Keys.OemPeriod | Keys.Shift | Keys.Control;

	public bool HoldUpEnabled = true;

	public string HoldUpControl = "INPUT_CONTEXT_Y";

	public bool GateVanillaControl;

	public string OptionControl = "INPUT_INTERACT_OPTION1";

	public bool FreezeOnAim = true;

	public int AcquireIntervalMs = 100;

	public int AimGraceMs = 800;

	public int ResolveMemoryMs = 20000;

	public int ScanIntervalMs = 1000;

	public bool ShowMeter;

	public float MeterX = 0.5f;

	public float MeterY = 0.8f;

	public float MeterScale = 0.4f;

	public bool MeterText;

	public bool InterrogateCircle = true;

	public bool HideInterrogateWhenNemesisShows = true;

	public string NemesisInterrogateKey = "";

	public int InterrogateRetryMs = 3000;

	public int PromptTextFallbackMs = 1500;

	public bool ShowOptionText = true;

	public int SurrenderKeepMs = 90000;

	public bool HideForNemesisUi = true;

	public int NemesisUiGraceMs = 800;

	public float SurrenderKeepScale = 3f;

	public float SurrenderFearScale = 0.5f;

	public float SurrenderNerveScale = 0.5f;

	public float SurrenderWarnFrac = 0.75f;

	public int SurrenderKeepMinMs = 30000;

	public int HeldCoverGraceMs = 10000;

	public float SurrenderLeaveDistance = 25f;

	public float HoldUpEnemyLapseM = 5f;

	public bool HoldUpEnemyLapseAggro = true;

	public int CivilianMs = 1200;

	public int ArmedMs = 3500;

	public int EnemyMs = 5000;

	public int LawmanMs = 7000;

	public int CourageMsPerRank = 150;

	public float HealthFloor = 0.35f;

	public float ResAllyRadius = 30f;

	public int AllyMs = 1500;

	public int MaxAllies = 3;

	public int FreshKillSeconds = 20;

	public float FreshKillRadius = 30f;

	public float FreshKillFactor = 0.5f;

	public float HeadAimFactor = 2f;

	public float HeadAimRadius = 0.3f;

	public float CloseDistance = 4f;

	public float CloseFactor = 1.5f;

	public float FarAimDistance = 9f;

	public float FarAimFactor = 0.7f;

	public float DemandFactor = 1.5f;

	public bool EInstantCivilian = true;

	public float EDemandChunk = 0.45f;

	public float PassiveAimFactor = 1f;

	public bool HoldUpPrompt;

	public bool RdrfrMode = true;

	public string RdrfrRobControl = "INPUT_INTERACT_LOCKON_ROB";

	public string RdrfrMountedControl = "INPUT_INTERACT_OPTION2";

	public int RdrfrArmMs = 250;

	public int RdrfrReactMinMs = 500;

	public int RdrfrReactMaxMs = 1000;

	public bool RdrfrSpeech = true;

	public bool RdrfrScaredFace = true;

	public bool RdrfrArrestAnim = true;

	public bool RdrfrRerollOnPress = true;

	public bool HoldUpEKey;

	public bool ApproachLogic = true;

	public float BehindAngle = 110f;

	public float FrontAngle = 70f;

	public float BehindSurrenderDistance = 8f;

	public float BehindFactor = 2f;

	public bool DrawRoll = true;

	public float DrawBaseChance = 0.02f;

	public float DrawBraveBonus = 0.1f;

	public float DrawHotheadBonus = 0.06f;

	public float DrawCourageBonus = 0.006f;

	public float DrawLawEnemyBonus = 0.04f;

	public float DrawFarBonus = 0.08f;

	public float DrawFarDistance = 15f;

	public float DrawHeadAimFactor = 0.5f;

	public float DrawMaxChance = 0.2f;

	public int DrawDelayMinMs = 450;

	public int DrawDelayMaxMs = 1600;

	public float MeleeFactor = 0.5f;

	public float InCombatFactor = 1.5f;

	public float CowardFactor = 0.5f;

	public float LoyalFactor = 1.3f;

	public float HotheadFactor = 1.6f;

	public bool UseNemesis = true;

	public string NemesisDir = "";

	public int NemesisPollMs = 5000;

	public int NemesisPrintMaxGameMin = 2880;

	public bool UseLiveMotivation = true;

	public bool MotivationForStrangers;

	public bool GameCourageWithNemesis;

	public float ProudFactor = 1.3f;

	public float ColdFactor = 1.1f;

	public float GreedyFactor = 0.9f;

	public float DrifterFactor = 0.85f;

	public float FearWeight = 0.6f;

	public float BraveryWeight = 0.4f;

	public float AngerWeight = 0.4f;

	public float NemesisMinFactor = 0.3f;

	public float NemesisMaxFactor = 2.5f;

	public float CivilianNemesisMaxFactor = 1.5f;

	public int FearPressureAt = 60;

	public int FearBreaksAt = 85;

	public int AngerDrawAt = 70;

	public int BraveryDrawAt = 75;

	public float HotheadRefuseFactor = 0.6f;

	public bool CowardsFlee = true;

	public bool CowardsBeg = true;

	public bool RefuseEnabled = true;

	public int RefuseAllies = 1;

	public float RefuseHealth = 0.7f;

	public int RefuseAfterMs = 2000;

	public float LawWoundedHealth = 0.6f;

	public float EnemyWoundedHealth = 0.5f;

	public float ArmedInHandFactor = 2.5f;

	public float CivilianArmedInHandFactor = 1f;

	public float ArmedClassInHandFactor = 1.25f;

	public float EnemyArmedInHandFactor = 1.4f;

	public float LawArmedInHandFactor = 1.6f;

	public bool ArmedRequirePressure = true;

	public int ArmedMinPressure = 2;

	public int ArmedClassMinPressure = 3;

	public int EnemyMinPressure = 3;

	public int LawMinPressure = 4;

	public float ArmedPressureHealth = 0.65f;

	public int ArmedMinAimMs = 7000;

	public bool SurroundPressure = true;

	public bool AlliesOutnumberedIgnored = true;

	public int OutnumberRatio = 3;

	public int SurroundNear = 3;

	public int SurroundMid = 5;

	public int SurroundFull = 8;

	public const float SurroundRangeMOld = 20f;

	public const float SurroundRangeMDefault = 50f;

	public bool FarPressure = true;

	public float SurroundRangeM = 50f;

	public float AlliesHealthyHealth = 0.65f;

	public int SurroundAimNearMs = 5000;

	public int SurroundAimMidMs = 3000;

	public int SurroundAimFullMs = 1500;

	public int SurroundFearSkipAt = 8;

	public bool ExcludeTestRiders = true;

	public bool ArmedRefuseEnabled = true;

	public int ArmedRefuseAfterMs = 3000;

	public int CivilianArmedRefuseAfterMs = 5000;

	public bool EndHoldUpWhenDown = true;

	public bool DropWeaponOnSurrender = true;

	public bool BlockArmedCapture = true;

	public bool UseCirclePrompts = true;

	public string PromptTieControl = "INPUT_INTERACT_OPTION1";

	public string PromptDisarmControl = "INPUT_INTERACT_OPTION2";

	public string PromptCutRopeControl = "INPUT_CONTEXT_X";

	public string PromptGrabControl = "INPUT_MELEE_GRAPPLE";

	public string PromptFollowControl = "INPUT_FRONTEND_ACCEPT";

	public string PromptStopControl = "INPUT_FRONTEND_CANCEL";

	public string PromptLieControl = "INPUT_DUCK";

	public string PromptHorseControl = "INPUT_ENTER";

	public string PromptLetGoControl = "INPUT_MELEE_GRAPPLE";

	public string PromptPage2Controls = "INPUT_INTERACT_OPTION1,INPUT_INTERACT_OPTION2,INPUT_CONTEXT_X,INPUT_FRONTEND_ACCEPT,INPUT_FRONTEND_CANCEL,INPUT_DUCK,INPUT_FRONTEND_RB";

	public bool VanillaHoldTiming = true;

	public string HoldTimingType = "MEDIUM_TIMED_EVENT";

	public int HoldFallbackMs = 1300;

	public bool CirclesUnderLockOn = true;

	public bool CarrySafeActivateGroup = true;

	public bool BodyStackYieldPickUp = true;

	public bool GPromptTextFallback = true;

	public string PromptStyle = "native";

	public string PromptPlacement = "auto";

	public int PromptCheckMs = 500;

	public string PromptPageControl = "INPUT_PROMPT_PAGE_NEXT";

	public string PromptShooControl = "INPUT_LOOK_BEHIND";

	public bool CuffsEnabled;

	public int StartingCuffs = 1;

	public string PromptCuffControl = "INPUT_RELOAD";

	public int CuffHoldMs = 900;

	public string PromptTakeCuffsControl = "INPUT_INTERACT_OPTION1";

	public bool UseNativeCuffOnly;

	public string CuffPropModel = "p_handcuffs01x";

	public string CuffPropFallback = "p_handcuffs02x";

	public string CuffAttachMode = "between";

	public string CuffBone = "MH_R_Wrist";

	public float CuffX;

	public float CuffY;

	public float CuffZ;

	public float CuffRotX;

	public float CuffRotY;

	public float CuffRotZ;

	public bool CuffSetInCustodyFlag;

	public bool CuffedCanRun = true;

	public string CuffRunTempers = "hothead,proud";

	public int CuffRunChancePercent = 20;

	public float CuffRunMoveRatio = 1.6f;

	public bool LootCuffsFromLaw = true;

	public int LawCuffChancePercent = 100;

	public float CuffLootRadius = 2.2f;

	public string LawModels = "s_m_m_ambientlawrural_01,s_m_m_ambientsdpolice_01,s_m_m_marshallsrural_01,s_m_m_dispatchlawrural_01,s_m_m_dispatchpolice_01,s_m_m_ambientblwpolice_01,s_m_m_ambientlawrural_01,s_m_m_marshallsurban_01";

	public bool CuffsFromBodies = true;

	public string CuffSaveDir = "";

	public string PromptMoreControl = "INPUT_RELOAD";

	public string PromptRobControl = "INPUT_INTERACT_OPTION2";

	public string PromptPickupControl = "INPUT_PICKUP_CARRIABLE";

	public string PromptInterrogateControl = "INPUT_INTERACT_OPTION1";

	public string PromptBodyRobControl = "INPUT_CONTEXT_Y";

	public float CuffDistance = 3.5f;

	public bool StandUpUninjured = true;

	public int StandUpAfterMs = 800;

	public int StuckGetUpMs = 1500;

	public int FallRecoverWaitMs = 700;

	public string LegacyLayout = "cycle";

	public string CycleControl = "INPUT_INTERACT_OPTION1";

	public bool DirectGrabKey;

	public bool DirectGrabAlsoContextY = true;

	public int CycleHoldMs = 700;

	public int CycleTapMs = 250;

	public bool CuffTuneKeys = true;

	public bool GetUpGuard = true;

	public bool GetUpGuardAny = true;

	public int GetUpTries = 3;

	public bool GetUpWhenWoundsAwake = true;

	public int GetUpAwakeSettleMs = 2500;

	public bool TieRopeProp;

	public bool HorizontalWristRope = true;

	public bool YieldToWoundsCollapse = true;

	public int WristRopeType;

	public float WristRopeMinLength = 0.18f;

	public float WristRopeMaxLength = 0.22f;

	public string WristRopeModel = "";

	public int GetUpAfterMs = 700;

	public int GetUpMovingMaxMs = 1500;

	public int GetUpGettingWaitMs = 2500;

	public bool RepairCattleman = true;

	public bool BlockMeleeOnShootPrompt;

	public int EscapeCooldownMs = 60000;

	public float StandUpMinHealth = 0.6f;

	public string PromptGrappleShootControl = "INPUT_MELEE_GRAPPLE_ATTACK";

	public string LawRelGroups = "REL_COP";

	public string CivRelGroups = "REL_CIVMALE,REL_CIVFEMALE";

	public Keys CaptureKey = Keys.NumPad5;

	public Keys MenuKey = Keys.NumPad0;

	public Keys MenuUp = Keys.Up;

	public Keys MenuDown = Keys.Down;

	public Keys MenuSelect = Keys.Return;

	public Keys MenuBack = Keys.Back;

	public Keys MenuPrevHostage = Keys.Left;

	public Keys MenuNextHostage = Keys.Right;

	public bool NumberKeysSelect;

	public float HoldUpRange = 12f;

	public bool RequireSurrender = true;

	public float TieDistance = 2f;

	public bool AutoTieOnApproach;

	public float ProximityCaptureRadius = 2.5f;

	public bool AllowHogtiedCapture = true;

	public bool AllowDownedCapture = true;

	public bool DownedAcceptInjuredRagdoll;

	public bool PauseWritheBleedout = true;

	public int DownedHogtieVerifyMs = 1500;

	public bool HogtieNeverEscapes = true;

	public string TiedMode = "both";

	public string TiedAnimDict = "mech_loco_m@generic@handcuffed@unarmed@idle";

	public string TiedAnimName = "idle";

	public string TiedAnimDictFallback = "mech_loco@generic@handcuffed";

	public string TiedAnimNameFallback = "idle";

	public int TiedAnimFlags = 31;

	public string TiedAnimFilter = "";

	public string KneelDict = "mini_hostage";

	public string KneelAnim = "gped_host_knl_idl";

	public string SitDict = "mini_hostage";

	public string SitAnim = "gped_host_sit_idl";

	public float FollowDistance = 1.8f;

	public float WalkAheadDistance = 2.6f;

	public float WalkAheadLook = 3f;

	public float WalkAheadWait = 6f;

	public float WalkAheadMinPlayerSpeed = 0.35f;

	public int WalkAheadRetargetMs = 300;

	public float HorseMaxDistance = 20f;

	public int MountWarpMs = 10000;

	public int MountSeat;

	public bool EscapeEnabled = true;

	public float LookAwayAngle = 110f;

	public float LookAwaySeconds = 8f;

	public float FarDistance = 20f;

	public float FarSeconds = 5f;

	public bool AlliesTriggerEscape = true;

	public float AllyRadius = 30f;

	public bool AllyMustBeArmed = true;

	public float AllySeconds = 3f;

	public int EscapeChancePercent = 100;

	public float EscapeLostDistance = 70f;

	public float RecaptureAimSeconds = 1f;

	public float EscapeSafeDistance = 3f;

	public float EscapeMaxMoveBlend = 1.5f;

	public bool UseFreeAimNative;

	public float BlockRobRadius = 4f;

	public int CaptiveRelToPlayer = 3;

	public int PlayerRelToCaptive = 3;

	public int RearGrappleAttachGraceMs = 1500;

	public int RearGrappleReattachEveryMs = 200;

	public float RearGrappleForwardM = 0.45f;

	public string BlockControlsNearHostage = "";

	public int RestraintCheckMs = 250;

	public bool GetUpAnim = true;

	public string GetUpDict = "ai_getup@cuffed@base";

	public string GetUpName = "front_to_default";

	public string GetUpDictFallback = "mech_hogtie@human@base";

	public string GetUpNameFallback = "untie_exit_lt_vtm";

	public int GetUpMs = 2600;

	public bool ArrestAnim = true;

	public string ArrestDict = "mech_melee@pistol@_male@_ambient@_healthy@_streamed";

	public string ArrestDictFallback = "mech_melee@rifle@_male@_ambient@_healthy@_streamed";

	public string ArrestClipFormat = "arrest_enter_from_{side}_aiming_v1_{who}";

	public int ArrestMs = 2200;

	public string ArrestAlign = "scene";

	public bool TiedOverlayPeriodicRepair;

	public int GetUpOverlayDelayMs = 700;

	public float GetUpOverlayBlendIn = 1f;

	public int TiedOverlayRecheckMs = 1000;

	public int TiedOverlayReapplyMs = 6000;

	public int TiedOverlayMissesNeeded = 3;

	public bool RopeProp;

	public string RopePropModel = "s_ropehogtiehands01x";

	public string RopePropBone = "SKEL_R_Hand";

	public float RopePropX;

	public float RopePropY;

	public float RopePropZ;

	public float RopePropRotX;

	public float RopePropRotY;

	public float RopePropRotZ;

	public bool FallRecovery = true;

	public int FallMaxRagdollMs = 6000;

	public float FallLyingHeadHeight = 0.35f;

	public string FallGetUpName = "front_to_default";

	public float HorseSearchRadius = 15f;

	public int MountFallbackMs = 3000;

	public float PlayerHorsePreferDistance = 10f;

	public bool MountKeepCuffs = true;

	public bool FallKeepCuffs = true;

	public bool DeadKeepTied = true;

	public int DeadRopeSeconds = 600;

	public float DeadRopeDistance = 150f;

	public int FallDownedHealth = 50;

	public float FallDownedBlood = 40f;

	public int FallDownedRecoverMs = 3000;

	public bool UnhorseKeepDown;

	public bool TieYourLassoCompat = true;

	public bool RestrainedNoMelee = true;

	public int ShoveWindowMs = 2500;

	public int UnhorseDownSeconds = 10;

	public float UnhorseScanRadius = 60f;

	public bool UnhorseForceGetUp;

	public bool WalkIntoNudge = true;

	public float NudgeDistance = 0.95f;

	public int NudgeWindowMs = 1200;

	public bool DisarmEnabled = true;

	public string DisarmDict = "script_re@mech_patdown";

	public string DisarmClip = "loot_loop_rob";

	public int RobAnimMs = 2500;

	public int DisarmMs = 2500;

	public float DisarmMaxDistance = 2.5f;

	public int DisarmMaxAmmo = 24;

	public string ArrestMethod = "task";

	public int ArrestTaskStartMs = 1500;

	public int ArrestTaskMaxMs = 9000;

	public bool TiedCanEscape;

	public bool GrabEnabled = true;

	public string GrabStyleFront = "AR_GRAPPLE_FRONT_FROM_FRONT";

	public string GrabStyleBack = "AR_GRAPPLE_BACK_FROM_BACK";

	public int GrabVerifyMs = 1200;

	public float GrabLeadX = 0.35f;

	public float GrabLeadY = 0.75f;

	public string GrabMethod = "Escort";

	public string GrabEscortStyle = "GS_DRAGGING";

	public string GrabEscortAnim = "GRAPPLE_INDUSTRY_1";

	public bool GrabTiedTryVanilla = true;

	public bool GrabTiedOverlay = true;

	public string GrabClipDict = "mech_grapple@unarmed@_male@ind1@_healthy@drag@loco@";

	public float GrabHoldX;

	public float GrabHoldY = 0.55f;

	public bool GrabNoSprint = true;

	public bool HoldELead = true;

	public int HoldELeadMs = 650;

	public float HoldELeadRange = 2.2f;

	public bool BodyRobPrompt;

	public string OverlayPauseDicts = "mech_revive@unapproved,amb_work@world_human_crouch_inspect@male_a@idle_a,mech_inventory@item@stimulants@inject@quick";

	public bool BlockDragForciblyInput = true;

	public string DragForciblyInput = "INPUT_COVER";

	public int RobMinCents = 150;

	public int RobMaxCents = 1800;

	public int HandsUpTaskMs = 600000;

	public string HandsUpAnimDict = "mech_busted@arrest";

	public string HandsUpAnimName = "hands_up_loop";

	public bool BlockRobOnHandsUp;

	public bool HangingEnabled = true;

	public float HangMaxRay = 15f;

	public float HangMinBranchHeight = 2.8f;

	public float HangMaxBranchHeight = 9f;

	public float HangMaxHostageDistance = 6f;

	public float HangDrop = 0.35f;

	public float HangKillSeconds = 20f;

	public bool HangNoose = true;

	public string HangAnchorModel = "p_shotglass01x";

	public string HangNooseModel = "p_noose02x";

	public string HangRopeModel = "noose01x_Rope_03";

	public int HangBodySeconds = 600;

	public float HangCleanupDistance = 150f;

	public bool HoldWalkRestartOnlyIfClipLost = true;

	public bool KneelNotFallen = true;

	public int KneelLostGraceMs = 1200;

	public bool RdrfrArrestPoseOnHeld;

	public bool HoldDisarmHeld = true;

	public int HoldWalkPlantGraceMs = 2500;

	public float HoldWalkMaxBlend;

	public bool TiedWalkGuard = true;

	public float TiedWalkSpeed = 0.35f;

	public int TiedWalkRelockMs = 1500;

	public bool TiedRelGuard = true;

	public int TiedRelCheckMs = 500;

	public bool TiedHitBackBlock = true;

	public int TiedHitBackClearMs = 400;

	public bool TiedDisarm = true;

	public bool EGrabFallback = true;

	public int EGrabFallbackMs = 400;

	public float EGrabFallbackM = 1.6f;

	public float EGrabFallbackFacing = 0.3f;

	public int TiedWalkPlantGraceMs = 2500;

	public float TiedWalkMaxBlend;

	public bool CarryUnconsciousPose = true;

	public bool CarrySafeOnlyWhenHogtied = true;

	public bool VanillaPickupWins = true;

	public bool CarryAllowHogtieFlag = true;

	public int PromptDebounceMs = 400;

	public int DownedScanCacheMs = 100;

	public bool PerfSections = true;

	public bool CarryRespectHold = true;

	public bool PinReleaseWhenDown = true;

	public bool PinKoOnce = true;

	public bool PinReleaseOutCold = true;

	public int PinOutColdDropMs = 1500;

	public bool HFreeForWounds = true;

	public bool BodyStateGates = true;

	public bool PushNoHitBack = true;

	public int PushNoHitBackMs = 1500;

	public bool GetUpLyingUnhurt = true;

	public bool HoldWalkInNoReset = true;

	public bool PinUseWoundsForce = true;

	public float DazeForceRef = 8f;

	public float DazeGunBlowMult = 1.6f;

	public float DazeForceMin = 0.4f;

	public float DazeForceMax = 3f;

	public int PinHitFreshMs = 1500;

	public float DazeShockPerClass = 0.15f;

	public float DazeToughBlood = 0.25f;

	public bool PinGrabLock = true;

	public string PinGrabLockFlags = "8,20,21,22,23";

	public bool PinSkipKeepHealthWithWounds = true;

	public int[] PinGrabLockFlagList = new int[5] { 8, 20, 21, 22, 23 };

	public float DazeMeleeForceRef = 3f;

	public int DazeDecayGraceMs = 2500;

	public int PinDazePersistMs = 8000;

	public bool PinBreakResist = true;

	public float PinBreakResistAt = 0.25f;

	public float PinBreakResistFull = 0.75f;

	public float PinBreakResistBrave = 1.35f;

	public float PinBreakResistMid = 1f;

	public float PinBreakResistCoward = 0.55f;

	public float PinBreakResistBlood = 0.25f;

	public float PinBreakResistShock = 0.12f;

	public float PinBreakResistConcuss = 0.15f;

	public string PinBreakResistFlags = "21,23";

	public string PinBreakResistMidFlags = "20,21,22,23";

	public int[] PinBreakResistFlagList = new int[2] { 21, 23 };

	public int[] PinBreakResistMidFlagList = new int[4] { 20, 21, 22, 23 };

	public float DazeLockThreshold = 28f;

	public bool DazeDecayWhileHeld;

	public bool PinBreakResistIncludeCounter = true;

	public bool PromptDiag;

	public Keys DiagToggleKey = Keys.Scroll | Keys.Shift | Keys.Control;

	public bool DiagToggleNotify = true;

	public int DiagMaxFileMB = 8;

	public int DiagFiles = 3;

	public bool IhEnabled = true;

	public int IhRollMs = 1000;

	public int IhQualCacheMs = 400;

	public int IhMinShockClass = 2;

	public float IhMinBloodLossPct = 20f;

	public bool IhCrawlingQualifies = true;

	public bool IhCantStandQualifies = true;

	public bool IhWritheQualifies = true;

	public bool IhForceDropWhenDowned = true;

	public float IhBaseChance = 0.08f;

	public float IhShockAdd = 0.1f;

	public float IhBloodAddPerPct = 0.004f;

	public float IhGunArmAdd = 0.12f;

	public float IhGroundAdd = 0.15f;

	public float IhCowardAdd = 0.2f;

	public float IhCloseM = 6f;

	public float IhCloseAdd = 0.1f;

	public float IhBehindAdd = 0.12f;

	public float IhBraveSub = 0.15f;

	public float IhLoyalSub = 0.12f;

	public float IhAllySub = 0.08f;

	public int IhAllyCap = 4;

	public float IhAllyRadius = 18f;

	public float IhGunOnMikeSub = 0.15f;

	public float IhChanceMin = 0.02f;

	public float IhChanceMax = 0.85f;

	public float IhFakeSurrenderChance = 0.12f;

	public int IhFakeSurrenderMs = 1800;

	public float IhMoraleRadius = 25f;

	public int IhMoraleMs = 20000;

	public float IhMoraleAdd = 0.18f;

	public bool PersistLoose = true;

	public float PersistSpawnM = 120f;

	public int PersistSaveMs = 5000;

	public int PersistSettleMs = 4000;

	public int PersistMax = 8;

	public bool PinEnabled = true;

	public int PinHoldMs = 500;

	public bool PinLogPunches = true;

	public bool PinLogTiming = true;

	public float PinTimingWarnMs = 0.2f;

	public float DazeBaseAdd = 10f;

	public float DazeRefDamage = 15f;

	public float DazeHeavyMult = 1.65f;

	public float DazeLightMult = 0.7f;

	public float DazeHeadMult = 1.5f;

	public float DazeBodyMult = 0.55f;

	public float DazeGroundBonus = 1.35f;

	public float DazeDecayPerSec = 8f;

	public float DazeBloodPerMissing10 = 0.08f;

	public float DazeConcussBonus = 0.4f;

	public float DazeShockMult = 1.25f;

	public float DazeWoundAdd = 0.08f;

	public float DazeExhaustMult = 1.2f;

	public float DazeDrunkMult = 1.3f;

	public float DazeThresholdBase = 100f;

	public float DazeToughBrave = 1.35f;

	public float DazeToughMid = 1f;

	public float DazeToughCoward = 0.55f;

	public float DazeToughHealth = 0.25f;

	public float DazeToughMin = 0.4f;

	public float DazeToughMax = 1.7f;

	public bool PinConcussEnabled = true;

	public bool PinConcussHeadOnly = true;

	public int PinPunchMinGapMs = 250;

	public int PinConcussMinGapMs = 3000;

	public float PinConcussEveryDaze = 45f;

	public float PinConcussKoDaze = 90f;

	public float PinConcussKillDaze = 180f;

	public int PinKeepHealthMin = 80;

	public float PinTalkCoward = 0.35f;

	public float PinTalkMid = 0.7f;

	public float PinTalkBrave = 1.05f;

	public int PinLieChance = 20;

	public int PinPromptHoldMs = 500;

	public string PinPromptAskName = "INPUT_INTERACT_OPTION1";

	public string PinPromptTown = "INPUT_CONTEXT_X";

	public string PinPromptCamp = "INPUT_CONTEXT_B";

	public string PinPromptMen = "INPUT_CONTEXT_A";

	public string PinPromptLetGo = "INPUT_GAME_MENU_CANCEL";

	public string PinPromptTie = "INPUT_INTERACT_LOCKON_ANIMAL";

	public string PinPromptKill = "INPUT_MELEE_GRAPPLE_CHOKE";

	public bool PinClearLassoGround = true;

	public bool BeatEnabled = true;

	public float BeatReachM = 2.5f;

	public float BeatFearBase = 6f;

	public float BeatHeadMult = 1.4f;

	public float BeatBodyMult = 0.8f;

	public float BeatGroundMult = 1.2f;

	public float BeatBloodPerMissing10 = 0.06f;

	public float BeatWoundAdd = 0.05f;

	public float BeatConcussBonus = 0.3f;

	public float BeatShockBonus = 0.25f;

	public float BeatNerveWeight = 1f;

	public float BeatNerveMin = 0.3f;

	public float BeatDiminish = 0.5f;

	public float BeatDiminishFloor = 0.3f;

	public int BeatWoundsCacheMs = 3000;

	public int BeatTerrifiedAt = 60;

	public int BeatBrokenAt = 85;

	public int HeldBusEveryMs = 200;

	public float TalkStayM = 10f;

	public int SurrenderSafetyResetMs = 3000;

	public int SurrenderMaxActiveMs = 90000;

	public bool SurrenderEnabled = true;

	public Keys SurrenderKey = Keys.K;

	public int SurrenderHoldMs = 500;

	public bool SurrenderHold;

	public int SurrenderDebounceMs = 250;

	public int SurrenderFocusGraceMs = 400;

	public bool SurrenderUseControl;

	public int SurrenderStallMs = 20000;

	public float AggroClearRadius = 150f;

	public bool RobTakeValuables = true;

	public string RobValuables = "PROVISION_BRACELET_GOLD,PROVISION_BRACELET_PLATINUM,PROVISION_BRACELET_SILVER,PROVISION_BUCKLE_GOLD,PROVISION_BUCKLE_PLATINUM,PROVISION_BUCKLE_SILVER,PROVISION_EARRING_GOLD,PROVISION_EARRING_PLATINUM,PROVISION_EARRING_SILVER,PROVISION_NECKLACE_GOLD,PROVISION_NECKLACE_PLATINUM,PROVISION_NECKLACE_SILVER,PROVISION_GOLDRING,PROVISION_RING_PLATINUM,PROVISION_RING_SILVER,PROVISION_GOLDTOOTH,PROVISION_GOLDBAR_LARGE,PROVISION_GOLDBAR_SMALL,PROVISION_GOLD_NUGGET,PROVISION_JEWELRYBAG_LG,PROVISION_JEWELRYBAG_SM,PROVISION_POCKET_WATCH_GOLD,PROVISION_POCKET_WATCH_PLATINUM,PROVISION_POCKET_WATCH_SILVER";

	public bool SurrenderMeleeGloat = true;

	public int SurrenderMeleeCeasefireMs = 30000;

	public string SurrenderPromptControl = "INPUT_PHOTO_MODE_EXPOSURE_DOWN";

	public string SurrenderPromptText = "Surrender";

	public float SurrenderRadius = 60f;

	public bool SurrenderAllowMounted = true;

	public bool SurrenderDropWeapon;

	public string SurrenderForceNeutral = "auto";

	public int SurrenderNeutralAfterMs = 1500;

	public int SurrenderDecideMs = 3000;

	public int SurrenderCooldownMs = 5000;

	public int SurrenderNoMercyMs = 20000;

	public int SurrenderGraceMs = 25000;

	// 0.6.139 E-07: after you are released, an aim only breaks the surrender if it starts after AimGraceMs and is held AimHoldMs (a held aim / auto lock-on at the hand-back no longer counts). AimGraceMs=0 and AimHoldMs=0 = 0.6.138
	public int SurrenderAimGraceMs = 4000;

	public int SurrenderAimHoldMs = 700;

	// 0.6.140 E-06: a hostile lawman within this many metres of you when you surrender makes it a law surrender (arrest, never a robbery). 0 = 0.6.139
	public float SurrenderLawNearM = 30f;

	// 0.6.141 E-04: while you have surrendered to the law, press BribeKey to pay them off (price = max(BribeMinDollars, BribePct % of your cash)); they let you go. Bribe=false = 0.6.140
	public bool SurrenderBribe = true;

	public Keys SurrenderBribeKey = Keys.N;

	public int SurrenderBribeMinDollars = 20;

	public int SurrenderBribePct = 30;

	public float SurrenderBreakRunSpeed = 3.2f;

	public int SurrenderRobWeight = 50;

	public int SurrenderBeatWeight = 30;

	public int SurrenderExecuteWeight = 8;

	public int SurrenderLawArrestWeight = 85;

	public int SurrenderLawBeatWeight = 10;

	public int SurrenderLawExecuteWeight = 3;

	public int SurrenderGreedyRobBonus = 40;

	public int SurrenderHotheadBeatBonus = 25;

	public int SurrenderHotheadExecuteBonus = 8;

	public int SurrenderColdExecuteBonus = 12;

	public int SurrenderProudBeatBonus = 20;

	public int SurrenderCowardRobBonus = 20;

	public int SurrenderLoyalKilledBonus = 15;

	public int SurrenderGrudgeLine = 60;

	public int SurrenderGrudgeExecuteBonus = 40;

	public int SurrenderKilledManExecuteBonus = 15;

	public int SurrenderKilledMenCap = 5;

	public int SurrenderBrokeBeforeExecuteBonus = 30;

	public int SurrenderRobPercent = 60;

	public int SurrenderRobMinCents = 100;

	public int SurrenderRobMaxCents = 20000;

	public int SurrenderBeatMeleeMs = 3500;

	public int SurrenderBeatKoMs = 9000;

	public int SurrenderBeatDamage = 60;

	public int SurrenderBeatMinHealth = 200;

	public bool SurrenderBeatFade = true;

	public int SurrenderArrestStartMs = 8000;

	public string SurrenderArrestFallback = "fine";

	public int SurrenderFineMinCents = 500;

	public int SurrenderFineMaxCents = 10000;

	// 0.6.150: arrest = fine from your cash, jail hours for what you can't pay, bounty settled, wounds kept.
	public bool ArrestJail06150 = true;

	public bool AssessSideFix06151 = true;

	public bool DownedCeasefireSync06152 = true;

	public bool RunBreakGrace06153 = true;

	public bool LawCrewBrave06154 = true;

	public bool ArrestKeepsWounds06150 = true;

	public int JailBaseHours06150 = 6;

	public int JailDollarsPerHour06150 = 10;

	public int SurrenderExecuteDelayMs = 2000;

	public bool WcEnabled = true;

	public int WcCacheMs = 500;

	public float WcBloodPerPct = 0.012f;

	public float WcShockStep = 0.08f;

	public float WcShock2 = 15f;

	public float WcShock3 = 30f;

	public float WcShock4 = 45f;

	public float WcOrgan = 0.25f;

	public float WcArtery = 0.2f;

	public float WcFracture = 0.15f;

	public float WcLimb = 0.08f;

	public float WcLegExtra = 0.05f;

	public float WcConcussion = 0.1f;

	public float WcCantStand = 0.4f;

	public float WcDown = 0.3f;

	public float WcTreatedMult = 0.6f;

	public bool HurtHIsWounds = true;

	public float HurtBloodLossPct = 3f;

	public string HurtAltControl = "INPUT_VEH_HEADLIGHT";

	public int CarryKoRetryMs = 3000;

	public bool HoldWalkGuard = true;

	public float HoldWalkSpeed = 0.35f;

	public int HoldWalkRelockMs = 1200;

	public int FrozenAimGraceMs = 6000;

	public int ApiReleaseNoHoldupMs = 8000;

	private static int Vk(string name)
	{
		if (string.IsNullOrWhiteSpace(name) || name.Trim().Equals("None", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}
		if (!Enum.TryParse<Keys>(name.Trim(), ignoreCase: true, out var i))
		{
			return 0;
		}
		return (int)i;
	}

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
						string text3 = text2.Substring(0, num).Trim();
						string text4 = text2.Substring(num + 1);
						int num2 = text4.IndexOf(" ;", StringComparison.Ordinal);
						if (num2 >= 0)
						{
							text4 = text4.Substring(0, num2);
						}
						config._v[text + "." + text3] = text4.Trim();
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("Config read failed: " + ex.Message);
		}
		config.Apply();
		TryReadDragForciblyInput(config, path);
		return config;
	}

	private static void TryReadDragForciblyInput(Config config, string hostageIniPath)
	{
		try
		{
			string dir = System.IO.Path.GetDirectoryName(hostageIniPath);
			if (string.IsNullOrEmpty(dir))
			{
				return;
			}
			string gameRoot = System.IO.Path.GetDirectoryName(dir);
			string df = null;
			string[] candidates = new string[2]
			{
				System.IO.Path.Combine(dir, "DragForcibly.ini"),
				string.IsNullOrEmpty(gameRoot) ? null : System.IO.Path.Combine(gameRoot, "DragForcibly.ini")
			};
			for (int i = 0; i < candidates.Length; i++)
			{
				if (!string.IsNullOrEmpty(candidates[i]) && File.Exists(candidates[i]))
				{
					df = candidates[i];
					break;
				}
			}
			if (df == null)
			{
				return;
			}
			string[] array = File.ReadAllLines(df);
			for (int j = 0; j < array.Length; j++)
			{
				string line = array[j].Trim();
				int eq = line.IndexOf('=');
				if (eq > 0 && line.Substring(0, eq).Trim().Equals("DragForciblyInput", StringComparison.OrdinalIgnoreCase))
				{
					string val = line.Substring(eq + 1).Trim();
					int cut = val.IndexOf(" ;", StringComparison.Ordinal);
					if (cut >= 0)
					{
						val = val.Substring(0, cut).Trim();
					}
					if (val.Length > 0)
					{
						config.DragForciblyInput = val;
						Log.Info("Grab: using DragForcibly.ini input " + val);
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("DragForcibly.ini: " + ex.Message);
		}
	}

	private void Apply()
	{
		Enabled = B("General", "Enabled", Enabled);
		MaxHostagesRules.RaiseCeiling = B("Hostage", "RaiseCeiling", d: true);
		int? hSec = null;
		int? gSec = null;
		if (_v.TryGetValue("Hostage.MaxHostages", out var hs) && int.TryParse(hs, NumberStyles.Integer, CultureInfo.InvariantCulture, out var hv))
		{
			hSec = hv;
		}
		if (_v.TryGetValue("General.MaxHostages", out var gs) && int.TryParse(gs, NumberStyles.Integer, CultureInfo.InvariantCulture, out var gv))
		{
			gSec = gv;
		}
		MaxHostages = MaxHostagesRules.Resolve(hSec, gSec);
		LogicIntervalMs = Math.Max(100, I("General", "LogicIntervalMs", LogicIntervalMs));
		AllyScanIntervalMs = Math.Max(1000, I("General", "AllyScanIntervalMs", AllyScanIntervalMs));
		BlockNewCapturesDuringMissions = B("General", "BlockNewCapturesDuringMissions", BlockNewCapturesDuringMissions);
		ReleaseAllOnPlayerDeath = B("General", "ReleaseAllOnPlayerDeath", ReleaseAllOnPlayerDeath);
		MaxErrorsBeforeKill = I("General", "MaxErrorsBeforeKill", MaxErrorsBeforeKill);
		DebugLog = B("General", "DebugLog", DebugLog);
		ShowHints = B("General", "ShowHints", ShowHints);
		UsePrompts = B("Controls", "UsePrompts", UsePrompts);
		PromptControl = S("Controls", "PromptControl", PromptControl);
		PromptFallbackControl = S("Controls", "PromptFallbackControl", PromptFallbackControl);
		CaptureHoldMs = Clamp(I("Controls", "CaptureHoldMs", CaptureHoldMs), 100, 5000);
		OrdersHoldMs = Clamp(I("Controls", "OrdersHoldMs", OrdersHoldMs), 100, 5000);
		OrderNextControl = S("Controls", "OrderNextControl", OrderNextControl);
		OrderPrevControl = S("Controls", "OrderPrevControl", OrderPrevControl);
		OrderNextControlAlt = S("Controls", "OrderNextControlAlt", OrderNextControlAlt);
		OrderPrevControlAlt = S("Controls", "OrderPrevControlAlt", OrderPrevControlAlt);
		OrderNextKeyVk = Vk(S("Controls", "OrderNextKey", "OemCloseBrackets"));
		OrderPrevKeyVk = Vk(S("Controls", "OrderPrevKey", "OemOpenBrackets"));
		OrdersRadius = F("Controls", "OrdersRadius", OrdersRadius);
		OrderListTimeoutMs = Math.Max(2000, I("Controls", "OrderListTimeoutMs", OrderListTimeoutMs));
		HideWhenGameUsesControl = B("Controls", "HideWhenGameUsesControl", HideWhenGameUsesControl);
		AttachToLockonPrompts = B("Controls", "AttachToLockonPrompts", AttachToLockonPrompts);
		PromptScanIntervalMs = Clamp(I("Controls", "PromptScanIntervalMs", PromptScanIntervalMs), 50, 1000);
		NearbyScanIntervalMs = Clamp(I("Controls", "NearbyScanIntervalMs", NearbyScanIntervalMs), 250, 5000);
		KillSwitchCombo = Combo("Controls", "KillSwitch", KillSwitchCombo);
		TestCircleCombo = Combo("Controls", "TestCircleKey", TestCircleCombo);
		HoldUpEnabled = B("HoldUp", "Enabled", HoldUpEnabled);
		HoldUpControl = S("HoldUp", "HoldUpControl", HoldUpControl);
		GateVanillaControl = B("HoldUp", "GateVanillaControl", GateVanillaControl);
		OptionControl = S("HoldUp", "OptionControl", OptionControl);
		FreezeOnAim = B("HoldUp", "FreezeOnAim", FreezeOnAim);
		AcquireIntervalMs = Clamp(I("HoldUp", "AcquireIntervalMs", AcquireIntervalMs), 50, 1000);
		AimGraceMs = Clamp(I("HoldUp", "AimGraceMs", AimGraceMs), 0, 5000);
		ResolveMemoryMs = Clamp(I("HoldUp", "ResolveMemoryMs", ResolveMemoryMs), 0, 120000);
		ScanIntervalMs = Clamp(I("HoldUp", "ScanIntervalMs", ScanIntervalMs), 500, 5000);
		ShowMeter = B("HoldUp", "ShowMeter", ShowMeter);
		MeterX = F("HoldUp", "MeterX", MeterX);
		MeterY = F("HoldUp", "MeterY", MeterY);
		MeterScale = F("HoldUp", "MeterScale", MeterScale);
		MeterText = B("HoldUp", "MeterText", MeterText);
		InterrogateCircle = B("Nemesis", "InterrogateCircle", InterrogateCircle);
		HideInterrogateWhenNemesisShows = B("Nemesis", "HideInterrogateWhenNemesisShows", HideInterrogateWhenNemesisShows);
		NemesisInterrogateKey = S("Nemesis", "InterrogateKey", NemesisInterrogateKey);
		InterrogateRetryMs = Clamp(I("Nemesis", "InterrogateRetryMs", InterrogateRetryMs), 0, 5000);
		PromptTextFallbackMs = Clamp(I("Controls", "PromptTextFallbackMs", PromptTextFallbackMs), 0, 10000);
		ShowOptionText = B("HoldUp", "ShowOptionText", ShowOptionText);
		SurrenderKeepMs = Clamp(I("HoldUp", "SurrenderKeepMs", SurrenderKeepMs), 5000, 600000);
		HideForNemesisUi = B("Controls", "HideForNemesisUi", HideForNemesisUi);
		NemesisUiGraceMs = Clamp(I("Controls", "NemesisUiGraceMs", NemesisUiGraceMs), 0, 5000);
		NemesisUi.GraceMs = NemesisUiGraceMs;
		SurrenderKeepScale = Math.Max(0.1f, F("HoldUp", "SurrenderKeepScale", SurrenderKeepScale));
		SurrenderFearScale = Math.Max(0f, F("HoldUp", "SurrenderFearScale", SurrenderFearScale));
		SurrenderNerveScale = Math.Max(0f, Math.Min(0.95f, F("HoldUp", "SurrenderNerveScale", SurrenderNerveScale)));
		SurrenderWarnFrac = Math.Max(0.1f, Math.Min(0.98f, F("HoldUp", "SurrenderWarnFrac", SurrenderWarnFrac)));
		SurrenderKeepMinMs = Math.Max(5000, I("HoldUp", "SurrenderKeepMinMs", SurrenderKeepMinMs));
		HeldCoverGraceMs = Math.Max(0, I("HoldUp", "HeldCoverGraceMs", HeldCoverGraceMs));
		SurrenderLeaveDistance = F("HoldUp", "SurrenderLeaveDistance", SurrenderLeaveDistance);
		HoldUpEnemyLapseM = Math.Max(1f, Math.Min(40f, F("HoldUp", "EnemyLapseM", HoldUpEnemyLapseM)));
		HoldUpEnemyLapseAggro = B("HoldUp", "EnemyLapseAggro", HoldUpEnemyLapseAggro);
		CivilianMs = Clamp(I("Resistance", "CivilianMs", CivilianMs), 0, 60000);
		ArmedMs = Clamp(I("Resistance", "ArmedMs", ArmedMs), 0, 60000);
		EnemyMs = Clamp(I("Resistance", "EnemyMs", EnemyMs), 0, 60000);
		LawmanMs = Clamp(I("Resistance", "LawmanMs", LawmanMs), 0, 60000);
		CourageMsPerRank = Clamp(I("Resistance", "CourageMsPerRank", CourageMsPerRank), 0, 5000);
		HealthFloor = F("Resistance", "HealthFloor", HealthFloor);
		ResAllyRadius = F("Resistance", "AllyRadius", ResAllyRadius);
		AllyMs = Clamp(I("Resistance", "AllyMs", AllyMs), 0, 30000);
		MaxAllies = Clamp(I("Resistance", "MaxAllies", MaxAllies), 0, 10);
		FreshKillSeconds = Clamp(I("Resistance", "FreshKillSeconds", FreshKillSeconds), 0, 300);
		FreshKillRadius = F("Resistance", "FreshKillRadius", FreshKillRadius);
		FreshKillFactor = F("Resistance", "FreshKillFactor", FreshKillFactor);
		HeadAimFactor = F("Resistance", "HeadAimFactor", HeadAimFactor);
		HeadAimRadius = F("Resistance", "HeadAimRadius", HeadAimRadius);
		CloseDistance = F("Resistance", "CloseDistance", CloseDistance);
		CloseFactor = F("Resistance", "CloseFactor", CloseFactor);
		FarAimDistance = F("Resistance", "FarDistance", FarAimDistance);
		FarAimFactor = F("Resistance", "FarFactor", FarAimFactor);
		DemandFactor = F("Resistance", "DemandFactor", DemandFactor);
		EInstantCivilian = B("Resistance", "EInstantCivilian", EInstantCivilian);
		EDemandChunk = Math.Max(0f, Math.Min(1f, F("Resistance", "EDemandChunk", EDemandChunk)));
		PassiveAimFactor = Math.Max(0f, Math.Min(2f, F("Resistance", "PassiveAimFactor", PassiveAimFactor)));
		HoldUpPrompt = B("HoldUp", "HoldUpPrompt", HoldUpPrompt);
		RdrfrMode = B("HoldUp", "RdrfrMode", RdrfrMode);
		RdrfrRobControl = S("HoldUp", "RdrfrRobControl", RdrfrRobControl);
		RdrfrMountedControl = S("HoldUp", "RdrfrMountedControl", RdrfrMountedControl);
		RdrfrArmMs = I("HoldUp", "RdrfrArmMs", RdrfrArmMs);
		RdrfrReactMinMs = I("HoldUp", "RdrfrReactMinMs", RdrfrReactMinMs);
		RdrfrReactMaxMs = I("HoldUp", "RdrfrReactMaxMs", RdrfrReactMaxMs);
		RdrfrSpeech = B("HoldUp", "RdrfrSpeech", RdrfrSpeech);
		RdrfrScaredFace = B("HoldUp", "RdrfrScaredFace", RdrfrScaredFace);
		RdrfrArrestAnim = B("HoldUp", "RdrfrArrestAnim", RdrfrArrestAnim);
		RdrfrRerollOnPress = B("HoldUp", "RdrfrRerollOnPress", RdrfrRerollOnPress);
		HoldUpEKey = B("HoldUp", "HoldUpEKey", HoldUpEKey);
		ApproachLogic = B("Approach", "Enabled", ApproachLogic);
		BehindAngle = F("Approach", "BehindAngle", BehindAngle);
		FrontAngle = F("Approach", "FrontAngle", FrontAngle);
		BehindSurrenderDistance = F("Approach", "BehindSurrenderDistance", BehindSurrenderDistance);
		BehindFactor = F("Approach", "BehindFactor", BehindFactor);
		DrawRoll = B("Approach", "DrawRoll", DrawRoll);
		DrawBaseChance = F("Approach", "DrawBaseChance", DrawBaseChance);
		DrawBraveBonus = F("Approach", "DrawBraveBonus", DrawBraveBonus);
		DrawHotheadBonus = F("Approach", "DrawHotheadBonus", DrawHotheadBonus);
		DrawCourageBonus = F("Approach", "DrawCourageBonus", DrawCourageBonus);
		DrawLawEnemyBonus = F("Approach", "DrawLawEnemyBonus", DrawLawEnemyBonus);
		DrawFarBonus = F("Approach", "DrawFarBonus", DrawFarBonus);
		DrawFarDistance = F("Approach", "DrawFarDistance", DrawFarDistance);
		DrawHeadAimFactor = F("Approach", "DrawHeadAimFactor", DrawHeadAimFactor);
		DrawMaxChance = F("Approach", "DrawMaxChance", DrawMaxChance);
		DrawDelayMinMs = I("Approach", "DrawDelayMinMs", DrawDelayMinMs);
		DrawDelayMaxMs = I("Approach", "DrawDelayMaxMs", DrawDelayMaxMs);
		MeleeFactor = F("Resistance", "MeleeFactor", MeleeFactor);
		InCombatFactor = F("Resistance", "InCombatFactor", InCombatFactor);
		CowardFactor = F("Resistance", "CowardFactor", CowardFactor);
		LoyalFactor = F("Resistance", "LoyalFactor", LoyalFactor);
		HotheadFactor = F("Resistance", "HotheadFactor", HotheadFactor);
		UseNemesis = B("Resistance", "UseNemesis", UseNemesis);
		NemesisDir = S("Resistance", "NemesisDir", NemesisDir);
		NemesisPollMs = Clamp(I("Resistance", "NemesisPollMs", NemesisPollMs), 1000, 60000);
		NemesisPrintMaxGameMin = Clamp(I("Resistance", "NemesisPrintMaxGameMin", NemesisPrintMaxGameMin), 1, 1000000);
		UseLiveMotivation = B("Resistance", "UseLiveMotivation", UseLiveMotivation);
		MotivationForStrangers = B("Resistance", "MotivationForStrangers", MotivationForStrangers);
		GameCourageWithNemesis = B("Resistance", "GameCourageWithNemesis", GameCourageWithNemesis);
		ProudFactor = F("Resistance", "ProudFactor", ProudFactor);
		ColdFactor = F("Resistance", "ColdFactor", ColdFactor);
		GreedyFactor = F("Resistance", "GreedyFactor", GreedyFactor);
		DrifterFactor = F("Resistance", "DrifterFactor", DrifterFactor);
		FearWeight = F("Resistance", "FearWeight", FearWeight);
		BraveryWeight = F("Resistance", "BraveryWeight", BraveryWeight);
		AngerWeight = F("Resistance", "AngerWeight", AngerWeight);
		NemesisMinFactor = F("Resistance", "NemesisMinFactor", NemesisMinFactor);
		NemesisMaxFactor = F("Resistance", "NemesisMaxFactor", NemesisMaxFactor);
		CivilianNemesisMaxFactor = F("Resistance", "CivilianNemesisMaxFactor", CivilianNemesisMaxFactor);
		FearPressureAt = Clamp(I("Resistance", "FearPressureAt", FearPressureAt), 0, 101);
		FearBreaksAt = Clamp(I("Resistance", "FearBreaksAt", FearBreaksAt), 0, 101);
		AngerDrawAt = Clamp(I("Resistance", "AngerDrawAt", AngerDrawAt), 0, 101);
		BraveryDrawAt = Clamp(I("Resistance", "BraveryDrawAt", BraveryDrawAt), 0, 101);
		HotheadRefuseFactor = F("Resistance", "HotheadRefuseFactor", HotheadRefuseFactor);
		CowardsFlee = B("Resistance", "CowardsFlee", CowardsFlee);
		CowardsBeg = B("Resistance", "CowardsBeg", CowardsBeg);
		RefuseEnabled = B("Resistance", "RefuseEnabled", RefuseEnabled);
		RefuseAllies = Clamp(I("Resistance", "RefuseAllies", RefuseAllies), 1, 10);
		RefuseHealth = F("Resistance", "RefuseHealth", RefuseHealth);
		RefuseAfterMs = Clamp(I("Resistance", "RefuseAfterMs", RefuseAfterMs), 0, 20000);
		LawWoundedHealth = F("Resistance", "LawWoundedHealth", LawWoundedHealth);
		EnemyWoundedHealth = F("Resistance", "EnemyWoundedHealth", EnemyWoundedHealth);
		ArmedInHandFactor = F("Resistance", "ArmedInHandFactor", ArmedInHandFactor);
		CivilianArmedInHandFactor = F("Resistance", "CivilianArmedInHandFactor", CivilianArmedInHandFactor);
		ArmedClassInHandFactor = F("Resistance", "ArmedClassInHandFactor", ArmedClassInHandFactor);
		EnemyArmedInHandFactor = F("Resistance", "EnemyArmedInHandFactor", EnemyArmedInHandFactor);
		LawArmedInHandFactor = F("Resistance", "LawArmedInHandFactor", LawArmedInHandFactor);
		ArmedRequirePressure = B("Resistance", "ArmedRequirePressure", ArmedRequirePressure);
		ArmedMinPressure = Clamp(I("Resistance", "ArmedMinPressure", ArmedMinPressure), 1, 6);
		ArmedClassMinPressure = Clamp(I("Resistance", "ArmedClassMinPressure", ArmedClassMinPressure), 1, 6);
		EnemyMinPressure = Clamp(I("Resistance", "EnemyMinPressure", EnemyMinPressure), 1, 6);
		LawMinPressure = Clamp(I("Resistance", "LawMinPressure", LawMinPressure), 1, 6);
		ArmedPressureHealth = F("Resistance", "ArmedPressureHealth", ArmedPressureHealth);
		ArmedMinAimMs = Clamp(I("Resistance", "ArmedMinAimMs", ArmedMinAimMs), 0, 30000);
		SurroundPressure = B("Resistance", "SurroundPressure", SurroundPressure);
		AlliesOutnumberedIgnored = B("Resistance", "AlliesOutnumberedIgnored", AlliesOutnumberedIgnored);
		OutnumberRatio = Clamp(I("Resistance", "OutnumberRatio", OutnumberRatio), 1, 10);
		SurroundNear = Clamp(I("Resistance", "SurroundNear", SurroundNear), 1, 50);
		SurroundMid = Clamp(I("Resistance", "SurroundMid", SurroundMid), 1, 50);
		SurroundFull = Clamp(I("Resistance", "SurroundFull", SurroundFull), 1, 50);
		SurroundRangeM = F("Resistance", "SurroundRangeM", 50f);
		if (SurroundRangeM < 1f)
		{
			SurroundRangeM = 1f;
		}
		if (SurroundRangeM > 80f)
		{
			SurroundRangeM = 80f;
		}
		FarPressure = B("Resistance", "FarPressure", d: true);
		if (!FarPressure)
		{
			SurroundRangeM = 20f;
		}
		LoadPersonality();
		LoadFlee();
		LoadUnarmed();
		LoadUnarmedWeights();
		LoadGritLog();
		LoadGritOdds();
		LoadHogRetry();
		LoadStayPut();
		LoadArrestSnap();
		LoadAnimLog();
		LoadEscortLetGo();
		LoadAnimWatch();
		LoadDownedOverride();
		LoadReArm();
		AlliesHealthyHealth = F("Resistance", "AlliesHealthyHealth", AlliesHealthyHealth);
		SurroundAimNearMs = Clamp(I("Resistance", "SurroundAimNearMs", SurroundAimNearMs), 0, 30000);
		SurroundAimMidMs = Clamp(I("Resistance", "SurroundAimMidMs", SurroundAimMidMs), 0, 30000);
		SurroundAimFullMs = Clamp(I("Resistance", "SurroundAimFullMs", SurroundAimFullMs), 0, 30000);
		SurroundFearSkipAt = Clamp(I("Resistance", "SurroundFearSkipAt", SurroundFearSkipAt), 0, 50);
		ExcludeTestRiders = B("Resistance", "ExcludeTestRiders", ExcludeTestRiders);
		CrewDropCore.Enabled = B("CrewDrop", "Enabled", d: true);
		CrewDropCore.FarRange = B("CrewDrop", "FarRange", d: true);
		CrewDropCore.RangeM = CrewDropCore.Effective(CrewDropCore.FarRange, F("CrewDrop", "RangeM", 30f));
		ArmedRefuseEnabled = B("Resistance", "ArmedRefuseEnabled", ArmedRefuseEnabled);
		ArmedRefuseAfterMs = Clamp(I("Resistance", "ArmedRefuseAfterMs", ArmedRefuseAfterMs), 0, 20000);
		CivilianArmedRefuseAfterMs = Clamp(I("Resistance", "CivilianArmedRefuseAfterMs", CivilianArmedRefuseAfterMs), 0, 20000);
		DropWeaponOnSurrender = B("Resistance", "DropWeaponOnSurrender", DropWeaponOnSurrender);
		EndHoldUpWhenDown = B("Resistance", "EndHoldUpWhenDown", EndHoldUpWhenDown);
		BlockArmedCapture = B("Resistance", "BlockArmedCapture", BlockArmedCapture);
		UseCirclePrompts = B("Controls", "UseCirclePrompts", UseCirclePrompts);
		PromptTieControl = S("Controls", "PromptTieControl", PromptTieControl);
		PromptDisarmControl = S("Controls", "PromptDisarmControl", PromptDisarmControl);
		PromptCutRopeControl = S("Controls", "PromptCutRopeControl", PromptCutRopeControl);
		PromptGrabControl = S("Controls", "PromptGrabControl", PromptGrabControl);
		PromptFollowControl = S("Controls", "PromptFollowControl", PromptFollowControl);
		PromptStopControl = S("Controls", "PromptStopControl", PromptStopControl);
		PromptLieControl = S("Controls", "PromptLieControl", PromptLieControl);
		PromptHorseControl = S("Controls", "PromptHorseControl", PromptHorseControl);
		PromptLetGoControl = S("Controls", "PromptLetGoControl", PromptLetGoControl);
		PromptPage2Controls = S("Controls", "PromptPage2Controls", PromptPage2Controls);
		VanillaHoldTiming = B("Controls", "VanillaHoldTiming", VanillaHoldTiming);
		HoldTimingType = S("Controls", "HoldTimingType", HoldTimingType);
		HoldFallbackMs = Clamp(I("Controls", "HoldFallbackMs", HoldFallbackMs), 300, 5000);
		CirclesUnderLockOn = B("Controls", "CirclesUnderLockOn", CirclesUnderLockOn);
		CarrySafeActivateGroup = B("Controls", "CarrySafeActivateGroup", CarrySafeActivateGroup);
		BodyStackYieldPickUp = B("Controls", "BodyStackYieldPickUp", BodyStackYieldPickUp);
		GPromptTextFallback = B("Controls", "GPromptTextFallback", GPromptTextFallback);
		PromptStyle = S("Controls", "PromptStyle", PromptStyle).Trim().ToLowerInvariant();
		PromptPlacement = S("Controls", "PromptPlacement", PromptPlacement).Trim().ToLowerInvariant();
		PromptCheckMs = Clamp(I("Controls", "PromptCheckMs", PromptCheckMs), 100, 5000);
		PromptPageControl = S("Controls", "PromptPageControl", PromptPageControl);
		PromptShooControl = S("Controls", "PromptShooControl", PromptShooControl);
		PromptMoreControl = S("Controls", "PromptMoreControl", PromptMoreControl);
		PromptRobControl = S("Controls", "PromptRobControl", PromptRobControl);
		PromptPickupControl = S("Controls", "PromptPickupControl", PromptPickupControl);
		PromptInterrogateControl = S("Controls", "PromptInterrogateControl", PromptInterrogateControl);
		PromptBodyRobControl = S("Controls", "PromptBodyRobControl", PromptBodyRobControl);
		PromptGrappleShootControl = S("Controls", "PromptGrappleShootControl", PromptGrappleShootControl);
		CuffsEnabled = B("Cuffs", "CuffsEnabled", CuffsEnabled);
		StartingCuffs = Clamp(I("Cuffs", "StartingCuffs", StartingCuffs), 0, 99);
		PromptCuffControl = S("Cuffs", "PromptCuffControl", PromptCuffControl);
		PromptTakeCuffsControl = S("Cuffs", "PromptTakeCuffsControl", PromptTakeCuffsControl);
		CuffHoldMs = Clamp(I("Cuffs", "CuffHoldMs", CuffHoldMs), 100, 5000);
		UseNativeCuffOnly = B("Cuffs", "UseNativeCuffOnly", UseNativeCuffOnly);
		CuffPropModel = S("Cuffs", "PropModel", CuffPropModel);
		CuffPropFallback = S("Cuffs", "PropModelFallback", CuffPropFallback);
		CuffAttachMode = S("Cuffs", "AttachMode", CuffAttachMode).Trim().ToLowerInvariant();
		CuffBone = S("Cuffs", "Bone", CuffBone);
		CuffX = F("Cuffs", "OffsetX", CuffX);
		CuffY = F("Cuffs", "OffsetY", CuffY);
		CuffZ = F("Cuffs", "OffsetZ", CuffZ);
		CuffRotX = F("Cuffs", "RotX", CuffRotX);
		CuffRotY = F("Cuffs", "RotY", CuffRotY);
		CuffRotZ = F("Cuffs", "RotZ", CuffRotZ);
		CuffSetInCustodyFlag = B("Cuffs", "SetInCustodyFlag", CuffSetInCustodyFlag);
		CuffedCanRun = B("Cuffs", "CuffedCanRun", CuffedCanRun);
		CuffRunTempers = S("Cuffs", "RunTempers", CuffRunTempers);
		CuffRunChancePercent = Clamp(I("Cuffs", "RunChancePercent", CuffRunChancePercent), 0, 100);
		CuffRunMoveRatio = Math.Max(0.5f, Math.Min(3f, F("Cuffs", "RunMoveRatio", CuffRunMoveRatio)));
		LootCuffsFromLaw = B("Cuffs", "LootFromLawmen", LootCuffsFromLaw);
		LawCuffChancePercent = Clamp(I("Cuffs", "LawmanCarriesCuffsPercent", LawCuffChancePercent), 0, 100);
		CuffLootRadius = Math.Max(1f, Math.Min(6f, F("Cuffs", "LootRadius", CuffLootRadius)));
		CuffDistance = Math.Max(1f, Math.Min(8f, F("Cuffs", "CuffDistance", CuffDistance)));
		StandUpUninjured = B("HoldUp", "StandUpUninjured", StandUpUninjured);
		StandUpAfterMs = Clamp(I("HoldUp", "StandUpAfterMs", StandUpAfterMs), 300, 30000);
		StuckGetUpMs = Clamp(I("HoldUp", "StuckGetUpMs", StuckGetUpMs), 500, 20000);
		FallRecoverWaitMs = Clamp(I("Restraint", "FallRecoverWaitMs", FallRecoverWaitMs), 200, 10000);
		LegacyLayout = S("Controls", "LegacyLayout", LegacyLayout).Trim().ToLowerInvariant();
		CycleControl = S("Controls", "CycleControl", CycleControl).Trim();
		DirectGrabKey = B("Controls", "DirectGrabKey", DirectGrabKey);
		DirectGrabAlsoContextY = B("Controls", "DirectGrabAlsoContextY", DirectGrabAlsoContextY);
		CycleHoldMs = Clamp(I("Controls", "CycleHoldMs", CycleHoldMs), 250, 5000);
		CycleTapMs = Clamp(I("Controls", "CycleTapMs", CycleTapMs), 80, 1000);
		BlockMeleeOnShootPrompt = B("Controls", "BlockMeleeOnShootPrompt", BlockMeleeOnShootPrompt);
		CuffTuneKeys = B("Cuffs", "TuneKeys", CuffTuneKeys);
		GetUpGuard = B("HoldUp", "GetUpGuard", GetUpGuard);
		GetUpAfterMs = Clamp(I("HoldUp", "GetUpAfterMs", GetUpAfterMs), 200, 10000);
		GetUpMovingMaxMs = Clamp(I("HoldUp", "GetUpMovingMaxMs", GetUpMovingMaxMs), 300, 20000);
		GetUpGettingWaitMs = Clamp(I("HoldUp", "GetUpGettingWaitMs", GetUpGettingWaitMs), 300, 20000);
		GetUpGuardAny = B("HoldUp", "GetUpGuardAny", GetUpGuardAny);
		GetUpTries = Clamp(I("HoldUp", "GetUpTries", GetUpTries), 1, 10);
		GetUpWhenWoundsAwake = B("HoldUp", "GetUpWhenWoundsAwake", GetUpWhenWoundsAwake);
		GetUpAwakeSettleMs = Clamp(I("HoldUp", "GetUpAwakeSettleMs", GetUpAwakeSettleMs), 400, 20000);
		TieRopeProp = B("Restraint", "TieRopeProp", TieRopeProp);
		HorizontalWristRope = B("Restraint", "HorizontalWristRope", HorizontalWristRope);
		YieldToWoundsCollapse = B("Restraint", "YieldToWoundsCollapse", YieldToWoundsCollapse);
		WristRopeType = Clamp(I("Restraint", "WristRopeType", WristRopeType), 0, 18);
		WristRopeMinLength = Math.Max(0.05f, Math.Min(1f, F("Restraint", "WristRopeMinLength", WristRopeMinLength)));
		WristRopeMaxLength = Math.Max(WristRopeMinLength, Math.Min(1f, F("Restraint", "WristRopeMaxLength", WristRopeMaxLength)));
		WristRopeModel = S("Restraint", "WristRopeModel", WristRopeModel) ?? "";
		RepairCattleman = B("Disarm", "RepairCattlemanOnce", RepairCattleman);
		EscapeCooldownMs = Clamp(I("Restraint", "EscapeCooldownMs", EscapeCooldownMs), 5000, 600000);
		StandUpMinHealth = Math.Max(0f, Math.Min(1f, F("HoldUp", "StandUpMinHealth", StandUpMinHealth)));
		LawModels = S("Cuffs", "LawModels", LawModels);
		CuffsFromBodies = B("Cuffs", "TakeBackFromBodies", CuffsFromBodies);
		CuffSaveDir = S("Cuffs", "SaveDir", CuffSaveDir);
		LawRelGroups = S("Resistance", "LawRelGroups", LawRelGroups);
		CivRelGroups = S("Resistance", "CivRelGroups", CivRelGroups);
		CaptureKey = K("Keys", "Capture", CaptureKey);
		MenuKey = K("Keys", "Menu", MenuKey);
		MenuUp = K("Keys", "MenuUp", MenuUp);
		MenuDown = K("Keys", "MenuDown", MenuDown);
		MenuSelect = K("Keys", "MenuSelect", MenuSelect);
		MenuBack = K("Keys", "MenuBack", MenuBack);
		MenuPrevHostage = K("Keys", "MenuPrevHostage", MenuPrevHostage);
		MenuNextHostage = K("Keys", "MenuNextHostage", MenuNextHostage);
		NumberKeysSelect = B("Keys", "NumberKeysSelect", NumberKeysSelect);
		HoldUpRange = F("Capture", "HoldUpRange", HoldUpRange);
		RequireSurrender = B("Capture", "RequireSurrender", RequireSurrender);
		TieDistance = F("Capture", "TieDistance", TieDistance);
		AutoTieOnApproach = B("Capture", "AutoTieOnApproach", AutoTieOnApproach);
		ProximityCaptureRadius = F("Capture", "ProximityCaptureRadius", ProximityCaptureRadius);
		AllowHogtiedCapture = B("Capture", "AllowHogtiedCapture", AllowHogtiedCapture);
		AllowDownedCapture = B("Capture", "AllowDownedCapture", AllowDownedCapture);
		DownedAcceptInjuredRagdoll = B("Capture", "DownedAcceptInjuredRagdoll", DownedAcceptInjuredRagdoll);
		PauseWritheBleedout = B("Capture", "PauseWritheBleedout", PauseWritheBleedout);
		DownedHogtieVerifyMs = I("Capture", "DownedHogtieVerifyMs", DownedHogtieVerifyMs);
		HogtieNeverEscapes = B("Capture", "HogtieNeverEscapes", HogtieNeverEscapes);
		TiedMode = S("Restraint", "TiedMode", TiedMode).ToLowerInvariant();
		TiedAnimDict = S("Restraint", "TiedAnimDict", TiedAnimDict);
		TiedAnimName = S("Restraint", "TiedAnimName", TiedAnimName);
		TiedAnimDictFallback = S("Restraint", "TiedAnimDictFallback", TiedAnimDictFallback);
		TiedAnimNameFallback = S("Restraint", "TiedAnimNameFallback", TiedAnimNameFallback);
		TiedAnimFlags = I("Restraint", "TiedAnimFlags", TiedAnimFlags);
		TiedAnimFilter = S("Restraint", "TiedAnimFilter", TiedAnimFilter);
		KneelDict = S("Restraint", "KneelDict", KneelDict);
		KneelAnim = S("Restraint", "KneelAnim", KneelAnim);
		SitDict = S("Restraint", "SitDict", SitDict);
		SitAnim = S("Restraint", "SitAnim", SitAnim);
		FollowDistance = F("Restraint", "FollowDistance", FollowDistance);
		WalkAheadDistance = F("Restraint", "WalkAheadDistance", WalkAheadDistance);
		WalkAheadLook = F("Restraint", "WalkAheadLook", WalkAheadLook);
		WalkAheadWait = F("Restraint", "WalkAheadWait", WalkAheadWait);
		WalkAheadMinPlayerSpeed = F("Restraint", "WalkAheadMinPlayerSpeed", WalkAheadMinPlayerSpeed);
		WalkAheadRetargetMs = Math.Max(100, I("Restraint", "WalkAheadRetargetMs", WalkAheadRetargetMs));
		HorseMaxDistance = F("Restraint", "HorseMaxDistance", HorseMaxDistance);
		MountWarpMs = I("Restraint", "MountWarpMs", MountWarpMs);
		MountSeat = I("Restraint", "MountSeat", MountSeat);
		EscapeEnabled = B("Escape", "Enabled", EscapeEnabled);
		LookAwayAngle = F("Escape", "LookAwayAngle", LookAwayAngle);
		LookAwaySeconds = F("Escape", "LookAwaySeconds", LookAwaySeconds);
		FarDistance = F("Escape", "FarDistance", FarDistance);
		FarSeconds = F("Escape", "FarSeconds", FarSeconds);
		AlliesTriggerEscape = B("Escape", "AlliesTriggerEscape", AlliesTriggerEscape);
		AllyRadius = F("Escape", "AllyRadius", AllyRadius);
		AllyMustBeArmed = B("Escape", "AllyMustBeArmed", AllyMustBeArmed);
		AllySeconds = F("Escape", "AllySeconds", AllySeconds);
		EscapeChancePercent = Math.Max(0, Math.Min(100, I("Escape", "EscapeChancePercent", EscapeChancePercent)));
		EscapeLostDistance = F("Escape", "LostDistance", EscapeLostDistance);
		RecaptureAimSeconds = F("Escape", "RecaptureAimSeconds", RecaptureAimSeconds);
		EscapeSafeDistance = F("Escape", "SafeDistance", EscapeSafeDistance);
		EscapeMaxMoveBlend = Math.Max(0.5f, Math.Min(3f, F("Escape", "MaxMoveBlend", EscapeMaxMoveBlend)));
		UseFreeAimNative = B("HoldUp", "UseFreeAimNative", UseFreeAimNative);
		BlockRobRadius = F("Restraint", "BlockRobRadius", BlockRobRadius);
		BlockControlsNearHostage = S("Restraint", "BlockControlsNearHostage", BlockControlsNearHostage);
		CaptiveRelToPlayer = Clamp(I("Restraint", "CaptiveRelToPlayer", CaptiveRelToPlayer), 3, 5);
		PlayerRelToCaptive = Clamp(I("Restraint", "PlayerRelToCaptive", PlayerRelToCaptive), 3, 5);
		RearGrappleAttachGraceMs = Clamp(I("Grab", "RearGrappleAttachGraceMs", RearGrappleAttachGraceMs), 0, 5000);
		RearGrappleReattachEveryMs = Clamp(I("Grab", "RearGrappleReattachEveryMs", RearGrappleReattachEveryMs), 50, 2000);
		RearGrappleForwardM = Math.Max(0.2f, Math.Min(1.2f, F("Grab", "RearGrappleForwardM", RearGrappleForwardM)));
		RestraintCheckMs = Math.Max(100, Math.Min(2000, I("Restraint", "RestraintCheckMs", RestraintCheckMs)));
		GetUpAnim = B("Restraint", "GetUpAnim", GetUpAnim);
		GetUpDict = S("Restraint", "GetUpDict", GetUpDict);
		GetUpName = S("Restraint", "GetUpName", GetUpName);
		GetUpDictFallback = S("Restraint", "GetUpDictFallback", GetUpDictFallback);
		GetUpNameFallback = S("Restraint", "GetUpNameFallback", GetUpNameFallback);
		GetUpMs = Math.Max(500, Math.Min(8000, I("Restraint", "GetUpMs", GetUpMs)));
		ArrestAnim = B("Restraint", "ArrestAnim", ArrestAnim);
		ArrestDict = S("Restraint", "ArrestDict", ArrestDict);
		ArrestDictFallback = S("Restraint", "ArrestDictFallback", ArrestDictFallback);
		ArrestClipFormat = S("Restraint", "ArrestClipFormat", ArrestClipFormat);
		ArrestMs = Math.Max(500, Math.Min(8000, I("Restraint", "ArrestMs", ArrestMs)));
		ArrestAlign = S("Restraint", "ArrestAlign", ArrestAlign).ToLowerInvariant();
		TiedOverlayRecheckMs = Math.Max(250, Math.Min(5000, I("Restraint", "TiedOverlayRecheckMs", TiedOverlayRecheckMs)));
		TiedOverlayReapplyMs = Math.Max(1000, Math.Min(60000, I("Restraint", "TiedOverlayReapplyMs", TiedOverlayReapplyMs)));
		TiedOverlayMissesNeeded = Math.Max(1, Math.Min(20, I("Restraint", "TiedOverlayMissesNeeded", TiedOverlayMissesNeeded)));
		TiedOverlayPeriodicRepair = B("Restraint", "TiedOverlayPeriodicRepair", TiedOverlayPeriodicRepair);
		GetUpOverlayDelayMs = Math.Max(300, Math.Min(3000, I("Restraint", "GetUpOverlayDelayMs", GetUpOverlayDelayMs)));
		GetUpOverlayBlendIn = Math.Max(0.5f, Math.Min(8f, F("Restraint", "GetUpOverlayBlendIn", GetUpOverlayBlendIn)));
		RopeProp = B("Restraint", "RopeProp", RopeProp);
		RopePropModel = S("Restraint", "RopePropModel", RopePropModel);
		RopePropBone = S("Restraint", "RopePropBone", RopePropBone);
		RopePropX = F("Restraint", "RopePropX", RopePropX);
		RopePropY = F("Restraint", "RopePropY", RopePropY);
		RopePropZ = F("Restraint", "RopePropZ", RopePropZ);
		RopePropRotX = F("Restraint", "RopePropRotX", RopePropRotX);
		RopePropRotY = F("Restraint", "RopePropRotY", RopePropRotY);
		RopePropRotZ = F("Restraint", "RopePropRotZ", RopePropRotZ);
		FallRecovery = B("Restraint", "FallRecovery", FallRecovery);
		FallMaxRagdollMs = Math.Max(1500, Math.Min(30000, I("Restraint", "FallMaxRagdollMs", FallMaxRagdollMs)));
		FallLyingHeadHeight = F("Restraint", "FallLyingHeadHeight", FallLyingHeadHeight);
		FallGetUpName = S("Restraint", "FallGetUpName", FallGetUpName);
		HorseSearchRadius = F("Restraint", "HorseSearchRadius", HorseSearchRadius);
		MountFallbackMs = Math.Max(1000, Math.Min(30000, I("Restraint", "MountFallbackMs", MountFallbackMs)));
		PlayerHorsePreferDistance = F("Restraint", "PlayerHorsePreferDistance", PlayerHorsePreferDistance);
		MountKeepCuffs = B("Restraint", "MountKeepCuffs", MountKeepCuffs);
		FallKeepCuffs = B("Restraint", "FallKeepCuffs", FallKeepCuffs);
		DeadKeepTied = B("Restraint", "DeadKeepTied", DeadKeepTied);
		DeadRopeSeconds = I("Restraint", "DeadRopeSeconds", DeadRopeSeconds);
		DeadRopeDistance = F("Restraint", "DeadRopeDistance", DeadRopeDistance);
		FallDownedHealth = I("Restraint", "FallDownedHealth", FallDownedHealth);
		FallDownedBlood = F("Restraint", "FallDownedBlood", FallDownedBlood);
		FallDownedRecoverMs = Math.Max(500, I("Restraint", "FallDownedRecoverMs", FallDownedRecoverMs));
		UnhorseKeepDown = B("Unhorse", "KeepDown", UnhorseKeepDown);
		TieYourLassoCompat = B("Compat", "TieYourLasso", TieYourLassoCompat);
		RestrainedNoMelee = B("Restraint", "NoMelee", RestrainedNoMelee);
		ShoveWindowMs = I("HoldUp", "ShoveWindowMs", ShoveWindowMs);
		RobCarryCore.Enabled = B("RobCarry", "Enabled", RobCarryCore.Enabled);
		PromptControls.RobTiedEnabled = B("RobCarry", "RobTiedMen", PromptControls.RobTiedEnabled);
		PromptControls.SkipTakenHostage0146 = B("RobCarry", "TakenShowsPanel", PromptControls.SkipTakenHostage0146);
		HostageScript.SurrenderHoldFire0143 = B("Surrender", "OthersHoldFire", HostageScript.SurrenderHoldFire0143);
		HostageScript.SurrenderNeutralGrace0144 = B("Surrender", "NeutralThroughGrace", HostageScript.SurrenderNeutralGrace0144);
		HostageScript.RespawnCalm0145 = B("Surrender", "RespawnCalm", HostageScript.RespawnCalm0145);
		HostageScript.DisarmToHands0147 = B("Disarm", "ToYourHands", HostageScript.DisarmToHands0147);
		HostageScript.DupToChest0155 = B("Disarm", "DupToChest", HostageScript.DupToChest0155);
		HostageScript.OnMeOnly0160 = B("Disarm", "OnMeOnly", HostageScript.OnMeOnly0160);
		HostageScript.KneelHold0160 = B("Restraint", "KneelHold", HostageScript.KneelHold0160);
		HostageScript.KeepCaptiveBody0160 = B("Restraint", "KeepCaptiveBody", HostageScript.KeepCaptiveBody0160);
		HostageScript.ShowExecute0160 = B("Menu", "ShowExecute", HostageScript.ShowExecute0160);
		HostageScript.ProtectTied0160On = B("Restraint", "ProtectTied", HostageScript.ProtectTied0160On);
		HostageScript.DownNoRearm0160 = B("Flow", "DownNoRearm", HostageScript.DownNoRearm0160);
		HostageScript.Rules0160On = B("Rules", "Enabled", HostageScript.Rules0160On);
		HostageScript.CaptiveBus0160 = B("Owner", "CaptiveBus", HostageScript.CaptiveBus0160);
		HoldUp.RetreatOn = B("Retreat", "Enabled", HoldUp.RetreatOn);
		HoldUp.RetreatLossPct = Math.Max(10, Math.Min(100, I("Retreat", "LossPct", HoldUp.RetreatLossPct)));
		HoldUp.RetreatHardLossPct = Math.Max(10, Math.Min(100, I("Retreat", "HardLossPct", HoldUp.RetreatHardLossPct)));
		HoldUp.RetreatPullAwayM = Math.Max(20f, Math.Min(300f, F("Retreat", "PullAwayM", HoldUp.RetreatPullAwayM)));
		HoldUp.RetreatPullAwaySec = Math.Max(2, Math.Min(60, I("Retreat", "PullAwaySec", HoldUp.RetreatPullAwaySec)));
		HoldUp.RetreatFallBackPct = Math.Max(0, Math.Min(100, I("Retreat", "FallBackPct", HoldUp.RetreatFallBackPct)));
		HoldUp.RetreatHardFallBackPct = Math.Max(0, Math.Min(100, I("Retreat", "HardFallBackPct", HoldUp.RetreatHardFallBackPct)));
		HoldUp.RetreatHelpWounded = B("Retreat", "HelpWounded", HoldUp.RetreatHelpWounded);
		HoldUp.TeamGritOn = B("TeamGrit", "Enabled", HoldUp.TeamGritOn);
		HoldUp.GritBreakAt = Math.Max(0f, Math.Min(90f, F("TeamGrit", "BreakAt", HoldUp.GritBreakAt)));
		HoldUp.GritHardBreakAt = Math.Max(0f, Math.Min(90f, F("TeamGrit", "HardBreakAt", HoldUp.GritHardBreakAt)));
		HoldUp.GritCrewBreaks = B("TeamGrit", "CrewBreaks", HoldUp.GritCrewBreaks);
		HostageScript.NoGunAimSafe0156 = B("Surrender", "NoGunAimSafe", HostageScript.NoGunAimSafe0156);
		HostageScript.CrewSurrenderPlain0157 = B("Surrender", "CrewSurrenderPlain", HostageScript.CrewSurrenderPlain0157);
		HostageScript.LawAlwaysArrest0158 = B("Surrender", "LawAlwaysArrest", HostageScript.LawAlwaysArrest0158);
		CaptiveLedger0159.On = B("Captives", "Ledger", CaptiveLedger0159.On);
		HostageScript.OwnerLaw0159 = B("Captives", "OwnerLaw", HostageScript.OwnerLaw0159);
		HoldUp.BraveFightBack0149 = B("HoldUp", "BraveFightBack", HoldUp.BraveFightBack0149);
		PromptControls.PickupYieldOn0148 = B("Disarm", "PickupBeatsPanel", PromptControls.PickupYieldOn0148);
		HostageScript.RespawnCalmMs0145 = Math.Max(10000, Math.Min(180000, I("Surrender", "RespawnCalmMs", HostageScript.RespawnCalmMs0145)));
		PromptControls.RobTiedStandMs = Math.Max(800, Math.Min(8000, I("RobCarry", "RobTiedStandMs", PromptControls.RobTiedStandMs)));
		RobCarryCore.TakeGuns = B("RobCarry", "TakeGuns", RobCarryCore.TakeGuns);
		RobAllWeaponsCore.Enabled = B("RobCarry", "RobTakesAllWeapons", RobAllWeaponsCore.Enabled);
		RobAllWeaponsCore.TakeKnives = B("RobCarry", "RobTakesKnives", RobAllWeaponsCore.TakeKnives);
		RobEndingCore.Enabled = B("RobEnding", "Enabled", RobEndingCore.Enabled);
		RobEndingCore.Ending = S("RobEnding", "Ending", RobEndingCore.Ending);
		RobEndingCore.LeaveM = Math.Max(8f, Math.Min(80f, F("RobEnding", "LeaveM", RobEndingCore.LeaveM)));
		RobEndingCore.MaxMs = Math.Max(5000, Math.Min(120000, I("RobEnding", "MaxMs", RobEndingCore.MaxMs)));
		RobEndingCore.BackOffM = Math.Max(2f, Math.Min(15f, F("RobEnding", "BackOffM", RobEndingCore.BackOffM)));
		RobEndingCore.KnockDownMs = Math.Max(1000, Math.Min(15000, I("RobEnding", "KnockDownMs", RobEndingCore.KnockDownMs)));
		RobEndingCore.HogtieMs = Math.Max(3000, Math.Min(120000, I("RobEnding", "HogtieMs", RobEndingCore.HogtieMs)));
		RobCarryCore.MaxGunsPerMan = Math.Max(1, Math.Min(4, I("RobCarry", "MaxGunsPerMan", RobCarryCore.MaxGunsPerMan)));
		RobCarryCore.GunAmmo = Math.Max(1, Math.Min(500, I("RobCarry", "GunAmmo", RobCarryCore.GunAmmo)));
		RobCarryCore.EscapeDistance = Math.Max(50f, F("RobCarry", "EscapeDistance", RobCarryCore.EscapeDistance));
		RobCarryCore.EscapeMs = Math.Max(5000, I("RobCarry", "EscapeMs", RobCarryCore.EscapeMs));
		RobCarryCore.MaxAgeMs = Math.Max(60000, I("RobCarry", "MaxAgeMs", RobCarryCore.MaxAgeMs));
		RobCarryCore.LootRadius = Math.Max(1f, Math.Min(10f, F("RobCarry", "LootRadius", RobCarryCore.LootRadius)));
		HoldUpVarCore.Enabled = B("HoldUpVar", "Enabled", HoldUpVarCore.Enabled);
		HoldUpVarCore.CleanOutWeight = Math.Max(0, Math.Min(1000, I("HoldUpVar", "CleanOutWeight", HoldUpVarCore.CleanOutWeight)));
		HoldUpVarCore.CashOnlyWeight = Math.Max(0, Math.Min(1000, I("HoldUpVar", "CashOnlyWeight", HoldUpVarCore.CashOnlyWeight)));
		HoldUpVarCore.RobBeatWeight = Math.Max(0, Math.Min(1000, I("HoldUpVar", "RobBeatWeight", HoldUpVarCore.RobBeatWeight)));
		HoldUpVarCore.TieLeaveWeight = Math.Max(0, Math.Min(1000, I("HoldUpVar", "TieLeaveWeight", HoldUpVarCore.TieLeaveWeight)));
		HoldUpVarCore.HeldBriefWeight = Math.Max(0, Math.Min(1000, I("HoldUpVar", "HeldBriefWeight", HoldUpVarCore.HeldBriefWeight)));
		HoldUpVarCore.CashOnlyPercent = Math.Max(1, Math.Min(100, I("HoldUpVar", "CashOnlyPercent", HoldUpVarCore.CashOnlyPercent)));
		HoldUpVarCore.TieMs = Math.Max(3000, Math.Min(18000, I("HoldUpVar", "TieMs", HoldUpVarCore.TieMs)));
		HoldUpVarCore.HeldMs = Math.Max(3000, Math.Min(18000, I("HoldUpVar", "HeldMs", HoldUpVarCore.HeldMs)));
		HoldUpVarCore.KneelDict = S("HoldUpVar", "KneelDict", HoldUpVarCore.KneelDict);
		HoldUpVarCore.KneelClip = S("HoldUpVar", "KneelClip", HoldUpVarCore.KneelClip);
		HoldUpVarCore.Crew = B("HoldUpVar", "Crew", HoldUpVarCore.Crew);
		HoldUpVarCore.CrewRadius = Math.Max(5f, Math.Min(80f, F("HoldUpVar", "CrewRadius", HoldUpVarCore.CrewRadius)));
		GritRules.Enabled = B("GritBar", "Enabled", GritRules.Enabled);
		GritRules.SurrenderGritThreshold = Math.Max(1, Math.Min(99, I("GritBar", "SurrenderGritThreshold", GritRules.SurrenderGritThreshold)));
		EventsCore.Enabled = B("Events", "Enabled", d: false);
		EventsCore.ChancePct = EventsCore.ClampChance(I("Events", "ChancePct", 25));
		EventsCore.TimerSec = EventsCore.ClampTimer(I("Events", "TimerSec", 120));
		EventsCore.QuietSec = EventsCore.ClampQuiet(I("Events", "QuietSec", 90));
		EventsCore.SpawnM = EventsCore.ClampSpawn(I("Events", "SpawnM", 70));
		EventsCore.OutfitVariation = B("Events", "OutfitVariation", d: true);
		AssessCore.Enabled = B("Assess", "Enabled", d: true);
		AssessCore.ArmedOutnumbered = B("Assess", "ArmedOutnumbered", d: true);
		AssessCore.Ratio = AssessCore.ClampRatio(I("Assess", "Ratio", 3));
		AssessCore.MinMs = AssessCore.ClampSec(I("Assess", "MinSec", 2)) * 1000;
		AssessCore.MaxMs = Math.Max(AssessCore.MinMs, AssessCore.ClampSec(I("Assess", "MaxSec", 4)) * 1000);
		GritTune.Enabled = B("GritTune", "Enabled", d: true);
		GritTune.BonusIni = GritTune.ClampBonus(I("GritTune", "ThresholdBonus", 5));
		GritRules.AdrenalineGrit = F("GritBar", "AdrenalineGrit", GritRules.AdrenalineGrit);
		GritRules.BraveAdrenalineAt = Math.Max(0, Math.Min(101, I("GritBar", "BraveAdrenalineAt", GritRules.BraveAdrenalineAt)));
		GritRules.BraveBase = F("GritBar", "BraveBase", GritRules.BraveBase);
		GritRules.BravePerPoint = F("GritBar", "BravePerPoint", GritRules.BravePerPoint);
		GritRules.CowardBase = F("GritBar", "CowardBase", GritRules.CowardBase);
		GritRules.LoyalBase = F("GritBar", "LoyalBase", GritRules.LoyalBase);
		GritRules.GreedyBase = F("GritBar", "GreedyBase", GritRules.GreedyBase);
		GritRules.DrifterBase = F("GritBar", "DrifterBase", GritRules.DrifterBase);
		GritRules.ColdBase = F("GritBar", "ColdBase", GritRules.ColdBase);
		GritRules.ProudBase = F("GritBar", "ProudBase", GritRules.ProudBase);
		GritRules.HotheadBase = F("GritBar", "HotheadBase", GritRules.HotheadBase);
		GritRules.UnknownBase = F("GritBar", "UnknownBase", GritRules.UnknownBase);
		GritRules.LawBonus = F("GritBar", "LawBonus", GritRules.LawBonus);
		GritRules.EnemyBonus = F("GritBar", "EnemyBonus", GritRules.EnemyBonus);
		GritRules.ArmedBonus = F("GritBar", "ArmedBonus", GritRules.ArmedBonus);
		GritRules.CivilianBonus = F("GritBar", "CivilianBonus", GritRules.CivilianBonus);
		GritRules.BloodWeight = F("GritBar", "BloodWeight", GritRules.BloodWeight);
		GritRules.ShockWeight = F("GritBar", "ShockWeight", GritRules.ShockWeight);
		GritRules.PainBeg = F("GritBar", "PainBeg", GritRules.PainBeg);
		GritRules.PainFlee = F("GritBar", "PainFlee", GritRules.PainFlee);
		GritRules.PainFight = F("GritBar", "PainFight", GritRules.PainFight);
		GritRules.HealthWeight = F("GritBar", "HealthWeight", GritRules.HealthWeight);
		GritRules.FearWeight = F("GritBar", "FearWeight", GritRules.FearWeight);
		GritRules.AloneWeight = F("GritBar", "AloneWeight", GritRules.AloneWeight);
		GritRules.AllyWeight = F("GritBar", "AllyWeight", GritRules.AllyWeight);
		GritRules.PressureWeight = F("GritBar", "PressureWeight", GritRules.PressureWeight);
		GritRules.InjuredHoldUp = B("GritBar", "InjuredHoldUp", GritRules.InjuredHoldUp);
		GritRules.MoraleGrit = F("GritBar", "MoraleGrit", GritRules.MoraleGrit);
		GritRules.HitYouGrit = F("GritBar", "HitYouGrit", GritRules.HitYouGrit);
		GritRules.Mode = (string.Equals((S("GritBar", "Mode", GritRules.Mode) ?? "Gates").Trim(), "Layered", StringComparison.OrdinalIgnoreCase) ? "Layered" : "Gates");
		GritRules.BraveThreshold = Math.Max(1, Math.Min(99, I("GritBar", "BraveThreshold", GritRules.BraveThreshold)));
		GritRules.NormalThreshold = Math.Max(1, Math.Min(99, I("GritBar", "NormalThreshold", GritRules.NormalThreshold)));
		GritRules.CowardThreshold = Math.Max(1, Math.Min(99, I("GritBar", "CowardThreshold", GritRules.CowardThreshold)));
		GritRules.LayeredBase = F("GritBar", "LayeredBase", GritRules.LayeredBase);
		GritRules.AdrenalineFadeSec = Math.Max(10f, Math.Min(60f, F("GritBar", "AdrenalineFadeSec", GritRules.AdrenalineFadeSec)));
		GritRules.FakeSurrenderChance = Math.Max(0f, Math.Min(1f, F("GritBar", "FakeSurrenderChance", GritRules.FakeSurrenderChance)));
		HoldUpVarCore.CrewMax = Math.Max(1, Math.Min(12, I("HoldUpVar", "CrewMax", HoldUpVarCore.CrewMax)));
		HoldUpVarCore.CrewSurrenderWeight = Math.Max(0, Math.Min(1000, I("HoldUpVar", "CrewSurrenderWeight", HoldUpVarCore.CrewSurrenderWeight)));
		HoldUpVarCore.CrewDisarmWeight = Math.Max(0, Math.Min(1000, I("HoldUpVar", "CrewDisarmWeight", HoldUpVarCore.CrewDisarmWeight)));
		HoldUpVarCore.CrewShakeDownWeight = Math.Max(0, Math.Min(1000, I("HoldUpVar", "CrewShakeDownWeight", HoldUpVarCore.CrewShakeDownWeight)));
		HoldUpVarCore.CrewPocketMinCents = Math.Max(0, I("HoldUpVar", "CrewPocketMinCents", HoldUpVarCore.CrewPocketMinCents));
		HoldUpVarCore.CrewPocketMaxCents = Math.Max(HoldUpVarCore.CrewPocketMinCents, I("HoldUpVar", "CrewPocketMaxCents", HoldUpVarCore.CrewPocketMaxCents));
		CrewHoldUpCore.Enabled = B("CrewHoldUp", "Enabled", CrewHoldUpCore.Enabled);
		CrewHoldUpCore.Neutralise = B("CrewHoldUp", "OutOfTheFight", CrewHoldUpCore.Neutralise);
		CrewHoldUpCore.CrewRangeM = Math.Max(3f, Math.Min(25f, F("CrewHoldUp", "CrewRangeM", CrewHoldUpCore.CrewRangeM)));
		CrewHoldUpCore.CoverM = Math.Max(3f, Math.Min(20f, F("CrewHoldUp", "CoverM", CrewHoldUpCore.CoverM)));
		CrewHoldUpCore.MaxChance = Math.Max(0, Math.Min(100, I("CrewHoldUp", "MaxChance", CrewHoldUpCore.MaxChance)));
		CrewHostagesCore.Enabled = B("CrewHostages", "Enabled", CrewHostagesCore.Enabled);
		CrewHostagesCore.RadiusM = Math.Max(5f, Math.Min(60f, F("CrewHostages", "Radius", CrewHostagesCore.RadiusM)));
		CrewHostagesCore.PlayerRangeM = Math.Max(20f, Math.Min(150f, F("CrewHostages", "PlayerRangeM", CrewHostagesCore.PlayerRangeM)));
		CrewHostagesCore.Cap = Math.Max(0, Math.Min(6, I("CrewHostages", "Cap", CrewHostagesCore.Cap)));
		CrewHostagesCore.CooldownSec = Math.Max(0, Math.Min(600, I("CrewHostages", "CooldownSec", CrewHostagesCore.CooldownSec)));
		CrewHostagesCore.RollEveryMs = Math.Max(500, Math.Min(30000, I("CrewHostages", "RollEveryMs", CrewHostagesCore.RollEveryMs)));
		CrewHostagesCore.TieWaitSec = Math.Max(10, Math.Min(1800, I("CrewHostages", "TieWaitSec", CrewHostagesCore.TieWaitSec)));
		CrewHostagesCore.UnwatchedFlee = B("CrewHostages", "UnwatchedFlee", CrewHostagesCore.UnwatchedFlee);
		CrewHostagesCore.UnwatchedFleeSeconds = Math.Max(5, Math.Min(10, I("CrewHostages", "UnwatchedFleeSeconds", CrewHostagesCore.UnwatchedFleeSeconds)));
		CrewHostagesCore.EyesRadiusM = Math.Max(3f, Math.Min(25f, F("CrewHostages", "EyesRadius", CrewHostagesCore.EyesRadiusM)));
		CrewHostagesCore.WatchConeDeg = Math.Max(20f, Math.Min(120f, F("CrewHostages", "WatchConeDeg", CrewHostagesCore.WatchConeDeg)));
		CrewHostagesCore.GunConeDeg = Math.Max(5f, Math.Min(60f, F("CrewHostages", "GunConeDeg", CrewHostagesCore.GunConeDeg)));
		CrewHostagesCore.LosRangeM = Math.Max(5f, Math.Min(60f, F("CrewHostages", "LosRange", CrewHostagesCore.LosRangeM)));
		CrewHostagesCore.HogtieDowned = B("CrewHostages", "HogtieDowned", CrewHostagesCore.HogtieDowned);
		CrewHostagesCore.CrewSideArrest = B("CrewHostages", "CrewSideArrest", CrewHostagesCore.CrewSideArrest);
		CrewHostagesCore.KeepSurrenderInHogtie = B("CrewHostages", "KeepSurrenderInHogtie", CrewHostagesCore.KeepSurrenderInHogtie);
		LieDownCore.Enabled = B("LieDownStay", "Enabled", LieDownCore.Enabled);
		HideHCore.Enabled = B("HideHPrompt", "Enabled", HideHCore.Enabled);
		HostageMenuCore.Enabled = B("HostageMenu", "Enabled", HostageMenuCore.Enabled);
		HostageMenuCore.HoldGOpens = B("HostageMenu", "HoldGOpens", HostageMenuCore.HoldGOpens);
		HandsUpOrdersCore.Enabled = B("HostageMenu", "HandsUpTieOnly", HandsUpOrdersCore.Enabled);
		HandsUpOrdersCore.PanelLeadCamp = B("HostageMenu", "PanelLeadCamp", HandsUpOrdersCore.PanelLeadCamp);
		PanelCrewEscortCore.Enabled = B("HostageMenu", "PanelCrewEscort", PanelCrewEscortCore.Enabled);
		HandsUpOrdersCore.Enabled = B("HostageMenu", "HandsUpOrders", HandsUpOrdersCore.Enabled);
		LockOnCore.Enabled = B("LockOn", "Enabled", LockOnCore.Enabled);
		HogtieTerminalCore.Enabled = B("HogtieTerminal", "Enabled", HogtieTerminalCore.Enabled);
		HogtieTerminalCore.TakeHostageOnHostage = B("HogtieTerminal", "TakeHostageOnHostage", HogtieTerminalCore.TakeHostageOnHostage);
		HogtieTerminalCore.TakeHostageOnStranger = B("HogtieTerminal", "TakeHostageOnStranger", HogtieTerminalCore.TakeHostageOnStranger);
		HogtieTerminalCore.ResumeAsHostage = B("HogtieTerminal", "ResumeAsHostage", HogtieTerminalCore.ResumeAsHostage);
		HogtieTerminalCore.RegisterOnlyOn = B("HogtieTerminal", "TakeHostageRegistersOnly", HogtieTerminalCore.RegisterOnlyOn);
		HogtieTerminalCore.KeepRope = B("HogtieTerminal", "LieDownKeepsRope", HogtieTerminalCore.KeepRope);
		HostageMenuCore.StepCloserHint = B("HostageMenu", "StepCloserHint", HostageMenuCore.StepCloserHint);
		TestKeysCore.Enabled = B("TestKeys", "Enabled", TestKeysCore.Enabled);
		TestKeysCore.Model = S("TestKeys", "RobberModel", TestKeysCore.Model);
		TestKeysCore.DistM = Math.Max(3f, Math.Min(20f, F("TestKeys", "DistanceM", TestKeysCore.DistM)));
		SpawnRobberCombo = Combo("TestKeys", "SpawnRobberKey", SpawnRobberCombo);
		TestKeysCore.LoadWait = B("TestKeys", "LoadWait", TestKeysCore.LoadWait);
		RobberArmCore.Enabled = B("RobberArm", "Enabled", RobberArmCore.Enabled);
		RobberArmCore.CheckMs = Math.Max(200, Math.Min(5000, I("RobberArm", "CheckMs", RobberArmCore.CheckMs)));
		RobberArmCore.WatchMs = Math.Max(2000, Math.Min(60000, I("RobberArm", "WatchMs", RobberArmCore.WatchMs)));
		RobberArmCore.Tries = Math.Max(1, Math.Min(10, I("RobberArm", "Tries", RobberArmCore.Tries)));
		if (!TestKeysCore.KeyAllowed((int)(SpawnRobberCombo & Keys.KeyCode)))
		{
			Log.Error("[TestKeys] SpawnRobberKey used a forbidden key (F4/F6/K/L) - falling back to Ctrl+Shift+OemPeriod");
			SpawnRobberCombo = Keys.OemPeriod | Keys.Shift | Keys.Control;
		}
		LeadCampCore.Enabled = B("LeadCamp", "Enabled", LeadCampCore.Enabled);
		GInteractCore.NoLockOn = B("GInteract", "NoLockOn", GInteractCore.NoLockOn);
		GInteractCore.Radius = GInteractCore.ClampRadius(F("GInteract", "Radius", GInteractCore.Radius));
		GInteractCore.FrontDeg = GInteractCore.ClampFront(F("GInteract", "FrontDeg", GInteractCore.FrontDeg));
		GInteractCore.ShowReason = B("GInteract", "ShowReason", GInteractCore.ShowReason);
		CrewHoldUpCore.LawTie = B("LawTie", "Enabled", CrewHoldUpCore.LawTie);
		CaptiveDownCore.Enabled = B("CaptiveDown", "Enabled", CaptiveDownCore.Enabled);
		CrewTieHandsCore.Enabled = B("CrewTieHands", "Enabled", CrewTieHandsCore.Enabled);
		GPanelCore.HideLieDownLeadCamp = B("GPanel", "HideLieDownLeadCamp", GPanelCore.HideLieDownLeadCamp);
		LieFlowCore.Enabled = B("LieFlow", "Enabled", LieFlowCore.Enabled);
		EscortRunCore.Enabled = B("EscortRun", "Enabled", EscortRunCore.Enabled);
		SimpleSurrenderCore.Enabled = B("SimpleSurrender", "Enabled", SimpleSurrenderCore.Enabled);
		SimpleSurrenderCore.ShowLine = B("SimpleSurrender", "ShowLine", SimpleSurrenderCore.ShowLine);
		SimpleSurrenderCore.NoFake = B("SimpleSurrender", "NoFake", SimpleSurrenderCore.NoFake);
		SurrenderGroupCore.Enabled = B("SurrenderGroup", "Enabled", SurrenderGroupCore.Enabled);
		SurrenderGroupCore.RecheckMs = Math.Max(200, Math.Min(5000, I("SurrenderGroup", "RecheckMs", SurrenderGroupCore.RecheckMs)));
		SurrenderStayCore.Enabled = B("SurrenderStay", "Enabled", SurrenderStayCore.Enabled);
		SurrenderStayCore.NoLapseAggro = B("SurrenderStay", "NoLapseAggro", SurrenderStayCore.NoLapseAggro);
		SurrenderStayCore.GuardMs = Math.Max(150, Math.Min(3000, I("SurrenderStay", "GuardMs", SurrenderStayCore.GuardMs)));
		SurrenderStayCore.LiveGround = B("SurrenderStay", "LiveGroundCheck", SurrenderStayCore.LiveGround);
		SurrenderStayCore.PoseGraceMs = Math.Max(500, Math.Min(10000, I("SurrenderStay", "PoseGraceMs", SurrenderStayCore.PoseGraceMs)));
		LeadFollowCore.KeepFollowOnBump = B("LeadFollow", "KeepFollowOnBump", LeadFollowCore.KeepFollowOnBump);
		LeadFollowCore.SpeedRow = B("LeadFollow", "SpeedRow", LeadFollowCore.SpeedRow);
		LeadFollowCore.ReissueWindowMs = Math.Max(500, Math.Min(15000, I("LeadFollow", "ReissueWindowMs", LeadFollowCore.ReissueWindowMs)));
		EscortSpeedCore.ApplyIni(S("Escort", "Speed", "run"));
		LeadCampCore.PlainLabel = B("LeadLabel", "Enabled", LeadCampCore.PlainLabel);
		LeadCampCore.AutoHandOver = B("LeadCamp", "AutoHandOver", LeadCampCore.AutoHandOver);
		LeadCampCore.ArriveHostageM = Math.Max(5f, Math.Min(21f, F("LeadCamp", "ArriveHostageM", LeadCampCore.ArriveHostageM)));
		LeadCampCore.ArrivePlayerM = Math.Max(5f, Math.Min(21f, F("LeadCamp", "ArrivePlayerM", LeadCampCore.ArrivePlayerM)));
		LeadCampCore.ArriveTogetherM = Math.Max(3f, Math.Min(30f, F("LeadCamp", "ArriveTogetherM", LeadCampCore.ArriveTogetherM)));
		LeadCampCore.MinStartM = Math.Max(0f, F("LeadCamp", "MinStartM", LeadCampCore.MinStartM));
		LeadCampCore.LagWarnM = Math.Max(10f, F("LeadCamp", "LagWarnM", LeadCampCore.LagWarnM));
		LeadCampCore.LagCancelM = Math.Max(LeadCampCore.LagWarnM + 10f, Math.Min(400f, F("LeadCamp", "LagCancelM", LeadCampCore.LagCancelM)));
		LeadCampCore.HandOverWaitMs = Math.Max(1000, Math.Min(30000, I("LeadCamp", "HandOverWaitMs", LeadCampCore.HandOverWaitMs)));
		LeadCampCore.MaxLeadMs = Math.Max(60000, I("LeadCamp", "MaxLeadMs", LeadCampCore.MaxLeadMs));
		LeadCampCore.UseCampBus = B("LeadCamp", "UseCampBus", LeadCampCore.UseCampBus);
		LeadCampCore.RideAlong = B("LeadCamp", "RideAlong", LeadCampCore.RideAlong);
		LeadCampCore.RideStartM = Math.Max(3f, Math.Min(15f, F("LeadCamp", "RideStartM", LeadCampCore.RideStartM)));
		RunawayGuard.Enabled = B("Runaway", "Enabled", RunawayGuard.Enabled);
		RunawayGuard.LiveWoundsCheck = B("Runaway", "LiveWoundsCheck", RunawayGuard.LiveWoundsCheck);
		RunawayGuard.FleeGuardMs = Math.Max(100, I("Runaway", "FleeGuardMs", RunawayGuard.FleeGuardMs));
		RunawayGuard.ShoveGraceMs = Math.Max(0, I("Runaway", "ShoveGraceMs", RunawayGuard.ShoveGraceMs));
		RunawayGuard.ShoveMaxDrift = F("Runaway", "ShoveMaxDrift", RunawayGuard.ShoveMaxDrift);
		RunawayGuard.ShoveRunSpeed = F("Runaway", "ShoveRunSpeed", RunawayGuard.ShoveRunSpeed);
		UnhorseDownSeconds = Math.Max(1, Math.Min(60, I("Unhorse", "UnhorseDownSeconds", UnhorseDownSeconds)));
		UnhorseScanRadius = F("Unhorse", "ScanRadius", UnhorseScanRadius);
		UnhorseForceGetUp = B("Unhorse", "ForceGetUp", UnhorseForceGetUp);
		WalkIntoNudge = B("Restraint", "WalkIntoNudge", WalkIntoNudge);
		NudgeDistance = F("Restraint", "NudgeDistance", NudgeDistance);
		NudgeWindowMs = Math.Max(300, Math.Min(5000, I("Restraint", "NudgeWindowMs", NudgeWindowMs)));
		DisarmEnabled = B("Disarm", "Enabled", DisarmEnabled);
		DisarmDict = S("Disarm", "Dict", DisarmDict);
		DisarmClip = S("Disarm", "Clip", DisarmClip);
		RobAnimMs = Math.Max(800, Math.Min(8000, I("Disarm", "RobAnimMs", RobAnimMs)));
		DisarmMs = Math.Max(800, Math.Min(8000, I("Disarm", "Ms", DisarmMs)));
		DisarmMaxDistance = F("Disarm", "MaxDistance", DisarmMaxDistance);
		DisarmMaxAmmo = I("Disarm", "MaxAmmo", DisarmMaxAmmo);
		ArrestMethod = S("Restraint", "ArrestMethod", ArrestMethod).ToLowerInvariant();
		ArrestTaskStartMs = Math.Max(500, Math.Min(5000, I("Restraint", "ArrestTaskStartMs", ArrestTaskStartMs)));
		ArrestTaskMaxMs = Math.Max(3000, Math.Min(20000, I("Restraint", "ArrestTaskMaxMs", ArrestTaskMaxMs)));
		TiedCanEscape = B("Escape", "TiedCanEscape", TiedCanEscape);
		GrabEnabled = B("Grab", "Enabled", GrabEnabled);
		GrabStyleFront = S("Grab", "StyleFront", GrabStyleFront);
		GrabStyleBack = S("Grab", "StyleBack", GrabStyleBack);
		GrabVerifyMs = Math.Max(300, Math.Min(5000, I("Grab", "VerifyMs", GrabVerifyMs)));
		GrabLeadX = F("Grab", "LeadX", GrabLeadX);
		GrabLeadY = F("Grab", "LeadY", GrabLeadY);
		GrabMethod = S("Grab", "Method", GrabMethod);
		GrabEscortStyle = S("Grab", "EscortStyle", GrabEscortStyle);
		GrabEscortAnim = S("Grab", "EscortAnim", GrabEscortAnim);
		GrabTiedTryVanilla = B("Grab", "TiedTryVanilla", GrabTiedTryVanilla);
		GrabTiedOverlay = B("Grab", "TiedOverlay", GrabTiedOverlay);
		GrabClipDict = S("Grab", "ClipDict", GrabClipDict);
		GrabHoldX = F("Grab", "HoldX", GrabHoldX);
		GrabHoldY = F("Grab", "HoldY", GrabHoldY);
		GrabNoSprint = B("Grab", "NoSprint", GrabNoSprint);
		HoldELead = B("Grab", "HoldELead", HoldELead);
		HoldELeadMs = Math.Max(300, Math.Min(2000, I("Grab", "HoldELeadMs", HoldELeadMs)));
		HoldELeadRange = Math.Max(1f, Math.Min(4f, F("Grab", "HoldELeadRange", HoldELeadRange)));
		BodyRobPrompt = B("Controls", "BodyRobPrompt", BodyRobPrompt);
		OverlayPauseDicts = S("Restraint", "OverlayPauseDicts", OverlayPauseDicts);
		BlockDragForciblyInput = B("Grab", "BlockDragForciblyInput", BlockDragForciblyInput);
		DragForciblyInput = S("Grab", "DragForciblyInput", DragForciblyInput);
		RobMinCents = Math.Max(0, I("HoldUp", "RobMinCents", RobMinCents));
		RobMaxCents = Math.Max(RobMinCents, I("HoldUp", "RobMaxCents", RobMaxCents));
		HandsUpTaskMs = Math.Max(5000, I("HoldUp", "HandsUpTaskMs", HandsUpTaskMs));
		HandsUpAnimDict = S("HoldUp", "HandsUpAnimDict", HandsUpAnimDict);
		HandsUpAnimName = S("HoldUp", "HandsUpAnimName", HandsUpAnimName);
		BlockRobOnHandsUp = B("HoldUp", "BlockRobOnHandsUp", BlockRobOnHandsUp);
		HangingEnabled = B("Execution", "HangingEnabled", HangingEnabled);
		HangMaxRay = F("Execution", "HangMaxRay", HangMaxRay);
		HangMinBranchHeight = F("Execution", "HangMinBranchHeight", HangMinBranchHeight);
		HangMaxBranchHeight = F("Execution", "HangMaxBranchHeight", HangMaxBranchHeight);
		HangMaxHostageDistance = F("Execution", "HangMaxHostageDistance", HangMaxHostageDistance);
		HangDrop = F("Execution", "HangDrop", HangDrop);
		HangKillSeconds = Math.Max(1f, F("Execution", "HangKillSeconds", HangKillSeconds));
		HangNoose = B("Execution", "HangNoose", HangNoose);
		HangAnchorModel = S("Execution", "HangAnchorModel", HangAnchorModel);
		HangNooseModel = S("Execution", "HangNooseModel", HangNooseModel);
		HangRopeModel = S("Execution", "HangRopeModel", HangRopeModel);
		HangBodySeconds = I("Execution", "HangBodySeconds", HangBodySeconds);
		HangCleanupDistance = F("Execution", "HangCleanupDistance", HangCleanupDistance);
		LoadSurrender();
		LoadWoundsCondition();
		LoadMod35();
		LoadPin();
		Load0622();
		LoadInjuredHoldUp();
		LoadAuditFix();
		LoadPersist();
		LoadPersistClean();
		LoadWrithe();
		LoadNames0134();
		LoadSurrender0135();
		LoadDiag();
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

	private Keys Combo(string s, string k, Keys d)
	{
		if (!_v.TryGetValue(s + "." + k, out var value) || string.IsNullOrWhiteSpace(value))
		{
			return d;
		}
		Keys keys = Keys.None;
		bool flag = false;
		string[] array = value.Split('+');
		foreach (string text in array)
		{
			switch (text.Trim().ToLowerInvariant())
			{
			case "ctrl":
			case "control":
				keys |= Keys.Control;
				continue;
			case "shift":
				keys |= Keys.Shift;
				continue;
			case "alt":
				keys |= Keys.Alt;
				continue;
			}
			if (!Enum.TryParse<Keys>(text.Trim(), ignoreCase: true, out var result))
			{
				Log.Error("Bad key combo " + s + "." + k + ": " + value);
				return d;
			}
			keys |= result;
			flag = true;
		}
		if (!flag)
		{
			Log.Error("Key combo " + s + "." + k + " has no main key: " + value);
			return d;
		}
		return keys;
	}

	private Keys K(string s, string k, Keys d)
	{
		if (!_v.TryGetValue(s + "." + k, out var value))
		{
			return d;
		}
		if (Enum.TryParse<Keys>(value, ignoreCase: true, out var result))
		{
			return result;
		}
		Log.Error("Bad key name for " + s + "." + k + ": " + value);
		return d;
	}

	private void Load0622()
	{
		HoldWalkRestartOnlyIfClipLost = B("HoldWalk", "HoldWalkRestartOnlyIfClipLost", HoldWalkRestartOnlyIfClipLost);
		KneelNotFallen = B("HoldWalk", "KneelNotFallen", KneelNotFallen);
		KneelLostGraceMs = Clamp(I("HoldWalk", "KneelLostGraceMs", KneelLostGraceMs), 200, 10000);
		RdrfrArrestPoseOnHeld = B("HoldWalk", "RdrfrArrestPoseOnHeld", RdrfrArrestPoseOnHeld);
		HoldDisarmHeld = B("HoldWalk", "HoldDisarmHeld", HoldDisarmHeld);
		HoldWalkPlantGraceMs = Clamp(I("HoldWalk", "HoldWalkPlantGraceMs", HoldWalkPlantGraceMs), 200, 15000);
		HoldWalkMaxBlend = Math.Max(0f, Math.Min(3f, F("HoldWalk", "HoldWalkMaxBlend", HoldWalkMaxBlend)));
		TiedWalkGuard = B("Tied", "TiedWalkGuard", TiedWalkGuard);
		TiedWalkSpeed = Math.Max(0.05f, F("Tied", "TiedWalkSpeed", TiedWalkSpeed));
		TiedWalkRelockMs = Clamp(I("Tied", "TiedWalkRelockMs", TiedWalkRelockMs), 200, 10000);
		TiedRelGuard = B("Tied", "TiedRelGuard", TiedRelGuard);
		TiedRelCheckMs = Clamp(I("Tied", "TiedRelCheckMs", TiedRelCheckMs), 100, 10000);
		TiedHitBackBlock = B("Tied", "TiedHitBackBlock", TiedHitBackBlock);
		TiedHitBackClearMs = Clamp(I("Tied", "TiedHitBackClearMs", TiedHitBackClearMs), 100, 5000);
		TiedDisarm = B("Tied", "TiedDisarm", TiedDisarm);
		EGrabFallback = B("Tied", "EGrabFallback", EGrabFallback);
		EGrabFallbackMs = Clamp(I("Tied", "EGrabFallbackMs", EGrabFallbackMs), 100, 3000);
		EGrabFallbackM = Math.Max(0.5f, F("Tied", "EGrabFallbackM", EGrabFallbackM));
		EGrabFallbackFacing = Math.Max(-1f, Math.Min(1f, F("Tied", "EGrabFallbackFacing", EGrabFallbackFacing)));
		TiedWalkPlantGraceMs = Clamp(I("Tied", "TiedWalkPlantGraceMs", TiedWalkPlantGraceMs), 200, 15000);
		TiedWalkMaxBlend = Math.Max(0f, Math.Min(3f, F("Tied", "TiedWalkMaxBlend", TiedWalkMaxBlend)));
		CarryUnconsciousPose = B("Tied", "CarryUnconsciousPose", CarryUnconsciousPose);
		CarrySafeOnlyWhenHogtied = B("Tied", "CarrySafeOnlyWhenHogtied", CarrySafeOnlyWhenHogtied);
		VanillaPickupWins = B("Tied", "VanillaPickupWins", VanillaPickupWins);
		CarryAllowHogtieFlag = B("Tied", "CarryAllowHogtieFlag", CarryAllowHogtieFlag);
		PromptDebounceMs = Clamp(I("Tied", "PromptDebounceMs", PromptDebounceMs), 0, 5000);
	}

	private void LoadAnimLog()
	{
		AnimLogCore.Enabled = B("AnimLog", "Enabled", d: true);
		AnimLogCore.IntervalMs = AnimLogCore.ClampInterval(I("AnimLog", "IntervalMs", 500));
		AnimLogCore.ScanNear = B("AnimLog", "ScanNear", d: true);
		AnimLogCore.ScanMs = AnimLogCore.ClampScanMs(I("AnimLog", "ScanMs", 2000));
		AnimLogCore.ScanM = AnimLogCore.ClampScanM(F("AnimLog", "ScanM", 20f));
		AnimLogCore.MaxPerMinute = AnimLogCore.ClampPerMinute(I("AnimLog", "MaxPerMinute", 40));
		AnimLogCore.RequireLoaded = B("AnimLog", "RequireLoaded", d: true);
	}

	private void LoadAnimWatch()
	{
		PlayerAnimWatchCore.Enabled = B("Player", "AnimWatchdog", d: true);
		PlayerAnimWatchCore.MarginMs = PlayerAnimWatchCore.Clamp(I("Player", "AnimWatchdogMarginMs", 3000), 500, 60000);
		PlayerAnimWatchCore.LoopGraceMs = PlayerAnimWatchCore.Clamp(I("Player", "AnimWatchdogLoopGraceMs", 2500), 500, 60000);
		PlayerAnimWatchCore.EscalateMs = PlayerAnimWatchCore.Clamp(I("Player", "AnimWatchdogEscalateMs", 1500), 500, 10000);
		PlayerAnimWatchCore.StuckMs = ((I("Player", "AnimWatchdogStuckMs", 8000) > 0) ? PlayerAnimWatchCore.Clamp(I("Player", "AnimWatchdogStuckMs", 8000), 3000, 120000) : 0);
		PlayerAnimWatchCore.MaxClipMs = PlayerAnimWatchCore.Clamp(I("Player", "AnimWatchdogMaxClipMs", 15000), 5000, 300000);
	}

	private void LoadDownedOverride()
	{
		DownedOverrideRule.Enabled = B("Surrender", "DownedOverride", d: true);
	}

	private void LoadReArm()
	{
		ReArmGuardRule.Enabled = B("Surrender", "ReArmRevert", d: true);
		ReArmGuardRule.GraceMs = Math.Max(500, Math.Min(10000, I("Surrender", "ReArmGraceMs", ReArmGuardRule.GraceMs)));
		ReArmGuardRule.ConfirmMs = Math.Max(100, Math.Min(5000, I("Surrender", "ReArmConfirmMs", ReArmGuardRule.ConfirmMs)));
		ReArmGuardRule.CooldownMs = Math.Max(2000, Math.Min(120000, I("Surrender", "ReArmCooldownMs", ReArmGuardRule.CooldownMs)));
	}

	private void LoadArrestSnap()
	{
		ArrestSnapCore.Enabled = B("ArrestSnap", "Enabled", d: true);
		ArrestSnapCore.MaxM = ArrestSnapCore.ClampMaxM(F("ArrestSnap", "MaxM", 2.5f));
	}

	private void LoadAuditFix()
	{
		HoldWalkInNoReset = B("AuditFix", "HoldWalkInNoReset", HoldWalkInNoReset);
		GetUpLyingUnhurt = B("AuditFix", "GetUpLyingUnhurt", GetUpLyingUnhurt);
		BodyStateGates = B("AuditFix", "BodyStateGates", BodyStateGates);
		PushNoHitBack = B("AuditFix", "PushNoHitBack", PushNoHitBack);
		PushNoHitBackMs = Clamp(I("AuditFix", "PushNoHitBackMs", PushNoHitBackMs), 0, 10000);
		DownedScanCacheMs = Clamp(I("AuditFix", "DownedScanCacheMs", DownedScanCacheMs), 0, 500);
		PerfSections = B("AuditFix", "PerfSections", PerfSections);
		CarryRespectHold = B("AuditFix", "CarryRespectHold", CarryRespectHold);
		PinReleaseWhenDown = B("AuditFix", "PinReleaseWhenDown", PinReleaseWhenDown);
		PinKoOnce = B("AuditFix", "PinKoOnce", PinKoOnce);
		PinReleaseOutCold = B("AuditFix", "PinReleaseOutCold", PinReleaseOutCold);
		PinOutColdDropMs = Math.Max(0, Math.Min(10000, I("AuditFix", "PinOutColdDropMs", PinOutColdDropMs)));
		HFreeForWounds = B("AuditFix", "HFreeForWounds", HFreeForWounds);
		TickProf.SecOn = PerfSections;
		TickProf.Extra = HostageScript.FocusPerf;
	}

	private void LoadColter()
	{
		PinUseWoundsForce = B("Pin", "UseWoundsForce", PinUseWoundsForce);
		DazeForceRef = Math.Max(0.5f, F("Pin", "DazeForceRef", DazeForceRef));
		DazeGunBlowMult = Math.Max(0.1f, F("Pin", "DazeGunBlowMult", DazeGunBlowMult));
		DazeForceMin = Math.Max(0.05f, F("Pin", "DazeForceMin", DazeForceMin));
		DazeForceMax = Math.Max(DazeForceMin, F("Pin", "DazeForceMax", DazeForceMax));
		PinHitFreshMs = Math.Max(200, Math.Min(10000, I("Pin", "HitFreshMs", PinHitFreshMs)));
		DazeShockPerClass = Math.Max(0f, F("Pin", "DazeShockPerClass", DazeShockPerClass));
		DazeToughBlood = F("Pin", "DazeToughBlood", DazeToughBlood);
		PinGrabLock = false;
		PinGrabLockFlags = S("Pin", "GrabLockFlags", PinGrabLockFlags);
		PinSkipKeepHealthWithWounds = B("Pin", "SkipKeepHealthWithWounds", PinSkipKeepHealthWithWounds);
		DazeMeleeForceRef = Math.Max(0f, F("Pin", "DazeMeleeForceRef", DazeMeleeForceRef));
		DazeDecayGraceMs = Math.Max(200, Math.Min(15000, I("Pin", "DazeDecayGraceMs", DazeDecayGraceMs)));
		PinDazePersistMs = Math.Max(0, Math.Min(60000, I("Pin", "PinDazePersistMs", PinDazePersistMs)));
		PinBreakResist = false;
		PinBreakResistAt = Math.Max(0f, Math.Min(1f, F("Pin", "BreakResistAt", PinBreakResistAt)));
		PinBreakResistFull = Math.Max(PinBreakResistAt, Math.Min(1f, F("Pin", "BreakResistFull", PinBreakResistFull)));
		PinBreakResistBrave = Math.Max(0.2f, F("Pin", "BreakResistBrave", PinBreakResistBrave));
		PinBreakResistMid = Math.Max(0.2f, F("Pin", "BreakResistMid", PinBreakResistMid));
		PinBreakResistCoward = Math.Max(0.2f, F("Pin", "BreakResistCoward", PinBreakResistCoward));
		PinBreakResistBlood = Math.Max(0f, F("Pin", "BreakResistBlood", PinBreakResistBlood));
		PinBreakResistShock = Math.Max(0f, F("Pin", "BreakResistShock", PinBreakResistShock));
		PinBreakResistConcuss = Math.Max(0f, F("Pin", "BreakResistConcuss", PinBreakResistConcuss));
		PinBreakResistFlags = S("Pin", "BreakResistFlags", PinBreakResistFlags);
		PinBreakResistMidFlags = S("Pin", "BreakResistMidFlags", PinBreakResistMidFlags);
		PinGrabLockFlagList = ParseActionFlags(PinGrabLockFlags, new int[5] { 8, 20, 21, 22, 23 });
		DazeLockThreshold = Math.Max(0f, F("Pin", "DazeLockThreshold", DazeLockThreshold));
		DazeDecayWhileHeld = B("Pin", "DazeDecayWhileHeld", DazeDecayWhileHeld);
		PinBreakResistIncludeCounter = B("Pin", "BreakResistIncludeCounter", PinBreakResistIncludeCounter);
		PinBreakResistFlagList = ParseActionFlags(PinBreakResistFlags, new int[2] { 21, 23 });
		PinBreakResistMidFlagList = ParseActionFlags(PinBreakResistMidFlags, new int[4] { 20, 21, 22, 23 });
		if (PinBreakResistIncludeCounter)
		{
			PinBreakResistFlagList = WithCounter(PinBreakResistFlagList);
			PinBreakResistMidFlagList = WithCounter(PinBreakResistMidFlagList);
			PinGrabLockFlagList = WithCounter(PinGrabLockFlagList);
		}
	}

	private static int[] WithCounter(int[] flags)
	{
		if (flags == null)
		{
			flags = new int[0];
		}
		if (Array.IndexOf(flags, 8) >= 0)
		{
			return flags;
		}
		List<int> list = new List<int>(flags.Length + 1);
		list.Add(8);
		list.AddRange(flags);
		return list.ToArray();
	}

	private static int[] ParseActionFlags(string raw, int[] fallback)
	{
		List<int> list = new List<int>();
		string[] array = (raw ?? "").Split(',', ' ', ';');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i].Trim(), out var f) && f >= 0 && f <= 34 && f != 24 && !list.Contains(f))
			{
				list.Add(f);
			}
		}
		if (list.Count <= 0)
		{
			return fallback;
		}
		return list.ToArray();
	}

	private void LoadDiag()
	{
		PromptDiag = B("Diag", "PromptDiag", PromptDiag);
		DiagToggleKey = Combo("Diag", "ToggleKey", DiagToggleKey);
		DiagToggleNotify = B("Diag", "ToggleNotify", DiagToggleNotify);
		DiagMaxFileMB = Clamp(I("Diag", "MaxFileMB", DiagMaxFileMB), 1, 100);
		DiagFiles = Clamp(I("Diag", "Files", DiagFiles), 1, 10);
	}

	private void LoadEscortLetGo()
	{
		EscortLetGoCore.Enabled = B("EscortLetGo", "Enabled", d: true);
		EscortLetGoCore.MinHoldMs = EscortLetGoCore.ClampMinHold(I("EscortLetGo", "MinHoldMs", 900));
	}

	private void LoadFlee()
	{
		FleeCore.Enabled = B("Flee", "Enabled", d: true);
		FleeCore.FarM = FleeCore.ClampFar(F("Flee", "FarM", 35f));
		FleeCore.ClearM = FleeCore.ClampClear(F("Flee", "ClearM", 15f));
		FleeCore.FleePct = FleeCore.ClampPct(I("Flee", "FleePct", 25));
		FleeCore.FleeSec = FleeCore.ClampSec(I("Flee", "FleeSec", 25));
		FleeCore.Ratio = FleeCore.ClampRatio(I("Flee", "Ratio", 2));
	}

	private void LoadGritLog()
	{
		GritLogCore.Unified = B("GritLog", "Unified", d: true);
		GritLogCore.HoldGate = B("GritLog", "LogHoldGate", d: true);
		GritLogCore.RepeatMs = GritLogCore.ClampRepeat(I("GritLog", "RepeatMs", 3000));
		GritLogCore.CapPerSec = GritLogCore.ClampCap(I("GritLog", "CapPerSec", 8));
	}

	private void LoadGritOdds()
	{
		GritOddsCore.Enabled = B("GritOdds", "Enabled", d: true);
		GritOddsCore.AdrenalineFade = B("GritOdds", "AdrenalineFade", d: true);
		GritOddsCore.Pool = GritOddsCore.ClampPool(I("GritOdds", "PoolPoints", 30));
		GritOddsCore.PersonalityPct = GritOddsCore.ClampPct(I("GritOdds", "PersonalityPct", 60));
		GritOddsCore.MinSide = GritOddsCore.ClampSide(I("GritOdds", "MinSide", 2));
		GritOddsCore.AdvantagePct = GritOddsCore.ClampPct(I("GritOdds", "AdvantagePct", 50));
		GritOddsCore.FadeFloorPct = GritOddsCore.ClampPct(I("GritOdds", "FadeFloorPct", 40));
		GritOddsCore.P32 = GritOddsCore.ClampPct(I("GritOdds", "Ratio32Pct", 25));
		GritOddsCore.P21 = GritOddsCore.ClampPct(I("GritOdds", "Ratio21Pct", 50));
		GritOddsCore.P31 = GritOddsCore.ClampPct(I("GritOdds", "Ratio31Pct", 80));
		GritOddsCore.P51 = GritOddsCore.ClampPct(I("GritOdds", "Ratio51Pct", 100));
	}

	private void LoadHogRetry()
	{
		HogRetryCore.Enabled = B("HogRetry", "Enabled", d: true);
		HogRetryCore.MaxRetries = HogRetryCore.ClampRetries(I("HogRetry", "MaxRetries", 2));
		HogRetryCore.RetryAfterMs = HogRetryCore.ClampAfter(I("HogRetry", "RetryAfterMs", 6000));
		HogRetryCore.MaxCrewDistM = HogRetryCore.ClampDist(F("HogRetry", "MaxCrewDistM", 12f));
	}

	internal void LoadInjuredHoldUp()
	{
		IhEnabled = B("InjuredHoldUp", "Enabled", IhEnabled);
		IhRollMs = Clamp(I("InjuredHoldUp", "RollMs", IhRollMs), 250, 5000);
		IhQualCacheMs = Clamp(I("InjuredHoldUp", "QualCacheMs", IhQualCacheMs), 100, 2000);
		IhMinShockClass = Clamp(I("InjuredHoldUp", "MinShockClass", IhMinShockClass), 1, 4);
		IhMinBloodLossPct = Math.Max(0f, F("InjuredHoldUp", "MinBloodLossPct", IhMinBloodLossPct));
		IhCrawlingQualifies = B("InjuredHoldUp", "CrawlingQualifies", IhCrawlingQualifies);
		IhCantStandQualifies = B("InjuredHoldUp", "CantStandQualifies", IhCantStandQualifies);
		IhWritheQualifies = B("InjuredHoldUp", "WritheQualifies", IhWritheQualifies);
		IhForceDropWhenDowned = B("InjuredHoldUp", "ForceDropWhenDowned", IhForceDropWhenDowned);
		IhBaseChance = Clamp01(F("InjuredHoldUp", "BaseChance", IhBaseChance));
		IhShockAdd = F("InjuredHoldUp", "ShockAdd", IhShockAdd);
		IhBloodAddPerPct = F("InjuredHoldUp", "BloodAddPerPct", IhBloodAddPerPct);
		IhGunArmAdd = F("InjuredHoldUp", "GunArmAdd", IhGunArmAdd);
		IhCloseM = Math.Max(1f, F("InjuredHoldUp", "CloseM", IhCloseM));
		IhCloseAdd = F("InjuredHoldUp", "CloseAdd", IhCloseAdd);
		IhBehindAdd = F("InjuredHoldUp", "BehindAdd", IhBehindAdd);
		IhGroundAdd = F("InjuredHoldUp", "GroundAdd", IhGroundAdd);
		IhCowardAdd = F("InjuredHoldUp", "CowardAdd", IhCowardAdd);
		IhBraveSub = F("InjuredHoldUp", "BraveSub", IhBraveSub);
		IhLoyalSub = F("InjuredHoldUp", "LoyalSub", IhLoyalSub);
		IhAllySub = F("InjuredHoldUp", "AllySub", IhAllySub);
		IhAllyCap = Clamp(I("InjuredHoldUp", "AllyCap", IhAllyCap), 0, 12);
		IhAllyRadius = Math.Max(4f, F("InjuredHoldUp", "AllyRadius", IhAllyRadius));
		IhGunOnMikeSub = F("InjuredHoldUp", "GunOnMikeSub", IhGunOnMikeSub);
		IhChanceMin = Clamp01(F("InjuredHoldUp", "ChanceMin", IhChanceMin));
		IhChanceMax = Clamp01(F("InjuredHoldUp", "ChanceMax", IhChanceMax));
		if (IhChanceMax < IhChanceMin)
		{
			IhChanceMax = IhChanceMin;
		}
		IhFakeSurrenderChance = Clamp01(F("InjuredHoldUp", "FakeSurrenderChance", IhFakeSurrenderChance));
		IhFakeSurrenderMs = Clamp(I("InjuredHoldUp", "FakeSurrenderMs", IhFakeSurrenderMs), 400, 8000);
		IhMoraleRadius = Math.Max(5f, F("InjuredHoldUp", "MoraleRadius", IhMoraleRadius));
		IhMoraleMs = Clamp(I("InjuredHoldUp", "MoraleMs", IhMoraleMs), 1000, 120000);
		IhMoraleAdd = F("InjuredHoldUp", "MoraleAdd", IhMoraleAdd);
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

	private void LoadPersist()
	{
		PersistLoose = B("Persist", "PersistLoose", PersistLoose);
		PersistSpawnM = Math.Max(20f, Math.Min(300f, F("Persist", "PersistSpawnM", PersistSpawnM)));
		PersistSaveMs = Clamp(I("Persist", "PersistSaveMs", PersistSaveMs), 500, 60000);
		PersistSettleMs = Clamp(I("Persist", "PersistSettleMs", PersistSettleMs), 0, 30000);
		PersistMax = Clamp(I("Persist", "PersistMax", PersistMax), 1, 16);
		PersistVisibleCore.Enabled = B("Persist", "VisibleRestore", d: true);
	}

	private void LoadPersistClean()
	{
		PersistCleanCore.Enabled = B("PersistClean", "Enabled", d: true);
		PersistCleanCore.MatchM = PersistCleanCore.ClampMatch(F("PersistClean", "MatchM", PersistCleanCore.MatchM));
		PersistCleanCore.MaxPerTick = PersistCleanCore.ClampMax(I("PersistClean", "MaxPerTick", PersistCleanCore.MaxPerTick));
		PersistCleanCore.DuplicateDelete = B("PersistClean", "DuplicateDelete", d: true);
	}

	private void LoadPersonality()
	{
		PersonalityCore.Enabled = B("Personality", "Enabled", d: true);
		PersonalityCore.CowardPct = PersonalityCore.ClampPct(I("Personality", "CowardPct", 12));
		Grit0160.On = B("Grit", "Tougher", d: true);
		Grit0160.CowardRatio = Math.Max(1, Math.Min(12, I("Grit", "CowardRatio", 4)));
		Grit0160.NormalRatio = Math.Max(1, Math.Min(12, I("Grit", "NormalRatio", 5)));
		Grit0160.StubbornRatio = Math.Max(1, Math.Min(12, I("Grit", "StubbornRatio", 6)));
		Grit0160.HardRatio = Math.Max(1, Math.Min(15, I("Grit", "HardRatio", 7)));
		Grit0160.GritAll = Math.Max(0, Math.Min(60, I("Grit", "GritAll", 15)));
		Grit0160.GritHard = Math.Max(0, Math.Min(80, I("Grit", "GritHard", 35)));
		PersonalityCore.StubbornPct = PersonalityCore.ClampPct(I("Personality", "StubbornPct", 8));
		PersonalityCore.CowardGritBonus = PersonalityCore.ClampBonus(I("Personality", "CowardGritBonus", 10));
		PersonalityCore.CowardRatio = PersonalityCore.ClampRatio(I("Personality", "CowardRatio", 2));
		PersonalityCore.CowardFleeSec = PersonalityCore.ClampSec(I("Personality", "CowardFleeSec", 20));
		PersonalityCore.StubbornHurtBelow = Math.Max(0f, Math.Min(1f, F("Personality", "StubbornHurtBelow", 0.5f)));
		PersonalityCore.CowardHurtBelow = Math.Max(0f, Math.Min(1f, F("Personality", "CowardHurtBelow", 0.7f)));
		PersonalityCore.TestForce = S("Personality", "TestForce", "");
	}

	private void LoadPin()
	{
		PinEnabled = B("Pin", "Enabled", PinEnabled);
		PinHoldMs = Clamp(I("Pin", "HoldMs", PinHoldMs), 100, 3000);
		PinLogPunches = B("Pin", "LogPunches", PinLogPunches);
		PinLogTiming = B("Pin", "LogTiming", PinLogTiming);
		PinTimingWarnMs = Math.Max(0.05f, F("Pin", "TimingWarnMs", PinTimingWarnMs));
		DazeBaseAdd = Math.Max(1f, F("Pin", "DazeBaseAdd", DazeBaseAdd));
		DazeRefDamage = Math.Max(1f, F("Pin", "DazeRefDamage", DazeRefDamage));
		DazeHeavyMult = Math.Max(0.5f, F("Pin", "DazeHeavyMult", DazeHeavyMult));
		DazeLightMult = Math.Max(0.1f, F("Pin", "DazeLightMult", DazeLightMult));
		DazeHeadMult = Math.Max(0.2f, F("Pin", "DazeHeadMult", DazeHeadMult));
		DazeBodyMult = Math.Max(0.1f, F("Pin", "DazeBodyMult", DazeBodyMult));
		DazeGroundBonus = Math.Max(1f, F("Pin", "DazeGroundBonus", DazeGroundBonus));
		DazeDecayPerSec = Math.Max(0f, F("Pin", "DazeDecayPerSec", DazeDecayPerSec));
		DazeBloodPerMissing10 = Math.Max(0f, F("Pin", "DazeBloodPerMissing10", DazeBloodPerMissing10));
		DazeConcussBonus = Math.Max(0f, F("Pin", "DazeConcussBonus", DazeConcussBonus));
		DazeShockMult = Math.Max(1f, F("Pin", "DazeShockMult", DazeShockMult));
		DazeWoundAdd = Math.Max(0f, F("Pin", "DazeWoundAdd", DazeWoundAdd));
		DazeExhaustMult = Math.Max(1f, F("Pin", "DazeExhaustMult", DazeExhaustMult));
		DazeDrunkMult = Math.Max(1f, F("Pin", "DazeDrunkMult", DazeDrunkMult));
		DazeThresholdBase = Math.Max(10f, F("Pin", "DazeThresholdBase", DazeThresholdBase));
		DazeToughBrave = Math.Max(0.5f, F("Pin", "DazeToughBrave", DazeToughBrave));
		DazeToughMid = Math.Max(0.5f, F("Pin", "DazeToughMid", DazeToughMid));
		DazeToughCoward = Math.Max(0.2f, F("Pin", "DazeToughCoward", DazeToughCoward));
		DazeToughHealth = F("Pin", "DazeToughHealth", DazeToughHealth);
		DazeToughMin = Math.Max(0.2f, F("Pin", "DazeToughMin", DazeToughMin));
		DazeToughMax = Math.Max(DazeToughMin, F("Pin", "DazeToughMax", DazeToughMax));
		PinConcussEnabled = false;
		PinConcussHeadOnly = B("Pin", "ConcussHeadOnly", PinConcussHeadOnly);
		PinPunchMinGapMs = Math.Max(50, Math.Min(2000, I("Pin", "PunchMinGapMs", PinPunchMinGapMs)));
		PinConcussMinGapMs = Math.Max(500, Math.Min(60000, I("Pin", "ConcussMinGapMs", PinConcussMinGapMs)));
		PinConcussEveryDaze = Math.Max(10f, F("Pin", "ConcussEveryDaze", PinConcussEveryDaze));
		PinConcussKoDaze = Math.Max(PinConcussEveryDaze, F("Pin", "ConcussKoDaze", PinConcussKoDaze));
		PinConcussKillDaze = Math.Max(PinConcussKoDaze, F("Pin", "ConcussKillDaze", PinConcussKillDaze));
		PinKeepHealthMin = Clamp(I("Pin", "KeepHealthMin", PinKeepHealthMin), 10, 500);
		PinTalkCoward = Math.Max(0.1f, F("Pin", "TalkCoward", PinTalkCoward));
		PinTalkMid = Math.Max(0.1f, F("Pin", "TalkMid", PinTalkMid));
		PinTalkBrave = Math.Max(0.1f, F("Pin", "TalkBrave", PinTalkBrave));
		PinLieChance = Clamp(I("Pin", "LieChance", PinLieChance), 0, 80);
		PinPromptHoldMs = Clamp(I("Pin", "PromptHoldMs", PinPromptHoldMs), 200, 2000);
		PinPromptAskName = S("Pin", "PromptAskName", PinPromptAskName);
		PinPromptTown = S("Pin", "PromptTown", PinPromptTown);
		PinPromptCamp = S("Pin", "PromptCamp", PinPromptCamp);
		PinPromptMen = S("Pin", "PromptMen", PinPromptMen);
		PinPromptLetGo = S("Pin", "PromptLetGo", PinPromptLetGo);
		PinPromptTie = S("Pin", "PromptTie", PinPromptTie);
		PinPromptKill = S("Pin", "PromptKill", PinPromptKill);
		PinClearLassoGround = B("Pin", "ClearLassoGround", PinClearLassoGround);
		BeatEnabled = B("BeatDown", "Enabled", BeatEnabled);
		BeatReachM = Math.Max(1f, Math.Min(6f, F("BeatDown", "ReachM", BeatReachM)));
		BeatFearBase = Math.Max(0f, F("BeatDown", "FearBase", BeatFearBase));
		BeatHeadMult = Math.Max(0f, F("BeatDown", "HeadMult", BeatHeadMult));
		BeatBodyMult = Math.Max(0f, F("BeatDown", "BodyMult", BeatBodyMult));
		BeatGroundMult = Math.Max(0f, F("BeatDown", "GroundMult", BeatGroundMult));
		BeatBloodPerMissing10 = Math.Max(0f, F("BeatDown", "BloodPerMissing10", BeatBloodPerMissing10));
		BeatWoundAdd = Math.Max(0f, F("BeatDown", "WoundAdd", BeatWoundAdd));
		BeatConcussBonus = Math.Max(0f, F("BeatDown", "ConcussBonus", BeatConcussBonus));
		BeatShockBonus = Math.Max(0f, F("BeatDown", "ShockBonus", BeatShockBonus));
		BeatNerveWeight = Math.Max(0f, F("BeatDown", "NerveWeight", BeatNerveWeight));
		BeatNerveMin = Math.Max(0.05f, F("BeatDown", "NerveMin", BeatNerveMin));
		BeatDiminish = Math.Max(0f, Math.Min(1f, F("BeatDown", "Diminish", BeatDiminish)));
		BeatDiminishFloor = Math.Max(0f, Math.Min(1f, F("BeatDown", "DiminishFloor", BeatDiminishFloor)));
		BeatWoundsCacheMs = Clamp(I("BeatDown", "WoundsCacheMs", BeatWoundsCacheMs), 250, 60000);
		BeatTerrifiedAt = Clamp(I("BeatDown", "TerrifiedAt", BeatTerrifiedAt), 1, 100);
		BeatBrokenAt = Clamp(I("BeatDown", "BrokenAt", BeatBrokenAt), BeatTerrifiedAt, 100);
		HeldBusEveryMs = Clamp(I("HoldUp", "HeldBusEveryMs", HeldBusEveryMs), 50, 2000);
		TalkStayM = Math.Max(0f, Math.Min(30f, F("HoldUp", "TalkStayM", TalkStayM)));
		SurrenderNoMercyMs = Clamp(I("Surrender", "NoMercyMs", SurrenderNoMercyMs), 0, 300000);
		SurrenderSafetyResetMs = Clamp(I("Surrender", "SafetyResetMs", SurrenderSafetyResetMs), 0, 60000);
		SurrenderMaxActiveMs = Clamp(I("Surrender", "MaxActiveMs", SurrenderMaxActiveMs), 5000, 180000);
		LoadColter();
	}

	private void LoadStayPut()
	{
		StayPutCore.Enabled = B("HoldWalk", "StayPut", d: true);
		StayPutCore.Fast = B("HoldWalk", "StayPutFast", d: true);
		StayPutCore.AfterMs = StayPutCore.ClampAfter(I("HoldWalk", "StayPutAfterMs", StayPutCore.DefaultAfter(StayPutCore.Fast)));
		StayPutCore.RelockMs = StayPutCore.ClampRelock(I("HoldWalk", "StayPutRelockMs", 2500));
		StayPutCore.MaxPlants = StayPutCore.ClampPlants(I("HoldWalk", "StayPutMaxPlants", 6));
		StayPutCore.RunSpeed = StayPutCore.ClampRun(F("HoldWalk", "StayPutRunSpeed", 1.5f));
	}

	private void LoadSurrender()
	{
		SurrenderEnabled = B("Surrender", "Enabled", SurrenderEnabled);
		SurrenderKey = Combo("Surrender", "Key", SurrenderKey);
		if (((uint)SurrenderKey & 0xFFFF0000u) != 0)
		{
			Log.Error("[Surrender] Key must be a single key, using K");
			SurrenderKey = Keys.K;
		}
		SurrenderHold = B("Surrender", "Hold", SurrenderHold);
		SurrenderHoldMs = Clamp(I("Surrender", "HoldMs", SurrenderHoldMs), 100, 3000);
		SurrenderDebounceMs = Clamp(I("Surrender", "DebounceMs", SurrenderDebounceMs), 50, 2000);
		SurrenderFocusGraceMs = Clamp(I("Surrender", "FocusGraceMs", SurrenderFocusGraceMs), 0, 3000);
		SurrenderUseControl = B("Surrender", "UseControl", SurrenderUseControl);
		SurrenderStallMs = Clamp(I("Surrender", "StallMs", SurrenderStallMs), 5000, 120000);
		AggroClearRadius = Math.Max(20f, Math.Min(500f, F("Surrender", "AggroClearRadius", AggroClearRadius)));
		RobTakeValuables = B("Surrender", "RobTakeValuables", RobTakeValuables);
		RobValuables = S("Surrender", "RobValuables", RobValuables);
		SurrenderMeleeGloat = B("Surrender", "MeleeGloat", SurrenderMeleeGloat);
		SurrenderMeleeCeasefireMs = Clamp(I("Surrender", "MeleeCeasefireMs", SurrenderMeleeCeasefireMs), 0, 120000);
		SurrenderPromptControl = S("Surrender", "PromptControl", SurrenderPromptControl);
		SurrenderPromptText = S("Surrender", "PromptText", SurrenderPromptText);
		SurrenderRadius = Math.Max(10f, Math.Min(150f, F("Surrender", "Radius", SurrenderRadius)));
		SurrenderAllowMounted = B("Surrender", "AllowMounted", SurrenderAllowMounted);
		SurrenderDropWeapon = B("Surrender", "DropWeapon", SurrenderDropWeapon);
		SurrenderForceNeutral = S("Surrender", "ForceNeutral", SurrenderForceNeutral).Trim().ToLowerInvariant();
		SurrenderNeutralAfterMs = Clamp(I("Surrender", "NeutralAfterMs", SurrenderNeutralAfterMs), 0, 10000);
		SurrenderDecideMs = Clamp(I("Surrender", "DecideMs", SurrenderDecideMs), 500, 20000);
		SurrenderCooldownMs = Clamp(I("Surrender", "CooldownMs", SurrenderCooldownMs), 0, 120000);
		SurrenderNoMercyMs = Clamp(I("Surrender", "NoMercyMs", SurrenderNoMercyMs), 0, 300000);
		SurrenderGraceMs = Clamp(I("Surrender", "GraceMs", SurrenderGraceMs), 0, 300000);
		SurrenderAimGraceMs = Clamp(I("Surrender", "AimGraceMs", SurrenderAimGraceMs), 0, 30000);
		SurrenderAimHoldMs = Clamp(I("Surrender", "AimHoldMs", SurrenderAimHoldMs), 0, 5000);
		SurrenderLawNearM = Math.Max(0f, Math.Min(100f, F("Surrender", "LawNearM", SurrenderLawNearM)));
		SurrenderBribe = B("Surrender", "Bribe", SurrenderBribe);
		SurrenderBribeKey = Combo("Surrender", "BribeKey", SurrenderBribeKey);
		if (((uint)SurrenderBribeKey & 0xFFFF0000u) != 0 || SurrenderBribeKey == Keys.K || SurrenderBribeKey == Keys.F6 || SurrenderBribeKey == Keys.E || SurrenderBribeKey == Keys.G)
		{
			Log.Error("[Surrender] BribeKey must be a single free key (not K, F6, E, G), using N");
			SurrenderBribeKey = Keys.N;
		}
		SurrenderBribeMinDollars = Clamp(I("Surrender", "BribeMinDollars", SurrenderBribeMinDollars), 0, 10000);
		SurrenderBribePct = Clamp(I("Surrender", "BribePct", SurrenderBribePct), 0, 100);
		SurrenderBreakRunSpeed = Math.Max(1.5f, F("Surrender", "BreakRunSpeed", SurrenderBreakRunSpeed));
		SurrenderRobWeight = W("Surrender", "RobWeight", SurrenderRobWeight);
		SurrenderBeatWeight = W("Surrender", "BeatWeight", SurrenderBeatWeight);
		SurrenderExecuteWeight = W("Surrender", "ExecuteWeight", SurrenderExecuteWeight);
		SurrenderLawArrestWeight = W("Surrender", "LawArrestWeight", SurrenderLawArrestWeight);
		SurrenderLawBeatWeight = W("Surrender", "LawBeatWeight", SurrenderLawBeatWeight);
		SurrenderLawExecuteWeight = W("Surrender", "LawExecuteWeight", SurrenderLawExecuteWeight);
		SurrenderGreedyRobBonus = W("Surrender", "GreedyRobBonus", SurrenderGreedyRobBonus);
		SurrenderHotheadBeatBonus = W("Surrender", "HotheadBeatBonus", SurrenderHotheadBeatBonus);
		SurrenderHotheadExecuteBonus = W("Surrender", "HotheadExecuteBonus", SurrenderHotheadExecuteBonus);
		SurrenderColdExecuteBonus = W("Surrender", "ColdExecuteBonus", SurrenderColdExecuteBonus);
		SurrenderProudBeatBonus = W("Surrender", "ProudBeatBonus", SurrenderProudBeatBonus);
		SurrenderCowardRobBonus = W("Surrender", "CowardRobBonus", SurrenderCowardRobBonus);
		SurrenderLoyalKilledBonus = W("Surrender", "LoyalKilledBonus", SurrenderLoyalKilledBonus);
		SurrenderGrudgeLine = Clamp(I("Surrender", "GrudgeLine", SurrenderGrudgeLine), 0, 100);
		SurrenderGrudgeExecuteBonus = W("Surrender", "GrudgeExecuteBonus", SurrenderGrudgeExecuteBonus);
		SurrenderKilledManExecuteBonus = W("Surrender", "KilledManExecuteBonus", SurrenderKilledManExecuteBonus);
		SurrenderKilledMenCap = Clamp(I("Surrender", "KilledMenCap", SurrenderKilledMenCap), 0, 50);
		SurrenderBrokeBeforeExecuteBonus = W("Surrender", "BrokeBeforeExecuteBonus", SurrenderBrokeBeforeExecuteBonus);
		SurrenderRobPercent = Clamp(I("Surrender", "RobPercent", SurrenderRobPercent), 0, 100);
		SurrenderRobMinCents = Math.Max(0, I("Surrender", "RobMinCents", SurrenderRobMinCents));
		SurrenderRobMaxCents = Math.Max(SurrenderRobMinCents, I("Surrender", "RobMaxCents", SurrenderRobMaxCents));
		SurrenderBeatMeleeMs = Clamp(I("Surrender", "BeatMeleeMs", SurrenderBeatMeleeMs), 0, 20000);
		SurrenderBeatKoMs = Clamp(I("Surrender", "BeatKoMs", SurrenderBeatKoMs), 1000, 60000);
		SurrenderBeatDamage = Clamp(I("Surrender", "BeatDamage", SurrenderBeatDamage), 0, 500);
		SurrenderBeatMinHealth = Clamp(I("Surrender", "BeatMinHealth", SurrenderBeatMinHealth), 1, 1000);
		SurrenderBeatFade = B("Surrender", "BeatFade", SurrenderBeatFade);
		SurrenderArrestStartMs = Clamp(I("Surrender", "ArrestStartMs", SurrenderArrestStartMs), 1000, 60000);
		SurrenderArrestFallback = S("Surrender", "ArrestFallback", SurrenderArrestFallback).Trim().ToLowerInvariant();
		SurrenderFineMinCents = Math.Max(0, I("Surrender", "FineMinCents", SurrenderFineMinCents));
		SurrenderFineMaxCents = Math.Max(SurrenderFineMinCents, I("Surrender", "FineMaxCents", SurrenderFineMaxCents));
		ArrestJail06150 = B("Surrender", "ArrestJail", ArrestJail06150);
		AssessSideFix06151 = B("Assess", "SideFix", AssessSideFix06151);
		DownedCeasefireSync06152 = B("Surrender", "DownedCeasefireSync", DownedCeasefireSync06152);
		RunBreakGrace06153 = B("Surrender", "RunBreakGrace", RunBreakGrace06153);
		LawCrewBrave06154 = B("CrewHostages", "LawBrave", LawCrewBrave06154);
		ArrestKeepsWounds06150 = B("Surrender", "ArrestKeepsWounds", ArrestKeepsWounds06150);
		JailBaseHours06150 = Math.Max(0, Math.Min(24, I("Surrender", "JailBaseHours", JailBaseHours06150)));
		JailDollarsPerHour06150 = Math.Max(1, Math.Min(1000, I("Surrender", "JailDollarsPerHour", JailDollarsPerHour06150)));
		SurrenderExecuteDelayMs = Clamp(I("Surrender", "ExecuteDelayMs", SurrenderExecuteDelayMs), 0, 15000);
	}

	private int W(string s, string k, int d)
	{
		return Clamp(I(s, k, d), 0, 1000);
	}

	private void LoadUnarmed()
	{
		UnarmedCore.Enabled = B("Unarmed", "Enabled", d: true);
		UnarmedCore.GritPart = B("Unarmed", "GritPart", d: true);
		UnarmedCore.RefusePart = B("Unarmed", "RefusePart", d: true);
		UnarmedCore.ScanPart = B("Unarmed", "ScanPart", d: true);
		UnarmedCore.IncludeNemesis = B("Unarmed", "IncludeNemesis", d: true);
		UnarmedCore.GritDiscount = UnarmedCore.ClampGrit(I("Unarmed", "UnarmedGrit", 20));
		UnarmedCore.BraveCap = UnarmedCore.ClampCap(I("Unarmed", "BraveCap", 60));
		UnarmedCore.ChargeChance = UnarmedCore.ClampPct(I("Unarmed", "ChargeChance", 12));
		UnarmedCore.BraveThreshold = UnarmedCore.ClampBrave(I("Unarmed", "BraveThreshold", 75));
		UnarmedCore.NormalRunPct = UnarmedCore.ClampPct(I("Unarmed", "NormalRunPct", 100));
		UnarmedCore.GraceSec = UnarmedCore.ClampSec(I("Unarmed", "GraceSec", 2), 0, 30);
		UnarmedCore.FleeSec = UnarmedCore.ClampSec(I("Unarmed", "FleeSec", 20), 5, 120);
		UnarmedCore.MaxRuns = UnarmedCore.ClampSec(I("Unarmed", "MaxRuns", 5), 1, 20);
		UnarmedCore.ScanM = UnarmedCore.ClampM(F("Unarmed", "ScanM", 40f), 5f, 120f);
		UnarmedCore.ChargeMaxM = UnarmedCore.ClampM(F("Unarmed", "ChargeMaxM", 10f), 3f, 40f);
		UnarmedCore.CrewThreatM = UnarmedCore.ClampM(F("Unarmed", "CrewThreatM", 15f), 3f, 60f);
	}

	private void LoadUnarmedWeights()
	{
		UnarmedWeightsCore.Enabled = B("UnarmedWeights", "Enabled", d: true);
		UnarmedWeightsCore.BaseFlee = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "BaseFlee", 40));
		UnarmedWeightsCore.BaseSur = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "BaseSurrender", 35));
		UnarmedWeightsCore.BaseStay = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "BaseStay", 20));
		UnarmedWeightsCore.BaseCharge = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "BaseCharge", 3));
		UnarmedWeightsCore.CowFlee = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "CowardFlee", 50));
		UnarmedWeightsCore.CowSur = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "CowardSurrender", 15));
		UnarmedWeightsCore.CowStay = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "CowardStay", 20));
		UnarmedWeightsCore.StbFlee = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "StubbornFlee", 20));
		UnarmedWeightsCore.StbSur = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "StubbornSurrender", 25));
		UnarmedWeightsCore.StbStay = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "StubbornStay", 30));
		UnarmedWeightsCore.StbCharge = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "StubbornCharge", 12));
		UnarmedWeightsCore.NumbersPct = UnarmedWeightsCore.ClampPct(I("UnarmedWeights", "NumbersPct", 100));
		UnarmedWeightsCore.PhaseStay = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "PhaseStay", 10));
		UnarmedWeightsCore.PhaseSur = UnarmedWeightsCore.ClampW(I("UnarmedWeights", "PhaseSurrender", 5));
		UnarmedWeightsCore.SingleDecision = B("UnarmedWeights", "SingleDecision", d: true);
		UnarmedWeightsCore.StayPressureM = UnarmedWeightsCore.ClampPressureM(I("UnarmedWeights", "StayPressureM", 2));
		UnarmedWeightsCore.HurtPct = UnarmedWeightsCore.ClampHurtPct(I("UnarmedWeights", "HurtPct", 90));
		UnarmedWeightsCore.PhaseSec = UnarmedWeightsCore.ClampPhaseSec(I("UnarmedWeights", "PhaseSec", 8));
	}

	private void LoadWrithe()
	{
		WritheCore.HogtieEnabled = B("Writhe", "HogtieEnabled", d: true);
		WritheCore.CloseTalkLog = B("Writhe", "CloseTalkLog", d: true);
	}

	private void LoadWoundsCondition()
	{
		WcEnabled = B("WoundsCondition", "Enabled", WcEnabled);
		WcCacheMs = Clamp(I("WoundsCondition", "CacheMs", WcCacheMs), 100, 5000);
		WcBloodPerPct = F("WoundsCondition", "BloodPerPct", WcBloodPerPct);
		WcShockStep = F("WoundsCondition", "ShockStep", WcShockStep);
		WcShock2 = F("WoundsCondition", "ShockClass2LossPct", WcShock2);
		WcShock3 = F("WoundsCondition", "ShockClass3LossPct", WcShock3);
		WcShock4 = F("WoundsCondition", "ShockClass4LossPct", WcShock4);
		WcOrgan = F("WoundsCondition", "Organ", WcOrgan);
		WcArtery = F("WoundsCondition", "Artery", WcArtery);
		WcFracture = F("WoundsCondition", "Fracture", WcFracture);
		WcLimb = F("WoundsCondition", "Limb", WcLimb);
		WcLegExtra = F("WoundsCondition", "LegExtra", WcLegExtra);
		WcConcussion = F("WoundsCondition", "Concussion", WcConcussion);
		WcCantStand = F("WoundsCondition", "CantStand", WcCantStand);
		WcDown = F("WoundsCondition", "Down", WcDown);
		WcTreatedMult = F("WoundsCondition", "TreatedMult", WcTreatedMult);
	}

	private void LoadMod35()
	{
		HurtHIsWounds = B("Mod35", "HurtHIsWounds", HurtHIsWounds);
		HurtBloodLossPct = F("Mod35", "HurtBloodLossPct", HurtBloodLossPct);
		HurtAltControl = S("Mod35", "HurtAltControl", HurtAltControl);
		CarryKoRetryMs = Clamp(I("Mod35", "CarryKoRetryMs", CarryKoRetryMs), 500, 30000);
		HoldWalkGuard = B("HoldWalk", "HoldWalkGuard", HoldWalkGuard);
		HoldWalkSpeed = F("HoldWalk", "HoldWalkSpeed", HoldWalkSpeed);
		HoldWalkRelockMs = Clamp(I("HoldWalk", "HoldWalkRelockMs", HoldWalkRelockMs), 200, 10000);
		FrozenAimGraceMs = Clamp(I("HoldWalk", "FrozenAimGraceMs", FrozenAimGraceMs), 0, 60000);
		ApiReleaseNoHoldupMs = Clamp(I("HoldWalk", "ApiReleaseNoHoldupMs", ApiReleaseNoHoldupMs), 0, 60000);
	}

	private void LoadNames0134()
	{
		Names0134.RealNames = B("Names", "RealNames", d: true);
	}

	private void LoadSurrender0135()
	{
		UnarmedMatesRule.Enabled = B("UnarmedMates", "Enabled", d: true);
		UnarmedMatesRule.SkipDiscount = B("UnarmedMates", "SkipDiscount", d: true);
		UnarmedMatesRule.RadiusM = UnarmedMatesRule.ClampRadius((int)F("UnarmedMates", "RadiusM", 30f));
		// 0.6.160 (Mike 14 Dec 02:47 "sometimes they trigger it at random"): no automatic kneel - kneel only on your order. The live ini has Enabled=true, so a new key decides: [GritKneel] AutoKneel=true restores it.
		GritKneel0135.Enabled = B("GritKneel", "Enabled", d: true) && B("GritKneel", "AutoKneel", d: false);
		HandsUpCombat0135.Enabled = B("HandsUpCombat", "Enabled", d: true);
		CaptiveDownCore.SpineStay = B("SpineStay", "Enabled", d: true);
		AimKeepRule.Enabled = B("AimKeep", "Enabled", d: true);
		AimKeepRule.KeepMs = AimKeepRule.ClampKeep((int)F("AimKeep", "KeepMs", 120000f));
		GateFacts0135.Enabled = B("GateLog", "Enabled", d: true);
		DownedGivesUpRule.Enabled = B("Surrender", "DownedOutnumberedGivesUp", d: true);
	}
}


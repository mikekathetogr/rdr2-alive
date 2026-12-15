using HostageMod.Api;
using RDR2.Math;

namespace HostageMod;

internal sealed class Hostage
{
	public int Ped;

	public int MapBlip;

	public int DisarmDeadline;

	public int DisarmDropAt;

	public int FallCuffAt;

	public bool Downed;

	public int DownedSince;

	public int DownedClearAt;

	public bool DiedTied;

	public int DownCuffAt;

	public bool MountRecuffed;

	public bool FallRecoveryAttempted;

	public int FallTries;

	public int FallNextTry;

	public bool PreferNativeHogtieRope;

	public int ShoveUntil;

	public int SgAt;

	public int ShoveEndedAt;

	public int BumpReissues;

	public int FleeGuardAt;

	public int ShoveStartAt;

	public Vector3 ShoveFrom;

	public Vector3? WalkAheadTarget;

	public float WalkAheadHeading;

	public int Index;

	public HostageState State;

	public HostageOrder Order;

	public CaptureSource Source;

	public uint OriginalRelGroup;

	public bool CaptiveRelSet;

	public int GrabReattachAt;

	public int GrabReattachN;

	public int CapturedAt;

	public bool NativeCuffed;

	public bool OverlayWanted;

	public string OverlayDict;

	public string OverlayName;

	public int NextOverlayCheck;

	public int OverlayLastApply;

	public int OverlayMisses;

	public int OverlayWindowStart;

	public int OverlayAppliesInWindow;

	public int OverlayForceAt;

	public bool OverlaySoft;

	public bool OverlaySuspended;

	public int CuffReapplies;

	public int CuffWindowStart;

	public bool CuffReapplyOff;

	public bool VanillaHogtied;

	public int WristRope;

	public int PhysRope;

	public uint DropFailHash;

	public int DropFails;

	public int CombatClearAt;

	public bool WoundsSinking;

	public bool SinkCached;

	public int SinkPollAt;

	public int PhysRopeNextTry;

	public int PhysRopeCheckAt;

	public float PhysRopeLen;

	public int NextRopeTry;

	public int RopeLoadDeadline;

	public int FallState;

	public int FallAt;

	public int FallCheckAt;

	public HostageOrder OrderBeforeFall;

	public int MountHorse;

	public int MountSeatUsed;

	public int MountStartedAt;

	public int MountFallbackAt;

	public bool MountWarped;

	public bool MountCuffLifted;

	public bool MountWasSeated;

	public int MountSeatedAt;

	public bool NoCuffOnMount;

	public bool ArrestPending;

	public int ArrestTask;

	public int ArrestTaskAt;

	public int ArrestTaskSeenAt;

	public Vector3 ArrestStartPos;

	public int CrewCaptor;

	public bool Grabbed;

	public bool GrabVanilla;

	public bool GrabWasCuffed;

	public int GrabAt;

	public int GrabLastSeen;

	public HostageState GrabPrior;

	public HostageOrder GrabPriorOrder;

	public bool GrabScripted;

	public int GrabNextRefresh;

	public bool GrabAttached;

	public bool GrabWalkClip;

	public bool RearGrappleAiming;

	public int GrabClipAt;

	public int GrabCuffCheckAt;

	public int GrabOverlayAt;

	public string GrabMode;

	public int GrabReleaseAt;

	public string PendingAnimDict;

	public string PendingAnimName;

	public int PendingAnimFlags;

	public int PendingAnimDeadline;

	public int VerifyHogtieAt;

	public int HogtieRetries;

	public bool HogtieWanted;

	public int MountCheckAt;

	public HostageOrder OrderAfterDismount;

	public int GettingUpUntil;

	public string GetUpDict;

	public string GetUpName;

	public string GetUpPlayerName;

	public int GetUpLoadDeadline;

	public int GetUpLenMs;

	public bool HasOrderAfterGetUp;

	public HostageOrder OrderAfterGetUp;

	public int NextRestraintCheck;

	public float LookAwayMs;

	public float FarMs;

	public float AllyMs;

	public float AimMs;

	public bool AlliesNear;

	public string EscapeReason;

	public bool ExecutionArmed;

	public int RopeId;

	public int AnchorObj;

	public int NooseObj;

	public int HangStart;

	public int HangHealthStart;

	public int NextRagdoll;

	public int DeadAt;

	public bool Finished;

	public bool WeOwnPersistence;

	public bool MetalCuffs;

	public int CuffProp;

	public int CuffPropBone = -1;

	public int NextCuffPropTry;

	public int CuffPropLoadDeadline;

	public int CuffCheckAt;

	public int LieKoAt;

	public int LastFleeCancel;

	public int TiedWalkBlockAt;

	public int TiedPlantAt;

	public int TiedRelCheckAt;

	public int HitBackClearAt;

	public int PushSeenAt;

	public int FleeCancels;

	public int LastEscapeAt;

	public bool CuffsStay;

	public bool CuffRunner;

	public string PersistId;

	public float LastX;

	public float LastY;

	public float LastZ;

	public float LastHeading;

	public bool LastPosValid;

	public Vector3 Pos => N.Coords(Ped);

	public string Label => "Hostage " + Index;

	public string Shown => Names0134Bus.Shown(this);
}

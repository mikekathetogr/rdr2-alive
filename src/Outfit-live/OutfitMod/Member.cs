using System.Collections.Generic;

namespace OutfitMod;

public sealed class Member
{
	public string Id;

	public string Name;

	public string Temper;

	public string Faction;

	public string State = "home";

	public string HeldBy;

	public string HomeDistrict;

	public string DiedHow;

	public string DiedWhere;

	public string SpyOn;

	public int SpyDaysIn;

	public string Snatch;

	public long HeldSinceMin;

	public int HoldStage;

	public long HoldStepMin;

	public long HoldWarnMin;

	public uint Model;

	public int Loyalty = 50;

	public long JoinedMin;

	public long RecoverUntilMin;

	public List<string> Handed = new List<string>();

	public bool StdKit;

	public List<string> Guns = new List<string>();

	public uint OutfitHash;

	public int Preset = -1;

	public int Accuracy = -1;

	public int Nerve = -1;

	public string RescueDistrict;

	public float RescueX;

	public float RescueY;

	public float RescueZ;

	public float RescueRecvX;

	public float RescueRecvY;

	public bool RescueRecvSet;

	public bool RescueHeard;

	public long RescueNewsMin;

	public float KidnapX;

	public float KidnapY;

	public float KidnapZ;

	public bool KidnapSet;

	public bool KidnapRelaxed;

	public string KidnapSrc;

	public string NemId;

	public string AcqId;

	public string Origin;

	public List<string> Traits = new List<string>();

	public int Kills;

	public int Xp;

	public int HonorLean;

	public bool Defected;

	public long LastRodeDay;

	public float PostX;

	public float PostY;

	public float PostZ;

	public float PostH;

	public long PostEtaMin;

	public float PostFromX;

	public float PostFromY;

	public bool PostSnap;

	public string PostPlace;

	public int Medic = -1;

	public int MedicJobs;

	public double MedicXp;

	public long LastPaperTreatMin;

	public string HorseModel;

	public bool HorseLost;

	public int Bandages = -1;

	public bool Vest;

	public string HoldCampKind;

	public string HoldCampLabel;

	public bool HoldFix07416;

	public bool Abandoned;

	public bool AbandonHeard;

	public long AbandonedMin;
}

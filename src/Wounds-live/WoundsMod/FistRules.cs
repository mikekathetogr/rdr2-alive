namespace WoundsMod;

public sealed class FistRules
{
	public bool Enabled = true;

	public int LegacyHeadHitsToKO = 4;

	public float WeightForce = 0.5f;

	public float WeightAccuracy = 0.5f;

	public float QMax = 1.5f;

	public float ZoneMultChin = 1.6f;

	public float ZoneMultHead = 1f;

	public float ZoneMultBody = 0.35f;

	public float ZoneMultLimb = 0.15f;

	public float GlancingAccuracy = 0.4f;

	public float NoGeometryAccuracy = 0.7f;

	public float DazePerQ = 18f;

	public float BodyDazeFactor = 0.5f;

	public float BodyMaxDazePerHit = 5f;

	public float LimbDazeFactor = 0.1f;

	public float StageLight = 25f;

	public float StageDizzy = 50f;

	public float StageHeavy = 75f;

	public float StageKO = 100f;

	public float ToughnessJitter = 0.15f;

	public float DazeRecoverDelaySec = 5f;

	public float DazeDecayPerSec = 2f;

	public float ChinMinQ = 1f;

	public float ChinBaseChance = 0.04f;

	public float ChinPerQ = 0.2f;

	public float ChinMaxChance = 0.25f;

	public float KoWakeDaze = 40f;

	public int KoSeconds;

	public bool AppliesToPlayer;

	public float DizzyMissChance = 0.25f;

	public bool StaggerFx = true;

	public bool ChinKoEnabled = true;

	public int StaggerMs = 500;

	public int DizzyMs = 1000;

	public int HeavyMs = 1800;

	public int StaggerGapMs = 2500;

	public int DizzyGapMs = 3000;

	public int HeavyGapMs = 3500;

	public float RefDamage = 15f;

	public float CleanRadiusM = 0.25f;

	public float GlanceRadiusM = 0.6f;

	public float ChinZMin = -0.16f;

	public float ChinZMax = -0.02f;

	public float ChinMaxDistM = 0.45f;

	public float ChinFrontCos = 0.6f;

	public bool DebugLines = true;

	public bool UpperEnabled = true;

	public bool UpperKoEnabled = true;

	public int UpperWindowMs = 350;

	public float UpperMinRiseM = 0.18f;

	public float UpperMinUpShare = 0.5f;

	public float UpperFrontCos = 0.5f;

	public float UpperMaxDistM = 0.55f;

	public float UpperDzMin = -0.5f;

	public float UpperDzMax = 0.1f;

	public float UpperZoneMult = 1.6f;

	public float UpperDazeMult = 1.25f;

	public float UpperBaseChance = 0.04f;

	public float UpperPerF = 0.4f;

	public float UpperMaxChance = 0.6f;

	public bool ChinDazeAsHead = true;

	// 0.9.9.88 (Mike 22:42): "its all about punch placement ... liver shots, jaw shots, yeah sure. random shots shouldnt do dmg especially during a fight on adrenaline".
	public bool Placement = true;

	public float ZoneMultLiver = 1.4f;

	public float ZoneMultPlexus = 1.1f;

	public float ZoneMultTemple = 1.3f;

	public float LiverAccuracy = 0.9f;

	public float LiverFoldBase = 0.15f;

	public float LiverFoldPerQ = 0.45f;

	public float LiverFoldMax = 0.7f;

	public int LiverFoldMs = 4000;

	public float PlexusWindBase = 0.3f;

	public float PlexusWindPerQ = 0.4f;

	public float PlexusWindMax = 0.8f;

	public int PlexusWindMs = 1800;

	public float TempleBase = 0.03f;

	public float TemplePerQ = 0.15f;

	public float TempleMax = 0.2f;

	public float TempleSideCos = 0.45f;

	public float AdrenalineBodyFactor = 0.4f;

	public float PlexusLatM = 0.09f;

	public float PlexusDzMin = 0f;

	public float PlexusDzMax = 0.2f;

	public float LiverLatMin = 0.05f;

	public float LiverLatMax = 0.25f;

	public float LiverDzMin = -0.12f;

	public float LiverDzMax = 0.1f;

	public float BodyMaxDistM = 0.45f;

	public bool FixStageOrder()
	{
		if (StageLight > 0f && StageLight < StageDizzy && StageDizzy < StageHeavy && StageHeavy < StageKO)
		{
			return false;
		}
		StageLight = 25f;
		StageDizzy = 50f;
		StageHeavy = 75f;
		StageKO = 100f;
		return true;
	}
}

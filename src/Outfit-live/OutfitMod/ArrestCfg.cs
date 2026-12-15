namespace OutfitMod;

internal sealed class ArrestCfg
{
	public bool Enabled = true;

	public float RangeM = 28f;

	public float MinDistM = 2.5f;

	public float ChallengeM = 14f;

	public float HoldMinM = 5f;

	public float HoldMaxM = 10f;

	public float PlayerLeaveM = 60f;

	public float HandoffAimM = 30f;

	public float HandoffNearM = 2.5f;

	public float MountedMaxM = 10f;

	public int RecentHitMs = 15000;

	public int TimeoutSec = 90;

	public int MaxSimultaneous = 2;

	public int SurrenderBasePct = 72;

	public int ChaseMs = 25000;

	public int MaxChallenges = 2;

	public bool HoldFirePrefersArrest = true;
}

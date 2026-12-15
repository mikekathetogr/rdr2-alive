namespace Favors.Core;

internal sealed class MissionsConfig
{
	public bool Enabled = true;

	public int Decoys = 3;

	public int Guards = 2;

	public int Hours = 8;

	public float SpawnM = 220f;

	public float ArriveM = 70f;

	public float AbandonM = 450f;

	public float DespawnM = 320f;

	public float EscapeM = 200f;

	public float IdAimM = 25f;

	public float IdNearM = 4f;

	public float LoudM = 90f;

	public float SeenM = 15f;

	public float GiverTalkM = 3f;

	public float GiverSpawnM = 180f;

	public int PayDebt = 40;

	public int PayWitness = 35;

	public int PayDeserter = 30;

	public int QuietBonus = 20;

	public int WrongKillCost = 10;

	public int ShareQuiet = 3;

	public int ShareLoud = 2;

	public int ShareFail;

	public double StandingScale = 0.5;

	public int StepAwayEverySec = 100;

	public int StepAwaySec = 40;

	public bool RotateFavors = true;

	public float MaxTargetM = 1500f;

	public string AvoidSiteId = "";

	public bool TargetsDailyLife = true;
}

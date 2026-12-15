namespace HostageMod;

public sealed class MindRules
{
	public float CloseDistance = 4f;

	public float ArmedPressureHealth = 0.65f;

	public float LawWoundedHealth = 0.6f;

	public float EnemyWoundedHealth = 0.5f;

	public float RefuseHealth = 0.7f;

	public int ArmedMinAimMs = 7000;

	public int FearPressureAt = 60;

	public int FearBreaksAt = 85;

	public int AngerDrawAt = 70;

	public int BraveryDrawAt = 75;

	public int RefuseAllies = 1;

	public int LawMinPressure = 4;

	public int EnemyMinPressure = 3;

	public int ArmedClassMinPressure = 3;

	public int ArmedMinPressure = 2;

	public bool ArmedRequirePressure = true;

	public bool ArmedRefuseEnabled = true;

	public bool SurroundPressure = true;

	public bool AlliesOutnumberedIgnored = true;

	public int OutnumberRatio = 3;

	public int SurroundNear = 3;

	public int SurroundMid = 5;

	public int SurroundFull = 8;

	public float SurroundRangeM = 20f;

	public float AlliesHealthyHealth = 0.65f;

	public int SurroundAimNearMs = 5000;

	public int SurroundAimMidMs = 3000;

	public int SurroundAimFullMs = 1500;

	public int SurroundFearSkipAt = 8;
}

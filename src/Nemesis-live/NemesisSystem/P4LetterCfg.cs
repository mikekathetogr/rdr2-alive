namespace NemesisSystem;

internal sealed class P4LetterCfg
{
	public bool Enabled = true;

	public bool Cattle = true;

	public bool HoldOnTimeJump = true;

	public bool Join = true;

	public bool LieTraps = true;

	public int MinCattle = 4;

	public int MaxCattle = 8;

	public int CutPct = 25;

	public int JumpGameMin = 45;

	public int HoldLeadGameMin = 20;

	public float CleanupM = 400f;

	public bool IntelEnabled = true;

	public int LetterLieChance = 2;

	public int ToldLieChance = 10;
}

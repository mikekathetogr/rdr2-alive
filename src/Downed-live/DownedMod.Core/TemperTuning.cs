namespace DownedMod.Core;

public sealed class TemperTuning
{
	public int DefaultGangTemper = 50;

	public int OtherTemper = 45;

	public int CouragePerRank = 3;

	public int PerFriendDead = 6;

	public int MaxFriendsCounted = 5;

	public int JitterRange = 8;

	public int RobBelow = 45;

	public int PrisonerBelow = 72;

	public int PleadDrop = 25;

	public bool AllowRob = true;

	public bool AllowPrisoner = true;

	public bool AllowExecute = true;

	public bool AllowArrest = true;

	public bool LawEverExecutes;

	public int LawExecuteTemper = 101;
}

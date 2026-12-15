namespace WoundsMod;

public static class Bones
{
	public const int Head = 21030;

	public const int Neck0 = 14283;

	public const int Neck1 = 14284;

	public const int Neck2 = 14285;

	public const int Pelvis = 56200;

	public const int SpineRoot = 11569;

	public const int Spine0 = 14410;

	public const int Spine1 = 14411;

	public const int Spine2 = 14412;

	public const int Spine3 = 14413;

	public const int Spine4 = 14414;

	public const int Spine5 = 14415;

	public const int Spine6 = 14416;

	public const int LClavicle = 30226;

	public const int RClavicle = 54802;

	public const int LUpperArm = 37873;

	public const int LForearm = 53675;

	public const int LHand = 34606;

	public const int RUpperArm = 46065;

	public const int RForearm = 54187;

	public const int RHand = 22798;

	public const int LThigh = 65478;

	public const int LCalf = 55120;

	public const int LFoot = 45454;

	public const int RThigh = 6884;

	public const int RCalf = 43312;

	public const int RFoot = 33646;

	public static readonly int[] Snapshot = new int[24]
	{
		21030, 14283, 56200, 14410, 14411, 14412, 14413, 14414, 14415, 14416,
		30226, 54802, 37873, 53675, 34606, 46065, 54187, 22798, 65478, 55120,
		45454, 6884, 43312, 33646
	};

	public static readonly int[] SpineChain = new int[9] { 56200, 14410, 14411, 14412, 14413, 14414, 14415, 14416, 14283 };
}

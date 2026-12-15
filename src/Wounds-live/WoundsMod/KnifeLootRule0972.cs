namespace WoundsMod;

internal static class KnifeLootRule0972
{
	public static bool Enabled = true;

	public static bool ReleaseMission = true;

	public static float RangeM = 40f;

	public static int SettleMs = 1500;

	public static int RetryMs = 1000;

	public static int ForgetMs = 20000;

	public static float PickupNearM = 2.5f;

	public static float DiagRadiusM = 5f;

	public const uint Phantom = 1549070292u;

	public static readonly uint[] Firearms = new uint[48]
	{
		1534638301u, 2239809086u, 1252941818u, 1701864918u, 34411519u, 4111948705u, 2077870112u, 1905553950u, 2511488402u, 2823250668u,
		3195419004u, 379542007u, 2801701941u, 514487158u, 3378653015u, 2410574779u, 3372831782u, 383145463u, 4125368447u, 1240907314u,
		2206520830u, 1055711880u, 127400949u, 600245965u, 2212320791u, 1363884449u, 36703333u, 13903789u, 1529685685u, 132728264u,
		389133414u, 2075992054u, 1845380267u, 38266755u, 1999408598u, 2577544200u, 1676963302u, 3724000286u, 1845102363u, 575725904u,
		834124286u, 1674213418u, 392538360u, 3196921446u, 1838922096u, 1402226560u, 3788682007u, 1311933014u
	};

	public const int Wait = 0;

	public const int Release = 1;

	public const int Drop = 2;

	public const int Done = 3;

	public const int Forget = 4;

	public static bool IsFirearm(uint w)
	{
		if (w == 0)
		{
			return false;
		}
		uint[] firearms = Firearms;
		for (int i = 0; i < firearms.Length; i++)
		{
			if (firearms[i] == w)
			{
				return true;
			}
		}
		return false;
	}

	public static int AfterDeath(bool on, int msSinceDeath, bool ownsAny, bool pickupNear, bool mission, bool heldByMod, bool released, int msSinceRelease, bool dropped)
	{
		if (!on)
		{
			return 3;
		}
		if (msSinceDeath < 0 || msSinceDeath < SettleMs)
		{
			return 0;
		}
		if (msSinceDeath > ForgetMs)
		{
			return 4;
		}
		if (!ownsAny || pickupNear || dropped)
		{
			return 3;
		}
		if (ReleaseMission && mission && !heldByMod && !released)
		{
			return 1;
		}
		if (released && msSinceRelease >= 0 && msSinceRelease < RetryMs)
		{
			return 0;
		}
		return 2;
	}

	public static string Judge(int gunsAtDeath, bool pickupNear, bool stillOwns, bool missionNow, out string why)
	{
		why = null;
		if (gunsAtDeath == 0)
		{
			why = "he had no real gun - spawn an armed man";
			return "INFO";
		}
		if (pickupNear)
		{
			return "PASS";
		}
		if (stillOwns && !missionNow)
		{
			why = "gun still on him, corpse is the game's (vanilla loot should offer it)";
			return "PASS";
		}
		why = (stillOwns ? "gun still on him and the corpse is still a mission entity" : "gun left him and nothing lies on the ground");
		return "FAIL";
	}
}

using System.Collections.Generic;

namespace OutfitMod;

public sealed class DistrictState
{
	public string Key;

	public string Holder;

	public double You;

	public double Enemy;

	public bool Owned;

	public bool Seeded;

	public bool HasHideout;

	public float HideX;

	public float HideY;

	public float HideZ;

	public long LastCollectDay;

	public int Kills;

	public int Raids;

	public long LastOffscreenDay;

	public int HeldOff;

	public int Overrun;

	public string PushScene;

	public string PushGang;

	public string PushWho;

	public long PushSceneUntil;

	public long CutUntilMin;

	public int CutPct;

	public bool Deal;

	public long DealSinceMin;

	public long OwnedSinceMin;

	public long LastPayoffMin;

	public long NextDealTryMin;

	public long LeanUntilMin;

	public long LastPresenceDay;

	public int PresenceHours;

	public long HitUntilMin;

	public string HitBy;

	public long FixerDay;

	public int FixerCount;

	public bool LpOn;

	public long LpAboveSinceMin;

	public long LpBrokenUntilMin;

	public string LpBrokeWhy;

	public Dictionary<string, ShopDeal> Shops;

	public double Respect;

	public double Fear;

	public double Alert;

	public long AlertDay;

	public double Econ = -1.0;

	public long EconDay;

	public long NextFavourMin;

	public int FavoursDone;

	public int FavoursFailed;
}

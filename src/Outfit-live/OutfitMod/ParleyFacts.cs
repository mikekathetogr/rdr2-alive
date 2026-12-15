using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class ParleyFacts
{
	public string Who;

	public string Gang;

	public string GangName;

	public string Town;

	public int TributeDollars;

	public int PurseDollars;

	public int TributeRespect;

	public int OnSightCutDays;

	public long OnSightLeftMin;

	public bool HandsUp;

	public int CrewNear;

	public int RivalsNear;

	public float OutnumberRatio = 1.5f;

	public bool WarRow;

	public bool AtWar;

	public Action Truce;

	public Action Tribute;

	public Action Interrogate;

	public Action Trade;

	public Action Recruit;

	public Action Challenge;

	public Action War;

	public string InterrogateWhy;

	public Func<List<CaptiveRow>> TradeSub;

	public string TradeDetail;

	public string TradeWhy;

	public string RecruitDetail;

	public string RecruitWhy;

	public string ChallengeDetail;

	public string ChallengeWhy;
}

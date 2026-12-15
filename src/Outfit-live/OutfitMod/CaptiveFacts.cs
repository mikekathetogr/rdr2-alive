using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class CaptiveFacts
{
	public string Name;

	public string Gang;

	public string GangName;

	public string Temper;

	public string Hold;

	public int Fear;

	public int Rank;

	public int DaysHeld;

	public int Told;

	public int IntelLimit;

	public bool AtCamp = true;

	public string PendingDeal;

	public bool Busy;

	public string LetOutLabel;

	public Action LetOut;

	public Action CutLoose;

	public Action Execute;

	public string ReleaseLabel;

	public bool CanInterrogate;

	public string InterrogateWhy;

	public string InterrogateDetail;

	public Action Interrogate;

	public bool CanRecruit;

	public string RecruitWhy;

	public Action Recruit;

	public bool DealsOn;

	public int RansomPrice;

	public string RansomDetail;

	public Action Ransom;

	public string RansomWhy;

	public int SheriffPrice;

	public Action Sheriff;

	public string SheriffWhy;

	public int SkinnersPrice;

	public Action Skinners;

	public string SkinnersWhy;

	public List<(string gang, string name, int price, Action act)> OtherBuyers = new List<(string, string, int, Action)>();

	public List<(string label, string detail, bool tracking, Action act)> Leads = new List<(string, string, bool, Action)>();

	public List<CaptiveRow> Extra = new List<CaptiveRow>();
}

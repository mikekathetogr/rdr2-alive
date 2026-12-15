using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class ParleyMenu
{
	public const string Later = "not in this build yet";

	public static readonly string[] Order = new string[6] { "truce", "tribute", "interrogate", "trade", "recruit", "challenge" };

	public static bool Outnumbered(int crewNear, int rivalsNear, float ratio)
	{
		if (rivalsNear > 0)
		{
			return (float)(crewNear + 1) >= (float)Math.Max(1, rivalsNear) * Math.Max(1f, ratio);
		}
		return true;
	}

	public static string TributeDetail(ParleyFacts f)
	{
		string where = (string.IsNullOrEmpty(f.Town) ? "this district" : f.Town);
		string sight = ((f.OnSightLeftMin > 0) ? ("on-sight -" + f.OnSightCutDays + " day" + ((f.OnSightCutDays == 1) ? "" : "s")) : "no on-sight order to cut");
		return "$" + f.TributeDollars + "  -  +" + f.TributeRespect + " respect in " + where + ", " + sight;
	}

	public static List<CaptiveRow> Build(ParleyFacts f)
	{
		List<CaptiveRow> L = new List<CaptiveRow>();
		L.Add(CaptiveMenu.Row("truce", "Ask for truce", "he may stand his gang down - or turn on you", f.Truce != null, "not now", f.Truce));
		bool cash = f.PurseDollars >= f.TributeDollars;
		L.Add(CaptiveMenu.Row("tribute", "Pay tribute", TributeDetail(f), cash && f.Tribute != null, (!cash) ? ("you have $" + f.PurseDollars + ", it costs $" + f.TributeDollars) : "not now", f.Tribute));
		bool outn = Outnumbered(f.CrewNear, f.RivalsNear, f.OutnumberRatio);
		bool canAsk = (f.HandsUp || outn) && f.Interrogate != null && f.InterrogateWhy == null;
		string askWhy = f.InterrogateWhy ?? ((f.Interrogate == null) ? "needs NemesisMod X-ray 2.3" : ("only when his hands are up or you outnumber him (" + (f.CrewNear + 1) + " vs " + f.RivalsNear + ")"));
		L.Add(CaptiveMenu.Row("interrogate", "Interrogate", f.HandsUp ? "his hands are up" : ("you outnumber him " + (f.CrewNear + 1) + " to " + f.RivalsNear), canAsk, askWhy, f.Interrogate));
		CaptiveRow tr = CaptiveMenu.Row("trade", "Trade", f.TradeDetail ?? "buy a lead", f.Trade != null && f.TradeWhy == null, f.TradeWhy ?? "not in this build yet", f.Trade);
		tr.Sub = f.TradeSub;
		L.Add(tr);
		L.Add(CaptiveMenu.Row("recruit", "Recruit", f.RecruitDetail ?? "poach him for your crew", f.Recruit != null && f.RecruitWhy == null, f.RecruitWhy ?? "not in this build yet", f.Recruit));
		L.Add(CaptiveMenu.Row("challenge", "Challenge", f.ChallengeDetail ?? "fists, one on one", f.Challenge != null && f.ChallengeWhy == null, f.ChallengeWhy ?? "not in this build yet", f.Challenge));
		if (f.WarRow)
		{
			L.Add(CaptiveMenu.Row("war", f.AtWar ? "Already at war" : "Start a war", "they ride on you even if you're a Nobody", !f.AtWar && f.War != null, "you're already at war", f.War));
		}
		return L;
	}

	public static string Title(ParleyFacts f)
	{
		return (string.IsNullOrEmpty(f.Who) ? "A rival" : f.Who) + "  -  " + (string.IsNullOrEmpty(f.GangName) ? f.Gang : f.GangName);
	}

	public static string Stats(ParleyFacts f)
	{
		return (f.HandsUp ? "hands up" : "talking") + "   |   you + crew " + (f.CrewNear + 1) + " vs " + f.RivalsNear + "   |   purse $" + f.PurseDollars + (string.IsNullOrEmpty(f.Town) ? "" : ("   |   " + f.Town));
	}
}

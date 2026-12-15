using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class CaptiveMenu
{
	public static readonly string[] Nine = new string[9] { "Let him out", "Cut him loose", "Execute", "More track leads", "Interrogate", "Ransom", "Sell to the sheriff", "Sell to the Skinner brothers", "Recruit" };

	public static readonly string[] Keys = new string[9] { "letout", "cutloose", "execute", "leads", "interrogate", "ransom", "sheriff", "skinners", "recruit" };

	public const string SkinnersId = "skinners";

	public static List<CaptiveRow> Build(CaptiveFacts f)
	{
		List<CaptiveRow> L = new List<CaptiveRow>();
		bool num = !string.IsNullOrEmpty(f.PendingDeal);
		string busy = (f.Busy ? "he's still being moved" : null);
		string off = (num ? " (calls the deal off)" : "");
		L.Add(Row("letout", Nine[0], (f.LetOut == null) ? null : ((f.LetOutLabel ?? "Let him out") + off), f.LetOut != null && busy == null, (f.LetOut != null) ? busy : (f.AtCamp ? "not in a cell" : "hideout cellar: he stays down here"), f.LetOut));
		L.Add(Row("cutloose", string.IsNullOrEmpty(f.ReleaseLabel) ? Nine[1] : f.ReleaseLabel, (f.CutLoose == null) ? null : ("Real release - he walks free" + off), f.CutLoose != null && busy == null, (f.CutLoose != null) ? busy : (f.AtCamp ? "not here" : "hideout cellar: ransom, trade or execute him"), f.CutLoose));
		L.Add(Row("execute", Nine[2], "No coming back", f.Execute != null && busy == null, (f.Execute == null) ? "not here" : busy, f.Execute));
		int nl = f.Leads?.Count ?? 0;
		CaptiveRow leads = Row("leads", Nine[3], (nl == 0) ? null : (nl + " lead" + ((nl == 1) ? "" : "s") + " on your map - pick one to track"), nl > 0, "no lead on your map yet - make a lieutenant talk first", null);
		if (nl > 0)
		{
			List<(string label, string detail, bool tracking, Action act)> copy = f.Leads;
			leads.Sub = delegate
			{
				List<CaptiveRow> list = new List<CaptiveRow>();
				for (int i = 0; i < copy.Count; i++)
				{
					(string, string, bool, Action) tuple = copy[i];
					list.Add(Row("lead" + i, tuple.Item1, tuple.Item2, tuple.Item4 != null, "can't track", tuple.Item4));
				}
				return list;
			};
		}
		L.Add(leads);
		L.Add(Row("interrogate", Nine[4], f.InterrogateDetail ?? ((f.IntelLimit > 0) ? ("Told " + f.Told + "/" + f.IntelLimit) : null), f.CanInterrogate && f.Interrogate != null && busy == null, (f.Interrogate == null) ? "not here" : (busy ?? f.InterrogateWhy ?? "not now"), f.Interrogate));
		string dealWhy = (num ? ("deal pending: " + f.PendingDeal) : null);
		L.Add(Row("ransom", Nine[5], (f.RansomPrice > 0) ? ("$" + f.RansomPrice + ((f.RansomDetail != null) ? (" - " + f.RansomDetail) : "")) : null, dealWhy == null && f.Ransom != null && f.RansomWhy == null && busy == null, dealWhy ?? f.RansomWhy ?? busy ?? "nobody to pay for him", f.Ransom));
		L.Add(Row("sheriff", Nine[6], (f.SheriffPrice > 0) ? ("$" + f.SheriffPrice + " bounty - the law sends a wagon") : null, dealWhy == null && f.Sheriff != null && f.SheriffWhy == null && busy == null, dealWhy ?? f.SheriffWhy ?? busy ?? "no bounty on him", f.Sheriff));
		L.Add(Row("skinners", Nine[7], (f.SkinnersPrice > 0) ? ("$" + f.SkinnersPrice + " when they collect him") : null, dealWhy == null && f.Skinners != null && f.SkinnersWhy == null && busy == null, dealWhy ?? f.SkinnersWhy ?? busy ?? "the Skinners don't want him", f.Skinners));
		L.Add(Row("recruit", Nine[8], "Ask him to ride for you", f.CanRecruit && f.Recruit != null && busy == null, (f.Recruit == null) ? "not here" : (busy ?? f.RecruitWhy ?? "not now"), f.Recruit));
		if (f.OtherBuyers != null)
		{
			foreach (var b in f.OtherBuyers)
			{
				if (!string.Equals(b.gang, "skinners", StringComparison.OrdinalIgnoreCase))
				{
					string key = "rival:" + b.gang;
					string label = "Sell to the " + b.name;
					int item = b.price;
					L.Add(Row(key, label, "$" + item + " when they collect him", dealWhy == null && b.act != null && busy == null, dealWhy ?? busy ?? "not now", b.act));
				}
			}
		}
		if (f.Extra != null)
		{
			L.AddRange(f.Extra);
		}
		return L;
	}

	public static CaptiveRow Row(string key, string label, string detail, bool on, string why, Action act)
	{
		return new CaptiveRow
		{
			Key = key,
			Label = label,
			Detail = detail,
			On = on,
			Why = (on ? null : why),
			Act = act
		};
	}

	public static string Title(CaptiveFacts f)
	{
		string g = (string.IsNullOrEmpty(f.GangName) ? "no gang" : f.GangName);
		return (string.IsNullOrEmpty(f.Name) ? "Prisoner" : f.Name) + "  -  " + g;
	}

	public static string Stats(CaptiveFacts f)
	{
		string where = ((f.Hold == "cage") ? "in the cage" : ((f.Hold == "pole") ? "at the pole" : ((f.Hold == "wagon") ? "in the wagon" : ((f.Hold == "hideout") ? "in your cellar" : "shackled"))));
		return where + "   |   " + (string.IsNullOrEmpty(f.Temper) ? "steady" : f.Temper) + "   |   fear " + f.Fear + "   |   rank " + f.Rank + "   |   held " + f.DaysHeld + " day" + ((f.DaysHeld == 1) ? "" : "s");
	}
}

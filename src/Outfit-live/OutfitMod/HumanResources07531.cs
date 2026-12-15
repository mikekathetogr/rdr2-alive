using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

// 0.7.531 (Mike 13 Dec 01:11-01:12 Q6: "should be able to see the men in here, all the men and where they are", "half this
// shit there is not needed", "lets call the squads menu human resources ... men, squads and rats"). F2 "Squads" becomes
// "Human resources": Men (every man and where he is), Squads (as before, each squad its own section), Rats (rats in your
// crew, and your informants inside other gangs, read from Nemesis). The carry toggle is gone - carrying the fallen and
// hostages is always on - the "Enter = next squad" hint is dropped, and greyed rows you can't use are hidden.
// Kill switch: Outfit.ini HumanResources=false (old Squads tab).
public sealed partial class OutfitScript
{
	private List<MenuItem> HumanResourcesRows07531()
	{
		List<MenuItem> src = OmnSquadsTabRows();
		List<MenuItem> L = new List<MenuItem>();
		int at = src.FindIndex((MenuItem r) => (r.Key ?? "").StartsWith("held:") || (r.Key ?? "").StartsWith("sqt:"));
		if (at < 0)
		{
			at = src.Count;
		}
		for (int i = 0; i < at; i++)
		{
			L.Add(src[i]);
		}
		L.Add(MenuItem.InfoRow("hr:h:men", "-- Men --", null));
		try
		{
			foreach (Member m in (Store.Data.Members ?? new List<Member>()).Where((Member x) => (x.State ?? "").ToLowerInvariant() != "dead").OrderBy((Member x) => x.Name))
			{
				string st = (m.State ?? "").ToLowerInvariant();
				string where;
				if (st == "held")
				{
					where = "held by the " + Cfg.FactionName(m.HeldBy ?? "");
				}
				else
				{
					try
					{
						where = ManState(m);
					}
					catch
					{
						where = st;
					}
				}
				MenuItem row = MenuItem.InfoRow("hr:m:" + m.Name, m.Name, where);
				row.Full = m.Name + ": " + where;
				L.Add(row);
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("hr men: " + ex.Message);
		}
		CaptivesSection07537(L);
		for (int j = at; j < src.Count; j++)
		{
			L.Add(src[j]);
		}
		try
		{
			L.Add(MenuItem.InfoRow("hr:h:crewrats", "-- Rats in your crew --", null));
			L.Add(CrewRatsRow());
		}
		catch (Exception ex2)
		{
			Log.Dbg("hr rats: " + ex2.Message);
		}
		try
		{
			InformantsSection07418(L, (string s) => MenuItem.InfoRow("hr:h:inf", "-- Your rats in other gangs --", null), (string k, string t) => MenuItem.InfoRow(k, t, null));
		}
		catch (Exception ex3)
		{
			Log.Dbg("hr informants: " + ex3.Message);
		}
		List<MenuItem> outL = new List<MenuItem>(L.Count);
		foreach (MenuItem r in L)
		{
			if (!r.Info && !r.On && r.Sub == null)
			{
				continue;
			}
			if (r.Detail == "Enter = next squad" || r.Detail == "Enter = switch")
			{
				r.Detail = null;
			}
			outL.Add(r);
		}
		return outL;
	}
}
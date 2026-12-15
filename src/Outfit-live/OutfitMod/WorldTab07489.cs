using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.489 (Mike 12 Dec 21:05: "i never check the world tab because its too much hassle. i should be able to see it from
// the f2 tabs"): new F2 tab "World" - the wars going on now and the newest 25 things the Nemesis World page knows,
// read from Nemesis 1.0.3.0's NemesisMod.v1.World bus. Older Nemesis = the tab says so. Read only.
// Kill switch: Outfit.ini WorldTabInF2=false.
public sealed partial class OutfitScript
{
	private void AddWorldTab07489(List<MenuTab> T)
	{
		if (Cfg.WorldTabInF2)
		{
			T.Add(new MenuTab("World", WorldRows07489));
		}
	}

	private List<MenuItem> WorldRows07489()
	{
		List<MenuItem> L = new List<MenuItem>();
		string raw = null;
		try
		{
			if (AppDomain.CurrentDomain.GetData("NemesisMod.v1.World") is Func<int, string> bus)
			{
				raw = bus(25);
			}
		}
		catch (Exception ex)
		{
			Log.Info("[WORLDTAB] read failed: " + ex.Message);
		}
		if (raw == null)
		{
			L.Add(MenuItem.InfoRow("w:none", "The world page needs Nemesis 1.0.3 or newer.", null));
			return L;
		}
		List<string> wars = new List<string>();
		int n = 0;
		foreach (string line in raw.Split('\n'))
		{
			string[] f = line.Split('|');
			if (f[0] == "WAR" && f.Length >= 4)
			{
				wars.Add(f[1] + ": " + f[2] + " vs " + f[3]);
			}
			else if (f[0] == "EV" && f.Length >= 6)
			{
				if (n == 0)
				{
					L.Add(MenuItem.InfoRow("w:wars", (wars.Count == 0) ? "AT WAR: nobody right now" : ("AT WAR: " + string.Join("   |   ", wars)), null));
				}
				string detail = f[1] + (string.IsNullOrEmpty(f[4]) ? "" : (", " + f[4]));
				MenuItem mi = MenuItem.InfoRow("w:e" + n, f[3], detail);
				mi.Full = f[3] + " (" + detail + ")" + (string.IsNullOrEmpty(f[5]) ? "" : (". " + f[5]));
				L.Add(mi);
				n++;
			}
		}
		if (n == 0)
		{
			L.Add(MenuItem.InfoRow("w:wars", (wars.Count == 0) ? "AT WAR: nobody right now" : ("AT WAR: " + string.Join("   |   ", wars)), null));
			L.Add(MenuItem.InfoRow("w:empty", "Nothing heard yet - the world moves while you ride.", null));
		}
		return L;
	}
}

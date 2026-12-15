using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.486 (Mike 12 Dec 21:04: "why do the ctrl f7 favours get a menu of their own again whats the fucing point"):
// the open favour now sits at the top of F2 > Leads with its own rows (Do it in person / Settle on paper / Turn it down /
// paper paths), served by Favors 0.1.15 through Favors.v1.Panel. While this is on we publish OutfitMod.v1.FavorsInF2 so
// Favors' Ctrl+F7 just points here. Older Favors (no Panel bus) = nothing shows, Ctrl+F7 works as before.
// Log [F2FAVOR]. Kill switch: Outfit.ini FavorsInF2=false.
public sealed partial class OutfitScript
{
	private bool _favF2Published07486;

	private void FavorsF2Publish07486()
	{
		bool want = Cfg.FavorsInF2;
		if (want == _favF2Published07486)
		{
			return;
		}
		_favF2Published07486 = want;
		try
		{
			AppDomain.CurrentDomain.SetData("OutfitMod.v1.FavorsInF2", want ? ((object)true) : null);
			Log.Info("[F2FAVOR] favours in F2 > Leads: " + (want ? "on" : "off"));
		}
		catch
		{
		}
	}

	private static List<string> Wrap07486(string s, int max)
	{
		List<string> o = new List<string>();
		s = (s ?? "").Trim();
		while (s.Length > max)
		{
			int cut = s.LastIndexOf(' ', max);
			if (cut < max / 2)
			{
				cut = max;
			}
			o.Add(s.Substring(0, cut).Trim());
			s = s.Substring(cut).Trim();
		}
		if (s.Length > 0)
		{
			o.Add(s);
		}
		return o;
	}

	private void AddFavorRows07486(List<MenuItem> L)
	{
		if (!Cfg.FavorsInF2)
		{
			return;
		}
		string raw;
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("Favors.v1.Panel") is Func<string, string, string> bus))
			{
				return;
			}
			raw = bus("rows", "");
		}
		catch (Exception ex)
		{
			Log.Info("[F2FAVOR] rows failed: " + ex.Message);
			return;
		}
		string[] parts = (raw ?? "").Split('\u001E');
		string title = (parts.Length > 0) ? parts[0] : "";
		if (string.IsNullOrEmpty(title))
		{
			L.Add(MenuItem.InfoRow("fav:none", "FAVOUR: none open right now", "offers come as a note when a town needs one"));
			return;
		}
		bool carded = false;
		try
		{
			carded = AddFavourCard07512(L, AppDomain.CurrentDomain.GetData("Favors.v1.Panel") as Func<string, string, string>);
		}
		catch (Exception exC)
		{
			Log.Info("[F2FAVOR] card failed: " + exC.Message);
		}
		if (!carded)
		{
			L.Add(MenuItem.InfoRow("fav:hdr", "FAVOUR: " + title, null));
		}
		if (!carded && parts.Length > 1 && parts[1].Length > 0)
		{
			int n = 0;
			foreach (string line in parts[1].Split('\u001F'))
			{
				foreach (string w in Wrap07486(line, 92))
				{
					L.Add(MenuItem.InfoRow("fav:i" + n++, "  " + w, null));
				}
			}
		}
		if (parts.Length > 2 && parts[2].Length > 0)
		{
			foreach (string row in parts[2].Split('\u001F'))
			{
				string[] kv = row.Split('\u001D');
				if (kv.Length < 2)
				{
					continue;
				}
				string id = kv[0];
				string label = kv[1];
				L.Add(StayRow("fav:" + id, label, null, on: true, null, delegate
				{
					try
					{
						if (AppDomain.CurrentDomain.GetData("Favors.v1.Panel") is Func<string, string, string> b2)
						{
							string said = b2("pick", id);
							Log.Info("[F2FAVOR] picked " + id + " -> " + (said ?? ""));
						}
					}
					catch (Exception ex2)
					{
						Log.Info("[F2FAVOR] pick failed: " + ex2.Message);
					}
				}));
			}
		}
	}
}

using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.512 (Mike 12 Dec 22:21, F2 Leads favour: "this is the wort ui ive seen in my life"):
// the favour shows as a short card - Target / Where / Pay / Spot him - from Favors 0.1.16's "card" bus.
// Each value is ONE colour segment at a fixed column, so the coloured-word splice gaps can't happen.
// Older Favors (no card) = the old lines. Kill switch: Outfit.ini FavourCard=false.
public sealed partial class OutfitScript
{
	private bool AddFavourCard07512(List<MenuItem> L, Func<string, string, string> bus)
	{
		if (!Cfg.FavourCard07512 || bus == null)
		{
			return false;
		}
		string raw;
		try
		{
			raw = bus("card", "");
		}
		catch
		{
			return false;
		}
		if (string.IsNullOrEmpty(raw))
		{
			return false;
		}
		string[] parts = raw.Split('\u001E');
		if (parts.Length < 2 || parts[1].Length == 0)
		{
			return false;
		}
		float w = Cfg.MenuRichW;
		RichRow hr = new RichRow { Heading = true };
		RichLine hl = new RichLine(0.28f);
		hl.H = 0.022f;
		hl.Add(new RichSeg("FAVOUR:  " + Gfx.Clean(parts[0]), RichPal.Head[0], RichPal.Head[1], RichPal.Head[2], 0.28f));
		hr.Lines.Add(hl);
		MenuItem hm = MenuItem.InfoRow("fav:hdr", "FAVOUR: " + parts[0], null);
		hm.Rich = hr;
		hm.RichW = w;
		L.Add(hm);
		float valX = 0.012f + 0.115f;
		float valW = Math.Max(0.2f, w - 0.13f);
		int n = 0;
		foreach (string line in parts[1].Split('\u001F'))
		{
			string[] kv = line.Split('\u001D');
			if (kv.Length < 2 || string.IsNullOrWhiteSpace(kv[1]))
			{
				continue;
			}
			string key = kv[0];
			int[] col = (key == "Pay") ? RichPal.MoneyOn : ((key == "Target") ? RichPal.Hit : ((key == "Spot him") ? RichPal.Good : RichPal.Body));
			RichRow rr = new RichRow();
			bool first = true;
			foreach (string piece in WrapW07512(Gfx.Clean(kv[1]), valW, 0.25f))
			{
				RichLine rl = new RichLine(0.25f);
				rl.Indent = 0.012f;
				if (first)
				{
					rl.Add(new RichSeg(key, RichPal.Soft[0], RichPal.Soft[1], RichPal.Soft[2], 0.25f));
				}
				rl.Add(new RichSeg(piece, col[0], col[1], col[2], 0.25f, valX));
				rr.Lines.Add(rl);
				first = false;
				if (rr.Lines.Count >= 3)
				{
					break;
				}
			}
			MenuItem mi = MenuItem.InfoRow("fav:c" + n++, key + ": " + kv[1], null);
			mi.Rich = rr;
			mi.RichW = w;
			L.Add(mi);
		}
		return true;
	}

	private static List<string> WrapW07512(string s, float width, float scale)
	{
		List<string> o = new List<string>();
		string cur = "";
		foreach (string word in (s ?? "").Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
		{
			string t = (cur.Length == 0) ? word : (cur + " " + word);
			if (cur.Length > 0 && RichText.Width(t, scale) > width)
			{
				o.Add(cur);
				cur = word;
			}
			else
			{
				cur = t;
			}
		}
		if (cur.Length > 0)
		{
			o.Add(cur);
		}
		return o;
	}
}

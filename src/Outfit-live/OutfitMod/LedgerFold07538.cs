using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.538 (Mike 13 Dec 02:29 Q25, repeat of 01:09 Q4: "ledger still bright for no reason wtf"). The Ledger tab was one or
// two giant cards, so the selected-row highlight lit the whole panel and nothing folded. Now each Ledger section is a
// foldable card: closed it shows its heading and how many lines it hides, Enter opens or closes it. A tall selected card
// only gets a thin highlight on its heading line, never a light wash over the whole panel. Kill switch: Outfit.ini
// LedgerFold=false.
public sealed partial class OutfitScript
{
	private static readonly HashSet<string> _ldOpen07538 = new HashSet<string>();

	private void LedgerFold07538(string page, List<MenuItem> R)
	{
		if (!Cfg.LedgerFold07538 || page != "ld" || R == null)
		{
			return;
		}
		foreach (MenuItem it in R)
		{
			RichRow rich = it?.Rich;
			if (rich == null || rich.Lines.Count <= 2 || rich.Lines[0].Segs.Count == 0)
			{
				continue;
			}
			string tag = "ld|" + (it.Label ?? "");
			bool open = _ldOpen07538.Contains(tag);
			int hidden = rich.Lines.Count - 1;
			RichSeg h = rich.Lines[0].Segs[0];
			rich.Lines[0].Segs[0] = new RichSeg((open ? "[-] " : "[+] ") + h.T + (open ? "" : ("  (" + hidden + ")")), h.R, h.G, h.B, h.S, h.X);
			if (!open)
			{
				rich.Lines.RemoveRange(1, hidden);
			}
			it.Stay = true;
			it.Act = delegate
			{
				if (!_ldOpen07538.Remove(tag))
				{
					_ldOpen07538.Add(tag);
				}
			};
		}
	}

	// Height of the highlight on a selected rich card: the whole card when it is short, only its first line when tall.
	private float SelBand07538(RichRow rich, float rh)
	{
		if (!Cfg.LedgerFold07538 || rich == null || rich.Lines.Count == 0 || rh <= 0.07f)
		{
			return rh - ((rich != null) ? rich.GapAbove * 0.5f : 0f);
		}
		return rich.GapAbove * 0.5f + rich.Lines[0].H + 0.004f;
	}

	// Q29 (13 Dec 02:33 "shouldnt the shops pay more money... at least double"): storekeeper dues and business pay x2.
	// Outfit.ini ProtectionPayMult=2 (1 = old pay). Q27 (02:31 "if i skip a day... do that money pile up"): dues you
	// don't collect in person pile up for up to 3 days. Outfit.ini DuesPileUp=false turns that off.
	private float PayMult07538 => (Cfg.ProtectionPayMult07538 > 0f) ? Cfg.ProtectionPayMult07538 : 1f;

	private int DuesDays07538(long last, long today)
	{
		if (!Cfg.DuesPileUp07538 || last <= 0 || today <= last)
		{
			return 1;
		}
		try
		{
			DateTime a = new DateTime((int)(last / 10000), (int)(last / 100 % 100), (int)(last % 100));
			DateTime b = new DateTime((int)(today / 10000), (int)(today / 100 % 100), (int)(today % 100));
			int days = (int)(b - a).TotalDays;
			return Math.Max(1, Math.Min(3, days));
		}
		catch
		{
			return 1;
		}
	}

	// Q28 (13 Dec 02:32 "do these bonuses actually work and exist"): every camp upgrade row says what you already have
	// and what it does right now; a maxed upgrade gets its own row instead of vanishing. Outfit.ini UpgStatus=false.
	private string UpgNow07538(string k, int t)
	{
		if (!Cfg.UpgStatus07538)
		{
			return "";
		}
		return (t > 0) ? ("[built " + t + ": " + UpgEffect(k, t) + "] ") : "[not built] ";
	}
}

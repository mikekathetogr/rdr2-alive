using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.487 (Mike 12 Dec 20:58, Theo Paxton's rat job: "i like this notification but if i ask will i actually find anyone?"):
// the game was showing Theo's own lock-on prompts, so ours ("Find the rat" / "Turn down") were never drawn (DRAW FAIL in
// Outfit.log), and 8 s later the offer died as "walked away". Now a man's favour offer also sits at the top of
// F2 > Leads with the same two choices, and stepping away no longer kills it for FavourKeepSec (default 180 s real time)
// as long as he is alive. Accept / Turn down do exactly what the prompts do. Log [F2FAVOUR].
// Kill switch: Outfit.ini FavourOfferInF2=false (back to prompts only, offer dies when you step away).
public sealed partial class OutfitScript
{
	private Favour _keepFor07487;

	private int _keepSince07487;

	// true = keep the offer although he is out of prompt range
	private bool FavourKeep07487(int now, bool mission)
	{
		if (!Cfg.FavourOfferInF2 || _offer == null || mission || _asker == 0)
		{
			return false;
		}
		if (_keepFor07487 != _offer)
		{
			_keepFor07487 = _offer;
			_keepSince07487 = now;
		}
		if (!N.Exists(_asker) || N.IsDead(_asker))
		{
			return false;
		}
		if (now - _keepSince07487 > Cfg.FavourKeepSec * 1000)
		{
			return false;
		}
		return true;
	}

	private void AddOfferRows07487(List<MenuItem> L)
	{
		if (!Cfg.FavourOfferInF2)
		{
			return;
		}
		Favour f = _offer;
		if (f == null)
		{
			return;
		}
		L.Add(MenuItem.InfoRow("ofr:hdr", "OFFER: " + f.Asker + " asks a favour", null));
		foreach (string w in Wrap07486("\"" + AskLine(f) + "\"", 92))
		{
			L.Add(MenuItem.InfoRow("ofr:i" + L.Count, "  " + w, null));
		}
		L.Add(StayRow("ofr:yes", HelpLabel(f), null, on: true, null, delegate
		{
			Log.Info("[F2FAVOUR] accepted " + f.Kind + " from " + f.Asker + " in F2");
			if (_offer == f)
			{
				AcceptOffer();
			}
		}));
		L.Add(StayRow("ofr:no", (f.Kind == "join") ? "Not now" : "Turn down", null, on: true, null, delegate
		{
			Log.Info("[F2FAVOUR] turned down " + f.Kind + " from " + f.Asker + " in F2");
			if (_offer == f)
			{
				DeclineOffer();
			}
		}));
	}
}

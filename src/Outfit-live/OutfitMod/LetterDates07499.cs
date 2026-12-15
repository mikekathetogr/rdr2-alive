using System.Collections.Generic;

namespace OutfitMod;

// 0.7.499 (Mike 12 Dec 20:46 Q16 "is this relevant still? does it end?" and 20:47 Q17 "shoudlnt i see if ive read a letter
// already? also for how long is each one relevant"): F2 > Reports > Letters now shows
//  - NEW - on a letter you haven't opened yet (opening it marks it read);
//  - when it came (today / yesterday / N days ago, game days);
//  - how long it stays current: every letter, wire and note is over after LetterDays (3) game days, or sooner when its job
//    ends (as before). Over letters say "(over)" and lose their map marker / route.
// Kill switch: Outfit.ini LetterDates=false (LetterDays=3).
public sealed partial class OutfitScript
{
	private static string LetterWhen07499(LetterRec r)
	{
		if (r == null || r.GotMin <= 0)
		{
			return "came a while back";
		}
		long days = (GameMin() - r.GotMin) / 1440;
		if (days <= 0)
		{
			return "came today";
		}
		if (days == 1)
		{
			return "came yesterday";
		}
		return "came " + days + " days ago";
	}

	private string LetterLeft07499(LetterRec r)
	{
		long left = r.GotMin + (long)Cfg.LetterDays07499 * 1440 - GameMin();
		if (left <= 1440)
		{
			return "tomorrow";
		}
		return "in " + (left + 1439) / 1440 + " days";
	}

	private void LetterExpire07499(List<LetterRec> all)
	{
		if (!Cfg.LetterDates07499 || all == null)
		{
			return;
		}
		long gm = GameMin();
		foreach (LetterRec r in all)
		{
			if (r == null || r.Over)
			{
				continue;
			}
			if (r.GotMin <= 0)
			{
				r.GotMin = gm;
				Store.Dirty();
				continue;
			}
			if (gm - r.GotMin > (long)Cfg.LetterDays07499 * 1440)
			{
				r.Over = true;
				LetterOver07415(r, Cfg.LetterDays07499 + " game days old");
			}
		}
	}
}

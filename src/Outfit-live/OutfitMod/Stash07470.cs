using System;

namespace OutfitMod;

// 0.7.470 (Mike 12 Dec 00:50 "make the rest" - Hidden stash from the paid-upgrade list): a new paid camp upgrade,
// "Hidden stash" (3 tiers, $50 base, normal upkeep, raid damage + repair; a buried strongbox at camp). When raiders overrun
// your camp, or run you out of a hideout, they only find what isn't stashed: tier 1 hides 40% of the camp chest and the
// purse, tier 2 hides 70%, tier 3 hides all of it. A damaged stash counts one tier lower until repaired.
// Other money losses (dying, getting caught, wages, upkeep) are untouched. Kill switch: Outfit.ini Stash=false.
public sealed partial class OutfitScript
{
	internal int StashHidePct07470()
	{
		if (!Cfg.UpgEnabled || !Cfg.Stash)
		{
			return 0;
		}
		int t = Tier("stash");
		if (t <= 0)
		{
			return 0;
		}
		return (t >= 3) ? 100 : ((t == 2) ? 70 : 40);
	}

	// cents a raid would take -> cents it really takes
	internal int StashKeep07470(int wouldTake, string what)
	{
		int pct = StashHidePct07470();
		if (pct <= 0 || wouldTake <= 0)
		{
			return wouldTake;
		}
		int takes = (int)((long)wouldTake * (100 - pct) / 100);
		Log.Info("[STASH] raid on the " + what + ": would take $" + (wouldTake / 100) + ", the stash hid " + pct + "% -> they get $" + (takes / 100));
		return takes;
	}
}
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class CallSplit
{
	public static bool CanCome(CallPickMan m, bool split, bool everybody)
	{
		if (m != null && !m.Riding)
		{
			return StateOk(m.State, split, everybody);
		}
		return false;
	}

	public static bool StateOk(string state, bool split, bool everybody)
	{
		if (!(state == "home"))
		{
			if (state == "posted")
			{
				return !split || everybody;
			}
			return false;
		}
		return true;
	}

	public static bool PullPosseMode(string mode, bool split, bool everybody)
	{
		if (mode != null && mode != "follow")
		{
			return mode != "post" || !split || everybody;
		}
		return false;
	}

	public static (int atCamp, int posted, int withYou) Tally(IEnumerable<(string state, bool riding)> men)
	{
		int atCamp = 0;
		int posted = 0;
		int withYou = 0;
		foreach (var i in men ?? Enumerable.Empty<(string, bool)>())
		{
			if (i.riding)
			{
				withYou++;
			}
			else if (i.state == "posted")
			{
				posted++;
			}
			else if (i.state == "home")
			{
				atCamp++;
			}
		}
		return (atCamp: atCamp, posted: posted, withYou: withYou);
	}

	private static string Men(int n)
	{
		if (n != 1)
		{
			return "men";
		}
		return "man";
	}

	public static string Line(bool split, bool everybody, int atCamp, int posted, bool full)
	{
		if (full)
		{
			return "the posse is full";
		}
		if (!split)
		{
			if (atCamp + posted <= 0)
			{
				return "nobody at camp or posted";
			}
			return atCamp + posted + " can come";
		}
		if (everybody)
		{
			if (atCamp + posted <= 0)
			{
				return "nobody to call";
			}
			if (!CallTier.On)
			{
				return "general alarm - everybody coming";
			}
			return "Red alert - everybody coming";
		}
		if (atCamp <= 0)
		{
			if (posted <= 0)
			{
				return "nobody free to call";
			}
			if (!CallTier.On)
			{
				return "nobody free - " + posted + " posted stay unless you call everybody";
			}
			return "all your free men are posted - use Red alert";
		}
		if (posted <= 0)
		{
			return "calling " + atCamp + " free " + Men(atCamp);
		}
		return "calling " + atCamp + " free " + Men(atCamp) + ", " + posted + " posted stay" + (CallTier.On ? " - Red alert brings them" : "");
	}

	public static string WhyGrey(bool split, bool everybody, int atCamp, int posted, bool full)
	{
		if (full)
		{
			return "the posse is full";
		}
		if (!split)
		{
			return "nobody at camp or posted";
		}
		if (everybody)
		{
			return "nobody to call";
		}
		if (posted <= 0)
		{
			return "nobody free to call";
		}
		if (!CallTier.On)
		{
			return "nobody free - posted men stay unless you call everybody";
		}
		return "all your free men are posted - use Red alert";
	}

	public static string SayAfter(bool split, bool everybody, int called, int postedStay)
	{
		if (called <= 0)
		{
			return null;
		}
		if (split && everybody)
		{
			if (!CallTier.On)
			{
				return "general alarm - everybody coming";
			}
			return "Red alert - everybody coming";
		}
		if (split)
		{
			return Line(split: true, everybody: false, called, postedStay, full: false);
		}
		return null;
	}

	public static bool RowOn(bool split, bool everybody, int atCamp, int posted, bool full)
	{
		if (!full)
		{
			if (!everybody && split)
			{
				return atCamp > 0;
			}
			return atCamp + posted > 0;
		}
		return false;
	}
}

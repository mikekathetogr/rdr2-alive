using System.Collections.Generic;

namespace TestBench;

public static class XchgCore
{
	public sealed class Pair
	{
		public string Prisoner;

		public string Faction;

		public List<string> Men = new List<string>();
	}

	public sealed class Snap
	{
		public bool OutfitUp;

		public bool Enabled;

		public bool CampSet;

		public bool NearCamp;

		public int Prisoners;

		public int Held;

		public string Error;

		public List<Pair> Pairs = new List<Pair>();
	}

	public const string Step = "swapguys";

	public const string RowId = "swapguys";

	public static bool Enabled = true;

	public static string Label()
	{
		return "Hostage for my guys (swap)";
	}

	public static string DoText()
	{
		return "Press Enter twice. If you already have a camp captive and a man of yours held by that same gang, this row takes you to camp and names the exact Camp Q > Captives swap line. It will not invent a prisoner or a held man, and it will not run the swap (your save is not changed). Outfit.ini is not edited. UNTESTED until you run this row.";
	}

	public static string SeeText()
	{
		return "UNTESTED: at camp, Camp Q > Captives shows 'Swap <prisoner> for <man>'. This row only names that line; you confirm the swap yourself. If you have no pair yet, the line says what is missing.";
	}

	public static string Off()
	{
		return "Prisoner exchanges are off ([Exchange] Enabled=false). Turn it on and reload Outfit, then run this row again. Outfit.ini is not edited.";
	}

	public static string NoOutfit()
	{
		return "Outfit is not running. Need Outfit 0.7.222+ (live 0.7.322).";
	}

	public static string NoCamp()
	{
		return "No camp is set. Set your Outfit camp first, then run this row again.";
	}

	public static string NoPair(int prisoners, int held)
	{
		return "No swap is ready. You have " + prisoners + " camp captive" + ((prisoners == 1) ? "" : "s") + " and " + held + " man of yours held. You need a camp captive and a man held by that same gang. This row will not invent either (that would change your save).";
	}

	public static string Ready(IList<string> lines, bool goingToCamp)
	{
		string text = ((lines != null && lines.Count > 0) ? string.Join(" | ", lines) : "a swap is ready");
		if (goingToCamp)
		{
			return "Going to your camp. Camp Q > Captives: " + text + ". This row does not run the swap (your save is not changed). UNTESTED until you confirm the swap in game.";
		}
		return "You are at camp. Camp Q > Captives: " + text + ". This row does not run the swap (your save is not changed). UNTESTED until you confirm the swap in game.";
	}

	public static string SwapLine(string prisoner, IList<string> men)
	{
		string text = ((men == null || men.Count == 0) ? "your man" : string.Join(" and ", men));
		return "Swap " + (string.IsNullOrEmpty(prisoner) ? "the prisoner" : prisoner) + " for " + text;
	}

	public static bool HasPair(Snap s)
	{
		if (s != null && s.Pairs != null)
		{
			return s.Pairs.Count > 0;
		}
		return false;
	}

	public static string Format(Snap s, bool goingToCamp)
	{
		if (s == null)
		{
			return NoOutfit();
		}
		if (!string.IsNullOrEmpty(s.Error))
		{
			return s.Error;
		}
		if (!s.OutfitUp)
		{
			return NoOutfit();
		}
		if (!s.Enabled)
		{
			return Off();
		}
		if (!s.CampSet)
		{
			return NoCamp();
		}
		if (!HasPair(s))
		{
			return NoPair(s.Prisoners, s.Held);
		}
		List<string> list = new List<string>();
		foreach (Pair pair in s.Pairs)
		{
			list.Add(SwapLine(pair.Prisoner, pair.Men));
		}
		return Ready(list, goingToCamp);
	}
}

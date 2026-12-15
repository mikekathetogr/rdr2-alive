using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

public sealed class GangHistRec
{
	public string Gang;

	public double Pts;

	public double After;

	public string Why;

	public long Min;
}

// 0.7.500 (Mike 12 Dec 20:50 Q20: "how can i check the history between me and another gang and how tf can i show off their
// dead"): every standing change with a gang is now kept (what happened, + or -, game day) and shown at the bottom of that
// gang's page in F2 > Diplomacy (newest first, last 15). The page also says how to leave one of their dead as a message.
// History only grows from now on - older changes were only ever in the log. Kill switch: Outfit.ini GangHistory=false.
public sealed partial class OutfitScript
{
	private void GangHistAdd07500(string g, double pts, double after, string why)
	{
		if (!Cfg.GangHistory07500 || string.IsNullOrEmpty(g))
		{
			return;
		}
		if (Store.Data.GangHistory == null)
		{
			Store.Data.GangHistory = new List<GangHistRec>();
		}
		Store.Data.GangHistory.Add(new GangHistRec
		{
			Gang = g,
			Pts = pts,
			After = after,
			Why = why,
			Min = GameMin()
		});
		while (Store.Data.GangHistory.Count > 300)
		{
			Store.Data.GangHistory.RemoveAt(0);
		}
	}

	private void GangHistRows07500(string g, Action<string, string> info)
	{
		if (!Cfg.GangHistory07500)
		{
			return;
		}
		info("gh:how", "Show off their dead: carry one of their dead men on foot into a district they hold - you get \"Leave him here as a message\". It scares the locals and stings them; they may hit back.");
		List<GangHistRec> mine = (Store.Data.GangHistory ?? new List<GangHistRec>()).Where((GangHistRec x) => x != null && string.Equals(x.Gang, g, StringComparison.OrdinalIgnoreCase)).ToList();
		info("gh:h", "History with them" + ((mine.Count == 0) ? ": nothing yet (kept from 0.7.500 on)." : (" (newest first, " + Math.Min(15, mine.Count) + " of " + mine.Count + "):")));
		long gm = GameMin();
		int i = 0;
		for (int k = mine.Count - 1; k >= 0 && i < 15; k--)
		{
			GangHistRec r = mine[k];
			long days = Math.Max(0L, (gm - r.Min) / 1440);
			string when = ((days == 0) ? "today" : ((days == 1) ? "yesterday" : (days + " days ago")));
			info("gh:" + k, "  " + when + ": " + ((r.Pts > 0.0) ? "+" : "") + r.Pts.ToString("0.#", CultureInfo.InvariantCulture) + " - " + (r.Why ?? "?") + " (now " + r.After.ToString("0", CultureInfo.InvariantCulture) + ")");
			i++;
		}
	}
}

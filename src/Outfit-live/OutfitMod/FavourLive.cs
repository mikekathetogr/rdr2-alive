namespace OutfitMod;

public static class FavourLive
{
	public enum Start
	{
		Paper,
		WaitCloser,
		Go
	}

	public enum Verdict
	{
		Continue,
		Won,
		Lost,
		Paper
	}

	public static bool KindOk(string kind)
	{
		switch (kind)
		{
		default:
			return kind == "horse";
		case "hit":
		case "justice":
		case "beater":
			return true;
		}
	}

	public static Start Decide(bool liveOn, bool mission, string kind, bool dealt, bool targetUp, float youToTarget, float spawnRadius)
	{
		if (!liveOn || mission || !KindOk(kind) || dealt)
		{
			return Start.Paper;
		}
		if (targetUp)
		{
			return Start.Go;
		}
		if (!(youToTarget > spawnRadius))
		{
			return Start.Paper;
		}
		return Start.WaitCloser;
	}

	public static Verdict Step(string favourState, bool dealt, bool targetExists, int oursUp, int oursTotal, long ageMs, long maxMs, float youToScene, float abandonM)
	{
		if (favourState == "done" || (favourState == "open" && dealt))
		{
			return Verdict.Won;
		}
		if (favourState == "failed")
		{
			return Verdict.Lost;
		}
		if (oursTotal <= 0)
		{
			return Verdict.Paper;
		}
		if (oursUp <= 0)
		{
			return Verdict.Lost;
		}
		if (!targetExists)
		{
			return Verdict.Paper;
		}
		if (youToScene > abandonM || ageMs >= maxMs)
		{
			return Verdict.Paper;
		}
		return Verdict.Continue;
	}
}

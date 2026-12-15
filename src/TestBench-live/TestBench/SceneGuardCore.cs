using System.Globalization;
using System.Linq;

namespace TestBench;

public static class SceneGuardCore
{
	public enum Verdict
	{
		Allow,
		IgnoreRepeat,
		IgnoreSpawning,
		IgnoreRunning
	}

	public sealed class Counts
	{
		public int DroppedJobs;

		public int RidersReleased;

		public int FoesReleased;

		public int OthersReleased;

		public int Unlisted;

		public int Stuck;

		public int KeptDead;

		public int KeptDown;

		public int KeptBound;

		public int KeptHogtied;

		public int Released_Total => RidersReleased + FoesReleased + OthersReleased;

		public int Kept_Total => KeptDead + KeptDown + KeptBound + KeptHogtied + Stuck;

		public void Released(string role)
		{
			if (SimCore.IsRiderRole(role))
			{
				RidersReleased++;
				return;
			}
			switch (role)
			{
			case "planted":
			case "gunman":
			case "gunright":
			case "squad":
			case "robber":
			case "armed":
			case "brawler":
				FoesReleased++;
				break;
			default:
				OthersReleased++;
				break;
			}
		}

		public void Kept(bool dead, bool hogtied, bool bound, bool down)
		{
			if (dead)
			{
				KeptDead++;
			}
			else if (hogtied)
			{
				KeptHogtied++;
			}
			else if (bound)
			{
				KeptBound++;
			}
			else if (down)
			{
				KeptDown++;
			}
		}
	}

	public static bool Enabled = true;

	public const int RepeatWindowMs = 3000;

	public const int MaxBlockMs = 120000;

	public static readonly string[] SceneSteps = new string[13]
	{
		"sim", "healcap", "holdcap", "crewdrop", "tieall", "leadbase", "crewcarry", "crewcpr", "swapguys", "killcmp",
		"gunman", "squad", "combat"
	};

	public static bool IsSceneStep(string verb)
	{
		if (!string.IsNullOrEmpty(verb))
		{
			return SceneSteps.Contains(verb);
		}
		return false;
	}

	public static bool IsSceneRow(Row r)
	{
		return r?.Steps.Any((string s) => IsSceneStep(Core.StepVerb(s))) ?? false;
	}

	public static Verdict Decide(bool enabled, bool isScene, bool sameRow, bool sceneRunning, bool spawnPending, long sinceLastStartMs)
	{
		if (!enabled || !isScene)
		{
			return Verdict.Allow;
		}
		if (sinceLastStartMs < 0)
		{
			return Verdict.Allow;
		}
		if (sinceLastStartMs < 3000)
		{
			return Verdict.IgnoreRepeat;
		}
		if (sinceLastStartMs >= 120000)
		{
			return Verdict.Allow;
		}
		if (spawnPending)
		{
			return Verdict.IgnoreSpawning;
		}
		if (sameRow && sceneRunning)
		{
			return Verdict.IgnoreRunning;
		}
		return Verdict.Allow;
	}

	public static string IgnoreWhy(Verdict v)
	{
		return v switch
		{
			Verdict.IgnoreRunning => "this row's scene is still running", 
			Verdict.IgnoreSpawning => "the last scene is still spawning its men", 
			Verdict.IgnoreRepeat => "repeat press within " + 3 + " s of the last scene start", 
			_ => "allowed", 
		};
	}

	public static string IgnoreLine(string rowId, Verdict v, int sinceMs, int ignoredSoFar)
	{
		return "[DEBOUNCE] ignored row=" + rowId + " (" + IgnoreWhy(v) + ", " + ((double)sinceMs / 1000.0).ToString("0.0", CultureInfo.InvariantCulture) + " s after the last start); ignored " + ignoredSoFar + " press(es) since it started";
	}

	public static string IgnoreStatus(Verdict v)
	{
		return "Scene already starting or running - this press was ignored (" + IgnoreWhy(v) + "). Wait for the PASS/FAIL line, or press 'Send the test men away'.";
	}

	public static string AcceptLine(string rowId, int ignored)
	{
		return "[DEBOUNCE] accepted row=" + rowId + "; " + ignored + " press(es) were ignored since the previous scene row started";
	}

	public static string ClearLine(string why, Counts c)
	{
		return "[CLEAR] scene start (" + why + "): dropped " + c.DroppedJobs + " queued spawn job(s); released " + c.Released_Total + " living man/men (riders " + c.RidersReleased + ", enemies " + c.FoesReleased + ", other " + c.OthersReleased + "); left " + c.Kept_Total + " alone (dead " + c.KeptDead + ", down " + c.KeptDown + ", bound " + c.KeptBound + ", hogtied " + c.KeptHogtied + ((c.Stuck > 0) ? (", could not detach " + c.Stuck) : "") + ")";
	}
}

using System;

namespace OutfitMod;

internal static class CrewIntercept07397
{
	public const string LogTag = "[CINTERCEPT]";

	public static bool Enabled = true;

	public static int DefaultMen = 2;

	public static int MaxMen = 4;

	public static int FleePct = 35;

	public static int GuardsMin = 2;

	public static int GuardsMax = 4;

	public static int MaxSec = 300;

	public static float SpawnMinM = 220f;

	public static float SpawnMaxM = 380f;

	public static float AlertM = 60f;

	public static float EngageM = 90f;

	public static float EscapeM = 250f;

	public static float AbandonM = 600f;

	public static float MaxOrderM = 1200f;

	public static string WagonModels = "WAGON02X,SUPPLYWAGON,WAGON04X,WAGON05X";

	public static int Men(int asked, int free)
	{
		if (free <= 0)
		{
			return 0;
		}
		int want = ((asked <= 0) ? DefaultMen : asked);
		want = Math.Max(1, Math.Min(MaxMen, want));
		return Math.Min(want, free);
	}

	public static string Refuse(bool enabled, bool storyMission, bool running, bool fists, bool holdFire, int free, float spotFromMikeM)
	{
		if (!enabled)
		{
			return "off in Outfit.ini (CrewInterceptEnabled)";
		}
		if (storyMission)
		{
			return "not during a story mission";
		}
		if (running)
		{
			return "your men are already on a wagon";
		}
		if (fists)
		{
			return "your men are on fists only - hold 0 on F3 for guns first";
		}
		if (holdFire)
		{
			return "your men are on hold fire - switch to weapons free first";
		}
		if (free <= 0)
		{
			return "nobody free is riding with you";
		}
		if (float.IsNaN(spotFromMikeM) || spotFromMikeM > MaxOrderM)
		{
			return "the wagon's road is too far from you - ride closer and order it again";
		}
		return null;
	}

	public static int Guards(double econ01, int seatsIncludingDriver)
	{
		if (double.IsNaN(econ01))
		{
			econ01 = 0.5;
		}
		econ01 = Math.Max(0.0, Math.Min(1.0, econ01));
		int g = (int)Math.Round((double)GuardsMin + (double)(GuardsMax - GuardsMin) * econ01);
		g = Math.Max(GuardsMin, Math.Min(GuardsMax, g));
		return Math.Max(1, Math.Min(g, Math.Max(1, seatsIncludingDriver)));
	}

	public static bool Flees(int roll, int pct)
	{
		if (pct > 0 && roll >= 0)
		{
			return roll < Math.Min(100, pct);
		}
		return false;
	}

	public static CiVerdict07397 Step(bool engaged, int menUp, int menTotal, int guardsUp, bool wagonFled, float wagonToNearestManM, float mikeToFightM, int elapsedMs)
	{
		if (menTotal > 0 && menUp <= 0)
		{
			return CiVerdict07397.Lost;
		}
		if (engaged && guardsUp <= 0)
		{
			return CiVerdict07397.Stopped;
		}
		if (wagonFled && wagonToNearestManM > EscapeM)
		{
			return CiVerdict07397.Escaped;
		}
		if (mikeToFightM > AbandonM)
		{
			return CiVerdict07397.OffScreen;
		}
		if (elapsedMs > MaxSec * 1000)
		{
			return CiVerdict07397.OffScreen;
		}
		return CiVerdict07397.Continue;
	}

	public static int WinPct(int menUp, int guardsUp)
	{
		if (menUp <= 0)
		{
			return 0;
		}
		if (guardsUp <= 0)
		{
			return 100;
		}
		int p = (int)Math.Round(100.0 * (double)menUp / ((double)menUp + (double)guardsUp * 1.1));
		return Math.Max(5, Math.Min(95, p));
	}

	public static bool SettleWin(int menUp, int guardsUp, int roll)
	{
		return roll < WinPct(menUp, guardsUp);
	}

	public static string State(string outcome, int menUp, int menTotal, int guardsUp, int seen)
	{
		return outcome + ":men=" + menUp + "/" + menTotal + ":guards=" + guardsUp + ":seen=" + seen;
	}

	public static string Say(string outcome, string names, string gang, bool offscreen)
	{
		string g = (string.IsNullOrEmpty(gang) ? "their" : gang);
		return outcome switch
		{
			"stopped" => names + ": \"We stopped the " + g + " wagon.\"" + (offscreen ? " (too far - settled off-screen)" : ""), 
			"escaped" => names + ": \"The " + g + " wagon got away from us.\"", 
			"lost" => "The " + g + " guards beat your men off" + (offscreen ? " (too far - settled off-screen)." : "."), 
			_ => names + ": \"It's done.\"", 
		};
	}

	public static string CfgLine()
	{
		return "[CINTERCEPT] Enabled=" + Enabled + " DefaultMen=" + DefaultMen + " MaxMen=" + MaxMen + " FleePct=" + FleePct + " Guards=" + GuardsMin + ".." + GuardsMax + " Spawn=" + SpawnMinM + ".." + SpawnMaxM + "m MaxOrderM=" + MaxOrderM + " EscapeM=" + EscapeM + " AbandonM=" + AbandonM + " MaxSec=" + MaxSec + " Models=" + WagonModels;
	}
}

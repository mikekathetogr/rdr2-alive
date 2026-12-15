using System;
using System.Globalization;

namespace HostageMod;

internal static class EventsCore
{
	public sealed class Def
	{
		public string Id;

		public string Name;

		public int Min;

		public int Max;

		public int Weight;

		public string[] Models;
	}

	public static bool Enabled = false;

	public const int ChanceDefault = 25;

	public const int TimerDefault = 120;

	public const int QuietDefault = 90;

	public const int SpawnMDefault = 70;

	public static int ChancePct = 25;

	public static int TimerSec = 120;

	public static int QuietSec = 90;

	public static int SpawnM = 70;

	public const int CooldownSec = 600;

	public const int DespawnM = 220;

	public const int MaxAgeSec = 600;

	public const int CrowdMax = 30;

	public const int TickMs = 1000;

	public static bool OutfitVariation = true;

	public const int VisRecheckMs = 2000;

	public static string ForceRequest;

	public static readonly Def[] Table = new Def[1]
	{
		new Def
		{
			Id = "ambush_gang",
			Name = "Gang ambush",
			Min = 3,
			Max = 5,
			Weight = 1,
			Models = new string[3] { "G_M_M_UNIDUSTER_01", "G_M_M_UNIDUSTER_02", "G_M_M_UNIDUSTER_03" }
		}
	};

	public static int ClampChance(int v)
	{
		if (v >= 0)
		{
			if (v <= 100)
			{
				return v;
			}
			return 100;
		}
		return 0;
	}

	public static int ClampTimer(int v)
	{
		if (v >= 30)
		{
			if (v <= 900)
			{
				return v;
			}
			return 900;
		}
		return 30;
	}

	public static int ClampQuiet(int v)
	{
		if (v >= 0)
		{
			if (v <= 600)
			{
				return v;
			}
			return 600;
		}
		return 0;
	}

	public static int ClampSpawn(int v)
	{
		if (v >= 40)
		{
			if (v <= 150)
			{
				return v;
			}
			return 150;
		}
		return 40;
	}

	public static Def Find(string id)
	{
		Def[] table = Table;
		foreach (Def d in table)
		{
			if (d.Id == id)
			{
				return d;
			}
		}
		return null;
	}

	public static Def Pick(int roll)
	{
		int total = 0;
		Def[] table = Table;
		foreach (Def d2 in table)
		{
			total += Math.Max(0, d2.Weight);
		}
		if (total <= 0)
		{
			return null;
		}
		int r = ((roll >= 0) ? roll : 0) % total;
		table = Table;
		foreach (Def d in table)
		{
			int w = Math.Max(0, d.Weight);
			if (r < w)
			{
				return d;
			}
			r -= w;
		}
		return null;
	}

	public static bool Rolls(int chancePct, int roll)
	{
		if (roll >= 0)
		{
			return roll < ClampChance(chancePct);
		}
		return false;
	}

	public static int CountFor(Def d, int roll)
	{
		if (d == null)
		{
			return 0;
		}
		int span = d.Max - d.Min + 1;
		if (span < 1)
		{
			span = 1;
		}
		return d.Min + ((roll >= 0) ? roll : 0) % span;
	}

	public static string WhyBlocked(bool enabled, bool forced, bool locked, bool playerDead, bool mission, bool nearCamp, bool lawFight, int sinceFightMs, int crowd, bool cooling)
	{
		if (!enabled && !forced)
		{
			return "off";
		}
		if (playerDead)
		{
			return "player dead";
		}
		if (locked)
		{
			return "an event is already running";
		}
		if (mission)
		{
			return "story mission active";
		}
		if (nearCamp)
		{
			return "at your camp";
		}
		if (lawFight)
		{
			return "law is fighting you (wanted)";
		}
		if (crowd >= 30)
		{
			return "crowded (town?)";
		}
		if (!forced && cooling)
		{
			return "cooldown";
		}
		if (!forced && sinceFightMs >= 0 && sinceFightMs < QuietSec * 1000)
		{
			return "fight less than " + QuietSec + " s ago";
		}
		return null;
	}

	public static string CleanupWhy(int living, int ageMs, float nearestToPlayerM, bool modelsLost)
	{
		if (living <= 0)
		{
			return "nobody left";
		}
		if (ageMs >= 600000)
		{
			return "max age";
		}
		if (nearestToPlayerM > 220f)
		{
			return "left behind (> " + 220 + " m)";
		}
		if (modelsLost)
		{
			return "spawn failed";
		}
		return null;
	}

	public static void Ahead(float px, float py, float headingDeg, float fwd, float side, out float x, out float y)
	{
		double num = (double)headingDeg * Math.PI / 180.0;
		float fx = (float)(0.0 - Math.Sin(num));
		float fy = (float)Math.Cos(num);
		x = px + fx * fwd + fy * side;
		y = py + fy * fwd - fx * side;
	}

	public static string StartLine(string id, int men, int ahead)
	{
		return "[EVENT] START " + id + ": " + men + " armed men " + ahead + " m ahead of you";
	}

	public static string ReadyLine(string id, int made)
	{
		return "[EVENT] " + id + ": " + made + " men created, in combat";
	}

	public static string EndLine(string id, string why, int ageMs)
	{
		return "[EVENT] END " + id + " after " + ageMs / 1000 + " s: " + why;
	}

	public static string VisLine(string id, string when, int idx, int total, int ped, uint model, bool variationOn, bool variationCalled, uint outfitBefore, uint outfitNow, int visible, int alpha, bool mounted, float distM)
	{
		return "[EVENT] VISCHECK " + when + " " + id + " man " + idx + "/" + total + " ped=" + ped + " model=0x" + model.ToString("X8") + " variation=" + ((!variationOn) ? "off (0.6.113 behaviour)" : (variationCalled ? "set" : "on but the call failed")) + " outfit before=0x" + outfitBefore.ToString("X8") + " now=0x" + outfitNow.ToString("X8") + " visible=" + ((visible < 0) ? "?" : ((visible > 0) ? "true" : "false")) + " alpha=" + ((alpha < 0) ? "?" : alpha.ToString()) + " mounted=" + (mounted ? "true" : "false") + " dist=" + distM.ToString("0", CultureInfo.InvariantCulture) + "m";
	}

	public static string VisGoneLine(string id, string when, int idx, int total, int ped)
	{
		return "[EVENT] VISCHECK " + when + " " + id + " man " + idx + "/" + total + " ped=" + ped + " gone (no entity)";
	}

	public static string BlockLine(string why)
	{
		return "[EVENT] blocked: " + why;
	}
}

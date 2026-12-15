using System;
using System.Collections.Generic;
using System.Linq;

namespace TestBench;

public static class SetupCore
{
	public sealed class Opt
	{
		public string Id;

		public string Title;

		public string Applies;

		public string[] Labels;

		public int Cur;
	}

	public enum Surr
	{
		RowDefault,
		OnAim,
		AfterShot,
		Never,
		OnCombat
	}

	public static bool Enabled = true;

	public const string Step = "setup";

	public static readonly string[] DistLabels = new string[5] { "row default", "3 m", "6 m", "10 m", "20 m" };

	public static readonly float[] DistM = new float[5] { 0f, 3f, 6f, 10f, 20f };

	public static readonly string[] CountLabels = new string[6] { "row default", "1", "2", "3", "5", "10" };

	public static readonly int[] CountN = new int[6] { 0, 1, 2, 3, 5, 10 };

	public static readonly string[] SurrLabels = new string[5] { "row default (after the shot)", "on aim (no shot, aim only)", "after the shot (light hit)", "never (they fight on)", "on combat (real fight, grit)" };

	public static readonly string[] ArmedLabels = new string[3] { "row default (armed)", "armed", "unarmed (no gun given)" };

	public static readonly string[] ShotLabels = new string[3] { "row default (light body hit)", "body (a flesh wound)", "headshot (Flesh@Head)" };

	private static readonly Opt[] _o = new Opt[5]
	{
		new Opt
		{
			Id = "dist",
			Title = "Spawn distance",
			Labels = DistLabels,
			Applies = "the crew man's distance and the enemy's (the gap between them stays) in the Surrender rows; the single-man Setup helpers; the squad rows are not changed"
		},
		new Opt
		{
			Id = "count",
			Title = "Number of enemies",
			Labels = CountLabels,
			Applies = "the gunman / armed-men helper rows (not the 'enemy gives up' row, not the Surrender rows, which are one enemy by design)"
		},
		new Opt
		{
			Id = "surr",
			Title = "Surrender behaviour",
			Labels = SurrLabels,
			Applies = "the Surrender rows: on aim = your man aims and holds fire, no wound; after the shot = the light hit as before; never = no hit, he fights on; on combat = no hit, nobody holds fire, the enemy fights back and Hostage's grit decides (with the [GRITLOG])"
		},
		new Opt
		{
			Id = "armed",
			Title = "Enemies",
			Labels = ArmedLabels,
			Applies = "the enemies TestBench spawns (a gun is only given when armed)"
		},
		new Opt
		{
			Id = "shot",
			Title = "Test shot",
			Labels = ShotLabels,
			Applies = "the standing hit the Surrender rows give the enemy (headshot = Flesh@Head, may kill him: that is the kill-animation test)"
		}
	};

	public static IReadOnlyList<Opt> All => _o;

	public static Opt Get(string id)
	{
		return _o.FirstOrDefault((Opt x) => x.Id == id);
	}

	public static int Idx(string id)
	{
		Opt opt = Get(id);
		if (opt != null && Enabled)
		{
			return opt.Cur;
		}
		return 0;
	}

	public static string Next(string id)
	{
		Opt opt = Get(id);
		if (opt == null)
		{
			return "unknown setup option " + id;
		}
		if (!Enabled)
		{
			return "Setup options are off (TestBench.ini SetupOptions=false).";
		}
		opt.Cur = (opt.Cur + 1) % opt.Labels.Length;
		return opt.Title + ": " + opt.Labels[opt.Cur] + "  (next: " + opt.Labels[(opt.Cur + 1) % opt.Labels.Length] + ")  - used by " + opt.Applies + ".";
	}

	public static string Reset()
	{
		Opt[] o = _o;
		for (int i = 0; i < o.Length; i++)
		{
			o[i].Cur = 0;
		}
		return "Setup back to the row defaults.";
	}

	public static string Label(string id)
	{
		Opt opt = Get(id);
		if (opt == null)
		{
			return id;
		}
		return opt.Title + ": " + (Enabled ? opt.Labels[opt.Cur] : "off");
	}

	public static string Do(string id)
	{
		if (!Enabled)
		{
			return "Setup options are off (TestBench.ini SetupOptions=false).";
		}
		return "Press Enter = next value. It applies at once and lasts until the game closes (no ini edit). The rows named in the line below use it.";
	}

	public static string See(string id)
	{
		Opt opt = Get(id);
		if (opt != null)
		{
			return "Used by: " + opt.Applies + ". Values: " + string.Join(" > ", opt.Labels) + ".";
		}
		return "";
	}

	public static string Describe()
	{
		if (!Enabled)
		{
			return "setup off";
		}
		List<string> list = (from o in _o
			where o.Cur != 0
			select o.Id + "=" + o.Labels[o.Cur]).ToList();
		if (list.Count != 0)
		{
			return "setup: " + string.Join(", ", list);
		}
		return "setup: all row defaults";
	}

	public static float Dist(float rowDefault)
	{
		int num = Idx("dist");
		if (num != 0)
		{
			return DistM[num];
		}
		return rowDefault;
	}

	public static int Count(int rowDefault)
	{
		int num = Idx("count");
		if (num != 0)
		{
			return CountN[num];
		}
		return rowDefault;
	}

	public static bool EnemiesArmed(bool rowDefault)
	{
		int num = Idx("armed");
		if (num != 0)
		{
			return num == 1;
		}
		return rowDefault;
	}

	public static Surr Surrender()
	{
		Surr surr = (Surr)Idx("surr");
		if (surr != Surr.OnCombat || GritLogCore.Enabled)
		{
			return surr;
		}
		return Surr.RowDefault;
	}

	public static bool AimOnly()
	{
		return Surrender() == Surr.OnAim;
	}

	public static bool NoHit()
	{
		if (Surrender() != Surr.OnAim && Surrender() != Surr.Never)
		{
			return Surrender() == Surr.OnCombat;
		}
		return true;
	}

	public static bool OnCombat()
	{
		return Surrender() == Surr.OnCombat;
	}

	public static bool Headshot()
	{
		return Idx("shot") == 2;
	}

	public static int MaxWounds(int rowDefault)
	{
		if (!NoHit())
		{
			if (!Headshot())
			{
				return rowDefault;
			}
			return 1;
		}
		return 0;
	}

	public static string WoundSpec(int n, string rowDefault)
	{
		if (!Headshot())
		{
			return rowDefault;
		}
		return "Flesh@Head";
	}

	public static int WoundDelay(int rowDefaultMs)
	{
		return rowDefaultMs;
	}

	public static bool IsSetupRow(string id)
	{
		if (id != null && id.StartsWith("set", StringComparison.Ordinal))
		{
			if (Get(id.Substring(3)) == null)
			{
				return id == "setreset";
			}
			return true;
		}
		return false;
	}

	public static string RowLabel(string id)
	{
		if (id == "setreset")
		{
			return "Setup: back to the row defaults";
		}
		if (!IsSetupRow(id))
		{
			return id;
		}
		return Label(id.Substring(3));
	}

	public static string SceneLog(string kind)
	{
		return "[SETUP] scene " + kind + " uses " + Describe();
	}
}

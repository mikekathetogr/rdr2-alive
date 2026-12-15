using System;
using System.Collections.Generic;

namespace HostageMod;

public static class HoldUpVarCore
{
	public enum PV
	{
		None,
		CleanOut,
		CashOnly,
		RobBeat,
		TieLeave,
		HeldBrief
	}

	public enum CV
	{
		None,
		Surrender,
		Disarm,
		ShakeDown
	}

	public static bool Enabled = true;

	public static int CleanOutWeight = 40;

	public static int CashOnlyWeight = 25;

	public static int RobBeatWeight = 15;

	public static int TieLeaveWeight = 12;

	public static int HeldBriefWeight = 8;

	public static int CashOnlyPercent = 60;

	public static int TieMs = 15000;

	public static int HeldMs = 12000;

	public static string KneelDict = "mini_hostage";

	public static string KneelClip = "gped_host_knl_idl";

	public static int GreedyCleanOutBonus = 20;

	public static int HotheadRobBeatBonus = 20;

	public static int ColdTieBonus = 10;

	public static int CowardCashOnlyBonus = 20;

	public static int ProudHeldBonus = 10;

	public static bool Crew = true;

	public static float CrewRadius = 30f;

	public static int CrewMax = 6;

	public static int CrewSurrenderWeight = 40;

	public static int CrewDisarmWeight = 30;

	public static int CrewShakeDownWeight = 30;

	public static int GreedyShakeDownBonus = 30;

	public static int HotheadDisarmBonus = 20;

	public static int CrewPocketMinCents = 300;

	public static int CrewPocketMaxCents = 1500;

	public static int[] PlayerWeights(string temper)
	{
		int[] w = new int[5]
		{
			Math.Max(0, CleanOutWeight),
			Math.Max(0, CashOnlyWeight),
			Math.Max(0, RobBeatWeight),
			Math.Max(0, TieLeaveWeight),
			Math.Max(0, HeldBriefWeight)
		};
		switch ((temper ?? "").ToLowerInvariant())
		{
		case "greedy":
			w[0] += GreedyCleanOutBonus;
			break;
		case "coward":
			w[1] += CowardCashOnlyBonus;
			break;
		case "hothead":
			w[2] += HotheadRobBeatBonus;
			break;
		case "cold":
			w[3] += ColdTieBonus;
			break;
		case "proud":
			w[4] += ProudHeldBonus;
			break;
		}
		return w;
	}

	public static PV PickPlayer(string temper, int roll, out int total)
	{
		int[] w = PlayerWeights(temper);
		total = 0;
		int[] array = w;
		foreach (int x in array)
		{
			total += x;
		}
		if (!Enabled || total <= 0)
		{
			return PV.CleanOut;
		}
		int r = Math.Max(0, Math.Min(total - 1, roll));
		PV[] order = new PV[5]
		{
			PV.CleanOut,
			PV.CashOnly,
			PV.RobBeat,
			PV.TieLeave,
			PV.HeldBrief
		};
		for (int i = 0; i < w.Length; i++)
		{
			if (r < w[i])
			{
				return order[i];
			}
			r -= w[i];
		}
		return PV.CleanOut;
	}

	public static int[] CrewWeights(string temper)
	{
		int[] w = new int[3]
		{
			Math.Max(0, CrewSurrenderWeight),
			Math.Max(0, CrewDisarmWeight),
			Math.Max(0, CrewShakeDownWeight)
		};
		switch ((temper ?? "").ToLowerInvariant())
		{
		case "greedy":
			w[2] += GreedyShakeDownBonus;
			break;
		case "hothead":
		case "proud":
			w[1] += HotheadDisarmBonus;
			break;
		}
		return w;
	}

	public static CV PickCrew(string temper, int roll, int menNear, bool law, out int total)
	{
		int[] w = CrewWeights(temper);
		total = 0;
		int[] array = w;
		foreach (int x in array)
		{
			total += x;
		}
		if (!Enabled || !Crew || law || menNear <= 0)
		{
			return CV.None;
		}
		if (total <= 0)
		{
			return CV.Surrender;
		}
		int r = Math.Max(0, Math.Min(total - 1, roll));
		CV[] order = new CV[3]
		{
			CV.Surrender,
			CV.Disarm,
			CV.ShakeDown
		};
		for (int i = 0; i < w.Length; i++)
		{
			if (r < w[i])
			{
				return order[i];
			}
			r -= w[i];
		}
		return CV.Surrender;
	}

	public static int PartCash(int cash, int percent)
	{
		if (cash <= 0)
		{
			return 0;
		}
		int p = Math.Max(1, Math.Min(100, percent));
		long t = (long)cash * (long)p / 100;
		if (t <= 0)
		{
			t = Math.Min(cash, 1);
		}
		return (int)Math.Min(cash, t);
	}

	public static List<int> Pockets(int men, int cashLeft, Func<int, int, int> rnd)
	{
		List<int> res = new List<int>();
		int left = Math.Max(0, cashLeft);
		int lo = Math.Max(0, Math.Min(CrewPocketMinCents, CrewPocketMaxCents));
		int hi = Math.Max(lo, CrewPocketMaxCents);
		for (int i = 0; i < men; i++)
		{
			int want = rnd?.Invoke(lo, hi + 1) ?? lo;
			if (want < lo)
			{
				want = lo;
			}
			if (want > hi)
			{
				want = hi;
			}
			int take = Math.Min(left, want);
			res.Add(take);
			left -= take;
		}
		return res;
	}

	public static bool HoldsPlayer(PV v, int phase)
	{
		if (v != PV.TieLeave || phase != 3)
		{
			if (v == PV.HeldBrief)
			{
				return phase == 4;
			}
			return false;
		}
		return true;
	}

	public static string Label(PV v)
	{
		return v switch
		{
			PV.CleanOut => "cleaned out", 
			PV.CashOnly => "robbed and let go", 
			PV.RobBeat => "robbed and roughed up", 
			PV.TieLeave => "robbed, tied and left", 
			PV.HeldBrief => "held at gunpoint, then cleaned out", 
			_ => "-", 
		};
	}

	public static string Label(CV v)
	{
		return v switch
		{
			CV.Surrender => "forced to surrender", 
			CV.Disarm => "forced to surrender and drop their guns", 
			CV.ShakeDown => "forced to surrender, pockets emptied", 
			_ => "-", 
		};
	}

	public static string Dollars(int cents)
	{
		return cents / 100 + "." + (Math.Abs(cents) % 100).ToString("00");
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TestBench;

public static class SquadCore
{
	public sealed class Entry
	{
		public string Name;

		public bool Alive;

		public bool Member;

		public string Mode;

		public int DistM;

		public int Tries;

		public bool Gave;
	}

	public static bool Enabled = true;

	public const string Step = "ridersquad";

	public const string Row1 = "squad1";

	public const string Row5 = "squad5";

	public const string Row10 = "squad10";

	public const string RowDismiss = "squaddismiss";

	public const string RowStatus = "squadstatus";

	public const int CheckMs = 2000;

	public const int SettleMs = 2500;

	public const int MaxTries = 3;

	public const int SpawnWaitMs = 25000;

	public const int MaxPerJob = 5;

	public static bool AnyCount = true;

	public static string[] RowIds => new string[5] { "squad1", "squad5", "squad10", "squaddismiss", "squadstatus" };

	public static bool IsSquadRow(string id)
	{
		if (!(id == "squad1") && !(id == "squad5"))
		{
			return id == "squad10";
		}
		return true;
	}

	public static int CountOf(string arg)
	{
		if (!AnyCount)
		{
			return arg switch
			{
				"1" => 1, 
				"5" => 5, 
				"10" => 10, 
				_ => 0, 
			};
		}
		if (string.IsNullOrEmpty(arg) || arg.Length > 2)
		{
			return 0;
		}
		foreach (char c in arg)
		{
			if (c < '0' || c > '9')
			{
				return 0;
			}
		}
		int num = int.Parse(arg, CultureInfo.InvariantCulture);
		if (num < 1 || num > 10 || !(num.ToString(CultureInfo.InvariantCulture) == arg))
		{
			return 0;
		}
		return num;
	}

	public static bool JobRowOk(string rowId, string jobRowId)
	{
		if (!IsSquadRow(rowId))
		{
			if (AnyCount && !string.IsNullOrEmpty(jobRowId))
			{
				return string.Equals(rowId, jobRowId, StringComparison.Ordinal);
			}
			return false;
		}
		return true;
	}

	public static List<int[]> Plan(int count)
	{
		List<int[]> list = new List<int[]>();
		int num = Math.Max(0, Math.Min(10, count));
		int num2 = 7;
		while (num > 0)
		{
			int num3 = Math.Min(5, num);
			list.Add(new int[2] { num3, num2 });
			num -= num3;
			num2 += 5;
		}
		return list;
	}

	public static string Label(int n)
	{
		if (n != 1)
		{
			return "Squad: " + n + " test riders, real gang members";
		}
		return "Squad: 1 test rider, a real gang member";
	}

	public static string LabelDismiss()
	{
		return "Squad: send the test riders away";
	}

	public static string LabelStatus()
	{
		return "Squad: who is registered right now?";
	}

	public static string DoText(int n)
	{
		return "Press Enter twice (open ground). " + n + " armed test rider" + ((n == 1) ? "" : "s") + " spawn near you, each with his own name (Silas first), and Outfit's own follower path (MakeFollower: your relationship group, your group, posse list, blip) registers them. They stay with you. They are NOT saved to your roster. Any earlier squad is sent away first.";
	}

	public static string SeeText(int n)
	{
		return "Status line: \"Squad " + n + "/" + n + " in your posse\". Hold G / F3 posse orders reach them (try Silas). They follow you and do not wander off; if Outfit ever drops one the bench puts him back (3 tries) and says why if it can't. Outfit.log: follower: ... posse=N; TestBench.log [SQUAD].";
	}

	public static string DoDismiss()
	{
		return "Press Enter. Sends every squad rider away (living, standing, free men only; dead, down, tied or held ones are left alone).";
	}

	public static string SeeDismiss()
	{
		return "Status line: how many were sent away / left. Outfit posse is empty again. 0.1.31: the men walk away from you and are removed once far and out of sight (TestBench.log [SQUADLEAVE]).";
	}

	public static string DoStatus()
	{
		return "Press Enter. Status only.";
	}

	public static string SeeStatus()
	{
		return "Status line: for each squad rider: in posse yes/no, his order mode and distance; the reason when one is out.";
	}

	public static string Summary(IList<Entry> es, int wanted)
	{
		if (es == null || es.Count == 0)
		{
			if (wanted <= 0)
			{
				return "Squad: nobody out. Pick a Squad row to spawn riders.";
			}
			return "Squad: spawning " + wanted + " riders...";
		}
		int num = es.Count((Entry e) => e.Alive && e.Member);
		int num2 = es.Count((Entry e) => !e.Alive);
		string text = "Squad " + num + "/" + es.Count + " in your posse";
		List<Entry> list = es.Where((Entry e) => e.Alive && !e.Member).ToList();
		List<string> list2 = (from e in es
			where e.Alive && e.Member && !string.IsNullOrEmpty(e.Mode) && e.Mode != "follow"
			select First(e.Name) + " " + e.Mode).ToList();
		string text2 = text;
		if (list2.Count > 0)
		{
			text2 = text2 + " | on orders: " + string.Join(", ", list2);
		}
		if (list.Count > 0)
		{
			text2 = text2 + " | OUT: " + string.Join(", ", list.Select((Entry e) => First(e.Name) + (e.Gave ? (" (gave up after " + e.Tries + " tries)") : (" (putting him back, try " + e.Tries + ")"))));
		}
		if (num2 > 0)
		{
			text2 = text2 + " | down/gone: " + num2;
		}
		if (list.Count > 0 && list.Any((Entry e) => e.Gave))
		{
			text2 += " | cause: Outfit sent the posse home on the story-mission flag - needs Outfit 0.7.357";
		}
		return text2;
	}

	public static string First(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return "?";
		}
		int num = name.IndexOf(" (", StringComparison.Ordinal);
		if (num <= 0)
		{
			return name;
		}
		return name.Substring(0, num);
	}

	public static bool NeedsReRegister(bool alive, bool member, int sinceRegMs, int tries)
	{
		if (alive && !member && sinceRegMs >= 2500)
		{
			return tries < 3;
		}
		return false;
	}

	public static string RegLog(string name, int ped, string result, int tries)
	{
		return "[SQUAD] register " + name + " ped=" + ped + " -> " + result + ((tries > 0) ? (" (re-register " + tries + ")") : "");
	}

	public static string LostLog(string name, int ped, int tries)
	{
		return "[SQUAD] LOST " + name + " ped=" + ped + " is not in the posse (try " + tries + "/" + 3 + ")";
	}

	public static string DismissText(int sent, int kept)
	{
		return "Sent away " + sent + " squad rider" + ((sent == 1) ? "" : "s") + ((kept > 0) ? ("; left " + kept + " alone (dead, down, tied or held).") : ".");
	}
}

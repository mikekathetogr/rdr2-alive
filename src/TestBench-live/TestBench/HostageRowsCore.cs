using System;
using System.Linq;

namespace TestBench;

public static class HostageRowsCore
{
	public sealed class RowDef
	{
		public string Id;

		public string MinVersion;
	}

	public const string Verb = "hrows";

	public static readonly RowDef[] Defs = new RowDef[14]
	{
		new RowDef
		{
			Id = "unarmed",
			MinVersion = "0.6.117.0"
		},
		new RowDef
		{
			Id = "stayfast",
			MinVersion = "0.6.118.0"
		},
		new RowDef
		{
			Id = "gritodds",
			MinVersion = "0.6.119.0"
		},
		new RowDef
		{
			Id = "hogretry",
			MinVersion = "0.6.120.0"
		},
		new RowDef
		{
			Id = "unarmedbeh",
			MinVersion = "0.6.121.0"
		},
		new RowDef
		{
			Id = "lim1",
			MinVersion = "0.6.121.0"
		},
		new RowDef
		{
			Id = "lim2",
			MinVersion = "0.6.121.0"
		},
		new RowDef
		{
			Id = "lim3",
			MinVersion = "0.6.121.0"
		},
		new RowDef
		{
			Id = "lim4",
			MinVersion = "0.6.121.0"
		},
		new RowDef
		{
			Id = "lim5",
			MinVersion = "0.6.121.0"
		},
		new RowDef
		{
			Id = "lim6",
			MinVersion = "0.6.119.0"
		},
		new RowDef
		{
			Id = "lim7",
			MinVersion = "0.6.122.0"
		},
		new RowDef
		{
			Id = "lim8",
			MinVersion = "0.6.122.0"
		},
		new RowDef
		{
			Id = "hostage30",
			MinVersion = "0.6.123.0"
		}
	};

	public static readonly string[] Cmds = new string[5] { "gate", "force", "legacy", "count", "clear" };

	public static readonly string[] Kinds = new string[4] { "coward", "stubborn", "normal", "cycle" };

	public static RowDef Find(string id)
	{
		return Defs.FirstOrDefault((RowDef d) => d.Id == id);
	}

	public static bool Known(string cmd)
	{
		return Cmds.Contains(cmd ?? "");
	}

	public static bool ArgOk(string cmd, string arg)
	{
		if (cmd == "gate")
		{
			return Find(arg) != null;
		}
		if (cmd == "force")
		{
			return Kinds.Contains(arg ?? "");
		}
		return arg == "go";
	}

	public static string UnknownText(string cmd)
	{
		return "hrows: unknown Hostage step '" + cmd + "'. Known: " + string.Join(", ", Cmds) + ".";
	}

	public static string ArgText(string cmd)
	{
		return "hrows " + cmd + ": " + ((cmd == "gate") ? ("argument must be a Hostage row id (" + string.Join(" / ", Defs.Select((RowDef d) => d.Id)) + ")") : ((cmd == "force") ? ("argument must be one of " + string.Join(" / ", Kinds)) : "argument must be go")) + ".";
	}

	public static bool IsGate(string step)
	{
		return step?.StartsWith("hrows:gate:", StringComparison.Ordinal) ?? false;
	}

	public static bool VersionOk(string rowId, string live)
	{
		RowDef rowDef = Find(rowId);
		if (rowDef != null)
		{
			return PatchCheckCore.VersionAtLeast(live, rowDef.MinVersion);
		}
		return false;
	}

	public static string NeedText(string rowId, string live)
	{
		return "INFO: needs Hostage " + (Find(rowId)?.MinVersion ?? "?").Replace(".0", "").TrimEnd('.') + " or newer (live Hostage is " + (string.IsNullOrEmpty(live) ? "not running" : live) + "). That build is not installed yet - nothing was spawned. Nothing is wrong with what is installed.";
	}

	public static string Log(string cmd, string arg, string reply)
	{
		return "[HROWS] " + cmd + ":" + arg + " -> " + reply;
	}

	public static string Short(string cmd)
	{
		return "Hostage test " + cmd;
	}
}

using System.Linq;

namespace TestBench;

public static class OutfitRowsCore
{
	public sealed class Cmd
	{
		public string Name;

		public string MinVersion;

		public string Marker;

		public string[] Args;

		public int Prio;
	}

	public const string Mod = "OutfitMod";

	public const string Verb = "ohook";

	public static readonly Cmd[] Cmds = new Cmd[15]
	{
		new Cmd
		{
			Name = "witrescan",
			MinVersion = "0.7.374.0",
			Marker = "[WORDRESCAN-TEST]",
			Args = new string[3] { "start", "punch", "judge" },
			Prio = -1
		},
		new Cmd
		{
			Name = "witreact",
			MinVersion = "0.7.375.0",
			Marker = "[WITREACT-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "healroe",
			MinVersion = "0.7.376.0",
			Marker = "[HEALROE-TEST]",
			Args = new string[1] { "go" },
			Prio = 0
		},
		new Cmd
		{
			Name = "bleedfirst",
			MinVersion = "0.7.377.0",
			Marker = "[BLEEDFIRST-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "tiediag",
			MinVersion = "0.7.378.0",
			Marker = "[TIEDIAG-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "spareunarmed",
			MinVersion = "0.7.379.0",
			Marker = "[SPAREUNARMED-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "anymeansthreat",
			MinVersion = "0.7.380.0",
			Marker = "[ANYMEANS-TEST]",
			Args = new string[1] { "go" },
			Prio = 3
		},
		new Cmd
		{
			Name = "surrenderguard",
			MinVersion = "0.7.381.0",
			Marker = "[SURRENDERGUARD-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "subdueprobe",
			MinVersion = "0.7.382.0",
			Marker = "[SUBDUEPROBE-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "subdue",
			MinVersion = "0.7.382.0",
			Marker = "[SUBDUE-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "gw2chest",
			MinVersion = "0.7.383.0",
			Marker = "[GW2CHEST-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "gw2notask",
			MinVersion = "0.7.383.0",
			Marker = "[GW2NOTASK-TEST]",
			Args = new string[2] { "start", "judge" },
			Prio = -1
		},
		new Cmd
		{
			Name = "chronicle",
			MinVersion = "0.7.384.0",
			Marker = "[CHRONICLE-TEST]",
			Args = new string[2] { "go", "judge" },
			Prio = -1
		},
		new Cmd
		{
			Name = "scoretoast",
			MinVersion = "0.7.386.0",
			Marker = "[SCORETOAST-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		},
		new Cmd
		{
			Name = "witnessonly",
			MinVersion = "0.7.387.0",
			Marker = "[WITNESSONLY-TEST]",
			Args = new string[1] { "go" },
			Prio = -1
		}
	};

	public static Cmd Find(string name)
	{
		return Cmds.FirstOrDefault((Cmd c) => c.Name == name);
	}

	public static bool Known(string name)
	{
		return Find(name) != null;
	}

	public static bool ArgOk(string name, string arg)
	{
		return Find(name)?.Args.Contains(arg ?? "") ?? false;
	}

	public static string MinVersion(string name)
	{
		return Find(name)?.MinVersion;
	}

	public static int PrioFor(string name)
	{
		return Find(name)?.Prio ?? (-1);
	}

	public static string Marker(string name)
	{
		return Find(name)?.Marker;
	}

	public static bool VersionOk(string name, string live)
	{
		Cmd cmd = Find(name);
		if (cmd != null)
		{
			return PatchCheckCore.VersionAtLeast(live, cmd.MinVersion);
		}
		return false;
	}

	public static string NeedText(string name, string live)
	{
		return "INFO: needs Outfit " + (MinVersion(name) ?? "?").Replace(".0", "").TrimEnd('.') + " or newer (live Outfit is " + (string.IsNullOrEmpty(live) ? "not running" : live) + "). That build is not installed yet - the test hook is part of it. Nothing is wrong with what is installed.";
	}

	public static string UnknownText(string name)
	{
		return "ohook: unknown Outfit hook '" + name + "'. Known: " + string.Join(", ", Cmds.Select((Cmd c) => c.Name)) + ".";
	}

	public static string ArgText(string name)
	{
		return "ohook " + name + ": argument must be one of " + string.Join(" / ", Find(name)?.Args ?? new string[0]) + ".";
	}

	public static string Log(string name, string arg, string reply, bool prioSet, string wasName)
	{
		return "[OHOOK] " + name + ":" + arg + " -> " + reply + (prioSet ? (" (F3 row 9 was set for this call and put back to " + wasName + ")") : "");
	}

	public static string Short(string name)
	{
		return "Outfit test " + name;
	}
}

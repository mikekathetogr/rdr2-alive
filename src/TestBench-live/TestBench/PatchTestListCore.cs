using System.Linq;

namespace TestBench;

public static class PatchTestListCore
{
	public const string Group = "Patch testlist";

	public static readonly (string Patch, string RowId)[] Entries = new(string, string)[128]
	{
		("TestBench 0.1.96", "owners"),
		("Outfit 0.7.537", "ownnames"),
		("Hostage 0.6.159", "owncaptives"),
		("Downed 0.1.35", "ownlaw"),
		("Outfit 0.7.363", "roeignore"),
		("Outfit 0.7.363", "roekeep"),
		("Outfit 0.7.363", "roego"),
		("Hostage 0.6.105", "crewdrop"),
		("Hostage 0.6.106", "grittune"),
		("Outfit 0.7.367", "pfgate"),
		("Outfit 0.7.368", "crewlabel"),
		("Wounds 0.9.9.47", "limbhit"),
		("Wounds 0.9.9.48", "shooterid"),
		("Hostage 0.6.107", "assess"),
		("Hostage 0.6.108", "events"),
		("Hostage 0.6.109", "crewdropfar"),
		("Hostage 0.6.110", "farpressure"),
		("Hostage 0.6.110", "personality"),
		("Hostage 0.6.111", "flee"),
		("Hostage 0.6.112", "stayput"),
		("TestBench 0.1.48", "leftrider"),
		("Hostage 0.6.113", "arrestsnap"),
		("Outfit 0.7.369", "pfcheck"),
		("Outfit 0.7.370", "tieclip"),
		("Outfit 0.7.371", "lightheal"),
		("Wounds 0.9.9.50", "deadname"),
		("Hostage 0.6.114", "eventsvis"),
		("Hostage 0.6.115", "animlog"),
		("Outfit 0.7.373", "range45"),
		("Outfit 0.7.373", "range65"),
		("Hostage 0.6.116", "letgo"),
		("Wounds 0.9.9.54", "kopunch"),
		("Wounds 0.9.9.54", "kopunchfree"),
		("Wounds 0.9.9.54", "kopunchcuff"),
		("Outfit 0.7.374", "witrescan"),
		("Outfit 0.7.375", "witreact"),
		("Outfit 0.7.376", "healroe"),
		("Outfit 0.7.377", "bleedfirst"),
		("Outfit 0.7.378", "tiediag"),
		("Outfit 0.7.379", "spareunarmed"),
		("Outfit 0.7.380", "anymeansthreat"),
		("Outfit 0.7.381", "surrenderguard"),
		("Hostage 0.6.117", "unarmed"),
		("Hostage 0.6.118", "stayfast"),
		("Hostage 0.6.119", "gritodds"),
		("Hostage 0.6.119", "lim6"),
		("Hostage 0.6.120", "hogretry"),
		("Hostage 0.6.121", "unarmedbeh"),
		("Hostage 0.6.121", "lim1"),
		("Hostage 0.6.121", "lim2"),
		("Hostage 0.6.121", "lim3"),
		("Hostage 0.6.121", "lim4"),
		("Hostage 0.6.121", "lim5"),
		("Hostage 0.6.122", "lim7"),
		("Hostage 0.6.122", "lim8"),
		("Hostage 0.6.123", "hostage30"),
		("Outfit 0.7.382", "subdueprobe"),
		("Outfit 0.7.382", "subdue"),
		("Outfit 0.7.383", "gw2chest"),
		("Outfit 0.7.383", "gw2notask"),
		("GangWar2 2.0.0", "gw2probe"),
		("Outfit 0.7.384", "chronicle"),
		("Chronicle 0.1.0", "chronself"),
		("Chronicle 0.1.0", "chronhostage"),
		("Chronicle 0.1.1", "chronnew"),
		("DistrictLife 0.1.0", "distlife"),
		("DistrictLife 0.1.0", "distlifecap"),
		("DistrictLife 0.1.0", "distlifeoff"),
		("Wounds 0.9.9.53", "smallentry"),
		("Wounds 0.9.9.55", "lfdrevive"),
		("Honor 0.1.1", "honorcounts"),
		("Wounds 0.9.9.58", "dlbelly"),
		("Wounds 0.9.9.58", "dlmission"),
		("Wounds 0.9.9.58", "dlgang"),
		("Wounds 0.9.9.58", "dlunpinned"),
		("Wounds 0.9.9.58", "dlbrain"),
		("Wounds 0.9.9.58", "dljaw"),
		("Wounds 0.9.9.58", "dlheart"),
		("Wounds 0.9.9.58", "dlspine"),
		("Nemesis 2.40", "leftfordead"),
		("Nemesis 2.43", "identity"),
		("Nemesis 2.44", "witnesstension"),
		("Nemesis 2.42", "kocount"),
		("Honor 0.1.2", "woundfilter"),
		("Outfit 0.7.386", "scoretoast"),
		("Outfit 0.7.387", "witnessonly"),
		("Wounds 0.9.9.61", "fatalfirst"),
		("Wounds 0.9.9.62", "kostatus"),
		("Wounds 0.9.9.57", "bleedall"),
		("Wounds 0.9.9.63", "deadneverko"),
		("Wounds 0.9.9.60", "throatslit"),
		("Wounds 0.9.9.59", "deadgundrop"),
		("GangWar2 2.0.3", "gw2autowar"),
		("GangWar2 2.0.3", "gw2campwar"),
		("GangWar2 2.0.3", "gw2warflag"),
		("Outfit 0.7.403", "census"),
		("Nemesis 2.53", "crewlow"),
		("Nemesis 2.53", "crewhigh"),
		("Nemesis 2.53", "crewlive"),
		("Nemesis 2.53", "crewsquad"),
		("Nemesis 2.54", "dangerprobe"),
		("Nemesis 2.54", "dangersquad"),
		("Nemesis 2.54", "dangerjudge"),
		("Hostage 0.6.131", "persistdup"),
		("Outfit 0.7.399", "campguard"),
		("Outfit 0.7.400", "holdstatus"),
		("Outfit 0.7.400", "holdshoot"),
		("Outfit 0.7.400", "holdexec"),
		("Nemesis 2.55", "ratjudge"),
		("Nemesis 2.55", "spotjudge"),
		("Nemesis 2.55", "spotintel"),
		("Nemesis 2.55", "ratcrew"),
		("Nemesis 2.55", "ratroll"),
		("Nemesis 2.55", "ratenemy"),
		("Nemesis 2.55", "ratletter"),
		("Nemesis 2.55", "ratintel"),
		("Nemesis 2.55", "ratclear"),
		("Nemesis 2.56", "warlink"),
		("Outfit 0.7.404", "crewhandles"),
		("Nemesis 2.58", "cfbus"),
		("Outfit 0.7.405", "cfwarnstatus"),
		("Outfit 0.7.405", "cfwarnfake"),
		("Nemesis 2.57", "crewratblip"),
		("Nemesis 2.58", "cfe2e"),
		("Outfit 0.7.406", "calltiersquad"),
		("Outfit 0.7.406", "calltierall"),
		("Outfit 0.7.406", "calltierred"),
		("Outfit 0.7.406", "calltierredgo")
	};

	public static string PatchOf(string rowId)
	{
		(string, string)[] entries = Entries;
		for (int i = 0; i < entries.Length; i++)
		{
			(string, string) tuple = entries[i];
			if (tuple.Item2 == rowId)
			{
				return tuple.Item1;
			}
		}
		return null;
	}

	public static string Tag(string patch)
	{
		return patch?.Replace("Hostage ", "Host ").Replace("Outfit ", "Outf ").Replace("Wounds ", "Wnds ")
			.Replace("GangWar2 ", "GW2 ")
			.Replace("Chronicle ", "Chr ")
			.Replace("DistrictLife ", "DLife ")
			.Replace("Honor ", "Hnr ")
			.Replace("Nemesis ", "Nem ");
	}

	public static string Label(string rowId, string label)
	{
		string text = PatchOf(rowId);
		if (text != null)
		{
			return "[" + Tag(text) + "] " + label;
		}
		return label;
	}

	public static bool IsListed(string rowId)
	{
		return PatchOf(rowId) != null;
	}

	public static string Layout()
	{
		return "Patch testlist: " + string.Join(" | ", Entries.Select(((string Patch, string RowId) e) => e.Patch + " -> " + e.RowId));
	}
}

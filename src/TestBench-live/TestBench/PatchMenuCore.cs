using System;
using System.Collections.Generic;
using System.Linq;

namespace TestBench;

public static class PatchMenuCore
{
	public static bool Enabled = true;

	public static bool ShowArchive = false;

	public const string ArchivePrefix = "Archive - ";

	public const string Utilities = "Utilities";

	public static bool Tonight = true;

	public const string TonightOff = "Tonight's rows are off ([TestBench] TonightRows=false).";

	public static readonly string[] TonightGroups = new string[8] { "GangWar2 2.0.3", "Outfit 0.7.403", "Nemesis 2.53", "Nemesis 2.54", "Hostage 0.6.131", "Outfit 0.7.399", "Outfit 0.7.400", "Nemesis 2.55" };

	public static bool Dec10 = true;

	public static readonly string[] Dec10Groups = new string[1] { "10 Dec later patches" };

	public static bool CallTierRows = true;

	public static readonly string[] CallTierGroups = new string[1] { "Outfit 0.7.406 three-tier call" };

	public const string CallTierOff = "The Outfit 0.7.406 call-tier rows are off ([TestBench] CallTierRows=false). Nothing was run.";

	public static readonly KeyValuePair<string, string[]>[] Current = new KeyValuePair<string, string[]>[23]
	{
		P("Outfit 0.7.450 (rat meets his contact)", "ratmeet"),
		P("Outfit 0.7.449 (robbery in progress)", "robberyforce", "robberystatus"),
		P("Outfit 0.7.448 (escort roadblock)", "roadblockscene", "roadblockclear"),
		P("Outfit 0.7.447 (message favour: drinking / dice)", "messagescene", "messageclear"),
		P("Outfit 0.7.446 (lived-in hideout camp)", "hideoutcamp", "hideoutclear"),
		P("10 Dec later patches (crew handles, warnings, war link, crew-rat blips)", "warlink", "crewhandles", "cfbus", "cfwarnstatus", "cfwarnfake", "crewratblip", "cfe2e"),
		P("Outfit 0.7.406 three-tier call (Call squad, Call all, Red alert)", "calltiersquad", "calltierall", "calltierred", "calltierredgo"),
		P("GangWar2 2.0.3 (grudge, camp war, war flag)", "gw2autowar", "gw2campwar", "gw2warflag"),
		P("Outfit 0.7.403 (town crowd reduction)", "census"),
		P("Nemesis 2.53 (squad size from threat)", "crewlow", "crewhigh", "crewlive", "crewsquad"),
		P("Nemesis 2.54 (red dots on approach)", "dangerprobe", "dangersquad", "dangerjudge"),
		P("Hostage 0.6.131 (duplicate cleaner)", "persistdup"),
		P("Outfit 0.7.399 (camp guard)", "campguard"),
		P("Outfit 0.7.400 (hold-position fire)", "holdstatus", "holdshoot", "holdexec"),
		P("Nemesis 2.55 (rats, spotting)", "ratjudge", "spotjudge", "spotintel", "ratcrew", "ratroll", "ratenemy", "ratletter", "ratintel", "ratclear"),
		P("Nemesis 2.40-2.44 (history, KO, one identity, witnesses)", "leftfordead", "kocount", "identity", "witnesstension"),
		P("Honor 0.1.2 (counts, Wounds events)", "woundfilter", "honorcounts"),
		P("Outfit 0.7.386-0.7.387 (no score, witnesses)", "scoretoast", "witnessonly"),
		P("Wounds 0.9.9.58 (only a brain shot kills)", "dlbrain", "dljaw", "dlheart", "dlspine", "dlbelly", "dlunpinned", "dlmission", "dlgang"),
		P("Wounds 0.9.9.57-0.9.9.63 (blood, guns, cards)", "fatalfirst", "kostatus", "bleedall", "deadneverko", "throatslit", "deadgundrop"),
		P("Wounds 0.9.9.55 (installed 9 Dec, untested)", "lfdrevive"),
		P("Chronicle 0.1.1+ (installed, untested)", "chronnew"),
		P("Slot: score-toast rows from TestBench 0.1.81 (none yet)")
	};

	public static readonly string[] UtilityIds = new string[6] { "dsprun", "heal", "cash", "guns", "tpcamp", "setreset" };

	public static bool Dec10Shown
	{
		get
		{
			if (Dec10)
			{
				return Tonight;
			}
			return false;
		}
	}

	public static bool CallTierShown
	{
		get
		{
			if (CallTierRows)
			{
				return Tonight;
			}
			return false;
		}
	}

	public static bool IsDec10(string group)
	{
		if (group == null)
		{
			return false;
		}
		string[] dec10Groups = Dec10Groups;
		foreach (string text in dec10Groups)
		{
			if (group.StartsWith(text + " (", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsCallTier(string group)
	{
		if (group == null)
		{
			return false;
		}
		string[] callTierGroups = CallTierGroups;
		foreach (string text in callTierGroups)
		{
			if (group.StartsWith(text + " (", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public static bool Hidden(string group)
	{
		if ((Tonight || !IsTonight(group)) && (Dec10Shown || !IsDec10(group)))
		{
			if (!CallTierShown)
			{
				return IsCallTier(group);
			}
			return false;
		}
		return true;
	}

	public static bool IsTonight(string group)
	{
		if (group == null)
		{
			return false;
		}
		string[] tonightGroups = TonightGroups;
		foreach (string text in tonightGroups)
		{
			if (group.StartsWith(text + " (", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	private static KeyValuePair<string, string[]> P(string g, params string[] ids)
	{
		return new KeyValuePair<string, string[]>(g, ids);
	}

	public static HashSet<string> CurrentIds()
	{
		return new HashSet<string>(Current.SelectMany((KeyValuePair<string, string[]> kv) => kv.Value).Concat(UtilityIds), StringComparer.OrdinalIgnoreCase);
	}

	public static string[] Groups(IList<Row> all, string[] oldGroups)
	{
		HashSet<string> hashSet = new HashSet<string>(all.Select((Row r) => r.Id), StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		KeyValuePair<string, string[]>[] current = Current;
		for (int i = 0; i < current.Length; i++)
		{
			KeyValuePair<string, string[]> keyValuePair = current[i];
			if (keyValuePair.Value.Any(hashSet.Contains) && !Hidden(keyValuePair.Key))
			{
				list.Add(keyValuePair.Key);
			}
		}
		if (UtilityIds.Any(hashSet.Contains))
		{
			list.Add("Utilities");
		}
		if (ShowArchive)
		{
			HashSet<string> cur = CurrentIds();
			foreach (string og in oldGroups)
			{
				if (all.Any((Row r) => r.Group == og && !cur.Contains(r.Id)))
				{
					list.Add("Archive - " + og);
				}
			}
		}
		return list.ToArray();
	}

	public static List<Row> RowsFor(string group, IList<Row> all)
	{
		if (group == null)
		{
			return new List<Row>();
		}
		if (group == "Utilities")
		{
			return (from id in UtilityIds
				select all.FirstOrDefault((Row r) => r.Id == id) into r
				where r != null
				select r).ToList();
		}
		if (group.StartsWith("Archive - ", StringComparison.Ordinal))
		{
			if (!ShowArchive)
			{
				return new List<Row>();
			}
			string og = group.Substring("Archive - ".Length);
			HashSet<string> cur = CurrentIds();
			return all.Where((Row r) => r.Group == og && !cur.Contains(r.Id)).ToList();
		}
		KeyValuePair<string, string[]>[] current = Current;
		for (int i = 0; i < current.Length; i++)
		{
			KeyValuePair<string, string[]> keyValuePair = current[i];
			if (!(keyValuePair.Key == group) || Hidden(keyValuePair.Key))
			{
				continue;
			}
			return (from id in keyValuePair.Value
				select all.FirstOrDefault((Row r) => r.Id == id) into r
				where r != null
				select r).ToList();
		}
		return new List<Row>();
	}

	public static int VisibleRowCount(IList<Row> all, string[] oldGroups)
	{
		return Groups(all, oldGroups).Sum((string g) => RowsFor(g, all).Count);
	}

	public static string Describe()
	{
		return "patch menu " + (Enabled ? ("ON (only staged / untested patches + Utilities; Archive " + (ShowArchive ? "shown" : "hidden") + ")") : "OFF (0.1.82 menu)");
	}
}

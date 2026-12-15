using System;
using System.Collections.Generic;

namespace TestBench;

public static class GapCore
{
	public sealed class Item
	{
		public string Id;

		public string Label;

		public string Cover;

		public bool Later;

		public Item(string id, string label, string cover, bool later = false)
		{
			Id = id;
			Label = label;
			Cover = cover;
			Later = later;
		}
	}

	public const string Step = "norows";

	public const string RowId = "norows";

	public static readonly Item[] Catalog = new Item[11]
	{
		new Item("gritbar", "Layered grit", "gritbar"),
		new Item("hogonly", "Hogtie-only crew arrest", "hogonly"),
		new Item("healcap", "Capture then heal (gang first)", "healcap"),
		new Item("leadbase", "Go back to base with a held man", "leadbase"),
		new Item("crewcarry", "Crew carry fallen and hostages", "crewcarry"),
		new Item("crewcpr", "Crew CPR on a downed rider", "crewcpr"),
		new Item("swapguys", "Hostage for my guys (swap)", "swapguys"),
		new Item("surrender", "Surrender / tie scenes", "surtie"),
		new Item("anymeans", "Any means necessary", "surany"),
		new Item("mod217", "Bag-guns scan (performance)", null),
		new Item("redm", "RedM port", null, later: true)
	};

	public static readonly string[] UntestedIds = new string[4] { "leadbase", "crewcarry", "crewcpr", "swapguys" };

	public static string Label()
	{
		return "Features still with no test row";
	}

	public static string DoText()
	{
		return "Press Enter. The line lists any feature on the current board that still has no TestBench row, and names the UNTESTED rows that already exist.";
	}

	public static string SeeText()
	{
		return "A status line: missing rows (if any), then UNTESTED rows you still need to run. RedM is later, not a row.";
	}

	public static List<string> Missing(ICollection<string> rowIds)
	{
		List<string> list = new List<string>();
		ICollection<string> collection = rowIds ?? new string[0];
		Item[] catalog = Catalog;
		foreach (Item item in catalog)
		{
			if (!item.Later && (string.IsNullOrEmpty(item.Cover) || !collection.Contains(item.Cover)))
			{
				list.Add(item.Label);
			}
		}
		return list;
	}

	public static List<string> Later()
	{
		List<string> list = new List<string>();
		Item[] catalog = Catalog;
		foreach (Item item in catalog)
		{
			if (item.Later)
			{
				list.Add(item.Label);
			}
		}
		return list;
	}

	public static List<string> Untested(ICollection<string> rowIds)
	{
		List<string> list = new List<string>();
		ICollection<string> collection = rowIds ?? new string[0];
		string[] untestedIds = UntestedIds;
		foreach (string id in untestedIds)
		{
			if (collection.Contains(id))
			{
				Item item = Array.Find(Catalog, (Item x) => x.Id == id);
				list.Add((item != null) ? item.Label : id);
			}
		}
		return list;
	}

	public static string Format(ICollection<string> rowIds)
	{
		List<string> list = Missing(rowIds);
		List<string> list2 = Later();
		List<string> list3 = Untested(rowIds);
		string text = ((list.Count != 0) ? ("No row yet: " + string.Join("; ", list) + ".") : "No playable feature on the current board is missing a row.");
		if (list2.Count > 0)
		{
			text = text + " Later, not started: " + string.Join("; ", list2) + ".";
		}
		if (list3.Count > 0)
		{
			text = text + " UNTESTED (row exists, run it in game): " + string.Join("; ", list3) + ".";
		}
		return text;
	}
}

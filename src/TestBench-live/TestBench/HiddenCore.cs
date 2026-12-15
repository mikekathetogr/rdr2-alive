using System;
using System.Collections.Generic;
using System.Linq;

namespace TestBench;

public static class HiddenCore
{
	public static readonly string[] Default = new string[11]
	{
		"tieonly", "squad1", "squad5", "squad10", "crewside", "surtie", "dressing", "interro", "f3look", "meds",
		"slbribe"
	};

	private static HashSet<string> _ids = new HashSet<string>(Default, StringComparer.OrdinalIgnoreCase);

	public static IEnumerable<string> Ids => _ids.OrderBy((string x) => x, StringComparer.OrdinalIgnoreCase);

	public static bool IsHidden(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			return _ids.Contains(id);
		}
		return false;
	}

	public static void Apply(string iniValue)
	{
		if (iniValue == null)
		{
			_ids = new HashSet<string>(Default, StringComparer.OrdinalIgnoreCase);
			return;
		}
		_ids = new HashSet<string>(from x in iniValue.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
			select x.Trim(), StringComparer.OrdinalIgnoreCase);
	}

	public static string Describe()
	{
		if (_ids.Count != 0)
		{
			return "hidden rows: " + string.Join(", ", Ids);
		}
		return "no rows hidden";
	}
}

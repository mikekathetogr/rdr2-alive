using System;
using System.Linq;

namespace TestBench;

public static class RowCleanupCore
{
	public static bool Enabled = true;

	public static readonly string[] Passed = new string[4] { "leftrider", "deadname", "grittune", "arrestsnap" };

	public static bool IsCleaned(string id)
	{
		if (Enabled && !string.IsNullOrEmpty(id))
		{
			return Passed.Contains(id, StringComparer.OrdinalIgnoreCase);
		}
		return false;
	}

	public static string Describe()
	{
		if (!Enabled)
		{
			return "row cleanup OFF (RowCleanup=false): all four rows shown";
		}
		return "row cleanup ON, off the menu: " + string.Join(", ", Passed);
	}
}

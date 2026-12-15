using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class DeadNames
{
	public static bool Taken(string name, IEnumerable<string> memberNames)
	{
		if (!string.IsNullOrWhiteSpace(name) && memberNames != null)
		{
			return memberNames.Any((string n) => string.Equals((n ?? "").Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	public static bool Retired(string name, IEnumerable<(string name, string state)> members)
	{
		if (!string.IsNullOrWhiteSpace(name) && members != null)
		{
			return members.Any(((string name, string state) m) => m.state == "dead" && string.Equals((m.name ?? "").Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	public static string Fresh(Func<string> draw, Func<string, bool> taken, int tries = 25)
	{
		string j = draw();
		for (int i = 1; i < tries; i++)
		{
			if (!taken(j))
			{
				break;
			}
			j = draw();
		}
		return j;
	}

	public static bool BodyDeath(bool on, bool exists, bool dead, string state)
	{
		if (on && exists && dead)
		{
			return state != "dead";
		}
		return false;
	}

	public static bool DropBind(bool on, bool exists, bool ourName)
	{
		return on && !exists && ourName;
	}
}

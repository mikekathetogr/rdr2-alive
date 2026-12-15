using System;

namespace OutfitMod;

internal static class ClerkName
{
	public static bool IsBlank(string n)
	{
		if (!string.IsNullOrWhiteSpace(n))
		{
			return n.Trim().Equals("Stranger", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static string PrettyKind(string kind)
	{
		if (string.IsNullOrWhiteSpace(kind))
		{
			return null;
		}
		string i = kind.Trim();
		if (i.Equals("barkeep", StringComparison.OrdinalIgnoreCase) || i.Equals("bartender", StringComparison.OrdinalIgnoreCase))
		{
			return "Bartender";
		}
		return TitleCase(i);
	}

	public static string TitleCase(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return null;
		}
		string[] parts = s.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < parts.Length; i++)
		{
			string w = parts[i];
			parts[i] = ((w.Length == 1) ? w.ToUpperInvariant() : (char.ToUpperInvariant(w[0]) + w.Substring(1).ToLowerInvariant()));
		}
		return string.Join(" ", parts);
	}

	public static string Role(string shopTitle, string town, string kind, bool isCurrentClerk)
	{
		string role = PrettyKind(kind);
		if (isCurrentClerk && !string.IsNullOrWhiteSpace(shopTitle))
		{
			string t = TitleCase(shopTitle);
			if (role == "Bartender")
			{
				return "Bartender";
			}
			return t;
		}
		if (role == null)
		{
			return null;
		}
		if (role == "Bartender")
		{
			return "Bartender";
		}
		if (!string.IsNullOrWhiteSpace(town))
		{
			string t2 = TitleCase(town);
			if (!role.StartsWith(t2 + " ", StringComparison.OrdinalIgnoreCase))
			{
				return t2 + " " + role;
			}
		}
		return role;
	}

	public static string Resolve(string knownName, bool bartender, string shopKind, string shopTitle, bool isCurrentClerk, string town, bool enabled)
	{
		if (!IsBlank(knownName))
		{
			return knownName.Trim();
		}
		if (!enabled)
		{
			return "Stranger";
		}
		string role = Role(shopTitle, town, shopKind, isCurrentClerk);
		if (role != null)
		{
			return role;
		}
		if (bartender)
		{
			return "Bartender";
		}
		return "Stranger";
	}

	public static string KillName(string posseName, string speakerName, int ped)
	{
		if (!string.IsNullOrWhiteSpace(posseName))
		{
			return posseName.Trim();
		}
		if (!IsBlank(speakerName))
		{
			return speakerName.Trim();
		}
		return "ped " + ped;
	}
}

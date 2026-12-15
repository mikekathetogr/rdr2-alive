using System.Collections.Generic;

namespace OutfitMod;

internal static class GangGuns
{
	public static bool On = true;

	public static string Label(IList<string> handed, bool stdKit, bool handGunsRule)
	{
		List<string> names = new List<string>();
		if (handed != null)
		{
			foreach (string item in handed)
			{
				string w = HandGuns.Name(item);
				if (!string.IsNullOrEmpty(w))
				{
					names.Add(DeathGuns.Pretty(w));
				}
			}
		}
		bool kit = stdKit || !handGunsRule;
		if (names.Count == 0)
		{
			if (!kit)
			{
				return "no guns - hand him one";
			}
			return "standard kit (a sidearm and a long gun)";
		}
		return string.Join(" + ", names) + (kit ? " + standard kit" : " (handed)");
	}

	public static string Stock(string name, IList<string> handed, bool stdKit, bool handGunsRule)
	{
		string i = Label(handed, stdKit, handGunsRule);
		if (i.StartsWith("no guns"))
		{
			return name + " carries no guns - hand him one.";
		}
		return name + " carries " + i + " - nothing to stock up.";
	}
}

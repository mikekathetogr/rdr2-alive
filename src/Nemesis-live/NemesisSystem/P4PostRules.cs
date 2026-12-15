using System.Collections.Generic;
using System.Globalization;

namespace NemesisSystem;

internal static class P4PostRules
{
	public const string NeedsOutfit = "Post up from YOUR GANG needs the Outfit update (GangCmd postdests/post). Until then: F2 > More > Post up at...";

	public static List<P4PostDest> ParseDests(string reply)
	{
		List<P4PostDest> list = new List<P4PostDest>();
		if (string.IsNullOrEmpty(reply))
		{
			return list;
		}
		string[] array = reply.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('|');
			if (array2.Length >= 2 && array2[0] == "D" && array2[1].Length > 0)
			{
				P4PostDest p4PostDest = new P4PostDest();
				p4PostDest.Label = array2[1];
				p4PostDest.Km = ((array2.Length >= 3) ? array2[2] : "");
				list.Add(p4PostDest);
			}
		}
		return list;
	}

	public static string PostArg(string manId, int destIndex)
	{
		return manId + "|" + destIndex.ToString(CultureInfo.InvariantCulture);
	}

	private static string QV(string q, string k)
	{
		if (string.IsNullOrEmpty(q))
		{
			return null;
		}
		string[] array = q.Split(';');
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (num > 0 && text.Substring(0, num).Trim() == k)
			{
				return text.Substring(num + 1).Trim();
			}
		}
		return null;
	}

	public static string Gate(string rowState, string heldWhy, bool captive, string body, string query)
	{
		switch ((rowState ?? "").ToLowerInvariant())
		{
		case "dead":
			return "he's dead";
		case "held":
		case "captured":
		case "kidnapped":
			return "he's held by a rival gang";
		case "recovering":
			return "he's recovering from his wounds";
		default:
			if (!string.IsNullOrEmpty(heldWhy))
			{
				return "he's held as a hostage (" + heldWhy + ")";
			}
			if (captive)
			{
				return "he's held as a captive";
			}
			switch ((body ?? "").ToLowerInvariant())
			{
			case "dead":
				return "he's dead";
			case "unconscious":
			case "lfd":
				return "he's out cold";
			case "writhing":
			case "downed":
				return "he's down and wounded";
			default:
			{
				string q = query ?? "";
				if (QV(q, "state") == "dead")
				{
					return "he's dead";
				}
				if (QV(q, "lfd") == "1" || QV(q, "ko") == "1" || QV(q, "unconscious") == "1")
				{
					return "he's out cold";
				}
				if (QV(q, "cantstand") == "1")
				{
					return "he can't stand" + (string.IsNullOrEmpty(QV(q, "cantstandwhy")) ? "" : (" (" + QV(q, "cantstandwhy") + ")"));
				}
				if (QV(q, "down") == "1")
				{
					return "he's down and wounded";
				}
				if (QV(q, "needscare") == "1")
				{
					return "he's wounded - treat him first";
				}
				return null;
			}
			}
		}
	}

	public static string GateText(string name, string why)
	{
		return (string.IsNullOrEmpty(name) ? "He" : name) + " can't be posted: " + why + ".";
	}
}

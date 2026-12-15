using System;

namespace Honor.Core;

public static class WoundFilter
{
	public static bool KindAccepted(string kind, bool fix)
	{
		string text = (kind ?? "").ToLowerInvariant();
		switch (text)
		{
		case "hit":
		case "wounded":
		case "killed":
		case "dead":
			return true;
		default:
			if (fix)
			{
				return text == "died";
			}
			return false;
		}
	}

	public static bool TextSaysPlayer(string detail)
	{
		string text = detail ?? "";
		if (text.IndexOf("by=player", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return text.IndexOf("by=you", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}
}

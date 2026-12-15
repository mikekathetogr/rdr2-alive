using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class GraveFeature
{
	public const string OffLine = "[GRAVE] grave feature is off";

	public static bool MayRegisterPrompt(bool enabled)
	{
		return enabled;
	}

	public static bool MayStart(bool enabled)
	{
		return enabled;
	}

	public static bool MayTouchBody(bool enabled)
	{
		return enabled;
	}

	public static string StartLine(bool enabled)
	{
		if (!enabled)
		{
			return "[GRAVE] grave feature is off";
		}
		return null;
	}

	public static List<string> Prompts(IEnumerable<string> labels, bool enabled)
	{
		if (!enabled)
		{
			return new List<string>();
		}
		if (labels != null)
		{
			return labels.ToList();
		}
		return new List<string>();
	}
}

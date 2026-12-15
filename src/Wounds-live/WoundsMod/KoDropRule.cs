namespace WoundsMod;

internal static class KoDropRule
{
	public enum Kind
	{
		Ragdoll,
		KnockoutTask,
		FlagsOnly
	}

	public const string StyleRagdoll = "ragdoll";

	public const string StyleKnockout = "knockout";

	public static bool UsesRagdoll(string style)
	{
		return !IsKnockoutStyle(style);
	}

	public static bool IsKnockoutStyle(string style)
	{
		if (string.IsNullOrEmpty(style))
		{
			return false;
		}
		string text = style.Trim().ToLowerInvariant();
		switch (text)
		{
		default:
			return text == "knockout-clip";
		case "knockout":
		case "ko":
		case "task":
		case "clip":
			return true;
		}
	}

	public static string Resolve(string styleFromIni, bool koClip)
	{
		string text = (string.IsNullOrEmpty(styleFromIni) ? "ragdoll" : styleFromIni.Trim().ToLowerInvariant());
		switch (text)
		{
		case "ragdoll":
		case "nm":
		case "vanilla":
			return "ragdoll";
		default:
			if (IsKnockoutStyle(text))
			{
				if (!koClip)
				{
					return "ragdoll";
				}
				return "knockout";
			}
			return "ragdoll";
		}
	}

	public static bool StockKnockoutUpgraded(string styleFromIni, bool koClip)
	{
		if (!koClip)
		{
			return IsKnockoutStyle(styleFromIni);
		}
		return false;
	}

	public static Kind Pick(string resolvedStyle, bool dead, bool alreadyDown, bool alreadyRagdoll, bool alreadyKoTask, bool gettingUp)
	{
		if (dead)
		{
			return Kind.FlagsOnly;
		}
		if (alreadyDown || alreadyRagdoll || alreadyKoTask || gettingUp)
		{
			return Kind.FlagsOnly;
		}
		if (!UsesRagdoll(resolvedStyle))
		{
			return Kind.KnockoutTask;
		}
		return Kind.Ragdoll;
	}

	public static bool ReRagdollToKeepDown(bool ragdollStyle, bool stillKo, bool dead, bool hogtied, bool carried, bool ragdollNow, bool gettingUp, bool upright)
	{
		if (ragdollStyle && stillKo && !dead && !hogtied && !carried && !ragdollNow)
		{
			return gettingUp || upright;
		}
		return false;
	}

	public static string HowText(Kind kind, bool permanent, bool blockCombat)
	{
		string text = "carriable / hogtieable" + (blockCombat ? ", reacts to nothing" : "");
		return kind switch
		{
			Kind.Ragdoll => "ragdoll drop, no knockout clip (" + text + ")", 
			Kind.FlagsOnly => "already down - flags only, no knockout clip", 
			_ => "one " + (permanent ? "permanent " : "") + "vanilla knockout (" + text + ")", 
		};
	}
}

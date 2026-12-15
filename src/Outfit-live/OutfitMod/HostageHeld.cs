using System;

namespace OutfitMod;

internal static class HostageHeld
{
	public static bool IsOwnReason(string reason)
	{
		if (string.IsNullOrEmpty(reason))
		{
			return false;
		}
		if (reason.StartsWith("your captive", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (reason.StartsWith("pinned by you", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (reason.StartsWith("hands up", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}
}

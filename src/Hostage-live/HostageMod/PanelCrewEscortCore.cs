using System;

namespace HostageMod;

internal static class PanelCrewEscortCore
{
	public static bool Enabled = true;

	public static bool ShowInPanel(bool enabled, bool allowedState)
	{
		return enabled && allowedState;
	}

	public static bool AllowedState(bool surrendered, bool bound, bool hogtied)
	{
		return surrendered || bound || hogtied;
	}

	public static void Parse(string raw, out string label, out bool on)
	{
		raw = raw ?? "";
		int bar = raw.LastIndexOf('|');
		label = ((bar >= 0) ? raw.Substring(0, bar) : raw);
		on = bar < 0 || raw.Substring(bar + 1) != "0";
	}

	public static int IndexOfTransport(string[] items)
	{
		if (items == null)
		{
			return -1;
		}
		for (int i = 0; i < items.Length; i++)
		{
			Parse(items[i], out var label, out var _);
			if (label.IndexOf("take him to camp", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return i;
			}
		}
		return -1;
	}

	public static bool IsTransportLabel(string label)
	{
		if (!string.IsNullOrEmpty(label))
		{
			return label.IndexOf("take him to camp", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public static string BlockedHint(string label)
	{
		if (string.IsNullOrEmpty(label))
		{
			return "Can't take him to camp now.";
		}
		int a = label.IndexOf('(');
		int b = label.LastIndexOf(')');
		if (a >= 0 && b > a)
		{
			return "Can't take him to camp now - " + label.Substring(a + 1, b - a - 1) + ".";
		}
		return "Can't take him to camp now.";
	}
}

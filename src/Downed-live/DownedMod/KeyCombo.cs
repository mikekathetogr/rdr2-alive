using System;
using System.Windows.Forms;

namespace DownedMod;

internal struct KeyCombo
{
	public Keys Key;

	public bool Ctrl;

	public bool Shift;

	public bool Alt;

	public bool Matches(Keys k, bool ctrl, bool shift, bool alt)
	{
		if (Key != 0 && k == Key && ctrl == Ctrl && shift == Shift)
		{
			return alt == Alt;
		}
		return false;
	}

	public override string ToString()
	{
		if (Key != 0)
		{
			return (Ctrl ? "Ctrl+" : "") + (Shift ? "Shift+" : "") + (Alt ? "Alt+" : "") + Key;
		}
		return "None";
	}

	public static bool TryParse(string s, out KeyCombo c)
	{
		c = default(KeyCombo);
		if (string.IsNullOrWhiteSpace(s) || s.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string[] array = s.Split('+');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Equals("ctrl", StringComparison.OrdinalIgnoreCase) || text.Equals("control", StringComparison.OrdinalIgnoreCase))
			{
				c.Ctrl = true;
				continue;
			}
			if (text.Equals("shift", StringComparison.OrdinalIgnoreCase))
			{
				c.Shift = true;
				continue;
			}
			if (text.Equals("alt", StringComparison.OrdinalIgnoreCase))
			{
				c.Alt = true;
				continue;
			}
			if (!Enum.TryParse<Keys>(text, ignoreCase: true, out var result))
			{
				return false;
			}
			c.Key = result;
		}
		return c.Key != Keys.None;
	}

	public static KeyCombo Of(Keys k, bool ctrl = false, bool shift = false)
	{
		KeyCombo result = default(KeyCombo);
		result.Key = k;
		result.Ctrl = ctrl;
		result.Shift = shift;
		return result;
	}
}

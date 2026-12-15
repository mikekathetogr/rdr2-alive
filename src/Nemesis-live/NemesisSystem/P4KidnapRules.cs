using System;

namespace NemesisSystem;

internal static class P4KidnapRules
{
	public static string Status(string note, string status, string k, out string newNote)
	{
		string text = null;
		string text2 = null;
		if (!string.IsNullOrEmpty(k) && k.StartsWith("K:", StringComparison.Ordinal))
		{
			string[] array = k.Substring(2).Split(':');
			if (array.Length >= 1 && array[0].Trim().Length > 0)
			{
				text = array[0].Trim();
			}
			if (array.Length >= 2 && array[1].Trim().Length > 0)
			{
				text2 = array[1].Trim();
			}
		}
		if (text == null)
		{
			text = After(status, "held by the ") ?? After(note, "held by the ");
		}
		if (text2 == null)
		{
			text2 = Near(status);
		}
		if (text != null)
		{
			int num = text.IndexOf(" near ", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			text = text.Trim().TrimEnd('.');
			if (text.Length == 0)
			{
				text = null;
			}
		}
		string text3 = ((text != null) ? ("KIDNAPPED by the " + text) : "KIDNAPPED");
		if (text2 != null)
		{
			newNote = "Ride out and get him: he's on your map.";
			return text3 + " - held near " + text2 + ((text2.IndexOf("(on your map)", StringComparison.OrdinalIgnoreCase) >= 0) ? "" : " (on your map)");
		}
		newNote = "Where they hold him isn't known yet - question their men or ask around town for a lead.";
		return text3 + ((text != null) ? " - where they hold him isn't known yet" : " - who has him and where isn't known yet");
	}

	private static string After(string s, string key)
	{
		if (string.IsNullOrEmpty(s))
		{
			return null;
		}
		int num = s.IndexOf(key, StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return null;
		}
		string text = s.Substring(num + key.Length);
		int num2 = text.IndexOf(" (", StringComparison.Ordinal);
		if (num2 >= 0)
		{
			text = text.Substring(0, num2);
		}
		return text;
	}

	private static string Near(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return null;
		}
		int num = s.IndexOf(" near ", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return null;
		}
		string text = s.Substring(num + 6);
		int num2 = text.IndexOf(" (on your map)", StringComparison.OrdinalIgnoreCase);
		if (num2 >= 0)
		{
			text = text.Substring(0, num2);
		}
		text = text.Trim();
		if (text.Length != 0)
		{
			return text;
		}
		return null;
	}

	public static string KField(string[] f)
	{
		if (f == null)
		{
			return null;
		}
		for (int i = 16; i < f.Length; i++)
		{
			if (f[i] != null && f[i].StartsWith("K:", StringComparison.Ordinal))
			{
				return f[i];
			}
		}
		return null;
	}
}

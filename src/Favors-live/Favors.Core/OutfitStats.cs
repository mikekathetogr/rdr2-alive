using System;
using System.Globalization;

namespace Favors.Core;

internal static class OutfitStats
{
	public static ManStats Parse(string json, string fullName, string first)
	{
		if (string.IsNullOrEmpty(json))
		{
			return null;
		}
		int num = json.IndexOf("\"Members\"", StringComparison.Ordinal);
		if (num < 0)
		{
			num = 0;
		}
		int num2 = num;
		while (num2 < json.Length)
		{
			int num3 = json.IndexOf("\"Name\"", num2, StringComparison.Ordinal);
			if (num3 < 0)
			{
				break;
			}
			num2 = num3 + 6;
			int num4 = json.IndexOf(':', num3);
			if (num4 < 0)
			{
				break;
			}
			int num5 = json.IndexOf('"', num4);
			if (num5 < 0)
			{
				break;
			}
			int i;
			for (i = num5 + 1; i < json.Length && json[i] != '"'; i++)
			{
				if (json[i] == '\\')
				{
					i++;
				}
			}
			string text = json.Substring(num5 + 1, i - num5 - 1);
			num2 = i + 1;
			if (string.Equals(text, fullName, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrEmpty(first) && first != "Your man" && text.StartsWith(first + " ", StringComparison.OrdinalIgnoreCase)) || string.Equals(text, first, StringComparison.OrdinalIgnoreCase))
			{
				ManStats manStats = new ManStats
				{
					Name = text,
					Aim = 50,
					Nerve = 50,
					Loyalty = 50
				};
				manStats.Loyalty = NearbyInt(json, i, "Loyalty", manStats.Loyalty);
				manStats.Aim = NearbyInt(json, i, "Accuracy", manStats.Aim);
				manStats.Nerve = NearbyInt(json, i, "Nerve", manStats.Nerve);
				if (manStats.Aim < 0)
				{
					manStats.Aim = 50;
				}
				if (manStats.Nerve < 0)
				{
					manStats.Nerve = 50;
				}
				if (manStats.Loyalty < 0)
				{
					manStats.Loyalty = 50;
				}
				return manStats;
			}
		}
		return null;
	}

	private static int NearbyInt(string json, int from, string key, int fallback)
	{
		int num = Math.Min(json.Length, from + 800);
		int num2 = json.IndexOf("\"" + key + "\"", from, StringComparison.Ordinal);
		if (num2 < 0 || num2 > num)
		{
			return fallback;
		}
		int num3 = json.IndexOf(':', num2);
		if (num3 < 0 || num3 > num)
		{
			return fallback;
		}
		for (num3++; num3 < num && (json[num3] == ' ' || json[num3] == '\t'); num3++)
		{
		}
		int i = num3;
		if (i < num && (json[i] == '-' || json[i] == '+'))
		{
			i++;
		}
		for (; i < num && char.IsDigit(json[i]); i++)
		{
		}
		if (i > num3 && int.TryParse(json.Substring(num3, i - num3), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return fallback;
	}
}

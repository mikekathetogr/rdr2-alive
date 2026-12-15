using System;
using System.Collections.Generic;
using System.Globalization;

namespace DownedMod.Core;

public sealed class WoundsInfo
{
	public bool Valid;

	public float Blood = 100f;

	public int Count;

	public int OrganScore;

	public string Raw = "";

	private static readonly Dictionary<string, int> OrganWeights = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
	{
		{ "Heart", 40 },
		{ "Brain", 40 },
		{ "Head", 30 },
		{ "Spine", 30 },
		{ "Neck", 25 },
		{ "CarotidArtery", 30 },
		{ "Lung", 25 },
		{ "FemoralArtery", 25 },
		{ "BrachialArtery", 18 },
		{ "Artery", 20 },
		{ "Liver", 20 },
		{ "Gut", 18 },
		{ "Stomach", 18 },
		{ "Kidney", 16 },
		{ "Spleen", 18 },
		{ "Pelvis", 14 },
		{ "Femur", 12 },
		{ "Bone", 8 }
	};

	public static WoundsInfo Parse(string q)
	{
		WoundsInfo woundsInfo = new WoundsInfo
		{
			Raw = (q ?? "")
		};
		if (string.IsNullOrEmpty(q))
		{
			return woundsInfo;
		}
		string[] array = q.Split(';');
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (num <= 0)
			{
				continue;
			}
			string text2 = text.Substring(0, num).Trim().ToLowerInvariant();
			string text3 = text.Substring(num + 1).Trim();
			switch (text2)
			{
			case "blood":
			{
				if (float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					woundsInfo.Blood = Math.Max(0f, Math.Min(100f, result));
					woundsInfo.Valid = true;
				}
				break;
			}
			case "state":
				woundsInfo.Valid = true;
				break;
			case "wounds":
			{
				if (text3.Length <= 0)
				{
					break;
				}
				string[] array2 = text3.Split('|');
				foreach (string text4 in array2)
				{
					if (text4.Trim().Length != 0)
					{
						woundsInfo.Count++;
						string text5 = text4;
						int num2 = text5.IndexOf('@');
						if (num2 >= 0)
						{
							text5 = text5.Substring(0, num2);
						}
						int num3 = text5.IndexOf('+');
						if (num3 >= 0)
						{
							text5 = text5.Substring(0, num3);
						}
						if (!OrganWeights.TryGetValue(text5.Trim(), out var value))
						{
							value = 6;
						}
						if (text4.IndexOf('+') >= 0)
						{
							value /= 2;
						}
						woundsInfo.OrganScore += value;
					}
				}
				break;
			}
			}
		}
		return woundsInfo;
	}
}

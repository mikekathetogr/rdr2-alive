using System;

namespace OutfitMod;

internal static class RichPal
{
	public static readonly int[] Head = new int[3] { 235, 220, 190 };

	public static readonly int[] Body = new int[3] { 230, 225, 215 };

	public static readonly int[] Money = new int[3] { 225, 200, 160 };

	public static readonly int[] Sub = new int[3] { 215, 210, 195 };

	public static readonly int[] Grey = new int[3] { 190, 190, 190 };

	public static readonly int[] Warn = new int[3] { 230, 160, 140 };

	public static readonly int[] Good = new int[3] { 170, 220, 150 };

	public static readonly int[] Prot = new int[3] { 200, 225, 180 };

	public static readonly int[] Respect = new int[3] { 200, 215, 235 };

	public static readonly int[] Aft = new int[3] { 225, 190, 170 };

	public static readonly int[] Text2 = new int[3] { 210, 200, 185 };

	public static readonly int[] Hit = new int[3] { 235, 140, 120 };

	public static readonly int[] Soft = new int[3] { 180, 180, 180 };

	public static readonly int[] MoneyOn = new int[3] { 240, 208, 120 };

	public static readonly int[] MoneyOff = new int[3] { 165, 165, 155 };

	public static readonly int[] Pct = new int[3] { 150, 205, 240 };

	public static readonly int[] Up = new int[3] { 150, 228, 150 };

	public static readonly int[] Down = new int[3] { 245, 150, 140 };

	public static readonly int[] Stamp = new int[3] { 150, 185, 215 };

	public static readonly int[] You = new int[3] { 175, 228, 150 };

	private static readonly int[][] GangPal = new int[8][]
	{
		new int[3] { 235, 150, 130 },
		new int[3] { 130, 200, 235 },
		new int[3] { 240, 205, 120 },
		new int[3] { 190, 160, 235 },
		new int[3] { 140, 225, 190 },
		new int[3] { 235, 160, 200 },
		new int[3] { 225, 185, 120 },
		new int[3] { 160, 190, 240 }
	};

	public static int[] Gang(string idOrName)
	{
		if (string.IsNullOrEmpty(idOrName))
		{
			return Grey;
		}
		string i = idOrName.Trim().ToLowerInvariant();
		switch (i)
		{
		case "vdl":
		case "you":
		case "yours":
			return You;
		default:
		{
			if (i.StartsWith("the ", StringComparison.Ordinal))
			{
				i = i.Substring(4);
			}
			int h = 17;
			string text = i;
			foreach (char c in text)
			{
				h = h * 31 + c;
			}
			return GangPal[(h & 0x7FFFFFFF) % GangPal.Length];
		}
		}
	}

	public static bool Same(int[] a, int r, int g, int b)
	{
		if (a[0] == r && a[1] == g)
		{
			return a[2] == b;
		}
		return false;
	}
}

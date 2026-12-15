using System.Collections.Generic;

namespace OutfitMod;

internal static class MenuDv
{
	public const float X = 0.012f;

	public const float Y = 0.075f;

	public const float W = 0.966f;

	public const float Lh = 0.02f;

	public const float Lh2 = 0.0172f;

	public const float Scale = 0.25f;

	public const float DetS = 0.225f;

	public const float TitleS = 0.34f;

	public const float FootS = 0.23f;

	public const float LegendS = 0.21f;

	public const int Bg0 = 10;

	public const int Bg1 = 8;

	public const int Bg2 = 6;

	public const float LabelX = 0.044f;

	public const float ValueX = 0.476f;

	public const float LabelW = 0.42000002f;

	public const float ValueW = 0.49200004f;

	public const int MaxLines = 3;

	public static List<string> Lines(string label, string value, int labChars, int valChars, int detChars, out string l0, out string v0)
	{
		label = label ?? "";
		value = value ?? "";
		List<string> extra = new List<string>();
		List<string> lw = LedgerMenu.Wrap(label, labChars);
		l0 = ((lw.Count > 0) ? lw[0] : "");
		for (int i = 1; i < lw.Count; i++)
		{
			extra.Add(lw[i]);
		}
		List<string> vw = ((value.Length == 0) ? new List<string>() : LedgerMenu.Wrap(value, valChars));
		v0 = ((vw.Count > 0) ? vw[0] : "");
		if (vw.Count > 1)
		{
			foreach (string r in LedgerMenu.Wrap(string.Join(" ", vw.GetRange(1, vw.Count - 1)), detChars))
			{
				extra.Add("  " + r);
			}
		}
		if (extra.Count > 2)
		{
			extra = extra.GetRange(0, 2);
			extra[1] = extra[1].TrimEnd() + " ...";
		}
		return extra;
	}

	public static float RowH(int extraLines)
	{
		return 0.02f + (float)extraLines * 0.0172f;
	}
}

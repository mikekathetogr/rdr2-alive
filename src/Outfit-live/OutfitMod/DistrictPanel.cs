using System.Collections.Generic;

namespace OutfitMod;

internal static class DistrictPanel
{
	public struct Line
	{
		public string Text;

		public int Kind;
	}

	public static bool On = true;

	public static List<Line> Block(string name, string owner, string men, string respect, string pushback, string detail, int chars, int maxDetail)
	{
		List<Line> L = new List<Line>();
		foreach (string s2 in LedgerMenu.Wrap((name ?? "?") + (string.IsNullOrEmpty(owner) ? "" : (" - " + owner)), chars))
		{
			L.Add(new Line
			{
				Text = s2,
				Kind = ((L.Count != 0) ? 1 : 0)
			});
		}
		List<string> parts = new List<string>();
		if (!string.IsNullOrEmpty(men))
		{
			parts.Add("men: " + men);
		}
		if (!string.IsNullOrEmpty(respect))
		{
			parts.Add("respect: " + respect);
		}
		if (!string.IsNullOrEmpty(pushback))
		{
			parts.Add("pushback: " + pushback);
		}
		List<string> det = new List<string>();
		if (parts.Count > 0)
		{
			det.AddRange(LedgerMenu.Wrap(string.Join("  |  ", parts), chars - 3));
		}
		if (!string.IsNullOrEmpty(detail))
		{
			det.AddRange(LedgerMenu.Wrap(detail, chars - 3));
		}
		if (det.Count > maxDetail)
		{
			det = det.GetRange(0, maxDetail);
			det[maxDetail - 1] += " ...";
		}
		foreach (string s in det)
		{
			L.Add(new Line
			{
				Text = "   " + s,
				Kind = 1
			});
		}
		return L;
	}
}

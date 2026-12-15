using System.Collections.Generic;

namespace OutfitMod;

internal static class RichMerge
{
	public static int Count(IEnumerable<RichLine> lines)
	{
		int i = 0;
		foreach (RichLine line in lines)
		{
			foreach (RichSeg seg in line.Segs)
			{
				if (!string.IsNullOrEmpty(seg.T))
				{
					i++;
				}
			}
		}
		return i;
	}

	public static List<RichSeg> Merge(RichLine l, float left)
	{
		float[] xs = RichText.Positions(l, left);
		List<RichSeg> R = new List<RichSeg>();
		for (int i = 0; i < l.Segs.Count; i++)
		{
			RichSeg g = l.Segs[i];
			if (!string.IsNullOrEmpty(g.T))
			{
				if (R.Count == 0 || g.X >= 0f)
				{
					R.Add(new RichSeg(g.T, g.R, g.G, g.B, g.S, xs[i]));
					continue;
				}
				RichSeg p = R[R.Count - 1];
				p.T += g.T;
				R[R.Count - 1] = p;
			}
		}
		return R;
	}
}

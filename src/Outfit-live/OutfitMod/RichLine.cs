using System.Collections.Generic;

namespace OutfitMod;

internal sealed class RichLine
{
	public List<RichSeg> Segs = new List<RichSeg>();

	public float S = 0.26f;

	public float H = 0.02f;

	public float Indent;

	public RichLine(float s = 0.26f)
	{
		S = s;
		H = ((s >= 0.25f) ? 0.02f : 0.0172f);
	}

	public RichLine Add(RichSeg g)
	{
		Segs.Add(g);
		return this;
	}
}

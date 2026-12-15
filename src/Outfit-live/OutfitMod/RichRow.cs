using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class RichRow
{
	public List<RichLine> Lines = new List<RichLine>();

	public int AccR = -1;

	public int AccG;

	public int AccB;

	public float GapAbove;

	public bool Heading;

	public List<ShareBit> Bar;

	public float BarX;

	public float BarW;

	public float BarLine;

	public float Height()
	{
		float h = GapAbove;
		foreach (RichLine i in Lines)
		{
			h += i.H;
		}
		if (Bar != null)
		{
			h += 0.004f;
		}
		return Math.Max(h, 0.012f);
	}
}

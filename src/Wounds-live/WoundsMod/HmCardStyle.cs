using System;

namespace WoundsMod;

internal struct HmCardStyle
{
	public int Shade;

	public int Alpha;

	public int SelAlpha;

	public bool Accent;

	public static readonly HmCardStyle Solid = new HmCardStyle
	{
		Shade = 0,
		Alpha = 220,
		SelAlpha = 240,
		Accent = true
	};

	public static readonly HmCardStyle Classic = new HmCardStyle
	{
		Shade = 0,
		Alpha = 175,
		SelAlpha = 200,
		Accent = false
	};

	public static HmCardStyle From(bool classic, int shade, int alpha)
	{
		if (!classic)
		{
			return Solid;
		}
		HmCardStyle classic2 = Classic;
		classic2.Shade = Math.Max(0, Math.Min(120, shade));
		classic2.Alpha = Math.Max(60, Math.Min(255, alpha));
		classic2.SelAlpha = Math.Max(classic2.Alpha, 200);
		return classic2;
	}
}

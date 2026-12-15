using RDR2.Native;

namespace HostageMod;

internal static class Gfx
{
	public const ulong DRAW_RECT = 4634806931690627109uL;

	public const ulong SET_SCRIPT_GFX_DRAW_ORDER = 14973475047787411476uL;

	public static void Begin()
	{
		try
		{
			Function.Call(14973475047787411476uL, 7);
		}
		catch
		{
		}
	}

	public static void Rect(float x, float y, float w, float h, int r, int g, int b, int a, bool centered = false)
	{
		Begin();
		if (!centered)
		{
			x += w * 0.5f;
			y += h * 0.5f;
		}
		try
		{
			Function.Call(4634806931690627109uL, x, y, w, h, r, g, b, a, true, false);
		}
		catch
		{
		}
	}
}

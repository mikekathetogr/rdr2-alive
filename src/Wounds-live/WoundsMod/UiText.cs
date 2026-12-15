using RDR2.UI;

namespace WoundsMod;

internal static class UiText
{
	public static string Clean(string s)
	{
		if (string.IsNullOrEmpty(s) || s.IndexOf('~') < 0)
		{
			return s;
		}
		return s.Replace("~", "");
	}

	public static void Draw(string text, float x, float y, float scale, int r, int g, int b, int a)
	{
		Gfx.Begin();
		Drawing.DrawText(Clean(text), x, y, scale, r, g, b, a);
	}
}

namespace WoundsMod;

internal struct HmMenuGlyph
{
	public string Text;

	public float X;

	public float Y;

	public float Scale;

	public int R;

	public int G;

	public int B;

	public int A;

	public HmMenuGlyph(string text, float x, float y, float scale, int r, int g, int b, int a)
	{
		Text = text ?? "";
		X = x;
		Y = y;
		Scale = scale;
		R = r;
		G = g;
		B = b;
		A = a;
	}
}

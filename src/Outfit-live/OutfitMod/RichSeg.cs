namespace OutfitMod;

internal struct RichSeg
{
	public string T;

	public int R;

	public int G;

	public int B;

	public float S;

	public float X;

	public RichSeg(string t, int r, int g, int b, float s = 0.26f, float x = -1f)
	{
		T = t;
		R = r;
		G = g;
		B = b;
		S = s;
		X = x;
	}
}

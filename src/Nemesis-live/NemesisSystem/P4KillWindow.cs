namespace NemesisSystem;

internal sealed class P4KillWindow
{
	private readonly long[] _t = new long[64];

	private readonly float[] _g = new float[64];

	private int _n;

	public bool LastCapped;

	public float LastRoom;

	public float Sum(long nowMs)
	{
		float num = 0f;
		for (int i = 0; i < _n; i++)
		{
			if (nowMs - _t[i] < 60000)
			{
				num += _g[i];
			}
		}
		return num;
	}

	public float Take(P4KillCfg c, long nowMs, float want)
	{
		int num = 0;
		for (int i = 0; i < _n; i++)
		{
			if (nowMs - _t[i] < 60000)
			{
				_t[num] = _t[i];
				_g[num] = _g[i];
				num++;
			}
		}
		_n = num;
		float num2 = 0f;
		for (int j = 0; j < _n; j++)
		{
			num2 += _g[j];
		}
		float num3 = c.CapPerMin - num2;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		LastRoom = num3;
		float num4 = ((want < num3) ? want : num3);
		LastCapped = num4 < want - 0.001f;
		if (num4 > 0.001f && _n < 64)
		{
			_t[_n] = nowMs;
			_g[_n] = num4;
			_n++;
		}
		if (!(num4 > 0.001f))
		{
			return 0f;
		}
		return num4;
	}
}

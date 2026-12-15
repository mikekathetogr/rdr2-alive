using System.Collections.Generic;

namespace OutfitMod;

internal sealed class LogLimiter
{
	private readonly Dictionary<string, (int at, int skipped)> _k = new Dictionary<string, (int, int)>();

	private readonly int _gapMs;

	public LogLimiter(int gapMs)
	{
		_gapMs = gapMs;
	}

	public bool Allow(string key, int now, out int more)
	{
		more = 0;
		if (!_k.TryGetValue(key, out (int, int) e))
		{
			_k[key] = (now, 0);
			return true;
		}
		if (now - e.Item1 >= _gapMs)
		{
			more = e.Item2;
			_k[key] = (now, 0);
			return true;
		}
		_k[key] = (e.Item1, e.Item2 + 1);
		return false;
	}
}

using System.Collections.Generic;

namespace OutfitMod;

internal sealed class WitnessCache07387
{
	public const int TtlMs = 8000;

	public const int Cap = 300;

	private readonly Dictionary<int, int> _at = new Dictionary<int, int>();

	private readonly Dictionary<int, bool> _unseen = new Dictionary<int, bool>();

	public int Count => _at.Count;

	public bool TryGet(int ped, int now, out bool unseen)
	{
		unseen = false;
		if (!_at.TryGetValue(ped, out var t))
		{
			return false;
		}
		int age = now - t;
		if (age < 0 || age > 8000)
		{
			_at.Remove(ped);
			_unseen.Remove(ped);
			return false;
		}
		unseen = _unseen[ped];
		return true;
	}

	public void Put(int ped, int now, bool unseen)
	{
		if (_at.Count >= 300)
		{
			_at.Clear();
			_unseen.Clear();
		}
		_at[ped] = now;
		_unseen[ped] = unseen;
	}
}

using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class WordKillGate
{
	public const int Cap = 2000;

	private readonly HashSet<int> _decided = new HashSet<int>();

	public int Decided => _decided.Count;

	public bool Needs(int h)
	{
		return !_decided.Contains(h);
	}

	public void Decide(int h)
	{
		if (_decided.Count >= 2000)
		{
			_decided.Clear();
		}
		_decided.Add(h);
	}

	public void Forget(int h)
	{
		_decided.Remove(h);
	}

	public int Prune(Func<int, bool> exists)
	{
		return _decided.RemoveWhere((int h) => !exists(h));
	}

	public bool Check(int h, int player, Func<int, int> srcOfDeath, Func<int, bool> isHuman, Func<int, bool> within200, Func<int, bool> isGangKill)
	{
		if (!Needs(h))
		{
			return false;
		}
		int s0 = 0;
		try
		{
			s0 = srcOfDeath(h);
		}
		catch
		{
		}
		if (s0 == 0)
		{
			return false;
		}
		if (s0 != player)
		{
			Decide(h);
			return false;
		}
		if (!isHuman(h))
		{
			Decide(h);
			return false;
		}
		if (!within200(h))
		{
			return false;
		}
		Decide(h);
		return isGangKill(h);
	}
}

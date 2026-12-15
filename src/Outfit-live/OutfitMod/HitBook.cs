using System.Collections.Generic;

namespace OutfitMod;

internal sealed class HitBook
{
	internal sealed class Rec
	{
		public int At;

		public int By;

		public int Hp;

		public float LastDist = -1f;
	}

	private readonly Dictionary<int, Rec> _r = new Dictionary<int, Rec>();

	public int Count => _r.Count;

	public void Observe(int ped, int by, bool damaged, bool engaged, int hp, int maxHp, int now)
	{
		if (ped == 0)
		{
			return;
		}
		_r.TryGetValue(ped, out var r);
		bool fresh = ((r != null) ? (engaged || (damaged && hp < r.Hp)) : (engaged || (damaged && hp < maxHp)));
		if (r == null)
		{
			if (!fresh)
			{
				return;
			}
			r = new Rec
			{
				Hp = hp
			};
			_r[ped] = r;
		}
		if (fresh)
		{
			r.At = now;
			r.By = by;
		}
		if (hp < r.Hp || r.Hp == 0)
		{
			r.Hp = hp;
		}
	}

	public int LastHit(int ped)
	{
		if (!_r.TryGetValue(ped, out var r))
		{
			return 0;
		}
		return r.At;
	}

	public int By(int ped)
	{
		if (!_r.TryGetValue(ped, out var r))
		{
			return 0;
		}
		return r.By;
	}

	public bool MovingAway(int ped, float dist, float speed)
	{
		if (!_r.TryGetValue(ped, out var r))
		{
			return false;
		}
		bool result = r.LastDist >= 0f && dist > r.LastDist + 0.6f && speed > 1.8f;
		r.LastDist = dist;
		return result;
	}

	public void Forget(int ped)
	{
		_r.Remove(ped);
	}

	public int Prune(int now, int keepMs)
	{
		List<int> dead = new List<int>();
		foreach (KeyValuePair<int, Rec> kv in _r)
		{
			if (now - kv.Value.At > keepMs)
			{
				dead.Add(kv.Key);
			}
		}
		foreach (int p in dead)
		{
			_r.Remove(p);
		}
		return dead.Count;
	}
}

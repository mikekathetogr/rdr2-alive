using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal sealed class FoeBook
{
	private sealed class Entry
	{
		public uint Model;

		public int At;

		public string Why;
	}

	public int KeepMs = 1800000;

	public int Max = 256;

	private readonly Dictionary<int, Entry> _d = new Dictionary<int, Entry>();

	public int Count => _d.Count;

	public bool Mark(int ped, uint model, int now, string why)
	{
		if (ped == 0 || string.IsNullOrEmpty(why))
		{
			return false;
		}
		Entry e;
		bool fresh = !_d.TryGetValue(ped, out e) || e.Model != model || e.Why != why;
		_d[ped] = new Entry
		{
			Model = model,
			At = now,
			Why = why
		};
		if (_d.Count > Max)
		{
			foreach (int i in (from kv in _d.OrderBy((KeyValuePair<int, Entry> kv) => kv.Value.At).Take(_d.Count - Max)
				select kv.Key).ToList())
			{
				_d.Remove(i);
			}
		}
		return fresh;
	}

	public string Get(int ped, uint model, int now)
	{
		if (!_d.TryGetValue(ped, out var e))
		{
			return null;
		}
		if (e.Model != 0 && model != 0 && e.Model != model)
		{
			_d.Remove(ped);
			return null;
		}
		if (KeepMs > 0 && (now < e.At || now - e.At > KeepMs))
		{
			_d.Remove(ped);
			return null;
		}
		return e.Why;
	}

	public void Forget(int ped)
	{
		_d.Remove(ped);
	}
}

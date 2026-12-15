using System;
using System.Collections.Generic;

namespace OutfitMod;

public sealed class HostileBook07426
{
	private sealed class Fight
	{
		public int Start;

		public int Last;

		public int OurShot = -1;

		public readonly Dictionary<string, int> OurAim = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

		public readonly Dictionary<string, int> Their = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

		public readonly Dictionary<string, string> TheirHow = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}

	public int GapMs = 20000;

	public int MemoryMs = 120000;

	private Fight _cur;

	private Fight _prev;

	public int Fights;

	private Fight Cur(int now)
	{
		if (_cur != null && (now - _cur.Last > GapMs || now < _cur.Last))
		{
			_prev = _cur;
			_cur = null;
		}
		if (_cur == null)
		{
			_cur = new Fight
			{
				Start = now,
				Last = now
			};
			Fights++;
		}
		_cur.Last = now;
		return _cur;
	}

	public void OurShot(int now)
	{
		Fight f = Cur(now);
		if (f.OurShot < 0)
		{
			f.OurShot = now;
		}
	}

	public void OurAim(string faction, int now)
	{
		if (!string.IsNullOrEmpty(faction))
		{
			Fight f = Cur(now);
			if (!f.OurAim.ContainsKey(faction))
			{
				f.OurAim[faction] = now;
			}
		}
	}

	public void Theirs(string faction, string how, int now)
	{
		if (!string.IsNullOrEmpty(faction))
		{
			Fight f = Cur(now);
			if (!f.Their.ContainsKey(faction))
			{
				f.Their[faction] = now;
				f.TheirHow[faction] = how ?? "";
			}
		}
	}

	private Fight Judged(int now)
	{
		if (_cur != null && now - _cur.Last <= GapMs && now >= _cur.Last)
		{
			return _cur;
		}
		if (_cur != null && now - _cur.Last <= GapMs + MemoryMs && now >= _cur.Last)
		{
			return _cur;
		}
		if (_prev != null && now - _prev.Last <= GapMs + MemoryMs && now >= _prev.Last)
		{
			return _prev;
		}
		return null;
	}

	public DipSrc07426.Verdict Verdict(string faction, int now, out string started)
	{
		started = null;
		Fight f = Judged(now);
		if (f == null || string.IsNullOrEmpty(faction))
		{
			return DipSrc07426.Verdict.Unknown;
		}
		int tv;
		int t = (f.Their.TryGetValue(faction, out tv) ? tv : (-1));
		int av;
		int a = (f.OurAim.TryGetValue(faction, out av) ? av : (-1));
		int o = ((f.OurShot >= 0 && a >= 0) ? Math.Min(f.OurShot, a) : Math.Max(f.OurShot, a));
		if (t >= 0 && (o < 0 || t <= o))
		{
			string h;
			string how = (f.TheirHow.TryGetValue(faction, out h) ? h : "");
			started = ((how == "shot") ? "they fired first" : ((how == "aim") ? "they drew on you first" : ((how.Length > 0) ? ("they " + how + " first") : "they started it")));
			return DipSrc07426.Verdict.SelfDefense;
		}
		if (o >= 0)
		{
			started = ((a >= 0 && (f.OurShot < 0 || a <= f.OurShot)) ? "you drew on them first" : "your side fired first");
			return DipSrc07426.Verdict.Ours;
		}
		return DipSrc07426.Verdict.Unknown;
	}

	public string Line(int now)
	{
		Fight f = Judged(now);
		if (f == null)
		{
			return "no fight remembered";
		}
		List<string> parts = new List<string>();
		foreach (KeyValuePair<string, int> kv2 in f.Their)
		{
			parts.Add(kv2.Key + " " + f.TheirHow[kv2.Key] + " @" + (kv2.Value - f.Start));
		}
		foreach (KeyValuePair<string, int> kv in f.OurAim)
		{
			parts.Add("we aimed at " + kv.Key + " @" + (kv.Value - f.Start));
		}
		if (f.OurShot >= 0)
		{
			parts.Add("we shot @" + (f.OurShot - f.Start));
		}
		return "fight #" + Fights + ": " + ((parts.Count == 0) ? "nothing" : string.Join(", ", parts));
	}
}

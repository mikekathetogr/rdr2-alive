using System;
using System.Collections.Generic;
using RDR2.Native;

namespace OutfitMod;

// 0.7.508 (Mike 12 Dec 21:52, wanted, riding off: "i was chased by law and my fucking guy stayed behind amongst 3 cops to
// fucing die"): Griffin Bentley stayed in the fight with the lawmen at the Valentine stables (two lung shots 21:52:15-16)
// because a man in a fight only breaks off once he's 100 m from you (LEASH 21:52:45 at 101 m) - by then he was hit, on foot,
// and at 21:53:02 he "lost you" and was sent to the hideout.
// Now, while the law is after you: if you're on a horse and he's more than 15 m off, or on foot and more than 40 m off, he
// breaks off at once, ignores the lawmen around him so they can't drag him back in, mounts up and comes with you. If you
// stand and fight close by, he still fights beside you. The ignore goes off 12 s after the last pull or when the law stops
// chasing you. Log [FLEELAW]. Kill switch: Outfit.ini FleeLawWithYou=false.
public sealed partial class OutfitScript
{
	private readonly Dictionary<Follower, int> _fleeLaw07508 = new Dictionary<Follower, int>();

	private readonly Dictionary<int, int> _fleeLawLog07508 = new Dictionary<int, int>();

	private static bool LawAfterYou07508()
	{
		try
		{
			return LAW.IS_LAW_INCIDENT_ACTIVE(N.PlayerId());
		}
		catch
		{
			return false;
		}
	}

	private bool FleeLawPull07508(Follower f, float d)
	{
		if (!Cfg.FleeLawWithYou07508 || f == null || f.Ped == 0 || !LawAfterYou07508())
		{
			return false;
		}
		bool mounted = false;
		try
		{
			mounted = N.IsOnMount(Player);
		}
		catch
		{
		}
		if (!(mounted ? (d > 15f) : (d > 40f)))
		{
			return false;
		}
		int now = Environment.TickCount;
		try
		{
			PED.SET_BLOCKING_OF_NON_TEMPORARY_EVENTS(f.Ped, toggle: true);
			f.Blocking = true;
		}
		catch
		{
		}
		_fleeLaw07508[f] = now;
		if (!_fleeLawLog07508.TryGetValue(f.Ped, out var at) || now - at >= 8000)
		{
			_fleeLawLog07508[f.Ped] = now;
			if (_fleeLawLog07508.Count > 32)
			{
				_fleeLawLog07508.Clear();
			}
			Log.Info("[FLEELAW] " + (f.M?.Name ?? "?") + " is " + d.ToString("0") + " m from you while the law chases you (you " + (mounted ? "riding" : "on foot") + ") - breaks off now and comes with you (0.7.508)");
		}
		return true;
	}

	private void FleeLawSweep07508(int now)
	{
		if (_fleeLaw07508.Count == 0)
		{
			return;
		}
		bool law = LawAfterYou07508();
		foreach (KeyValuePair<Follower, int> kv in new List<KeyValuePair<Follower, int>>(_fleeLaw07508))
		{
			if (law && now - kv.Value < 12000 && Cfg.FleeLawWithYou07508)
			{
				continue;
			}
			_fleeLaw07508.Remove(kv.Key);
			Follower f = kv.Key;
			if (f == null || f.Ped == 0 || _crewJobs.ContainsKey(f))
			{
				continue;
			}
			try
			{
				if (N.Exists(f.Ped) && !N.IsDead(f.Ped))
				{
					PED.SET_BLOCKING_OF_NON_TEMPORARY_EVENTS(f.Ped, toggle: false);
					f.Blocking = false;
					Log.Info("[FLEELAW] " + (f.M?.Name ?? "?") + " reacts to the world again (" + (law ? "12 s since the last pull" : "the law stopped chasing you") + ")");
				}
			}
			catch
			{
			}
		}
	}
}

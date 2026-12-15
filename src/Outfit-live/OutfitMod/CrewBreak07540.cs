using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Native;

namespace OutfitMod;

// 0.7.540 team grit, crew side (Mike 15 Dec 16:59 Athens: "we should use the same underlying logic. survival instinct must
// be in each man as it is in me"). Hostage owns fight-or-yield and works out your crew's team grit with the same numbers as
// every gang's; it answers per man through HostageMod.v1.TeamGrit(ped): "run", "cover" or "". Outfit owns the crew, so it
// does the moving: a man told "run" stops pushing and runs back to you (re-told every 4 s while he is 6 m+ away);
// "cover" keeps shooting; "" = back to normal, Outfit's own follow logic takes him again.
// Outfit.ini CrewActsOnGrit=false ignores it (your crew never break).
public partial class OutfitScript
{
	private int _crewBreakAt07540;

	private readonly Dictionary<int, int> _crewRun07540 = new Dictionary<int, int>();

	private void CrewBreakTick07540(int now)
	{
		if (!Cfg.CrewActsOnGrit07540 || now - _crewBreakAt07540 < 1000)
		{
			return;
		}
		_crewBreakAt07540 = now;
		Func<int, string> role = AppDomain.CurrentDomain.GetData("HostageMod.v1.TeamGrit") as Func<int, string>;
		if (role == null)
		{
			_crewRun07540.Clear();
			return;
		}
		int pl = Player;
		HashSet<int> seen = new HashSet<int>();
		foreach (Follower f in _posse.ToArray())
		{
			int h = f?.Ped ?? 0;
			if (h == 0)
			{
				continue;
			}
			seen.Add(h);
			string r = "";
			try
			{
				r = role(h) ?? "";
			}
			catch
			{
			}
			if (r != "run")
			{
				if (_crewRun07540.Remove(h))
				{
					Log.Info("[CREWBREAK] " + (f.M?.Name ?? ("ped " + h)) + " steadies - back to normal orders");
					f.NextTask = 0;
				}
				continue;
			}
			try
			{
				if (!N.Exists(h) || N.IsDead(h) || pl == 0)
				{
					continue;
				}
				bool first = !_crewRun07540.ContainsKey(h);
				if (first || now - _crewRun07540[h] >= 4000)
				{
					if (Dist2D(N.Coords(h), N.Coords(pl)) > 6f)
					{
						TASK.TASK_GO_TO_ENTITY(h, pl, -1, 3f, 3f, 0f, 0);
					}
					_crewRun07540[h] = now;
					if (first)
					{
						Log.Info("[CREWBREAK] " + (f.M?.Name ?? ("ped " + h)) + " breaks and falls back to you");
					}
				}
			}
			catch
			{
			}
		}
		foreach (int g in new List<int>(_crewRun07540.Keys))
		{
			if (!seen.Contains(g))
			{
				_crewRun07540.Remove(g);
			}
		}
	}
}

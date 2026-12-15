// Registry (pure): the list of every person DistrictLife owns. The hard cap lives here: nothing is added unless Count < cap, and Count includes the dead that have not been let go yet.
using System;
using System.Collections.Generic;
using System.Linq;

namespace DistrictLife.Core;

internal sealed class Owned
{
	public int Handle; public string Kind = "civ"; public string Town = "", Model = ""; public long BornMs, DeadAtMs, RetireAtMs; public bool Dead, Retiring; public int Partner;
	public bool Living => !Dead && !Retiring;
}

internal sealed class Registry
{
	public readonly List<Owned> Peds = new List<Owned>();
	public readonly List<int> Props = new List<int>();
	public int Spawned, Deleted, Released, Adopted;

	public int Count => Peds.Count;
	public int CountKind(string kind) => Peds.Count(p => p.Living && p.Kind == kind);
	public bool Has(int h) => Peds.Any(p => p.Handle == h);
	public bool CanAdd(int cap, int n = 1) => Peds.Count + n <= Math.Max(0, cap);

	public Owned Add(int handle, string kind, string town, string model, long nowMs)
	{
		var o = new Owned { Handle = handle, Kind = kind, Town = town ?? "", Model = model ?? "", BornMs = nowMs }; Peds.Add(o); Spawned++; return o;
	}
	public void Remove(Owned o, bool deleted) { if (Peds.Remove(o)) { if (deleted) Deleted++; else Released++; } }

	/// which kind to spawn next (one at a time): the first kind below its allocation. "family" needs two free slots. null = nothing is needed.
	public string Next(Targets alloc, int cap)
	{
		if (alloc == null) return null;
		if (CountKind("lookout") < alloc.Lookouts && CanAdd(cap)) return "lookout";
		if (CountKind("civ") < alloc.Civilians && CanAdd(cap)) return "civ";
		if (CountKind("camp") < alloc.CampMen && CanAdd(cap)) return "camp";
		if (CountKind("mom") < alloc.Pairs && CanAdd(cap, 2)) return "family";
		return null;
	}

	/// a living kind that is above its allocation (to be retired), or null. Family counts by mothers.
	public string Surplus(Targets alloc)
	{
		alloc = alloc ?? new Targets();
		if (CountKind("civ") > alloc.Civilians) return "civ";
		if (CountKind("camp") > alloc.CampMen) return "camp";
		if (CountKind("lookout") > alloc.Lookouts) return "lookout";
		if (CountKind("mom") > alloc.Pairs) return "mom";
		return null;
	}

	/// the one to remove first: the dead (already gone from the street), then a living one out of sight, then the farthest. dist/onScreen are asked per person.
	public Owned PickVictim(Func<Owned, float> dist, Func<Owned, bool> onScreen, string kind = null)
	{
		var pool = Peds.Where(p => !p.Retiring && (kind == null || p.Kind == kind || (kind == "mom" && p.Kind == "kid"))).ToList();
		if (pool.Count == 0) return null;
		var dead = pool.FirstOrDefault(p => p.Dead); if (dead != null) return dead;
		return pool.OrderBy(p => onScreen(p) ? 1 : 0).ThenByDescending(p => dist(p)).First();
	}

	/// the cap was lowered (fps back-off or ini): how many too many
	public int Excess(int cap) => Math.Max(0, Peds.Count(p => !p.Dead) - Math.Max(0, cap));
}

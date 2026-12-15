using System;
using System.Collections.Generic;
using System.Linq;
using RDR2.Math;

namespace OutfitMod;

// 0.7.504 (Mike 12 Dec 21:40, screenshot at his heartlands hideout: "in general i cant even tear the new one down. this is
// the new one. the old one is fine."): a hideout could be made but never removed. The hideout rows (Camp Q > Hideout and the
// other "Make this your hideout" spots) now have "Tear down this hideout" while you stand within 40 m of one of yours: the
// hideout, its map icon and its props (cage, post, fire, bedroll, crates) are gone, and the district stays yours. Blocked
// while a prisoner is jailed there. Your camp is not touched. Log [HIDEOUTTEAR]. Kill switch: Outfit.ini HideoutTearDown=false.
public sealed partial class OutfitScript
{
	private DistrictState HideoutNear07504(float maxM)
	{
		if (Store.Data.Districts == null)
		{
			return null;
		}
		Vector3 pp = PPos;
		DistrictState best = null;
		float bestD = maxM;
		foreach (DistrictState ds in Store.Data.Districts.Values)
		{
			if (ds == null || !ds.HasHideout)
			{
				continue;
			}
			float d = (float)Math.Sqrt((pp.X - ds.HideX) * (pp.X - ds.HideX) + (pp.Y - ds.HideY) * (pp.Y - ds.HideY));
			if (d <= bestD)
			{
				bestD = d;
				best = ds;
			}
		}
		return best;
	}

	private void HideoutTearRow07504(List<MenuItem> L)
	{
		if (!Cfg.HideoutTearDown07504)
		{
			return;
		}
		DistrictState ds = HideoutNear07504(40f);
		if (ds == null)
		{
			return;
		}
		bool jailed = (Store.Data.Prisoners ?? new List<Prisoner>()).Any((Prisoner p) => p != null && string.Equals(p.District, ds.Key, StringComparison.OrdinalIgnoreCase));
		string key = ds.Key;
		L.Add(MenuItem.Row("hidetear07504", "Tear down this hideout", jailed ? null : "the hideout and its marker go; the turf stays yours", !jailed, jailed ? "a prisoner is jailed here - deal with him first" : null, delegate
		{
			HideoutTear07504(key);
		}));
	}

	private void HideoutTear07504(string key)
	{
		DistrictState ds = null;
		Store.Data.Districts?.TryGetValue(key, out ds);
		if (ds == null || !ds.HasHideout)
		{
			return;
		}
		ds.HasHideout = false;
		try
		{
			if (_hideoutBlips.TryGetValue(key, out var b))
			{
				N.RemoveBlip(b);
				_hideoutBlips.Remove(key);
			}
		}
		catch
		{
		}
		try
		{
			if (_hideVis07460.TryGetValue(key, out var job))
			{
				HideoutClear07446(job, delete: true);
				_hideVis07460.Remove(key);
			}
		}
		catch
		{
		}
		Store.Dirty();
		Log.Info("[HIDEOUTTEAR] hideout in " + key + " torn down (blip and props removed; district stays yours)");
		Say("You tear down the hideout. The turf is still yours.");
	}
}

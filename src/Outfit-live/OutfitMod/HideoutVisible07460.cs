using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.460 (Mike 22:32 "it says this is my hideout and to bring people here to chain them but it doesnt have any cages
// or whatever?"): a hideout was only a map dot and an invisible spot. Now, whenever you are within 120 m of one of your
// hideouts, it is laid out for real around the spot you picked: a prison cage, a tie-up post, a lantern, crates, a barrel,
// a bedroll and a woodpile (same props the camp and favour camps already use). Leave past 200 m and it is packed away
// (props removed) so nothing piles up. The cage sits 3 m from the spot, inside the 6 m jail radius. The first time you arrive each session you get one line saying what it is for.
// Kill switch: Outfit.ini HideoutVisible=false.
public sealed partial class OutfitScript
{
	private readonly Dictionary<string, MJob> _hideVis07460 = new Dictionary<string, MJob>();

	private readonly HashSet<string> _hideToldVis07460 = new HashSet<string>();

	private int _hideVisNext07460;

	private static readonly string[] HvCage07460 = new string[2] { "p_prisoncage01x", "p_prisoncage02x" };

	private static readonly string[] HvPost07460 = new string[3] { "p_gangpost01x", "p_hitchingpost01x", "p_stake01x" };

	private void HideoutVisTick07460()
	{
		try
		{
			CrewCarryTick07461();
		}
		catch (Exception exCc)
		{
			Log.Dbg("[CREWCARRY] " + exCc.Message);
		}
		foreach (KeyValuePair<string, MJob> kv in _hideVis07460)
		{
			HideoutDressTick07446(kv.Value);
		}
		int now = Game.GameTime;
		if (now < _hideVisNext07460)
		{
			return;
		}
		_hideVisNext07460 = now + 1000;
		bool on = Cfg.HideoutVisible;
		Vector3 pp = PPos;
		List<string> drop = new List<string>();
		foreach (KeyValuePair<string, MJob> kv2 in _hideVis07460)
		{
			DistrictState ds0 = null;
			Store.Data.Districts?.TryGetValue(kv2.Key, out ds0);
			bool far = ds0 == null || !ds0.HasHideout || Dist2D07460(pp, ds0.HideX, ds0.HideY) > 200f;
			if (!on || far)
			{
				drop.Add(kv2.Key);
			}
		}
		foreach (string k in drop)
		{
			HideoutClear07446(_hideVis07460[k], delete: true);
			_hideVis07460.Remove(k);
			Log.Info("[HIDEOUTVIS] hideout " + k + " packed away (you left / switched off)");
		}
		if (!on || Store.Data.Districts == null)
		{
			return;
		}
		foreach (DistrictState ds in Store.Data.Districts.Values)
		{
			if (ds == null || !ds.HasHideout || _hideVis07460.ContainsKey(ds.Key))
			{
				continue;
			}
			if (Dist2D07460(pp, ds.HideX, ds.HideY) > 120f)
			{
				continue;
			}
			MJob j = new MJob();
			_hideVis07460[ds.Key] = j;
			HideoutVisDress07460(j, new Vector3(ds.HideX, ds.HideY, ds.HideZ), ds.Key);
			if (_hideToldVis07460.Add(ds.Key))
			{
				Say("Your hideout: tie men up and bring them to the cage here to jail them. Your men rest up here too.");
			}
		}
	}

	private static float Dist2D07460(Vector3 p, float x, float y)
	{
		float dx = p.X - x;
		float dy = p.Y - y;
		return (float)Math.Sqrt(dx * dx + dy * dy);
	}

	private static readonly string[] HvFire07464 = new string[3] { "p_campfirecombined01x", "p_campfire05x", "p_campfire01x" };

	private void HideoutVisDress07460(MJob j, Vector3 site, string key)
	{
		float a0 = (float)(Math.Abs((key ?? "").GetHashCode()) % 360);
		_hideA07446[j] = a0;
		DressJob07446 d = new DressJob07446 { Site = site, Start = Game.GameTime };
		void Add(string[] names, float ang, float r, bool faceIn)
		{
			d.Left.Add(new Dress07446 { Names = names, Ang = a0 + ang, R = r, FaceIn = faceIn });
		}
		Add(HvCage07460, 0f, 3f, faceIn: true);
		Add(HvPost07460, 75f, 2.6f, faceIn: true);
		Add(HoLantern07446, 40f, 2.2f, faceIn: false);
		Add(HoCrate07446, 160f, 4.2f, faceIn: true);
		Add(HoBarrel07446, 185f, 4.5f, faceIn: false);
		Add(HoBed07446, 250f, 3.4f, faceIn: true);
		Add(HoWood07446, 300f, 3.6f, faceIn: true);
		// 0.7.464 (Mike 22:56 "we need the cells still and the campfire as part of our base"): the same campfire your main camp uses,
		// 6.5 m from the spot (clear of the cage and the 6 m jail ring's middle). Like any fire since 0.7.458 it opens your camp menu.
		// Kill switch: Outfit.ini HideoutFire=false.
		if (Cfg.HideoutFire)
		{
			Add(HvFire07464, 215f, 6.5f, faceIn: false);
		}
		foreach (Dress07446 p in d.Left)
		{
			DressNextModel07446(p);
		}
		_dress07446[j] = d;
		Log.Info("[HIDEOUTVIS] hideout " + key + " laid out at " + V(site) + ": " + d.Left.Count + " props asked for (cage, post, lantern, crates, barrel, bedroll, woodpile" + (Cfg.HideoutFire ? ", campfire" : "") + ")");
	}
}
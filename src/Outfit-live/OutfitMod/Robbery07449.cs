using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

internal static class Robbery07449
{
	public static bool Enabled = true;
}

// 0.7.449 (Mike 11 Dec 21:20 "maybe its a robbery"): half of the "get X out" rescue favours are now a ROBBERY IN PROGRESS.
// You ride up on X's place outside town: X on his knees, hands up; two robbers stood over him with guns pointed at him;
// the rest keeping a lookout; his chest dragged out and a crate knocked over. Same rescue rules underneath (it IS a rescue):
// get spotted and they may shoot him (MissionExecutePct), clear them and reach him and he's saved.
// Kill switch: Outfit.ini RescueRobbery=false (all rescues are the old tied-up hostage). RescueRobberyPct = share (50).
public sealed partial class OutfitScript
{
	private static readonly string[] RobChest07449 = new string[3] { "p_chest01x", "p_chest02x", "p_trunk01x" };

	internal static bool IsRobbery07449(Favour f)
	{
		if (f != null && f.Kind == "rescue")
		{
			return f.Detail == "robbery";
		}
		return false;
	}

	private void RobberyRoll07449(Favour f)
	{
		if (f.Kind == "rescue" && Cfg.RescueRobbery && f.Detail == null && Rng.Next(100) < Cfg.RescueRobberyPct)
		{
			f.Detail = "robbery";
			f.Guards = Math.Max(2, f.Guards);
			Log.Info("[ROBBERY07449] favour " + f.Id + ": this rescue is a robbery in progress at " + f.Target + "'s place, " + f.Guards + " robbers");
		}
	}

	private string RobberyAsk07449(Favour f)
	{
		return GangWord(f) + " men are robbing " + f.Target + "'s place right now - he's on his knees with a gun on him. Get there quiet or they'll finish him.";
	}

	private string RobberyLabel07449(Favour f)
	{
		return "Stop the robbery at " + f.Target + "'s";
	}

	private string RobberyAcceptLine07449(Favour f)
	{
		return "Ride - it's happening " + TodWhen(f) + ", " + f.Guards + " of them. Two have guns on " + f.Target + ", the rest watch the road. If they see you first he's dead. Circle on your map.";
	}

	// Robber i: 0 and 1 stand over the victim with a gun on him, the rest keep a lookout further out. False = old placement.
	private bool RobberSpot07449(Favour f, MJob j, Vector3 site, int i, out Vector3 at, out float head, out string scen)
	{
		at = site;
		head = 0f;
		scen = null;
		if (!IsRobbery07449(f) || !Cfg.RescueRobbery)
		{
			return false;
		}
		if (i >= 2)
		{
			scen = "WORLD_HUMAN_GUARD_SCOUT";
			return false;
		}
		float a0 = HideoutAngle07446(j);
		Vector3 p = Ring07446(site, a0 + ((i == 0) ? 0f : 70f), 2.3f);
		float gz = GroundZ(p.X, p.Y, site.Z + 1f);
		p.Z = float.IsNaN(gz) ? site.Z : gz;
		at = p;
		head = FaceTo07446(p, site);
		return true;
	}

	// After everyone exists: the victim kneels hands up facing robber 0, robbers 0/1 aim at him, the chest and crate go down.
	private void RobberyStage07449(Favour f, MJob j, Vector3 site)
	{
		if (!IsRobbery07449(f) || !Cfg.RescueRobbery)
		{
			return;
		}
		try
		{
			int v = j.Hostage;
			int r0 = (j.Guards.Count > 0) ? j.Guards[0] : 0;
			if (v != 0 && N.Exists(v))
			{
				try
				{
					N.UncuffPed(v);
				}
				catch
				{
				}
				N.ClearTasks(v);
				TASK.TASK_HANDS_UP(v, -1, (r0 != 0) ? r0 : Player, -1, p4: false);
				PED.SET_PED_KEEP_TASK(v, toggle: true);
			}
			for (int i = 0; i < Math.Min(2, j.Guards.Count); i++)
			{
				int g = j.Guards[i];
				if (g != 0 && N.Exists(g) && v != 0)
				{
					N.ClearTasks(g);
					TASK.TASK_AIM_GUN_AT_ENTITY(g, v, -1, p3: false, 0);
					PED.SET_PED_KEEP_TASK(g, toggle: true);
				}
			}
			float a0 = HideoutAngle07446(j);
			DressJob07446 d = new DressJob07446 { Site = site, Start = Game.GameTime };
			d.Left.Add(new Dress07446 { Names = RobChest07449, Ang = a0 + 200f, R = 1.6f, FaceIn = true });
			d.Left.Add(new Dress07446 { Names = HoCrate07446, Ang = a0 + 250f, R = 2.6f });
			foreach (Dress07446 p in d.Left)
			{
				DressNextModel07446(p);
			}
			_dress07446[j] = d;
			Log.Info("[ROBBERY07449] favour " + f.Id + ": robbery staged - " + f.Target + " (ped " + v + ") hands up, " + Math.Min(2, j.Guards.Count) + " guns on him, " + Math.Max(0, j.Guards.Count - 2) + " lookouts");
		}
		catch (Exception ex)
		{
			Log.Error("[ROBBERY07449] stage: " + ex.Message);
		}
	}

	// TESTBENCH-HOOK "robbery": status, or "robbery force" turns every open rescue favour that has not appeared yet into a robbery.
	private string TbRobbery07449(string arg)
	{
		List<Favour> open = Store.Data.Favours.Where((Favour x) => x.State == "open" && x.Kind == "rescue").ToList();
		if ((arg ?? "").Trim().ToLowerInvariant() == "force")
		{
			if (!Cfg.RescueRobbery)
			{
				return "INFO robbery force: Outfit.ini RescueRobbery=false - rescues stay the old tied-up hostage";
			}
			int n = 0;
			foreach (Favour f in open)
			{
				if (f.Detail == null && (!_mjobs.TryGetValue(f.Id, out var mj) || !mj.Spawned))
				{
					f.Detail = "robbery";
					f.Guards = Math.Max(2, f.Guards);
					n++;
				}
			}
			Store.Dirty();
			string r = "robbery force: " + n + " open rescue favour(s) turned into a robbery in progress" + ((n == 0) ? " - none open; ask around town for favours until a 'Get X out' one comes up, then run this again" : " - ride to the circle");
			Log.Info("[ROBBERY07449] " + r);
			return ((n > 0) ? "PASS " : "INFO ") + r;
		}
		string s = "robbery: [Favours] RescueRobbery " + (Cfg.RescueRobbery ? "on" : "OFF") + " (" + Cfg.RescueRobberyPct + "% of rescues), open rescues " + open.Count + ", of them robberies " + open.Count(IsRobbery07449);
		Log.Info("[ROBBERY07449] " + s);
		return "PASS " + s;
	}
}

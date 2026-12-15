using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.446 (Mike 11 Dec 21:20): "favours ... theres no environment, theres no situation going on".
// A "Clear the camp" favour now rides into a real camp: a fire, tents, bedrolls, crates, a lantern, whiskey,
// and the men DOING something - a lookout with a lantern (night) or scouting (day), men sat at the fire,
// one drinking, one stood warming his hands, one resting on his bedroll at night. Same props and scenarios
// Nemesis camps and our other mods already use in game. Kill switch: Outfit.ini HideoutLivedIn=false.
// TestBench row type + switch (PatchCheckCore reads Enabled by reflection).
internal static class HideoutLived07446
{
	public static bool Enabled = true;
}

public sealed partial class OutfitScript
{
	private sealed class Dress07446
	{
		public string[] Names;
		public int Pick = -1;
		public float Ang;
		public float R;
		public bool FaceIn;
	}

	private sealed class DressJob07446
	{
		public Vector3 Site;
		public int Start;
		public int Placed;
		public readonly List<Dress07446> Left = new List<Dress07446>();
	}

	private readonly Dictionary<MJob, DressJob07446> _dress07446 = new Dictionary<MJob, DressJob07446>();

	private readonly Dictionary<MJob, float> _hideA07446 = new Dictionary<MJob, float>();

	private static readonly string[] HoFire07446 = new string[4] { "p_campfire05x", "p_campfire01x", "p_campfire02x", "p_campfirecombined01x" };

	private static readonly string[] HoTent07446 = new string[4] { "p_ambtentscrub01b", "p_ambtentgrass01b", "p_ambtentdirt01x", "p_ambtentmulch01b" };

	private static readonly string[] HoBed07446 = new string[3] { "p_bedrollopen01x", "p_bedrollopen02x", "p_bedroll01x" };

	private static readonly string[] HoWood07446 = new string[3] { "p_woodpile01x", "p_woodpile02x", "p_firewood01x" };

	private static readonly string[] HoCrate07446 = new string[3] { "p_cratestack01x", "p_crate03x", "p_crate14x" };

	private static readonly string[] HoBarrel07446 = new string[3] { "p_barrel02x", "p_barrel01x", "p_barrel_wood01x" };

	private static readonly string[] HoLantern07446 = new string[3] { "p_lantern05x", "p_lantern09x", "p_lantern01x" };

	private static readonly string[] HoWhiskey07446 = new string[3] { "p_bottlewhiskey01x", "p_bottle008x", "p_bottle01x" };

	internal bool HideoutLivedOn07446 => Cfg.HideoutLivedIn;

	private float HideoutAngle07446(MJob j)
	{
		if (!_hideA07446.TryGetValue(j, out var a))
		{
			a = (float)(Rng.NextDouble() * 360.0);
			_hideA07446[j] = a;
		}
		return a;
	}

	private static Vector3 Ring07446(Vector3 c, float angDeg, float r)
	{
		double a = angDeg * Math.PI / 180.0;
		return new Vector3(c.X + (float)(Math.Cos(a) * r), c.Y + (float)(Math.Sin(a) * r), c.Z);
	}

	private static float FaceTo07446(Vector3 from, Vector3 to)
	{
		float dx = to.X - from.X;
		float dy = to.Y - from.Y;
		float h = (float)(Math.Atan2(0f - dx, dy) * 180.0 / Math.PI);
		return (h < 0f) ? (h + 360f) : h;
	}

	// Role of the k-th man in a lived-in camp. ring=false: keep the old spread spot (lookouts).
	private string HideoutRole07446(int k, out float ang, out float r, out bool ring)
	{
		bool night = IsNight();
		ang = 0f;
		r = 0f;
		ring = true;
		switch (k)
		{
		case 0:
			ring = false;
			return night ? "WORLD_HUMAN_GUARD_LANTERN" : "WORLD_HUMAN_GUARD_SCOUT";
		case 1:
			ang = 10f; r = 1.9f;
			return "WORLD_HUMAN_FIRE_SIT";
		case 2:
			ang = 130f; r = 2.3f;
			return "WORLD_HUMAN_DRINKING";
		case 3:
			ang = 250f; r = 2.0f;
			return "WORLD_HUMAN_FIRE_STAND";
		case 4:
			ang = 40f; r = 3.2f;
			return night ? "WORLD_HUMAN_SIT_GROUND" : "WORLD_HUMAN_SMOKE";
		case 5:
			ring = false;
			return "WORLD_HUMAN_GUARD_LAZY";
		case 6:
			ang = 190f; r = 1.9f;
			return "WORLD_HUMAN_FIRE_SIT";
		default:
			ang = 70f + k * 37f; r = 2.5f;
			return "WORLD_HUMAN_FIRE_STAND";
		}
	}

	// Where the k-th hideout man stands and what he is doing. Returns false = use the old placement.
	private bool HideoutManSpot07446(MJob j, Vector3 site, int k, out Vector3 at, out float head, out string scen)
	{
		at = site;
		head = 0f;
		scen = HideoutRole07446(k, out var ang, out var r, out var ring);
		if (!ring)
		{
			return false;
		}
		float a0 = HideoutAngle07446(j);
		Vector3 p = Ring07446(site, a0 + ang, r);
		float gz = GroundZ(p.X, p.Y, site.Z + 1f);
		p.Z = float.IsNaN(gz) ? site.Z : gz;
		at = p;
		head = FaceTo07446(p, site);
		return true;
	}

	private void HideoutDressStart07446(MJob j, Vector3 site, int men)
	{
		try
		{
			float a0 = HideoutAngle07446(j);
			DressJob07446 d = new DressJob07446 { Site = site, Start = Game.GameTime };
			void Add(string[] names, float ang, float r, bool faceIn)
			{
				d.Left.Add(new Dress07446 { Names = names, Ang = a0 + ang, R = r, FaceIn = faceIn });
			}
			Add(HoFire07446, 0f, 0f, faceIn: false);
			int tents = Math.Max(1, Math.Min(3, (men + 1) / 2));
			float[] tentAng = new float[3] { 20f, 140f, 260f };
			for (int i = 0; i < tents; i++)
			{
				Add(HoTent07446, tentAng[i], 6.5f, faceIn: true);
			}
			Add(HoBed07446, 40f, 3.3f, faceIn: true);
			Add(HoBed07446, 300f, 3.3f, faceIn: true);
			Add(HoWood07446, 215f, 2.9f, faceIn: true);
			Add(HoWhiskey07446, 100f, 0.9f, faceIn: false);
			Add(HoCrate07446, 330f, 4.6f, faceIn: true);
			Add(HoBarrel07446, 350f, 4.9f, faceIn: false);
			Add(HoLantern07446, 170f, 3.8f, faceIn: false);
			int cap = Math.Max(0, Cfg.HideoutPropMax);
			while (d.Left.Count > cap)
			{
				d.Left.RemoveAt(d.Left.Count - 1);
			}
			foreach (Dress07446 p in d.Left)
			{
				DressNextModel07446(p);
			}
			_dress07446[j] = d;
			Log.Info("[HIDEOUT07446] dressing a lived-in camp at " + V(site) + ": " + d.Left.Count + " props asked for, " + men + " men");
		}
		catch (Exception ex)
		{
			Log.Error("[HIDEOUT07446] dress start: " + ex.Message);
		}
	}

	private static bool DressNextModel07446(Dress07446 p)
	{
		for (int i = p.Pick + 1; i < p.Names.Length; i++)
		{
			uint h = N.Hash2(p.Names[i]);
			bool ok = false;
			try
			{
				ok = h != 0 && STREAMING.IS_MODEL_IN_CDIMAGE(h);
			}
			catch
			{
			}
			if (ok)
			{
				p.Pick = i;
				N.RequestModel(h);
				return true;
			}
		}
		p.Pick = p.Names.Length;
		return false;
	}

	// Called every mission tick while the hideout scene exists: lays down each prop once its model has loaded.
	private void HideoutDressTick07446(MJob j)
	{
		if (!_dress07446.TryGetValue(j, out var d))
		{
			return;
		}
		int age = Game.GameTime - d.Start;
		for (int i = d.Left.Count - 1; i >= 0; i--)
		{
			Dress07446 p = d.Left[i];
			if (p.Pick < 0 || p.Pick >= p.Names.Length)
			{
				d.Left.RemoveAt(i);
				continue;
			}
			uint h = N.Hash2(p.Names[p.Pick]);
			bool loaded = false;
			try
			{
				loaded = STREAMING.HAS_MODEL_LOADED(h);
			}
			catch
			{
			}
			if (!loaded)
			{
				if (age > 4000 && age < 9000 && i % 2 == age / 1000 % 2)
				{
					N.RequestModel(h);
				}
				continue;
			}
			try
			{
				Vector3 at = (p.R <= 0f) ? d.Site : Ring07446(d.Site, p.Ang, p.R);
				float gz = GroundZ(at.X, at.Y, d.Site.Z + 1f);
				at.Z = float.IsNaN(gz) ? d.Site.Z : gz;
				int o = N.CreateObject(h, at, dynamic: false);
				if (o != 0)
				{
					N.SetMission(o);
					try
					{
						ENTITY.SET_ENTITY_HEADING(o, p.FaceIn ? FaceTo07446(at, d.Site) : (float)(Rng.NextDouble() * 360.0));
					}
					catch
					{
					}
					try
					{
						OBJECT.PLACE_OBJECT_ON_GROUND_PROPERLY(o, p1: false);
					}
					catch
					{
					}
					N.Freeze(o, on: true);
					j.Props.Add(o);
					d.Placed++;
				}
				STREAMING.SET_MODEL_AS_NO_LONGER_NEEDED(h);
			}
			catch (Exception ex)
			{
				Log.Dbg("[HIDEOUT07446] prop " + p.Names[p.Pick] + ": " + ex.Message);
			}
			d.Left.RemoveAt(i);
		}
		if (d.Left.Count == 0 || age > 10000)
		{
			string miss = string.Join(",", d.Left.Where((Dress07446 x) => x.Pick >= 0 && x.Pick < x.Names.Length).Select((Dress07446 x) => x.Names[x.Pick]));
			Log.Info("[HIDEOUT07446] camp dressed: " + d.Placed + " props laid out" + ((miss.Length > 0) ? (" (never loaded: " + miss + ")") : ""));
			_dress07446.Remove(j);
		}
	}

	private void HideoutClear07446(MJob j, bool delete)
	{
		foreach (int o in j.Props)
		{
			if (o == 0 || !N.Exists(o))
			{
				continue;
			}
			if (delete)
			{
				Delete(o);
			}
			else
			{
				Release(o);
			}
		}
		j.Props.Clear();
		_dress07446.Remove(j);
		_hideA07446.Remove(j);
	}

	// TESTBENCH-HOOK "hideoutscene": lays out the same camp (props only, no men) 20 m in front of you so you can
	// look at it; "hideoutscene clear" removes it. Uses the real dress code above.
	private MJob _tbHide07446;

	private string TbHideoutScene07446(string arg)
	{
		if ((arg ?? "").Trim().ToLowerInvariant() == "clear")
		{
			if (_tbHide07446 != null)
			{
				HideoutClear07446(_tbHide07446, delete: true);
				_tbHide07446 = null;
			}
			Log.Info("[TESTBENCH-HOOK] hideoutscene clear: test camp removed");
			return "PASS hideoutscene clear: test camp removed";
		}
		if (!Cfg.HideoutLivedIn)
		{
			return "INFO hideoutscene: Outfit.ini HideoutLivedIn=false - camps stay bare (0.7.445 behaviour)";
		}
		if (_tbHide07446 != null)
		{
			HideoutClear07446(_tbHide07446, delete: true);
		}
		Vector3 pp = PPos;
		float h = 0f;
		try
		{
			h = ENTITY.GET_ENTITY_HEADING(Player);
		}
		catch
		{
		}
		double a = (h + 90f) * Math.PI / 180.0;
		Vector3 site = new Vector3(pp.X + (float)(Math.Cos(a) * 20.0), pp.Y + (float)(Math.Sin(a) * 20.0), pp.Z);
		float gz = GroundZ(site.X, site.Y, pp.Z + 2f);
		site.Z = float.IsNaN(gz) ? pp.Z : gz;
		_tbHide07446 = new MJob();
		HideoutDressStart07446(_tbHide07446, site, 5);
		return "PASS hideoutscene: a lived-in camp (fire, tents, bedrolls, crates, lantern, whiskey) is being laid out 20 m in front of you; 'hideoutscene clear' removes it";
	}

	private void TbHideoutTick07446()
	{
		if (_tbHide07446 != null)
		{
			HideoutDressTick07446(_tbHide07446);
		}
	}
}

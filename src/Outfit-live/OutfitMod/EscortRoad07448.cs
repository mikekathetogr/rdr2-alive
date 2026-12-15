using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

internal static class EscortRoad07448
{
	public static bool Enabled = true;
}

// 0.7.448 (Mike 11 Dec "keep building"): an escort favour that rolls an ambush no longer pops men out of nowhere around you.
// The gang has built a ROADBLOCK across the road half way: barrels and a crate stack, the men behind it smoking, drinking,
// leaning about. It is laid out while you are still ~160 m off (you can see it coming, scout it, go round it). When you or the
// man you walk get within ~35 m they open up. Kill switch: Outfit.ini EscortRoadblock=false (old pop-in ambush).
public sealed partial class OutfitScript
{
	private sealed class Roadblock07448
	{
		public Vector3 At;
		public Vector3 From;
		public bool Spawning;
		public bool Spawned;
		public bool Sprung;
	}

	private readonly Dictionary<MJob, Roadblock07448> _rb07448 = new Dictionary<MJob, Roadblock07448>();

	private static readonly string[] RbScen07448 = new string[5] { "WORLD_HUMAN_SMOKE", "WORLD_HUMAN_GUARD_LAZY", "WORLD_HUMAN_DRINKING", "WORLD_HUMAN_GUARD_SCOUT", "WORLD_HUMAN_SMOKE" };

	private bool RoadblockOwnsAmbush07448(MJob j)
	{
		if (Cfg.EscortRoadblock && _rb07448.TryGetValue(j, out var rb))
		{
			return rb.Spawning || rb.Spawned;
		}
		return false;
	}

	private static void DressAt07448(DressJob07446 d, string[] names, Vector3 p)
	{
		float dx = p.X - d.Site.X;
		float dy = p.Y - d.Site.Y;
		float r = (float)Math.Sqrt(dx * dx + dy * dy);
		float ang = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
		d.Left.Add(new Dress07446 { Names = names, Ang = ang, R = r, FaceIn = false });
	}

	private void EscortRoadTick07448(Favour f, MJob j, int e)
	{
		if (!Cfg.EscortRoadblock || f.Comp != "ambush" || j.ReinfDone || e == 0)
		{
			return;
		}
		try
		{
			if (!_rb07448.TryGetValue(j, out var rb))
			{
				Vector3 o = new Vector3(f.AX, f.AY, f.AZ);
				float t = Math.Max(0.1f, Math.Min(0.9f, (Cfg.EscortAmbushFrom + Cfg.EscortAmbushTo) / 2f));
				Vector3 mid = new Vector3(o.X + (j.Site.X - o.X) * t, o.Y + (j.Site.Y - o.Y) * t, o.Z + (j.Site.Z - o.Z) * t);
				Vector3 at = StreetSnap(GroundAt(mid.X, mid.Y, mid.Z), "escort roadblock");
				rb = new Roadblock07448 { At = at, From = o };
				_rb07448[j] = rb;
				Log.Info("[ROADBLOCK07448] escort " + f.Id + ": the " + GangWord(f) + " roadblock will stand at " + V(at) + " (" + Dist2D(o, at).ToString("0") + " m along the way)");
			}
			Vector3 ep = N.Coords(e);
			float near = Math.Min(Dist2D(ep, rb.At), Dist2D(PPos, rb.At));
			if (!rb.Spawned && !rb.Spawning && near < Cfg.EscortRoadblockSpawnM)
			{
				RoadblockSpawn07448(f, j, rb);
			}
			if (rb.Spawned)
			{
				HideoutDressTick07446(j);
				if (!rb.Sprung && near < Cfg.EscortRoadblockSpringM)
				{
					RoadblockSpring07448(f, j, rb);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("[ROADBLOCK07448] tick: " + ex.Message);
		}
	}

	private void RoadblockSpawn07448(Favour f, MJob j, Roadblock07448 rb)
	{
		uint model = (f.Gang != null) ? PostModel(f.Gang) : RoughModel();
		if (model == 0)
		{
			model = RoughModel();
		}
		if (model == 0)
		{
			Log.Info("[ROADBLOCK07448] no model - the old ambush will happen instead");
			return;
		}
		rb.Spawning = true;
		WithModel(model, delegate(bool ok)
		{
			rb.Spawning = false;
			if (!ok || f.State != "open")
			{
				return;
			}
			// u = along the road back towards where you come from; v = across the road
			float ux = rb.From.X - rb.At.X;
			float uy = rb.From.Y - rb.At.Y;
			float ul = (float)Math.Sqrt(ux * ux + uy * uy);
			if (ul < 0.01f)
			{
				ux = 0f;
				uy = 1f;
				ul = 1f;
			}
			ux /= ul;
			uy /= ul;
			float vx = 0f - uy;
			float vy = ux;
			Vector3 P(float along, float across)
			{
				Vector3 p = new Vector3(rb.At.X + ux * along + vx * across, rb.At.Y + uy * along + vy * across, rb.At.Z);
				float gz = GroundZ(p.X, p.Y, rb.At.Z + 1f);
				p.Z = float.IsNaN(gz) ? rb.At.Z : gz;
				return p;
			}
			DressJob07446 d = new DressJob07446 { Site = rb.At, Start = Game.GameTime };
			DressAt07448(d, HoBarrel07446, P(0f, -2.2f));
			DressAt07448(d, HoBarrel07446, P(0f, -0.7f));
			DressAt07448(d, HoBarrel07446, P(0.2f, 0.8f));
			DressAt07448(d, HoCrate07446, P(0f, 2.4f));
			DressAt07448(d, HoWhiskey07446, P(-1.6f, 3.2f));
			foreach (Dress07446 p2 in d.Left)
			{
				DressNextModel07446(p2);
			}
			_dress07446[j] = d;
			int men = Math.Max(1, f.Guards);
			for (int i = 0; i < men; i++)
			{
				float across = (i % 2 == 0 ? -1f : 1f) * (0.8f + 1.4f * (i / 2));
				Vector3 at = P(-2.4f - 0.6f * (i % 2), across);
				int num = CreatePed(model, at, FaceTo07446(at, rb.From));
				if (num == 0)
				{
					continue;
				}
				j.Extra.Add(num);
				_favourTargets.Add(num);
				if (f.Gang != null)
				{
					ArmFromGang(num, f.Gang, "escort roadblock");
				}
				GuardSetup(num, f, rb.At, RbScen07448[i % RbScen07448.Length]);
			}
			try
			{
				STREAMING.SET_MODEL_AS_NO_LONGER_NEEDED(model);
			}
			catch
			{
			}
			rb.Spawned = j.Extra.Count > 0;
			Log.Info("[ROADBLOCK07448] escort " + f.Id + ": roadblock up - " + j.Extra.Count + " men behind barrels at " + V(rb.At));
		});
	}

	private void RoadblockSpring07448(Favour f, MJob j, Roadblock07448 rb)
	{
		rb.Sprung = true;
		j.ReinfDone = true;
		j.Alert = true;
		int n = 0;
		foreach (int num in j.Extra)
		{
			if (num == 0 || !N.Exists(num) || N.IsDead(num))
			{
				continue;
			}
			try
			{
				N.ClearTasks(num);
				PED.SET_PED_RELATIONSHIP_GROUP_HASH(num, _raidRelOrMake());
				ApplyHostileAccuracy(num, Cfg.MissionGuardAccuracy);
				int tgt = (Rng.Next(100) < Cfg.EscortAmbushTargetEscorteePct && j.Hostage != 0) ? j.Hostage : Player;
				if (tgt == Player)
				{
					CombatYou(num);
				}
				else
				{
					N.CombatPed(num, tgt);
				}
				n++;
			}
			catch
			{
			}
		}
		Say("A roadblock - " + GangWord(f) + " men waiting! Keep " + f.Target + " alive.");
		Log.Info("[ROADBLOCK07448] escort " + f.Id + ": roadblock sprung, " + n + " men open up");
	}

	private void RoadblockClear07448(MJob j)
	{
		_rb07448.Remove(j);
	}

	// TESTBENCH-HOOK "roadblockscene": the escort roadblock props (3 barrels, a crate stack, a bottle) 25 m ahead of you, across your line; "clear" removes it. No men.
	private MJob _tbRb07448;

	private string TbRoadblockScene07448(string arg)
	{
		if (_tbRb07448 != null)
		{
			HideoutClear07446(_tbRb07448, delete: true);
			_tbRb07448 = null;
		}
		if ((arg ?? "").Trim().ToLowerInvariant() == "clear")
		{
			Log.Info("[TESTBENCH-HOOK] roadblockscene clear: test roadblock removed");
			return "PASS roadblockscene clear: test roadblock removed";
		}
		if (!Cfg.EscortRoadblock)
		{
			return "INFO roadblockscene: Outfit.ini EscortRoadblock=false - escorts use the old pop-in ambush";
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
		float fx = (float)Math.Cos(a);
		float fy = (float)Math.Sin(a);
		Vector3 at = new Vector3(pp.X + fx * 25f, pp.Y + fy * 25f, pp.Z);
		float gz0 = GroundZ(at.X, at.Y, pp.Z + 2f);
		at.Z = float.IsNaN(gz0) ? pp.Z : gz0;
		float vx = 0f - fy;
		float vy = fx;
		Vector3 P(float along, float across)
		{
			Vector3 p = new Vector3(at.X - fx * along + vx * across, at.Y - fy * along + vy * across, at.Z);
			float gz = GroundZ(p.X, p.Y, at.Z + 1f);
			p.Z = float.IsNaN(gz) ? at.Z : gz;
			return p;
		}
		_tbRb07448 = new MJob();
		DressJob07446 d = new DressJob07446 { Site = at, Start = Game.GameTime };
		DressAt07448(d, HoBarrel07446, P(0f, -2.2f));
		DressAt07448(d, HoBarrel07446, P(0f, -0.7f));
		DressAt07448(d, HoBarrel07446, P(0.2f, 0.8f));
		DressAt07448(d, HoCrate07446, P(0f, 2.4f));
		DressAt07448(d, HoWhiskey07446, P(-1.6f, 3.2f));
		foreach (Dress07446 p2 in d.Left)
		{
			DressNextModel07446(p2);
		}
		_dress07446[_tbRb07448] = d;
		Log.Info("[ROADBLOCK07448] test roadblock being laid out at " + V(at));
		return "PASS roadblockscene: a barrel roadblock is being laid out 25 m ahead of you (no men); 'clear' removes it";
	}

	private void TbRoadblockTick07448()
	{
		if (_tbRb07448 != null)
		{
			HideoutDressTick07446(_tbRb07448);
		}
	}
}
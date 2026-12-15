using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

internal static class RatMeet07450
{
	public static bool Enabled = true;
}

// 0.7.450 (Mike 11 Dec "keep building"): "Find the rat" - the suspects are no longer all smoking the same way.
// Each one is doing his own thing (smoking, drinking, idling, crouched looking at something), and the REAL rat is
// meeting his contact: a second man stood with him, both smoking, facing each other. Watch from a distance and you can
// see who it is. Get within ~15 m and the contact walks off fast. Accusing / interrogating is unchanged.
// Kill switch: Outfit.ini RatMeet=false (all suspects smoke, no contact - 0.7.449).
public sealed partial class OutfitScript
{
	private static readonly string[] RatScen07450 = new string[4] { "WORLD_HUMAN_SMOKE", "WORLD_HUMAN_DRINKING", "WORLD_HUMAN_GUARD_LAZY", "WORLD_HUMAN_CROUCH_INSPECT" };

	private readonly Dictionary<MJob, int> _ratContact07450 = new Dictionary<MJob, int>();

	private readonly HashSet<MJob> _ratGone07450 = new HashSet<MJob>();

	// Scenario for suspect i (the rat himself smokes with his contact).
	private string RatSuspectScenario07450(Favour f, int i)
	{
		if (!Cfg.RatMeet)
		{
			return Cfg.RatScenario;
		}
		if (RatParts(f, out var _, out var rat, out var _, out var _) && i == rat)
		{
			return "WORLD_HUMAN_SMOKE";
		}
		return RatScen07450[(i + 1) % RatScen07450.Length];
	}

	// After the suspects exist: put a contact next to the real rat, the two facing each other.
	private void RatMeetStage07450(Favour f, MJob j, uint model)
	{
		if (!Cfg.RatMeet || model == 0)
		{
			return;
		}
		try
		{
			if (!RatParts(f, out var _, out var rat, out var _, out var _) || rat < 0 || rat >= j.Guards.Count)
			{
				return;
			}
			int rp = j.Guards[rat];
			if (rp == 0 || !N.Exists(rp))
			{
				return;
			}
			Vector3 rpos = N.Coords(rp);
			float ang = (float)(Rng.NextDouble() * 360.0);
			Vector3 at = Ring07446(rpos, ang, 1.3f);
			float gz = GroundZ(at.X, at.Y, rpos.Z + 1f);
			at.Z = float.IsNaN(gz) ? rpos.Z : gz;
			int c = CreatePed(model, at, FaceTo07446(at, rpos));
			if (c == 0)
			{
				return;
			}
			try
			{
				N.BlockEvents(c, on: true);
				ENTITY.SET_ENTITY_CAN_BE_DAMAGED(c, toggle: true);
				TASK.TASK_START_SCENARIO_IN_PLACE_HASH(c, N.Hash2("WORLD_HUMAN_SMOKE"), 0, playEnterAnim: true, 0u, -1f, p6: false);
				PED.SET_PED_KEEP_TASK(c, toggle: true);
				ENTITY.SET_ENTITY_HEADING(rp, FaceTo07446(rpos, at));
			}
			catch
			{
			}
			j.Extra.Add(c);
			_ratContact07450[j] = c;
			Log.Info("[RATMEET07450] favour " + f.Id + ": the rat (suspect " + (rat + 1) + ") is meeting a contact (ped " + c + ") - watch who's talking to whom");
		}
		catch (Exception ex)
		{
			Log.Dbg("[RATMEET07450] stage: " + ex.Message);
		}
	}

	private void RatMeetTick07450(Favour f, MJob j)
	{
		if (!_ratContact07450.TryGetValue(j, out var c) || _ratGone07450.Contains(j))
		{
			return;
		}
		try
		{
			if (c == 0 || !N.Exists(c) || N.IsDead(c))
			{
				_ratGone07450.Add(j);
				return;
			}
			if (Dist2D(N.Coords(c), PPos) < Cfg.RatContactLeaveM)
			{
				_ratGone07450.Add(j);
				N.ClearTasks(c);
				N.BlockEvents(c, on: false);
				TASK.TASK_WANDER_STANDARD(c, 10f, 10);
				PED.SET_PED_KEEP_TASK(c, toggle: true);
				Log.Info("[RATMEET07450] favour " + f.Id + ": the contact saw you and walked off");
			}
		}
		catch
		{
		}
	}

	private void RatMeetClear07450(MJob j)
	{
		_ratContact07450.Remove(j);
		_ratGone07450.Remove(j);
	}

	// TESTBENCH-HOOK "ratmeet": status of the rat-meet scene (no spawn).
	private string TbRatMeet07450()
	{
		int open = 0;
		foreach (Favour f in Store.Data.Favours)
		{
			if (f.State == "open" && f.Kind == "rat")
			{
				open++;
			}
		}
		string s = "ratmeet: [Favours] RatMeet " + (Cfg.RatMeet ? "on" : "OFF") + ", contact leaves at " + Cfg.RatContactLeaveM.ToString("0") + " m, open 'Find the rat' favours " + open + ", contacts out now " + (_ratContact07450.Count - _ratGone07450.Count);
		Log.Info("[RATMEET07450] " + s);
		return ((open > 0) ? "PASS " : "INFO ") + s + ((open == 0) ? " - take a 'Find the rat' favour and ride to the circle to see the meet" : "");
	}
}
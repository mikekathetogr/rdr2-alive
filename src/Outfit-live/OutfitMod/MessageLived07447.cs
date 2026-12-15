using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

internal static class MessageLived07447
{
	public static bool Enabled = true;
}

// 0.7.447 (Mike 11 Dec 21:20 / 21:29 "keep building"): "Send X a message" - you find the man IN HIS LIFE, not stood on a marker.
// Two situations, picked at random when the scene appears:
//   drinking - a barrel with a whiskey bottle on it, the man and his friends stood round it drinking / smoking;
//   dice     - a crate with a bottle, the man and his friends crouched round it (a game of dice / cards).
// Same scenarios and props our mods already use in game. Kill switch: Outfit.ini MessageLivedIn=false.
public sealed partial class OutfitScript
{
	private readonly Dictionary<MJob, int> _msgSit07447 = new Dictionary<MJob, int>();

	private static readonly string[] MsgBarrel07447 = new string[3] { "p_barrel_wood01x", "p_barrel02x", "p_barrel01x" };

	private static readonly string[] MsgCrate07447 = new string[3] { "p_crate03x", "p_crate14x", "p_crate01x" };

	private int MsgSituation07447(MJob j)
	{
		if (!_msgSit07447.TryGetValue(j, out var s))
		{
			s = Rng.Next(2);
			_msgSit07447[j] = s;
		}
		return s;
	}

	// idx 0 = the target, 1.. = his friends. False = keep the old placement.
	private bool MessageManSpot07447(MJob j, Vector3 site, int idx, out Vector3 at, out float head, out string scen)
	{
		at = site;
		head = 0f;
		scen = null;
		if (!Cfg.MessageLivedIn || idx > 4)
		{
			return false;
		}
		int s = MsgSituation07447(j);
		float a0 = HideoutAngle07446(j);
		float r = (s == 0) ? 1.25f : 1.05f;
		Vector3 p = Ring07446(site, a0 + idx * 95f, r);
		float gz = GroundZ(p.X, p.Y, site.Z + 1f);
		p.Z = float.IsNaN(gz) ? site.Z : gz;
		at = p;
		head = FaceTo07446(p, site);
		if (s == 0)
		{
			scen = (idx == 0) ? "WORLD_HUMAN_DRINKING" : ((idx % 2 == 1) ? "WORLD_HUMAN_SMOKE" : "WORLD_HUMAN_DRINKING");
		}
		else
		{
			scen = "WORLD_HUMAN_CROUCH_INSPECT";
		}
		return true;
	}

	private void MessageDressStart07447(MJob j, Vector3 site)
	{
		try
		{
			int s = MsgSituation07447(j);
			DressJob07446 d = new DressJob07446 { Site = site, Start = Game.GameTime };
			d.Left.Add(new Dress07446 { Names = (s == 0) ? MsgBarrel07447 : MsgCrate07447, R = 0f });
			d.Left.Add(new Dress07446 { Names = HoWhiskey07446, Ang = HideoutAngle07446(j) + 240f, R = 0.75f });
			foreach (Dress07446 p in d.Left)
			{
				DressNextModel07446(p);
			}
			_dress07446[j] = d;
			Log.Info("[MESSAGE07447] the man is " + ((s == 0) ? "drinking round a barrel" : "crouched over a dice game") + " with his friends at " + V(site));
		}
		catch (Exception ex)
		{
			Log.Error("[MESSAGE07447] dress start: " + ex.Message);
		}
	}

	private void MessageClear07447(MJob j)
	{
		_msgSit07447.Remove(j);
	}

	// TESTBENCH-HOOK "messagescene": lays out the message-favour props (barrel or crate + bottle) 12 m in front of you; "clear" removes it.
	private MJob _tbMsg07447;

	private string TbMessageScene07447(string arg)
	{
		if (_tbMsg07447 != null)
		{
			HideoutClear07446(_tbMsg07447, delete: true);
			MessageClear07447(_tbMsg07447);
			_tbMsg07447 = null;
		}
		if ((arg ?? "").Trim().ToLowerInvariant() == "clear")
		{
			Log.Info("[TESTBENCH-HOOK] messagescene clear: test scene removed");
			return "PASS messagescene clear: test scene removed";
		}
		if (!Cfg.MessageLivedIn)
		{
			return "INFO messagescene: Outfit.ini MessageLivedIn=false - message favours stay bare (0.7.446 behaviour)";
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
		Vector3 site = new Vector3(pp.X + (float)(Math.Cos(a) * 12.0), pp.Y + (float)(Math.Sin(a) * 12.0), pp.Z);
		float gz = GroundZ(site.X, site.Y, pp.Z + 2f);
		site.Z = float.IsNaN(gz) ? pp.Z : gz;
		_tbMsg07447 = new MJob();
		MessageDressStart07447(_tbMsg07447, site);
		return "PASS messagescene: a " + ((MsgSituation07447(_tbMsg07447) == 0) ? "drinking barrel" : "dice crate") + " with a bottle is being laid out 12 m in front of you; run it again for the other one, 'clear' removes it";
	}

	private void TbMessageTick07447()
	{
		if (_tbMsg07447 != null)
		{
			HideoutDressTick07446(_tbMsg07447);
		}
	}
}
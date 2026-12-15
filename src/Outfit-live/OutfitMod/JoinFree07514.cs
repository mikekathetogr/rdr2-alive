using System;
using RDR2.Native;

namespace OutfitMod;

// 0.7.514 (Mike 12 Dec 23:20 Q2 "when they join me while hostages or prisoners, release them from shackles and the jail"
// + 23:24 Q4 "he agreed to join me, is an ally yet when i interact he shows as enemy and also the truce menu pops up").
// Abe Slade joined while still an Outfit-held captive: he followed in irons (chain-gang walk), Hostage still had him
// "hands up", and the parley menu opened on him as "Alpheus Holcomb, Laramie Gang".
// Now: the moment a man becomes your follower he is taken off Outfit's captive list (irons off, out of the cell/pole,
// no saved captive record), Hostage lets go of him, and parley never opens on your own men.
// Log [JOINFREE]. Kill switch: Outfit.ini JoinFreesCaptive=false.
public sealed partial class OutfitScript
{
	private void FreeOnJoin07514(Member m, int ped)
	{
		if (!Cfg.JoinFreesCaptive07514 || ped == 0)
		{
			return;
		}
		HeldMan h = null;
		try
		{
			h = HeldOf(ped);
		}
		catch
		{
		}
		bool hostage = false;
		try
		{
			hostage = IsHostage(ped);
		}
		catch
		{
		}
		if (h == null && !hostage)
		{
			return;
		}
		string kind = h?.Kind ?? "hostage";
		if (h != null)
		{
			try
			{
				ClearLoco(h);
				StripShackles(h);
			}
			catch
			{
			}
			try
			{
				if (h.Dict != null && h.Dict != "__scenario")
				{
					N.StopAnim(ped, h.Dict, h.Clip);
				}
			}
			catch
			{
			}
			_held.Remove(h);
			if (h.Save != null)
			{
				try
				{
					CapGone07537(h.Save.Person, h.Ped, "released", "joined your outfit");
					CaptiveSave.Remove(h.Save);
				}
				catch
				{
				}
			}
			Store.Dirty();
		}
		try
		{
			N.DetachEntity(ped);
			N.ClearJailHold(ped, releaseMission: false);
			PED.SET_PED_CAN_RAGDOLL(ped, toggle: true);
		}
		catch
		{
		}
		try
		{
			HostageRelease(ped);
		}
		catch
		{
		}
		Log.Info("[JOINFREE] " + (m?.Name ?? ("ped " + ped)) + " joined while held (" + kind + ") - irons off, out of the cell, no longer a captive or a hostage");
	}

	// Parley gate: your own men (followers, saved members) never get the truce menu.
	private bool OwnManNoParley07514(int ped)
	{
		if (!Cfg.JoinFreesCaptive07514 || ped == 0)
		{
			return false;
		}
		try
		{
			return FollowerOf(ped) != null || MemberByPed(ped) != null;
		}
		catch
		{
			return false;
		}
	}
}


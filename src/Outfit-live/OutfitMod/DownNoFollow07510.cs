using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.510 (Mike 12 Dec 21:59-22:00: "this nigga goes down and then spawns near me" / "he just spaned near me again wtf ...
// if they go down they aint spoosed to spawn fucking next to me in one second"): Griffin went down at 21:58:52 (lung, gut,
// spine). The on-foot follow kept running on him every tick, and its catch-up (FollowCatchUpM, only when he's off screen)
// moved his downed body next to you - Wounds saw the coordinate snap at 21:59:41 (29.7 m/s over 0.8 m drop) and he lay
// 5 m from you at 22:00:08. Now a downed man (Wounds down / KO / unconscious / can't stand / dead) is never followed,
// re-tasked or moved: he stays where he fell until he's healed or gets up. Log [DOWNSTAY].
// Kill switch: Outfit.ini DownStaysPut=false.
public sealed partial class OutfitScript
{
	private readonly Dictionary<int, int> _downStaySaid07510 = new Dictionary<int, int>();

	private bool DownNoFollow07510(Follower f, float d)
	{
		if (!Cfg.DownStaysPut07510 || f == null || f.Ped == 0)
		{
			return false;
		}
		bool down = false;
		try
		{
			down = N.IsDead(f.Ped) || WoundsDown(f.Ped);
		}
		catch
		{
		}
		if (!down)
		{
			return false;
		}
		f.FootFollowing = false;
		f.Stuck = 0;
		int now = Environment.TickCount;
		if (!_downStaySaid07510.TryGetValue(f.Ped, out var said) || now - said >= 30000)
		{
			_downStaySaid07510[f.Ped] = now;
			Log.Info("[DOWNSTAY] " + (f.M?.Name ?? "your man") + " is down " + d.ToString("0") + " m from you - not followed or moved until he's back up (0.7.510)");
		}
		return true;
	}
}

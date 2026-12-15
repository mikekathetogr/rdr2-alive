using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.509 (Mike 12 Dec 21:42: "im fucking tired of the fucking laramies spawning every 5 fucking minutes", and again 21:57:
// "where do these fucking laramies keep coming from is this intented"): 21:28-22:25 the Laramies came 10 times - a camp raid,
// 2 revenge parties, road patrols at 21:52/22:00/22:09/22:16 and a hideout attack - because each system rolls on its own
// clock. Now raids, hideout attacks, revenge parties and road patrols from one gang share one timer: at most one group from
// that gang every SharedGangTimerMin (15) real minutes; anything that rolls inside the window is held (a revenge party
// searches the spot "on paper"). Gang patrols also keep 400 m away from your camp. Group sizes are unchanged.
// The stamp is also published as Gangs.v1.GroupAt.<gang> for other mods. Log [GANGTIMER].
// Kill switch: Outfit.ini SharedGangTimer=false.
public sealed partial class OutfitScript
{
	private readonly Dictionary<string, int> _gangGate07509 = new Dictionary<string, int>();

	private readonly Dictionary<string, int> _gangGateSaid07509 = new Dictionary<string, int>();

	private bool GangGate07509(string gang, string kind)
	{
		if (!Cfg.SharedGangTimer07509 || string.IsNullOrEmpty(gang) || gang == "vdl" || gang == "nobody")
		{
			return true;
		}
		int now = Environment.TickCount;
		int ms = Math.Max(60000, Cfg.SharedGangTimerMin07509 * 60000);
		if (_gangGate07509.TryGetValue(gang, out var at) && now - at < ms)
		{
			string key = gang + "|" + kind;
			if (!_gangGateSaid07509.TryGetValue(key, out var said) || now - said >= 60000)
			{
				_gangGateSaid07509[key] = now;
				Log.Info("[GANGTIMER] " + kind + " from the " + gang + " held: they sent a group at you " + ((now - at) / 60000) + " min ago (at most one every " + (ms / 60000) + " min)");
			}
			return false;
		}
		_gangGate07509[gang] = now;
		try
		{
			AppDomain.CurrentDomain.SetData("Gangs.v1.GroupAt." + gang, now);
		}
		catch
		{
		}
		Log.Info("[GANGTIMER] " + kind + " from the " + gang + " goes ahead - their next group no sooner than " + (ms / 60000) + " min from now");
		return true;
	}
}

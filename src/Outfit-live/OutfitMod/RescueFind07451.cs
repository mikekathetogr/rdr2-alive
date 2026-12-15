using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;

namespace OutfitMod;

// 0.7.451 (Mike 11 Dec 21:39, Grizzlies creek: "make the held location smaller ... i cant find them id if they are even here").
// 1) The held-man map circle is 40 m across-radius instead of 120 (Outfit.ini RescueAreaRadius).
// 2) The captors used to appear only while you were 70-140 m from the spot; walk in closer without passing that band
//    (respawn, fast travel, a fall) and nobody ever appeared. Now they can appear from 30 m (RescueMinSpawnM).
// 3) Inside the circle you get a line saying how far and which way the spot is, every 20 s (RescueFindHint=false = off).
public sealed partial class OutfitScript
{
	private readonly Dictionary<string, int> _resHintAt07451 = new Dictionary<string, int>();

	private static string Compass07451(float dx, float dy)
	{
		double a = Math.Atan2(dx, dy) * 180.0 / Math.PI;
		if (a < 0.0)
		{
			a += 360.0;
		}
		string[] w = new string[8] { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };
		return w[(int)Math.Round(a / 45.0) % 8];
	}

	private void RescueHint07451(Member m, float dr)
	{
		if (!Cfg.RescueFindHint || m == null || m.Id == null || dr > Cfg.RescueAreaRadius + 30f || dr < 8f)
		{
			return;
		}
		int now = Now;
		if (_resHintAt07451.TryGetValue(m.Id, out var at) && now - at < 20000)
		{
			return;
		}
		_resHintAt07451[m.Id] = now;
		string dir = Compass07451(m.RescueX - PPos.X, m.RescueY - PPos.Y);
		Say((m.Name ?? "Your man") + " is held about " + ((int)Math.Round(dr / 5f) * 5) + " m " + dir + " of you.");
		Log.Info("[RESCUEFIND07451] " + m.Name + ": " + dr.ToString("0") + " m " + dir + " of you, captors " + ((_resM == m) ? "out" : "not out yet") + " (appear from " + Cfg.RescueMinSpawnM.ToString("0") + " to " + Cfg.RescueSpawnRadius.ToString("0") + " m)");
	}
}

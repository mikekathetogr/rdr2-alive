using System.Collections.Generic;

namespace HostageMod;

internal static class AdrFade
{
	private sealed class Clk
	{
		public int LastMs;

		public float Blood;

		public bool Hit;

		public bool Seen;
	}

	private static readonly Dictionary<int, Clk> _c = new Dictionary<int, Clk>();

	public static void Apply(int ped, int now, GritIn g)
	{
		if (g != null)
		{
			bool shooting = false;
			try
			{
				shooting = N.IsShooting(ped);
			}
			catch
			{
			}
			if (!_c.TryGetValue(ped, out var c))
			{
				c = new Clk();
			}
			if (shooting || g.BloodLostPct > c.Blood + 0.5f || (g.Hit && !c.Hit) || (!c.Seen && (g.Adrenaline || g.InCombat)))
			{
				c.LastMs = now;
			}
			c.Blood = g.BloodLostPct;
			c.Hit = g.Hit;
			c.Seen = true;
			_c[ped] = c;
			if (_c.Count > 64)
			{
				_c.Clear();
			}
			g.AdrenalineFrac = GiveUpGrit.FadeFrac(now - c.LastMs, GritRules.AdrenalineFadeSec);
		}
	}
}

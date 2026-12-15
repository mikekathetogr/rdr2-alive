using System;
using System.Collections.Generic;
using System.Globalization;

namespace HostageMod;

public static class GInteractCore
{
	public struct Cand
	{
		public int Id;

		public float Dist;

		public float AngleDeg;

		public string Label;
	}

	public static bool NoLockOn = true;

	public static float Radius = 3f;

	public static float FrontDeg = 100f;

	public static float CloseM = 1f;

	public static float HintRange = 25f;

	public static bool ShowReason = true;

	public static int ReasonCooldownMs = 3000;

	public static float ClampRadius(float r)
	{
		if (!(r < 1f))
		{
			if (!(r > 6f))
			{
				return r;
			}
			return 6f;
		}
		return 1f;
	}

	public static float ClampFront(float d)
	{
		if (!(d < 30f))
		{
			if (!(d > 180f))
			{
				return d;
			}
			return 180f;
		}
		return 30f;
	}

	public static float AngleDeg(float headingDeg, float dx, float dy)
	{
		double len = Math.Sqrt((double)dx * (double)dx + (double)dy * (double)dy);
		if (len < 0.05)
		{
			return 0f;
		}
		double num = (double)headingDeg * Math.PI / 180.0;
		double fx = 0.0 - Math.Sin(num);
		double fy = Math.Cos(num);
		double c = (fx * (double)dx + fy * (double)dy) / len;
		if (c > 1.0)
		{
			c = 1.0;
		}
		if (c < -1.0)
		{
			c = -1.0;
		}
		return (float)(Math.Acos(c) * 180.0 / Math.PI);
	}

	public static bool InFront(float dist, float angleDeg, float frontDeg, float closeM)
	{
		if (!(dist <= closeM))
		{
			return angleDeg <= frontDeg;
		}
		return true;
	}

	public static int Pick(IList<Cand> c, float radius, float frontDeg, float closeM)
	{
		if (c == null)
		{
			return -1;
		}
		int best = -1;
		bool bestFront = false;
		float bestD = float.MaxValue;
		for (int i = 0; i < c.Count; i++)
		{
			float d = c[i].Dist;
			if (!(d < 0f) && !(d > radius))
			{
				bool fr = InFront(d, c[i].AngleDeg, frontDeg, closeM);
				if (best < 0 || (fr && !bestFront) || (fr == bestFront && d < bestD))
				{
					best = i;
					bestFront = fr;
					bestD = d;
				}
			}
		}
		return best;
	}

	public static int NearestOutside(IList<Cand> c, float radius, float hintRange)
	{
		if (c == null)
		{
			return -1;
		}
		int best = -1;
		float bestD = float.MaxValue;
		for (int i = 0; i < c.Count; i++)
		{
			float d = c[i].Dist;
			if (!(d < 0f) && !(d <= radius) && !(d > hintRange) && d < bestD)
			{
				best = i;
				bestD = d;
			}
		}
		return best;
	}

	public static string ReasonText(string label, float dist, float radius)
	{
		return (string.IsNullOrEmpty(label) ? "Hostage" : label) + " is " + dist.ToString("0.0", CultureInfo.InvariantCulture) + " m away - get within " + radius.ToString("0", CultureInfo.InvariantCulture) + " m for his orders.";
	}

	public static string Reason(bool on, bool showReason, IList<Cand> c, float radius, float hintRange)
	{
		if (!on || !showReason)
		{
			return null;
		}
		int i = NearestOutside(c, radius, hintRange);
		if (i >= 0)
		{
			return ReasonText(c[i].Label, c[i].Dist, radius);
		}
		return null;
	}

	public static bool CooldownOver(int now, int nextAt)
	{
		return now - nextAt >= 0;
	}
}

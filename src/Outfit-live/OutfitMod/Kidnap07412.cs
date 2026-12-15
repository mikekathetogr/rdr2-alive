using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class Kidnap07412
{
	public sealed class Spot
	{
		public float X;

		public float Y;

		public float Z;

		public string Name;
	}

	public sealed class Pick
	{
		public float X;

		public float Y;

		public float Z;

		public string Src;

		public int Rejected;

		public string LastWhy;

		public bool GuardRelaxed;
	}

	public delegate bool DryFn(float x, float y, ref float z);

	public static bool Enabled = true;

	public static bool FixOld = true;

	public static float MaxHoldM = 600f;

	public const float Margin = 50f;

	public static float EffCap(float cap)
	{
		return Math.Max(60f, cap - 50f);
	}

	public static float Dist2D(double ax, double ay, double bx, double by)
	{
		double num = ax - bx;
		double dy = ay - by;
		return (float)Math.Sqrt(num * num + dy * dy);
	}

	public static bool Within(double ax, double ay, double x, double y, float cap)
	{
		return Dist2D(ax, ay, x, y) <= cap;
	}

	public static bool Clamp(double ax, double ay, ref float x, ref float y, float cap)
	{
		float d = Dist2D(ax, ay, x, y);
		if (d <= cap && !float.IsNaN(d))
		{
			return false;
		}
		if (float.IsNaN(d) || float.IsInfinity(d))
		{
			x = (float)ax;
			y = (float)ay;
			return true;
		}
		float j = Math.Max(0f, cap - 1f) / d;
		x = (float)(ax + ((double)x - ax) * (double)j);
		y = (float)(ay + ((double)y - ay) * (double)j);
		for (int i = 0; i < 8; i++)
		{
			if (!(Dist2D(ax, ay, x, y) > cap))
			{
				break;
			}
			x = (float)(ax + ((double)x - ax) * 0.98);
			y = (float)(ay + ((double)y - ay) * 0.98);
		}
		if (Dist2D(ax, ay, x, y) > cap)
		{
			x = (float)ax;
			y = (float)ay;
		}
		return true;
	}

	public static Pick Choose(double ax, double ay, float az, IList<Spot> camps, Spot stronghold, Func<double> rnd, Func<float, float, string> guardWhy, DryFn dry, float cap)
	{
		Pick p = new Pick
		{
			Src = null
		};
		float eff = EffCap(cap);
		if (camps != null && camps.Count > 0)
		{
			List<Spot> near = new List<Spot>();
			foreach (Spot c in camps)
			{
				if (c != null && Dist2D(ax, ay, c.X, c.Y) <= eff)
				{
					near.Add(c);
				}
			}
			for (int t4 = 0; t4 < 16; t4++)
			{
				if (near.Count <= 0)
				{
					break;
				}
				Spot o = near[(int)(rnd() * (double)near.Count) % near.Count];
				double a4 = rnd() * Math.PI * 2.0;
				float d4 = 15f + (float)rnd() * 20f;
				float x4 = o.X + (float)Math.Cos(a4) * d4;
				float y4 = o.Y + (float)Math.Sin(a4) * d4;
				float z4 = o.Z;
				if (!Within(ax, ay, x4, y4, eff))
				{
					p.Rejected++;
					p.LastWhy = "outside the cap";
					continue;
				}
				string why3 = guardWhy?.Invoke(x4, y4);
				if (why3 != null)
				{
					p.Rejected++;
					p.LastWhy = why3;
					continue;
				}
				if (dry != null && !dry(x4, y4, ref z4))
				{
					p.Rejected++;
					p.LastWhy = "water / no ground";
					continue;
				}
				p.X = x4;
				p.Y = y4;
				p.Z = z4;
				p.Src = "camp of " + (o.Name ?? "the gang") + " (inside " + (int)cap + " m)";
				return p;
			}
		}
		if (stronghold != null && Dist2D(ax, ay, stronghold.X, stronghold.Y) <= eff + 500f)
		{
			for (int t3 = 0; t3 < 12; t3++)
			{
				double a3 = rnd() * Math.PI * 2.0;
				float d3 = 200f + (float)rnd() * 300f;
				float x3 = stronghold.X + (float)Math.Cos(a3) * d3;
				float y3 = stronghold.Y + (float)Math.Sin(a3) * d3;
				float z3 = stronghold.Z;
				if (!Within(ax, ay, x3, y3, eff))
				{
					p.Rejected++;
					p.LastWhy = "outside the cap";
					continue;
				}
				string why2 = guardWhy?.Invoke(x3, y3);
				if (why2 != null)
				{
					p.Rejected++;
					p.LastWhy = why2;
					continue;
				}
				if (dry != null && !dry(x3, y3, ref z3))
				{
					p.Rejected++;
					p.LastWhy = "water / no ground";
					continue;
				}
				p.X = x3;
				p.Y = y3;
				p.Z = z3;
				p.Src = "stronghold ring (inside " + (int)cap + " m)";
				return p;
			}
		}
		for (int t2 = 0; t2 < 24; t2++)
		{
			double a2 = rnd() * Math.PI * 2.0;
			float lo = Math.Min(250f, eff);
			float d2 = lo + (float)rnd() * (eff - lo);
			float x2 = (float)(ax + Math.Cos(a2) * (double)d2);
			float y2 = (float)(ay + Math.Sin(a2) * (double)d2);
			float z2 = az;
			string why = guardWhy?.Invoke(x2, y2);
			if (why != null)
			{
				p.Rejected++;
				p.LastWhy = why;
				continue;
			}
			if (dry != null && !dry(x2, y2, ref z2))
			{
				p.Rejected++;
				p.LastWhy = "water / no ground";
				continue;
			}
			p.X = x2;
			p.Y = y2;
			p.Z = z2;
			p.Src = "ground spot " + (int)d2 + " m from the kidnap spot";
			return p;
		}
		for (int t = 0; t < 24; t++)
		{
			double a = rnd() * Math.PI * 2.0;
			float d = Math.Min(60f, eff) + (float)rnd() * (eff - Math.Min(60f, eff));
			float x = (float)(ax + Math.Cos(a) * (double)d);
			float y = (float)(ay + Math.Sin(a) * (double)d);
			float z = az;
			if (dry != null && !dry(x, y, ref z))
			{
				p.Rejected++;
				p.LastWhy = "water / no ground";
				continue;
			}
			p.X = x;
			p.Y = y;
			p.Z = z;
			p.Src = "ground spot " + (int)d + " m from the kidnap spot (town / you guard relaxed)";
			p.GuardRelaxed = true;
			return p;
		}
		p.X = (float)ax;
		p.Y = (float)ay;
		p.Z = az;
		p.Src = "kidnap spot itself (no valid spot found)";
		p.GuardRelaxed = true;
		return p;
	}

	public static string LegacySrc(bool fixOld, bool hasSite, bool campSet, bool homeDistrict)
	{
		if (fixOld)
		{
			if (!campSet)
			{
				if (!homeDistrict)
				{
					if (!hasSite)
					{
						return "legacy: you";
					}
					return "legacy: current site";
				}
				return "legacy: home district";
			}
			return "legacy: your camp";
		}
		if (!hasSite)
		{
			if (!campSet)
			{
				if (!homeDistrict)
				{
					return "legacy: you";
				}
				return "legacy: home district";
			}
			return "legacy: your camp";
		}
		return "legacy: current site";
	}

	private static string F0(double v)
	{
		return v.ToString("0", CultureInfo.InvariantCulture);
	}

	public static string RecordLine(string name, string by, string src, double x, double y, bool legacy)
	{
		return "[KIDNAP] spot recorded: " + name + " held by " + by + " - kidnapped at " + F0(x) + "," + F0(y) + " (" + src + ")" + (legacy ? " UNPROVEN: the real kidnap spot of an old save was never saved" : "") + " - cap " + F0(MaxHoldM) + " m";
	}

	public static string PlaceLine(string name, string what, string src, double ax, double ay, double x, double y, float cap, bool clamped)
	{
		return "[KIDNAP] placement: " + name + " " + what + " at " + F0(x) + "," + F0(y) + " (" + src + ") dist " + F0(Dist2D(ax, ay, x, y)) + " m from the kidnap spot " + F0(ax) + "," + F0(ay) + " (cap " + F0(cap) + " m) " + (clamped ? "CLAMPED" : "OK");
	}

	public static string CfgLine()
	{
		return "[KIDNAP] cfg [Kidnap] Enabled=" + Enabled + " MaxHoldM=" + F0(MaxHoldM) + " FixOld=" + FixOld + (Enabled ? " (a kidnapped man is held / spawned within MaxHoldM of where he was kidnapped)" : " (= 0.7.409: old site choice, any distance)");
	}
}

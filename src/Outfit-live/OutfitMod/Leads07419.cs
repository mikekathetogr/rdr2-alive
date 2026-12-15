using System;
using System.Globalization;

namespace OutfitMod;

internal static class Leads07419
{
	public static bool Enabled = true;

	public static float MaxM = 1500f;

	public const float HardMaxM = 1500f;

	public const float MinCapM = 100f;

	public const float GossipOldM = 3000f;

	public const string FarWords = "somewhere far off, out of your country";

	public static float Cap(float m)
	{
		if (!(m > 1500f))
		{
			if (!(m < 100f))
			{
				if (!float.IsNaN(m))
				{
					return m;
				}
				return 1500f;
			}
			return 100f;
		}
		return 1500f;
	}

	public static float Dist(double ax, double ay, double bx, double by)
	{
		double num = ax - bx;
		double dy = ay - by;
		return (float)Math.Sqrt(num * num + dy * dy);
	}

	public static bool Valid(float x, float y)
	{
		if (!float.IsNaN(x) && !float.IsNaN(y))
		{
			if (!(Math.Abs(x) >= 1f))
			{
				return Math.Abs(y) >= 1f;
			}
			return true;
		}
		return false;
	}

	public static bool TooFar(float rx, float ry, float tx, float ty)
	{
		if (Enabled)
		{
			return Dist(rx, ry, tx, ty) > Cap(MaxM);
		}
		return false;
	}

	public static float GossipRange()
	{
		if (!Enabled)
		{
			return 3000f;
		}
		return Math.Min(3000f, Cap(MaxM));
	}

	public static bool ParseRecv(string row, out float rx, out float ry)
	{
		rx = (ry = 0f);
		bool gx = false;
		bool gy = false;
		if (string.IsNullOrEmpty(row))
		{
			return false;
		}
		string[] array = row.Split(';');
		foreach (string kv in array)
		{
			int e = kv.IndexOf('=');
			if (e > 0)
			{
				string i = kv.Substring(0, e).Trim().ToLowerInvariant();
				string v = kv.Substring(e + 1).Trim();
				if (i == "rx")
				{
					gx = float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out rx);
				}
				else if (i == "ry")
				{
					gy = float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out ry);
				}
			}
		}
		if (gx && gy)
		{
			return Valid(rx, ry);
		}
		return false;
	}

	public static string FarRow(string kind)
	{
		return "It points too far off to mark (" + (kind ?? "lead") + " from out of your country).";
	}

	public static string CfgLine()
	{
		return "[LEADS] cfg [Leads] MaxDistEnabled=" + Enabled + " MaxLeadDistM=" + ((int)Cap(MaxM)).ToString(CultureInfo.InvariantCulture) + (Enabled ? "" : " (= 0.7.418)");
	}
}

using System;
using System.Globalization;

namespace OutfitMod;

internal static class PoleShiftLog
{
	public sealed class Last
	{
		public int Slot;

		public bool Sitting;

		public float X;

		public float Y;

		public int At;

		public int Repeats;

		public bool Has;
	}

	public static bool Enabled = true;

	public const int RepeatMs = 30000;

	public const float SamePosM = 0.05f;

	public const int MaxPeds = 32;

	public static int Decide(Last l, int slot, bool sitting, float ax, float ay, int now)
	{
		if (l == null)
		{
			return 0;
		}
		if (!l.Has || l.Slot != slot || l.Sitting != sitting || !(Math.Abs(l.X - ax) <= 0.05f) || !(Math.Abs(l.Y - ay) <= 0.05f))
		{
			l.Has = true;
			l.Slot = slot;
			l.Sitting = sitting;
			l.X = ax;
			l.Y = ay;
			l.At = now;
			l.Repeats = 0;
			return 1;
		}
		l.Repeats++;
		if (now - l.At >= 30000 && l.Repeats > 0)
		{
			l.At = now;
			return 2;
		}
		return 0;
	}

	private static string F(float v)
	{
		return v.ToString("0.00", CultureInfo.InvariantCulture);
	}

	public static string Line(int ped, string name, int slot, bool sitting, float poleX, float poleY, float poleZ, float bx, float by, float ax, float ay, float az, float right, float heading, float curX, float curY, float curZ, bool hasCur)
	{
		return "[POLESHIFT] ped=" + ped + " name=" + (string.IsNullOrEmpty(name) ? "?" : name) + " slot=" + slot + " " + (sitting ? "sitting" : "standing") + " pole=(" + F(poleX) + "," + F(poleY) + "," + F(poleZ) + ") before=(" + F(bx) + "," + F(by) + ") after=(" + F(ax) + "," + F(ay) + "," + F(az) + ") shift=" + F(right) + "m moved=" + F((float)Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by))) + "m heading=" + F(heading) + " now=" + (hasCur ? ("(" + F(curX) + "," + F(curY) + "," + F(curZ) + ")") : "?");
	}

	public static string Again(int ped, int slot, int repeats)
	{
		return "[POLESHIFT] ped=" + ped + " slot=" + slot + " same spot again x" + repeats + " (placement recomputed, nothing new)";
	}
}

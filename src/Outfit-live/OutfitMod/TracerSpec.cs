using System;
using System.Globalization;

namespace OutfitMod;

internal static class TracerSpec
{
	public enum State
	{
		Bad,
		Vanilla,
		Patched
	}

	public const int StructSize = 32;

	public const int OffHeader = 0;

	public const int OffPtfx = 8;

	public const int OffRange = 12;

	public const int OffScaleA = 16;

	public const int OffScaleB = 20;

	public const int OffEnable = 24;

	public const int PairStride = 16;

	public const int PairPtr = 8;

	public const int MapBytes = 64;

	public static readonly uint[] Keys = new uint[4] { 31262933u, 202076326u, 2181858768u, 3579122273u };

	public static readonly uint[] Ptfx = new uint[4] { 3482555478u, 2238043942u, 2857465701u, 2857465701u };

	public static readonly float[] Scale = new float[4] { 0.5f, 0.5f, 1f, 1f };

	public const float Range = 100f;

	public static readonly byte[] Zero12 = new byte[12];

	public static readonly byte[] Zero1 = new byte[1];

	public static State Classify(byte[] s, int i, out string why)
	{
		why = "";
		if (s == null || s.Length < 32)
		{
			why = "short";
			return State.Bad;
		}
		uint h = BitConverter.ToUInt32(s, 8);
		if (h != Ptfx[i])
		{
			why = "ptfx 0x" + h.ToString("X8") + " != 0x" + Ptfx[i].ToString("X8");
			return State.Bad;
		}
		float r = BitConverter.ToSingle(s, 12);
		float a = BitConverter.ToSingle(s, 16);
		float b = BitConverter.ToSingle(s, 20);
		byte e = s[24];
		if (r == 100f && a == Scale[i] && b == Scale[i] && e == 1)
		{
			return State.Vanilla;
		}
		if (r == 0f && a == 0f && b == 0f && e == 0)
		{
			return State.Patched;
		}
		why = "values r=" + r.ToString(CultureInfo.InvariantCulture) + " a=" + a.ToString(CultureInfo.InvariantCulture) + " b=" + b.ToString(CultureInfo.InvariantCulture) + " en=" + e;
		return State.Bad;
	}
}

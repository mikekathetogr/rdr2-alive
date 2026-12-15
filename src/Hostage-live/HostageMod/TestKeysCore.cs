using System;

namespace HostageMod;

public static class TestKeysCore
{
	public static bool Enabled = true;

	public static string Model = "G_M_M_UNIDUSTER_01";

	public static float DistM = 8f;

	public const string DefaultKeyName = "Ctrl+Shift+OemPeriod";

	public const int VkF4 = 115;

	public const int VkF6 = 117;

	public const int VkK = 75;

	public const int VkL = 76;

	public const int VkOemPeriod = 190;

	public static bool LoadWait = true;

	public static int LoadTimeoutMs = 5000;

	public static int SettleFrames = 2;

	public static int CreateTries = 3;

	public static readonly string[] Fallbacks = new string[2] { "G_M_M_UNIDUSTER_02", "G_M_M_UNIDUSTER_03" };

	public static bool KeyAllowed(int keyCode)
	{
		if (keyCode != 0 && keyCode != 115 && keyCode != 117 && keyCode != 75)
		{
			return keyCode != 76;
		}
		return false;
	}

	public static bool CanSpawn(bool enabled, int keyCode)
	{
		if (enabled)
		{
			return KeyAllowed(keyCode);
		}
		return false;
	}

	public static void Offset(float x, float y, float headingDeg, float dist, out float ox, out float oy)
	{
		double rad = (double)headingDeg * Math.PI / 180.0;
		ox = x - (float)Math.Sin(rad) * dist;
		oy = y + (float)Math.Cos(rad) * dist;
	}

	public static int Step(bool loaded, int settled, int now, int deadline)
	{
		if (loaded && settled >= SettleFrames)
		{
			return 1;
		}
		if (now - deadline < 0)
		{
			return 0;
		}
		return 2;
	}

	public static string NextModel(string current)
	{
		int i = Array.IndexOf(Fallbacks, current);
		if (i < 0)
		{
			if (Fallbacks.Length == 0)
			{
				return null;
			}
			return Fallbacks[0];
		}
		if (i + 1 >= Fallbacks.Length)
		{
			return null;
		}
		return Fallbacks[i + 1];
	}

	public static int Sanitize(int keyCode, int fallback)
	{
		if (!KeyAllowed(keyCode))
		{
			return fallback;
		}
		return keyCode;
	}
}

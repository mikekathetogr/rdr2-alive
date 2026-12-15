using System.Collections.Generic;

namespace TestBench;

internal static class SpreadCore
{
	public static bool Enabled = true;

	public static float MinGapM = 2.2f;

	public static void Slot(int k, out float sideDeg, out float fwdM)
	{
		int num = k / 5;
		int num2 = k % 5;
		float[] array = new float[5] { 0f, 30f, -30f, 60f, -60f };
		sideDeg = array[num2] + ((num % 2 == 1) ? 15f : 0f);
		fwdM = (float)num * 2f;
	}

	public static int Pick(float px, float py, float heading, float dist, float baseSide, IList<float[]> taken, int maxSlots = 15)
	{
		if (taken == null || taken.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < maxSlots; i++)
		{
			Slot(i, out var sideDeg, out var fwdM);
			Core.Ahead(px, py, heading, dist + fwdM, baseSide + sideDeg, out var ox, out var oy);
			bool flag = true;
			foreach (float[] item in taken)
			{
				float num = item[0] - ox;
				float num2 = item[1] - oy;
				if (num * num + num2 * num2 < MinGapM * MinGapM)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return i;
			}
		}
		return maxSlots - 1;
	}
}

using System;
using System.Collections.Generic;

namespace WoundsMod;

internal sealed class HmMenuPick
{
	public delegate void PedPosHandler(int ped, out float x, out float y, out float z);

	public const float DefaultRangeM = 15f;

	public float Range = 15f;

	public float StandOverM = 2f;

	public int Keep;

	public int Player;

	public Func<int> AimedOrLocked;

	public Func<int, bool> Exists;

	public Func<int, bool> IsDead;

	public Func<int, bool> Qualifies;

	public Func<int, bool> AimedAt;

	public Func<int, float> Dist;

	public Func<IEnumerable<int>> Nearby;

	public float CamOX;

	public float CamOY;

	public float CamOZ;

	public float CamDX;

	public float CamDY;

	public float CamDZ;

	public bool CamOk;

	public PedPosHandler GetPos;

	public string LastWhy = "";

	public int Pick()
	{
		int num = 0;
		try
		{
			num = ((AimedOrLocked != null) ? AimedOrLocked() : 0);
		}
		catch
		{
			num = 0;
		}
		if (AimedOk(num))
		{
			LastWhy = (Dead(num) ? "aimed/locked dead" : "aimed/locked");
			return num;
		}
		int num2 = 0;
		float num3 = Range;
		foreach (int item in Enumerate())
		{
			if (!Candidate(item))
			{
				continue;
			}
			bool flag = false;
			try
			{
				flag = AimedAt != null && AimedAt(item);
			}
			catch
			{
			}
			if (flag)
			{
				float num4 = DistOf(item);
				if (num4 <= num3)
				{
					num2 = item;
					num3 = num4;
				}
			}
		}
		if (num2 != 0)
		{
			LastWhy = (Dead(num2) ? "aimed-at dead" : "aimed-at");
			return num2;
		}
		int num5 = StandOver();
		if (num5 != 0)
		{
			return num5;
		}
		if (CamOk && GetPos != null)
		{
			int num6 = 0;
			float num7 = float.MaxValue;
			foreach (int item2 in Enumerate())
			{
				if (Candidate(item2))
				{
					GetPos(item2, out var x, out var y, out var z);
					float along;
					float num8 = Score(RayMiss(CamOX, CamOY, CamOZ, CamDX, CamDY, CamDZ, x, y, z, Range, out along), along);
					if (num8 >= 0f && num8 < num7)
					{
						num6 = item2;
						num7 = num8;
					}
				}
			}
			if (num6 != 0)
			{
				LastWhy = (Dead(num6) ? "looking at dead" : "looking at");
				return num6;
			}
		}
		int num9 = 0;
		float num10 = Range;
		foreach (int item3 in Enumerate())
		{
			if (item3 != Player && ExistsOf(item3) && !Dead(item3) && QualifiesOf(item3))
			{
				float num11 = DistOf(item3);
				if (num11 <= num10)
				{
					num9 = item3;
					num10 = num11;
				}
			}
		}
		if (num9 != 0)
		{
			LastWhy = "nearest qualified";
			return num9;
		}
		LastWhy = "no valid target";
		return 0;
	}

	private int StandOver()
	{
		if (StandOverM <= 0f)
		{
			return 0;
		}
		List<int> list = new List<int>();
		foreach (int item in Enumerate())
		{
			if (Candidate(item) && DistOf(item) <= StandOverM && !list.Contains(item))
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return 0;
		}
		if (CamOk && GetPos != null)
		{
			int num = 0;
			float num2 = float.MaxValue;
			foreach (int item2 in list)
			{
				GetPos(item2, out var x, out var y, out var z);
				float along;
				float num3 = Score(RayMiss(CamOX, CamOY, CamOZ, CamDX, CamDY, CamDZ, x, y, z, Range, out along), along);
				if (num3 >= 0f && num3 < num2)
				{
					num = item2;
					num2 = num3;
				}
			}
			if (num != 0 && list.Count > 1)
			{
				LastWhy = (Dead(num) ? "standing over, looking at dead" : "standing over, looking at");
				return num;
			}
		}
		if (Keep != 0 && list.Contains(Keep))
		{
			LastWhy = (Dead(Keep) ? "standing over dead (kept)" : "standing over (kept)");
			return Keep;
		}
		int num4 = 0;
		int num5 = 0;
		float num6 = float.MaxValue;
		float num7 = float.MaxValue;
		foreach (int item3 in list)
		{
			float num8 = DistOf(item3);
			if (!Dead(item3) && num8 < num6)
			{
				num4 = item3;
				num6 = num8;
			}
			if (num8 < num7)
			{
				num5 = item3;
				num7 = num8;
			}
		}
		int num9 = ((num4 != 0) ? num4 : num5);
		LastWhy = (Dead(num9) ? "standing over dead" : "standing over");
		return num9;
	}

	public static bool DoesNothing(int ped)
	{
		return ped == 0;
	}

	public static bool OpensSelf(int ped)
	{
		return false;
	}

	public static void Forward(float pitchDeg, float yawDeg, out float dx, out float dy, out float dz)
	{
		double num = (double)pitchDeg * Math.PI / 180.0;
		double num2 = (double)yawDeg * Math.PI / 180.0;
		dx = (float)((0.0 - Math.Sin(num2)) * Math.Cos(num));
		dy = (float)(Math.Cos(num2) * Math.Cos(num));
		dz = (float)Math.Sin(num);
	}

	public static float RayMiss(float ox, float oy, float oz, float dx, float dy, float dz, float px, float py, float pz, float maxM, out float along)
	{
		float num = px - ox;
		float num2 = py - oy;
		float num3 = pz - oz;
		along = num * dx + num2 * dy + num3 * dz;
		if (along <= 0.5f || along > maxM)
		{
			return -1f;
		}
		float num4 = num - along * dx;
		float num5 = num2 - along * dy;
		float num6 = num3 - along * dz;
		return (float)Math.Sqrt(num4 * num4 + num5 * num5 + num6 * num6);
	}

	public static float Tolerance(float along)
	{
		return 1.8f + along * 0.03f;
	}

	public static float Score(float miss, float along)
	{
		if (!(miss < 0f) && !(miss > Tolerance(along)))
		{
			return miss / Tolerance(along) + along * 0.002f;
		}
		return -1f;
	}

	private IEnumerable<int> Enumerate()
	{
		if (Nearby == null)
		{
			yield break;
		}
		IEnumerable<int> enumerable;
		try
		{
			enumerable = Nearby();
		}
		catch
		{
			yield break;
		}
		if (enumerable == null)
		{
			yield break;
		}
		foreach (int item in enumerable)
		{
			yield return item;
		}
	}

	private bool AimedOk(int p)
	{
		if (p != 0 && p != Player && ExistsOf(p) && DistOf(p) <= Range)
		{
			if (!Dead(p))
			{
				return QualifiesOf(p);
			}
			return true;
		}
		return false;
	}

	private bool Candidate(int p)
	{
		if (p != 0 && p != Player && ExistsOf(p) && DistOf(p) <= Range)
		{
			if (!Dead(p))
			{
				return QualifiesOf(p);
			}
			return true;
		}
		return false;
	}

	private bool ExistsOf(int p)
	{
		try
		{
			return Exists != null && Exists(p);
		}
		catch
		{
			return false;
		}
	}

	private bool Dead(int p)
	{
		try
		{
			return IsDead != null && IsDead(p);
		}
		catch
		{
			return false;
		}
	}

	private bool QualifiesOf(int p)
	{
		try
		{
			return Qualifies != null && Qualifies(p);
		}
		catch
		{
			return false;
		}
	}

	private float DistOf(int p)
	{
		try
		{
			return (Dist != null) ? Dist(p) : (Range + 1f);
		}
		catch
		{
			return Range + 1f;
		}
	}
}

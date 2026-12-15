using System;
using System.Collections.Generic;

namespace WoundsMod;

public sealed class HandTrail
{
	private readonly int[] _t;

	private readonly float[] _x;

	private readonly float[] _y;

	private readonly float[] _z;

	private int _n;

	private int _head;

	public int Count => _n;

	public HandTrail(int size = 32)
	{
		_t = new int[size];
		_x = new float[size];
		_y = new float[size];
		_z = new float[size];
	}

	public void Add(int ms, float x, float y, float z)
	{
		_head = (_head + 1) % _t.Length;
		_t[_head] = ms;
		_x[_head] = x;
		_y[_head] = y;
		_z[_head] = z;
		if (_n < _t.Length)
		{
			_n++;
		}
	}

	public void Clear()
	{
		_n = 0;
	}

	public bool Rise(int nowMs, int windowMs, out float rise, out float pathLen)
	{
		rise = 0f;
		pathLen = 0f;
		if (_n < 2)
		{
			return false;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < _n; i++)
		{
			int num = ((_head - i) % _t.Length + _t.Length) % _t.Length;
			int num2 = nowMs - _t[num];
			if (num2 >= 0)
			{
				if (num2 > windowMs)
				{
					break;
				}
				list.Add(num);
			}
		}
		if (list.Count < 2)
		{
			return false;
		}
		list.Reverse();
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		float num6 = 0f;
		for (int j = 1; j < list.Count; j++)
		{
			if (_z[list[j]] < _z[list[num3]])
			{
				num3 = j;
			}
			float num7 = _z[list[j]] - _z[list[num3]];
			if (num7 > num6)
			{
				num6 = num7;
				num4 = num3;
				num5 = j;
			}
		}
		rise = num6;
		for (int k = num4 + 1; k <= num5; k++)
		{
			int num8 = list[k - 1];
			int num9 = list[k];
			float num10 = _x[num9] - _x[num8];
			float num11 = _y[num9] - _y[num8];
			float num12 = _z[num9] - _z[num8];
			pathLen += (float)Math.Sqrt(num10 * num10 + num11 * num11 + num12 * num12);
		}
		return true;
	}

	public bool Measure(int nowMs, int windowMs, float tx, float ty, float tz, out float forward, out float across)
	{
		forward = 0f;
		across = 0f;
		if (_n < 2)
		{
			return false;
		}
		int num = 0;
		int head = _head;
		List<int> list = new List<int>();
		for (int i = 0; i < _n; i++)
		{
			int num2 = ((head - i) % _t.Length + _t.Length) % _t.Length;
			int num3 = nowMs - _t[num2];
			if (num3 < 0 || num3 > windowMs)
			{
				if (num3 > windowMs)
				{
					break;
				}
			}
			else
			{
				list.Add(num2);
			}
		}
		if (list.Count < 2)
		{
			return false;
		}
		list.Reverse();
		for (int j = 1; j < list.Count; j++)
		{
			int num4 = list[j - 1];
			int num5 = list[j];
			float num6 = _x[num5] - _x[num4];
			float num7 = _y[num5] - _y[num4];
			float num8 = _z[num5] - _z[num4];
			float num9 = tx - _x[num4];
			float num10 = ty - _y[num4];
			float num11 = tz - _z[num4];
			float num12 = (float)Math.Sqrt(num9 * num9 + num10 * num10 + num11 * num11);
			if (!(num12 < 0.001f))
			{
				num9 /= num12;
				num10 /= num12;
				num11 /= num12;
				float num13 = num6 * num9 + num7 * num10 + num8 * num11;
				float num14 = num6 - num13 * num9;
				float num15 = num7 - num13 * num10;
				float num16 = num8 - num13 * num11;
				float num17 = (float)Math.Sqrt(num14 * num14 + num15 * num15 + num16 * num16);
				if (!(num13 < 0f))
				{
					forward += num13;
					across += num17;
					num++;
				}
			}
		}
		return num > 0;
	}
}

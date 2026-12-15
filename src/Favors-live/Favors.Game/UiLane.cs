using System;
using System.Collections;

namespace Favors.Game;

internal static class UiLane
{
	private const string Key = "KATHETO.UiLane.v1";

	public const int MaxToastSlots = 2;

	public const int StaleMs = 400;

	public const float ToastTop = 0.008f;

	public const float ToastStep = 0.036f;

	public const float ToastH = 0.033f;

	private static Hashtable _t;

	public static string Owner
	{
		get
		{
			try
			{
				return (T()["menu"] as string) ?? "";
			}
			catch
			{
				return "";
			}
		}
	}

	private static Hashtable T()
	{
		if (_t != null)
		{
			return _t;
		}
		lock (typeof(AppDomain))
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			Hashtable hashtable = currentDomain.GetData("KATHETO.UiLane.v1") as Hashtable;
			if (hashtable == null)
			{
				hashtable = Hashtable.Synchronized(new Hashtable());
				currentDomain.SetData("KATHETO.UiLane.v1", hashtable);
			}
			_t = hashtable;
			return hashtable;
		}
	}

	public static void Claim(string me)
	{
		try
		{
			Hashtable hashtable = T();
			lock (hashtable.SyncRoot)
			{
				hashtable["menu"] = me;
				hashtable["menuSeq"] = ((hashtable["menuSeq"] is int num) ? num : 0) + 1;
				hashtable["menuAt"] = Environment.TickCount;
			}
		}
		catch
		{
		}
	}

	public static void Release(string me)
	{
		try
		{
			Hashtable hashtable = T();
			lock (hashtable.SyncRoot)
			{
				if (string.Equals(hashtable["menu"] as string, me, StringComparison.Ordinal))
				{
					hashtable["menu"] = null;
				}
			}
		}
		catch
		{
		}
	}

	public static bool Mine(string me)
	{
		try
		{
			return !(T()["menu"] is string a) || string.Equals(a, me, StringComparison.Ordinal);
		}
		catch
		{
			return true;
		}
	}

	public static int ToastSlot(string me)
	{
		try
		{
			int tickCount = Environment.TickCount;
			Hashtable hashtable = T();
			lock (hashtable.SyncRoot)
			{
				ArrayList arrayList = hashtable["toasts"] as ArrayList;
				if (arrayList == null)
				{
					arrayList = (ArrayList)(hashtable["toasts"] = new ArrayList());
				}
				for (int num = arrayList.Count - 1; num >= 0; num--)
				{
					if (!(arrayList[num] is object[] array) || array.Length < 3 || !(array[1] is int num2) || tickCount - num2 > 400 || tickCount - num2 < -60000)
					{
						arrayList.RemoveAt(num);
					}
				}
				foreach (object[] item in arrayList)
				{
					if (string.Equals(item[0] as string, me, StringComparison.Ordinal))
					{
						item[1] = tickCount;
						return (int)item[2];
					}
				}
				for (int i = 0; i < 2; i++)
				{
					bool flag = false;
					foreach (object[] item2 in arrayList)
					{
						if ((int)item2[2] == i)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						arrayList.Add(new object[3] { me, tickCount, i });
						return i;
					}
				}
				return -1;
			}
		}
		catch
		{
			return 0;
		}
	}

	public static void ToastDone(string me)
	{
		try
		{
			Hashtable hashtable = T();
			lock (hashtable.SyncRoot)
			{
				if (!(hashtable["toasts"] is ArrayList arrayList))
				{
					return;
				}
				for (int num = arrayList.Count - 1; num >= 0; num--)
				{
					if (arrayList[num] is object[] array && string.Equals(array[0] as string, me, StringComparison.Ordinal))
					{
						arrayList.RemoveAt(num);
					}
				}
			}
		}
		catch
		{
		}
	}

	public static float ToastY(int slot)
	{
		return 0.008f + (float)Math.Max(0, slot) * 0.036f;
	}
}

using System;
using System.Collections;

namespace OutfitMod;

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
			AppDomain d = AppDomain.CurrentDomain;
			Hashtable h = d.GetData("KATHETO.UiLane.v1") as Hashtable;
			if (h == null)
			{
				h = Hashtable.Synchronized(new Hashtable());
				d.SetData("KATHETO.UiLane.v1", h);
			}
			_t = h;
			return h;
		}
	}

	public static void Claim(string me)
	{
		try
		{
			Hashtable h = T();
			lock (h.SyncRoot)
			{
				h["menu"] = me;
				h["menuSeq"] = ((h["menuSeq"] is int s) ? s : 0) + 1;
				h["menuAt"] = Environment.TickCount;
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
			Hashtable h = T();
			lock (h.SyncRoot)
			{
				if (string.Equals(h["menu"] as string, me, StringComparison.Ordinal))
				{
					h["menu"] = null;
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
			return !(T()["menu"] is string o) || string.Equals(o, me, StringComparison.Ordinal);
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
			int now = Environment.TickCount;
			Hashtable h = T();
			lock (h.SyncRoot)
			{
				ArrayList list = h["toasts"] as ArrayList;
				if (list == null)
				{
					list = (ArrayList)(h["toasts"] = new ArrayList());
				}
				for (int i = list.Count - 1; i >= 0; i--)
				{
					if (!(list[i] is object[] e2) || e2.Length < 3 || !(e2[1] is int seen) || now - seen > 400 || now - seen < -60000)
					{
						list.RemoveAt(i);
					}
				}
				foreach (object[] e in list)
				{
					if (string.Equals(e[0] as string, me, StringComparison.Ordinal))
					{
						e[1] = now;
						return (int)e[2];
					}
				}
				for (int slot = 0; slot < 2; slot++)
				{
					bool used = false;
					foreach (object[] item in list)
					{
						if ((int)item[2] == slot)
						{
							used = true;
							break;
						}
					}
					if (!used)
					{
						list.Add(new object[3] { me, now, slot });
						return slot;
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
			Hashtable h = T();
			lock (h.SyncRoot)
			{
				if (!(h["toasts"] is ArrayList list))
				{
					return;
				}
				for (int i = list.Count - 1; i >= 0; i--)
				{
					if (list[i] is object[] e && string.Equals(e[0] as string, me, StringComparison.Ordinal))
					{
						list.RemoveAt(i);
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

using System;
using System.Collections.Generic;

namespace HostageMod.Api;

public static class HostageApi
{
	public const int ApiVersion = 1;

	internal static readonly object Lock = new object();

	internal static readonly Queue<Action> Pending = new Queue<Action>();

	internal static Func<int[]> HandlesProvider;

	internal static Func<int, HostageState> StateProvider;

	internal static Func<int, HostageOrder> OrderProvider;

	public static bool IsRunning { get; internal set; }

	public static int MaxHostages { get; internal set; }

	public static event EventHandler<HostageEventArgs> Captured;

	public static event EventHandler<HostageEventArgs> Released;

	public static event EventHandler<HostageEventArgs> LetGo;

	public static event EventHandler<HostageEventArgs> Lapsed;

	public static event EventHandler<HostageEventArgs> Executed;

	public static event EventHandler<HostageEventArgs> Interrogated;

	public static event EventHandler<HostageEventArgs> Escaped;

	public static event EventHandler<HostageEventArgs> Recaptured;

	public static event EventHandler<HostageEventArgs> Died;

	public static event EventHandler<HostageEventArgs> StateChanged;

	public static int[] GetHostageHandles()
	{
		Func<int[]> handlesProvider = HandlesProvider;
		if (handlesProvider == null)
		{
			return new int[0];
		}
		return handlesProvider();
	}

	public static bool IsHostage(int ped)
	{
		return GetState(ped) != HostageState.None;
	}

	public static HostageState GetState(int ped)
	{
		return StateProvider?.Invoke(ped) ?? HostageState.None;
	}

	public static HostageOrder GetOrder(int ped)
	{
		return OrderProvider?.Invoke(ped) ?? HostageOrder.None;
	}

	public static void TryCapture(int ped, bool tieHands)
	{
		Enqueue(delegate
		{
			Runtime.Instance?.ApiCapture(ped, tieHands);
		});
	}

	public static void Release(int ped)
	{
		Enqueue(delegate
		{
			Runtime.Instance?.ApiRelease(ped);
		});
	}

	public static void Order(int ped, HostageOrder order)
	{
		Enqueue(delegate
		{
			Runtime.Instance?.ApiOrder(ped, order);
		});
	}

	public static void ReportInterrogated(int ped, string info)
	{
		Enqueue(delegate
		{
			Runtime.Instance?.ApiInterrogated(ped, info);
		});
	}

	public static void SetCapturesBlocked(bool blocked)
	{
		Enqueue(delegate
		{
			if (Runtime.Instance != null)
			{
				Runtime.Instance.ExternalBlock = blocked;
			}
		});
	}

	private static void Enqueue(Action a)
	{
		lock (Lock)
		{
			if (Pending.Count < 64)
			{
				Pending.Enqueue(a);
			}
		}
	}

	internal static void Raise(string kind, HostageEventArgs e)
	{
		EventHandler<HostageEventArgs> eventHandler = null;
		switch (kind)
		{
		case "captured":
			eventHandler = HostageApi.Captured;
			break;
		case "released":
			eventHandler = HostageApi.Released;
			break;
		case "letgo":
			eventHandler = HostageApi.LetGo;
			break;
		case "lapsed":
			eventHandler = HostageApi.Lapsed;
			break;
		case "executed":
			eventHandler = HostageApi.Executed;
			break;
		case "interrogated":
			eventHandler = HostageApi.Interrogated;
			break;
		case "escaped":
			eventHandler = HostageApi.Escaped;
			break;
		case "recaptured":
			eventHandler = HostageApi.Recaptured;
			break;
		case "died":
			eventHandler = HostageApi.Died;
			break;
		case "state":
			eventHandler = HostageApi.StateChanged;
			break;
		}
		if (eventHandler != null)
		{
			Delegate[] invocationList = eventHandler.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				EventHandler<HostageEventArgs> eventHandler2 = (EventHandler<HostageEventArgs>)invocationList[i];
				try
				{
					eventHandler2(null, e);
				}
				catch (Exception ex)
				{
					Log.Error("API subscriber threw on " + kind + ": " + ex);
				}
			}
		}
		Bus.Publish(kind, e);
	}
}

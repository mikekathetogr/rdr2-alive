using System;
using System.Collections.Generic;

namespace WoundsMod.Api;

public static class WoundsApi
{
	public const int ApiVersion = 1;

	private static int _promptPed;

	internal static Func<int, string> QueryProvider;

	internal static Func<int, string> RevivableProvider;

	internal static readonly object Lock = new object();

	internal static readonly Queue<Action> Pending = new Queue<Action>();

	public static bool IsRunning { get; internal set; }

	public static int PromptPed
	{
		get
		{
			return _promptPed;
		}
		internal set
		{
			if (_promptPed == value)
			{
				return;
			}
			_promptPed = value;
			try
			{
				AppDomain.CurrentDomain.SetData("WoundsMod.v1.PromptPed", value);
			}
			catch
			{
			}
		}
	}

	public static event EventHandler<WoundEventArgs> Wounded;

	public static event EventHandler<WoundEventArgs> Treated;

	public static event EventHandler<WoundEventArgs> Stabilized;

	public static event EventHandler<WoundEventArgs> Revived;

	public static event EventHandler<WoundEventArgs> Died;

	public static event EventHandler<WoundEventArgs> Saved;

	public static string Query(int ped)
	{
		Func<int, string> queryProvider = QueryProvider;
		if (queryProvider == null)
		{
			return "";
		}
		return queryProvider(ped);
	}

	public static void AddWound(int ped, string type, string part)
	{
		Enqueue(delegate
		{
			Runtime.Instance?.ApiAddWound(ped, type, part);
		});
	}

	public static void Stabilize(int ped)
	{
		Enqueue(delegate
		{
			Runtime.Instance?.ApiStabilize(ped);
		});
	}

	public static void Wake(int ped)
	{
		Enqueue(delegate
		{
			Runtime.Instance?.ApiWake(ped);
		});
	}

	public static void Heal(int ped)
	{
		Enqueue(delegate
		{
			Runtime.Instance?.ApiHeal(ped);
		});
	}

	public static bool Revive(int ped)
	{
		return Runtime.Instance?.ApiRevive(ped) ?? false;
	}

	public static bool OpenShop(bool allowWait)
	{
		return Runtime.Instance?.ApiOpenShop(allowWait) ?? false;
	}

	public static string RevivableStatus(int ped)
	{
		Func<int, string> revivableProvider = RevivableProvider;
		if (revivableProvider == null)
		{
			return "";
		}
		return revivableProvider(ped) ?? "";
	}

	public static bool ApplyTreatmentBy(int healer, int patient, string treatment, float skill01)
	{
		return Runtime.Instance?.ApplyTreatmentBy(healer, patient, treatment, skill01) ?? false;
	}

	public static float GetSeverity(int ped)
	{
		return Runtime.Instance?.GetSeverity(ped) ?? 0f;
	}

	public static string[] GetNeededTreatments(int ped)
	{
		WoundsScript instance = Runtime.Instance;
		if (instance != null)
		{
			return instance.GetNeededTreatments(ped);
		}
		return new string[0];
	}

	public static bool NeedsDoctor(int ped)
	{
		return Runtime.Instance?.NeedsDoctor(ped) ?? false;
	}

	public static string HealAt(int ped, string place)
	{
		WoundsScript instance = Runtime.Instance;
		if (instance != null)
		{
			return instance.HealAt(ped, place);
		}
		return "no wounds";
	}

	public static bool IsAtDoctor(int ped)
	{
		return Runtime.Instance?.IsAtDoctor(ped) ?? false;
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

	internal static void Raise(string kind, WoundEventArgs e)
	{
		EventHandler<WoundEventArgs> eventHandler = null;
		switch (kind)
		{
		case "wounded":
			eventHandler = WoundsApi.Wounded;
			break;
		case "treated":
			eventHandler = WoundsApi.Treated;
			break;
		case "stabilized":
			eventHandler = WoundsApi.Stabilized;
			break;
		case "revived":
			eventHandler = WoundsApi.Revived;
			break;
		case "died":
			eventHandler = WoundsApi.Died;
			break;
		case "saved":
			eventHandler = WoundsApi.Saved;
			break;
		}
		if (eventHandler != null)
		{
			Delegate[] invocationList = eventHandler.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				EventHandler<WoundEventArgs> eventHandler2 = (EventHandler<WoundEventArgs>)invocationList[i];
				try
				{
					eventHandler2(null, e);
				}
				catch (Exception ex)
				{
					Log.Error("API subscriber threw on " + kind + ": " + ex.Message);
				}
			}
		}
		Bus.Publish(kind, e);
	}
}

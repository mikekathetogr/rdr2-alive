using System;
using System.Collections.Generic;

namespace HostageMod.Api;

public static class Bus
{
	public const string SubscribeKey = "HostageMod.v1.Subscribe";

	public const string CommandKey = "HostageMod.v1.Command";

	public const string CuffCountKey = "HostageMod.v1.CuffCount";

	private static readonly List<Action<string, int, string>> _subs = new List<Action<string, int, string>>();

	internal static void Install()
	{
		lock (_subs)
		{
			_subs.Clear();
		}
		Action<Action<string, int, string>> data = delegate(Action<string, int, string> cb)
		{
			if (cb != null)
			{
				lock (_subs)
				{
					if (_subs.Count < 32)
					{
						_subs.Add(cb);
					}
				}
			}
		};
		Func<string, int, string, bool> data2 = Command;
		AppDomain.CurrentDomain.SetData("HostageMod.v1.Subscribe", data);
		AppDomain.CurrentDomain.SetData("HostageMod.v1.Command", data2);
		Func<int> data3 = () => HostageScript.CuffCountShared;
		AppDomain.CurrentDomain.SetData("HostageMod.v1.CuffCount", data3);
	}

	internal static void Uninstall()
	{
		lock (_subs)
		{
			_subs.Clear();
		}
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.Subscribe", null);
			AppDomain.CurrentDomain.SetData("HostageMod.v1.Command", null);
			AppDomain.CurrentDomain.SetData("HostageMod.v1.CuffCount", null);
		}
		catch
		{
		}
	}

	private static bool Command(string cmd, int ped, string arg)
	{
		switch ((cmd ?? "").ToLowerInvariant())
		{
		case "capture":
			HostageApi.TryCapture(ped, !string.Equals(arg, "handsup", StringComparison.OrdinalIgnoreCase));
			return true;
		case "release":
			HostageApi.Release(ped);
			return true;
		case "interrogated":
			HostageApi.ReportInterrogated(ped, arg);
			return true;
		case "block":
			HostageApi.SetCapturesBlocked(arg == "1" || string.Equals(arg, "true", StringComparison.OrdinalIgnoreCase));
			return true;
		case "order":
		{
			if (Enum.TryParse<HostageOrder>(arg, ignoreCase: true, out var result))
			{
				HostageApi.Order(ped, result);
				return true;
			}
			return false;
		}
		case "crewtie":
		{
			int crew2 = 0;
			if (!string.IsNullOrEmpty(arg))
			{
				int.TryParse(arg, out crew2);
			}
			if (!CrewHostagesCore.Enabled)
			{
				return false;
			}
			Enqueue(delegate
			{
				Runtime.Instance?.ApiCrewTie(ped, crew2);
			});
			return true;
		}
		case "crewhog":
		{
			int crew = 0;
			if (!string.IsNullOrEmpty(arg))
			{
				int.TryParse(arg, out crew);
			}
			if (!CrewHostagesCore.Enabled)
			{
				return false;
			}
			Enqueue(delegate
			{
				Runtime.Instance?.ApiCrewHog(ped, crew);
			});
			return true;
		}
		case "crewarrestbusy":
			try
			{
				return Runtime.Instance != null && Runtime.Instance.CrewArrestBusy(ped);
			}
			catch
			{
				return false;
			}
		case "metalcuffed":
			return HostageScript.IsMetalCuffedShared(ped);
		case "keepcuffs":
			Enqueue(delegate
			{
				Runtime.Instance?.ApiKeepCuffs(ped);
			});
			return true;
		case "givecuffs":
		{
			int i = 1;
			if (!string.IsNullOrEmpty(arg) && int.TryParse(arg, out var parsed))
			{
				i = parsed;
			}
			Enqueue(delegate
			{
				Runtime.Instance?.AddCuffs(i, "given back by another mod");
			});
			return true;
		}
		default:
			return false;
		}
	}

	private static void Enqueue(Action a)
	{
		lock (HostageApi.Lock)
		{
			if (HostageApi.Pending.Count < 64)
			{
				HostageApi.Pending.Enqueue(a);
			}
		}
	}

	internal static void Publish(string kind, HostageEventArgs e)
	{
		Action<string, int, string>[] array;
		lock (_subs)
		{
			array = _subs.ToArray();
		}
		Action<string, int, string>[] array2 = array;
		foreach (Action<string, int, string> action in array2)
		{
			try
			{
				action(kind, e.PedHandle, e.Detail ?? "");
			}
			catch (Exception ex)
			{
				Log.Error("Bus subscriber threw on " + kind + ": " + ex.Message);
			}
		}
	}
}

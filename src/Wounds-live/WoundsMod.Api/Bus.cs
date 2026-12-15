using System;
using System.Collections.Generic;

namespace WoundsMod.Api;

public static class Bus
{
	public const string SubscribeKey = "WoundsMod.v1.Subscribe";

	public const string QueryKey = "WoundsMod.v1.Query";

	public const string CommandKey = "WoundsMod.v1.Command";

	public const string RevivableKey = "WoundsMod.v1.Revivable";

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
		Func<int, string> data2 = WoundsApi.Query;
		Func<string, int, string, bool> data3 = Command;
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.Subscribe", data);
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.Query", data2);
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.Command", data3);
	}

	internal static void Uninstall()
	{
		lock (_subs)
		{
			_subs.Clear();
		}
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.Subscribe", null);
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.Query", null);
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.Command", null);
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.Revivable", null);
		}
		catch
		{
		}
	}

	private static bool Command(string cmd, int ped, string arg)
	{
		switch ((cmd ?? "").ToLowerInvariant())
		{
		case "wound":
		{
			string[] array = (arg ?? "").Split('@');
			WoundsApi.AddWound(ped, array[0], (array.Length > 1) ? array[1] : "Torso");
			return true;
		}
		case "stabilize":
			WoundsApi.Stabilize(ped);
			return true;
		case "heal":
			WoundsApi.Heal(ped);
			return true;
		case "wake":
			WoundsApi.Wake(ped);
			return true;
		case "revive":
			return WoundsApi.Revive(ped);
		case "openshop":
			return WoundsApi.OpenShop(allowWait: false);
		default:
			return false;
		}
	}

	internal static void Publish(string kind, WoundEventArgs e)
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

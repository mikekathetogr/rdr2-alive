using System;
using System.Globalization;
using System.IO;

namespace WoundsMod;

internal static class NeedsBridge
{
	private static float _hunger = -1f;

	private static float _thirst = -1f;

	private static int _at;

	private static string _src = "none";

	private static string _statePath;

	private static bool _logged;

	public static string Source => _src;

	public static float LastHunger => _hunger;

	public static float LastThirst => _thirst;

	public static bool TryGet(Config cfg, int now, out float hunger, out float thirst)
	{
		hunger = 0f;
		thirst = 0f;
		if (cfg == null || !cfg.NeedsBloodRegen)
		{
			return false;
		}
		if (_at != 0 && now - _at < cfg.NeedsCacheMs && now >= _at && _hunger >= 0f)
		{
			hunger = _hunger;
			thirst = _thirst;
			return true;
		}
		if (TryApi(out hunger, out thirst))
		{
			Store(now, hunger, thirst, "api");
			return true;
		}
		if (TryStateFile(out hunger, out thirst))
		{
			Store(now, hunger, thirst, "state-file");
			return true;
		}
		_at = now;
		_src = "none";
		if (!_logged)
		{
			_logged = true;
			Log.Info("needs: no API (NeedsMod.v1.GetHunger/GetThirst) and no Needs.state.ini - blood regen uses the default rate");
		}
		return false;
	}

	private static void Store(int now, float h, float t, string src)
	{
		_hunger = h;
		_thirst = t;
		_at = now;
		if (_src != src)
		{
			_src = src;
			Log.Info("needs: reading hunger/thirst via " + src + " (hunger " + h.ToString("0", CultureInfo.InvariantCulture) + " thirst " + t.ToString("0", CultureInfo.InvariantCulture) + ")");
		}
	}

	private static bool TryApi(out float hunger, out float thirst)
	{
		hunger = 0f;
		thirst = 0f;
		try
		{
			object data = AppDomain.CurrentDomain.GetData("NeedsMod.v1.GetHunger");
			object data2 = AppDomain.CurrentDomain.GetData("NeedsMod.v1.GetThirst");
			if (data is Func<float> func && data2 is Func<float> func2)
			{
				hunger = func();
				thirst = func2();
				return true;
			}
			if (AppDomain.CurrentDomain.GetData("NeedsMod.v1.GetState") is Func<string> func3)
			{
				return ParseKv(func3() ?? "", out hunger, out thirst);
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool TryStateFile(out float hunger, out float thirst)
	{
		hunger = 0f;
		thirst = 0f;
		try
		{
			if (_statePath == null)
			{
				_statePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory ?? "", "Needs.state.ini");
			}
			if (!File.Exists(_statePath))
			{
				return false;
			}
			return ParseKv(File.ReadAllText(_statePath), out hunger, out thirst);
		}
		catch
		{
			return false;
		}
	}

	private static bool ParseKv(string text, out float hunger, out float thirst)
	{
		hunger = -1f;
		thirst = -1f;
		string[] array = (text ?? "").Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			int num = text2.IndexOf('=');
			if (num > 0)
			{
				string text3 = text2.Substring(0, num).Trim();
				string s = text2.Substring(num + 1).Trim();
				float result2;
				if (text3.Equals("Hunger", StringComparison.OrdinalIgnoreCase) && float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					hunger = result;
				}
				else if (text3.Equals("Thirst", StringComparison.OrdinalIgnoreCase) && float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result2))
				{
					thirst = result2;
				}
			}
		}
		if (hunger >= 0f)
		{
			return thirst >= 0f;
		}
		return false;
	}

	public static float RegenMult(Config cfg, int now)
	{
		if (!TryGet(cfg, now, out var hunger, out var thirst))
		{
			return 1f;
		}
		if (hunger >= cfg.NeedsFedAt && thirst >= cfg.NeedsFedAt)
		{
			return cfg.NeedsFedRegenMult;
		}
		float num = 1f;
		if (thirst < cfg.NeedsDryBelow)
		{
			num *= cfg.NeedsDryRegenMult;
		}
		if (hunger < cfg.NeedsDryBelow)
		{
			num *= cfg.NeedsStarvedRegenMult;
		}
		return num;
	}
}

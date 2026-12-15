using System;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

public static class NemesisDownedKeys
{
	public const string Version = "nemesis-keys 1.1 (Outfit 0.7.51)";

	public static bool YieldDowned = true;

	public static bool AntagYield = true;

	public static bool YieldWounds = true;

	private static Func<bool> _wMenu;

	private static Func<int, bool> _wCare;

	private static int _nextW;

	private static bool _wLogged;

	private static int _antagAt = -1;

	private static int _antagFor;

	private static int _antagLogFor;

	private static bool _antagDown;

	private static bool _tLogged;

	private static Func<bool> _downed;

	private static Func<string> _cfg;

	private static int _nextLook;

	private static int _nextCfg;

	private static Func<int, string> _wq;

	private static int _nextWq;

	private static void ReadCfg()
	{
		int tickCount = Environment.TickCount;
		if (_nextCfg != 0 && tickCount - _nextCfg < 0)
		{
			return;
		}
		_nextCfg = tickCount + 10000;
		if (_nextCfg == 0)
		{
			_nextCfg = 1;
		}
		try
		{
			if (_cfg == null)
			{
				_cfg = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NemStandoffCfg") as Func<string>;
			}
			if (_cfg == null)
			{
				return;
			}
			string text = _cfg();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i].IndexOf('=');
				if (num > 0)
				{
					string text2 = array[i].Substring(0, num).Trim();
					string text3 = array[i].Substring(num + 1).Trim();
					bool flag = text3 == "1" || text3.Equals("true", StringComparison.OrdinalIgnoreCase);
					switch (text2)
					{
					case "TYieldDowned":
						YieldDowned = flag;
						break;
					case "AntagYieldDowned":
						AntagYield = flag;
						break;
					case "TYieldWounds":
						YieldWounds = flag;
						break;
					}
				}
			}
		}
		catch
		{
			_cfg = null;
		}
	}

	public static bool MikeDownOrTied()
	{
		ReadCfg();
		if (!YieldDowned)
		{
			return false;
		}
		try
		{
			int tickCount = Environment.TickCount;
			if (_downed == null && (_nextLook == 0 || tickCount - _nextLook >= 0))
			{
				_nextLook = tickCount + 5000;
				if (_nextLook == 0)
				{
					_nextLook = 1;
				}
				_downed = AppDomain.CurrentDomain.GetData("DownedMod.v1.IsDowned") as Func<bool>;
			}
			if (_downed != null && _downed())
			{
				return true;
			}
		}
		catch
		{
			_downed = null;
		}
		try
		{
			Ped character = Game.Player.Character;
			if (character != null && character.IsHogtied)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool TelegraphKeyGate(NemesisMod m)
	{
		bool flag = MikeDownOrTied();
		TLog(m, flag);
		if (flag)
		{
			return true;
		}
		bool flag2 = WoundsWantsT();
		if (flag2 != _wLogged && m != null)
		{
			_wLogged = flag2;
			try
			{
				m.GrudgeLog(flag2 ? "KEYS telegraph raw T ignored: Wounds care is needed or its menu is open (T = self-treat). Hold the clerk prompt to open the telegraph" : "KEYS telegraph raw T back (Wounds has nothing for T)");
			}
			catch
			{
			}
		}
		return flag2;
	}

	public static bool WoundsWantsT()
	{
		ReadCfg();
		if (!YieldWounds)
		{
			return false;
		}
		try
		{
			int tickCount = Environment.TickCount;
			if ((_wMenu == null || _wCare == null) && (_nextW == 0 || tickCount - _nextW >= 0))
			{
				_nextW = tickCount + 5000;
				if (_nextW == 0)
				{
					_nextW = 1;
				}
				_wMenu = AppDomain.CurrentDomain.GetData("WoundsMod.v1.MenuOpen") as Func<bool>;
				_wCare = AppDomain.CurrentDomain.GetData("WoundsMod.v1.NeedsCare") as Func<int, bool>;
			}
			if (_wMenu != null && _wMenu())
			{
				return true;
			}
			if (_wCare != null)
			{
				Ped character = Game.Player.Character;
				if (character != null && _wCare(character.Handle))
				{
					return true;
				}
			}
		}
		catch
		{
			_wMenu = null;
			_wCare = null;
		}
		return false;
	}

	private static void TLog(NemesisMod m, bool gated)
	{
		if (gated == _tLogged || m == null)
		{
			return;
		}
		_tLogged = gated;
		try
		{
			m.GrudgeLog(gated ? "KEYS telegraph (T) yields: you are down or tied - Downed owns T (BUG key audit 0744)" : "KEYS telegraph (T) back: you are up again");
		}
		catch
		{
		}
	}

	public static bool TelegraphHold(NemesisMod m)
	{
		if (m == null)
		{
			return false;
		}
		bool flag = MikeDownOrTied();
		TLog(m, flag);
		if (!flag)
		{
			return false;
		}
		try
		{
			m.HideTelegraphPrompt();
		}
		catch
		{
		}
		return true;
	}

	private static string QVal(string t, string key)
	{
		int num = ((!t.StartsWith(key + "=", StringComparison.Ordinal)) ? t.IndexOf(";" + key + "=", StringComparison.Ordinal) : 0);
		if (num < 0)
		{
			return null;
		}
		int num2 = ((num != 0 || !t.StartsWith(key + "=", StringComparison.Ordinal)) ? (num + 1) : 0) + key.Length + 1;
		int num3 = t.IndexOf(';', num2);
		if (num3 >= 0)
		{
			return t.Substring(num2, num3 - num2);
		}
		return t.Substring(num2);
	}

	public static bool DownNotTied(Ped p)
	{
		try
		{
			if (p == null || !p.Exists() || p.IsHogtied)
			{
				return false;
			}
			int handle = p.Handle;
			if (PED.IS_PED_RAGDOLL(handle))
			{
				return true;
			}
			if (TASK.IS_PED_IN_WRITHE(handle))
			{
				return true;
			}
			if (Function.Call<bool>(3059318355911511788uL, new InputArgument[1] { handle }))
			{
				return true;
			}
			int tickCount = Environment.TickCount;
			if (_wq == null && (_nextWq == 0 || tickCount - _nextWq >= 0))
			{
				_nextWq = tickCount + 5000;
				if (_nextWq == 0)
				{
					_nextWq = 1;
				}
				_wq = AppDomain.CurrentDomain.GetData("WoundsMod.v1.Query") as Func<int, string>;
			}
			if (_wq != null)
			{
				string text = _wq(handle) ?? "";
				if (text.Length > 0 && (QVal(text, "lfd") == "1" || QVal(text, "ko") == "1" || QVal(text, "cantstand") == "1" || QVal(text, "unconscious") == "1" || QVal(text, "down") == "1"))
				{
					return true;
				}
			}
		}
		catch
		{
			_wq = null;
		}
		return false;
	}

	public static void AntagEnter(NemesisMod m, Ped who)
	{
		ReadCfg();
		_antagAt = Game.GameTime;
		_antagFor = ((!(who == null)) ? who.Handle : 0);
		_antagDown = AntagYield && DownNotTied(who);
		if (_antagDown && _antagLogFor != _antagFor && m != null)
		{
			_antagLogFor = _antagFor;
			try
			{
				m.GrudgeLog("KEYS Antagonize hidden on ped " + _antagFor + ": down and not hogtied - F stays the vanilla hogtie / pick up (BUG-017)");
			}
			catch
			{
			}
		}
	}

	internal static bool AntagNow()
	{
		if (AntagYield && _antagDown)
		{
			return _antagAt == Game.GameTime;
		}
		return false;
	}

	public static bool AntagHideLock(NemesisMod m)
	{
		if (!AntagNow())
		{
			return false;
		}
		try
		{
			m.HideLockAntag();
		}
		catch
		{
		}
		return true;
	}

	public static void AntagAfterShow(int pAntag)
	{
		if (AntagNow() && pAntag != 0)
		{
			try
			{
				HUD._UI_PROMPT_DELETE(pAntag);
			}
			catch (Exception)
			{
			}
		}
	}

	public static bool AntagBlocked(NemesisMod m, Ped who)
	{
		ReadCfg();
		bool flag = AntagYield && DownNotTied(who);
		if (flag && m != null)
		{
			try
			{
				m.GrudgeLog("KEYS Antagonize blocked on ped " + ((!(who == null)) ? who.Handle : 0) + ": down and not hogtied (BUG-017)");
			}
			catch
			{
			}
		}
		return flag;
	}
}

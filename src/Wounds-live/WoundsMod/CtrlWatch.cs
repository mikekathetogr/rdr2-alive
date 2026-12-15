using System;
using System.Collections.Generic;

namespace WoundsMod;

internal static class CtrlWatch
{
	public const string Key = "KATHETO.CtrlDisabled.v1";

	public static Func<bool> TabBlockAllowed;

	private static Dictionary<uint, object[]> _d;

	private static string _mod;

	public static readonly uint Pickup = J("INPUT_PICKUP");

	public static readonly uint Wheel = J("INPUT_OPEN_WHEEL_MENU");

	private static readonly HashSet<uint> Watch = new HashSet<uint>
	{
		J("INPUT_PICKUP"),
		J("INPUT_OPEN_WHEEL_MENU"),
		J("INPUT_LOOT"),
		J("INPUT_LOOT2"),
		J("INPUT_LOOT3"),
		J("INPUT_LOOT_ALIVE_COMPONENT"),
		J("INPUT_CONTEXT_X"),
		J("INPUT_CONTEXT_Y"),
		J("INPUT_RELOAD"),
		J("INPUT_PICKUP_CARRIABLE"),
		J("INPUT_PICKUP_CARRIABLE2"),
		J("INPUT_INTERACT_LOCKON_ROB"),
		J("INPUT_NEXT_WEAPON"),
		J("INPUT_PREV_WEAPON"),
		J("INPUT_SELECT_NEXT_WEAPON"),
		J("INPUT_SELECT_PREV_WEAPON")
	};

	public static readonly string[] ProtectedNames = new string[46]
	{
		"INPUT_PICKUP", "INPUT_OPEN_WHEEL_MENU", "INPUT_TOGGLE_HOLSTER", "INPUT_TWIRL_PISTOL", "INPUT_QUICK_EQUIP_ITEM", "INPUT_OPEN_EMOTE_WHEEL", "INPUT_PICKUP_CARRIABLE", "INPUT_PICKUP_CARRIABLE2", "INPUT_PICKUP_CARRIABLE_FROM_PARENT", "INPUT_DROP",
		"INPUT_CARRIABLE_BREAK_FREE", "INPUT_LOOT", "INPUT_LOOT2", "INPUT_LOOT3", "INPUT_LOOT_ALIVE_COMPONENT", "INPUT_LOOT_VEHICLE", "INPUT_HOGTIE", "INPUT_MELEE_GRAPPLE", "INPUT_MELEE_GRAPPLE_ATTACK", "INPUT_MELEE_GRAPPLE_CHOKE",
		"INPUT_MELEE_ATTACK", "INPUT_WHISTLE", "INPUT_WHISTLE_HORSEBACK", "INPUT_RELOAD", "INPUT_JUMP", "INPUT_COVER", "INPUT_OPEN_JOURNAL", "INPUT_OPEN_SATCHEL_MENU", "INPUT_MAP", "INPUT_NEXT_WEAPON",
		"INPUT_PREV_WEAPON", "INPUT_SELECT_NEXT_WEAPON", "INPUT_SELECT_PREV_WEAPON", "INPUT_ATTACK", "INPUT_AIM", "INPUT_MOVE_UD", "INPUT_MOVE_LR", "INPUT_SPRINT", "INPUT_DUCK", "INPUT_ENTER",
		"INPUT_INTERACT_LOCKON", "INPUT_INTERACT_LOCKON_POS", "INPUT_INTERACT_LOCKON_NEG", "INPUT_HORSE_SPRINT", "INPUT_HORSE_JUMP", "INPUT_HORSE_EXIT"
	};

	public static readonly string[] Exempt = new string[5] { "downed-down", "downed-tied", "h-hold-whistle", "q-zone", "grab-hostage" };

	private static HashSet<uint> _prot;

	private static readonly HashSet<uint> _logged = new HashSet<uint>();

	private static readonly HashSet<long> _exLogged = new HashSet<long>();

	public static uint J(string s)
	{
		uint num = 0u;
		string text = s.ToLowerInvariant();
		foreach (char c in text)
		{
			num += c;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	public static bool IsProtected(uint a)
	{
		if (_prot == null)
		{
			HashSet<uint> hashSet = new HashSet<uint>();
			string[] protectedNames = ProtectedNames;
			foreach (string s in protectedNames)
			{
				hashSet.Add(J(s));
			}
			_prot = hashSet;
		}
		return _prot.Contains(a);
	}

	public static bool Refuse(uint a)
	{
		if (!IsProtected(a))
		{
			return false;
		}
		if (_logged.Add(a))
		{
			try
			{
				Log.Info("[VANILLA-BLOCK] " + Mod() + " tried to disable " + NameOf(a) + " (0x" + a.ToString("X8") + ") - refused, vanilla keeps it");
			}
			catch
			{
			}
		}
		return true;
	}

	public static bool MayExempt(uint a, string why)
	{
		int num = Array.IndexOf(Exempt, why);
		if (num < 0)
		{
			Refuse(a);
			return false;
		}
		if (_exLogged.Add(((long)num << 32) | a))
		{
			try
			{
				Log.Info("[VANILLA-EXEMPT] " + Mod() + " " + NameOf(a) + " off while '" + why + "' (Mike-approved)");
			}
			catch
			{
			}
		}
		return true;
	}

	public static string NameOf(uint a)
	{
		string[] protectedNames = ProtectedNames;
		foreach (string text in protectedNames)
		{
			if (J(text) == a)
			{
				return text;
			}
		}
		return "control";
	}

	private static string Mod()
	{
		if (_mod == null)
		{
			try
			{
				_mod = typeof(CtrlWatch).Assembly.GetName().Name;
			}
			catch
			{
				_mod = "?";
			}
		}
		return _mod;
	}

	public static void Note(uint a)
	{
		if (!Watch.Contains(a))
		{
			return;
		}
		try
		{
			Dictionary<uint, object[]> dictionary = D();
			if (dictionary == null)
			{
				return;
			}
			lock (dictionary)
			{
				string text = Mod();
				if (dictionary.TryGetValue(a, out var value) && value != null && value.Length == 2 && value[1] == text)
				{
					value[0] = Environment.TickCount;
					return;
				}
				dictionary[a] = new object[2]
				{
					Environment.TickCount,
					text
				};
			}
		}
		catch
		{
		}
	}

	public static Dictionary<uint, object[]> D()
	{
		if (_d != null)
		{
			return _d;
		}
		try
		{
			lock (typeof(AppDomain))
			{
				_d = AppDomain.CurrentDomain.GetData("KATHETO.CtrlDisabled.v1") as Dictionary<uint, object[]>;
				if (_d == null)
				{
					_d = new Dictionary<uint, object[]>();
					AppDomain.CurrentDomain.SetData("KATHETO.CtrlDisabled.v1", _d);
				}
			}
		}
		catch
		{
		}
		return _d;
	}
}

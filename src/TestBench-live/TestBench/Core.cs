using System;
using System.Collections.Generic;
using System.Linq;

namespace TestBench;

public static class Core
{
	public sealed class Combo
	{
		public int Key;

		public bool Ctrl;

		public bool Shift;

		public bool Alt;

		public string Text;
	}

	public const string DefaultKey = "Ctrl+Shift+Oemcomma";

	public static readonly int[] ForbiddenAnyMod = new int[31]
	{
		113, 114, 115, 117, 75, 76, 78, 81, 9, 69,
		71, 72, 85, 112, 116, 119, 120, 121, 122, 123,
		45, 27, 13, 8, 37, 38, 39, 40, 88, 46,
		35
	};

	public static readonly string[] KnownSteps = new string[72]
	{
		"cash", "guns", "heal", "tp", "clock", "weather", "clear", "stranger", "armed", "gunman",
		"brawler", "robber", "squad", "woundme", "woundcrew", "captive", "h30", "outfit", "heat", "status",
		"ob", "nem", "fav", "gift", "sl", "intel", "fun", "after", "sim", "healcap",
		"leadbase", "crewcarry", "crewcpr", "swapguys", "norows", "holdcap", "crewdrop", "grittune", "patchcheck", "woundtest",
		"events", "personality", "flee", "stayput", "pfcheck", "deadname", "tieall", "killcmp", "killmode", "ridersquad",
		"setup", "combat", "animp", "rangetest", "letgo", "kopunch", "ohook", "hrows", "gb", "sd",
		"gw2", "chron", "dlife", "smallentry", "despawn", "persistclean", "lfdrevive", "honorcounts", "dlethal", "xhook",
		"persistdup", "owners"
	};

	public static Combo Parse(string s, Func<string, int> keyParser)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return null;
		}
		Combo combo = new Combo();
		string[] array = s.Split('+');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0)
			{
				continue;
			}
			switch (text.ToLowerInvariant())
			{
			case "ctrl":
			case "control":
				combo.Ctrl = true;
				continue;
			case "shift":
				combo.Shift = true;
				continue;
			case "alt":
				combo.Alt = true;
				continue;
			}
			int num = keyParser(text);
			if (num <= 0)
			{
				return null;
			}
			combo.Key = num;
		}
		if (combo.Key == 0)
		{
			return null;
		}
		combo.Text = (combo.Ctrl ? "Ctrl+" : "") + (combo.Shift ? "Shift+" : "") + (combo.Alt ? "Alt+" : "") + KeyName(combo.Key);
		return combo;
	}

	public static string KeyName(int vk)
	{
		switch (vk)
		{
		default:
			if (vk < 65 || vk > 90)
			{
				return "0x" + vk.ToString("X2");
			}
			return ((char)vk).ToString();
		case 112:
		case 113:
		case 114:
		case 115:
		case 116:
		case 117:
		case 118:
		case 119:
		case 120:
		case 121:
		case 122:
		case 123:
		case 124:
		case 125:
		case 126:
		case 127:
		case 128:
		case 129:
		case 130:
		case 131:
		case 132:
		case 133:
		case 134:
		case 135:
			return "F" + (vk - 111);
		case 191:
			return "Slash";
		case 190:
			return "Period";
		case 188:
			return "Comma";
		}
	}

	public static bool Allowed(Combo c)
	{
		if (c == null || c.Key == 0)
		{
			return false;
		}
		if (ForbiddenAnyMod.Contains(c.Key))
		{
			return false;
		}
		if (!c.Ctrl && !c.Shift && !c.Alt)
		{
			return false;
		}
		if (c.Key == 190 && c.Ctrl && c.Shift && !c.Alt)
		{
			return false;
		}
		return true;
	}

	public static bool Matches(Combo c, int key, bool ctrl, bool shift, bool alt)
	{
		if (c != null && key == c.Key && ctrl == c.Ctrl && shift == c.Shift)
		{
			return alt == c.Alt;
		}
		return false;
	}

	public static List<string> Wrap(string text, int width, int maxLines)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		string[] array = text.Replace("\r", "").Replace("\n", " ").Split(' ');
		string text2 = "";
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text3 = array2[i];
			if (text3.Length == 0)
			{
				continue;
			}
			while (text3.Length > width)
			{
				if (text2.Length > 0)
				{
					list.Add(text2);
					text2 = "";
				}
				list.Add(text3.Substring(0, width));
				text3 = text3.Substring(width);
			}
			if (text2.Length == 0)
			{
				text2 = text3;
				continue;
			}
			if (text2.Length + 1 + text3.Length <= width)
			{
				text2 = text2 + " " + text3;
				continue;
			}
			list.Add(text2);
			text2 = text3;
		}
		if (text2.Length > 0)
		{
			list.Add(text2);
		}
		if (list.Count > maxLines)
		{
			list = list.Take(maxLines).ToList();
			string text4 = list[maxLines - 1];
			list[maxLines - 1] = ((text4.Length > width - 3) ? text4.Substring(0, width - 3) : text4) + "...";
		}
		return list;
	}

	public static int ScrollTop(int cursor, int top, int visible, int count)
	{
		if (count <= visible)
		{
			return 0;
		}
		if (cursor < top)
		{
			top = cursor;
		}
		if (cursor >= top + visible)
		{
			top = cursor - visible + 1;
		}
		return Math.Max(0, Math.Min(top, count - visible));
	}

	public static bool Armed(string armedId, int armedAt, string id, int now)
	{
		if (armedId != null && armedId == id && now - armedAt >= 0)
		{
			return now - armedAt < 4000;
		}
		return false;
	}

	public static void Ahead(float x, float y, float headingDeg, float dist, float sideDeg, out float ox, out float oy)
	{
		double num = (double)(headingDeg + sideDeg) * Math.PI / 180.0;
		ox = x - (float)Math.Sin(num) * dist;
		oy = y + (float)Math.Cos(num) * dist;
	}

	public static string StepVerb(string step)
	{
		int num = step.IndexOf(':');
		if (num >= 0)
		{
			return step.Substring(0, num);
		}
		return step;
	}

	public static (int sec, string rest)? After(string step)
	{
		if (StepVerb(step) != "after")
		{
			return null;
		}
		string[] array = step.Split(new char[1] { ':' }, 3);
		if (array.Length < 3 || !int.TryParse(array[1], out var result) || result < 0 || result > 600 || array[2].Length == 0)
		{
			return null;
		}
		return (result, array[2]);
	}

	public static int Dollars(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return 0;
		}
		int num = s.IndexOf("at least $", StringComparison.Ordinal);
		if (num < 0)
		{
			return 0;
		}
		num += 10;
		int i;
		for (i = num; i < s.Length && char.IsDigit(s[i]); i++)
		{
		}
		if (i <= num || !int.TryParse(s.Substring(num, i - num), out var result))
		{
			return 0;
		}
		return result;
	}

	public static string StepArg(string step, int n)
	{
		string[] array = step.Split(':');
		if (array.Length <= n)
		{
			return null;
		}
		return array[n];
	}

	public static bool ReleaseOk(bool exists, bool dead, string woundsState, bool hogtied, bool carried, bool heldByHostage, bool ragdoll)
	{
		if (exists && !dead && (string.IsNullOrEmpty(woundsState) || woundsState == "awake") && !hogtied && !carried && !heldByHostage)
		{
			return !ragdoll;
		}
		return false;
	}
}

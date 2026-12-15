using System;

namespace OutfitMod;

internal static class MenuKeys
{
	public static bool NoDigits;

	public static MenuCmd Route(MenuOwner owner, string key, bool inSub, bool shift = false)
	{
		key = MenuKeyName.Norm(key);
		switch (owner)
		{
		case MenuOwner.Camp:
			if (key != null)
			{
				switch (key.Length)
				{
				case 2:
				{
					char c = key[1];
					if (c != '2')
					{
						if (c != '3')
						{
							if (c != 'p' || !(key == "Up"))
							{
								break;
							}
							goto IL_01a7;
						}
						if (!(key == "F3"))
						{
							break;
						}
					}
					else if (!(key == "F2"))
					{
						break;
					}
					return MenuCmd.CloseAndPass;
				}
				case 1:
					switch (key[0])
					{
					case 'W':
						break;
					case 'S':
						goto IL_01a9;
					case 'E':
						goto IL_01ab;
					case 'A':
					case 'D':
					case 'Q':
						return MenuCmd.Swallow;
					default:
						goto end_IL_0031;
					}
					goto IL_01a7;
				case 4:
				{
					char c = key[0];
					if (c != 'B')
					{
						if (c != 'D')
						{
							if (c != 'L' || !(key == "Left"))
							{
								break;
							}
							if (!inSub)
							{
								return MenuCmd.TabPrev;
							}
							return MenuCmd.Back;
						}
						if (!(key == "Down"))
						{
							break;
						}
						goto IL_01a9;
					}
					if (!(key == "Back"))
					{
						break;
					}
					goto IL_01ad;
				}
				case 5:
				{
					char c = key[0];
					if (c != 'E')
					{
						if (c == 'R')
						{
							if (!(key == "Right"))
							{
								break;
							}
							if (!inSub)
							{
								return MenuCmd.TabNext;
							}
							return MenuCmd.Pick;
						}
						if (c != 'S' || !(key == "Space"))
						{
							break;
						}
					}
					else if (!(key == "Enter"))
					{
						break;
					}
					goto IL_01ab;
				}
				case 6:
					{
						if (!(key == "Escape"))
						{
							break;
						}
						goto IL_01ad;
					}
					IL_01ab:
					return MenuCmd.Pick;
					IL_01ad:
					return MenuCmd.Back;
					IL_01a9:
					return MenuCmd.Down;
					IL_01a7:
					return MenuCmd.Up;
					end_IL_0031:
					break;
				}
			}
			if (DigitOf(key) > 0)
			{
				return MenuCmd.Digit;
			}
			return MenuCmd.NotMine;
		case MenuOwner.Outfit:
			if (shift)
			{
				return MenuCmd.NotMine;
			}
			if (key == "Left")
			{
				return MenuCmd.PanelTabPrev;
			}
			if (key == "Right")
			{
				return MenuCmd.PanelTabNext;
			}
			return MenuCmd.NotMine;
		case MenuOwner.Captive:
			if (key == "Q")
			{
				return MenuCmd.Swallow;
			}
			return MenuCmd.NotMine;
		default:
			return MenuCmd.NotMine;
		}
	}

	public static int DigitOf(string key)
	{
		if (NoDigits)
		{
			return -1;
		}
		if (key != null && key.Length == 2 && key[0] == 'D' && key[1] >= '1' && key[1] <= '9')
		{
			return key[1] - 48;
		}
		if (key != null && key.Length == 7 && key.StartsWith("NumPad") && key[6] >= '1' && key[6] <= '9')
		{
			return key[6] - 48;
		}
		return -1;
	}

	public static string EffectiveTabKey(string iniKey, bool campMenuOn)
	{
		if (!campMenuOn || !string.Equals(iniKey, "Q", StringComparison.OrdinalIgnoreCase))
		{
			return iniKey;
		}
		return "None";
	}
}

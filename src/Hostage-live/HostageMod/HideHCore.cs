using System;

namespace HostageMod;

public static class HideHCore
{
	public static bool Enabled = true;

	public static readonly string[] HControls = new string[9] { "INPUT_INTERACT_OPTION2", "INPUT_WHISTLE", "INPUT_WHISTLE_HORSEBACK", "INPUT_SADDLE_TRANSFER", "INPUT_MINIGAME_BLACKJACK_HIT", "INPUT_MULTIPLAYER_PREDATOR_ABILITY", "INPUT_MINIGAME_POKER_SHOW_POSSIBLE_HANDS", "INPUT_MULTIPLAYER_SPECTATE_HIDE_HUD", "INPUT_PHOTO_MODE_TOGGLE_HUD" };

	public static bool IsHKeyName(string key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			return false;
		}
		key = key.Trim();
		if (key.Equals("H", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (key.StartsWith("Hold H:", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (key.StartsWith("H:", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (key.IndexOf("Hold H:", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	public static bool IsHControl(string controlName)
	{
		if (string.IsNullOrWhiteSpace(controlName))
		{
			return false;
		}
		for (int i = 0; i < HControls.Length; i++)
		{
			if (string.Equals(HControls[i], controlName.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HideText(bool enabled, string keyOrCaption)
	{
		if (enabled)
		{
			return IsHKeyName(keyOrCaption);
		}
		return false;
	}

	public static bool HideNative(bool enabled, string keyName)
	{
		if (enabled && !string.IsNullOrEmpty(keyName))
		{
			return keyName.Trim().Equals("H", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool ShowNative(bool enabled, bool refereeVisible, string keyName)
	{
		if (refereeVisible)
		{
			return !HideNative(enabled, keyName);
		}
		return false;
	}
}

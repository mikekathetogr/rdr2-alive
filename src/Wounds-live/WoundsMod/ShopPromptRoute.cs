using System;

namespace WoundsMod;

internal sealed class ShopPromptRoute
{
	public Action<int, string, uint, bool> Show;

	public Action<int, string> Text;

	public Action<int> Hide;

	private int _handle;

	private bool _on;

	private string _text;

	public bool IsOn => _on;

	public static int Anchor(int interactionPed, int nearestPed)
	{
		if (interactionPed <= 0)
		{
			if (nearestPed <= 0)
			{
				return 0;
			}
			return nearestPed;
		}
		return interactionPed;
	}

	public static string AnchorWhy(int interactionPed, int nearestPed)
	{
		if (interactionPed <= 0)
		{
			if (nearestPed <= 0)
			{
				return "nobody (standalone)";
			}
			return "nearest man";
		}
		return "looked at / locked on";
	}

	public bool Set(int handle, bool on, string text, uint ctrl)
	{
		if (handle == 0)
		{
			return false;
		}
		if (_handle != 0 && _handle != handle)
		{
			if (_on && Hide != null)
			{
				Hide(_handle);
			}
			_on = false;
			_text = null;
		}
		_handle = handle;
		if (on)
		{
			if (!_on)
			{
				_on = true;
				_text = text;
				if (Show != null)
				{
					Show(handle, text ?? "", ctrl, arg4: true);
				}
				return true;
			}
			if (text != _text)
			{
				_text = text;
				if (Text != null)
				{
					Text(handle, text ?? "");
				}
			}
			return false;
		}
		if (_on)
		{
			_on = false;
			_text = null;
			if (Hide != null)
			{
				Hide(handle);
			}
			return true;
		}
		return false;
	}
}

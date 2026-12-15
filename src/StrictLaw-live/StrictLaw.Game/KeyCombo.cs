using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StrictLaw.Game;

internal sealed class KeyCombo
{
	private static uint _myPid;

	public readonly string Text;

	public readonly Keys Key;

	public readonly bool Ctrl;

	public readonly bool Shift;

	public readonly bool Alt;

	private bool _down;

	public bool Valid => Key != Keys.None;

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

	public KeyCombo(string text)
	{
		Text = (string.IsNullOrWhiteSpace(text) ? "None" : text.Trim());
		if (Text.Equals("None", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string[] array = Text.Split('+');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			Keys result;
			if (text2.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) || text2.Equals("Control", StringComparison.OrdinalIgnoreCase))
			{
				Ctrl = true;
			}
			else if (text2.Equals("Shift", StringComparison.OrdinalIgnoreCase))
			{
				Shift = true;
			}
			else if (text2.Equals("Alt", StringComparison.OrdinalIgnoreCase))
			{
				Alt = true;
			}
			else if (Enum.TryParse<Keys>(text2, ignoreCase: true, out result))
			{
				Key = result;
			}
		}
	}

	private static bool Down(int vk)
	{
		return (GetAsyncKeyState(vk) & 0x8000) != 0;
	}

	public bool Pressed()
	{
		if (Key == Keys.None)
		{
			return false;
		}
		if (!Down((int)Key))
		{
			_down = false;
			return false;
		}
		if (_down)
		{
			return false;
		}
		_down = true;
		if (Down(17) != Ctrl || Down(16) != Shift || Down(18) != Alt)
		{
			return false;
		}
		return Foreground();
	}

	public static bool Foreground()
	{
		try
		{
			if (_myPid == 0)
			{
				_myPid = (uint)Process.GetCurrentProcess().Id;
			}
			GetWindowThreadProcessId(GetForegroundWindow(), out var pid);
			return pid == _myPid;
		}
		catch
		{
			return true;
		}
	}
}

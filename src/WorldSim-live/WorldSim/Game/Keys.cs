// Raw key combos ("Ctrl+F8", "Ctrl+Shift+F8", "None"), polled with GetAsyncKeyState and only while the RDR2 window is in
// front (the KATHETO rule after K fired by itself). Modifiers must match exactly, so Ctrl+F8 never fires on Ctrl+Shift+F8.
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WorldSim.Game;

internal sealed class KeyCombo
{
	[DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
	[DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
	[DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
	private static uint _myPid;

	public readonly string Text;
	public readonly Keys Key = Keys.None;
	public readonly bool Ctrl, Shift, Alt;
	private bool _down;

	public KeyCombo(string text)
	{
		Text = string.IsNullOrWhiteSpace(text) ? "None" : text.Trim();
		if (Text.Equals("None", StringComparison.OrdinalIgnoreCase)) return;
		foreach (var raw in Text.Split('+'))
		{
			string p = raw.Trim();
			if (p.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) || p.Equals("Control", StringComparison.OrdinalIgnoreCase)) Ctrl = true;
			else if (p.Equals("Shift", StringComparison.OrdinalIgnoreCase)) Shift = true;
			else if (p.Equals("Alt", StringComparison.OrdinalIgnoreCase)) Alt = true;
			else if (Enum.TryParse(p, true, out Keys k)) Key = k;
		}
	}

	public bool Valid => Key != Keys.None;

	private static bool Down(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }

	/// true once per press
	public bool Pressed()
	{
		if (Key == Keys.None) return false;
		bool main = Down((int)Key);
		if (!main) { _down = false; return false; }
		if (_down) return false;
		_down = true;
		if (Down(0x11) != Ctrl || Down(0x10) != Shift || Down(0x12) != Alt) return false;
		return Foreground();
	}

	public static bool Foreground()
	{
		try
		{
			if (_myPid == 0) _myPid = (uint)Process.GetCurrentProcess().Id;
			GetWindowThreadProcessId(GetForegroundWindow(), out uint pid);
			return pid == _myPid;
		}
		catch { return true; }
	}
}

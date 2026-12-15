using System.Runtime.InteropServices;

namespace Favors.Game;

internal sealed class ArrowKeys
{
	private const int VK_UP = 38;

	private const int VK_DOWN = 40;

	private const int VK_RETURN = 13;

	private const int VK_BACK = 8;

	private bool _up;

	private bool _down;

	private bool _enter;

	private bool _back;

	public bool Up;

	public bool DownKey;

	public bool Enter;

	public bool Back;

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	private static bool Down(int vk)
	{
		try
		{
			return (GetAsyncKeyState(vk) & 0x8000) != 0;
		}
		catch
		{
			return false;
		}
	}

	private static bool Edge(int vk, ref bool was)
	{
		bool flag = Down(vk);
		bool result = flag && !was;
		was = flag;
		return result;
	}

	public void Poll()
	{
		bool flag = KeyCombo.Foreground();
		Up = Edge(38, ref _up) && flag;
		DownKey = Edge(40, ref _down) && flag;
		Enter = Edge(13, ref _enter) && flag;
		Back = Edge(8, ref _back) && flag;
	}

	public void Settle()
	{
		_up = Down(38);
		_down = Down(40);
		_enter = Down(13);
		_back = Down(8);
		Up = (DownKey = (Enter = (Back = false)));
	}
}

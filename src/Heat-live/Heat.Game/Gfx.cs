using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using RDR2.Native;

namespace Heat.Game;

internal static class Gfx
{
	public const ulong DRAW_RECT = 4634806931690627109uL;

	public const ulong SET_SCRIPT_GFX_DRAW_ORDER = 14973475047787411476uL;

	public const ulong VAR_STRING = 18055593637008912569uL;

	public const ulong BG_DISPLAY_TEXT = 1619411321388727128uL;

	public const ulong BG_SET_TEXT_SCALE = 11611751245882812483uL;

	public const ulong BG_SET_TEXT_COLOR = 1655737949466677022uL;

	private static Dictionary<string, IntPtr> Pins = new Dictionary<string, IntPtr>();

	private static Dictionary<string, IntPtr> PinsOld = new Dictionary<string, IntPtr>();

	public static int PinGeneration = 1500;

	public static int PinnedCount => Pins.Count + PinsOld.Count;

	private static IntPtr Pin(string text)
	{
		if (text == null)
		{
			text = "";
		}
		if (Pins.TryGetValue(text, out var value) && value != IntPtr.Zero)
		{
			return value;
		}
		if (PinsOld.TryGetValue(text, out value) && value != IntPtr.Zero)
		{
			PinsOld.Remove(text);
			Pins[text] = value;
			return value;
		}
		if (Pins.Count >= PinGeneration)
		{
			foreach (IntPtr value2 in PinsOld.Values)
			{
				try
				{
					Marshal.FreeHGlobal(value2);
				}
				catch
				{
				}
			}
			PinsOld = Pins;
			Pins = new Dictionary<string, IntPtr>();
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		value = Marshal.AllocHGlobal(bytes.Length + 1);
		Marshal.Copy(bytes, 0, value, bytes.Length);
		Marshal.WriteByte(value, bytes.Length, 0);
		Pins[text] = value;
		return value;
	}

	public static void Begin()
	{
		try
		{
			Function.Call(14973475047787411476uL, (InputArgument[])(object)new InputArgument[1] { InputArgument.op_Implicit(7) });
		}
		catch
		{
		}
	}

	public static string Clean(string s)
	{
		if (!string.IsNullOrEmpty(s) && s.IndexOf('~') >= 0)
		{
			return s.Replace("~", "");
		}
		return s;
	}

	public static void Rect(float x, float y, float w, float h, int r, int g, int b, int a, bool centered = false)
	{
		Begin();
		if (!centered)
		{
			x += w * 0.5f;
			y += h * 0.5f;
		}
		try
		{
			Function.Call(4634806931690627109uL, (InputArgument[])(object)new InputArgument[10]
			{
				InputArgument.op_Implicit(x),
				InputArgument.op_Implicit(y),
				InputArgument.op_Implicit(w),
				InputArgument.op_Implicit(h),
				InputArgument.op_Implicit(r),
				InputArgument.op_Implicit(g),
				InputArgument.op_Implicit(b),
				InputArgument.op_Implicit(a),
				InputArgument.op_Implicit(true),
				InputArgument.op_Implicit(false)
			});
		}
		catch
		{
		}
	}

	public static void TextPx(string text, float px, float py, float scale, int r, int g, int b, int a)
	{
		Text(text, px / 1920f, py / 1080f, scale, r, g, b, a);
	}

	public static void Text(string text, float x, float y, float scale, int r, int g, int b, int a)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		Begin();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		text = Clean(text);
		try
		{
			Function.Call(11611751245882812483uL, (InputArgument[])(object)new InputArgument[2]
			{
				InputArgument.op_Implicit(scale),
				InputArgument.op_Implicit(scale)
			});
			Function.Call(1655737949466677022uL, (InputArgument[])(object)new InputArgument[4]
			{
				InputArgument.op_Implicit(r),
				InputArgument.op_Implicit(g),
				InputArgument.op_Implicit(b),
				InputArgument.op_Implicit(a)
			});
			ulong num = Function.Call<ulong>(18055593637008912569uL, (InputArgument[])(object)new InputArgument[3]
			{
				InputArgument.op_Implicit(10),
				new InputArgument((ulong)Pin("LITERAL_STRING").ToInt64()),
				new InputArgument((ulong)Pin(text).ToInt64())
			});
			Function.Call(1619411321388727128uL, (InputArgument[])(object)new InputArgument[3]
			{
				new InputArgument(num),
				InputArgument.op_Implicit(x),
				InputArgument.op_Implicit(y)
			});
		}
		catch
		{
		}
	}
}

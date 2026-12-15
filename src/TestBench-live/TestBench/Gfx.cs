using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using RDR2.Native;

namespace TestBench;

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

	public const ulong SET_TEXT_SCALE_UI = 4715469266064456448uL;

	public const ulong SET_TEXT_COLOR_UI = 5810798940245790467uL;

	public const ulong SET_TEXT_CENTRE = 13714131101964749708uL;

	public const ulong DISPLAY_TEXT_UI = 15533817421857667793uL;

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
			Function.Call(14973475047787411476uL, 7);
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
			Function.Call(4634806931690627109uL, x, y, w, h, r, g, b, a, true, false);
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
		Begin();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		text = Clean(text);
		try
		{
			Function.Call(11611751245882812483uL, scale, scale);
			Function.Call(1655737949466677022uL, r, g, b, a);
			ulong value = Function.Call<ulong>(18055593637008912569uL, new InputArgument[3]
			{
				10,
				new InputArgument((ulong)Pin("LITERAL_STRING").ToInt64()),
				new InputArgument((ulong)Pin(text).ToInt64())
			});
			Function.Call(1619411321388727128uL, new InputArgument(value), x, y);
		}
		catch
		{
		}
	}

	public static void TextCentered(string text, float x, float y, float scale, int r, int g, int b, int a)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		text = Clean(text);
		try
		{
			Function.Call(4715469266064456448uL, scale, scale);
			Function.Call(5810798940245790467uL, r, g, b, a);
			Function.Call(13714131101964749708uL, true);
			ulong value = Function.Call<ulong>(18055593637008912569uL, new InputArgument[3]
			{
				10,
				new InputArgument((ulong)Pin("LITERAL_STRING").ToInt64()),
				new InputArgument((ulong)Pin(text).ToInt64())
			});
			Function.Call(15533817421857667793uL, new InputArgument(value), x, y);
		}
		catch
		{
		}
	}
}

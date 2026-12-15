using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using RDR2.Native;

namespace WorldSim.Game;

/// Copied from Outfit 0.7.x Gfx (flicker-free pinned VAR_STRING text, draw order 7). No changes besides the namespace.
/// SET_SCRIPT_GFX_DRAW_ORDER(7) before every draw, DRAW_RECT with p8=true.
/// 0.7.3: Text() pins VAR_STRING like Nemesis UiDraw so handles stay valid to end of frame.
internal static class Gfx
{
	public const ulong DRAW_RECT = 0x405224591DF02025UL;
	public const ulong SET_SCRIPT_GFX_DRAW_ORDER = 0xCFCC78391C8B3814UL;
	public const ulong VAR_STRING = 18055593637008912569UL;
	public const ulong BG_DISPLAY_TEXT = 1619411321388727128UL;
	public const ulong BG_SET_TEXT_SCALE = 11611751245882812483UL;
	public const ulong BG_SET_TEXT_COLOR = 1655737949466677022UL;

	// 0.7.10: two generations of pinned strings. The game reads a VAR_STRING's text when it renders (after our tick),
	// so the bytes must outlive the call. A string used this frame is always in the current generation; when the
	// current one is full the previous one (not used for >= 1 whole generation) is freed.
	private static Dictionary<string, IntPtr> Pins = new Dictionary<string, IntPtr>();
	private static Dictionary<string, IntPtr> PinsOld = new Dictionary<string, IntPtr>();
	public static int PinGeneration = 1500;
	public static int PinnedCount => Pins.Count + PinsOld.Count;

	private static IntPtr Pin(string text)
	{
		if (text == null) text = "";
		if (Pins.TryGetValue(text, out IntPtr p) && p != IntPtr.Zero) return p;
		if (PinsOld.TryGetValue(text, out p) && p != IntPtr.Zero) { PinsOld.Remove(text); Pins[text] = p; return p; }
		if (Pins.Count >= PinGeneration)
		{
			foreach (var v in PinsOld.Values) { try { Marshal.FreeHGlobal(v); } catch { } }
			PinsOld = Pins; Pins = new Dictionary<string, IntPtr>();
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		p = Marshal.AllocHGlobal(bytes.Length + 1);
		Marshal.Copy(bytes, 0, p, bytes.Length);
		Marshal.WriteByte(p, bytes.Length, 0);
		Pins[text] = p;
		return p;
	}

	public static void Begin()
	{
		try { Function.Call(SET_SCRIPT_GFX_DRAW_ORDER, 7); } catch { }
	}

	// RDR2 text treats '~' as a format tag and swallows the rest of the line
	public static string Clean(string s) { return string.IsNullOrEmpty(s) || s.IndexOf('~') < 0 ? s : s.Replace("~", ""); }

	public static void Rect(float x, float y, float w, float h, int r, int g, int b, int a, bool centered = false)
	{
		Begin();
		if (!centered) { x += w * 0.5f; y += h * 0.5f; }
		try { Function.Call(DRAW_RECT, x, y, w, h, r, g, b, a, true, false); } catch { }
	}

	/// 0.7.10: same draw as ScriptHook's TextElement.Draw (scale, colour, _BG_DISPLAY_TEXT at px/1920, py/1080) but with a
	/// pinned string. TextElement / Drawing.DrawText pass a temporary managed-string buffer that ScriptHook frees at the end
	/// of the tick, before the game renders it: the line then draws garbage-free only on some frames = the F4 / prompt flicker.
	public static void TextPx(string text, float px, float py, float scale, int r, int g, int b, int a)
	{
		Text(text, px / 1920f, py / 1080f, scale, r, g, b, a);
	}

	/// One on-screen line. Draw-order 7 is set first. Uses a pinned VAR_STRING so later lines
	/// do not recycle earlier handles (ScriptHook Drawing.DrawText was doing that, which made
	/// the last F4 district rows flicker).
	public static void Text(string text, float x, float y, float scale, int r, int g, int b, int a)
	{
		Begin();
		if (string.IsNullOrEmpty(text)) return;
		text = Clean(text);
		try
		{
			Function.Call(BG_SET_TEXT_SCALE, scale, scale);
			Function.Call(BG_SET_TEXT_COLOR, r, g, b, a);
			ulong vs = Function.Call<ulong>(VAR_STRING, 10,
				new InputArgument((ulong)Pin("LITERAL_STRING").ToInt64()),
				new InputArgument((ulong)Pin(text).ToInt64()));
			Function.Call(BG_DISPLAY_TEXT, new InputArgument(vs), x, y);
		}
		catch { }
	}
}

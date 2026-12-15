// BugMark 0.1.0 - press one key (default F12) at the moment a bug happens: it writes the real time, game time, your position and a
// screenshot to C:\Users\mikef\modder\bugmarks\, so Mike's voice note ("the hogtied guy stood up") can be matched to the exact
// moment in every mod log. It READS the player position and game clock only. It writes no health, wound, weapon, ammo or price,
// spawns nothing, tasks nobody, never reads K or F6, and only reacts while the RDR2 window is in front.
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using BugMark.Core;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace BugMark.Game;

public sealed class BugMarkScript : Script
{
	public const string ModVersion = "0.1.2";
	private readonly BmConfig _c; private readonly KeyCombo _key; private readonly string _dir; private readonly string _log;
	private int _n; private volatile string _toast; private volatile bool _busy; private long _toastUntil; private string _toastText;
	private readonly Stopwatch _sw = Stopwatch.StartNew();
	// 0.1.1 note box: opened only after the screenshot is saved, so the box is never in the picture
	private volatile int _wantNote; private int _noteFor; private bool _kbOpen; private DateTime _noteMarkTime;
	private static readonly object _io = new object();

	public BugMarkScript()
	{
		string sdir = ResolveDir();
		_log = Path.Combine(sdir, "BugMark.log");
		_c = BmConfig.From(Ini.Load(Path.Combine(sdir, "BugMark.ini")));
		Write(_log, "---- BugMark " + ModVersion + " start. Enabled=" + _c.Enabled + " Key=" + _c.Key + " Screenshot=" + _c.Screenshot);
		foreach (var p in _c.Problems) Write(_log, "INI " + p);
		if (!_c.Enabled) { Write(_log, "kill switch: Enabled=false - no key is read, nothing is written."); return; }
		_dir = _c.Folder;
		try { Directory.CreateDirectory(_dir); } catch (Exception ex) { _dir = Path.Combine(sdir, "bugmarks"); Write(_log, "folder " + _c.Folder + " not usable (" + ex.Message + "), using " + _dir); try { Directory.CreateDirectory(_dir); } catch { } }
		try { _n = Directory.GetFiles(_dir, "bugmark-" + DateTime.Now.ToString("yyyyMMdd") + "-*").Length; } catch { }
		_key = new KeyCombo(_c.Key);
		Tick += OnTick;
		Write(_log, "ready. Press " + _c.Key + " in game to mark a bug. Marks go to " + _dir);
	}

	private void OnTick(object s, EventArgs e)
	{
		try
		{
			long now = _sw.ElapsedMilliseconds;
			string t = _toast; if (t != null) { _toast = null; _toastText = t; _toastUntil = now + 2500; }
			if (_toastText != null) { if (now < _toastUntil) { try { RDR2.UI.Screen.DisplaySubtitle(_toastText); } catch { } } else _toastText = null; }
			if (_kbOpen) { NotePoll(); return; }
			int w = _wantNote; if (w > 0 && !_busy) { _wantNote = 0; NoteOpen(w); return; }
			if (_key.Pressed() && !_busy) Fire();
		}
		catch (Exception ex) { Write(_log, "ERROR tick: " + ex.Message); }
	}

	private void Fire()
	{
		_busy = true;
		int n = ++_n; DateTime at = DateTime.Now;
		Vector3 pos = default; float head = 0; int gh = -1, gm = 0;
		try { int p = PLAYER.PLAYER_PED_ID(); pos = ENTITY.GET_ENTITY_COORDS(p, true, true); head = ENTITY.GET_ENTITY_HEADING(p); } catch { }
		try { gh = CLOCK.GET_CLOCK_HOURS(); gm = CLOCK.GET_CLOCK_MINUTES(); } catch { gh = -1; }
		IntPtr hwnd = KeyCombo.ForegroundWindow();
		string name = _c.Screenshot ? Mark.ShotName(at, n) : null;
		ThreadPool.QueueUserWorkItem(_ =>
		{
			string result = "none";
			try { if (name != null) result = name + " " + Shot.Take(hwnd, Path.Combine(_dir, name), _c.JpegQuality); }
			catch (Exception ex) { result = "FAILED (" + ex.Message + ")"; }
			string line = Mark.Line(at, n, gh, gm, pos.X, pos.Y, pos.Z, head, result);
			Write(Path.Combine(_dir, "BUGMARKS.log"), line);
			Write(_log, line);
			string saved = "Bug mark #" + n + " saved" + (result.Contains("BLACK") ? " (screenshot came out black)" : result.StartsWith("FAILED") ? " (no screenshot)" : "");
			if (_c.AskNote) { _toast = saved + " - type what happened, Enter saves, Esc skips"; _wantNote = n; } else _toast = saved;
			_busy = false;
		});
	}

	private void NoteOpen(int n)
	{
		try
		{
			MISC.DISPLAY_ONSCREEN_KEYBOARD(0, "", "", "", "", "", "", _c.NoteMaxLen);
			_kbOpen = true; _noteFor = n; _noteMarkTime = DateTime.Now;
			// 0.1.2 (Mike: "THE F12 MENU SHOULD LOCK THE KEYBOARD UNTIL I FINISH"): every KAT mod reads this and ignores keys while typing.
			if (_c.LockKeys) AppDomain.CurrentDomain.SetData("BugMark.v1.Typing", true);
		}
		catch (Exception ex) { _kbOpen = false; Write(_log, "note box could not open: " + ex.Message); }
	}

	private void NotePoll()
	{
		int st = 3; try { st = MISC.UPDATE_ONSCREEN_KEYBOARD(); } catch { }
		if (st == 0) return; // still typing
		_kbOpen = false;
		AppDomain.CurrentDomain.SetData("BugMark.v1.Typing", false);
		string text = null;
		if (st == 1) { try { text = MISC.GET_ONSCREEN_KEYBOARD_RESULT(); } catch { } }
		string line = Mark.NoteLine(DateTime.Now, _noteFor, st == 1 ? text : null);
		Write(Path.Combine(_dir, "BUGMARKS.log"), line); Write(_log, line + (st == 2 ? " (Esc)" : st == 3 ? " (box closed by the game)" : ""));
		_toast = st == 1 && !string.IsNullOrWhiteSpace(text) ? "Note saved with bug mark #" + _noteFor : "Bug mark #" + _noteFor + " kept, no note";
	}

	private static void Write(string path, string line)
	{
		lock (_io) { try { File.AppendAllText(path, (line.Length > 19 && line[4] == '-' ? "" : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " ") + line + Environment.NewLine, Encoding.UTF8); } catch { } }
	}

	private string ResolveDir()
	{
		try { string b = BaseDirectory; if (!string.IsNullOrEmpty(b) && Directory.Exists(b)) return b; } catch { }
		try { string d = Path.Combine(Directory.GetCurrentDirectory(), "scripts"); if (Directory.Exists(d)) return d; } catch { }
		return Directory.GetCurrentDirectory();
	}
}

internal static class Shot
{
	[StructLayout(LayoutKind.Sequential)] private struct RECT { public int L, T, R, B; }
	[StructLayout(LayoutKind.Sequential)] private struct POINT { public int X, Y; }
	[DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr h, out RECT r);
	[DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr h, ref POINT p);

	/// returns "OK" or "BLACK" (saved either way, so Mike can still see what it caught)
	public static string Take(IntPtr hwnd, string file, int quality)
	{
		Rectangle area;
		if (hwnd != IntPtr.Zero && GetClientRect(hwnd, out RECT r) && r.R > 0 && r.B > 0)
		{
			var p = new POINT(); ClientToScreen(hwnd, ref p);
			area = new Rectangle(p.X, p.Y, r.R - r.L, r.B - r.T);
		}
		else area = Screen.PrimaryScreen.Bounds;
		using (var bmp = new Bitmap(area.Width, area.Height, PixelFormat.Format32bppArgb))
		{
			using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(area.Left, area.Top, 0, 0, area.Size, CopyPixelOperation.SourceCopy);
			bool black;
			var bd = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			try { var buf = new byte[bd.Stride * bd.Height]; Marshal.Copy(bd.Scan0, buf, 0, buf.Length); black = Mark.LooksBlack(buf, bd.Width, bd.Height, bd.Stride); }
			finally { bmp.UnlockBits(bd); }
			var enc = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
			using (var ep = new EncoderParameters(1)) { ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, (long)quality); bmp.Save(file, enc, ep); }
			return black ? "BLACK" : "OK";
		}
	}
}

/// raw key combo polled with GetAsyncKeyState, only while the RDR2 window is in front; modifiers must match exactly
internal sealed class KeyCombo
{
	[DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
	[DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
	[DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
	private static uint _myPid;
	private readonly Keys _k = Keys.None; private readonly bool _ctrl, _shift, _alt; private bool _down;

	public KeyCombo(string text)
	{
		foreach (var raw in (text ?? "").Split('+'))
		{
			string p = raw.Trim();
			if (p.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) || p.Equals("Control", StringComparison.OrdinalIgnoreCase)) _ctrl = true;
			else if (p.Equals("Shift", StringComparison.OrdinalIgnoreCase)) _shift = true;
			else if (p.Equals("Alt", StringComparison.OrdinalIgnoreCase)) _alt = true;
			else if (Enum.TryParse(p, true, out Keys k)) _k = k;
		}
		if (_k == Keys.K || _k == Keys.F6) _k = Keys.None; // never K (surrender) or F6 (Photo Mode)
	}
	private static bool Down(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;
	public bool Pressed()
	{
		if (_k == Keys.None) return false;
		if (!Down((int)_k)) { _down = false; return false; }
		if (_down) return false; _down = true;
		if (Down(0x11) != _ctrl || Down(0x10) != _shift || Down(0x12) != _alt) return false;
		return Foreground();
	}
	public static IntPtr ForegroundWindow() { try { return Foreground() ? GetForegroundWindow() : IntPtr.Zero; } catch { return IntPtr.Zero; } }
	public static bool Foreground()
	{
		try { if (_myPid == 0) _myPid = (uint)Process.GetCurrentProcess().Id; GetWindowThreadProcessId(GetForegroundWindow(), out uint pid); return pid == _myPid; }
		catch { return true; }
	}
}

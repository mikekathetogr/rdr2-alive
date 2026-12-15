// RDR2 Alive kit, game side (copied per mod): buffered log, AppDomain bus helpers (GetData only, every call try/catch,
// hit/fail counters for the debug page), script dir, a small Up/Down/Enter/Backspace menu, toast lines, Wounds guard.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace GangWar2.Game;

internal static class Log
{
	public static string FilePath; public static bool Debug;
	static int _n; static readonly StringBuilder _buf = new StringBuilder(); static System.Threading.Timer _t; static readonly object _io = new object();
	public static readonly List<string> Recent = new List<string>();
	public static void Info(string m) => W("INFO ", m);
	public static void Dbg(string m) { if (Debug) W("DEBUG", m); }
	public static void Error(string m) { W("ERROR", m); Flush(); }
	public static void Line(string lv, string m) { if (lv == "ERROR") Error(m); else if (lv == "DEBUG") Dbg(m); else Info(m); }
	static void W(string lv, string m)
	{
		lock (Recent) { Recent.Add(DateTime.Now.ToString("HH:mm:ss") + " " + m); if (Recent.Count > 14) Recent.RemoveAt(0); }
		if (_n++ > 5000) return;
		lock (_buf)
		{
			_buf.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(" [").Append(lv).Append("] ").Append(m).Append(Environment.NewLine);
			if (_t == null) { _t = new System.Threading.Timer(delegate { Flush(); }, null, 1000, 1000); try { AppDomain.CurrentDomain.DomainUnload += delegate { Flush(); }; } catch { } }
		}
	}
	public static void Flush()
	{
		string s; lock (_buf) { if (_buf.Length == 0) return; s = _buf.ToString(); _buf.Clear(); }
		lock (_io) { try { File.AppendAllText(FilePath ?? Path.Combine(Path.GetTempPath(), "GangWar2.log"), s); } catch { } }
	}
	public static void Reset() { try { if (FilePath != null && File.Exists(FilePath) && new FileInfo(FilePath).Length > 2_000_000) File.Delete(FilePath); } catch { } }
	public static string GameDir()
	{
		try { string d = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName); if (!string.IsNullOrEmpty(d)) return d; } catch { }
		return AppDomain.CurrentDomain.BaseDirectory;
	}
	public static string ResolveDir(Script script, out string how)
	{
		try { string b = script.BaseDirectory; if (!string.IsNullOrEmpty(b) && Directory.Exists(b)) { how = "Script.BaseDirectory"; return b; } } catch { }
		try { string d = Path.Combine(Directory.GetCurrentDirectory(), "scripts"); if (Directory.Exists(d)) { how = "cwd\\scripts"; return d; } } catch { }
		try { string s = Path.Combine(GameDir(), "scripts"); if (Directory.Exists(s)) { how = "game\\scripts"; return s; } } catch { }
		how = "cwd"; return Directory.GetCurrentDirectory();
	}
}

/// AppDomain bus. Never a DLL reference to another mod: a missing key = that mod is not loaded = we skip quietly.
internal static class Bus
{
	public static int Hits, Fails; public static string LastError = "";
	public static readonly Dictionary<string, string> Seen = new Dictionary<string, string>();
	public static T Get<T>(string key) where T : class
	{
		try { var o = AppDomain.CurrentDomain.GetData(key); var t = o as T; lock (Seen) Seen[key] = o == null ? "absent" : (t == null ? "wrong type " + o.GetType().Name : "up"); return t; }
		catch (Exception ex) { Fails++; LastError = key + ": " + ex.Message; return null; }
	}
	public static bool Has(string key) { try { return AppDomain.CurrentDomain.GetData(key) != null; } catch { return false; } }
	public static R Call<R>(string key, Func<Delegate, R> use, R fallback)
	{
		Delegate d = Get<Delegate>(key); if (d == null) return fallback;
		try { Hits++; return use(d); } catch (Exception ex) { Fails++; LastError = key + ": " + ex.Message; Log.Error("bus " + key + ": " + ex.Message); return fallback; }
	}
	public static void Set(string key, object value) { try { AppDomain.CurrentDomain.SetData(key, value); } catch (Exception ex) { Log.Error("publish " + key + ": " + ex.Message); } }

	// ---- the read-only Wounds guard: Wounds is the single master of body state. We only ask, never write.
	public static string BodyState(int ped) => Call<string>("WoundsMod.v1.BodyState", d => ((Func<int, string>)d)(ped), null);
	/// true only when Wounds says "awake" (or Wounds is absent and the game says alive and not ragdolling)
	public static bool Awake(int ped)
	{
		if (ped == 0) return false;
		try { if (!ENTITY.DOES_ENTITY_EXIST(ped) || ENTITY.IS_ENTITY_DEAD(ped) || PED.IS_PED_DEAD_OR_DYING(ped, true)) return false; } catch { return false; }
		string b = BodyState(ped);
		if (b == null) { try { return !PED.IS_PED_RAGDOLL(ped) && !PED.IS_PED_HOGTIED(ped); } catch { return false; } }
		return b == "awake";
	}
	public static void Toast(string title, string body)
	{
		var hu = Get<Func<string[], bool>>("OutfitMod.v1.HeadsUp");
		bool shown = false;
		if (hu != null) { try { shown = hu(new[] { "GangWar2:" + title, "", title, "", body ?? "" }); } catch { } }
		if (!shown) Screen.Say(title + (string.IsNullOrEmpty(body) ? "" : ": " + body));
	}
	public static void Note(string place, string cat, string text) => Call<bool>("WorldSim.v1.Note", d => { ((Action<string, string, string>)d)(place ?? "", cat ?? "", text ?? ""); return true; }, false);
	public static int Day() => Call<int>("WorldSim.v1.Query", d => { int.TryParse(((Func<string, string, string>)d)("day", null) ?? "", out int x); return x; }, 0);
	public static string Name(int ped)
	{
		string n = Call<string>("NemesisMod.v1.NameOf", d => ((Func<int, string>)d)(ped), null);
		if (string.IsNullOrEmpty(n)) n = Call<string>("OutfitMod.v1.NameOf", d => ((Func<int, string>)d)(ped), null);
		return string.IsNullOrEmpty(n) ? "ped " + ped : n;
	}
}

internal static class Screen
{
	private static string _say = ""; private static int _sayUntil;
	public static void Say(string s, int ms = 6000) { _say = s ?? ""; _sayUntil = Environment.TickCount + ms; }
	public static void DrawSay()
	{
		if (_say.Length == 0) return;
		if (unchecked(Environment.TickCount - _sayUntil) >= 0) { _say = ""; return; }
		Gfx.Rect(0.25f, 0.86f, 0.5f, 0.045f, 0, 0, 0, 150);
		Gfx.Text(_say, 0.26f, 0.868f, 0.3f, 240, 230, 200, 255);
	}
	public static void Panel(string title, IList<string> lines, float x = 0.015f, float y = 0.12f, float w = 0.36f)
	{
		float h = 0.032f + 0.024f * lines.Count;
		Gfx.Rect(x, y, w, h, 0, 0, 0, 165);
		Gfx.Text(title, x + 0.008f, y + 0.004f, 0.32f, 230, 190, 110, 255);
		for (int i = 0; i < lines.Count; i++) Gfx.Text(lines[i], x + 0.008f, y + 0.03f + 0.024f * i, 0.24f, 235, 235, 235, 255);
	}
}

/// Up/Down to move, Enter to pick, Backspace to close. Polled only while the game window is in front.
internal sealed class Menu
{
	[DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
	public bool Open; public int Sel; public string Title = ""; public List<string> Items = new List<string>(); public List<bool> Enabled = new List<bool>();
	public string Footer = "Up/Down  Enter pick  Backspace close";
	private readonly bool[] _was = new bool[4]; private int _openedAt;
	public void Show(string title, List<string> items, List<bool> enabled = null)
	{
		Title = title; Items = items ?? new List<string>(); Enabled = enabled ?? new List<bool>(); Open = true; _openedAt = Environment.TickCount;
		if (Sel >= Items.Count) Sel = 0; for (int i = 0; i < 4; i++) _was[i] = true; // ignore keys held while opening
	}
	public void Close() { Open = false; }
	private bool Edge(int i, int vk) { bool d = (GetAsyncKeyState(vk) & 0x8000) != 0; bool e = d && !_was[i]; _was[i] = d; return e; }
	private bool On(int i) => i >= Enabled.Count || Enabled[i];
	/// returns the picked index or -1
	public int Poll()
	{
		if (!Open || !KeyCombo.Foreground()) return -1;
		if (Items.Count == 0) { if (Edge(3, 0x08)) Open = false; return -1; }
		if (Edge(0, 0x26)) Sel = (Sel + Items.Count - 1) % Items.Count;
		if (Edge(1, 0x28)) Sel = (Sel + 1) % Items.Count;
		if (Edge(3, 0x08)) { Open = false; return -1; }
		if (Edge(2, 0x0D) && unchecked(Environment.TickCount - _openedAt) > 150) { if (On(Sel)) return Sel; Screen.Say("Not available right now.", 2500); }
		return -1;
	}
	public void Draw()
	{
		if (!Open) return;
		float x = 0.62f, y = 0.18f, w = 0.36f, rh = 0.03f;
		Gfx.Rect(x, y, w, 0.04f + rh * Items.Count + 0.03f, 0, 0, 0, 175);
		Gfx.Text(Title, x + 0.01f, y + 0.006f, 0.34f, 230, 190, 110, 255);
		for (int i = 0; i < Items.Count; i++)
		{
			float ry = y + 0.04f + rh * i;
			if (i == Sel) Gfx.Rect(x + 0.004f, ry, w - 0.008f, rh - 0.002f, 150, 30, 30, 200);
			bool on = On(i);
			Gfx.Text(Items[i], x + 0.012f, ry + 0.004f, 0.26f, on ? 240 : 140, on ? 240 : 140, on ? 240 : 140, 255);
		}
		Gfx.Text(Footer, x + 0.01f, y + 0.045f + rh * Items.Count, 0.2f, 170, 170, 170, 255);
	}
}

internal static class Me
{
	public static int Ped { get { try { return PLAYER.PLAYER_PED_ID(); } catch { return 0; } } }
	public static Vector3 Pos(int ped) { try { return ENTITY.GET_ENTITY_COORDS(ped, true, true); } catch { return Vector3.Zero; } }
	public static float Dist(Vector3 a, Vector3 b) { float dx = a.X - b.X, dy = a.Y - b.Y, dz = a.Z - b.Z; return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz); }
	public static bool Waypoint(out Vector3 at)
	{
		at = Vector3.Zero;
		try { if (!MAP.IS_WAYPOINT_ACTIVE()) return false; at = MAP._GET_WAYPOINT_COORDS(); return at.X != 0 || at.Y != 0; } catch { return false; }
	}
	/// game-clock day number (days since 1 Jan 1800) - same clock for everyone, survives WorldSim being absent
	public static int GameDay()
	{
		try
		{
			int y = Math.Max(1, Math.Min(9998, CLOCK.GET_CLOCK_YEAR())), mo = Math.Max(1, Math.Min(12, CLOCK.GET_CLOCK_MONTH() + 1)), d = Math.Max(1, Math.Min(DateTime.DaysInMonth(y, mo), CLOCK.GET_CLOCK_DAY_OF_MONTH()));
			return (int)(new DateTime(y, mo, d) - new DateTime(1800, 1, 1)).TotalDays;
		}
		catch { return 0; }
	}
	public static int GameMinutes() { try { return CLOCK.GET_CLOCK_HOURS() * 60 + CLOCK.GET_CLOCK_MINUTES(); } catch { return 0; } }
	public static bool OtherMenuOpen()
	{
		var w = Bus.Get<Func<bool>>("WoundsMod.v1.MenuOpen");
		try { return w != null && w(); } catch { return false; }
	}
}

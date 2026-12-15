// Chronicle game-side helpers (own copy of the RDR2 Alive kit pieces): buffered log, AppDomain bus helpers (GetData only for other mods), script dir, clock.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using RDR2;
using RDR2.Math;
using RDR2.Native;
using Chronicle.Core;

namespace Chronicle.Game;

internal static class Log
{
	public static string FilePath; public static bool Debug;
	static int _n; static readonly StringBuilder _buf = new StringBuilder(); static System.Threading.Timer _t; static readonly object _io = new object();
	public static void Info(string m) => W("INFO ", m);
	public static void Dbg(string m) { if (Debug) W("DEBUG", m); }
	public static void Error(string m) { W("ERROR", m); Flush(); }
	static void W(string lv, string m)
	{
		if (_n++ > 6000) return;
		lock (_buf)
		{
			_buf.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(" [").Append(lv).Append("] ").Append(m).Append(Environment.NewLine);
			if (_t == null) { _t = new System.Threading.Timer(delegate { Flush(); }, null, 1000, 1000); try { AppDomain.CurrentDomain.DomainUnload += delegate { Flush(); }; } catch { } }
		}
	}
	public static void Flush()
	{
		string s; lock (_buf) { if (_buf.Length == 0) return; s = _buf.ToString(); _buf.Clear(); }
		lock (_io) { try { File.AppendAllText(FilePath ?? Path.Combine(Path.GetTempPath(), "Chronicle.log"), s); } catch { } }
	}
	public static void Reset() { try { if (FilePath != null && File.Exists(FilePath) && new FileInfo(FilePath).Length > 1_000_000) File.Delete(FilePath); } catch { } }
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
	public static T Get<T>(string key) where T : class { try { return AppDomain.CurrentDomain.GetData(key) as T; } catch { return null; } }
	public static bool Has(string key) { try { return AppDomain.CurrentDomain.GetData(key) != null; } catch { return false; } }
	public static void Set(string key, object value) { try { AppDomain.CurrentDomain.SetData(key, value); } catch (Exception ex) { Log.Error("publish " + key + ": " + ex.Message); } }
}

internal static class Me
{
	public static int Ped { get { try { return PLAYER.PLAYER_PED_ID(); } catch { return 0; } } }
	/// game clock as minutes since 1 Jan 1800; false when the clock does not read like the game's (year outside 1895..1912) - never trust it then
	public static bool GameT(out long t)
	{
		t = 0;
		try
		{
			int y = CLOCK.GET_CLOCK_YEAR(); if (!Fmt.PlausibleYear(y)) return false;
			t = Fmt.Minutes(y, CLOCK.GET_CLOCK_MONTH() + 1, CLOCK.GET_CLOCK_DAY_OF_MONTH(), CLOCK.GET_CLOCK_HOURS(), CLOCK.GET_CLOCK_MINUTES());
			return true;
		}
		catch { return false; }
	}
	/// where a thing is (a ped if it still exists, else Mike): town / district text, "" when nothing readable
	public static string PlaceOf(int ped)
	{
		try
		{
			int p = ped; if (p == 0 || !ENTITY.DOES_ENTITY_EXIST(p)) p = Ped; if (p == 0) return "";
			Vector3 v = ENTITY.GET_ENTITY_COORDS(p, true, true); if (v.X == 0 && v.Y == 0) return "";
			uint zone = 0; try { zone = (uint)ZONE._GET_MAP_ZONE_AT_COORDS(v.X, v.Y, v.Z, 10); } catch { }
			return Places.Name(Places.ByZone(zone), v.X, v.Y);
		}
		catch { return ""; }
	}
}

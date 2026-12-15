// DistrictLife game-side helpers: buffered log, AppDomain bus helpers (read other mods' keys; publish our own), natives wrapper.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace DistrictLife.Game;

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
		lock (_io) { try { File.AppendAllText(FilePath ?? Path.Combine(Path.GetTempPath(), "DistrictLife.log"), s); } catch { } }
	}
	public static void Reset() { try { if (FilePath != null && File.Exists(FilePath) && new FileInfo(FilePath).Length > 1000000) File.Delete(FilePath); } catch { } }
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

/// AppDomain bus. Other mods' keys are only READ (GetData); we set only our own DistrictLife.v1.* keys.
internal static class Bus
{
	public static T Get<T>(string key) where T : class { try { return AppDomain.CurrentDomain.GetData(key) as T; } catch { return null; } }
	public static bool Has(string key) { try { return AppDomain.CurrentDomain.GetData(key) != null; } catch { return false; } }
	public static void SetOwn(string key, object value) { if (key == null || !key.StartsWith("DistrictLife.v1.", StringComparison.Ordinal)) return; try { AppDomain.CurrentDomain.SetData(key, value); } catch (Exception ex) { Log.Error("publish " + key + ": " + ex.Message); } }
}

/// the few natives DistrictLife uses. Nothing here writes health, wounds, weapons, ammo or prices.
internal static unsafe class Nat
{
	public static uint Hash(string s)
	{
		uint h = 0;
		foreach (byte b in Encoding.UTF8.GetBytes((s ?? "").ToLowerInvariant())) { h += b; h += h << 10; h ^= h >> 6; }
		h += h << 3; h ^= h >> 11; h += h << 15; return h;
	}
	public static bool Exists(int e) { try { return e != 0 && ENTITY.DOES_ENTITY_EXIST(e); } catch { return false; } }
	public static bool Dead(int e) { try { return ENTITY.IS_ENTITY_DEAD(e); } catch { return false; } }
	public static Vector3 Pos(int e) { try { return ENTITY.GET_ENTITY_COORDS(e, true, true); } catch { return default; } }
	public static bool OnScreen(int e) { try { return ENTITY.IS_ENTITY_ON_SCREEN(e); } catch { return true; } }
	public static bool PointOnScreen(Vector3 p)
	{
		float sx = 0, sy = 0; bool ok = false;
		try { ok = GRAPHICS.GET_SCREEN_COORD_FROM_WORLD_COORD(p.X, p.Y, p.Z + 1f, &sx, &sy); } catch { return true; }
		return ok && sx > -0.05f && sx < 1.05f && sy > -0.05f && sy < 1.05f;
	}
	public static bool Indoors(Vector3 p) { try { return INTERIOR.GET_INTERIOR_AT_COORDS(p.X, p.Y, p.Z) != 0; } catch { return true; } }
	public static bool SafeSpot(float x, float y, float z, out Vector3 o)
	{
		Vector3 r = default; bool ok = false;
		try { ok = PATHFIND.GET_SAFE_COORD_FOR_PED(x, y, z + 2f, true, &r, 4 | 8); } catch { ok = false; }
		o = r; return ok;
	}
	/// the safe spot must stand on the ground, not on a roof, bridge or upper floor
	public static bool OnGround(Vector3 o)
	{
		float g = 0; try { if (MISC.GET_GROUND_Z_FOR_3D_COORD(o.X, o.Y, o.Z + 1.5f, &g, false)) return Math.Abs(o.Z - g) <= 2.5f; } catch { }
		return false;
	}
	public static void Request(uint m) { try { STREAMING.REQUEST_MODEL(m, false); } catch { } }
	public static bool Loaded(uint m) { try { return STREAMING.HAS_MODEL_LOADED(m); } catch { return false; } }
	public static void ModelDone(uint m) { try { STREAMING.SET_MODEL_AS_NO_LONGER_NEEDED(m); } catch { } }
	public static int MakePed(uint model, Vector3 at, float heading)
	{
		int ped = 0;
		try { ped = PED.CREATE_PED(model, at.X, at.Y, at.Z + 0.3f, heading, false, false, false, false); } catch { return 0; }
		if (ped == 0) return 0;
		try { PED._SET_RANDOM_OUTFIT_VARIATION(ped, true); } catch { }
		try { ENTITY.SET_ENTITY_AS_MISSION_ENTITY(ped, true, true); } catch { }
		return ped;
	}
	public static int MakeProp(uint model, Vector3 at)
	{
		int o = 0;
		try { o = OBJECT.CREATE_OBJECT(model, at.X, at.Y, at.Z, false, false, false, false, false); } catch { return 0; }
		if (o == 0) return 0;
		try { ENTITY.SET_ENTITY_AS_MISSION_ENTITY(o, true, true); } catch { }
		try { OBJECT.PLACE_OBJECT_ON_GROUND_PROPERLY(o, false); } catch { }
		try { ENTITY.FREEZE_ENTITY_POSITION(o, true); } catch { }
		return o;
	}
	public static void DeletePed(int e) { if (!Exists(e)) return; try { int x = e; ENTITY.SET_ENTITY_AS_MISSION_ENTITY(x, true, true); ENTITY.DELETE_ENTITY(&x); } catch { } }
	public static void DeleteProp(int e) { if (!Exists(e)) return; try { int x = e; ENTITY.SET_ENTITY_AS_MISSION_ENTITY(x, true, true); OBJECT.DELETE_OBJECT(&x); } catch { } }
	public static void Release(int e) { if (!Exists(e)) return; try { int x = e; ENTITY.SET_ENTITY_AS_NO_LONGER_NEEDED(&x); } catch { } }
	public static uint Group(string name) { uint g = 0; try { PED.ADD_RELATIONSHIP_GROUP(name, &g); } catch { } return g; }
	public static uint PlayerGroup() { try { return (uint)PED.GET_PED_RELATIONSHIP_GROUP_HASH(PLAYER.PLAYER_PED_ID()); } catch { return 0; } }
	public static bool Loading()
	{
		try { if (RDR2.Game.IsLoading) return true; } catch { }
		try { if (Function.Call<bool>(8202391208449121036UL)) return true; } catch { }
		return false;
	}
}

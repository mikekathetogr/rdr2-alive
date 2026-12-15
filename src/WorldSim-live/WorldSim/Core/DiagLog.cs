// DiagLog - KATHETO shared diagnostic log writer (v1, Hostage 0.6.50.2-diag).
// Self-contained: no game/ScriptHook dependency, so this one file can be copied into Wounds / Nemesis / Outfit / Downed later.
// Each mod sets its own tag; several systems (and several mods, even several processes) can write the same file safely:
// lines are queued under a lock and appended by one background flush every FlushMs, and the append + rotation are
// guarded by a named OS mutex derived from the file path, so writers never clobber each other.
// Entry format (one line, structured):
//   <yyyy-MM-dd HH:mm:ss.fff> g=<game timer ms> [<Mod>/<CATEGORY>] ped=<id> ev=<EVENT> key=value key=value ...
// Values with spaces / quotes are written as "quoted \"text\"". ped=0 means "not about one ped".
// Rotation: <base>.log grows to MaxBytes, then <base>.log -> <base>.1.log -> <base>.2.log ... (Files total, oldest dropped).
// Never throws to the caller.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace KathetoDiag;

internal static class DiagLog
{
	/// runtime on/off (toggle key). Writes are dropped while false.
	public static volatile bool Enabled;
	/// host sets this every tick from its script thread (e.g. Game.GameTime); DiagLog itself never calls the game.
	public static volatile int GameTime;
	public static string Tag = "Mod";
	public static string FilePath;
	public static long MaxBytes = 8L * 1024 * 1024;
	public static int Files = 3;
	public static int FlushMs = 250;

	private static readonly object _q = new object();
	private static StringBuilder _buf = new StringBuilder();
	private static Timer _timer;
	private static Mutex _mx;
	private static long _dropped;
	private const int MaxQueuedChars = 4 * 1024 * 1024; // backpressure: if the disk stalls, drop (and count) instead of eating RAM

	/// Call once at startup. rotateOnStart: the previous session's file becomes <base>.1.log.
	public static void Configure(string dir, string baseName, string tag, bool enabled, long maxBytes = 8L * 1024 * 1024, int files = 3, bool rotateOnStart = true)
	{
		try
		{
			Tag = string.IsNullOrWhiteSpace(tag) ? "Mod" : tag.Trim();
			MaxBytes = Math.Max(256 * 1024, maxBytes);
			Files = Math.Max(1, Math.Min(10, files));
			FilePath = Path.Combine(dir, baseName + ".log");
			string mxName = "Local\\KathetoDiag_" + ((uint)FilePath.ToLowerInvariant().GetHashCode()).ToString("X8");
			try { _mx = new Mutex(false, mxName); } catch { _mx = null; }
			if (rotateOnStart) { Lock(); try { if (File.Exists(FilePath) && new FileInfo(FilePath).Length > 0) Rotate(); } catch { } finally { Unlock(); } }
			if (_timer == null)
			{
				_timer = new Timer(delegate { Flush(); }, null, FlushMs, FlushMs);
				try { AppDomain.CurrentDomain.DomainUnload += delegate { Flush(); }; } catch { }
				try { AppDomain.CurrentDomain.ProcessExit += delegate { Flush(); }; } catch { }
			}
			Enabled = enabled;
		}
		catch { }
	}

	/// Structured entry: category, ped (0 = none), event, then key/value pairs: Write("PROMPT", ped, "MODIFY", "type", 3, "ran", true)
	public static void Write(string category, int ped, string evt, params object[] kv)
	{
		if (!Enabled || FilePath == null) return;
		try
		{
			var sb = Head(category, ped, evt);
			if (kv != null)
				for (int i = 0; i + 1 < kv.Length; i += 2) { sb.Append(' ').Append(kv[i]).Append('='); AppendVal(sb, kv[i + 1]); }
			Enqueue(sb);
		}
		catch { }
	}

	/// Same, with fields already formatted as "k=v k=v" (for hot paths that build their own string).
	public static void WriteFields(string category, int ped, string evt, string fields)
	{
		if (!Enabled || FilePath == null) return;
		try
		{
			var sb = Head(category, ped, evt);
			if (!string.IsNullOrEmpty(fields)) sb.Append(' ').Append(fields);
			Enqueue(sb);
		}
		catch { }
	}

	/// Always written (even while disabled): used for ON/OFF markers.
	public static void Marker(string category, string evt, params object[] kv)
	{
		bool was = Enabled;
		try { Enabled = true; Write(category, 0, evt, kv); } finally { Enabled = was; }
	}

	/// Format one value: numbers/bools plain, strings quoted if they contain spaces, '=' or quotes.
	public static string Val(object v)
	{
		var sb = new StringBuilder();
		AppendVal(sb, v);
		return sb.ToString();
	}

	private static StringBuilder Head(string category, int ped, string evt)
	{
		var sb = new StringBuilder(160);
		sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(" g=").Append(GameTime)
			.Append(" [").Append(Tag).Append('/').Append(category ?? "-").Append("] ped=").Append(ped).Append(" ev=").Append(evt ?? "-");
		return sb;
	}

	private static void AppendVal(StringBuilder sb, object v)
	{
		if (v == null) { sb.Append('-'); return; }
		if (v is bool b) { sb.Append(b ? '1' : '0'); return; }
		if (v is float f) { sb.Append(f.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)); return; }
		if (v is double d) { sb.Append(d.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)); return; }
		string s = Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) ?? "";
		if (s.Length == 0) { sb.Append("\"\""); return; }
		bool q = false;
		foreach (char c in s) if (c == ' ' || c == '"' || c == '=' || c == '\t' || c == '\r' || c == '\n') { q = true; break; }
		if (!q) { sb.Append(s); return; }
		sb.Append('"').Append(s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ")).Append('"');
	}

	private static void Enqueue(StringBuilder line)
	{
		line.Append(Environment.NewLine);
		lock (_q)
		{
			if (_buf.Length + line.Length > MaxQueuedChars) { _dropped++; return; }
			_buf.Append(line);
		}
	}

	public static void Flush()
	{
		try
		{
			string text; long dropped;
			lock (_q)
			{
				if (_buf.Length == 0 && _dropped == 0) return;
				text = _buf.ToString(); _buf.Clear(); dropped = _dropped; _dropped = 0;
			}
			if (dropped > 0) text += DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " g=" + GameTime + " [" + Tag + "/DIAG] ped=0 ev=DROPPED lines=" + dropped + Environment.NewLine;
			Lock();
			try
			{
				long len = 0;
				try { if (File.Exists(FilePath)) len = new FileInfo(FilePath).Length; } catch { }
				if (len > 0 && len + text.Length > MaxBytes) Rotate();
				File.AppendAllText(FilePath, text);
			}
			catch { }
			finally { Unlock(); }
		}
		catch { }
	}

	private static string Nth(int n) { return n == 0 ? FilePath : Path.Combine(Path.GetDirectoryName(FilePath), Path.GetFileNameWithoutExtension(FilePath) + "." + n + ".log"); }

	private static void Rotate()
	{
		try
		{
			if (Files <= 1) { File.WriteAllText(FilePath, ""); return; }
			string last = Nth(Files - 1);
			if (File.Exists(last)) File.Delete(last);
			for (int i = Files - 2; i >= 0; i--) { string a = Nth(i); if (File.Exists(a)) File.Move(a, Nth(i + 1)); }
		}
		catch { }
	}

	private static void Lock() { try { _mx?.WaitOne(2000); } catch (AbandonedMutexException) { } catch { } }
	private static void Unlock() { try { _mx?.ReleaseMutex(); } catch { } }
}

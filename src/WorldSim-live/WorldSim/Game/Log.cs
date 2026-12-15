// WorldSim.log - same pattern as the other KATHETO mods (buffered, background flush, 5000-line session cap, reset over 2 MB).
using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace WorldSim.Game;

internal static class Log
{
	public static string FilePath;
	static int _n; static readonly StringBuilder _buf = new StringBuilder(); static System.Threading.Timer _t; static readonly object _io = new object();
	public static void Info(string m) => W("INFO ", m);
	public static void Error(string m) { W("ERROR", m); Flush(); }
	public static void Line(string lv, string m) { if (lv == "ERROR") Error(m); else Info(m); }
	static void W(string lv, string m)
	{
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
		lock (_io) { try { File.AppendAllText(FilePath ?? Path.Combine(Path.GetTempPath(), "WorldSim.log"), s); } catch { } }
	}
	public static void Reset() { try { if (FilePath != null && File.Exists(FilePath) && new FileInfo(FilePath).Length > 2_000_000) File.Delete(FilePath); } catch { } }
	public static string GameDir()
	{
		try { string d = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName); if (!string.IsNullOrEmpty(d)) return d; } catch { }
		return AppDomain.CurrentDomain.BaseDirectory;
	}
}

// ChronicleFile - the plain-text Chronicle on disk (scripts\WorldSim.Chronicle.txt), for paper play.
// Append-only: lines are queued and written by a background flush (no file I/O on the game's script thread).
// When the file passes MaxBytes it is renamed to WorldSim.Chronicle.1.txt (one old copy kept).
using System;
using System.IO;
using System.Text;
using System.Threading;

namespace WorldSim.Core;

internal sealed class ChronicleFile : IDisposable
{
	public readonly string Path;
	public long MaxBytes = 4L * 1024 * 1024;
	public int Lines, Failures;
	public string LastError = "";
	private readonly StringBuilder _buf = new StringBuilder();
	private readonly object _io = new object();
	private Timer _t;

	public ChronicleFile(string path, long maxBytes, bool background = true)
	{
		Path = path; MaxBytes = maxBytes;
		if (background) _t = new Timer(_ => Flush(), null, 1000, 1000);
	}

	public void Append(string line)
	{
		lock (_buf) { _buf.Append(line).Append("\r\n"); Lines++; }
	}

	public void Flush()
	{
		string s;
		lock (_buf) { if (_buf.Length == 0) return; s = _buf.ToString(); _buf.Clear(); }
		lock (_io)
		{
			try
			{
				if (File.Exists(Path) && new FileInfo(Path).Length > MaxBytes)
				{
					string old = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Path) ?? "", System.IO.Path.GetFileNameWithoutExtension(Path) + ".1.txt");
					if (File.Exists(old)) File.Delete(old);
					File.Move(Path, old);
				}
				File.AppendAllText(Path, s, new UTF8Encoding(false));
			}
			catch (Exception ex) { Failures++; LastError = ex.Message; lock (_buf) { if (_buf.Length < 200000) _buf.Insert(0, s); } }
		}
	}

	public void Dispose() { try { _t?.Dispose(); } catch { } _t = null; Flush(); }
}

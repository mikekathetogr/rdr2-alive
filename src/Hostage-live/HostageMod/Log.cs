using System;
using System.IO;
using System.Text;
using System.Threading;

namespace HostageMod;

internal static class Log
{
	public static string FilePath;

	public static bool Debug;

	private static int _lines;

	private static readonly StringBuilder _buf = new StringBuilder();

	private static readonly object _io = new object();

	private static Timer _timer;

	public static void Info(string m)
	{
		try
		{
			PromptDiag.Tee("INFO", m);
		}
		catch
		{
		}
		Write("INFO ", m);
	}

	public static void Dbg(string m)
	{
		try
		{
			PromptDiag.Tee("DEBUG", m);
		}
		catch
		{
		}
		if (Debug)
		{
			Write("DEBUG", m);
		}
	}

	public static void Error(string m)
	{
		Write("ERROR", m);
	}

	private static void Write(string level, string m)
	{
		try
		{
			if (FilePath == null)
			{
				return;
			}
			if (_lines > 60000)
			{
				// Stability 14 Dec: say once that the log is full instead of going silent.
				if (_lines != 60001)
				{
					return;
				}
				level = "WARN ";
				m = "[LOGCAP] log line limit reached for this session - further lines are dropped until the game restarts";
			}
			_lines++;
			string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + level + "] " + m + Environment.NewLine;
			lock (_buf)
			{
				_buf.Append(line);
				if (_timer == null)
				{
					_timer = new Timer(delegate
					{
						FlushNow();
					}, null, 500, 500);
					try
					{
						AppDomain.CurrentDomain.DomainUnload += delegate
						{
							FlushNow();
						};
					}
					catch
					{
					}
					try
					{
						AppDomain.CurrentDomain.ProcessExit += delegate
						{
							FlushNow();
						};
					}
					catch
					{
					}
				}
			}
			if (level == "ERROR")
			{
				FlushNow();
			}
		}
		catch
		{
		}
	}

	public static void FlushNow()
	{
		string text;
		lock (_buf)
		{
			if (_buf.Length == 0)
			{
				return;
			}
			text = _buf.ToString();
			_buf.Clear();
		}
		lock (_io)
		{
			try
			{
				File.AppendAllText(FilePath, text);
			}
			catch
			{
			}
		}
	}

	public static void Reset()
	{
		try
		{
			if (FilePath != null && File.Exists(FilePath) && new FileInfo(FilePath).Length > 524288)
			{
				File.Copy(FilePath, FilePath + ".old", overwrite: true);
				File.WriteAllText(FilePath, "");
			}
		}
		catch
		{
		}
	}
}

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace DownedMod;

internal static class Log
{
	public static string FilePath;

	public static bool Debug;

	private static int _lines;

	private static int _errLines;

	private static bool _fellBack;

	private static readonly StringBuilder _buf = new StringBuilder();

	private static readonly object _io = new object();

	private static Timer _timer;

	public static void Info(string m)
	{
		Write("INFO ", m, error: false);
	}

	public static void Dbg(string m)
	{
		if (Debug)
		{
			Write("DEBUG", m, error: false);
		}
	}

	public static void Error(string m)
	{
		Write("ERROR", m, error: true);
	}

	private static void Write(string level, string m, bool error)
	{
		if (error)
		{
			if (_errLines++ > 3000)
			{
				return;
			}
		}
		else if (_lines++ > 60000)
		{
			// Stability 14 Dec: a log never goes silent without saying so (Wounds.log stopped at 02:29 on 14 Dec and nobody knew).
			if (_lines == 60002)
			{
				m = "[LOGCAP] log line limit reached for this session - further lines are dropped until the game restarts";
				level = "WARN ";
			}
			else
			{
				return;
			}
		}
		string value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " [" + level + "] " + m + Environment.NewLine;
		if (FilePath == null)
		{
			FilePath = Candidates()[0];
		}
		lock (_buf)
		{
			_buf.Append(value);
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
		if (error)
		{
			FlushNow();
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
			WriteFile(text);
		}
	}

	private static void WriteFile(string text)
	{
		try
		{
			File.AppendAllText(FilePath, text);
			return;
		}
		catch
		{
		}
		if (_fellBack)
		{
			return;
		}
		_fellBack = true;
		string filePath = FilePath;
		string[] array = Candidates();
		foreach (string text2 in array)
		{
			if (!string.Equals(text2, filePath, StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					File.AppendAllText(text2, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " [INFO ] could not write " + filePath + ", logging here instead" + Environment.NewLine + text);
					FilePath = text2;
					break;
				}
				catch
				{
				}
			}
		}
	}

	public static string GameDir()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
			if (!string.IsNullOrEmpty(directoryName))
			{
				return directoryName;
			}
		}
		catch
		{
		}
		try
		{
			return AppDomain.CurrentDomain.BaseDirectory;
		}
		catch
		{
		}
		return Directory.GetCurrentDirectory();
	}

	private static string[] Candidates()
	{
		string path = GameDir();
		return new string[3]
		{
			Path.Combine(path, "scripts", "Downed.log"),
			Path.Combine(path, "Downed.log"),
			Path.Combine(Path.GetTempPath(), "Downed.log")
		};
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

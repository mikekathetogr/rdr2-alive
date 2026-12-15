using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace StrictLaw.Game;

internal static class Log
{
	public static string FilePath;

	private static int _n;

	private static readonly StringBuilder _buf = new StringBuilder();

	private static Timer _t;

	private static readonly object _io = new object();

	public static void Info(string m)
	{
		W("INFO ", m);
	}

	public static void Error(string m)
	{
		W("ERROR", m);
		Flush();
	}

	public static void Line(string lv, string m)
	{
		if (lv == "ERROR")
		{
			Error(m);
		}
		else
		{
			Info(m);
		}
	}

	private static void W(string lv, string m)
	{
		if (_n++ > 5000)
		{
			return;
		}
		lock (_buf)
		{
			_buf.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(" [").Append(lv)
				.Append("] ")
				.Append(m)
				.Append(Environment.NewLine);
			if (_t != null)
			{
				return;
			}
			_t = new Timer(delegate
			{
				Flush();
			}, null, 1000, 1000);
			try
			{
				AppDomain.CurrentDomain.DomainUnload += delegate
				{
					Flush();
				};
			}
			catch
			{
			}
		}
	}

	public static void Flush()
	{
		string contents;
		lock (_buf)
		{
			if (_buf.Length == 0)
			{
				return;
			}
			contents = _buf.ToString();
			_buf.Clear();
		}
		lock (_io)
		{
			try
			{
				File.AppendAllText(FilePath ?? Path.Combine(Path.GetTempPath(), "StrictLaw.log"), contents);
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
			if (FilePath != null && File.Exists(FilePath) && new FileInfo(FilePath).Length > 2000000)
			{
				File.Delete(FilePath);
			}
		}
		catch
		{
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
		return AppDomain.CurrentDomain.BaseDirectory;
	}
}

using System;
using System.IO;
using System.Text;

namespace HonorMod;

internal static class Log
{
	public static string FilePath;

	public static bool Verbose;

	private static readonly StringBuilder Buf = new StringBuilder();

	private static readonly object Io = new object();

	private static int _nextFlush;

	public static void Info(string m)
	{
		Write("INFO ", m);
	}

	public static void Error(string m)
	{
		Write("ERROR", m);
		FlushNow();
	}

	public static void Dbg(string m)
	{
		if (Verbose)
		{
			Write("DEBUG", m);
		}
	}

	private static void Write(string level, string m)
	{
		try
		{
			if (FilePath == null)
			{
				return;
			}
			string value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + level + "] " + m + Environment.NewLine;
			lock (Buf)
			{
				Buf.Append(value);
			}
		}
		catch
		{
		}
	}

	public static void FlushIfDue(int now)
	{
		if (now >= _nextFlush)
		{
			_nextFlush = now + 2000;
			FlushNow();
		}
	}

	public static void FlushNow()
	{
		string contents;
		lock (Buf)
		{
			if (Buf.Length == 0)
			{
				return;
			}
			contents = Buf.ToString();
			Buf.Clear();
		}
		lock (Io)
		{
			try
			{
				if (FilePath != null)
				{
					File.AppendAllText(FilePath, contents);
				}
			}
			catch
			{
			}
		}
	}
}

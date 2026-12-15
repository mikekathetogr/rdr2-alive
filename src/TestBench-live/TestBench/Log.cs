using System;
using System.IO;

namespace TestBench;

internal static class Log
{
	public static string FilePath;

	public static void Info(string s)
	{
		Write("INFO ", s);
	}

	public static void Error(string s)
	{
		Write("ERROR", s);
	}

	private static void Write(string lvl, string s)
	{
		try
		{
			if (FilePath != null)
			{
				File.AppendAllText(FilePath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + lvl + "] " + s + Environment.NewLine);
			}
		}
		catch
		{
		}
	}
}

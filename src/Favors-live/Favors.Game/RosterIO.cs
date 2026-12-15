using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using Favors.Core;

namespace Favors.Game;

internal static class RosterIO
{
	private static string _lastGoodSig;

	public static string Dir()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE");
	}

	public static string ReadShared(string path)
	{
		string[] array = new string[2]
		{
			path,
			path + ".bak"
		};
		foreach (string path2 in array)
		{
			try
			{
				if (!File.Exists(path2))
				{
					continue;
				}
				using FileStream stream = new FileStream(path2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
				string text = streamReader.ReadToEnd();
				if (text != null && text.Length > 2)
				{
					return text;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public static RosterSnap Load()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		string text = Dir();
		string text2 = ReadShared(Path.Combine(text, "world.json"));
		string text3 = ReadShared(Path.Combine(text, "nemeses.json"));
		if (text2 == null && text3 == null)
		{
			return new RosterSnap
			{
				Why = "no Nemesis save in " + text
			};
		}
		RosterSnap result = NemesisRoster.Read(text2, text3);
		stopwatch.Stop();
		try
		{
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			StallWatch.RosterReads++;
			StallWatch.RosterReadMs += elapsedMilliseconds;
			if (elapsedMilliseconds > StallWatch.RosterReadMaxMs)
			{
				StallWatch.RosterReadMaxMs = elapsedMilliseconds;
			}
			if (PerfRules.StallLog)
			{
				Log.Info(PerfRules.ReadLine(stopwatch.Elapsed.TotalMilliseconds, text2?.Length ?? 0, text3?.Length ?? 0, !Thread.CurrentThread.IsThreadPoolThread));
			}
		}
		catch
		{
		}
		return result;
	}

	public static string Sig()
	{
		try
		{
			string path = Dir();
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = new string[2] { "world.json", "nemeses.json" };
			foreach (string path2 in array)
			{
				FileInfo fileInfo = new FileInfo(Path.Combine(path, path2));
				stringBuilder.Append(PerfRules.FileSig(fileInfo.Exists, fileInfo.Exists ? fileInfo.Length : 0, fileInfo.Exists ? fileInfo.LastWriteTimeUtc.Ticks : 0)).Append('|');
			}
			return stringBuilder.ToString();
		}
		catch
		{
			return null;
		}
	}

	public static void LoadBackground(Action<RosterSnap> done, bool force = false)
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			RosterSnap rosterSnap;
			try
			{
				string text = (PerfRules.RosterOnChange ? Sig() : null);
				if (!PerfRules.NeedRead(PerfRules.RosterOnChange, force, _lastGoodSig, text))
				{
					StallWatch.RosterSkips++;
					done?.Invoke(null);
					return;
				}
				rosterSnap = Load();
				if (rosterSnap != null && rosterSnap.Loaded)
				{
					_lastGoodSig = text;
				}
			}
			catch (Exception ex)
			{
				rosterSnap = new RosterSnap
				{
					Why = ex.GetType().Name + ": " + ex.Message
				};
			}
			try
			{
				done?.Invoke(rosterSnap);
			}
			catch
			{
			}
		});
	}
}

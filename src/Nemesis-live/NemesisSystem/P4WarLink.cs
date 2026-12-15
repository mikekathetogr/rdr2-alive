using System;
using System.Diagnostics;
using System.IO;

namespace NemesisSystem;

internal static class P4WarLink
{
	internal static string LastSource = "none";

	internal static string LastWhy = "";

	internal static string LastText = "";

	internal static int LastWar = -1;

	internal static float LastMult;

	private static bool _saidMirror;

	private static string _mirrorPath;

	private static int _mirrorAt = -1000000;

	private static string _mirrorText = "";

	private static DateTime _mirrorStamp = DateTime.MinValue;

	private static string MirrorPath()
	{
		if (_mirrorPath != null)
		{
			return _mirrorPath;
		}
		string[] array = new string[3];
		try
		{
			string location = typeof(P4WarLink).Assembly.Location;
			if (!string.IsNullOrEmpty(location))
			{
				array[0] = Path.GetDirectoryName(location);
			}
		}
		catch
		{
		}
		try
		{
			array[1] = AppDomain.CurrentDomain.BaseDirectory;
		}
		catch
		{
		}
		try
		{
			array[2] = Path.Combine(Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName), "scripts");
		}
		catch
		{
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (string.IsNullOrEmpty(array[i]))
			{
				continue;
			}
			try
			{
				string text = Path.Combine(array[i], "GangWar2.warstate.json");
				if (File.Exists(text))
				{
					_mirrorPath = text;
					return text;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static string ReadMirror()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _mirrorAt < 5000)
		{
			return _mirrorText;
		}
		_mirrorAt = tickCount;
		try
		{
			string text = MirrorPath();
			if (text == null || !File.Exists(text))
			{
				_mirrorText = "";
				return "";
			}
			DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(text);
			if (lastWriteTimeUtc != _mirrorStamp)
			{
				_mirrorStamp = lastWriteTimeUtc;
				_mirrorText = P4WarLinkRules.MirrorLines(File.ReadAllText(text));
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("warlink mirror", ex);
		}
		return _mirrorText;
	}

	internal static string Text(bool mirror, out string source, out object oldFormat)
	{
		source = "none";
		oldFormat = null;
		object obj = null;
		try
		{
			obj = AppDomain.CurrentDomain.GetData("GangWar2.v1.WarState");
		}
		catch
		{
		}
		if (obj != null)
		{
			if (obj is Func<string> func)
			{
				source = "bus";
				string text = null;
				try
				{
					text = func();
				}
				catch (Exception ex)
				{
					P4Log.Err("warlink bus", ex);
					source = "bus-error";
				}
				return text ?? "";
			}
			oldFormat = obj;
			source = "old-bus";
			return "";
		}
		if (!mirror)
		{
			return "";
		}
		string result = ReadMirror();
		source = "mirror";
		if (!_saidMirror)
		{
			_saidMirror = true;
			P4Log.Line("[WARLINK] GangWar2 bus key absent - reading the mirror file " + (MirrorPath() ?? "(not found yet)"));
		}
		return result;
	}

	internal static int WarOf(string gang, bool mirror, bool multFromGangWar2, out float mult)
	{
		mult = 0f;
		string source;
		object oldFormat;
		string text = Text(mirror, out source, out oldFormat);
		int num;
		string why;
		if (oldFormat != null)
		{
			num = -1;
			if (oldFormat is Func<string, string> func)
			{
				num = P4ThreatRules.ParseWar(func(gang), gang);
			}
			else if (oldFormat is string text2)
			{
				num = ((text2.IndexOf("WS|", StringComparison.Ordinal) < 0) ? P4ThreatRules.ParseWar(text2, gang) : P4WarLinkRules.WarFromText(text2, gang, multFromGangWar2, out mult, out why));
			}
			why = "old-format bus";
		}
		else
		{
			num = P4WarLinkRules.WarFromText(text, gang, multFromGangWar2, out mult, out why);
		}
		LastSource = source;
		LastWhy = why;
		LastText = text ?? "";
		LastWar = num;
		LastMult = mult;
		return num;
	}
}

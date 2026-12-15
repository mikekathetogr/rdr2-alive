using System;
using System.IO;

namespace NemesisSystem;

internal static class P4MenuCards
{
	private static bool _on = true;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static bool _was;

	internal static bool Hide()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 20000)
		{
			_at = tickCount;
			try
			{
				if (_path == null)
				{
					_path = Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), Path.Combine("enRAGE", "nemesis_phase4.ini"));
				}
				if (File.Exists(_path))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_path);
					if (lastWriteTimeUtc != _stamp)
					{
						_stamp = lastWriteTimeUtc;
						_on = P4MenuCardsRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[NAMECARDS] settings read from nemesis_phase4.ini: hide under an Outfit menu " + (_on ? "on" : "OFF"));
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_on = true;
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("namecards ini", ex);
			}
		}
		object busValue = null;
		try
		{
			busValue = AppDomain.CurrentDomain.GetData("OutfitMod.v1.MenuOpen");
		}
		catch
		{
		}
		bool flag = P4MenuCardsRules.Hide(_on, busValue);
		if (flag != _was)
		{
			_was = flag;
			P4Log.Line("[NAMECARDS] " + (flag ? "hidden: an Outfit menu is open" : "back: the Outfit menu closed"));
		}
		return flag;
	}
}

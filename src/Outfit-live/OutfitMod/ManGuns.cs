using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class ManGuns
{
	public struct Line
	{
		public string Label;

		public string Detail;
	}

	public static List<Line> Lines(IList<string> handed, bool stdKit, bool handGunsRule, int defAmmo, Func<string, int> live)
	{
		List<Line> L = new List<Line>();
		if (handed != null)
		{
			foreach (string e in handed)
			{
				string w = HandGuns.Name(e);
				if (!string.IsNullOrEmpty(w))
				{
					int saved = HandGuns.Ammo(e, defAmmo);
					int now = live?.Invoke(w) ?? (-1);
					L.Add(new Line
					{
						Label = DeathGuns.Pretty(w),
						Detail = ((now >= 0) ? (now + " rounds") : (saved + " rounds when he set out"))
					});
				}
			}
		}
		if (stdKit || !handGunsRule)
		{
			L.Add(new Line
			{
				Label = "Standard kit",
				Detail = "a sidearm and a long gun from the outfit"
			});
		}
		if (L.Count == 0)
		{
			L.Add(new Line
			{
				Label = "No guns",
				Detail = "hand him one (walk up with it, or from the chest)"
			});
		}
		return L;
	}

	public static string Summary(IList<string> handed, bool stdKit, bool handGunsRule)
	{
		int i = 0;
		if (handed != null)
		{
			foreach (string item in handed)
			{
				if (!string.IsNullOrEmpty(HandGuns.Name(item)))
				{
					i++;
				}
			}
		}
		if (i == 0)
		{
			if (!stdKit && handGunsRule)
			{
				return "no guns";
			}
			return "standard kit";
		}
		return i + ((i == 1) ? " gun" : " guns") + ((stdKit || !handGunsRule) ? " + standard kit" : "");
	}
}

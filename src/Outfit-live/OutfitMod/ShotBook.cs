using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal sealed class ShotBook
{
	public int GapMs = 20000;

	private int _last = -1;

	public int Incident;

	public int FirstPed;

	public int FirstAt;

	public int Shots;

	public string FirstKind = "";

	public string FirstName = "";

	private readonly Dictionary<int, int> _firstBy = new Dictionary<int, int>();

	public bool Observe(int ped, string kind, string name, int now)
	{
		int num;
		if (_last >= 0 && now - _last <= GapMs)
		{
			num = ((now < _last) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0079;
			}
		}
		else
		{
			num = 1;
		}
		Incident++;
		FirstPed = ped;
		FirstKind = kind ?? "";
		FirstName = name ?? "";
		FirstAt = now;
		Shots = 0;
		_firstBy.Clear();
		goto IL_0079;
		IL_0079:
		_last = now;
		Shots++;
		if (!_firstBy.ContainsKey(ped))
		{
			_firstBy[ped] = now;
		}
		return (byte)num != 0;
	}

	public bool Active(int now)
	{
		if (_last >= 0 && now >= _last)
		{
			return now - _last <= GapMs;
		}
		return false;
	}

	public int FirstShotOf(int ped)
	{
		if (!_firstBy.TryGetValue(ped, out var t))
		{
			return -1;
		}
		return t;
	}

	public string Opener(int now)
	{
		if (!Active(now))
		{
			return "";
		}
		return FirstKind;
	}

	public string Line(int now)
	{
		if (!Active(now))
		{
			return "no shots in the last " + GapMs / 1000 + "s (first shooter unknown)";
		}
		return "fight #" + Incident + ": first shot by " + FirstKind + ((FirstName.Length > 0) ? (" (" + FirstName + ")") : "") + " " + ((double)(now - FirstAt) / 1000.0).ToString("0.0", CultureInfo.InvariantCulture) + "s ago, " + Shots + " shot" + ((Shots == 1) ? "" : "s");
	}
}

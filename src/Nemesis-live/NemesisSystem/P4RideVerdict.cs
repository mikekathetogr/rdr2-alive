using System.Collections.Generic;
using System.Globalization;

namespace NemesisSystem;

internal sealed class P4RideVerdict
{
	public int Base;

	public int View;

	public int Roll;

	public int Score;

	public int Need;

	public int Chance;

	public bool Joins;

	public readonly List<string> BaseParts = new List<string>();

	public readonly List<string> ViewParts = new List<string>();

	public string Hint()
	{
		return "town & gang " + Signed(Base) + ", his view " + Signed(View) + ", his mood today -" + 15 + "..+" + 15 + " | needs " + Need + " | " + Chance + "% chance";
	}

	public string Result()
	{
		return "score " + Score + " vs " + Need + " (town & gang " + Signed(Base) + ", his view " + Signed(View) + ", mood " + Signed(Roll) + ")";
	}

	public string Full()
	{
		return Result() + " | town & gang: " + ((BaseParts.Count == 0) ? "-" : string.Join(", ", BaseParts)) + " | his view: " + ((ViewParts.Count == 0) ? "-" : string.Join(", ", ViewParts));
	}

	public static string Signed(int v)
	{
		if (v <= 0)
		{
			return v.ToString(CultureInfo.InvariantCulture);
		}
		return "+" + v;
	}
}

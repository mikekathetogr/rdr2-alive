using System.Collections.Generic;

namespace TestBench;

public static class RiderNames
{
	public static bool Enabled = true;

	public static readonly string[] Pool = new string[12]
	{
		"Silas", "Ezra", "Wade", "Mose", "Abel", "Clay", "Hollis", "Jed", "Amos", "Cyrus",
		"Eli", "Roy"
	};

	private static readonly Dictionary<int, string> _byPed = new Dictionary<int, string>();

	private static int _next;

	public static string First(int ped)
	{
		if (_byPed.TryGetValue(ped, out var value))
		{
			return value;
		}
		value = Pool[_next % Pool.Length];
		_next++;
		_byPed[ped] = value;
		if (_byPed.Count > 200)
		{
			_byPed.Clear();
			_byPed[ped] = value;
		}
		return value;
	}

	public static string Decorate(int ped, string role, bool enabled)
	{
		string text = (string.IsNullOrEmpty(role) ? "Test rider" : role);
		if (!enabled)
		{
			return text;
		}
		return First(ped) + " (" + text + ")";
	}

	public static string Who(int ped, bool enabled)
	{
		if (!enabled || !_byPed.TryGetValue(ped, out var value))
		{
			return "Your test rider";
		}
		return value + " (your test rider)";
	}

	public static void Reset()
	{
		_byPed.Clear();
		_next = 0;
	}
}

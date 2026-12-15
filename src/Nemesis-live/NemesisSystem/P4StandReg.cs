using System.Collections.Generic;

namespace NemesisSystem;

internal static class P4StandReg
{
	private static readonly Dictionary<int, string> _future = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> _made = new Dictionary<int, string>();

	internal static string Future(int handle, string candidate)
	{
		if (_future.TryGetValue(handle, out var value))
		{
			return value;
		}
		if (_future.Count > 200)
		{
			_future.Clear();
		}
		_future[handle] = candidate;
		return candidate;
	}

	internal static string MadeId(int handle)
	{
		if (!_made.TryGetValue(handle, out var value))
		{
			return null;
		}
		return value;
	}

	internal static void Made(int handle, string id)
	{
		if (_made.Count > 200)
		{
			_made.Clear();
		}
		_made[handle] = id;
	}

	internal static void Reset()
	{
		_future.Clear();
		_made.Clear();
	}
}

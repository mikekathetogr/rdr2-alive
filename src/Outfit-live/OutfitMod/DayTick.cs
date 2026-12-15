using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class DayTick
{
	public static string Run(long dayKey, IList<(string name, Action step)> steps, Action<string> logError, out int failed)
	{
		failed = 0;
		List<string> parts = new List<string>();
		foreach (var s in steps)
		{
			try
			{
				s.step?.Invoke();
				parts.Add(s.name + " ok");
			}
			catch (Exception ex)
			{
				failed++;
				parts.Add(s.name + " FAILED");
				try
				{
					logError?.Invoke("day tick " + dayKey + ": " + s.name + " failed: " + ex.Message);
				}
				catch
				{
				}
			}
		}
		return "DAY_TICK " + dayKey + ": " + string.Join(", ", parts) + ((failed > 0) ? (" (" + failed + " failed, the rest ran)") : "");
	}

	public static bool ShouldRun(long dayKey, long lastRanKey)
	{
		if (dayKey > 0)
		{
			return dayKey != lastRanKey;
		}
		return false;
	}
}

using System.Collections.Generic;

namespace WoundsMod;

public static class BlowLedger
{
	public sealed class Seen
	{
		public uint Model;

		public int LastMs;
	}

	public const int KillMoveWindowMs = 1000;

	public static string ResetWhy(Seen s, uint model, int nowMs, int forgetMs)
	{
		if (s == null)
		{
			return null;
		}
		if (s.Model != 0 && model != 0 && s.Model != model)
		{
			return "handle reused (model 0x" + s.Model.ToString("X8") + " -> 0x" + model.ToString("X8") + ")";
		}
		if (forgetMs > 0 && s.LastMs != 0 && nowMs - s.LastMs > forgetMs)
		{
			return "no blow for " + (nowMs - s.LastMs) / 1000 + " s (a new fight; forget after " + forgetMs / 1000 + " s)";
		}
		return null;
	}

	public static bool OncePerState(Dictionary<int, int> lastLogged, int key, int nowMs, int reminderMs)
	{
		if (lastLogged.TryGetValue(key, out var value) && (reminderMs <= 0 || nowMs - value < reminderMs) && nowMs >= value)
		{
			return false;
		}
		lastLogged[key] = nowMs;
		return true;
	}

	public static bool KillMoveSkipsBluntGuard(bool stamped, int stampMs, int nowMs)
	{
		if (stamped && nowMs >= stampMs)
		{
			return nowMs - stampMs < 1000;
		}
		return false;
	}
}

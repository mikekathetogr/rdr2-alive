namespace OutfitMod;

internal sealed class LawCullGate
{
	private int _overSince;

	private int _lastCullAt;

	private int _okSince;

	private int _pausedUntil;

	private int _streak;

	private int _lastHoldLog;

	public int Streak => _streak;

	public bool Paused(int now)
	{
		if (_pausedUntil != 0)
		{
			return now - _pausedUntil < 0;
		}
		return false;
	}

	public void Under(int now)
	{
		_overSince = 0;
		if (_okSince == 0)
		{
			_okSince = ((now == 0) ? 1 : now);
		}
		if (now - _okSince >= Bug90Perf.CullMinIntervalMs)
		{
			_streak = 0;
		}
	}

	public bool Allow(int now, out string why)
	{
		why = null;
		if (!Bug90Perf.CullGateOn)
		{
			return true;
		}
		_okSince = 0;
		if (_overSince == 0)
		{
			_overSince = ((now == 0) ? 1 : now);
		}
		if (Paused(now))
		{
			why = "loop pause";
			return false;
		}
		if (now - _overSince < Bug90Perf.CullSettleMs)
		{
			why = "settling";
			return false;
		}
		if (_lastCullAt != 0 && now - _lastCullAt < Bug90Perf.CullMinIntervalMs)
		{
			why = "min interval";
			return false;
		}
		if (_streak >= Bug90Perf.CullLoopMax)
		{
			_pausedUntil = now + Bug90Perf.CullLoopPauseMs;
			_streak = 0;
			why = "loop detected";
			return false;
		}
		return true;
	}

	public void Culled(int now)
	{
		_streak = ((_lastCullAt == 0 || now - _lastCullAt >= Bug90Perf.CullMinIntervalMs * 2 + Bug90Perf.CullSettleMs) ? 1 : (_streak + 1));
		_lastCullAt = ((now == 0) ? 1 : now);
		_overSince = 0;
	}

	public bool ShouldLogHold(int now)
	{
		if (_lastHoldLog != 0 && now - _lastHoldLog < 30000)
		{
			return false;
		}
		_lastHoldLog = ((now == 0) ? 1 : now);
		return true;
	}
}

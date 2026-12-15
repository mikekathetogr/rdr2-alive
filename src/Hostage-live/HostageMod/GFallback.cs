namespace HostageMod;

internal sealed class GFallback
{
	private bool _counting;

	private int _inactiveSince;

	private bool _on;

	public bool On => _on;

	public bool JustOn { get; private set; }

	public bool JustOff { get; private set; }

	public bool Tick(bool cfgOn, bool shown, bool nativeActive, bool refereeAllows, int now, int delayMs)
	{
		bool was = _on;
		if (!cfgOn || !shown || !refereeAllows || nativeActive)
		{
			_counting = false;
			_on = false;
		}
		else
		{
			if (!_counting)
			{
				_counting = true;
				_inactiveSince = now;
			}
			_on = now - _inactiveSince >= ((delayMs >= 0) ? delayMs : 0);
		}
		JustOn = _on && !was;
		JustOff = !_on && was;
		return _on;
	}

	public void Reset()
	{
		JustOff = _on;
		JustOn = false;
		_counting = false;
		_on = false;
	}
}

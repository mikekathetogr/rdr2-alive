using System;

namespace WoundsMod;

public sealed class ShopControlGate
{
	private int _offSince = -1;

	private int _onAt = -100000;

	public bool EverOn;

	public int OnSamples;

	public int OffSamples;

	public void Note(int now, bool controlOn)
	{
		if (controlOn)
		{
			OnSamples++;
			EverOn = true;
			_onAt = now;
			_offSince = -1;
		}
		else
		{
			OffSamples++;
			if (_offSince < 0)
			{
				_offSince = now;
			}
		}
	}

	public bool DeadNative(int minOffSamples)
	{
		if (!EverOn)
		{
			return OffSamples >= Math.Max(1, minOffSamples);
		}
		return false;
	}

	public int OffForMs(int now)
	{
		if (_offSince >= 0)
		{
			return now - _offSince;
		}
		return 0;
	}

	public int LastOnAgoMs(int now)
	{
		if (!EverOn)
		{
			return -1;
		}
		return now - _onAt;
	}

	public bool Proven(int now, int proofMs)
	{
		if (EverOn)
		{
			return now - _onAt <= proofMs;
		}
		return false;
	}

	public string Why(int now, bool enabled, bool pause, int debounceMs, int proofMs, bool needProof, out string note)
	{
		note = null;
		if (!enabled)
		{
			return null;
		}
		if (pause)
		{
			return "a vanilla menu is open (pause / frontend)";
		}
		if (_offSince < 0)
		{
			return null;
		}
		int num = OffForMs(now);
		if (num < Math.Max(0, debounceMs))
		{
			return null;
		}
		if (needProof && !Proven(now, proofMs))
		{
			note = (EverOn ? ("control read off, and it has not read on for " + LastOnAgoMs(now) / 1000 + " s - not trusted as a vanilla catalogue") : "control reads off at every sample (never on this session) - the native is not trusted as a vanilla catalogue");
			return null;
		}
		return "the game has your controls (shop catalogue / scene open) for " + num + " ms";
	}
}

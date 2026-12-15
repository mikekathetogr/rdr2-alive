using System;

namespace OutfitMod;

internal sealed class ShopUiGate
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
			return "a vanilla menu is open";
		}
		if (_offSince < 0)
		{
			return null;
		}
		int off = OffForMs(now);
		if (off < Math.Max(0, debounceMs))
		{
			return null;
		}
		if (needProof && !Proven(now, proofMs))
		{
			note = (EverOn ? ("control read off for " + off + " ms but it has not read on for " + LastOnAgoMs(now) + " ms - not trusted as a vanilla menu") : "control reads off at every sample (never on this session) - the native is not trusted as a vanilla menu");
			return null;
		}
		return "the game has your controls (shop / scene open) for " + off + " ms";
	}

	public static bool KeyAccept(bool latchOn, bool atCounter, bool selfOn, bool busy)
	{
		if (!busy)
		{
			if (!selfOn)
			{
				return latchOn && atCounter;
			}
			return true;
		}
		return false;
	}

	public static bool PendFresh(int now, int pendAt, int pendMs)
	{
		if (pendAt >= 0 && now - pendAt >= 0)
		{
			return now - pendAt <= Math.Max(0, pendMs);
		}
		return false;
	}

	public static float Radius(float shopkeeperRadius, bool hub, float hubRadius)
	{
		float best = ((shopkeeperRadius > 0.5f) ? shopkeeperRadius : 2.5f);
		if (hub && hubRadius > best)
		{
			best = hubRadius;
		}
		return best;
	}

	public static float KeepRadius(bool match, float shopkeeperRadius, bool hub, float hubRadius)
	{
		if (!match)
		{
			if (!(shopkeeperRadius > 0.5f))
			{
				return 2.5f;
			}
			return shopkeeperRadius;
		}
		return Radius(shopkeeperRadius, hub, hubRadius);
	}
}

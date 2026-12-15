using System;

namespace WoundsMod;

internal sealed class HTargetPick
{
	public bool AnyPed = true;

	public float Range = 2.8f;

	public float AnyRange = 3f;

	public int ScanMs = 600;

	public Func<bool> Aiming;

	public Func<int> AimedOrLocked;

	public Func<int> TrackedHurtPick;

	public Func<float, Func<int, bool>, int> Nearest;

	public Func<int, bool> Exists;

	public Func<int, bool> IsDead;

	public Func<int, bool> DownOrOut;

	public Func<int, bool> Restrained;

	public Func<int, bool> Tracked;

	public Func<int, bool> ExamOk;

	public Func<int, float> Dist;

	private int _nearHurt;

	private int _nearAny;

	private int _nextHurt;

	private int _nextAny;

	private bool _primed;

	public string LastWhy = "";

	public int Pick(int now)
	{
		if (!_primed)
		{
			_primed = true;
			_nextHurt = now;
			_nextAny = now;
		}
		if (Aiming())
		{
			if (!AnyPed)
			{
				LastWhy = "aiming";
				return 0;
			}
			int num = AimedOrLocked();
			if (Ok(num, AnyRange))
			{
				LastWhy = "aimed";
				return num;
			}
			LastWhy = "aiming at nobody near";
			return 0;
		}
		int num2 = TrackedHurtPick();
		if (num2 != 0)
		{
			LastWhy = "hurt (tracked)";
			return num2;
		}
		if (now - _nextHurt >= 0)
		{
			_nextHurt = now + ScanMs;
			_nearHurt = Nearest(Range, (int p) => !Tracked(p) && (IsDead(p) || DownOrOut(p) || Restrained(p)) && ExamOk(p));
		}
		if (_nearHurt != 0 && (!Exists(_nearHurt) || Dist(_nearHurt) > Range))
		{
			_nearHurt = 0;
		}
		if (_nearHurt != 0)
		{
			LastWhy = "hurt (scan)";
			return _nearHurt;
		}
		if (!AnyPed)
		{
			LastWhy = "nobody hurt";
			return 0;
		}
		int num3 = AimedOrLocked();
		if (Ok(num3, AnyRange))
		{
			LastWhy = "locked on";
			return num3;
		}
		if (now - _nextAny >= 0)
		{
			_nextAny = now + ScanMs;
			_nearAny = Nearest(AnyRange, (int p) => !IsDead(p) && ExamOk(p));
		}
		if (_nearAny != 0 && (!Exists(_nearAny) || IsDead(_nearAny) || Dist(_nearAny) > AnyRange))
		{
			_nearAny = 0;
		}
		LastWhy = ((_nearAny != 0) ? "nearest man" : "nobody near");
		return _nearAny;
	}

	private bool Ok(int p, float r)
	{
		if (p != 0 && Exists(p) && Dist(p) <= r)
		{
			return ExamOk(p);
		}
		return false;
	}
}

using System;
using System.Collections.Generic;

namespace Honor.Core;

public sealed class HonorGuard
{
	public int LastRaw;

	public bool Seen;

	public int HoldUntil;

	public int HeldRaw;

	public int Restores;

	public string LastWhy = "";

	public int LastRestoreFrom;

	public int LastRestoreTo;

	public int LastRestoreAt;

	public readonly List<VictimNote> Victims = new List<VictimNote>();

	public int WindowMs = 2500;

	public int HoldMs = 800;

	public bool Enabled = true;

	public bool NoLossVsGang = true;

	public bool NoLossVsSurrendered = true;

	public void Load(HonorConfig cfg)
	{
		if (cfg != null)
		{
			Enabled = cfg.Enabled;
			NoLossVsGang = cfg.NoLossVsGang;
			NoLossVsSurrendered = cfg.NoLossVsSurrendered;
			WindowMs = cfg.WindowMs;
			HoldMs = cfg.HoldMs;
		}
	}

	public void NoteVictim(int now, int ped, bool qualify, string why)
	{
		for (int i = 0; i < Victims.Count; i++)
		{
			if (Victims[i].Ped == ped)
			{
				Victims[i].At = now;
				Victims[i].Qualify = qualify;
				Victims[i].Why = why ?? "";
				return;
			}
		}
		Victims.Add(new VictimNote
		{
			At = now,
			Ped = ped,
			Qualify = qualify,
			Why = (why ?? "")
		});
		if (Victims.Count > 32)
		{
			Victims.RemoveRange(0, Victims.Count - 24);
		}
	}

	public bool HasQualified(int now, out string why)
	{
		why = "";
		Expire(now);
		for (int num = Victims.Count - 1; num >= 0; num--)
		{
			if (Victims[num].Qualify)
			{
				why = Victims[num].Why;
				return true;
			}
		}
		return false;
	}

	public void Expire(int now)
	{
		int num = Math.Max(200, WindowMs);
		for (int num2 = Victims.Count - 1; num2 >= 0; num2--)
		{
			if (now - Victims[num2].At > num || Victims[num2].At > now)
			{
				Victims.RemoveAt(num2);
			}
		}
	}

	public HonorDecision OnRead(int now, int raw, out int restoreTo)
	{
		restoreTo = LastRaw;
		if (!Seen)
		{
			LastRaw = raw;
			Seen = true;
			return HonorDecision.Keep;
		}
		if (Enabled && HoldUntil != 0 && now < HoldUntil && raw < HeldRaw)
		{
			restoreTo = HeldRaw;
			LastRaw = HeldRaw;
			return HonorDecision.Hold;
		}
		if (raw < LastRaw)
		{
			if (Enabled && HasQualified(now, out var why))
			{
				restoreTo = LastRaw;
				HeldRaw = LastRaw;
				HoldUntil = now + Math.Max(0, HoldMs);
				Restores++;
				LastWhy = why;
				LastRestoreFrom = raw;
				LastRestoreTo = LastRaw;
				LastRestoreAt = now;
				return HonorDecision.Restore;
			}
			LastRaw = raw;
			HoldUntil = 0;
			return HonorDecision.AcceptLoss;
		}
		if (raw > LastRaw)
		{
			LastRaw = raw;
			HoldUntil = 0;
			return HonorDecision.AcceptGain;
		}
		return HonorDecision.Keep;
	}
}

namespace OutfitMod;

internal sealed class CmdState
{
	public enum KeyResult
	{
		Ignored,
		Closed,
		Order,
		Armed,
		Fired,
		Cancelled,
		NoTarget
	}

	public int OpenedAt;

	public int LastInput;

	public int ArmedTarget;

	public int ArmedUntil;

	public string ArmedName;

	public bool AutoClose = true;

	public bool RowNineStay;

	public int ConfirmWindowMs = 3000;

	public int IdleMs = 60000;

	public string LastCloseWhy;

	public bool Open { get; private set; }

	public bool Armed(int now)
	{
		if (ArmedTarget != 0)
		{
			return ArmedUntil - now > 0;
		}
		return false;
	}

	public void OpenNow(int now)
	{
		Open = true;
		OpenedAt = now;
		LastInput = now;
		Disarm();
		LastCloseWhy = null;
	}

	public void Close(string why)
	{
		if (Open)
		{
			Open = false;
			Disarm();
			LastCloseWhy = why;
		}
	}

	public void Disarm()
	{
		ArmedTarget = 0;
		ArmedUntil = 0;
		ArmedName = null;
	}

	public void Toggle(int now, string why = "F3")
	{
		if (Open)
		{
			Close(why);
		}
		else
		{
			OpenNow(now);
		}
	}

	public string Tick(int now, out bool shotExpired)
	{
		shotExpired = false;
		if (!Open)
		{
			return null;
		}
		if (ArmedTarget != 0 && ArmedUntil - now <= 0)
		{
			Disarm();
			shotExpired = true;
			LastInput = now;
		}
		if (now - LastInput > IdleMs)
		{
			Close("idle");
			return "idle";
		}
		return null;
	}

	public KeyResult Key(int now, int digit, bool esc, bool enter, int target, string targetName, out CmdOrder order, out int fireTarget)
	{
		order = CmdOrder.None;
		fireTarget = 0;
		if (!Open)
		{
			return KeyResult.Ignored;
		}
		LastInput = now;
		bool armed = Armed(now);
		if (esc)
		{
			if (armed)
			{
				Disarm();
				return KeyResult.Cancelled;
			}
			Close("Esc");
			return KeyResult.Closed;
		}
		CmdOrder o = ((digit >= 0) ? CmdKeys.FromDigit(digit) : CmdOrder.None);
		if ((enter && armed) || (o == CmdOrder.ShootTarget && armed))
		{
			fireTarget = ArmedTarget;
			order = CmdOrder.ShootTarget;
			Disarm();
			if (AutoClose)
			{
				Close("order shoot_target");
			}
			return KeyResult.Fired;
		}
		switch (o)
		{
		case CmdOrder.ShootTarget:
			if (target == 0)
			{
				return KeyResult.NoTarget;
			}
			ArmedTarget = target;
			ArmedName = targetName;
			ArmedUntil = now + ConfirmWindowMs;
			return KeyResult.Armed;
		case CmdOrder.None:
			return KeyResult.Ignored;
		default:
			if (armed)
			{
				Disarm();
			}
			order = o;
			if (RowNine.ClosesMenu(AutoClose, RowNineStay, o))
			{
				Close("order " + CmdKeys.Token(o));
			}
			return KeyResult.Order;
		}
	}
}

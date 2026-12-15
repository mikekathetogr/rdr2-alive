using System;

namespace OutfitMod;

internal sealed class CrewHold
{
	public string Phase = "idle";

	public int Ped;

	public int WindFrom;

	public int HeldFrom;

	public int AimLostAt;

	public int MenuClosedAt;

	public string Order;

	public string Dest;

	public string Name;

	public string Toast;

	public string ReleaseWhy;

	public string Resume;

	public string Stance;

	public bool Mounted;

	public bool SawMenu;

	public bool WroteThis;

	public int Writes;

	public int Cycles;

	public static bool Awake(string wounds)
	{
		if (string.IsNullOrEmpty(wounds) || wounds == "awake")
		{
			return true;
		}
		string w = wounds.ToLowerInvariant();
		switch (w)
		{
		case "downed":
		case "writhing":
		case "ko":
		case "unconscious":
		case "dead":
		case "lfd":
			return false;
		default:
			if (w.IndexOf("down=1", StringComparison.Ordinal) >= 0 || w.IndexOf("ko=1", StringComparison.Ordinal) >= 0 || w.IndexOf("unconscious=1", StringComparison.Ordinal) >= 0 || w.IndexOf("cantstand=1", StringComparison.Ordinal) >= 0 || w.IndexOf("lfd=1", StringComparison.Ordinal) >= 0 || w.IndexOf("dead=1", StringComparison.Ordinal) >= 0)
			{
				return false;
			}
			if (w.IndexOf("writhing", StringComparison.Ordinal) >= 0)
			{
				return false;
			}
			if (!(w == "awake"))
			{
				return w.IndexOf("awake", StringComparison.Ordinal) >= 0;
			}
			return true;
		}
	}

	public static string SkipWhy(CrewHoldIn i)
	{
		if (i == null || i.Ped == 0)
		{
			return "no target";
		}
		if (!i.Crew)
		{
			return "not crew";
		}
		if (i.Hostage)
		{
			return "hostage";
		}
		if (!Awake(i.Wounds))
		{
			return "not awake";
		}
		return null;
	}

	public static string ResumeOf(string order, string dest)
	{
		if (order == "travel")
		{
			return "travel:" + dest;
		}
		return order ?? "";
	}

	public string ReportLine(int now)
	{
		if (Phase == "holding")
		{
			int s = Math.Max(0, (now - HeldFrom) / 1000);
			string o = ((Order == "travel") ? ("travel to " + Dest) : (Order ?? "?"));
			return "Crew hold: holding " + (Name ?? "a man") + " (" + o + (Mounted ? ", mounted" : "") + ") " + s + "s";
		}
		if (Phase == "winding")
		{
			return "Crew hold: winding on " + (Name ?? "a man");
		}
		if (Cycles > 0 && !string.IsNullOrEmpty(ReleaseWhy))
		{
			return "Crew hold: last release " + (Name ?? "a man") + " (" + ReleaseWhy + "), resumed " + (Resume ?? "?");
		}
		return "Crew hold: idle";
	}

	public void Tick(int now, CrewHoldIn i, CrewHoldCfg c)
	{
		WroteThis = false;
		Toast = null;
		if (c == null || !c.Enabled)
		{
			if (Phase == "holding" || Phase == "winding")
			{
				End(now, "off", Phase == "holding");
			}
			return;
		}
		if (Phase == "holding")
		{
			HoldTick(now, i, c);
			return;
		}
		bool canStart = SkipWhy(i) == null && i.Aimed && !i.Firing && !i.Combat && i.DistM <= c.RangeM;
		if (Phase == "winding")
		{
			if (!canStart || i.Ped != Ped)
			{
				Phase = "idle";
				Ped = 0;
			}
			else if (now - WindFrom >= c.AimDelayMs)
			{
				Begin(now, i);
			}
		}
		else if (canStart)
		{
			Phase = "winding";
			Ped = i.Ped;
			Name = i.Name;
			Order = i.Order;
			Dest = i.Dest;
			Mounted = i.Mounted;
			WindFrom = now;
		}
	}

	private void HoldTick(int now, CrewHoldIn i, CrewHoldCfg c)
	{
		if (i != null && i.Firing)
		{
			End(now, "fired", write: true);
			return;
		}
		if (i != null && i.Combat)
		{
			End(now, "combat", write: true);
			return;
		}
		if (i == null || i.Ped != Ped)
		{
			if (AimLostAt == 0)
			{
				AimLostAt = now;
			}
			if (now - AimLostAt >= c.AimOffMs)
			{
				End(now, "aim off", write: true);
			}
			return;
		}
		if (i.DistM > c.BreakM)
		{
			End(now, "too far", write: true);
			return;
		}
		if (now - HeldFrom >= c.MaxMs)
		{
			End(now, "max time", write: true);
			return;
		}
		if (i.MenuOpen)
		{
			SawMenu = true;
			MenuClosedAt = 0;
		}
		else if (SawMenu && MenuClosedAt == 0)
		{
			MenuClosedAt = now;
		}
		if (SawMenu && MenuClosedAt != 0 && now - MenuClosedAt >= c.AfterMenuMs)
		{
			End(now, "menu closed", write: true);
			return;
		}
		if (!i.Aimed)
		{
			if (AimLostAt == 0)
			{
				AimLostAt = now;
			}
			if (now - AimLostAt >= c.AimOffMs)
			{
				End(now, "aim off", write: true);
				return;
			}
		}
		else
		{
			AimLostAt = 0;
		}
		Mounted = i.Mounted || Mounted;
	}

	private void Begin(int now, CrewHoldIn i)
	{
		Phase = "holding";
		HeldFrom = now;
		Ped = i.Ped;
		Name = i.Name;
		Order = i.Order;
		Dest = i.Dest;
		Mounted = i.Mounted;
		Stance = (i.Mounted ? "rein-stay-mounted" : "stand-face");
		Toast = "Holding";
		WroteThis = true;
		Writes++;
		AimLostAt = 0;
		SawMenu = false;
		MenuClosedAt = 0;
		ReleaseWhy = null;
		Resume = null;
	}

	private void End(int now, string why, bool write)
	{
		ReleaseWhy = why;
		Resume = (write ? ResumeOf(Order, Dest) : null);
		if (write)
		{
			WroteThis = true;
			Writes++;
		}
		Phase = "idle";
		Cycles++;
		Stance = null;
	}
}

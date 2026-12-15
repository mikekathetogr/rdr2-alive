using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class CaptiveMenuModel
{
	public bool Open { get; private set; }

	public int Sel { get; private set; }

	public List<CaptiveRow> Rows { get; private set; } = new List<CaptiveRow>();


	public List<CaptiveRow> Main { get; private set; } = new List<CaptiveRow>();


	public bool InSub { get; private set; }

	public string SubTitle { get; private set; }

	public string ClosedWhy { get; private set; }

	public string LastMsg { get; private set; }

	public void OpenWith(List<CaptiveRow> rows)
	{
		Main = rows ?? new List<CaptiveRow>();
		Rows = Main;
		InSub = false;
		SubTitle = null;
		Open = true;
		ClosedWhy = null;
		LastMsg = null;
		Sel = 0;
		for (int i = 0; i < Rows.Count; i++)
		{
			if (Rows[i].On)
			{
				Sel = i;
				break;
			}
		}
	}

	public void Refresh(List<CaptiveRow> rows)
	{
		if (!Open || rows == null)
		{
			return;
		}
		if (InSub)
		{
			Main = rows;
			return;
		}
		string key = ((Sel >= 0 && Sel < Rows.Count) ? Rows[Sel].Key : null);
		Main = rows;
		Rows = rows;
		int i = ((key == null) ? (-1) : rows.FindIndex((CaptiveRow r) => r.Key == key));
		Sel = ((i >= 0) ? i : Math.Max(0, Math.Min(Sel, rows.Count - 1)));
	}

	public void Step(int d)
	{
		if (Open && Rows.Count != 0)
		{
			Sel = ((Sel + d) % Rows.Count + Rows.Count) % Rows.Count;
		}
	}

	public bool Pick(int digit)
	{
		if (!Open || digit < 1 || digit > Rows.Count)
		{
			return false;
		}
		Sel = digit - 1;
		return true;
	}

	public Action Confirm()
	{
		LastMsg = null;
		if (!Open || Sel < 0 || Sel >= Rows.Count)
		{
			return null;
		}
		CaptiveRow r = Rows[Sel];
		if (!r.On)
		{
			LastMsg = r.Label + ": " + (r.Why ?? "not now") + ".";
			return null;
		}
		if (r.Sub != null && !InSub)
		{
			List<CaptiveRow> s = r.Sub() ?? new List<CaptiveRow>();
			s.Add(CaptiveMenu.Row("back", "Back", null, on: true, null, null));
			Rows = s;
			InSub = true;
			SubTitle = r.Label;
			Sel = 0;
			return null;
		}
		if (InSub && r.Key == "back")
		{
			Back();
			return null;
		}
		Action act = r.Act;
		Close("did " + r.Key);
		return act;
	}

	public void Back()
	{
		if (!Open)
		{
			return;
		}
		if (InSub)
		{
			Rows = Main;
			InSub = false;
			SubTitle = null;
			int i = Rows.FindIndex((CaptiveRow x) => x.Key == "leads");
			Sel = ((i >= 0) ? i : 0);
		}
		else
		{
			Close("back");
		}
	}

	public void Close(string why)
	{
		if (Open)
		{
			Open = false;
			InSub = false;
			ClosedWhy = why;
			Rows = new List<CaptiveRow>();
			Main = Rows;
		}
	}

	public static string AutoClose(bool playerDead, bool down, bool pause, bool otherMenu, bool combat, bool mounted, bool captiveGone, float dist, float maxDist, int idleMs, int maxIdleMs)
	{
		if (playerDead)
		{
			return "you died";
		}
		if (down)
		{
			return "you are down";
		}
		if (captiveGone)
		{
			return "captive gone";
		}
		if (pause)
		{
			return "pause menu";
		}
		if (otherMenu)
		{
			return "another menu opened";
		}
		if (combat)
		{
			return "fight";
		}
		if (mounted)
		{
			return "on a horse";
		}
		if (dist > maxDist)
		{
			return "walked away";
		}
		if (maxIdleMs > 0 && idleMs > maxIdleMs)
		{
			return "idle";
		}
		return null;
	}

	public static bool QCloses(bool qArmed)
	{
		return qArmed;
	}
}

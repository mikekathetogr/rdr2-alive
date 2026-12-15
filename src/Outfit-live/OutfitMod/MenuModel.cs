using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal sealed class MenuModel
{
	public string LastError;

	private Func<List<MenuItem>> _subBuild;

	private List<MenuItem> _mainRows = new List<MenuItem>();

	private int _mainSel;

	public bool Open { get; private set; }

	public List<MenuTab> Tabs { get; private set; } = new List<MenuTab>();


	public int TabIdx { get; private set; }

	public List<MenuItem> Rows { get; private set; } = new List<MenuItem>();


	public int Sel { get; private set; }

	public bool InSub { get; private set; }

	public string SubTitle { get; private set; }

	public string LastMsg { get; private set; }

	public string ClosedWhy { get; private set; }

	public string TabName
	{
		get
		{
			if (Tabs.Count <= 0)
			{
				return "";
			}
			return Tabs[TabIdx].Name;
		}
	}

	public void OpenWith(List<MenuTab> tabs)
	{
		OpenWith(tabs, 0);
	}

	public void OpenWith(List<MenuTab> tabs, int tab)
	{
		Tabs = tabs ?? new List<MenuTab>();
		TabIdx = ((Tabs.Count != 0) ? ((tab % Tabs.Count + Tabs.Count) % Tabs.Count) : 0);
		InSub = false;
		SubTitle = null;
		_subBuild = null;
		Open = true;
		ClosedWhy = null;
		LastMsg = null;
		LoadTab(first: true);
	}

	private void LoadTab(bool first)
	{
		_mainRows = ((Tabs.Count == 0) ? Safe(null) : MenuFold07530.Apply(TabName, Safe(Tabs[TabIdx].Build), null));
		Rows = _mainRows;
		Sel = 0;
		FirstUsable();
	}

	private static List<MenuItem> Safe(Func<List<MenuItem>> f)
	{
		List<MenuItem> i = null;
		try
		{
			i = f?.Invoke();
		}
		catch
		{
			i = null;
		}
		if (i == null || i.Count == 0)
		{
			i = new List<MenuItem> { MenuItem.InfoRow("none", "Nothing here right now", null) };
		}
		return i;
	}

	private void FirstUsable()
	{
		Sel = 0;
		for (int j = 0; j < Rows.Count; j++)
		{
			if (!Rows[j].Info && Rows[j].On)
			{
				Sel = j;
				return;
			}
		}
		for (int i = 0; i < Rows.Count; i++)
		{
			if (!Rows[i].Info)
			{
				Sel = i;
				break;
			}
		}
	}

	public void Step(int d)
	{
		if (!Open || Rows.Count == 0)
		{
			return;
		}
		int j = Rows.Count;
		int s = Sel;
		for (int i = 0; i < j; i++)
		{
			s = ((s + d) % j + j) % j;
			if (!Rows[s].Info)
			{
				Sel = s;
				break;
			}
		}
	}

	public void TabStep(int d)
	{
		if (Open && !InSub && Tabs.Count >= 2)
		{
			TabIdx = ((TabIdx + d) % Tabs.Count + Tabs.Count) % Tabs.Count;
			LoadTab(first: false);
		}
	}

	public bool SelectKey(string key)
	{
		if (!Open || Rows == null)
		{
			return false;
		}
		int i = Rows.FindIndex((MenuItem r) => r.Key == key && !r.Info);
		if (i < 0)
		{
			return false;
		}
		Sel = i;
		return true;
	}

	public bool Pick(int digit)
	{
		if (!Open || digit < 1 || digit > Rows.Count || Rows[digit - 1].Info)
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
		MenuItem r = Rows[Sel];
		if (r.Info)
		{
			return null;
		}
		if (!r.On)
		{
			LastMsg = r.Label + ": " + (string.IsNullOrEmpty(r.Why) ? "not available right now" : r.Why) + ".";
			return null;
		}
		if (r.Sub != null && !InSub)
		{
			_mainSel = Sel;
			try
			{
				r.OnOpen?.Invoke();
			}
			catch
			{
			}
			_subBuild = r.Sub;
			List<MenuItem> s = Safe(r.Sub);
			s = s.Where((MenuItem x) => x.Key != "none").ToList();
			if (s.Count == 0)
			{
				s.Add(MenuItem.InfoRow("none", "Nothing here right now", null));
			}
			s.Add(MenuItem.Row("back", "Back", null, on: true, null, null));
			s = MenuFold07530.Apply(TabName + ">" + r.Label, s, null);
			Rows = s;
			InSub = true;
			SubTitle = r.Label;
			FirstUsable();
			return null;
		}
		if (InSub && r.Key == "back")
		{
			Back();
			return null;
		}
		if (r.Act == null && r.Sub == null)
		{
			return null;
		}
		if (r.Stay)
		{
			try
			{
				r.Act?.Invoke();
			}
			catch (Exception ex)
			{
				LastError = ex.Message;
			}
			Refresh();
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
			Func<bool> hook = null;
			foreach (MenuItem x in Rows)
			{
				if (x.OnBack != null)
				{
					hook = x.OnBack;
					break;
				}
			}
			if (hook != null)
			{
				bool h = false;
				try
				{
					h = hook();
				}
				catch
				{
				}
				if (h)
				{
					Refresh();
					return;
				}
			}
		}
		if (InSub)
		{
			InSub = false;
			SubTitle = null;
			_subBuild = null;
			Rows = _mainRows;
			Sel = Math.Max(0, Math.Min(_mainSel, Rows.Count - 1));
		}
		else
		{
			Close("back");
		}
	}

	public void Close(string why)
	{
		Open = false;
		ClosedWhy = why;
		InSub = false;
		_subBuild = null;
	}

	public void Refresh()
	{
		if (!Open || Tabs.Count == 0)
		{
			return;
		}
		string key = ((Sel >= 0 && Sel < Rows.Count) ? Rows[Sel].Key : null);
		if (InSub && _subBuild != null)
		{
			List<MenuItem> s = (from x in Safe(_subBuild)
				where x.Key != "none"
				select x).ToList();
			if (s.Count == 0)
			{
				s.Add(MenuItem.InfoRow("none", "Nothing here right now", null));
			}
			s.Add(MenuItem.Row("back", "Back", null, on: true, null, null));
			Rows = MenuFold07530.Apply(TabName + ">" + SubTitle, s, null);
		}
		else
		{
			_mainRows = MenuFold07530.Apply(TabName, Safe(Tabs[TabIdx].Build), null);
			Rows = _mainRows;
		}
		int i = ((key == null) ? (-1) : Rows.FindIndex((MenuItem r) => r.Key == key));
		Sel = ((i >= 0) ? i : Math.Max(0, Math.Min(Sel, Rows.Count - 1)));
	}

	public void ReplaceTabs(List<MenuTab> tabs)
	{
		if (Open)
		{
			string name = TabName;
			Tabs = tabs ?? new List<MenuTab>();
			int i = Tabs.FindIndex((MenuTab t) => t.Name == name);
			TabIdx = ((i >= 0) ? i : 0);
			InSub = false;
			SubTitle = null;
			_subBuild = null;
			LoadTab(first: false);
		}
	}

	public static int FirstVisible(int sel, int count, int maxVisible)
	{
		if (count > maxVisible)
		{
			return Math.Max(0, Math.Min(sel - maxVisible / 2, count - maxVisible));
		}
		return 0;
	}
}

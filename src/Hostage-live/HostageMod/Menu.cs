using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using HostageMod.Api;
using RDR2.Math;
using RDR2.UI;

namespace HostageMod;

internal sealed class Menu
{
	internal struct MenuRow
	{
		public string Label;

		public Action Act;

		public bool On;

		public static MenuRow Of(string label, Action act, bool on = true)
		{
			MenuRow result = default(MenuRow);
			result.Label = label;
			result.Act = act;
			result.On = on;
			return result;
		}
	}

	private readonly HostageScript _s;

	public bool Open;

	public Hostage Selected;

	private int _cursor;

	private Hostage _builtFor;

	private HostageState _builtState;

	private HostageOrder _builtOrder;

	private List<MenuRow> _items = new List<MenuRow>();

	private static string _gpLast;

	private static int _gpLastAt;

	private bool _up;

	private bool _down;

	private bool _left;

	private bool _right;

	private bool _enter;

	private bool _back;

	public Menu(HostageScript s)
	{
		_s = s;
	}

	public void Toggle()
	{
		if (Open)
		{
			Close();
		}
		else
		{
			OpenFor(null);
		}
	}

	public void Close()
	{
		Open = false;
		Selected = null;
	}

	public void OpenFor(Hostage h)
	{
		List<Hostage> list = _s.List.Where((Hostage x) => !x.Finished && x.State != HostageState.Dead).ToList();
		if (list.Count == 0)
		{
			_s.Hint("No hostages.");
			Open = false;
			return;
		}
		if (h == null)
		{
			Vector3 ppos = N.Coords(N.PlayerPed());
			h = list.OrderBy((Hostage x) => HostageScript.DistTo(x.Ped, ppos)).First();
		}
		Selected = h;
		Open = true;
		_cursor = 0;
		Rebuild();
	}

	public void Reselect()
	{
		List<Hostage> list = _s.List.Where((Hostage x) => !x.Finished && x.State != HostageState.Dead).ToList();
		if (list.Count == 0)
		{
			Close();
			return;
		}
		Selected = list[0];
		_cursor = 0;
		Rebuild();
	}

	private void Cycle(int dir)
	{
		List<Hostage> list = (from x in _s.List
			where !x.Finished && x.State != HostageState.Dead
			orderby x.Index
			select x).ToList();
		if (list.Count == 0)
		{
			Close();
			return;
		}
		int num = Math.Max(0, list.IndexOf(Selected));
		Selected = list[(num + dir + list.Count) % list.Count];
		_cursor = 0;
		Rebuild();
	}

	private void Rebuild()
	{
		Hostage hostage = (_builtFor = Selected);
		_items = ((hostage == null) ? new List<MenuRow>() : BuildItems(_s, hostage));
		if (hostage != null)
		{
			_builtState = hostage.State;
			_builtOrder = hostage.Order;
		}
		if (_cursor >= _items.Count)
		{
			_cursor = 0;
		}
	}

	internal static void GPanelLog(HostageScript s, Hostage h, bool lieHidden, bool leadHidden)
	{
		string label = null;
		try
		{
			label = NemesisBridge.NameOf(h.Ped) ?? h.Label;
		}
		catch
		{
		}
		string line = GPanelCore.Line("orders panel", label, h.Ped, lieHidden, leadHidden);
		if (GPanelCore.ShouldLog(_gpLast, line, _gpLastAt, s.Now))
		{
			_gpLast = line;
			_gpLastAt = s.Now;
			Log.Info(line);
		}
	}

	internal static List<MenuRow> BuildItems(HostageScript s, Hostage h)
	{
		List<MenuRow> items = new List<MenuRow>();
		Action<string, Action> action = delegate(string t, Action a)
		{
			items.Add(MenuRow.Of(t, a));
		};
		switch (h.State)
		{
		case HostageState.Surrendered:
			if (h.Grabbed)
			{
				if (h.GrabMode == "shoot")
				{
					action("Shove forward", delegate
					{
						s.ShoveFromRearGrapple(h);
					});
				}
				action("Let go", delegate
				{
					s.ReleaseGrab(h, "let go");
				});
				break;
			}
			action("Tie his hands", delegate
			{
				s.Bind(h, s.Now);
			});
			action("Grab and lead", delegate
			{
				s.StartGrab(h);
			});
			action("Grapple and shoot", delegate
			{
				s.StartGrab(h, armed: true);
			});
			if (!s.WasRobbed(h.Ped))
			{
				action("Rob him", delegate
				{
					s.RobHandsUp(h.Ped);
				});
			}
			action("Disarm", delegate
			{
				s.Disarm(h);
			});
			action("Interrogate", delegate
			{
				s.Interrogate(h, "menu");
			});
			action("Tell him to run", delegate
			{
				s.ShooAway(h.Ped);
			});
			break;
		case HostageState.Bound:
		{
			if (h.Grabbed)
			{
				if (h.GrabMode == "shoot")
				{
					action("Shove forward", delegate
					{
						s.ShoveFromRearGrapple(h);
					});
				}
				action("Let go", delegate
				{
					s.ReleaseGrab(h, "let go");
				});
				break;
			}
			action("Follow me", delegate
			{
				s.ApplyOrder(h, HostageOrder.Follow);
			});
			action("Stop", delegate
			{
				s.ApplyOrder(h, HostageOrder.Stop);
			});
			action("Kneel", delegate
			{
				s.ApplyOrder(h, HostageOrder.Kneel);
			});
			action("Sit", delegate
			{
				s.ApplyOrder(h, HostageOrder.Sit);
			});
			bool gpHideLie = GPanelCore.HideLieDown(GPanelCore.HideLieDownLeadCamp, tied: true);
			bool gpHideLead = GPanelCore.HideLeadCamp(GPanelCore.HideLieDownLeadCamp, tied: true);
			bool gpLeadWould = false;
			if (!gpHideLie)
			{
				action("Lie down (hogtie)", delegate
				{
					s.ApplyOrder(h, HostageOrder.LieDown);
				});
			}
			if (h.Order == HostageOrder.Kneel || h.Order == HostageOrder.Sit)
			{
				action("Stand up", delegate
				{
					s.ApplyOrder(h, HostageOrder.Stop);
				});
			}
			action("Walk ahead (gunpoint)", delegate
			{
				s.ApplyOrder(h, HostageOrder.WalkAhead);
			});
			action("Get on horse", delegate
			{
				s.ApplyOrder(h, HostageOrder.Mount);
			});
			if (HandsUpOrdersCore.PanelLeadCamp && gpHideLead)
			{
				try
				{
					gpLeadWould = s.LcOffer(h, out var _, out var _);
				}
				catch
				{
				}
			}
			else if (HandsUpOrdersCore.PanelLeadCamp)
			{
				try
				{
					if (s.LcOffer(h, out var lcOn, out var lcLabel))
					{
						bool lcArmed = s.Cfg.BlockArmedCapture && N.HasWeaponInHand(h.Ped);
						if (lcOn && !lcArmed)
						{
							action(lcLabel, delegate
							{
								s.LeadToCamp(h);
							});
						}
						else
						{
							string why = (lcArmed ? "he still has a gun in his hand" : lcLabel);
							action(lcLabel + (lcArmed ? "  (he is armed)" : ""), delegate
							{
								s.Hint("Can't lead him to camp: " + why + ".");
							});
						}
					}
				}
				catch
				{
				}
			}
			try
			{
				if (s.LfSpeedOffer(h, out var lfLabel))
				{
					action(lfLabel, delegate
					{
						s.EscortSpeedCycle();
					});
				}
			}
			catch
			{
			}
			if (h.Order != HostageOrder.Mount)
			{
				action("Grab and lead", delegate
				{
					s.StartGrab(h);
				});
				action("Grapple and shoot", delegate
				{
					s.StartGrab(h, armed: true);
				});
			}
			action("Disarm", delegate
			{
				s.Disarm(h);
			});
			action("Interrogate", delegate
			{
				s.Interrogate(h, "menu");
			});
			if (HostageScript.ShowExecute0160)
			{
				action("Execute: hang", delegate
				{
					s.TryHang(h);
				});
			}
			if (HostageScript.ShowExecute0160)
			{
				action("Execute: shoot", delegate
				{
					s.ArmShootExecution(h);
				});
			}
			action("Release", delegate
			{
				s.ReleaseOne(h, "menu", flee: true);
			});
			try
			{
				GPanelLog(s, h, gpHideLie, gpHideLead && gpLeadWould);
			}
			catch
			{
			}
			break;
		}
		case HostageState.Hogtied:
			action("Stand up (hands tied)", delegate
			{
				s.ApplyOrder(h, HostageOrder.Stop);
			});
			action("Interrogate", delegate
			{
				s.Interrogate(h, "menu");
			});
			if (HostageScript.ShowExecute0160)
			{
				action("Execute: hang", delegate
				{
					s.TryHang(h);
				});
			}
			if (HostageScript.ShowExecute0160)
			{
				action("Execute: shoot", delegate
				{
					s.ArmShootExecution(h);
				});
			}
			action("Release (cut loose)", delegate
			{
				s.ReleaseOne(h, "menu", flee: true);
			});
			break;
		}
		if (PanelCrewEscortCore.ShowInPanel(PanelCrewEscortCore.Enabled, PanelCrewEscortCore.AllowedState(h.State == HostageState.Surrendered, h.State == HostageState.Bound, h.State == HostageState.Hogtied)))
		{
			try
			{
				s.ForEachOutfitExtra(h.Ped, delegate(string label, bool on, Action act)
				{
					items.Add(MenuRow.Of(label, act, on));
				});
			}
			catch
			{
			}
		}
		return items;
	}

	public bool HandleKey(Keys k)
	{
		Config cfg = _s.Cfg;
		if (Selected == null || Selected.Finished)
		{
			Reselect();
			if (!Open)
			{
				return false;
			}
		}
		if (k == cfg.MenuKey || k == cfg.MenuBack)
		{
			Close();
			return true;
		}
		if (k == cfg.MenuUp)
		{
			if (_items.Count > 0)
			{
				_cursor = (_cursor - 1 + _items.Count) % _items.Count;
			}
			return true;
		}
		if (k == cfg.MenuDown)
		{
			if (_items.Count > 0)
			{
				_cursor = (_cursor + 1) % _items.Count;
			}
			return true;
		}
		if (k == cfg.MenuPrevHostage)
		{
			Cycle(-1);
			return true;
		}
		if (k == cfg.MenuNextHostage)
		{
			Cycle(1);
			return true;
		}
		int num = -1;
		if (k == cfg.MenuSelect)
		{
			num = _cursor;
		}
		else if (!HostageMenuCore.Enabled && cfg.NumberKeysSelect && k >= Keys.D1 && k <= Keys.D9)
		{
			num = (int)(k - 49);
		}
		else if (!HostageMenuCore.Enabled && cfg.NumberKeysSelect && k == Keys.D0)
		{
			num = 9;
		}
		else if (!HostageMenuCore.Enabled && cfg.NumberKeysSelect && k == Keys.OemMinus)
		{
			num = 10;
		}
		if (num >= 0 && num < _items.Count)
		{
			Action act = _items[num].Act;
			Close();
			act();
			return true;
		}
		return false;
	}

	internal void Tick(int now)
	{
		if (!Open)
		{
			_up = (_down = (_left = (_right = (_enter = (_back = false)))));
		}
		else if (!selectedDead())
		{
			bool up = Down(Keys.Up);
			bool down = Down(Keys.Down);
			bool left = Down(Keys.Left);
			bool right = Down(Keys.Right);
			bool enter = Down(Keys.Return);
			bool back = Down(Keys.Back) || Down(Keys.Escape);
			if (up && !_up)
			{
				HandleKey(Keys.Up);
			}
			if (down && !_down)
			{
				HandleKey(Keys.Down);
			}
			if (left && !_left)
			{
				HandleKey(Keys.Left);
			}
			if (right && !_right)
			{
				HandleKey(Keys.Right);
			}
			if (enter && !_enter)
			{
				HandleKey(Keys.Return);
			}
			if (back && !_back)
			{
				HandleKey(Keys.Back);
			}
			_up = up;
			_down = down;
			_left = left;
			_right = right;
			_enter = enter;
			_back = back;
		}
	}

	private bool selectedDead()
	{
		if (Selected == null || Selected.Finished)
		{
			Reselect();
			return !Open;
		}
		return false;
	}

	private static bool Down(Keys k)
	{
		try
		{
			return KatKeys.RawDown((int)k);
		}
		catch
		{
			return false;
		}
	}

	public void Draw()
	{
		Gfx.Begin();
		Hostage selected = Selected;
		if (selected == null || selected.Finished)
		{
			Reselect();
			if (!Open)
			{
				return;
			}
			selected = Selected;
		}
		if (selected != _builtFor || selected.State != _builtState || selected.Order != _builtOrder)
		{
			Rebuild();
		}
		bool grey = HostageMenuCore.UseGreyPanel(HostageMenuCore.Enabled);
		bool nums = HostageMenuCore.ShowNumbers(HostageMenuCore.Enabled);
		float num = (grey ? 0.018f : 0.03f);
		float num2 = (grey ? 0.042f : 0.22f);
		float num3 = (grey ? 0.26f : 0.24f);
		float num4 = 0.032f;
		int num5 = Math.Max(1, _items.Count);
		int[] bg = (grey ? HostageMenuCore.PanelRgbA : new int[4] { 0, 0, 0, 170 });
		int[] hi = (grey ? HostageMenuCore.HighlightRgbA : new int[4] { 150, 30, 30, 200 });
		int[] title = (grey ? HostageMenuCore.TitleRgb : new int[3] { 230, 200, 140 });
		Gfx.Rect(num, num2, num3, num4 * (float)(num5 + 2) + 0.01f, bg[0], bg[1], bg[2], bg[3]);
		string head = HostageMenuCore.PanelTitle(selected.Label, StateText(selected));
		if (!grey)
		{
			head = selected.Label + "  [" + StateText(selected) + "]   < " + _s.Cfg.MenuPrevHostage.ToString() + "/" + _s.Cfg.MenuNextHostage.ToString() + " >";
		}
		Drawing.DrawText(head, num + 0.008f, num2 + 0.004f, 0.32f, title[0], title[1], title[2], 255);
		if (_items.Count == 0)
		{
			Drawing.DrawText((selected.State == HostageState.Escaping) ? "He's running. Aim at him to stop him." : "No orders available.", num + 0.008f, num2 + num4 + 0.004f, 0.3f, 255, 255, 255, 255);
		}
		for (int i = 0; i < _items.Count; i++)
		{
			float num6 = num2 + num4 * (float)(i + 1) + 0.004f;
			if (i == _cursor)
			{
				Gfx.Rect(num + 0.003f, num6 - 0.002f, num3 - 0.006f, num4 - 0.002f, hi[0], hi[1], hi[2], hi[3]);
			}
			bool on = _items[i].On;
			int cr = (on ? 255 : 150);
			int cg = (on ? 255 : 150);
			int cb = (on ? 255 : 150);
			Drawing.DrawText(HostageMenuCore.RowLabel(nums, i, _items[i].Label), num + 0.008f, num6, 0.3f, cr, cg, cb, 255);
		}
		Drawing.DrawText(grey ? HostageMenuCore.Footer(showNumbers: false) : (_s.Cfg.MenuUp.ToString() + "/" + _s.Cfg.MenuDown.ToString() + " move, " + _s.Cfg.MenuSelect.ToString() + " select, " + _s.Cfg.MenuBack.ToString() + " close"), num + 0.008f, num2 + num4 * (float)(num5 + 1) + 0.004f, 0.25f, 180, 180, 180, 255);
	}

	private static string StateText(Hostage h)
	{
		return h.State switch
		{
			HostageState.Surrendered => "hands up", 
			HostageState.Bound => "tied, " + h.Order.ToString().ToLowerInvariant(), 
			HostageState.Hogtied => "hogtied", 
			HostageState.Escaping => "ESCAPING", 
			HostageState.Hanging => "hanging", 
			_ => h.State.ToString(), 
		};
	}
}

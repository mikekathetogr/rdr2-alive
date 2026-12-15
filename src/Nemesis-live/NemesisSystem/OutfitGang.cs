using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace NemesisSystem;

public static class OutfitGang
{
	public const string Version = "nemesis-gang 1.5 (X-ray 2.6: live status, equipment, S = stock up)";

	public static bool Territory;

	public static bool Page;

	private static NemesisMod _mod;

	private static bool _registered;

	private static readonly object _lock = new object();

	private static readonly List<OutfitGangDefect> _queue = new List<OutfitGangDefect>();

	internal static Func<string> _pageSrc;

	private static Func<string, string, string> _cmd;

	private static Func<int, bool> _isMember;

	private static int _nextLookup;

	private static int _errs;

	internal static int _sel;

	private static int _scroll;

	internal static int _nextPull;

	private static string _flash;

	private static int _flashUntil;

	internal static readonly List<OutfitGangRow> _rows = new List<OutfitGangRow>();

	private static string[] _head = new string[0];

	private static string _logPath;

	private static int _logLines;

	public static void NemTick(NemesisMod mod)
	{
		P4Hooks.OutfitGang_NemTick(mod);
	}

	public static void Enqueue(string nemId, string acqId, string name)
	{
		lock (_lock)
		{
			if (_queue.Count < 64)
			{
				OutfitGangDefect outfitGangDefect = new OutfitGangDefect();
				outfitGangDefect.NemId = nemId;
				outfitGangDefect.AcqId = acqId;
				outfitGangDefect.Name = name;
				_queue.Add(outfitGangDefect);
			}
		}
	}

	private static void Defect(OutfitGangDefect d)
	{
		NemesisMod mod = _mod;
		if (mod == null)
		{
			return;
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(d.NemId))
		{
			List<NemesisRecord> roster = mod.Roster;
			NemesisRecord nemesisRecord = null;
			if (roster != null)
			{
				for (int i = 0; i < roster.Count; i++)
				{
					if (roster[i] != null && roster[i].Id == d.NemId)
					{
						nemesisRecord = roster[i];
						break;
					}
				}
			}
			if (nemesisRecord != null && !nemesisRecord.Story)
			{
				bool flag2 = false;
				if (nemesisRecord.History != null)
				{
					for (int j = 0; j < nemesisRecord.History.Count; j++)
					{
						HistoryEntry historyEntry = nemesisRecord.History[j];
						if (historyEntry != null && historyEntry.Text != null && historyEntry.Text.StartsWith("DEFECTED to your outfit", StringComparison.Ordinal))
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					string gang = nemesisRecord.Gang;
					Gang gang2 = ((gang != null) ? Gangs.ById(gang) : null);
					string text = ((gang2 != null) ? gang2.Name : (gang ?? "nobody"));
					if (gang != null)
					{
						nemesisRecord.FormerGang = gang;
					}
					nemesisRecord.Gang = null;
					nemesisRecord.BossId = null;
					nemesisRecord.CampId = null;
					nemesisRecord.CampKnown = false;
					nemesisRecord.Hate = 0;
					try
					{
						mod.CloseOutfitThreads(nemesisRecord);
						NemesisMod.KatCloseYouThreads(mod, nemesisRecord);
					}
					catch (Exception ex)
					{
						Err("CloseOutfitThreads", ex);
					}
					mod.History(nemesisRecord, "DEFECTED to your outfit - left the " + text + " and rides with you now");
					mod.SaveRoster();
					Log("defected: " + nemesisRecord.Name + " (" + nemesisRecord.Id + ") left " + text);
					flag = true;
				}
				else
				{
					flag = true;
				}
			}
		}
		if (!string.IsNullOrEmpty(d.AcqId))
		{
			List<Acquaintance> list = null;
			try
			{
				list = mod.People;
			}
			catch (Exception ex2)
			{
				Err("People", ex2);
			}
			if (list != null)
			{
				for (int k = 0; k < list.Count; k++)
				{
					Acquaintance acquaintance = list[k];
					if (acquaintance != null && !(acquaintance.Id != d.AcqId))
					{
						acquaintance.Grudge = 0;
						acquaintance.GrudgeSettled = true;
						if (acquaintance.Like < 40)
						{
							acquaintance.Like = 40;
						}
						acquaintance.Note = "Rides with your outfit";
						if (acquaintance.Log == null)
						{
							acquaintance.Log = new List<HistoryEntry>();
						}
						HistoryEntry historyEntry2 = new HistoryEntry();
						historyEntry2.At = DateTime.Now;
						historyEntry2.Text = "Joined your outfit";
						historyEntry2.When = DateTime.Now.ToString("MMM d  HH:mm", CultureInfo.InvariantCulture);
						acquaintance.Log.Add(historyEntry2);
						mod._peopleDirty = true;
						Log("defected: acquaintance " + (acquaintance.Name ?? d.Name) + " (" + acquaintance.Id + ") now rides with you");
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag && ++d.Tries < 5)
		{
			lock (_lock)
			{
				_queue.Add(d);
				return;
			}
		}
		if (!flag)
		{
			Log("defect: nobody found for " + (d.Name ?? "?") + " nem=" + (d.NemId ?? "-") + " acq=" + (d.AcqId ?? "-"));
		}
	}

	public static bool IsMember(int h)
	{
		try
		{
			if (h == 0)
			{
				return false;
			}
			if (_isMember == null)
			{
				int tickCount = Environment.TickCount;
				if (tickCount - _nextLookup < 0)
				{
					return false;
				}
				_nextLookup = tickCount + 3000;
				_isMember = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") as Func<int, bool>;
				if (_isMember == null)
				{
					return false;
				}
			}
			return _isMember(h);
		}
		catch
		{
			_isMember = null;
			return false;
		}
	}

	internal static void HeaderTab(float x, float y, MenuTab active)
	{
		try
		{
			if (Theme.XRayTab)
			{
				string text = "YOUR GANG";
				Theme.DrawTab(text, x, y, 0.34f, active == (MenuTab)3);
				UiMouse.Region(x - 0.005f, y - 0.004f, Theme.CapsWidth(text, 0.34f) + 0.01f, 0.034f, null, TabClicked);
			}
		}
		catch (Exception ex)
		{
			Err("HeaderTab", ex);
		}
	}

	public static void TabClicked()
	{
		try
		{
			UiMouse.TabClick?.Invoke((MenuTab)3);
		}
		catch (Exception ex)
		{
			Err("TabClicked", ex);
		}
	}

	internal static bool GoTab(NemesisMod mod, MenuTab tab)
	{
		try
		{
			_mod = mod;
			bool viewerOpen = mod._bulletImpact.ViewerOpen;
			if (tab == (MenuTab)3)
			{
				if (viewerOpen && Page)
				{
					return true;
				}
				if (!mod._bulletImpact.Enabled)
				{
					Log("gang tab: X-ray is off in Nemesis settings, so the gang page can't open");
					return true;
				}
				NemesisMod.UiSound("BUMPER_RIGHT");
				if (!viewerOpen)
				{
					mod._menu.Close();
					mod._bulletImpact.OpenViewer();
				}
				if (mod._bulletImpact.ViewerOpen)
				{
					Page = true;
					_nextPull = 0;
				}
				return true;
			}
			if (tab == MenuTab.XRay && viewerOpen && Page)
			{
				NemesisMod.UiSound("BUMPER_LEFT");
				Page = false;
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			Err("GoTab", ex);
			return false;
		}
	}

	public static void PageOff()
	{
		Page = false;
	}

	public static bool PageKey(Keys key)
	{
		return P4Hooks.OutfitGang_PageKey(key);
	}

	private static void Command(string what, string id)
	{
		try
		{
			if (_cmd == null)
			{
				_cmd = AppDomain.CurrentDomain.GetData("OutfitMod.v1.GangCmd") as Func<string, string, string>;
			}
			if (_cmd == null)
			{
				Flash("Outfit isn't running.");
				return;
			}
			string text = _cmd(what, id);
			if (!string.IsNullOrEmpty(text))
			{
				Flash(text);
			}
			_nextPull = 0;
			NemesisMod.UiSound("SELECT");
		}
		catch (Exception ex)
		{
			_cmd = null;
			Err("Command", ex);
		}
	}

	internal static void Flash(string s)
	{
		_flash = s;
		_flashUntil = Environment.TickCount + 3500;
	}

	private static void Pull()
	{
		P4Hooks.OutfitGang_Pull();
	}

	private static int Int(string s)
	{
		if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static string H(int i)
	{
		if (_head.Length <= i)
		{
			return "";
		}
		return _head[i];
	}

	public static bool PageDraw()
	{
		return P4Hooks.OutfitGang_PageDraw();
	}

	private static void Txt(string s, float x, float y, float sc, (int, int, int) c)
	{
		UiDraw.Text(s ?? "", x, y, sc, c.Item1, c.Item2, c.Item3);
	}

	private static void DrawRenown()
	{
		float num = 0.07f;
		float num2 = 0.142f;
		float w = 0.86f;
		Theme.PanelRect(num, num2, w, 0.064f);
		if (_head.Length == 0)
		{
			Theme.Body("Outfit 0.4 isn't loaded, so there's no gang to show.", num + 0.015f, num2 + 0.02f);
			return;
		}
		Theme.Label("RENOWN", num + 0.015f, num2 + 0.008f, 0.22f);
		Txt(H(1) + "   " + H(2) + ((H(3).Length > 0) ? ("  /  " + H(4) + " for " + H(3)) : "  (top tier)"), num + 0.015f, num2 + 0.03f, 0.27f, Theme.Title);
		int num3 = Int(H(2));
		int num4 = Int(H(13));
		int num5 = Int(H(4));
		float num6 = ((num5 > num4) ? Math.Max(0f, Math.Min(1f, (float)(num3 - num4) / (float)(num5 - num4))) : 1f);
		float x = num + 0.26f;
		float num7 = 0.2f;
		float y = num2 + 0.04f;
		UiDraw.Rect(x, y, num7, 0.008f, 40, 38, 35, 230);
		UiDraw.Rect(x, y, num7 * num6, 0.008f, 196, 64, 52, 255);
		Theme.Label("MEN", num + 0.5f, num2 + 0.008f, 0.22f);
		Txt(H(5) + " (" + H(7) + " follow a man of your name)", num + 0.5f, num2 + 0.03f, 0.25f, Theme.Text);
		Theme.Label("UPKEEP", num + 0.69f, num2 + 0.008f, 0.22f);
		Txt("$" + H(8) + "/day  owed $" + H(9) + "  purse $" + H(10), num + 0.69f, num2 + 0.03f, 0.24f, (Int(H(9)) > 0) ? Theme.Warn : Theme.Text);
	}

	private static void DrawList()
	{
		float num = 0.07f;
		float num2 = 0.214f;
		float num3 = 0.3f;
		float num4 = 0.646f;
		Theme.PanelRect(num, num2, num3, num4);
		if (_rows.Count == 0)
		{
			Theme.Body("Nobody rides with you yet.", num + 0.015f, num2 + 0.02f);
			Theme.Body("Beat a man Nemesis knows, then pick", num + 0.015f, num2 + 0.05f, 0.25f);
			Theme.Body("Recruit in the Hostage cycle.", num + 0.015f, num2 + 0.073f, 0.25f);
			Theme.Body("Your honor has to suit his.", num + 0.015f, num2 + 0.096f, 0.25f);
			return;
		}
		float num5 = 0.034f;
		int num6 = (int)((num4 - 0.02f) / num5);
		if (_sel < _scroll)
		{
			_scroll = _sel;
		}
		if (_sel >= _scroll + num6)
		{
			_scroll = _sel - num6 + 1;
		}
		for (int i = _scroll; i < _rows.Count && i < _scroll + num6; i++)
		{
			OutfitGangRow outfitGangRow = _rows[i];
			float num7 = num2 + 0.01f + (float)(i - _scroll) * num5;
			bool flag = i == _sel;
			if (flag)
			{
				(int, int, int) selected = Theme.Selected;
				UiDraw.Rect(num + 0.004f, num7 - 0.003f, num3 - 0.008f, num5 - 0.002f, selected.Item1, selected.Item2, selected.Item3, 255);
			}
			(int, int, int) c = ((outfitGangRow.State == "dead") ? Theme.Faint : ((outfitGangRow.State == "held") ? Theme.Warn : (flag ? Theme.SelectedText : Theme.Text)));
			Txt(outfitGangRow.Name, num + 0.014f, num7 + 0.002f, 0.27f, c);
			Txt(StateWord(outfitGangRow.State), num + num3 - 0.095f, num7 + 0.004f, 0.22f, (outfitGangRow.State == "posse") ? Theme.Good : Theme.Dim);
			int i2 = i;
			UiMouse.Region(num, num7 - 0.003f, num3, num5, null, new OutfitGangClick(i2).Click);
		}
		Theme.ScrollBar(num + num3 - 0.006f, num2 + 0.01f, num4 - 0.02f, _scroll, num6, _rows.Count);
	}

	internal static void ClickRow(int i)
	{
		if (i >= 0 && i < _rows.Count)
		{
			if (_sel == i)
			{
				Command("toggle", _rows[i].Id);
			}
			else
			{
				_sel = i;
			}
		}
	}

	private static string StateWord(string s)
	{
		return P4Hooks.OutfitGang_StateWord(s);
	}

	private static void DrawDetail()
	{
		P4Hooks.OutfitGang_DrawDetail();
	}

	private static string Bar(int v)
	{
		int num = Math.Max(0, Math.Min(10, (v + 5) / 10));
		return new string('|', num) + new string('.', 10 - num);
	}

	private static float Fact(string label, string value, float x, float y)
	{
		if (string.IsNullOrEmpty(value))
		{
			return y;
		}
		Theme.Label(label, x, y + 0.002f, 0.2f);
		Txt(value, x + 0.15f, y, 0.27f, Theme.Text);
		return y + 0.036f;
	}

	private static void Err(string where, Exception ex)
	{
		if (++_errs <= 30)
		{
			Log("error in " + where + ": " + ex.GetType().Name + ": " + ex.Message);
		}
	}

	internal static void Log(string msg)
	{
		try
		{
			if (_logLines > 2000)
			{
				return;
			}
			if (_logPath == null)
			{
				_logPath = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE"), "outfit_gang.log");
				if (_logLines == 0)
				{
					File.WriteAllText(_logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " nemesis-gang 1.5 (X-ray 2.6: live status, equipment, S = stock up)\r\n");
				}
			}
			_logLines++;
			File.AppendAllText(_logPath, DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + " " + msg + "\r\n");
		}
		catch
		{
		}
	}

	public static void NemTick__orig(NemesisMod mod)
	{
		try
		{
			_mod = mod;
			if (!_registered)
			{
				_registered = true;
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Gang.Defect", new Action<string, string, string>(Enqueue));
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Gang.Version", "nemesis-gang 1.5 (X-ray 2.6: live status, equipment, S = stock up)");
				OutfitInterrogate.Bind(mod);
			}
			else
			{
				OutfitInterrogate.Bind(mod);
			}
			NemesisHeld.Bind(mod);
			OutfitGangDefect outfitGangDefect = null;
			lock (_lock)
			{
				if (_queue.Count > 0)
				{
					outfitGangDefect = _queue[0];
					_queue.RemoveAt(0);
				}
			}
			if (outfitGangDefect != null)
			{
				Defect(outfitGangDefect);
			}
			OutfitTurf.Tick(mod);
		}
		catch (Exception ex)
		{
			Err("NemTick", ex);
		}
	}

	public static bool PageKey__orig(Keys key)
	{
		try
		{
			if (!Page)
			{
				if (key == Keys.Tab && Theme.XRayTab)
				{
					Page = true;
					_nextPull = 0;
					NemesisMod.UiSound("BUMPER_RIGHT");
					return true;
				}
				return false;
			}
			if (key == Keys.Tab || key == Keys.Back)
			{
				Page = false;
				return false;
			}
			int count = _rows.Count;
			if ((Territory || count == 0) && (key == Keys.Up || key == Keys.Down || key == Keys.Prior || key == Keys.Next || key == Keys.Home || key == Keys.End))
			{
				int num = ((key != Keys.Prior && key != Keys.Next) ? 1 : 8);
				switch (key)
				{
				case Keys.Prior:
				case Keys.Up:
					OutfitTurf.Scroll -= num;
					break;
				case Keys.Next:
				case Keys.Down:
					OutfitTurf.Scroll += num;
					break;
				case Keys.Home:
					OutfitTurf.Scroll = 0;
					break;
				default:
					OutfitTurf.Scroll = 999;
					break;
				}
				if (OutfitTurf.Scroll < 0)
				{
					OutfitTurf.Scroll = 0;
				}
				return true;
			}
			if ((key == Keys.Left || key == Keys.Right) && count == 0)
			{
				Territory = true;
				Flash("No men in your outfit yet - TERRITORY stays up. Recruit a man and Left/Right switches to him.");
				NemesisMod.UiSound("SELECT");
				return true;
			}
			if (key == Keys.Up && count > 0)
			{
				_sel = ((_sel <= 0) ? (count - 1) : (_sel - 1));
			}
			else if (key == Keys.Down && count > 0)
			{
				_sel = ((_sel < count - 1) ? (_sel + 1) : 0);
			}
			else if (key == Keys.F24 && count > 0)
			{
				_sel = 0;
			}
			else if (key == Keys.F23 && count > 0)
			{
				_sel = count - 1;
			}
			else if (key == Keys.Left || key == Keys.Right)
			{
				Territory = !Territory;
				NemesisMod.UiSound("SELECT");
			}
			else if (key == Keys.Return && count > 0 && _sel >= 0 && _sel < count)
			{
				Command("toggle", _rows[_sel].Id);
			}
			else if (key == Keys.S && count > 0 && _sel >= 0 && _sel < count)
			{
				Command("stock", _rows[_sel].Id);
			}
			return true;
		}
		catch (Exception ex)
		{
			Err("PageKey", ex);
			return false;
		}
	}

	public static bool PageDraw__orig()
	{
		if (!Page)
		{
			return false;
		}
		try
		{
			Pull();
			UiDraw.SetDrawOrder(7);
			UiDraw.ScreenRect(0, 0, 0, 150);
			Theme.Window(0.04f, 0.90199995f);
			string subtitle = ((_head.Length != 0) ? (H(1).ToUpperInvariant() + "  -  renown " + H(2) + "  -  " + H(5) + ((H(5) == "1") ? " man" : " men") + ", " + H(6) + " riding") : "Outfit isn't running");
			Theme.Header("YOUR GANG", subtitle, (MenuTab)3);
			DrawRenown();
			UiDraw.SetDrawOrder(7);
			string help = ((Territory || _rows.Count == 0) ? ("Up/Down  Scroll districts     PgUp/PgDn  Page     " + ((_rows.Count > 0) ? "Left/Right  Your men     " : "") + "Tab  Hierarchy     Backspace  Close") : "Up/Down  Select     Enter  Call him / Send him home     S  Stock up     P  Post up at...     Left/Right  Territory     Tab  Hierarchy     Backspace  Close");
			if (_flash != null && Environment.TickCount - _flashUntil < 0)
			{
				Theme.Footer(0.868f, _flash, warn: true);
			}
			else
			{
				Theme.Footer(0.868f, help);
			}
			UiDraw.SetDrawOrder(7);
			if (Territory || _rows.Count == 0)
			{
				float y = 0.214f;
				float w = 0.86f;
				float h = 0.646f;
				Theme.PanelRect(0.07f, y, w, h);
				OutfitTurf.DrawTerritory(0.07f, y, w, h);
			}
			else
			{
				DrawList();
				DrawDetail();
			}
		}
		catch (Exception ex)
		{
			Err("PageDraw", ex);
		}
		return true;
	}

	internal static void DrawDetail__orig()
	{
		float num = 0.378f;
		float num2 = 0.214f;
		float num3 = 0.552f;
		float h = 0.646f;
		Theme.PanelRect(num, num2, num3, h);
		float x = num + 0.018f;
		float num4 = num2 + 0.014f;
		if (Territory || _rows.Count == 0)
		{
			OutfitTurf.DrawTerritory(num, num2, num3, h);
			return;
		}
		if (_sel < 0 || _sel >= _rows.Count)
		{
			Theme.Label("HOW IT WORKS", x, num4, 0.24f);
			num4 += 0.034f;
			Theme.Body("Renown grows with deeds: gang men and named enemies killed, camps cleared,", x, num4, 0.25f);
			num4 += 0.026f;
			Theme.Body("districts taken, dues collected, treasuries robbed, men taken hostage.", x, num4, 0.25f);
			num4 += 0.026f;
			Theme.Body("The bigger your name, the more men will follow you. Falls cost renown.", x, num4, 0.25f);
			num4 += 0.04f;
			Theme.Body("Last deed: " + ((H(12).Length > 0) ? H(12) : "-"), x, num4, 0.25f);
			num4 += 0.026f;
			Theme.Body("Your honor: " + ((H(11).Length > 0) ? H(11) : "unknown"), x, num4, 0.25f);
			return;
		}
		OutfitGangRow outfitGangRow = _rows[_sel];
		(int, int, int) title = Theme.Title;
		UiDraw.TextFont(outfitGangRow.Name.ToUpperInvariant(), UiDraw.TitleFont, x, num4, 0.42f, title.Item1, title.Item2, title.Item3);
		num4 += 0.05f;
		Theme.Divider(x, num4, num3 - 0.036f);
		num4 += 0.014f;
		num4 = Fact("STATUS", (outfitGangRow.Status.Length > 0) ? outfitGangRow.Status : (StateWord(outfitGangRow.State) + ((outfitGangRow.Home.Length > 0 && outfitGangRow.State == "home") ? (" (" + outfitGangRow.Home + ")") : "")), x, num4);
		if (outfitGangRow.Equip.Length > 0)
		{
			num4 = Fact("EQUIPMENT", outfitGangRow.Equip, x, num4);
		}
		num4 = Fact("CAME FROM", outfitGangRow.Origin, x, num4);
		num4 = Fact("TEMPER", outfitGangRow.Temper, x, num4);
		num4 = Fact("NEMESIS TRAITS", outfitGangRow.Traits, x, num4);
		num4 = Fact("AIM", outfitGangRow.Aim + " / 100  " + Bar(outfitGangRow.Aim), x, num4);
		num4 = Fact("NERVE", outfitGangRow.Nerve, x, num4);
		num4 = Fact("LOYALTY", outfitGangRow.Loyalty + " / 100  " + Bar(outfitGangRow.Loyalty), x, num4);
		num4 = Fact("UPKEEP", "$" + outfitGangRow.Upkeep + " a day (on paper)", x, num4);
		num4 = Fact("WITH YOU", outfitGangRow.Days + ((outfitGangRow.Days == 1) ? " day" : " days") + ", " + outfitGangRow.Kills + ((outfitGangRow.Kills == 1) ? " kill" : " kills") + ", " + outfitGangRow.Xp + " xp", x, num4);
		if (outfitGangRow.Note.Length > 0)
		{
			num4 = Fact("NOTE", outfitGangRow.Note, x, num4);
		}
	}

	internal static void Pull__orig()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _nextPull < 0 && _nextPull != 0)
		{
			return;
		}
		_nextPull = tickCount + 1000;
		string text = null;
		try
		{
			if (_pageSrc == null)
			{
				_pageSrc = AppDomain.CurrentDomain.GetData("OutfitMod.v1.GangPage") as Func<string>;
			}
			if (_pageSrc != null)
			{
				text = _pageSrc();
			}
		}
		catch (Exception ex)
		{
			_pageSrc = null;
			Err("Pull", ex);
		}
		_rows.Clear();
		_head = new string[0];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].TrimEnd('\r');
			if (text2.Length != 0)
			{
				string[] array2 = text2.Split('|');
				if (array2[0] == "H")
				{
					_head = array2;
				}
				else if (!(array2[0] != "M") && array2.Length >= 17)
				{
					OutfitGangRow outfitGangRow = new OutfitGangRow();
					outfitGangRow.Id = array2[1];
					outfitGangRow.Name = array2[2];
					outfitGangRow.State = array2[3];
					outfitGangRow.Temper = array2[4];
					outfitGangRow.Aim = Int(array2[5]);
					outfitGangRow.Nerve = array2[6];
					outfitGangRow.Loyalty = Int(array2[7]);
					outfitGangRow.Upkeep = Int(array2[8]);
					outfitGangRow.Days = Int(array2[9]);
					outfitGangRow.Kills = Int(array2[10]);
					outfitGangRow.Xp = Int(array2[11]);
					outfitGangRow.Origin = array2[12];
					outfitGangRow.Traits = array2[13];
					outfitGangRow.Home = array2[14];
					outfitGangRow.Note = array2[15];
					outfitGangRow.Status = ((array2.Length > 17) ? array2[16] : "");
					outfitGangRow.Equip = ((array2.Length > 18) ? array2[17] : "");
					_rows.Add(outfitGangRow);
				}
			}
		}
		if (_sel >= _rows.Count)
		{
			_sel = _rows.Count - 1;
		}
		if (_sel < 0)
		{
			_sel = 0;
		}
	}

	internal static string StateWord__orig(string s)
	{
		return s switch
		{
			"posse" => "RIDING", 
			"coming" => "ON HIS WAY", 
			"home" => "AT HOME", 
			"held" => "CAPTURED", 
			"dead" => "DEAD", 
			_ => (s ?? "").ToUpperInvariant(), 
		};
	}
}

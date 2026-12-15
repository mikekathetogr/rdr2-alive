using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NemesisSystem;

internal sealed class WelcomeGuide
{
	private sealed class Page
	{
		public string Title;

		public string Kicker;

		public (string head, string body)[] Left;

		public (string head, string body)[] Right;
	}

	internal sealed class SetupRow
	{
		public string Section;

		public string Label;

		public string Help;

		public Func<string> Value;

		public Action<int> Change;

		public Action Run;

		public bool IsKey;

		public bool IsStart;

		public Func<int, string> Confirm;

		public Func<string> Locked;

		public bool IsHeader;

		public Func<bool> Dimmed;
	}

	internal enum AskTag
	{
		Off,
		On,
		Stays,
		Note
	}

	private int _page;

	private readonly Action _onClose;

	private bool _readSomething;

	private (string title, string sub, string[] body, string path, string[] steps)? _warning;

	private bool _whatsNew;

	private bool _thenWhatsNew;

	private bool _guideAfterNews;

	private static Page _whatsNewPage;

	private static int _whatsNewLang = -1;

	public Func<List<SetupRow>> SetupRows;

	public Action<Keys> SetMenuKey;

	public Action OnSetupDone;

	public Action<string> Log;

	private List<SetupRow> _rows = new List<SetupRow>();

	private int _rowsLang;

	private int _row;

	private int _tab;

	private bool _setup;

	private bool _thenGuide;

	private bool _capturing;

	private string _setupNote = "";

	private SetupRow _askRow;

	private int _askDir;

	private string _askText;

	private bool _askYes;

	private Action<bool> _qAnswer;

	private string _qTitle;

	private string _qYes;

	private string _qNo;

	private bool _qClose;

	private static Page[] _pages;

	private static int _pagesLang = -1;

	public bool IsOpen { get; private set; }

	public bool InWarning
	{
		get
		{
			if (IsOpen)
			{
				return _warning.HasValue;
			}
			return false;
		}
	}

	public bool InWhatsNew
	{
		get
		{
			if (IsOpen)
			{
				return _whatsNew;
			}
			return false;
		}
	}

	private static Page WhatsNewPage
	{
		get
		{
			if (_whatsNewLang != Loc.Version)
			{
				_whatsNewPage = MakeWhatsNewPage();
				_whatsNewLang = Loc.Version;
			}
			return _whatsNewPage;
		}
	}

	public bool InSetup
	{
		get
		{
			if (IsOpen)
			{
				return _setup;
			}
			return false;
		}
	}

	public bool Capturing
	{
		get
		{
			if (IsOpen && _setup)
			{
				return _capturing;
			}
			return false;
		}
	}

	public bool InQuestion
	{
		get
		{
			if (IsOpen)
			{
				return _qAnswer != null;
			}
			return false;
		}
	}

	private static Page[] Pages
	{
		get
		{
			if (_pagesLang != Loc.Version)
			{
				_pages = MakePages();
				_pagesLang = Loc.Version;
			}
			return _pages;
		}
	}

	public WelcomeGuide(Action onClose)
	{
		_onClose = onClose;
	}

	public void Open(int page = 0)
	{
		IsOpen = true;
		_setup = false;
		_whatsNew = false;
		_readSomething = true;
		_page = Math.Max(0, Math.Min(Pages.Length - 1, page));
	}

	public void Close()
	{
		if (!IsOpen)
		{
			return;
		}
		if (_qAnswer != null)
		{
			Answer(_qClose);
			return;
		}
		if (_warning.HasValue)
		{
			_warning = null;
			IsOpen = false;
			return;
		}
		if (_whatsNew && _guideAfterNews)
		{
			_guideAfterNews = false;
			_whatsNew = false;
			_page = 0;
			_readSomething = true;
			NemesisMod.UiSound("SELECT");
			return;
		}
		bool num = _readSomething || _whatsNew;
		IsOpen = false;
		_setup = false;
		_whatsNew = false;
		_capturing = false;
		_readSomething = false;
		if (num)
		{
			_onClose?.Invoke();
		}
	}

	public void OpenWarning(string title, string sub, string[] body, string path, string[] steps)
	{
		_warning = (title, sub, body, path, steps);
		IsOpen = true;
		_setup = false;
		_whatsNew = false;
	}

	private static List<string> WrapPath(string p, float scale, float width)
	{
		List<string> list = new List<string>();
		string text = "";
		string[] array = p.Split('\\');
		foreach (string text2 in array)
		{
			string text3 = ((text.Length > 0) ? (text + "\\") : "") + text2;
			if (text.Length > 0 && Theme.MixedWidth(text3, scale, 0.0222f) > width)
			{
				list.Add(text + "\\");
				text = text2;
			}
			else
			{
				text = text3;
			}
		}
		if (text.Length > 0)
		{
			list.Add(text);
		}
		return list;
	}

	private void DrawWarning()
	{
		(string, string, string[], string, string[]) value = _warning.Value;
		float tw = 0.44f;
		List<string> list = value.Item3.SelectMany((string b) => Wrap(b, 0.27f, tw).Concat(new string[1] { "" })).ToList();
		List<string> list2 = value.Item5.Select((string s, int i) => $"{i + 1}.  {s}").SelectMany((string s) => Wrap(s, 0.27f, tw - 0.01f)).ToList();
		List<string> list3 = (from f in (value.Item4 ?? "").Split('\n')
			where f.Length > 0
			select f).SelectMany((string f) => WrapPath(f, 0.25f, tw - 0.02f).Concat(new string[1] { "" })).ToList();
		if (list3.Count > 0)
		{
			list3.RemoveAt(list3.Count - 1);
		}
		float num = 0.15f + (float)list.Count * 0.0245f + (float)list3.Count * 0.024f + 0.04f + (float)list2.Count * 0.0245f + 0.12f;
		float num2 = 0.25f;
		float num3 = Math.Max(0.05f, 0.5f - num / 2f);
		Theme.InkBehind(num2, num3, 0.5f, num);
		UiDraw.Rect(num2, num3, 0.5f, num, Theme.Panel.r, Theme.Panel.g, Theme.Panel.b, 240);
		(int, int, int) nativeRed = Theme.NativeRed;
		Theme.Hairline(num2, num3, 0.5f, num, nativeRed.Item1, nativeRed.Item2, nativeRed.Item3, 255);
		Theme.Hairline(num2 + 0.003f, num3 + 0.003f * UiDraw.Aspect, 0.494f, num - 0.006f * UiDraw.Aspect, nativeRed.Item1, nativeRed.Item2, nativeRed.Item3, 200);
		Theme.Corners(num2, num3, 0.5f, num);
		UiDraw.Rect(num2, num3, 0.5f, 0.006f, nativeRed.Item1, nativeRed.Item2, nativeRed.Item3, 255);
		float num4 = num3 + 0.022f;
		string text = "enRAGE".ToUpperInvariant();
		UiDraw.TextFont(text, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text, 0.21f) / 2f, num4, 0.21f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		num4 += 0.022f;
		string text2 = Loc.Upper(value.Item1);
		float num5 = 0.48f;
		while (num5 > 0.32f && Theme.CapsWidth(text2, num5) > tw)
		{
			num5 -= 0.02f;
		}
		float num6 = 0.5f - Theme.CapsWidth(text2, num5) / 2f;
		UiDraw.TextFont(text2, UiDraw.TitleFont, num6, num4, num5, nativeRed.Item1, nativeRed.Item2, nativeRed.Item3);
		UiDraw.TextFont(text2, UiDraw.TitleFont, num6 + 0.00052083336f, num4, num5, nativeRed.Item1, nativeRed.Item2, nativeRed.Item3);
		num4 += 0.05f;
		UiDraw.Text(value.Item2, 0.5f - Theme.MixedWidth(value.Item2, 0.25f, 0.0222f) / 2f, num4, 0.25f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		num4 += 0.03f;
		Theme.CenterRule(num2, num4, 0.5f, 0.05f, 150);
		num4 += 0.018f;
		float num7 = num2 + 0.03f;
		foreach (string item in list)
		{
			if (UiDraw.TextSlotsLeft < 8)
			{
				break;
			}
			if (item.Length > 0)
			{
				UiDraw.Text(item, num7, num4, 0.27f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
			}
			num4 += ((item.Length > 0) ? 0.0245f : 0.01225f);
		}
		if (list3.Count > 0 && list3[0].Length > 0)
		{
			float h = (float)list3.Count * 0.024f + 0.012f;
			UiDraw.Rect(num7 - 0.006f, num4 - 0.004f, tw + 0.012f, h, 12, 12, 11, 210);
			Theme.Hairline(num7 - 0.006f, num4 - 0.004f, tw + 0.012f, h, Theme.Warn.r, Theme.Warn.g, Theme.Warn.b, 200);
			foreach (string item2 in list3)
			{
				if (item2.Length > 0)
				{
					UiDraw.Text(item2, num7 + 0.004f, num4 + 0.002f, 0.25f, Theme.Warn.r, Theme.Warn.g, Theme.Warn.b);
				}
				num4 += ((item2.Length > 0) ? 0.024f : 0.01f);
			}
			num4 += 0.022f;
		}
		Theme.Section(Loc.T("welcome.what_to_do", "WHAT TO DO"), num7 - 0.004f, num4, num7 + tw);
		num4 += 0.03f;
		foreach (string item3 in list2)
		{
			if (UiDraw.TextSlotsLeft < 8)
			{
				break;
			}
			UiDraw.Text(item3, num7 + 0.006f, num4, 0.27f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
			num4 += 0.0245f;
		}
		float num8 = 0.17f;
		float num9 = 0.038f;
		float x = 0.5f - num8 / 2f;
		float num10 = num3 + num - 0.05f - num9;
		UiMouse.Region(x, num10, num8, num9, null, delegate
		{
			NemesisMod.UiSound("SELECT");
			Close();
		});
		Theme.SelectBox(x, num10, num8, num9);
		string text3 = Loc.T("welcome.understood_caps", "UNDERSTOOD");
		UiDraw.TextFont(text3, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text3, 0.24f) / 2f, num10 + num9 / 2f - 0.011f, 0.24f, Theme.SelectedText.r, Theme.SelectedText.g, Theme.SelectedText.b);
		List<(string, string)> hints = (XPad.RecentlyUsed ? new List<(string, string)> { ("A", Loc.T("welcome.understood", "Understood")) } : new List<(string, string)> { ("Enter", Loc.T("welcome.understood", "Understood")) });
		Theme.CenterRule(num2, num3 + num - 0.04f, 0.5f, 0.012f, 150);
		Theme.HintRow(num7, num7 + tw, num3 + num - 0.032f, hints, 0.21f, Theme.Text);
	}

	public void OpenWhatsNew()
	{
		IsOpen = true;
		_setup = false;
		_whatsNew = true;
		_page = 0;
	}

	public void ShowWhatsNewFromSetup()
	{
		_guideAfterNews = _thenGuide;
		_setup = false;
		_capturing = false;
		_thenGuide = false;
		_thenWhatsNew = false;
		OnSetupDone?.Invoke();
		_whatsNew = true;
		NemesisMod.UiSound("SELECT");
	}

	// Q24 (13 Dec): the What's new card doubles as "Today's build" - what changed tonight across all the mods. Kill switch [Menu] TodaysBuild=false.
	internal static bool TodaysBuild1043 = true;

	private static Page MakeTodaysBuildPage1043()
	{
		Page page = new Page();
		page.Title = "Today's build - 14 Dec";
		page.Kicker = "Your bug marks from last night, fixed";
		page.Left = new(string, string)[5]
		{
			("Real names on tags", "A caged man's tag shows his real name, never a stranger name, and your own captives are never Witnesses. A captive never names himself as the lead."),
			("Captives never vanish", "Every captive is tracked: caught, tied, escorted, caged or let go. If one is lost you get a line saying who and where, and F2 > Human resources lists every captive."),
			("CPR works", "CPR no longer stops after 8 seconds. A man who is dead stays dead on the card."),
			("Law stays out", "The law stays out of gang fights, even if you start them. No wanted level, and no bounty added during the fight."),
			("Camp raids are fair", "A raider with his hands up counts as beaten. A raid that runs out of time with you in camp ends with nothing taken.")
		};
		page.Right = new(string, string)[5]
		{
			("Guns from loot", "Your men take the guns off the men they loot and put them in the camp armory."),
			("Guns go on you", "A gun you take goes onto you first. Only a spare of a gun you carry goes to the camp chest."),
			("Captives", "Kneel holds until you say Stand up. Held-up men ride back to camp after a fight, and a downed captive never vanishes."),
			("No horse whistle", "Holding H to check someone no longer calls your horse."),
			("Every build", "This card now shows once after every new build. Every change has its own off switch in that mod's .ini.")
		};
		return page;
	}
	private static Page MakeWhatsNewPage()
	{
		if (TodaysBuild1043)
		{
			return MakeTodaysBuildPage1043();
		}
		Page page = new Page();
		page.Title = Loc.T("whatsnew.title", "What's new in {version}", ("version", Theme.FeatureVersion));
		page.Kicker = Loc.T("whatsnew.more_talk_many_fixes", "More talk, many fixes");
		page.Left = new(string, string)[5]
		{
			(Loc.T("whatsnew.outfit_men_talk", "Outfit men talk"), Loc.T("whatsnew.hold_talk_on_an_outfits", "Hold Talk on an outfit's man in town. He keeps his outfit's secrets, but you can ask what his problem is, say sorry or settle it.")),
			(Loc.T("whatsnew.walk_and_question", "Walk and question"), Loc.T("whatsnew.walk_around_while_you_question", "Walk around while you question a man, gun up or down. Leave him unwatched too long and he makes his move, the way his temper says.")),
			(Loc.T("whatsnew.in_the_saddle", "In the saddle"), Loc.T("whatsnew.question_a_rider_from_your", "Question a rider from your own saddle. A gun on his horse counts as a gun on him.")),
			(Loc.T("whatsnew.witnesses", "Witnesses"), Loc.T("whatsnew.someone_who_saw_what_you", "Someone who saw what you did knows your face when you talk, and says so. Some won't talk at all until the fear wears off.")),
			(Loc.T("whatsnew.your_money_back", "Your money back"), Loc.T("whatsnew.money_you_hand_someone_stays", "Money you hand someone stays on him while he's around. Loot him, dead, knocked out or tied up, and you take it back."))
		};
		page.Right = new(string, string)[5]
		{
			(Loc.T("whatsnew.seven_languages", "Seven languages"), Loc.T("whatsnew.turkish_joins_the_six", "Turkish joins the six: pick Türkçe under Language on the Settings card. Translated pages leave far less English behind now.")),
			(Loc.T("whatsnew.outfits_can_fall", "Outfits can fall"), Loc.T("whatsnew.turn_it_off_and_a", "Turn it off and a broken outfit regroups with a few new men instead of being finished. Turn it on again before anyone joins and it's gone.")),
			(Loc.T("whatsnew.settings_tabs", "Settings tabs"), Loc.T("whatsnew.settings_systems", "The Settings card has a tab per section. Its Systems tab turns whole parts of the mod on or off - camps, wars, patrols, relatives and more - or all at once with the Light preset, and sets how much of a treasury you keep.")),
			(Loc.T("whatsnew.fixes", "Fixes"), Loc.T("whatsnew.patrols_stay_out_of_rivers", "Patrols stay out of rivers, lawmen leave your hogtied men be, no more crowds of Colms, and closing a menu with B no longer swings.")),
			(Loc.T("whatsnew.also_in_096", "Also in 0.9.6"), Loc.T("whatsnew.life_stories_talking_to_anyone", "Life stories, talking to anyone in town, families, town newspapers, the Army's orders and camps you find. The guide has it all."))
		};
		return page;
	}

	private static string SectionText(string s)
	{
		return s switch
		{
			"On screen" => Loc.T("setup.section.on_screen", "On screen"), 
			"The world" => Loc.T("setup.section.the_world", "The world"), 
			"Systems" => Loc.T("setup.section.systems", "Systems"), 
			"Combat" => Loc.T("setup.section.combat", "Combat"), 
			"People" => Loc.T("setup.section.people", "People"), 
			"Your story" => Loc.T("setup.section.your_story", "Your story"), 
			"Controls" => Loc.T("setup.section.controls", "Controls"), 
			"More" => Loc.T("setup.section.more", "More"), 
			_ => s ?? "", 
		};
	}

	internal static (AskTag tag, string label, string text) AskOff(string text, string label = null)
	{
		return (tag: AskTag.Off, label: label ?? Loc.T("ask.turns_off", "Turns off"), text: text);
	}

	internal static (AskTag tag, string label, string text) AskOn(string text, string label = null)
	{
		return (tag: AskTag.On, label: label ?? Loc.T("ask.turns_on", "Turns on"), text: text);
	}

	internal static (AskTag tag, string label, string text) AskStays(string text, string label = null)
	{
		return (tag: AskTag.Stays, label: label ?? Loc.T("ask.stays", "Stays"), text: text);
	}

	internal static (AskTag tag, string label, string text) AskNote(string text, string label = null)
	{
		return (tag: AskTag.Note, label: label ?? Loc.T("ask.note", "Note"), text: text);
	}

	internal static string Ask(string title, string button, params (AskTag tag, string label, string text)[] lines)
	{
		return string.Concat("\u0001", title, "\u0002", button, string.Concat(lines.Where(((AskTag tag, string label, string text) l) => !string.IsNullOrEmpty(l.text)).Select(delegate((AskTag tag, string label, string text) l)
		{
			string[] obj = new string[6] { "\u0002", null, null, null, null, null };
			int item = (int)l.tag;
			obj[1] = item.ToString();
			obj[2] = "\u0003";
			obj[3] = l.label;
			obj[4] = "\u0003";
			obj[5] = l.text;
			return string.Concat(obj);
		})));
	}

	private static bool ParseAsk(string s, out string title, out string button, out List<(AskTag tag, string label, string text)> lines)
	{
		title = (button = null);
		lines = null;
		if (string.IsNullOrEmpty(s) || s[0] != '\u0001')
		{
			return false;
		}
		string[] array = s.Substring(1).Split('\u0002');
		title = array[0];
		button = ((array.Length > 1) ? array[1] : null);
		lines = new List<(AskTag, string, string)>();
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\u0003');
			if (array2.Length == 3 && int.TryParse(array2[0], out var result))
			{
				lines.Add(((AskTag)result, array2[1], array2[2]));
			}
		}
		return true;
	}

	internal static string AskPlain(string s)
	{
		if (!ParseAsk(s, out string title, out string button, out List<(AskTag, string, string)> lines))
		{
			return s;
		}
		return title + " " + string.Join(" ", lines.Select<(AskTag, string, string), string>(((AskTag tag, string label, string text) l) => "[" + l.label + "] " + l.text)) + " (" + button + ")";
	}

	public void AskFollowUp(string label, string text, Action yes, Func<string> doneValue, bool yesPicked = true)
	{
		_askRow = new SetupRow
		{
			Section = "",
			Label = label,
			Change = delegate
			{
				yes();
			},
			Value = (doneValue ?? ((Func<string>)(() => "")))
		};
		_askDir = 1;
		_askText = text;
		_askYes = yesPicked;
		Log?.Invoke("SETUP asked (follow-up): " + label + " - " + AskPlain(text));
	}

	public void OpenQuestion(string title, string text, string yes, string no, bool yesPicked, Action<bool> answer, bool closeAnswer = false)
	{
		_qAnswer = answer;
		_qTitle = title;
		_qYes = yes;
		_qNo = no;
		_qClose = closeAnswer;
		_askText = text;
		_askYes = yesPicked;
		_askRow = null;
		_warning = null;
		_setup = false;
		_whatsNew = false;
		_capturing = false;
		IsOpen = true;
		Log?.Invoke("QUESTION asked: " + title + " - " + AskPlain(text));
	}

	public void OpenSetup(bool thenGuide, bool thenWhatsNew = false)
	{
		_rows = SetupRows?.Invoke() ?? new List<SetupRow>();
		_rowsLang = Loc.Version;
		_askRow = null;
		_setup = true;
		_whatsNew = false;
		_readSomething = false;
		_thenGuide = thenGuide;
		_thenWhatsNew = thenWhatsNew && !thenGuide;
		_capturing = false;
		_row = 0;
		_tab = 0;
		_setupNote = "";
		_page = 0;
		IsOpen = true;
	}

	public void CloseSetup()
	{
		bool num = _thenGuide || _thenWhatsNew;
		_thenGuide = false;
		_thenWhatsNew = false;
		_setup = false;
		_capturing = false;
		_askRow = null;
		OnSetupDone?.Invoke();
		if (num)
		{
			IsOpen = false;
		}
		else
		{
			Close();
		}
	}

	private void FinishSetup()
	{
		_setup = false;
		_capturing = false;
		_askRow = null;
		OnSetupDone?.Invoke();
		if (_thenGuide)
		{
			_page = 0;
			_readSomething = true;
			NemesisMod.UiSound("SELECT");
		}
		else if (_thenWhatsNew)
		{
			_thenWhatsNew = false;
			_whatsNew = true;
			NemesisMod.UiSound("SELECT");
		}
		else
		{
			Close();
		}
	}

	public void Capture(Keys code, Keys mods)
	{
		if (!_capturing)
		{
			return;
		}
		switch (code)
		{
		case Keys.ShiftKey:
		case Keys.ControlKey:
		case Keys.Menu:
		case Keys.LShiftKey:
		case Keys.RShiftKey:
		case Keys.LControlKey:
		case Keys.RControlKey:
		case Keys.LMenu:
		case Keys.RMenu:
			return;
		case Keys.Back:
		case Keys.Escape:
			_capturing = false;
			_setupNote = Loc.T("setup.menu_key_unchanged", "Menu key unchanged");
			return;
		}
		string text = KeyCombo.Problem("RosterMenu", code | mods);
		if (text != null)
		{
			_setupNote = text;
			return;
		}
		_capturing = false;
		SetMenuKey?.Invoke(code | mods);
		_setupNote = Loc.T("setup.menu_key", "Menu key: {key}", ("key", KeyCombo.Name(code | mods)));
		NemesisMod.UiSound("SELECT");
	}

	private bool SetupKey(Keys key)
	{
		if (_askRow != null)
		{
			return AskKey(key);
		}
		if (_rows.Count == 0)
		{
			FinishSetup();
			return true;
		}
		if (_capturing)
		{
			_capturing = false;
			_setupNote = Loc.T("setup.menu_key_unchanged", "Menu key unchanged");
			return true;
		}
		SetupRow setupRow = _rows[Math.Min(_row, _rows.Count - 1)];
		switch (key)
		{
		case Keys.Up:
		case Keys.W:
			StepRow(-1);
			break;
		case Keys.Down:
		case Keys.S:
			StepRow(1);
			break;
		case Keys.Prior:
		case Keys.Q:
			SwitchTab(-1);
			break;
		case Keys.Next:
		case Keys.E:
			SwitchTab(1);
			break;
		case Keys.Left:
		case Keys.A:
			ChangeRow(setupRow, -1);
			break;
		case Keys.Right:
		case Keys.D:
			ChangeRow(setupRow, 1);
			break;
		case Keys.Return:
		case Keys.Space:
			if (setupRow.IsStart)
			{
				FinishSetup();
			}
			else if (setupRow.Run != null)
			{
				NemesisMod.UiSound("SELECT");
				setupRow.Run();
			}
			else if (setupRow.IsKey)
			{
				_capturing = true;
				_setupNote = (XPad.RecentlyUsed ? Loc.T("setup.press_a_keyboard_key_or", "Press a keyboard key (or Escape) - the controller has its own row below") : Loc.T("setup.press_the_new_key_hold", "Press the new key - hold Shift / Ctrl / Alt for a combination (Escape cancels)"));
			}
			else
			{
				ChangeRow(setupRow, 1);
			}
			break;
		case Keys.Back:
		case Keys.Escape:
			NemesisMod.UiSound("BACK");
			FinishSetup();
			break;
		}
		return true;
	}

	private void ChangeRow(SetupRow r, int dir)
	{
		if (r.Change == null)
		{
			return;
		}
		string text = r.Locked?.Invoke();
		if (text != null)
		{
			_setupNote = text;
			NemesisMod.UiSound("BACK");
			Log?.Invoke("SETUP " + r.Label + " can't change: " + text);
			return;
		}
		string text2 = r.Confirm?.Invoke(dir);
		if (text2 != null)
		{
			_askRow = r;
			_askDir = dir;
			_askText = text2;
			_askYes = false;
			NemesisMod.UiSound("SELECT");
			Log?.Invoke("SETUP asked: " + r.Label + " (" + r.Value?.Invoke() + ") - " + AskPlain(text2));
		}
		else
		{
			r.Change(dir);
			NemesisMod.UiSound((dir < 0) ? "NAV_LEFT" : "NAV_RIGHT");
		}
	}

	private bool AskKey(Keys key)
	{
		switch (key)
		{
		case Keys.Left:
		case Keys.Up:
		case Keys.Right:
		case Keys.Down:
		case Keys.A:
		case Keys.D:
		case Keys.S:
		case Keys.W:
			_askYes = !_askYes;
			NemesisMod.UiSound(_askYes ? "NAV_LEFT" : "NAV_RIGHT");
			break;
		case Keys.Return:
		case Keys.Space:
			Answer(_askYes);
			break;
		case Keys.Back:
		case Keys.Escape:
			Answer(_qAnswer != null && _qClose);
			break;
		}
		return true;
	}

	private void Answer(bool yes)
	{
		if (_qAnswer != null)
		{
			Action<bool> qAnswer = _qAnswer;
			string text = (yes ? _qYes : _qNo);
			_qAnswer = null;
			_askText = null;
			IsOpen = false;
			Log?.Invoke("QUESTION answered: " + _qTitle + " - " + text);
			NemesisMod.UiSound(yes ? "SELECT" : "BACK");
			qAnswer(yes);
			return;
		}
		SetupRow askRow = _askRow;
		int askDir = _askDir;
		_askRow = null;
		_askText = null;
		if (askRow != null)
		{
			Log?.Invoke("SETUP answered " + (yes ? "Yes" : "No") + ": " + askRow.Label);
			if (yes)
			{
				askRow.Change(askDir);
				_setupNote = Loc.T("setup.note_value", "{setting}: {value}", ("setting", askRow.Label), ("value", askRow.Value?.Invoke()));
				NemesisMod.UiSound("SELECT");
			}
			else
			{
				_setupNote = Loc.T("setup.note_unchanged", "{setting}: unchanged", ("setting", askRow.Label));
				NemesisMod.UiSound("BACK");
			}
		}
	}

	private List<string> SetupTabs()
	{
		return (from r in _rows
			where !r.IsStart
			select r.Section).Distinct().ToList();
	}

	private List<int> TabRows(string sec)
	{
		return (from i in Enumerable.Range(0, _rows.Count)
			where !_rows[i].IsStart && _rows[i].Section == sec
			select i).ToList();
	}

	private List<int> NavRows(string sec)
	{
		return (from i in TabRows(sec)
			where !_rows[i].IsHeader
			select i).ToList();
	}

	private void SwitchTab(int dir)
	{
		List<string> list = SetupTabs();
		if (list.Count != 0)
		{
			_tab = ((_tab + dir) % list.Count + list.Count) % list.Count;
			List<int> list2 = NavRows(list[_tab]);
			if (list2.Count > 0)
			{
				_row = list2[0];
			}
			_setupNote = "";
			NemesisMod.UiSound((dir < 0) ? "NAV_LEFT" : "NAV_RIGHT");
		}
	}

	private void StepRow(int dir)
	{
		List<string> list = SetupTabs();
		List<int> list2 = ((list.Count == 0) ? new List<int>() : NavRows(list[Math.Min(_tab, list.Count - 1)]));
		int num = _rows.FindIndex((SetupRow r) => r.IsStart);
		if (num >= 0)
		{
			list2.Add(num);
		}
		if (list2.Count != 0)
		{
			int num2 = list2.IndexOf(_row);
			_row = list2[(num2 >= 0) ? (((num2 + dir) % list2.Count + list2.Count) % list2.Count) : 0];
			_setupNote = "";
			NemesisMod.UiSound((dir < 0) ? "NAV_UP" : "NAV_DOWN");
		}
	}

	private void DrawSetup()
	{
		if (_askRow != null)
		{
			DrawAsk();
			return;
		}
		List<string> list = SetupTabs();
		if (_tab >= list.Count)
		{
			_tab = 0;
		}
		float num = ((list.Count == 0) ? 0f : ((IEnumerable<string>)list).Max((Func<string, float>)TabH));
		float num2 = 0.121999994f + num + 0.012f + 0.072f + 0.052f + 0.044f;
		float num3 = 0.26999998f;
		float num4 = Math.Max(0.03f, 0.5f - num2 / 2f);
		Theme.InkBehind(num3, num4, 0.46f, num2);
		UiDraw.Rect(num3, num4, 0.46f, num2, Theme.Panel.r, Theme.Panel.g, Theme.Panel.b, 232);
		Theme.Hairline(num3, num4, 0.46f, num2, Theme.Border.r, Theme.Border.g, Theme.Border.b, 230);
		Theme.Corners(num3, num4, 0.46f, num2);
		float num5 = num4 + 0.016f;
		string text = "enRAGE".ToUpperInvariant();
		UiDraw.TextFont(text, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text, 0.2f) / 2f, num5, 0.2f, Theme.NativeRed.r, Theme.NativeRed.g, Theme.NativeRed.b);
		num5 += 0.02f;
		string text2 = Loc.T("setup.title", "SETTINGS");
		UiDraw.TextFont(text2, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text2, 0.4f) / 2f, num5, 0.4f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		UiDraw.TextFont(text2, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text2, 0.4f) / 2f + 0.00052083336f, num5, 0.4f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		num5 += 0.04f;
		float num6 = num3 + 0.02f;
		float num7 = 0.42000002f;
		bool recentlyUsed = XPad.RecentlyUsed;
		string key = (recentlyUsed ? "LB" : "Q");
		string key2 = (recentlyUsed ? "RB" : "E");
		List<string> list2 = list.Select((string s) => Loc.Upper(SectionText(s))).ToList();
		float num8 = num7 - Theme.GlyphWidth(key) - Theme.GlyphWidth(key2) - 0.028f;
		float ts;
		for (ts = 0.27f; ts > 0.16f && list2.Sum((string n) => Theme.CapsWidth(n, ts)) + 0.016f * (float)Math.Max(0, list2.Count - 1) > num8; ts -= 0.01f)
		{
		}
		float num9 = list2.Sum((string n) => Theme.CapsWidth(n, ts)) + 0.016f * (float)Math.Max(0, list2.Count - 1);
		float num10 = num5 + 0.004f;
		UiMouse.KeyRegion(num6 - 0.004f, num10 - 0.004f, Theme.GlyphWidth(key) + 0.008f, 0.03f, Keys.Q);
		Theme.Glyph(key, num6, num10 + 0.002f);
		UiMouse.KeyRegion(num6 + num7 - Theme.GlyphWidth(key2) - 0.004f, num10 - 0.004f, Theme.GlyphWidth(key2) + 0.008f, 0.03f, Keys.E);
		Theme.Glyph(key2, num6 + num7 - Theme.GlyphWidth(key2), num10 + 0.002f);
		float num11 = 0.5f - num9 / 2f;
		float y = num10 + 0.002f + 0.011f - ts * 0.0375f;
		for (int j = 0; j < list2.Count; j++)
		{
			float num12 = Theme.CapsWidth(list2[j], ts);
			Theme.DrawTab(list2[j], num11, y, ts, j == _tab);
			int tk = j;
			UiMouse.Region(num11 - 0.004f, num10 - 0.004f, num12 + 0.008f, 0.03f, null, delegate
			{
				if (_tab != tk)
				{
					SwitchTab(tk - _tab);
				}
			});
			num11 += num12 + 0.016f;
		}
		num5 += 0.036f;
		Theme.CenterRule(num3, num5, 0.46f, 0.012f, 150);
		num5 += 0.01f;
		float num13 = num5;
		if (list.Count > 0)
		{
			foreach (int item in TabRows(list[_tab]))
			{
				SetupRow setupRow = _rows[item];
				if (setupRow.IsHeader)
				{
					string text3 = Loc.Upper(setupRow.Label);
					float y2 = num5 + 0.015f - 0.0075000003f + 0.003f;
					UiDraw.TextFont(text3, UiDraw.TitleFont, num6 + 0.004f, y2, 0.2f, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b);
					float num14 = Theme.CapsWidth(text3, 0.2f) + 0.012f;
					Theme.HRule(num6 + 0.004f + num14, num5 + 0.015f + 0.003f, Math.Max(0f, num7 - num14 - 0.008f), Theme.Faint.r, Theme.Faint.g, Theme.Faint.b, 90);
					num5 += 0.03f;
					continue;
				}
				bool flag = item == _row;
				int ri = item;
				bool flag2 = setupRow.Dimmed?.Invoke() ?? false;
				UiMouse.Region(num6, num5, num7, 0.036f, delegate
				{
					if (_row == ri)
					{
						return false;
					}
					_row = ri;
					return true;
				}, delegate
				{
					_row = ri;
					SetupKey(Keys.Return);
				});
				if (flag)
				{
					Theme.SelectBox(num6, num5, num7, 0.036f);
				}
				(int, int, int) tuple = (flag ? Theme.SelectedText : (flag2 ? Theme.Faint : Theme.Text));
				float y3 = num5 + 0.018f - 0.012759999f;
				UiDraw.Text(setupRow.Label, num6 + 0.01f, y3, 0.29f, tuple.Item1, tuple.Item2, tuple.Item3);
				string text4 = ((_capturing && flag) ? Loc.T("setup.press_a_key", "press a key...") : (setupRow.Value?.Invoke() ?? ""));
				(int, int, int) tuple2 = (flag ? Theme.SelectedText : (flag2 ? Theme.Faint : ((text4 == Loc.T("setup.off", "Off")) ? Theme.Dim : Theme.Gold)));
				float num15 = Theme.MixedWidth(text4, 0.29f, 0.0222f);
				float num16 = num6 + num7 - 0.01f - num15;
				if (!setupRow.IsKey && setupRow.Run == null && !(_capturing && flag))
				{
					(int, int, int) c = (flag ? Theme.SelectedText : Theme.Faint);
					float num17 = 0.016f;
					float num18 = num17 / UiDraw.Aspect;
					float cy = num5 + 0.018f;
					float num19 = num6 + num7 - 0.01f - num18 / 2f;
					Theme.MenuArrow(Theme.ArrowDir.Right, num19, cy, num17, c);
					num16 = num19 - num18 / 2f - 0.006f - num15;
					Theme.MenuArrow(Theme.ArrowDir.Left, num16 - 0.006f - num18 / 2f, cy, num17, c);
				}
				UiDraw.Text(text4, num16, y3, 0.29f, tuple2.Item1, tuple2.Item2, tuple2.Item3);
				num5 += 0.04f;
			}
		}
		num5 = num13 + num;
		num5 += 0.008f;
		Theme.HRule(num6, num5, num7, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b, 160);
		num5 += 0.008f;
		SetupRow setupRow2 = ((_rows.Count > 0) ? _rows[Math.Min(_row, _rows.Count - 1)] : null);
		string s2 = ((_setupNote != "") ? _setupNote : KeyCombo.Keyed(setupRow2?.Help ?? ""));
		(int, int, int) tuple3 = ((_setupNote != "") ? Theme.Warn : Theme.Dim);
		foreach (string item2 in Wrap(s2, 0.24f, num7).Take(3))
		{
			UiDraw.Text(item2, num6, num5, 0.24f, tuple3.Item1, tuple3.Item2, tuple3.Item3);
			num5 += 0.022f;
		}
		num5 = Math.Max(num5, num4 + num2 - 0.094f);
		int si = _rows.FindIndex((SetupRow r) => r.IsStart);
		if (si >= 0)
		{
			bool flag3 = _row == si;
			float num20 = 0.16f;
			float num21 = 0.034f;
			float x = 0.5f - num20 / 2f;
			UiMouse.Region(x, num5, num20, num21, delegate
			{
				if (_row == si)
				{
					return false;
				}
				_row = si;
				return true;
			}, delegate
			{
				_row = si;
				SetupKey(Keys.Return);
			});
			if (flag3)
			{
				Theme.SelectBox(x, num5, num20, num21);
			}
			else
			{
				Theme.Hairline(x, num5, num20, num21, Theme.Border.r, Theme.Border.g, Theme.Border.b, 230);
			}
			string text5 = (_thenGuide ? Loc.T("setup.confirm_on_to_the_guide", "CONFIRM - ON TO THE GUIDE") : Loc.T("setup.confirm", "CONFIRM"));
			float num22 = 0.23f;
			while (num22 > 0.17f && Theme.CapsWidth(text5, num22) > num20 - 0.012f)
			{
				num22 -= 0.01f;
			}
			(int, int, int) tuple4 = (flag3 ? Theme.SelectedText : Theme.Title);
			UiDraw.TextFont(text5, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text5, num22) / 2f, num5 + num21 / 2f - 0.01f, num22, tuple4.Item1, tuple4.Item2, tuple4.Item3);
		}
		List<(string, string)> hints = (recentlyUsed ? new List<(string, string)>
		{
			("D-pad", Loc.T("hint.choose", "Choose")),
			("LB/RB", Loc.T("hint.section", "Section")),
			("A", Theme.HintSelect),
			("B", Loc.T("hint.confirm_back", "Confirm & Back"))
		} : new List<(string, string)>
		{
			("Up/Down", Loc.T("hint.choose", "Choose")),
			("Left/Right", Loc.T("hint.change", "Change")),
			("Q/E", Loc.T("hint.section", "Section")),
			("Enter", Theme.HintSelect),
			("Backspace", Loc.T("hint.confirm_back", "Confirm & Back"))
		});
		Theme.CenterRule(num3, num4 + num2 - 0.04f, 0.46f, 0.012f, 150);
		Theme.HintRow(num6, num6 + num7, num4 + num2 - 0.032f, hints, 0.21f, Theme.Text);
		float TabH(string sec)
		{
			return TabRows(sec).Sum((int i) => (!_rows[i].IsHeader) ? 0.04f : 0.03f);
		}
	}

	private static string Tidy(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1).ToLowerInvariant();
		}
		return s;
	}

	private void DrawAsk()
	{
		float num = 0.392f;
		string title;
		string button;
		List<(AskTag, string, string)> lines;
		bool flag = ParseAsk(_askText, out title, out button, out lines);
		float val = ((flag && lines.Count > 0) ? (lines.Max<(AskTag, string, string)>(((AskTag tag, string label, string text) l) => Theme.CapsWidth(Loc.Upper(l.label), 0.22f)) + 0.014f) : 0f);
		val = Math.Min(val, num * 0.4f);
		List<(string, AskTag, string)> list = new List<(string, AskTag, string)>();
		if (flag)
		{
			foreach (var item2 in lines)
			{
				List<string> list2 = Wrap(item2.Item3, 0.27f, num - val);
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(((i == 0) ? Loc.Upper(item2.Item2) : null, item2.Item1, list2[i]));
				}
			}
		}
		else
		{
			foreach (string item3 in Wrap(_askText ?? "", 0.27f, num))
			{
				list.Add((null, AskTag.Note, item3));
			}
		}
		if (list.Count > 12)
		{
			list = list.Take(12).ToList();
		}
		int num2 = (flag ? Math.Max(0, lines.Count - 1) : 0);
		float num3 = 0.092f + (float)list.Count * 0.026f + (float)num2 * 0.006f + 0.02f + 0.038f + 0.014f + 0.046f;
		float num4 = 0.28f;
		float num5 = 0.5f - num3 / 2f;
		float num6 = num4 + 0.024f;
		Theme.InkBehind(num4, num5, 0.44f, num3);
		UiDraw.Rect(num4, num5, 0.44f, num3, Theme.Panel.r, Theme.Panel.g, Theme.Panel.b, 232);
		Theme.Hairline(num4, num5, 0.44f, num3, Theme.Border.r, Theme.Border.g, Theme.Border.b, 230);
		Theme.Corners(num4, num5, 0.44f, num3);
		UiMouse.Region(0f, 0f, 1f, 1f, () => false);
		float num7 = num5 + 0.016f;
		string text = "enRAGE".ToUpperInvariant();
		UiDraw.TextFont(text, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text, 0.2f) / 2f, num7, 0.2f, Theme.NativeRed.r, Theme.NativeRed.g, Theme.NativeRed.b);
		num7 += 0.02f;
		string text2 = Loc.Upper((flag && !string.IsNullOrEmpty(title)) ? title : (_askRow?.Label ?? _qTitle ?? ""));
		float num8 = 0.4f;
		while (num8 > 0.24f && Theme.CapsWidth(text2, num8) > num)
		{
			num8 -= 0.02f;
		}
		float num9 = 0.5f - Theme.CapsWidth(text2, num8) / 2f;
		UiDraw.TextFont(text2, UiDraw.TitleFont, num9, num7, num8, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		UiDraw.TextFont(text2, UiDraw.TitleFont, num9 + 0.00052083336f, num7, num8, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		num7 += 0.044f;
		Theme.HRule(num6, num7, num, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b, 160);
		num7 += 0.012f;
		for (int j = 0; j < list.Count; j++)
		{
			var (text3, askTag, text4) = list[j];
			if (text3 != null && j > 0)
			{
				num7 += 0.006f;
			}
			if (text3 != null)
			{
				(int, int, int) tuple2 = askTag switch
				{
					AskTag.On => Theme.Gold, 
					AskTag.Off => Theme.NativeRed, 
					_ => Theme.Dim, 
				};
				float num10 = 0.22f;
				while (num10 > 0.15f && Theme.CapsWidth(text3, num10) > val - 0.014f)
				{
					num10 -= 0.01f;
				}
				float y = num7 + (0.27f - num10) * 0.04f;
				UiDraw.TextFont(text3, UiDraw.TitleFont, num6, y, num10, tuple2.Item1, tuple2.Item2, tuple2.Item3);
				UiDraw.TextFont(text3, UiDraw.TitleFont, num6 + 0.00052083336f, y, num10, tuple2.Item1, tuple2.Item2, tuple2.Item3);
			}
			(int, int, int) tuple3 = ((flag && (askTag == AskTag.Off || askTag == AskTag.On)) ? Theme.Title : Theme.Text);
			UiDraw.Text(text4, num6 + val, num7, 0.27f, tuple3.Item1, tuple3.Item2, tuple3.Item3);
			num7 += 0.026f;
		}
		num7 += 0.02f;
		string s = ((_qAnswer != null) ? (_qYes ?? button ?? Loc.T("setup.yes", "YES")) : (button ?? Loc.T("setup.yes", "YES")));
		string s2 = ((_qAnswer != null) ? (_qNo ?? Loc.T("setup.no", "NO")) : (flag ? Loc.T("ask.cancel", "CANCEL") : Loc.T("setup.no", "NO")));
		s = Loc.Upper(s);
		s2 = Loc.Upper(s2);
		float num11 = 0.26f;
		float num12 = Math.Max(0.14f, Math.Max(Theme.CapsWidth(s, num11), Theme.CapsWidth(s2, num11)) + 0.03f);
		while (2f * num12 + 0.016f > num && num11 > 0.19f)
		{
			num11 -= 0.01f;
			num12 = Math.Max(0.14f, Math.Max(Theme.CapsWidth(s, num11), Theme.CapsWidth(s2, num11)) + 0.03f);
		}
		float num13 = 0.5f - (2f * num12 + 0.016f) / 2f;
		for (int k = 0; k < 2; k++)
		{
			bool yes = k == 0;
			bool num14 = yes == _askYes;
			float num15 = num13 + (float)k * (num12 + 0.016f);
			UiMouse.Region(num15, num7, num12, 0.038f, delegate
			{
				if (_askYes == yes)
				{
					return false;
				}
				_askYes = yes;
				return true;
			}, delegate
			{
				Answer(yes);
			});
			if (num14)
			{
				Theme.SelectBox(num15, num7, num12, 0.038f);
			}
			else
			{
				Theme.Hairline(num15, num7, num12, 0.038f, Theme.Border.r, Theme.Border.g, Theme.Border.b, 230);
			}
			string text5 = (yes ? s : s2);
			(int, int, int) tuple4 = (num14 ? Theme.SelectedText : Theme.Title);
			UiDraw.TextFont(text5, UiDraw.TitleFont, num15 + num12 / 2f - Theme.CapsWidth(text5, num11) / 2f, num7 + 0.019f - num11 * 0.045f, num11, tuple4.Item1, tuple4.Item2, tuple4.Item3);
		}
		string item = ((_qAnswer != null) ? Tidy(_qClose ? s : s2) : (flag ? Tidy(s2) : Loc.T("setup.no_2", "No")));
		List<(string, string)> hints = (XPad.RecentlyUsed ? new List<(string, string)>
		{
			("D-pad", Loc.T("hint.choose", "Choose")),
			("A", Theme.HintSelect),
			("B", item)
		} : new List<(string, string)>
		{
			("Left/Right", Loc.T("hint.choose", "Choose")),
			("Enter", Theme.HintSelect),
			("Backspace", item)
		});
		Theme.CenterRule(num4, num5 + num3 - 0.04f, 0.44f, 0.012f, 150);
		Theme.HintRow(num6, num6 + num, num5 + num3 - 0.032f, hints, 0.21f, Theme.Text);
	}

	private void DrawWhatsNew()
	{
		Page whatsNewPage = WhatsNewPage;
		float colW = 0.3f;
		float num = Math.Max(ColH(whatsNewPage.Left), ColH(whatsNewPage.Right));
		float num2 = 0.112f + num + 0.06f + 0.046f;
		float num3 = 0.13999999f;
		float num4 = Math.Max(0.05f, 0.5f - num2 / 2f);
		Theme.InkBehind(num3, num4, 0.72f, num2);
		UiDraw.Rect(num3, num4, 0.72f, num2, Theme.Panel.r, Theme.Panel.g, Theme.Panel.b, 232);
		Theme.Hairline(num3, num4, 0.72f, num2, Theme.Border.r, Theme.Border.g, Theme.Border.b, 230);
		Theme.Corners(num3, num4, 0.72f, num2);
		float cy = num4 + 0.018f;
		string text = "enRAGE".ToUpperInvariant();
		UiDraw.TextFont(text, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text, 0.21f) / 2f, cy, 0.21f, Theme.NativeRed.r, Theme.NativeRed.g, Theme.NativeRed.b);
		cy += 0.021f;
		string text2 = Loc.T("whatsnew.title_caps", "WHAT'S NEW");
		float num5 = 0.5f - Theme.CapsWidth(text2, 0.44f) / 2f;
		UiDraw.TextFont(text2, UiDraw.TitleFont, num5, cy, 0.44f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		UiDraw.TextFont(text2, UiDraw.TitleFont, num5 + 0.00052083336f, cy, 0.44f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		cy += 0.044f;
		string text3 = Loc.T("whatsnew.version", "Version {version}  -  {kicker}", ("version", Theme.ModVersion), ("kicker", whatsNewPage.Kicker));
		UiDraw.Text(text3, 0.5f - Theme.MixedWidth(text3, 0.23f, 0.0222f) / 2f, cy, 0.23f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		cy += 0.026f;
		Theme.CenterRule(num3, cy, 0.72f, 0.05f, 150);
		cy += 0.016f;
		float num6 = num3 + 0.036f;
		float cx2 = num6 + colW + 0.048f;
		Col(whatsNewPage.Left, num6);
		Col(whatsNewPage.Right, cx2);
		Theme.VRule(num6 + colW + 0.024f, cy, num - 0.026f, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b, 120);
		float num7 = 0.15f;
		float num8 = 0.036f;
		float x = 0.5f - num7 / 2f;
		float num9 = num4 + num2 - 0.046f - num8 - 0.012f;
		UiMouse.Region(x, num9, num7, num8, null, delegate
		{
			NemesisMod.UiSound("SELECT");
			Close();
		});
		Theme.SelectBox(x, num9, num7, num8);
		string text4 = Loc.T("whatsnew.continue_caps", "CONTINUE");
		UiDraw.TextFont(text4, UiDraw.TitleFont, 0.5f - Theme.CapsWidth(text4, 0.24f) / 2f, num9 + num8 / 2f - 0.011f, 0.24f, Theme.SelectedText.r, Theme.SelectedText.g, Theme.SelectedText.b);
		List<(string, string)> hints = (XPad.RecentlyUsed ? new List<(string, string)>
		{
			("A", Loc.T("hint.continue", "Continue")),
			("B", Theme.HintClose)
		} : new List<(string, string)>
		{
			("Enter", Loc.T("hint.continue", "Continue")),
			("Backspace", Theme.HintClose)
		});
		Theme.CenterRule(num3, num4 + num2 - 0.042f, 0.72f, 0.012f, 150);
		Theme.HintRow(num6, num6 + 2f * colW + 0.048f, num4 + num2 - 0.034f, hints, 0.21f, Theme.Text);
		void Col((string head, string body)[] secs, float cx)
		{
			float num10 = cy;
			for (int i = 0; i < secs.Length; i++)
			{
				var (s2, s3) = secs[i];
				if (UiDraw.TextSlotsLeft < 8)
				{
					break;
				}
				Theme.Section(Loc.Upper(s2), cx - 0.004f, num10, cx + colW);
				num10 += 0.034f;
				foreach (string item in Wrap(KeyCombo.Keyed(s3), 0.285f, colW))
				{
					UiDraw.Text(item, cx, num10, 0.285f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
					num10 += 0.029f;
				}
				num10 += 0.026f;
			}
		}
		float ColH((string head, string body)[] secs)
		{
			return secs.Sum(((string head, string body) s) => 0.034f + (float)Wrap(KeyCombo.Keyed(s.body), 0.285f, colW).Count * 0.029f + 0.026f);
		}
	}

	public bool HandleKey(Keys key)
	{
		if (!IsOpen)
		{
			return false;
		}
		if (_qAnswer != null)
		{
			return AskKey(key);
		}
		if (_warning.HasValue)
		{
			if (key == Keys.Return || key == Keys.Space || key == Keys.Back || key == Keys.Escape)
			{
				NemesisMod.UiSound("SELECT");
				Close();
			}
			return true;
		}
		if (_setup)
		{
			return SetupKey(key);
		}
		if (_whatsNew)
		{
			switch (key)
			{
			case Keys.Return:
			case Keys.Space:
				NemesisMod.UiSound("SELECT");
				Close();
				break;
			case Keys.Back:
			case Keys.Escape:
				NemesisMod.UiSound("BACK");
				Close();
				break;
			}
			return true;
		}
		switch (key)
		{
		case Keys.Prior:
		case Keys.Left:
		case Keys.A:
		case Keys.Q:
			if (_page > 0)
			{
				_page--;
				NemesisMod.UiSound("NAV_LEFT");
			}
			break;
		case Keys.Next:
		case Keys.Right:
		case Keys.D:
		case Keys.E:
			if (_page < Pages.Length - 1)
			{
				_page++;
				NemesisMod.UiSound("NAV_RIGHT");
			}
			break;
		case Keys.Return:
		case Keys.Space:
			if (_page < Pages.Length - 1)
			{
				_page++;
				NemesisMod.UiSound("NAV_RIGHT");
			}
			else
			{
				NemesisMod.UiSound("SELECT");
				Close();
			}
			break;
		case Keys.Home:
			_page = 0;
			break;
		case Keys.End:
			_page = Pages.Length - 1;
			break;
		case Keys.Back:
		case Keys.Escape:
			NemesisMod.UiSound("BACK");
			Close();
			break;
		}
		return true;
	}

	public void Draw()
	{
		if (!IsOpen)
		{
			return;
		}
		if (_setup && _rowsLang != Loc.Version)
		{
			_rows = SetupRows?.Invoke() ?? new List<SetupRow>();
			_rowsLang = Loc.Version;
			_row = Math.Max(0, Math.Min(_row, _rows.Count - 1));
		}
		if (_qAnswer != null)
		{
			DrawAsk();
			return;
		}
		if (_warning.HasValue)
		{
			DrawWarning();
			return;
		}
		if (_setup)
		{
			DrawSetup();
			return;
		}
		if (_whatsNew)
		{
			DrawWhatsNew();
			return;
		}
		Page page = (_whatsNew ? WhatsNewPage : Pages[_page]);
		float num = 0.07f;
		float num2 = 0.86f;
		float num3 = 0.04f;
		float num4 = 0.90199995f;
		if (!Theme.Window(num3, num4))
		{
			Theme.PanelRect(num, num3, num2, num4 - num3, 236);
		}
		string text = Loc.Upper(page.Title);
		float num5 = 0.5f;
		while (num5 > 0.34f && Theme.CapsWidth(text, num5) > num2 * 0.7f)
		{
			num5 -= 0.02f;
		}
		float num6 = 0.5f - Theme.CapsWidth(text, num5) / 2f;
		UiDraw.TextFont(text, UiDraw.TitleFont, num6, 0.058f, num5, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		UiDraw.TextFont(text, UiDraw.TitleFont, num6 + 0.00052083336f, 0.058f, num5, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		string text2 = KeyCombo.Keyed(page.Kicker);
		UiDraw.Text(text2, 0.5f - Theme.MixedWidth(text2, 0.25f, 0.0222f) / 2f, 0.1f, 0.25f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		float num7 = 0.0105f;
		float num8 = 0.0075f;
		float num9 = (float)Pages.Length * num7 + (float)(Pages.Length - 1) * num8;
		float num10 = 0.5f - num9 / 2f;
		float num11 = 0.132f;
		for (int i = 0; i < Pages.Length; i++)
		{
			if (_whatsNew)
			{
				break;
			}
			float num12 = num10 + (float)i * (num7 + num8);
			(int, int, int) tuple = ((i == _page) ? Theme.NativeRed : ((i < _page) ? Theme.Text : Theme.Faint));
			UiDraw.Rect(num12, num11, num7, num7 * UiDraw.Aspect, tuple.Item1, tuple.Item2, tuple.Item3, (i == _page) ? 255 : 200);
			int pi = i;
			UiMouse.Region(num12 - 0.002f, num11 - 0.004f, num7 + 0.004f, num7 * UiDraw.Aspect + 0.008f, null, delegate
			{
				_page = pi;
				NemesisMod.UiSound("NAV_RIGHT");
			});
		}
		Theme.CenterRule(num, 0.16f, num2, 0.05f, 150);
		float x = num + 0.045f;
		float w = num2 - 0.09f;
		float num13 = 0.176f;
		float num14 = 0.15f;
		if (!_whatsNew)
		{
			UiDraw.Rect(x, num13, w, num14, 12, 12, 11, 170);
			Theme.Hairline(x, num13, w, num14, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b, 160);
			try
			{
				WelcomePics.Draw(_page, x, num13, w, num14);
			}
			catch
			{
			}
		}
		float y = (_whatsNew ? 0.185f : (num13 + num14 + 0.024f));
		float num15 = 0.04f;
		float num16 = (num2 - 0.09f - num15) / 2f;
		float num17 = num + 0.045f;
		float x2 = num17 + num16 + num15;
		Column(page.Left, num17, y, num16);
		Column(page.Right, x2, y, num16);
		bool recentlyUsed = XPad.RecentlyUsed;
		bool flag = _page == Pages.Length - 1;
		if (_whatsNew)
		{
			Theme.Footer(0.868f, recentlyUsed ? Theme.Hints(("A", Loc.T("hint.start_playing", "Start Playing")), ("B", Theme.HintClose)) : Theme.Hints(("Enter", Loc.T("hint.start_playing", "Start Playing")), ("Backspace", Theme.HintClose)));
		}
		else
		{
			string help = (recentlyUsed ? Theme.Hints(("LB/RB", Theme.HintPage), ("A", flag ? Loc.T("hint.start_playing", "Start Playing") : Loc.T("hint.next", "Next")), ("B", Theme.HintClose)) : Theme.Hints(("Left/Right", Theme.HintPage), ("Enter", flag ? Loc.T("hint.start_playing", "Start Playing") : Loc.T("hint.next", "Next")), ("Backspace", Theme.HintClose)));
			Theme.Footer(0.868f, help);
		}
	}

	private static void Column((string head, string body)[] sections, float x, float y, float width)
	{
		if (sections == null)
		{
			return;
		}
		for (int i = 0; i < sections.Length; i++)
		{
			var (s, s2) = sections[i];
			if (UiDraw.TextSlotsLeft < 12 || y > 0.80599993f)
			{
				break;
			}
			Theme.Section(Loc.Upper(s), x - 0.004f, y, x + width);
			y += 0.03f;
			string[] array = KeyCombo.Keyed(s2).Split('\n');
			foreach (string text in array)
			{
				bool flag = text.StartsWith("- ");
				string s3 = (flag ? text.Substring(2) : text);
				float x2 = (flag ? (x + 0.014f) : x);
				float width2 = (flag ? (width - 0.014f) : width);
				List<string> list = Wrap(s3, 0.245f, width2);
				for (int k = 0; k < list.Count; k++)
				{
					if (UiDraw.TextSlotsLeft < 8 || y > 0.8331999f)
					{
						return;
					}
					if (flag && k == 0)
					{
						float num = 0.0042f;
						float num2 = num * UiDraw.Aspect;
						UiDraw.Rect(x + 0.004f, y + 0.009187501f - num2 / 2f, num, num2, Theme.NativeRed.r, Theme.NativeRed.g, Theme.NativeRed.b, 230);
					}
					UiDraw.Text(list[k], x2, y, 0.245f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
					y += 0.0228f;
				}
				y += 0.006f;
			}
			y += 0.014f;
		}
	}

	private static List<string> Wrap(string s, float scale, float width)
	{
		List<string> list = new List<string>();
		string text = "";
		string[] array = Loc.Breakable(s ?? "").Split(' ');
		foreach (string text2 in array)
		{
			if (text2.Length != 0)
			{
				string text3 = ((text.Length == 0) ? text2 : (text + " " + text2));
				if (text.Length > 0 && Theme.MixedWidth(text3, scale, 0.0222f) > width)
				{
					list.Add(Loc.Joined(text));
					text = text2;
				}
				else
				{
					text = text3;
				}
			}
		}
		if (text.Length > 0)
		{
			list.Add(Loc.Joined(text));
		}
		return list;
	}

	private static Page[] MakePages()
	{
		return new Page[12]
		{
			new Page
			{
				Title = Loc.T("guide.welcome_to_enrage", "Welcome to enRAGE"),
				Kicker = Loc.T("guide.a_living_world_that_remembers", "A living world that remembers what you did - and who you did it to"),
				Left = new(string, string)[2]
				{
					(Loc.T("guide.what_this_is", "What this is"), Loc.T("guide.everyone_you_cross_in_the", "Everyone you cross in the West can become your NEMESIS. Rob a man, beat him, insult him, shoot his horse - he may not forget. He gets a name, a temper, a past and a grudge, and one day he comes looking for you.")),
					(Loc.T("guide.a_world_that_moves_without", "A world that moves without you"), Loc.T("guide.eight_outfits_the_odriscolls_the", "Eight outfits - the O'Driscolls, the Lemoyne Raiders, the U.S. Army, the Wapiti, the Bronte Family, the Klan, the Murfree Brood and the Skinner Brothers - have their own ranks, camps, leaders and wars. They fight, feud, promote their own and die while you ride. In the epilogue it's eight years later: the O'Driscolls, the Bronte Family and the Wapiti are gone, the Laramie Gang, the Del Lobos and the Night Folk ride, and the World tab tells what became of everyone."))
				},
				Right = new(string, string)[2]
				{
					(Loc.T("guide.this_guide", "This guide"), Loc.T("guide.a_few_pages_on_every", "A few pages on every system and how to use it. Read it now or later - it's always in the menu.\n- Next page: Right / E / Enter (pad: RB / A)\n- Back a page: Left / Q (pad: LB)\n- Close: Backspace (pad: B)\n- Open it again: F11, then G (pad: Y)")),
					(Loc.T("guide.story_mode_only", "Story mode only"), Loc.T("guide.enrage_never_runs_in_online", "enRAGE never runs in Online. During story missions it stays out of the way: nothing spawns, nothing interrupts."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.the_menu", "The Menu"),
				Kicker = Loc.T("guide.f11_on_the_keyboard_or", "F11 on the keyboard, or double-tap Right on the D-pad"),
				Left = new(string, string)[2]
				{
					(Loc.T("guide.three_tabs", "Three tabs"), Loc.T("guide.tab_pad_view_switches_between", "Tab (pad: View) switches between them.\n- HIERARCHY: every outfit's ranks, from leader to foot soldier, with the fallen at the bottom. Loners are on the Unaffiliated list.\n- WORLD: everything that has happened - fights, feuds, deaths, wars, your own deeds.\n- X-RAY LOG: every man you've shot or beaten, wound by wound and blow by blow.\nSEARCH: hold Tab (pad: hold View) on any tab and type a name - nemeses, people, leaders, the gang, wars, world events, X-rays. Pick one to jump straight to it.")),
					(Loc.T("guide.getting_around", "Getting around"), Loc.T("guide.q_e_pad_lb_rb", "- Q / E (pad: LB / RB): next outfit, or filter\n- Arrows / D-pad: move, Enter / A: open a man's page\n- On his page, R (pad: Y): his history, his mind, his crimes, his story\n- A or Home (pad: X): your own page (Arthur, or John in the epilogue), from anywhere\n- Backspace / B: back, F11: close\n- The mouse works too: hover, click, right-click to go back"))
				},
				Right = new(string, string)[2]
				{
					(Loc.T("guide.quick_settings", "Quick settings"), Loc.T("guide.n_pad_ls_messages_what", "- N (pad: hold LS): Messages - what pops up on screen\n- C (pad: RS): Name Cards over people's heads\n- O (pad: Start): Settings - the common ones on one card\n- Alt+F11: All settings, every one, changed live")),
					(Loc.T("guide.a_mans_page", "A man's page"), Loc.T("guide.rank_and_standing_his_hate", "Rank and standing, his hate and fear of you, his temper and traits, his kin and friends, the scars you gave him, and a history of everything between you - plus a life story that reaches back years before he met you. His life made him: a man who ran from his first fight scares easier, one who took to the bottle drinks, one raised hard is quicker to anger."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.making_enemies", "Making Enemies"),
				Kicker = Loc.T("guide.anything_you_do_to_a", "Anything you do to a stranger counts - and so does anything kind"),
				Left = new(string, string)[2]
				{
					(Loc.T("guide.the_grudge", "The grudge"), Loc.T("guide.every_stranger_you_deal_with", "Every stranger you deal with keeps a quiet score. Insults, stick-ups, punches, robbery, hogtying, stealing his horse, shooting at him, killing his friends - each adds to it. Greeting, defusing and kindness bring it down - but not right after you've hurt him.\nPast the line, he becomes your nemesis on the spot. Below it, he decides when he walks away - the higher the score, the likelier he is to hold on.")),
					(Loc.T("guide.wear_a_mask", "Wear a mask"), Loc.T("guide.a_bandana_pulled_up_or", "A bandana pulled up, or a mask (a hood or a skull mask too): if he never saw your face, he can't hold a grudge against you. Masked kills count for only a quarter of an outfit's notoriety, and a masked man scares people faster. But take the mask off in front of someone who saw what you did - or question a man barefaced - and he knows it was you. The law and any witnesses still saw a masked man do it."))
				},
				Right = new(string, string)[2]
				{
					(Loc.T("guide.hate", "Hate"), Loc.T("guide.resentful_hell_come_at_you", "- Resentful: he'll come at you with his fists\n- Vengeful: a knife, maybe a gun\n- Murderous: he wants you dead\nEach man has his own breaking points - a hothead reaches for a gun sooner, a drifter later. Hate fades with time for some, and festers for others.")),
					(Loc.T("guide.cheating_death", "Cheating death"), Loc.T("guide.shoot_a_nemesis_and_he", "Shoot a nemesis and he may survive - scarred, and angrier. A shot to the brain or heart, or finishing him while he's down, makes sure. Kill a stranger and he's gone for good."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.who_they_are", "Who They Are"),
				Kicker = Loc.T("guide.every_nemesis_is_a_person", "Every nemesis is a person, not a stat"),
				Left = new(string, string)[3]
				{
					(Loc.T("guide.temper", "Temper"), Loc.T("guide.hothead_quick_to_fight_slow", "- Hothead: quick to fight, slow to forgive\n- Proud: never backs down, hates being shamed\n- Cold: patient, hard to scare, hard to read\n- Coward: runs, surrenders, hires others to do it\n- Greedy: money moves him, both ways\n- Loyal: dies for his outfit, never talks\n- Drifter: might just let it go")),
					(Loc.T("guide.fear", "Fear"), Loc.T("guide.scars_crippling_wounds_watching_you", "Scars, crippling wounds, watching you kill their friends and your bloody reputation all frighten men. Frightened men hunt you less, break in fights, surrender and talk.")),
					(Loc.T("guide.life_stories", "Life stories"), Loc.T("guide.a_mans_life_is_cause", "A man's life is cause and effect. Something from his past, or something you did to him, comes back, and what he does about it is his own: a hothead gets even in days, a cold man waits, a coward runs, a drunk drinks. It changes him. Learn it from him, his kin, the talk in town and word that reaches you. His story (R on his page, pad: Y) shows how one thing led to another, and who'd know the parts you don't."))
				},
				Right = new(string, string)[2]
				{
					(Loc.T("guide.minds_and_memories", "Minds and memories"), Loc.T("guide.men_remember_what_you_did", "Men remember what you did - the shame of a beating, the grief of a dead brother. Some want revenge, some want to rise in their outfit, some just want out. Their needs, stress and goals change how they act.")),
					(Loc.T("guide.family_and_friends", "Family and friends"), Loc.T("guide.men_have_brothers_cousins_sons", "Men have brothers, cousins, sons and friends - in their own outfit and beyond. Kill one and the others hear of it within hours or days - then they grieve, or come for blood."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.outfits_and_ranks", "Outfits and Ranks"),
				Kicker = Loc.T("guide.every_gang_is_a_hierarchy", "Every gang is a hierarchy - and you can take it apart"),
				Left = new(string, string)[2]
				{
					(Loc.T("guide.ranks", "Ranks"), Loc.T("guide.each_outfit_has_a_leader", "Each outfit has a leader and three tiers below him. Every few game days each outfit has its own SHAKE-UP: empty seats are filled, the ambitious rise and survivors who earned it are promoted. New men want paying - an outfit short of money leaves seats empty. An outfit that's lost its officers shakes up sooner, and fills most of the empty seats - not always all - with the men who've earned it. Kill a captain and someone takes his place - maybe someone worse.")),
					(Loc.T("guide.leaders", "Leaders"), Loc.T("guide.the_games_own_leaders_colm", "The game's own leaders - Colm O'Driscoll, Lindsey Wofford, Colonel Favours, Angelo Bronte, Rains Fall - sit at the top. Select a leader's card for his page: his life, what he's after, his money, men and wars. Kill or capture one and his seat opens - within one to four days his outfit picks a new leader. Turning Wofford in for his bounty counts too."))
				},
				Right = new(string, string)[2]
				{
					(Loc.T("guide.notoriety", "Notoriety"), Loc.T("guide.kill_an_outfits_men_and", "Kill an outfit's men and they learn your name: Unknown, Noticed, Wanted, Hunted, Blood Feud. The higher it climbs, the more often they come, the more men they bring and the better they fight. It fades with time - faster if you let their men live, kill their enemies, or send their leader a gift or an apology by wire.")),
					(Loc.T("guide.some_need_a_reason", "Some need a reason"), Loc.T("guide.the_army_the_bronte_family", "The Army, the Bronte Family and the Wapiti won't come after you unprovoked. Kill their men and they will - and a big enough bounty on your head turns the Army against you too. Out on the roads you'll mostly meet the lower ranks; officers come rarely."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.encounters", "Encounters"),
				Kicker = Loc.T("guide.trouble_builds_quietly_then_it", "Trouble builds quietly - then it finds you"),
				Left = new(string, string)[2]
				{
					(Loc.T("guide.in_the_wild", "In the wild"), Loc.T("guide.tension_rises_as_you_ride", "Tension rises as you ride - faster at night and the more notorious you are - and when it peaks, someone turns up: a man and his crew camped by the road, riders on your tail, a wagon ahead, a sniper on a ridge. After a quiet day or two out of the wild, the first one finds you sooner. A big fight with an encounter or a camp takes the tension right down; a scrap with anyone else only halves it. Nothing spawns while you're on a mission (a stranger's too), indoors or resting.")),
					(Loc.T("guide.standoffs", "Standoffs"), Loc.T("guide.many_encounters_start_with_words", "Many encounters start with words. Greet him and he may back down, depending on his temper and his fear of you. Antagonize him, draw on him or shoot, and it starts - though a man without the nerve for it may back down at the words and walk off."))
				},
				Right = new(string, string)[2]
				{
					(Loc.T("guide.in_towns", "In towns"), Loc.T("guide.people_youve_met_turn_up", "People you've met turn up again. Men with grudges drink at the bar, sit on porches and walk the streets - most hold their grudge and won't start anything unless you push, but now and then one walks over to have it out. At most one man comes for you each visit, and the others keep out of a fight that isn't theirs unless you hit or draw on them. But if one of his own outfit, a friend or kin sees you fighting him, a loyal or brave man comes to back him up. Ordinary townsfolk mostly keep out of it - now and then one tough one joins in. Officers keep habits - a saloon on certain nights, a road at dusk: find one at it twice, or make his men talk, and you'll know where to wait for him. Hurt him there and he stops going. If someone goes for you with fists or a knife, a lawman who sees it marches him off to the cells - if he pulls a gun, they shoot. Swing first where a lawman can see, or keep hitting a man who's beaten, and the law comes for you.")),
					(Loc.T("guide.the_world_around_you", "The world around you"), Loc.T("guide.out_in_the_country_patrols", "Out in the country, patrols answer gunfire - if it's over when they get there, they look the scene over and ride on. Towns have their own law. Rival outfits clash in skirmishes you can join or watch - shoot at one side, or fire close to them, and that side turns its guns on you. In a saloon, soldiers may be drinking when Raiders come through the door."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.interrogation", "Interrogation"),
				Kicker = Loc.T("guide.fear_makes_men_talk", "Fear makes men talk"),
				Left = new(string, string)[3]
				{
					(Loc.T("guide.getting_him_to_talk", "Getting him to talk"), Loc.T("guide.a_gang_man_at_your", "A gang man at your mercy - hogtied, in your grip, surrendered, wounded on the ground, or at gunpoint - can be questioned. Look for INTERROGATE on D-pad Up in his prompts (I on the keyboard).")),
					(Loc.T("guide.scaring_him", "Scaring him"), Loc.T("guide.fear_is_everything_hit_him", "Fear is everything. Hit him, cut him, shoot near him, keep your gun on him, threaten him, or let him watch his friends die. Each temper breaks differently - a coward folds, a loyal man may never talk. B (Backspace) closes the questions so you can hit him; D-pad Up asks again.")),
					(Loc.T("guide.talking_instead", "Talking instead"), Loc.T("guide.townsfolk_dont_need_scaring_greet", "Townsfolk don't need scaring. Greet someone you've met and hold Talk (it shows in their panel). Chat, ask about the town, ask who they know round here, then ask after the men you're hunting: what folk say of them, their habits, their kin. Trust and patience decide how much they tell you, and word that you're asking can get back to the man."))
				},
				Right = new(string, string)[2]
				{
					(Loc.T("guide.what_to_ask", "What to ask"), Loc.T("guide.questions_are_grouped_what_when", "Questions are grouped What / When / Where / Why: his outfit's next job, when you can catch his boss, what's coming in the outfit, where his boss is holed up, where the money and supplies are kept, his family, why he rides.\n- The first question is the hardest - unless he's truly terrified\n- Scared out of his wits, he'll most likely talk\n- Each question shows how likely he is to answer - the more scared he is, the more he gives (alone beats a habit beats a ride)\n- Each man gives up only one or two big secrets - ask for more and he tells you why not\n- He may lie - and you'll find out")),
					(Loc.T("guide.what_you_get", "What you get"), Loc.T("guide.camps_and_hideouts_marked_on", "Camps and hideouts marked on your map, plans you can ambush, an officer's habits, a burying to watch, kin and friends, his own past. Then let him go - a scared man may leave his outfit, and take kin or a friend with him - or finish it."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.camps_and_hideouts", "Camps and Hideouts"),
				Kicker = Loc.T("guide.find_them_sneak_up_clear", "Find them, sneak up, clear them out"),
				Left = new(string, string)[4]
				{
					(Loc.T("guide.finding_them", "Finding them"), Loc.T("guide.officers_keep_camps_and_hideouts", "Officers keep camps and hideouts - the game's gang camps, Beaver Hollow, the Bronte mansion and the Saint Denis docks, the Wapiti reservation. Ride close to a camp and you find it; a hideout only goes on your map when someone gives it up or you fight there.")),
					(Loc.T("guide.getting_close", "Getting close"), Loc.T("guide.camps_start_wary_not_hostile", "Camps start wary, not hostile. Crouch, come at night or in fog, and keep out of sight - suspicion builds while they can see you. A gunshot or a body they find gives you away.")),
					(Loc.T("guide.treasuries", "Treasuries"), Loc.T("guide.every_outfit_but_the_army", "Every outfit but the Army keeps its money at one camp - more guards, and strongboxes holding a big share of its purse. Few of their men know where it is - the leader's top men most likely - but you can ask, or someone who likes you may wire a tip-off. Hold to break a box open - the camp hears it. They move it after a robbery. An outfit down to its last few camps stashes its money away from them.")),
					(Loc.T("guide.supplies", "Supplies"), Loc.T("guide.every_outfit_but_the_army_2", "Every outfit but the Army keeps its supplies at one camp too - crates, big stores, a wagon, horses. Shoot their crates, blow up the stores, wreck or take the wagon, run off the horses, and the outfit runs short. More of their men know where the supplies are. Loaded supply wagons with riders run the roads - one you spot shows on your map - and towns they hold may have their crates on the street."))
				},
				Right = new(string, string)[3]
				{
					(Loc.T("guide.clearing_them", "Clearing them"), Loc.T("guide.kill_or_drive_off_every", "Kill or drive off every man and the camp stays empty for a few days. The outfit loses ground. Rival outfits may move in, and the Army raids outlaw camps near its own ground. Outlaws in their camps, crews and patrols are fair game - no bounty for killing them; soldiers and the Wapiti are another matter.")),
					(Loc.T("guide.reading_the_map", "Reading the map"), Loc.T("guide.a_camps_label_names_its", "A camp's label names its outfit and officer. (?) - you were told where it is but haven't seen it. A chest marks a supply camp, a house a treasury; (raided) or (robbed) - you hit it; (restocking) - they moved their stores. A white ? is a battlefield; a pulsing marker is a fight going on (gunfire far off has none - follow the sound).")),
					(Loc.T("guide.fort_wallace", "Fort Wallace"), Loc.T("guide.the_armys_headquarters_only_an", "The Army's headquarters. Only an officer knows the commander's habits, and even he may not give them up. Kill the commander there and the fort stands empty until the Army picks a new one."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.the_living_world", "The Living World"),
				Kicker = Loc.T("guide.the_world_tab_keeps_every", "The WORLD tab keeps every story the papers missed"),
				Left = new(string, string)[3]
				{
					(Loc.T("guide.every_hour", "Every hour"), Loc.T("guide.outfits_clash_over_camps_and", "Outfits clash over camps and ground, men feud over cards and women, marry, fall sick, get drunk, go to jail, die in duels. All of it lands in the WORLD tab with the people involved and what it did to them.")),
					(Loc.T("guide.territory_and_wars", "Territory and wars"), Loc.T("guide.each_district_is_held_by", "Each district is held by outfits. Win fights and the ground shifts. Old grudges, flashpoints and each leader's aim (shown on his hierarchy page) start wars. A war runs until one side gets what it wants, runs out of men, makes peace or cools off - it can last weeks, with truces in between. Kill a side's officers and its war falters; help one side and they'll remember it.")),
					(Loc.T("guide.strength", "Strength"), Loc.T("guide.men_money_supplies_and_ground", "Men, money, supplies and ground make an outfit's strength, shown on the hierarchy - with the districts they hold under it. Jobs and big scores fill the purse; robbing their men and clearing their camps empty it. Every death takes a fighting man off - an outfit with few men left fields smaller camps, crews and patrols - and money hires them back; when it's short, local men may throw in for a share. Supplies come from its ground and run down with every man and every fight: an outfit running short arms its men with revolvers, and one low on supplies can't start a war or hire hands."))
				},
				Right = new(string, string)[3]
				{
					(Loc.T("guide.wars_up_close", "Wars up close"), Loc.T("guide.war_districts_are_marked_on", "War districts are marked on the map and see far more fighting - the hotter the war, the more often. You may hear a battle in the distance and ride over to find what's left, and at night you'll hear blasts. The side that holds a town puts roadblocks on the roads in and men on its streets - they let you by unless they're after you, and in a hot war they may turn you back. Their enemies stay out, and when a war burns hot they hold roads out in the country too. Hold D-pad Down to see who's at war; the WORLD tab's Wars page has every war in full.")),
					(Loc.T("guide.battlefields", "Battlefields"), Loc.T("guide.after_a_big_fight_a", "After a big fight, a ? marks the spot for a while. Ride out to find the dead - and sometimes survivors, still there. The outfits bury their own: a day after an officer dies, his kin and his men gather at the graveside for a few hours (a man of no outfit is buried by whoever will mourn him). The newspaper prints when and where. Watch, pay your respects on foot with empty hands, or shoot it up - they'll remember which.")),
					(Loc.T("guide.your_save_is_its_world", "Your save is its world"), Loc.T("guide.every_game_save_keeps_its", "Every game save keeps its own world. Switch between your saves and the nemeses, the world and its history switch with them. Load a save enRAGE has never seen and it asks whether to keep your world or start over. Shift+F11 undoes a switch for two minutes."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.people_and_reputation", "People and Reputation"),
				Kicker = Loc.T("guide.everyone_has_a_name_and", "Everyone has a name - and a memory"),
				Left = new(string, string)[3]
				{
					(Loc.T("guide.names", "Names"), Loc.T("guide.strangers_are_strangers_until_you", "Strangers are strangers until you greet them. Greet a group and you meet them all. The people you meet are remembered, and turn up again. A name card shows \"Stranger\" until you greet him, then his temper; anyone with a grudge or hate shows his temper and how angry he is, and an outfit's men show their rank above the name. Children have names too: greet one and you learn a little about them. They never hold a grudge.")),
					(Loc.T("guide.witnesses", "Witnesses"), Loc.T("guide.commit_a_crime_in_front", "Commit a crime in front of people and they remember - some fear you, some tell the law, some can be intimidated into keeping quiet. Word spreads through a town. Fighting off someone who came at you - with a fist or a gun - scares them far less.")),
					(Loc.T("guide.reputation", "Reputation"), Loc.T("guide.every_town_youve_dealt_with", "Every town you've dealt with likes or hates you, shown on the map. Good deeds raise it where they happen - helping or rescuing strangers on the road, seeing someone safely on their way, charity, mercy, driving outlaws out of town - and the good word fades over a week or so. People are warier where you're infamous - though good deeds soften what newcomers hear, people who like you are slower to flee, and fear fades faster in a town that likes you. Men who turned nemesis in a town weigh on its opinion of you, and grudges people let go fade with time. If someone swings first, the law takes your side."))
				},
				Right = new(string, string)[2]
				{
					(Loc.T("guide.kindness", "Kindness"), Loc.T("guide.on_foot_give_someone_a", "On foot, give someone a few dollars (D-pad Up) - he'll remember. Once you have, you can still tip your hat to him. At a bar, buy a man a drink ($2). Wearing a hat, tip it to people you meet - on foot or from the saddle (it counts once a day per person). Say hello each day: the first greeting counts most, and people who like you speak well of you to their friends.")),
					(Loc.T("guide.telegrams", "Telegrams"), Loc.T("guide.visit_any_station_clerk_d", "Visit any station clerk (D-pad Up or T) to write to your nemeses - make peace, threaten, pay them off, ask about their boss - or to people you've met: regards, a gift, condolences, a favour. Each message says what it's likely to do before you send it. Answers come in days and tell you what it did - and whether he'll still come for you; Recently sent lists what you've wired and what came of it, and the dead don't answer. Write back to keep it going: friendly people become pen pals who send their news, but write too often - or to someone who can't stand you - and they stop answering for a while. The clerk sells the local newspaper too (5 cents): the region's news written up as the papers do - your own deeds among it, though your name only appears on a WANTED notice - the wars or your bounty, and the funerals coming."))
				}
			},
			new Page
			{
				Title = Loc.T("guide.the_x_ray", "The X-Ray"),
				Kicker = Loc.T("guide.every_bullet_every_bone", "Every bullet, every bone"),
				Left = new(string, string)[2]
				{
					(Loc.T("guide.wound_by_wound", "Wound by wound"), Loc.T("guide.every_man_you_shoot_is", "Every man you shoot is recorded: the bullet's path through his body, the bones it broke, the organs it hit, entry and exit. Open the X-RAY LOG tab, pick a man and a shot, and turn the skeleton. Animals you shoot (deer, wolves, bears, birds...) have their own list with their own skeleton - and a hunter's verdict on the shot.")),
					(Loc.T("guide.ammunition_matters", "Ammunition matters"), Loc.T("guide.split_point_rounds_break_apart", "Split-point rounds break apart, high-velocity rounds punch through, express hits harder, explosive and incendiary rounds do what they say."))
				},
				Right = new(string, string)[3]
				{
					(Loc.T("guide.wounds_that_last", "Wounds that last"), Loc.T("guide.a_shot_to_the_spine", "A shot to the spine or neck can cripple a man for good - nemeses remember their limp, their scar, the arm that never set right. Shoot to wound, or shoot to kill.")),
					(Loc.T("guide.fists_and_boots", "Fists and boots"), Loc.T("guide.punches_kicks_stomps_and_chokes", "Punches, kicks, stomps and chokes are recorded too, blow by blow, from a black eye to a cracked skull. A man you knock out or choke out reads as out cold, not dead.")),
					(Loc.T("guide.controls", "Controls"), Loc.T("guide.mouse_drag_or_right_stick", "- Mouse drag or right stick: turn the skeleton\n- Wheel or LT / RT: zoom\n- Q / E or LB / RB: Humans / Animals"))
				}
			},
			new Page
			{
				Title = Loc.T("guide.youre_ready", "You're Ready"),
				Kicker = Loc.T("guide.ride_out_make_some_enemies", "Ride out. Make some enemies."),
				Left = new(string, string)[1] { (Loc.T("guide.a_few_tips", "A few tips"), Loc.T("guide.your_first_nemesis_is_one", "- Your first nemesis is one bad decision away\n- Masks keep your name clean - most of the time\n- Interrogate officers, not foot soldiers, for the big secrets\n- Check the WORLD tab: the outfits are busy without you\n- A downed nemesis isn't always dead - shoot again to be sure")) },
				Right = new(string, string)[2]
				{
					(Loc.T("guide.make_it_yours", "Make it yours"), Loc.T("guide.o_in_the_menu_pad", "O in the menu (pad: Start) opens Settings: the common ones on one card. Its All settings row, or Alt+F11, opens every setting (WASD or the arrows to move). Another mod on the same key? The Settings card's Menu key row: one key, or a combination like Shift+F9. Turn pop-up messages and name cards up or down from the menu (N and C). World News decides which world events pop up. Encounters sets how often someone comes for you: Fewer, Normal, More or Lots. Other keys: All settings, [Keys] - pick one, press Enter, then press the new key.")),
					(Loc.T("guide.this_guide", "This guide"), Loc.T("guide.f11_then_g_pad_y", "F11, then G (pad: Y) brings it back any time."))
				}
			}
		};
	}
}

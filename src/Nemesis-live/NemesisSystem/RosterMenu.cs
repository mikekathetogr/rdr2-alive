using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NemesisSystem;

internal sealed class RosterMenu
{
	private enum Tier
	{
		Leader,
		Boss,
		Members,
		Fallen
	}

	private sealed class Row
	{
		public Tier Tier;

		public string Label;

		public string Standing;

		public string LoreName;

		public string LoreBlurb;

		public bool LoreVacant;

		public float Y;

		public int Slots;

		public bool FixedSeats;

		public List<NemesisRecord> Items;

		public int VisibleCount
		{
			get
			{
				if (!FixedSeats)
				{
					return Math.Min(Slots, Items.Count);
				}
				return Slots;
			}
		}
	}

	private sealed class ListEntry
	{
		public NemesisRecord Rec;

		public Acquaintance Acq;
	}

	private static readonly (int r, int g, int b) PriceGold = (r: 215, g: 178, b: 95);

	private int _crimeScroll;

	private int _crimeTotal;

	internal const float StatTileH = 0.056f;

	private const float PanelX = 0.07f;

	private const float PanelW = 0.86f;

	private const float Top = 0.07f;

	private const float HeaderH = 0.065f;

	private const float Pad = 0.01f;

	private const float CenterX = 0.5f;

	private const float CardW = 0.13f;

	private const float CardH = 0.075f;

	private const float CardGap = 0.012f;

	private const float FooterY = 0.868f;

	private const float DetailFooterY = 0.868f;

	private const int BossSeats = 1;

	private const int LieutenantSeats = 4;

	private const int ScrollSlots = 5;

	private const int LieutenantMinRank = 3;

	private static readonly (int r, int g, int b) LineColor = Theme.Line;

	private static readonly (int r, int g, int b) LabelColor = Theme.Gold;

	private readonly NemesisMod _mod;

	private readonly int[] _offsets = new int[8];

	private int _faction;

	private int _listIndex;

	private int _listScroll;

	private string _listKey;

	private const int ListRows = 16;

	private const float BarH = 0.12599999f;

	private const float BodyTop = 0.26099998f;

	private const float ListTop = 0.291f;

	private const float ListRowH = 0.032f;

	private static readonly (int r, int g, int b) UnaffiliatedGrey = (r: 138, g: 138, b: 136);

	private int _row = -1;

	private int _col;

	private NemesisRecord _detail;

	private int _historyScroll;

	private int _action;

	private bool _confirmForget;

	private bool _resetOpen;

	private bool _resetConfirm;

	private int _resetSel;

	private int _resetFaction;

	private static readonly string[] ResetRows = new string[7] { "Reset EVERYTHING", "Reset the X-ray log", "Reset world events", "Reset one faction", "Add 12 test loners", "Forget safe camps (Arthur's gang)", "Close" };

	private bool _worldPage;

	private int _worldIndex;

	private int _worldFilter;

	private int _worldPerson = -1;

	private WorldEvent _peopleFor;

	private int _peopleStart;

	private int _worldMouseTop = -1;

	private readonly Dictionary<string, (string s, int at)> _standingCache = new Dictionary<string, (string, int)>();

	private static readonly float[] ZoomLevels = new float[7] { 0.55f, 0.65f, 0.75f, 0.85f, 1f, 1.15f, 1.3f };

	private int _zoomIndex = -1;

	private float _z = 1f;

	private float _scrollY;

	private const float AreaBottom = 0.848f;

	private const float AreaTop = 0.27299997f;

	internal const Keys ListTopKey = Keys.F24;

	internal const Keys ListEndKey = Keys.F23;

	private bool _listAll;

	private int _listSort;

	private static readonly string[] ListSorts = new string[5] { "Last dealt with", "Name", "Last met", "Most dangerous", "Town" };

	private List<ListEntry> _entriesCache;

	private (bool all, int count, int sort) _entriesKey;

	private int _entriesAt = -100000;

	private float _rowH = 0.032f;

	private float _rowGrow;

	private const string StarDict = "generic_textures";

	private bool _leanStat;

	private bool _leanTitle;

	private bool _rawNames;

	private double _textLogAt;

	private string _textLogFor;

	private float _leftEnd;

	private bool _mindView;

	private bool _histView;

	private string _gapFor;

	private float _rowGap;

	private float _secGap;

	private bool _crimeView;

	private const int HistHoldSlots = 44;

	private int _histHold;

	private readonly HashSet<string> _pageNoted = new HashSet<string>();

	private const float WorldRowH = 0.032f;

	private WorldEvent _storyFor;

	private (WorldEvent, int, bool, long) _storyKey;

	private List<string> _story = new List<string>();

	private bool _storyView;

	private int _storyScroll;

	private int _storyTotal;

	private static readonly (int r, int g, int b) ThreadBar = NemesisMod.ThreadColor;

	private int _warSel;

	private int _warEvScroll;

	private int _warEvFor = -1;

	private int _warEvCount;

	private Gang Faction
	{
		get
		{
			if (_faction >= Gangs.All.Length)
			{
				if (_faction != Gangs.All.Length)
				{
					return null;
				}
				return Gangs.VanDerLinde;
			}
			return Gangs.All[_faction];
		}
	}

	private static int FactionCount => Gangs.All.Length + 2;

	public bool IsOpen { get; private set; }

	public bool InWorld
	{
		get
		{
			if (IsOpen)
			{
				return _worldPage;
			}
			return false;
		}
	}

	private float CW => 0.13f * _z;

	private float CH => 0.075f * _z;

	private float Gap => 0.012f * _z;

	private float LineGap => 0.016f * _z;

	private float RowGap => Math.Max(0.05f, 0.062f * _z);

	private int PerLine => Math.Max(1, (int)((0.8f + Gap) / (CW + Gap)));

	private string NextViewName
	{
		get
		{
			if (!_histView)
			{
				if (!_mindView)
				{
					if (!_crimeView)
					{
						if (!_storyView)
						{
							return Loc.T("menu.full_history", "Full History");
						}
						return Loc.T("menu.page", "Page");
					}
					return Loc.G("menu.his_story", HerPage, "His Story", "Her Story");
				}
				return Loc.G("menu.his_crimes", HerPage, "His Crimes", "Her Crimes");
			}
			return Loc.G("menu.his_mind", HerPage, "His Mind", "Her Mind");
		}
	}

	private bool HerPage
	{
		get
		{
			if (_detail != null)
			{
				return Models.Female(_detail.ModelHash);
			}
			return false;
		}
	}

	private string ResetFactionName
	{
		get
		{
			if (_resetFaction >= Gangs.All.Length)
			{
				return "Unaffiliated";
			}
			return Gangs.All[_resetFaction].Name;
		}
	}

	private static int WorldRows => 20;

	private static bool UsingPad => XPad.RecentlyUsed;

	private int WarsFilter => Gangs.All.Length + 3;

	private float DrawCrimeSheet(NemesisRecord n, float rx, float colW, float y, float bottom, (int r, int g, int b) acc)
	{
		CrimeProfile crimeProfile = _mod.CrimeSheet(n);
		float right = rx + colW;
		int skip = _crimeScroll;
		int total = 0;
		int drawn = 0;
		bool over = false;
		Theme.Section(crimeProfile.You ? Loc.T("crimes.your_criminal_record", "YOUR CRIMINAL RECORD") : Loc.T("crimes.criminal_profile", "CRIMINAL PROFILE"), rx, y, right, acc);
		y += 0.032f;
		float top = y;
		if (Unit(0.066f, 10))
		{
			UiDraw.Rect(rx, y, colW, 0.06f, Theme.Card.r, Theme.Card.g, Theme.Card.b, 235);
			Theme.Hairline(rx, y, colW, 0.06f, crimeProfile.BannerCol.r, crimeProfile.BannerCol.g, crimeProfile.BannerCol.b, 170);
			UiDraw.Rect(rx, y, 0.0015625001f, 0.06f, crimeProfile.BannerCol.r, crimeProfile.BannerCol.g, crimeProfile.BannerCol.b, 255);
			UiDraw.TextFont(crimeProfile.BannerLabel, UiDraw.TitleFont, rx + 0.014f, y + 0.009f, 0.24f, crimeProfile.BannerCol.r, crimeProfile.BannerCol.g, crimeProfile.BannerCol.b);
			UiDraw.Text(FitText(crimeProfile.BannerWord ?? "", 0.19f, 0.15f, name: false), rx + 0.014f, y + 0.034f, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			if (!string.IsNullOrEmpty(crimeProfile.BannerValue))
			{
				(int, int, int) tuple = (crimeProfile.You ? crimeProfile.BannerCol : ((crimeProfile.BannerValue == "-") ? Theme.Dim : PriceGold));
				UiDraw.TextFont(crimeProfile.BannerValue, UiDraw.TitleFont, rx + 0.17f, y + 0.03f - 0.017250001f, 0.46f, tuple.Item1, tuple.Item2, tuple.Item3);
			}
			if (crimeProfile.You && crimeProfile.Rep != int.MinValue)
			{
				float num = 0.11f;
				float num2 = right - num - 0.012f;
				(int, int, int) c = NemesisMod.RepColor(crimeProfile.Rep);
				UiDraw.TextFont(Loc.T("crimes.reputation", "REPUTATION"), UiDraw.TitleFont, num2, y + 0.008f, 0.17f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				string text2 = Loc.Upper(NemesisMod.RepWordShown(crimeProfile.Rep));
				UiDraw.TextFont(text2, UiDraw.TitleFont, num2 + num - Theme.CapsWidth(text2, 0.2f), y + 0.007f, 0.2f, c.Item1, c.Item2, c.Item3);
				TwoSided(num2, y + 0.04f, num, crimeProfile.Rep, c);
			}
			else if (!string.IsNullOrEmpty(crimeProfile.Side))
			{
				float num3 = Theme.CapsWidth(crimeProfile.Side, 0.21f) + 0.014f;
				float num4 = right - (rx + 0.27f) - 0.012f;
				string obj = ((num3 > num4) ? FitText(crimeProfile.Side, 0.21f, num4 - 0.014f, name: false) : crimeProfile.Side);
				num3 = Theme.CapsWidth(obj, 0.21f) + 0.014f;
				Theme.Chip(obj, right - num3 - 0.012f, y + 0.03f - 0.011f, crimeProfile.SideCol, crimeProfile.SideFilled);
			}
			y += 0.074f;
		}
		if (!crimeProfile.You)
		{
			if (Unit(0.06f))
			{
				Sec(crimeProfile.CrimesTitle);
			}
			foreach (var (text3, text4, text5) in crimeProfile.Crimes)
			{
				if (Unit(0.027f))
				{
					UiDraw.Text(text3 ?? "", rx + 0.008f, y + 0.002f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
					float num5 = rx + 0.07f;
					UiDraw.Text(FitText(text4 ?? "", 0.22f, right - 0.088f - 0.012f - num5, name: false), num5, y + 0.001f, 0.22f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
					Theme.Badge(text5, right - 0.088f - 0.004f, y - 0.002f, 0.088f, Theme.Warn, filled: false);
					y += 0.028f;
				}
			}
			Note(crimeProfile.CrimesNote);
			y += 0.008f;
			if (Unit(0.06f))
			{
				Sec(Loc.T("crimes.in_the_world", "IN THE WORLD"));
			}
			foreach (var (text6, color, s, text7, color2) in crimeProfile.Events)
			{
				if (Unit(0.027f))
				{
					Theme.Badge(text6, rx + 0.004f, y - 0.002f, 0.078f, color, filled: false);
					float num6 = rx + 0.078f + 0.014f;
					UiDraw.Text(FitText(s, 0.21f, right - 0.092f - 0.012f - num6, name: false), num6, y + 0.002f, 0.21f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
					if (!string.IsNullOrEmpty(text7))
					{
						Theme.Badge(text7, right - 0.092f - 0.004f, y - 0.002f, 0.092f, color2, text7 == "KILLED");
					}
					y += 0.028f;
				}
			}
			Note(crimeProfile.EventsNote);
			y += 0.008f;
		}
		if (crimeProfile.You && crimeProfile.Events.Count > 0)
		{
			if (Unit(0.06f))
			{
				Sec(Loc.T("crimes.your_story", "YOUR STORY"));
			}
			foreach (var (text8, color3, s2, text9, _) in crimeProfile.Events)
			{
				if (Unit(0.027f))
				{
					Theme.Badge(text8, rx + 0.004f, y - 0.002f, 0.078f, color3, filled: false);
					float num7 = rx + 0.078f + 0.014f;
					UiDraw.Text(FitText(s2, 0.21f, right - 0.06f - 0.012f - num7, name: false), num7, y + 0.002f, 0.21f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
					UiDraw.Text(text9 ?? "", right - 0.06f, y + 0.003f, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
					y += 0.028f;
				}
			}
			Note(crimeProfile.EventsNote);
			y += 0.008f;
		}
		if (crimeProfile.Tiles.Count > 0)
		{
			if (Unit(0.1f, 20))
			{
				Sec(crimeProfile.TilesTitle);
				y = StatTiles(rx, colW, y, crimeProfile.Tiles, crimeProfile.You ? 4 : 3, bottom);
			}
		}
		else if (crimeProfile.You && Unit(0.06f))
		{
			Sec(crimeProfile.TilesTitle);
			if (Room(0.022f, 6))
			{
				UiDraw.Text(Loc.T("crimes.nothing_counted_yet", "Nothing counted yet"), rx + 0.01f, y, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				y += 0.022f;
			}
		}
		if (!crimeProfile.You)
		{
			return CrimeScrollBar(rx, colW, top, bottom, ref y, total, drawn, over);
		}
		if (Unit(0.06f))
		{
			Sec(Loc.T("crimes.named_dead", "NAMED DEAD"));
			if (crimeProfile.Dead.Count == 0)
			{
				if (Room(0.022f, 6))
				{
					UiDraw.Text(Loc.T("crimes.no_one_on_the_rosters", "No one on the rosters"), rx + 0.01f, y, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
					y += 0.022f;
				}
			}
			else
			{
				float num8 = rx + 0.006f;
				foreach (string item in crimeProfile.Dead)
				{
					string text10 = item.ToUpperInvariant();
					float num9 = Theme.CapsWidth(text10, 0.21f) + 0.014f;
					if (num8 + num9 > right)
					{
						num8 = rx + 0.006f;
						y += 0.028f;
					}
					if (!Room(0.028f, 6))
					{
						break;
					}
					num8 += Theme.Chip(text10, num8, y, Theme.Blood) + 0.006f;
				}
				if (crimeProfile.DeadMore > 0 && Room(0.028f, 4))
				{
					string text11 = Loc.T("crimes.plus_more", "+{n} MORE", ("n", crimeProfile.DeadMore));
					float num10 = Theme.CapsWidth(text11, 0.21f) + 0.014f;
					if (num8 + num10 > right)
					{
						num8 = rx + 0.006f;
						y += 0.028f;
					}
					Theme.Chip(text11, num8, y, Theme.Dim);
				}
				y += 0.034f;
			}
		}
		if (Unit(0.1f, 20))
		{
			Sec(Loc.T("crimes.witnesses", "WITNESSES"));
			y = StatTiles(rx, colW, y, crimeProfile.Witnesses, 3, bottom);
		}
		if (crimeProfile.Towns.Count > 0)
		{
			if (Unit(0.06f))
			{
				Sec(Loc.T("crimes.by_town", "BY TOWN"));
			}
			foreach (var (text12, num11) in crimeProfile.Towns)
			{
				if (Unit(0.026f, 6))
				{
					bool num12 = crimeProfile.TownsUnknown.Contains(text12);
					(int, int, int) c2 = (num12 ? Theme.Faint : NemesisMod.RepColor(num11));
					(int, int, int) tuple6 = (num12 ? Theme.Dim : Theme.Gold);
					UiDraw.TextFont(FitTitle(text12.ToUpperInvariant(), 0.2f, 0.1f, name: false), UiDraw.TitleFont, rx + 0.008f, y + 0.002f, 0.2f, tuple6.Item1, tuple6.Item2, tuple6.Item3);
					UiDraw.TextFont(Loc.Upper(num12 ? Loc.T("rep.unknown", "Unknown") : NemesisMod.RepWordShown(num11)), UiDraw.TitleFont, rx + 0.115f, y + 0.002f, 0.2f, c2.Item1, c2.Item2, c2.Item3);
					if (!num12)
					{
						TwoSided(rx + 0.195f, y + 0.01f, right - rx - 0.205f, num11, c2);
					}
					y += 0.026f;
				}
			}
			y += 0.008f;
		}
		if (crimeProfile.Factions.Count > 0)
		{
			if (Unit(0.06f))
			{
				Sec(Loc.T("crimes.factions", "FACTIONS"));
			}
			foreach (var (text13, num13, tuple8) in crimeProfile.Factions)
			{
				if (Unit(0.026f, 6))
				{
					UiDraw.TextFont(FitTitle(text13.ToUpperInvariant(), 0.2f, 0.15f, name: false), UiDraw.TitleFont, rx + 0.008f, y + 0.002f, 0.2f, tuple8.Item1, tuple8.Item2, tuple8.Item3);
					(int, int, int) tuple9 = Notoriety.LevelColors[Notoriety.Level(num13)];
					UiDraw.TextFont(Loc.Upper(Notoriety.LevelText(num13)), UiDraw.TitleFont, rx + 0.165f, y + 0.002f, 0.2f, tuple9.Item1, tuple9.Item2, tuple9.Item3);
					float num14 = rx + 0.255f;
					float num15 = right - num14 - 0.01f;
					float h = 0.0046296297f;
					UiDraw.Rect(num14, y + 0.008f, num15, h, Theme.CardHi.r, Theme.CardHi.g, Theme.CardHi.b, 235);
					UiDraw.Rect(num14, y + 0.008f, num15 * (float)Math.Max(0, Math.Min(100, num13)) / 100f, h, tuple9.Item1, tuple9.Item2, tuple9.Item3, 255);
					y += 0.026f;
				}
			}
		}
		return CrimeScrollBar(rx, colW, top, bottom, ref y, total, drawn, over);
		void Note(string text)
		{
			if (!string.IsNullOrEmpty(text) && Unit(0.022f, 6))
			{
				UiDraw.Text(FitText(text, 0.2f, colW - 0.02f, name: false), rx + 0.01f, y, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				y += 0.022f;
			}
		}
		bool Room(float need, int slots = 14)
		{
			if (y + need <= bottom)
			{
				return UiDraw.TextSlotsLeft >= slots;
			}
			return false;
		}
		void Sec(string title)
		{
			Theme.Section(title, rx, y, right, acc);
			y += 0.03f;
		}
		bool Unit(float need, int slots = 14)
		{
			total++;
			if (skip > 0)
			{
				skip--;
				return false;
			}
			if (over || !Room(need, slots))
			{
				over = true;
				return false;
			}
			drawn++;
			return true;
		}
	}

	private float CrimeScrollBar(float rx, float colW, float top, float bottom, ref float y, int total, int drawn, bool over)
	{
		_crimeTotal = total;
		if (_crimeScroll > 0 && drawn == 0)
		{
			_crimeScroll = Math.Max(0, total - 1);
		}
		if (over || _crimeScroll > 0)
		{
			Theme.ScrollBar(rx + colW + 0.004f, top, Math.Max(0.02f, bottom - top), _crimeScroll, Math.Max(1, drawn), Math.Max(1, total));
		}
		return y;
	}

	private static float StatTiles(float x, float w, float y, IList<(string num, string label, (int r, int g, int b) col)> tiles, int perRow, float bottom = 1f)
	{
		int num = Math.Min(perRow, Math.Max(1, tiles.Count));
		float num2 = (w - 0.008f * (float)(num - 1)) / (float)num;
		for (int i = 0; i < tiles.Count; i++)
		{
			int num3 = i % num;
			if (num3 == 0 && i > 0)
			{
				y += 0.064f;
			}
			if (y + 0.056f > bottom || UiDraw.TextSlotsLeft < 6)
			{
				return y;
			}
			float num4 = x + (float)num3 * (num2 + 0.008f);
			var (text, text2, tuple2) = tiles[i];
			UiDraw.Rect(num4, y, num2, 0.056f, Theme.Card.r, Theme.Card.g, Theme.Card.b, 235);
			Theme.Hairline(num4, y, num2, 0.056f, Theme.CardHi.r, Theme.CardHi.g, Theme.CardHi.b, 235);
			float num5 = 0.17f;
			while (num5 > 0.12f && Theme.CapsWidth(text2, num5) > num2 - 0.01f)
			{
				num5 -= 0.01f;
			}
			float num6 = 0.0285f;
			float num7 = num5 * 0.075f;
			float num8 = y + (0.056f - num6 - 0.002f - num7) / 2f;
			UiDraw.TextFont(text, UiDraw.TitleFont, num4 + num2 / 2f - Theme.CapsWidth(text, 0.38f) / 2f - 0.0008f, num8, 0.38f, tuple2.Item1, tuple2.Item2, tuple2.Item3);
			UiDraw.TextFont(text2, UiDraw.TitleFont, num4 + num2 / 2f - Theme.CapsWidth(text2, num5) / 2f - 0.0008f, num8 + num6 + 0.002f, num5, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		return y + 0.056f + 0.014f;
	}

	private static void Stars(float x, float cy, int rank)
	{
		float num = 0.016f;
		float num2 = num / UiDraw.Aspect;
		float num3 = 0.0012f;
		bool flag = UiDraw.EnsureTextureDict("generic_textures");
		for (int i = 0; i < 5; i++)
		{
			float num4 = x + (float)i * (num2 + num3) + num2 / 2f;
			bool flag2 = i < Math.Max(0, Math.Min(5, rank));
			if (flag)
			{
				UiDraw.Sprite("generic_textures", "star", num4, cy, num2, num, 0f, flag2 ? Theme.Gold.r : 78, flag2 ? Theme.Gold.g : 75, flag2 ? Theme.Gold.b : 70, flag2 ? 255 : 235);
			}
			else
			{
				UiDraw.Rect(num4 - num2 * 0.3f, cy - num * 0.3f, num2 * 0.6f, num * 0.6f, flag2 ? Theme.Gold.r : 70, flag2 ? Theme.Gold.g : 68, flag2 ? Theme.Gold.b : 64, 230);
			}
		}
	}

	private static void TwoSided(float x, float y, float w, int value, (int r, int g, int b) c)
	{
		float num = 0.0046296297f;
		float num2 = x + w / 2f;
		UiDraw.Rect(x, y, w, num, Theme.CardHi.r, Theme.CardHi.g, Theme.CardHi.b, 235);
		float num3 = (float)Math.Max(-100, Math.Min(100, value)) / 100f * (w / 2f);
		if (num3 >= 0f)
		{
			UiDraw.Rect(num2, y, num3, num, c.r, c.g, c.b, 255);
		}
		else
		{
			UiDraw.Rect(num2 + num3, y, 0f - num3, num, c.r, c.g, c.b, 255);
		}
		UiDraw.Rect(num2 - 0.00052083336f, y - 0.0018518518f, 0.0010416667f, num + 0.0037037036f, 235, 230, 220, 220);
	}

	private static string KeyOf(ListEntry e)
	{
		if (e?.Rec == null)
		{
			return "a:" + (e?.Acq?.Id ?? e?.Acq?.Name);
		}
		return "r:" + (e.Rec.Id ?? e.Rec.Name);
	}

	private List<NemesisRecord> MembersOf(Gang g)
	{
		if (g == null || !g.StoryOnly)
		{
			return _mod.Roster.Where((NemesisRecord n) => n.Gang == g?.Id).ToList();
		}
		return _mod.StoryRoster;
	}

	private static string FactionName(Gang g)
	{
		return g?.Name ?? Loc.T("menu.unaffiliated", "Unaffiliated");
	}

	private static (int r, int g, int b) AccentOf(Gang g)
	{
		return g?.Accent ?? UnaffiliatedGrey;
	}

	private void DrawFactionBar(string status)
	{
		List<string> names = Gangs.All.Select((Gang g) => g.Name).Concat(new string[2]
		{
			"Van der Linde",
			Loc.T("menu.unaffiliated", "Unaffiliated")
		}).ToList();
		Theme.FactionBar(0.13499999f, names, _faction, Faction != null, AccentOf(Faction), status, null, chipAsText: false, PickFaction, WipedOutTabs(0));
		float num = 0.17499998f;
		Gang faction = Faction;
		if (faction != null && faction.StoryOnly)
		{
			Theme.NoteBand(num, Loc.T("menu.your_own_gang_as_the", "Your own gang, as the story has it - their lives and minds on each page. Nobody here will come for you."));
			Theme.StrengthRow(num + 0.032f, -1, null, null);
			Theme.GroundRow(num + 0.032f + 0.028f, null);
		}
		else if (faction != null)
		{
			Theme.NotorietyBand(num, _mod.NotorietyOf(faction), null, null, null, _mod.AgendaText(faction, null, shown: true));
			(double, double, double, double) tuple = _mod.StrengthParts(faction);
			int strength = _mod.Strength(faction);
			Theme.StrengthRow(num + 0.032f, strength, _mod.StrengthTextOf(faction), new(string, double)[4]
			{
				(Loc.T("menu.holding", "HOLDING"), tuple.Item1),
				(Loc.T("menu.men", "MEN"), tuple.Item2),
				(Loc.T("menu.money", "MONEY"), tuple.Item3),
				(Loc.T("menu.supplies", "SUPPLIES"), tuple.Item4)
			});
			var (item, item2, item3) = _mod.GroundOf(faction);
			Theme.GroundRow(num + 0.032f + 0.028f, new(string, List<string>, (int, int, int))[3]
			{
				(Loc.T("menu.holds", "HOLDS"), item, Theme.Good),
				(Loc.T("menu.strong_in", "STRONG IN"), item2, Theme.Text),
				(Loc.T("menu.a_foothold_in", "A FOOTHOLD IN"), item3, Theme.Dim)
			}, _mod.IsDestroyed(faction) ? Loc.T("menu.wiped_out_no_ground", "Wiped out - no ground left") : Loc.T("menu.no_ground_of_their_own", "No ground of their own"));
		}
		else
		{
			Theme.NoteBand(num, Loc.T("menu.no_notoriety_here_each_of", "No notoriety here - each of these men holds his own grudge."));
			Theme.StrengthRow(num + 0.032f, -1, null, null);
			Theme.GroundRow(num + 0.032f + 0.028f, null);
		}
	}

	private HashSet<int> WipedOutTabs(int first)
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < Gangs.All.Length; i++)
		{
			if (_mod.IsDestroyed(Gangs.All[i]))
			{
				hashSet.Add(first + i);
			}
		}
		return hashSet;
	}

	private void PickFaction(int i)
	{
		if (i != _faction)
		{
			NemesisMod.UiSound((i > _faction) ? "BUMPER_RIGHT" : "BUMPER_LEFT");
			_faction = i;
			_row = -1;
			_col = 0;
			_scrollY = 0f;
			Array.Clear(_offsets, 0, _offsets.Length);
		}
	}

	private bool HoverCard(int r, int c)
	{
		if (_row == r && _col == c)
		{
			return false;
		}
		_row = r;
		_col = c;
		return true;
	}

	public void ShowWorld()
	{
		_worldPage = true;
		_detail = null;
		_worldPerson = -1;
		_confirmForget = false;
	}

	internal void ShowPage(NemesisRecord r)
	{
		_worldPage = false;
		_detail = r;
		_action = 0;
		_confirmForget = false;
		_historyScroll = 0;
		_crimeScroll = 0;
	}

	public bool ShowArthur()
	{
		_mod.MarkYouInStoryGang();
		NemesisRecord nemesisRecord = _mod.StoryRoster.FirstOrDefault((NemesisRecord r) => r.Id == NemesisMod.YouId);
		if (nemesisRecord == null)
		{
			return false;
		}
		_worldPage = false;
		_resetOpen = false;
		_worldPerson = -1;
		_confirmForget = false;
		_faction = Gangs.All.Length;
		_detail = nemesisRecord;
		_action = 0;
		_historyScroll = 0;
		_crimeScroll = 0;
		return true;
	}

	public void ShowHierarchy()
	{
		_worldPage = false;
		_detail = null;
		_worldPerson = -1;
		_confirmForget = false;
		_resetOpen = false;
	}

	public void ShowRecord(NemesisRecord r)
	{
		if (r != null)
		{
			_worldPage = false;
			_resetOpen = false;
			_worldPerson = -1;
			_confirmForget = false;
			int num = Array.FindIndex(Gangs.All, (Gang g) => g.Id == r.Gang);
			_faction = ((num >= 0) ? num : ((r.Story || r.Gang == Gangs.VanDerLinde.Id) ? Gangs.All.Length : (Gangs.All.Length + 1)));
			_detail = r;
			_action = 0;
			_historyScroll = 0;
			_crimeScroll = 0;
		}
	}

	public void ShowEvent(WorldEvent e)
	{
		ShowWorld();
		_worldFilter = 0;
		_worldMouseTop = -1;
		_worldIndex = Math.Max(0, _mod.ChronicleFor(0).IndexOf(e));
	}

	public void ShowWar(WarRecord w)
	{
		ShowWorld();
		_worldFilter = WarsFilter;
		_worldMouseTop = -1;
		_warSel = Math.Max(0, _mod.WarList().FindIndex(((WarRecord w, bool live) p) => p.w == w));
	}

	public RosterMenu(NemesisMod mod)
	{
		_mod = mod;
	}

	public void Open()
	{
		if (!IsOpen)
		{
			Toggle();
		}
	}

	public void Close()
	{
		if (IsOpen)
		{
			Toggle();
		}
	}

	public void Toggle()
	{
		IsOpen = !IsOpen;
		if (IsOpen)
		{
			_mod.MarkYouInStoryGang();
		}
		_detail = null;
		_worldPage = false;
		_resetOpen = false;
		_worldPerson = -1;
		_row = -1;
		_confirmForget = false;
		Array.Clear(_offsets, 0, _offsets.Length);
	}

	private List<Row> BuildRows()
	{
		return BuildRows(Faction);
	}

	private List<Row> BuildRows(Gang gang)
	{
		List<NemesisRecord> source = MembersOf(gang);
		string succ = ((gang != null) ? _mod.SuccessorId(gang) : null);
		List<NemesisRecord> list = (from n in source
			where n.IsAlive && !n.PresumedDead && (succ == null || n.Id != succ)
			orderby n.Rank descending, n.Hate descending, n.Name
			select n).ToList();
		List<NemesisRecord> list2 = (from n in source.Where((NemesisRecord n) => !n.IsAlive || n.PresumedDead).Reverse()
			orderby (n.History == null || n.History.Count <= 0) ? DateTime.MinValue : n.History.Max((HistoryEntry h) => h.At) descending
			select n).ToList();
		List<Row> list3 = new List<Row>();
		if (gang != null)
		{
			if (!gang.StoryOnly)
			{
				(string name, string blurb, bool vacant) tuple = _mod.LeaderCard(gang);
				string item = tuple.name;
				string item2 = tuple.blurb;
				bool item3 = tuple.vacant;
				NemesisRecord nemesisRecord = (item3 ? null : _mod.LeaderPageOf(gang));
				list3.Add(new Row
				{
					Tier = Tier.Leader,
					Label = Loc.T("menu.leader", "LEADER"),
					Slots = 1,
					FixedSeats = true,
					Items = ((nemesisRecord != null) ? new List<NemesisRecord> { nemesisRecord } : new List<NemesisRecord>()),
					LoreName = item,
					LoreBlurb = item2,
					LoreVacant = item3
				});
			}
			List<NemesisRecord> list4 = new List<NemesisRecord>(list);
			for (int i = 0; i < gang.Tiers.Length; i++)
			{
				(string, int, int) tuple2 = gang.Tiers[i];
				string item4 = tuple2.Item1;
				int minRank = tuple2.Item2;
				int item5 = tuple2.Item3;
				bool flag = i == gang.Tiers.Length - 1;
				List<NemesisRecord> list5 = (flag ? list4.ToList() : list4.Where((NemesisRecord n) => n.Rank >= minRank).Take(item5).ToList());
				list4.RemoveAll(list5.Contains);
				string standing = ((item4 == "BOYS") ? "One of the Boys" : (item4.Substring(0, 1) + item4.Substring(1, item4.Length - 2).ToLowerInvariant()));
				list3.Add(new Row
				{
					Tier = Tier.Members,
					Label = item4,
					Standing = standing,
					Slots = item5,
					FixedSeats = !flag,
					Items = list5
				});
			}
		}
		else
		{
			List<NemesisRecord> boss = list.Where((NemesisRecord n) => n.Rank >= 5).Take(1).ToList();
			List<NemesisRecord> lieutenants = list.Where((NemesisRecord n) => !boss.Contains(n) && n.Rank >= 3).Take(4).ToList();
			List<NemesisRecord> items = list.Where((NemesisRecord n) => !boss.Contains(n) && !lieutenants.Contains(n)).ToList();
			list3.Add(new Row
			{
				Tier = Tier.Boss,
				Label = Loc.T("menu.boss", "BOSS"),
				Standing = Loc.T("menu.boss_2", "Boss"),
				Slots = 1,
				FixedSeats = true,
				Items = boss
			});
			list3.Add(new Row
			{
				Tier = Tier.Members,
				Label = Loc.T("menu.captains", "CAPTAINS"),
				Standing = Loc.T("menu.captain", "Captain"),
				Slots = 4,
				FixedSeats = true,
				Items = lieutenants
			});
			list3.Add(new Row
			{
				Tier = Tier.Members,
				Label = Loc.T("menu.outlaws", "OUTLAWS"),
				Standing = Loc.T("menu.outlaw", "Outlaw"),
				Slots = 5,
				Items = items
			});
		}
		list3.Add(new Row
		{
			Tier = Tier.Fallen,
			Label = Loc.T("menu.fallen", "FALLEN ({count})", ("count", list2.Count)),
			Standing = Loc.T("menu.fallen_2", "Fallen"),
			Slots = 5,
			Items = list2
		});
		Layout(list3);
		return list3;
	}

	internal string StandingOf(NemesisRecord rec)
	{
		Gang gang = Gangs.ById(rec.Gang);
		if (gang == null)
		{
			if (rec.IsAlive && !rec.PresumedDead)
			{
				return Loc.T("menu.unaffiliated", "Unaffiliated");
			}
			return Loc.T("menu.fallen_2", "Fallen");
		}
		string key = rec.Id ?? rec.Name ?? "";
		if (_standingCache.TryGetValue(key, out (string, int) value) && UiDraw.RealMs - value.Item2 < 250)
		{
			return value.Item1;
		}
		float z = _z;
		float scrollY = _scrollY;
		string text = Loc.T("menu.unknown", "Unknown");
		foreach (Row item in BuildRows(gang))
		{
			if (item.Items.Contains(rec))
			{
				text = ((item.Tier != Tier.Fallen) ? Loc.T("menu.of_the", "{standing} of the {gang}", ("standing", item.Standing), ("gang", gang.Name)) : item.Standing);
				break;
			}
		}
		_z = z;
		_scrollY = scrollY;
		if (_standingCache.Count > 200)
		{
			_standingCache.Clear();
		}
		_standingCache[key] = (text, UiDraw.RealMs);
		return text;
	}

	private float T(float scale)
	{
		return Math.Max(0.17f, scale * _z);
	}

	private int Shown(Row row)
	{
		if (row.Tier != Tier.Fallen)
		{
			if (!row.FixedSeats)
			{
				return row.Items.Count;
			}
			return Math.Max(row.Slots, row.Items.Count);
		}
		return Math.Min(PerLine, row.Items.Count);
	}

	private int LinesOf(Row row)
	{
		if (row.Tier != Tier.Fallen)
		{
			return Math.Max(1, (Shown(row) + PerLine - 1) / PerLine);
		}
		return 1;
	}

	private float RowHeight(Row row)
	{
		return (float)LinesOf(row) * CH + (float)(LinesOf(row) - 1) * LineGap;
	}

	private float Stack(List<Row> rows)
	{
		float num = 0.31299996f;
		float num2 = num;
		foreach (Row row in rows)
		{
			if (row.Tier == Tier.Fallen)
			{
				num += 0.015f;
			}
			row.Y = num;
			num2 = num + RowHeight(row);
			num = num2 + RowGap;
		}
		return num2;
	}

	private void Layout(List<Row> rows)
	{
		if (_zoomIndex < 0)
		{
			_z = 1f;
			while (_z > 0.5f && Stack(rows) > 0.848f)
			{
				_z -= 0.05f;
			}
		}
		else
		{
			_z = ZoomLevels[_zoomIndex];
		}
		Stack(rows);
	}

	private void Zoom(int dir)
	{
		if (_zoomIndex < 0)
		{
			_zoomIndex = 0;
			for (int i = 0; i < ZoomLevels.Length; i++)
			{
				if (ZoomLevels[i] <= _z + 0.001f)
				{
					_zoomIndex = i;
				}
			}
		}
		_zoomIndex = Math.Max(0, Math.Min(ZoomLevels.Length - 1, _zoomIndex + dir));
	}

	private float RowStartX(Row row)
	{
		int num = Math.Max(1, Math.Min(PerLine, Shown(row)));
		return 0.5f - ((float)num * CW + (float)(num - 1) * Gap) / 2f;
	}

	private float SeatX(Row row, int seat)
	{
		return RowStartX(row) + (float)((row.Tier == Tier.Fallen) ? seat : (seat % PerLine)) * (CW + Gap);
	}

	private float SeatY(Row row, int seat)
	{
		return row.Y + (float)((row.Tier != Tier.Fallen) ? (seat / PerLine) : 0) * (CH + LineGap);
	}

	private int SeatOf(Row row, int r, int item)
	{
		if (row.Tier != Tier.Fallen)
		{
			return item;
		}
		return item - _offsets[r];
	}

	private int LineOf(Row row, int seat)
	{
		if (row.Tier != Tier.Fallen)
		{
			return seat / PerLine;
		}
		return 0;
	}

	private float Sy(float y)
	{
		return y - _scrollY;
	}

	private static bool Visible(float y, float h)
	{
		if (y >= 0.27199998f)
		{
			return y + h <= 0.849f;
		}
		return false;
	}

	private void JumpList(bool end)
	{
		if (_detail != null)
		{
			if (_storyView)
			{
				_storyScroll = (end ? Math.Max(0, _storyTotal - 1) : 0);
			}
			else if (_crimeView)
			{
				_crimeScroll = (end ? Math.Max(0, _crimeTotal - 1) : 0);
			}
			else
			{
				_historyScroll = (end ? Math.Max(0, DetailLines(_detail, out var _, out var _).Count - 1) : 0);
			}
		}
		else if (_worldPage)
		{
			if (_worldFilter == WarsFilter)
			{
				int count = _mod.WarList().Count;
				_warSel = (end ? Math.Max(0, count - 1) : 0);
				_warEvScroll = 0;
			}
			else
			{
				int num = Math.Max(0, _mod.ChronicleFor(_worldFilter).Count - 1);
				_worldIndex = (end ? num : 0);
				_worldPerson = -1;
				_worldMouseTop = -1;
			}
		}
		else if (Faction == null)
		{
			List<ListEntry> list = Entries();
			if (list.Count != 0)
			{
				_listIndex = (end ? (list.Count - 1) : 0);
				_listKey = KeyOf(list[_listIndex]);
			}
		}
		else if (!end && BuildRows().Count != 0)
		{
			_row = 0;
			_col = 0;
			_scrollY = 0f;
		}
	}

	public bool HandleKey(Keys key)
	{
		if (_resetOpen)
		{
			return HandleResetKey(key);
		}
		switch (key)
		{
		case Keys.F23:
		case Keys.F24:
			JumpList(key == Keys.F23);
			NemesisMod.UiSound((key == Keys.F24) ? "NAV_UP" : "NAV_DOWN");
			return true;
		case Keys.Home:
		case Keys.A:
			if (ShowArthur())
			{
				return true;
			}
			break;
		}
		if (_detail != null)
		{
			return HandleDetailKey(key);
		}
		if (_worldPage)
		{
			return HandleWorldKey(key);
		}
		if (Faction == null)
		{
			return HandleListKey(key);
		}
		List<Row> list = BuildRows();
		EnsureSelection(list);
		switch (key)
		{
		case Keys.Left:
			if (_row >= 0)
			{
				_col = Math.Max(0, _col - 1);
			}
			break;
		case Keys.Right:
			if (_row >= 0)
			{
				_col = Math.Min(list[_row].Items.Count - 1, _col + 1);
			}
			break;
		case Keys.Up:
			MoveRow(list, -1);
			break;
		case Keys.Down:
			MoveRow(list, 1);
			break;
		case Keys.Return:
			if (_row >= 0)
			{
				_detail = list[_row].Items[_col];
				_action = 0;
				_confirmForget = false;
				_historyScroll = 0;
				_crimeScroll = 0;
			}
			break;
		case Keys.P:
			if (_row >= 0 && _mod.DebugOn && !list[_row].Items[_col].Story && !list[_row].Items[_col].LeaderPage)
			{
				PromoteAndFollow(list[_row].Items[_col]);
			}
			break;
		case Keys.H:
			if (_mod.DebugOn && Faction != null && !Faction.StoryOnly)
			{
				_mod.AddCampHere(Faction);
			}
			break;
		case Keys.R:
			if (_mod.DebugOn)
			{
				_mod.SetRandomAmbushes(!_mod.Config.RandomAmbushes);
			}
			else
			{
				_mod.OpenGuide();
			}
			break;
		case Keys.G:
			_mod.OpenGuide();
			break;
		case Keys.O:
			_mod.OpenSetupScreen();
			break;
		case Keys.N:
			_mod.CycleMessages();
			break;
		case Keys.C:
			_mod.CycleNameCards();
			break;
		case Keys.Add:
		case Keys.Oemplus:
			Zoom(1);
			Layout(list);
			break;
		case Keys.Subtract:
		case Keys.OemMinus:
			Zoom(-1);
			Layout(list);
			break;
		case Keys.Z:
			_zoomIndex = -1;
			_scrollY = 0f;
			Layout(list);
			break;
		case Keys.E:
		case Keys.Q:
			_faction = (_faction + ((key == Keys.E) ? 1 : (FactionCount - 1))) % FactionCount;
			_row = -1;
			_col = 0;
			_scrollY = 0f;
			Array.Clear(_offsets, 0, _offsets.Length);
			return true;
		case Keys.Back:
			Toggle();
			break;
		default:
			return false;
		}
		if (_row >= 0)
		{
			KeepVisible(list[_row], _row);
		}
		return true;
	}

	private List<ListEntry> Entries()
	{
		(bool, int, int) entriesKey = (_listAll, _mod.Roster.Count, _listSort);
		if (_entriesCache != null && entriesKey.Equals(_entriesKey) && UiDraw.RealMs - _entriesAt < 250)
		{
			return _entriesCache;
		}
		_entriesKey = entriesKey;
		_entriesAt = UiDraw.RealMs;
		return _entriesCache = EntriesNow();
	}

	private List<ListEntry> EntriesNow()
	{
		List<ListEntry> list = (from r in Unaffiliated()
			select new ListEntry
			{
				Rec = r
			}).ToList();
		if (_listAll)
		{
			list.AddRange(from a in _mod.PeopleForList()
				select new ListEntry
				{
					Acq = a
				});
		}
		switch (_listSort)
		{
		case 1:
			return list.OrderBy(Dead).ThenBy(NameOf, StringComparer.OrdinalIgnoreCase).ToList();
		case 2:
			return list.OrderBy(Dead).ThenByDescending((ListEntry e) => (e.Rec == null) ? e.Acq.LastGameMin : e.Rec.LastGameMin).ThenBy(NameOf, StringComparer.OrdinalIgnoreCase)
				.ToList();
		case 3:
			return list.OrderBy(Dead).ThenByDescending((ListEntry e) => (e.Rec == null) ? e.Acq.Grudge : (1000 + e.Rec.Hate)).ThenBy(NameOf, StringComparer.OrdinalIgnoreCase)
				.ToList();
		case 4:
			return list.OrderBy(Dead).ThenBy((ListEntry e) => string.IsNullOrEmpty(TownOf(e)) ? 1 : 0).ThenBy((ListEntry e) => TownOf(e) ?? "", StringComparer.OrdinalIgnoreCase)
				.ThenBy(NameOf, StringComparer.OrdinalIgnoreCase)
				.ToList();
		default:
			if (!_listAll)
			{
				return list;
			}
			return list.OrderBy(Dead).ThenByDescending((ListEntry e) => (e.Rec == null) ? e.Acq.LastDealt : e.Rec.LastDealt).ThenBy(NameOf, StringComparer.Ordinal)
				.ToList();
		}
		static bool Dead(ListEntry e)
		{
			if (e.Rec == null)
			{
				return e.Acq.Dead;
			}
			if (e.Rec.IsAlive)
			{
				return e.Rec.PresumedDead;
			}
			return true;
		}
		static string NameOf(ListEntry e)
		{
			return e.Rec?.Name ?? e.Acq.Name ?? "";
		}
		static string TownOf(ListEntry e)
		{
			if (e.Rec == null)
			{
				return e.Acq.Town;
			}
			return e.Rec.KillLocation;
		}
	}

	private int EntryIndexOf(NemesisRecord rec)
	{
		return Math.Max(0, Entries().FindIndex((ListEntry e) => e.Rec == rec));
	}

	private List<NemesisRecord> Unaffiliated()
	{
		return (from n in _mod.Roster
			where n.Gang == null
			orderby n.LastDealt descending, n.IsAlive && !n.PresumedDead descending, n.Name
			select n).ToList();
	}

	private bool HandleListKey(Keys key)
	{
		List<ListEntry> list = Entries();
		int num = Math.Max(0, list.Count - 1);
		if (_listKey != null)
		{
			int num2 = list.FindIndex((ListEntry e) => KeyOf(e) == _listKey);
			if (num2 >= 0)
			{
				_listIndex = num2;
			}
		}
		_listIndex = Math.Max(0, Math.Min(_listIndex, num));
		switch (key)
		{
		case Keys.F:
		case Keys.Add:
		case Keys.Subtract:
		case Keys.Oemplus:
		case Keys.OemMinus:
			_listAll = !_listAll;
			_listIndex = 0;
			_listScroll = 0;
			_listKey = null;
			break;
		case Keys.Left:
		case Keys.Right:
		case Keys.S:
			_listSort = (_listSort + ((key != Keys.Left) ? 1 : (ListSorts.Length - 1))) % ListSorts.Length;
			break;
		case Keys.Up:
			_listIndex = ((_listIndex <= 0) ? num : (_listIndex - 1));
			_listKey = ((list.Count > 0) ? KeyOf(list[_listIndex]) : null);
			break;
		case Keys.Down:
			_listIndex = ((_listIndex < num) ? (_listIndex + 1) : 0);
			_listKey = ((list.Count > 0) ? KeyOf(list[_listIndex]) : null);
			break;
		case Keys.Prior:
			_listIndex = Math.Max(0, _listIndex - 16);
			_listKey = ((list.Count > 0) ? KeyOf(list[_listIndex]) : null);
			break;
		case Keys.Next:
			_listIndex = Math.Min(num, _listIndex + 16);
			_listKey = ((list.Count > 0) ? KeyOf(list[_listIndex]) : null);
			break;
		case Keys.Return:
			if (list.Count > 0 && list[_listIndex].Rec != null)
			{
				_detail = list[_listIndex].Rec;
				_action = 0;
				_confirmForget = false;
				_historyScroll = 0;
				_crimeScroll = 0;
			}
			else if (list.Count > 0 && list[_listIndex].Acq != null)
			{
				NemesisRecord nemesisRecord = _mod.PersonRecord(list[_listIndex].Acq);
				if (nemesisRecord != null)
				{
					_detail = nemesisRecord;
					_action = 0;
					_confirmForget = false;
					_historyScroll = 0;
					_crimeScroll = 0;
				}
			}
			break;
		case Keys.P:
			if (list.Count > 0 && _mod.DebugOn && list[_listIndex].Rec != null)
			{
				NemesisRecord rec = list[_listIndex].Rec;
				_mod.Promote(rec);
				_listIndex = EntryIndexOf(rec);
			}
			break;
		case Keys.R:
			if (_mod.DebugOn)
			{
				_mod.SetRandomAmbushes(!_mod.Config.RandomAmbushes);
			}
			else
			{
				_mod.OpenGuide();
			}
			break;
		case Keys.G:
			_mod.OpenGuide();
			break;
		case Keys.O:
			_mod.OpenSetupScreen();
			break;
		case Keys.N:
			_mod.CycleMessages();
			break;
		case Keys.C:
			_mod.CycleNameCards();
			break;
		case Keys.E:
		case Keys.Q:
			_faction = (_faction + ((key == Keys.E) ? 1 : (FactionCount - 1))) % FactionCount;
			_row = -1;
			_col = 0;
			Array.Clear(_offsets, 0, _offsets.Length);
			return true;
		case Keys.Back:
			Toggle();
			break;
		default:
			return false;
		}
		return true;
	}

	private void DrawUnaffiliatedList()
	{
		List<ListEntry> list = Entries();
		if (_listKey != null)
		{
			int num = list.FindIndex((ListEntry e) => KeyOf(e) == _listKey);
			if (num >= 0)
			{
				_listIndex = num;
			}
		}
		_listIndex = Math.Max(0, Math.Min(_listIndex, list.Count - 1));
		if (list.Count > 0)
		{
			_listKey = KeyOf(list[_listIndex]);
		}
		if (_listIndex < _listScroll)
		{
			_listScroll = _listIndex;
		}
		if (_listIndex >= _listScroll + 16)
		{
			_listScroll = _listIndex - 16 + 1;
		}
		DrawHeader(Loc.T("menu.unaffiliated_2", "UNAFFILIATED"), null, UnaffiliatedGrey);
		DrawFactionBar(null);
		float num2 = 0.868f;
		Theme.PanelRect(0.07f, 0.26099998f, 0.86f, num2 - 0.26099998f);
		DrawFooter(num2, MainFooter(list: true));
		float num3 = 0.089999996f;
		float num4 = 0.37f;
		float num5 = 0.5f;
		float num6 = 0.64f;
		float num7 = 0.78f;
		(int r, int g, int b) labelColor = LabelColor;
		int item = labelColor.r;
		int item2 = labelColor.g;
		int item3 = labelColor.b;
		long num8 = _mod.GameMinutesNow();
		(string, float, int)[] array = new(string, float, int)[5]
		{
			(Loc.T("menu.name", "NAME"), num3, 1),
			(Loc.T("menu.rank_hate", "RANK  HATE"), num4, 3),
			(Loc.T("menu.status", "STATUS"), num5, -1),
			(Loc.T("menu.where_it_happened", "WHERE IT HAPPENED"), num6, 4),
			(Loc.T("menu.last_seen", "LAST SEEN"), num7, 2)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text, x, num9) = array[i];
			if (num9 == _listSort)
			{
				UiDraw.TextFont(text, UiDraw.TitleFont, x, 0.291f, 0.22f, 240, 236, 226, 255, underline: true);
			}
			else
			{
				UiDraw.TextFont(text, UiDraw.TitleFont, x, 0.291f, 0.22f, item, item2, item3);
			}
			if (num9 > 0)
			{
				int sv = num9;
				UiMouse.Region(x, 0.287f, Theme.CapsWidth(text, 0.22f) + 0.008f, 0.026f, () => false, delegate
				{
					_listSort = ((_listSort != sv) ? sv : 0);
				});
			}
		}
		Theme.Divider(0.08f, 0.315f, 0.84000003f);
		if (list.Count == 0)
		{
			UiDraw.Text(_listAll ? Loc.T("menu.nobody_you_know_by_name", "Nobody you know by name yet. Greet people to learn their names.") : Loc.T("menu.nobody_holds_a_grudge_yet", "Nobody holds a grudge yet. Rob, beat, shoot or insult a stranger - or let one kill you - and he may come back for you."), num3, 0.331f, 0.26f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		float num10 = 0.321f;
		float top = num10;
		int num11 = 5 * ((!UiDraw.GameFont) ? 1 : 2);
		int num12 = Math.Max(3, Math.Min(16, (UiDraw.TextSlotsLeft - 34) / num11));
		if (_listIndex >= _listScroll + num12)
		{
			_listScroll = _listIndex - num12 + 1;
		}
		float num13 = 0.81799996f - num10;
		_rowH = Math.Max(0.032f, Math.Min(0.044f, num13 / (float)Math.Max(1, num12)));
		_rowGrow = (_rowH - 0.032f) / 0.011999998f;
		int num14 = _listScroll;
		while (num14 < Math.Min(list.Count, _listScroll + num12))
		{
			NemesisRecord rec = list[num14].Rec;
			bool flag = num14 == _listIndex;
			int li = num14;
			string lk = KeyOf(list[num14]);
			UiMouse.Region(0.08f, num10, 0.84000003f, _rowH - 0.003f, delegate
			{
				bool result = _listIndex != li;
				_listIndex = li;
				_listKey = lk;
				return result;
			}, delegate
			{
				UiMouse.Send(Keys.Return);
			});
			if (rec == null)
			{
				DrawPersonRow(list[num14].Acq, num14, flag, num10, num3, num4, num5, num6, num7, num8);
			}
			else
			{
				bool flag2 = !rec.IsAlive || rec.PresumedDead;
				if (flag)
				{
					Theme.SelectBox(0.08f, num10, 0.84000003f, _rowH - 0.003f);
				}
				else if (num14 % 2 == 1)
				{
					UiDraw.Rect(0.08f, num10, 0.84000003f, _rowH - 0.003f, 255, 255, 255, 8);
				}
				int num15 = (flag2 ? 125 : (flag ? 250 : 228));
				float num16 = 0.27f + 0.04f * _rowGrow;
				float num17 = 0.25f + 0.035f * _rowGrow;
				float y = num10 + (_rowH - 0.003f) / 2f - num16 * 0.0375f;
				float y2 = num10 + (_rowH - 0.003f) / 2f - num17 * 0.0375f;
				UiDraw.Text(FitText(rec.FullName ?? "", num16, num4 - num3 - 0.008f, name: false), num3, y, num16, num15, num15, num15);
				int r;
				int g;
				int b;
				if (!flag2)
				{
					(r, g, b) = _mod.HateColorOf(rec);
				}
				else
				{
					int i = num15;
					int num18 = num15;
					b = num18;
					g = i;
					r = num15;
				}
				UiDraw.Text(string.Format("{0}/{1}   {2}", rec.Rank, 5, flag2 ? "-" : _mod.HateWordOf(rec)), num4, y2, num17, r, g, b);
				bool flag3 = !flag2 && _mod.Resting(rec);
				int r2;
				int g2;
				int b2;
				if (!(rec.Status == "Dead"))
				{
					if (!(rec.Status == "Presumed dead"))
					{
						if (!(rec.Status == "Paralyzed"))
						{
							if (!flag3)
							{
								r2 = 120;
								g2 = 190;
								b2 = 110;
							}
							else
							{
								r2 = 150;
								g2 = 170;
								b2 = 210;
							}
						}
						else
						{
							r2 = 150;
							g2 = 150;
							b2 = 170;
						}
					}
					else
					{
						r2 = 200;
						g2 = 150;
						b2 = 60;
					}
				}
				else
				{
					r2 = 190;
					g2 = 55;
					b2 = 45;
				}
				UiDraw.Text(FitText((!flag2 && rec.Recovering) ? Loc.T("menu.recovering_hours", "Recovering - {hours}h", ("hours", Math.Max(1L, (rec.RecoverMinutesLeft + 59) / 60))) : (flag3 ? Loc.T("menu.lying_low_hours", "Lying low - {hours}h", ("hours", Math.Max(1L, (rec.RestUntil - num8 + 59) / 60))) : ((rec.Limp && !flag2) ? Loc.T("menu.status_limps", "{status}, limps", ("status", StatusText(rec))) : StatusText(rec))), num17, num6 - num5 - 0.008f, name: false), num5, y2, num17, r2, g2, b2);
				UiDraw.Text(FitText(string.IsNullOrEmpty(rec.KillLocation) ? "-" : rec.KillLocation, num17, num7 - num6 - 0.008f, name: false), num6, y2, num17, num15 - 20, num15 - 24, num15 - 32);
				UiDraw.Text(SeenText(rec.LastGameMin, rec.LastDealt, num8), num7, y2, num17, num15 - 30, num15 - 34, num15 - 40);
			}
			num14++;
			num10 += _rowH;
		}
		if (list.Count > 0)
		{
			NemesisRecord rec2 = list[_listIndex].Rec;
			float num19 = 0.82199997f;
			float num20 = (num19 + 0.868f) / 2f;
			Theme.HRule(0.08f, num19, 0.84000003f, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b, 200);
			string text2 = ((rec2 != null) ? Loc.T("menu.grudge", "GRUDGE") : Loc.T("menu.known", "KNOWN"));
			UiDraw.TextFont(text2, UiDraw.TitleFont, num3, num20 - 0.00975f, 0.26f, item, item2, item3);
			float num21 = num3 + Theme.CapsWidth(text2, 0.26f) + 0.016f;
			UiDraw.Text(FitText((rec2 != null) ? Pron.Her(rec2.GrudgeSummary, Models.Female(rec2.ModelHash)) : PersonLine(list[_listIndex].Acq), 0.28f, 0.92f - num21, name: false), num21, num20 - 0.010500001f, 0.28f, 200, 196, 186);
		}
		Theme.ScrollBar(0.919f, top, (float)num12 * _rowH, _listScroll, num12, list.Count);
	}

	private static string SeenText(long gameMin, DateTime real, long nowMin)
	{
		if (gameMin <= 0)
		{
			if (real.Year <= 1900)
			{
				return "-";
			}
			return Loc.DayMonth(real.Month, real.Day);
		}
		DateTime dateTime = GameDate.FromMinutes(gameMin);
		long num = Math.Max(0L, (nowMin - gameMin) / 1440);
		return Loc.T("menu.seen_when", "{date}  -  {ago}", ("date", Loc.DayMonth(dateTime.Month, dateTime.Day)), ("ago", (num == 0L) ? Loc.T("menu.today", "today") : Loc.N("menu.days_ago", num, "{n} day ago", "{n} days ago")));
	}

	private void DrawPersonRow(Acquaintance a, int i, bool sel, float y, float cName, float cRank, float cStatus, float cWhere, float cSeen, long nowMin)
	{
		float num = _rowH - 0.003f;
		if (sel)
		{
			Theme.SelectBox(0.08f, y, 0.84000003f, num);
		}
		else if (i % 2 == 1)
		{
			UiDraw.Rect(0.08f, y, 0.84000003f, num, 255, 255, 255, 8);
		}
		float num2 = 0.27f + 0.04f * _rowGrow;
		float num3 = 0.25f + 0.035f * _rowGrow;
		float y2 = y + num / 2f - num2 * 0.0375f;
		float y3 = y + num / 2f - num3 * 0.0375f;
		int num4 = (a.Dead ? 115 : (sel ? 235 : 190));
		UiDraw.Text(FitText(a.FullName ?? "", num2, cRank - cName - 0.008f, name: false), cName, y2, num2, num4, num4, num4);
		int r;
		int g;
		int b;
		if (!a.Dead && a.Grudge > 0)
		{
			if (a.Grudge < 40)
			{
				r = 205;
				g = 180;
				b = 110;
			}
			else
			{
				r = 215;
				g = 120;
				b = 60;
			}
		}
		else
		{
			int num5 = num4 - 40;
			int num6 = num4 - 40;
			int num7 = num4 - 40;
			b = num7;
			g = num6;
			r = num5;
		}
		UiDraw.Text((a.Grudge > 0) ? Loc.T("menu.grudge_2", "grudge {grudge}", ("grudge", a.Grudge)) : Loc.T("menu.no_grudge", "no grudge"), cRank, y3, num3, r, g, b);
		string text = (a.Dead ? Loc.T("menu.dead", "Dead") : ((a.Id != null) ? (a.Met ? Loc.T("menu.met", "Met") : Loc.T("menu.seen", "Seen")) : (a.Met ? Loc.T("menu.met_around_you", "Met - around you") : Loc.T("menu.around_you", "Around you"))));
		int r2;
		int g2;
		int b2;
		if (!a.Dead)
		{
			if (!a.Met)
			{
				r2 = 150;
				g2 = 150;
				b2 = 150;
			}
			else
			{
				r2 = 200;
				g2 = 196;
				b2 = 186;
			}
		}
		else
		{
			r2 = 190;
			g2 = 55;
			b2 = 45;
		}
		UiDraw.Text(text, cStatus, y3, num3, r2, g2, b2);
		UiDraw.Text(FitText(string.IsNullOrEmpty(a.Town) ? "-" : a.Town, num3, cSeen - cWhere - 0.008f, name: false), cWhere, y3, num3, num4 - 20, num4 - 24, num4 - 32);
		UiDraw.Text(SeenText(a.LastGameMin, a.LastSeen, nowMin), cSeen, y3, num3, num4 - 30, num4 - 34, num4 - 40);
	}

	private static string PersonLine(Acquaintance a)
	{
		List<string> list = new List<string>();
		list.Add(a.Met ? Loc.T("menu.part.youve_met", "you've met") : Loc.G("menu.part.only_seen", Models.Female(a.Model), "you've only seen him", "you've only seen her"));
		if (!string.IsNullOrEmpty(a.Town))
		{
			list.Add(Loc.T("menu.in", "in {town}", ("town", a.Town)));
		}
		if (!string.IsNullOrEmpty(a.Note))
		{
			list.Add(a.Note);
		}
		if (a.Fear > 0)
		{
			list.Add((a.Witnessed != null && a.Witnessed.Count > 0) ? Loc.T("menu.part.afraid_saw", "afraid of you ({fear}): {saw}", ("fear", a.Fear), ("saw", a.Witnessed[a.Witnessed.Count - 1])) : Loc.T("menu.part.afraid", "afraid of you ({fear})", ("fear", a.Fear)));
		}
		if (a.Like > 0)
		{
			list.Add(Loc.T("menu.likes_you", "likes you ({like})", ("like", a.Like)));
		}
		if (a.Favours > 0)
		{
			list.Add(Loc.N("menu.part.favours", a.Favours, "{n} favour: {notes}", "{n} favours: {notes}", ("notes", string.Join(", ", a.FavourNotes ?? new List<string>()))));
		}
		if (!string.IsNullOrEmpty(a.Temper))
		{
			list.Add(a.Temper.ToLowerInvariant());
		}
		if (a.TimesSeen > 1)
		{
			list.Add(Loc.N("menu.seen_times", a.TimesSeen, "seen {n} time", "seen {n} times"));
		}
		if (a.Grudge > 0)
		{
			list.Add(Loc.T("menu.grudge_2", "grudge {grudge}", ("grudge", a.Grudge)));
		}
		if (a.Dead)
		{
			list.Add(Loc.T("menu.dead_2", "dead"));
		}
		return string.Join(", ", list);
	}

	private void PromoteAndFollow(NemesisRecord rec)
	{
		_mod.Promote(rec);
		List<Row> list = BuildRows();
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i].Items.IndexOf(rec);
			if (num >= 0)
			{
				_row = i;
				_col = num;
				KeepVisible(list[i], i);
				break;
			}
		}
	}

	private void EnsureSelection(List<Row> rows)
	{
		if (_row >= 0 && _row < rows.Count && rows[_row].Items.Count > 0)
		{
			_col = Math.Min(_col, rows[_row].Items.Count - 1);
			return;
		}
		_row = rows.FindIndex((Row r) => r.Items.Count > 0);
		_col = 0;
	}

	private void MoveRow(List<Row> rows, int dir)
	{
		if (_row < 0)
		{
			return;
		}
		Row row = rows[_row];
		int seat = SeatOf(row, _row, _col);
		float num = SeatX(row, seat) + CW / 2f;
		int num2 = _row;
		int num3 = LineOf(row, seat) + dir;
		bool flag = false;
		int num4 = 0;
		while (num4 < 64)
		{
			if (num3 < 0 || num3 >= LinesOf(rows[num2]))
			{
				num2 += dir;
				if (num2 < 0 || num2 >= rows.Count)
				{
					if (flag)
					{
						break;
					}
					flag = true;
					num2 = ((dir <= 0) ? (rows.Count - 1) : 0);
				}
				num3 = ((dir <= 0) ? (LinesOf(rows[num2]) - 1) : 0);
			}
			Row row2 = rows[num2];
			int num5 = -1;
			float num6 = float.MaxValue;
			for (int i = 0; i < row2.Items.Count; i++)
			{
				int num7 = SeatOf(row2, num2, i);
				int num8 = num7;
				if (row2.Tier == Tier.Fallen)
				{
					num8 = Math.Max(0, Math.Min(num7, PerLine - 1));
				}
				else if (LineOf(row2, num7) != num3)
				{
					continue;
				}
				float num9 = Math.Abs(SeatX(row2, num8) + CW / 2f - num) + ((num8 != num7) ? 1f : 0f);
				if (num9 < num6)
				{
					num6 = num9;
					num5 = i;
				}
			}
			if (num5 >= 0)
			{
				_row = num2;
				_col = num5;
				break;
			}
			num4++;
			num3 += dir;
		}
	}

	private void KeepVisible(Row row, int rowIndex)
	{
		if (row.Tier != Tier.Fallen)
		{
			_offsets[rowIndex] = 0;
			return;
		}
		if (_col < _offsets[rowIndex])
		{
			_offsets[rowIndex] = _col;
		}
		if (_col >= _offsets[rowIndex] + PerLine)
		{
			_offsets[rowIndex] = _col - PerLine + 1;
		}
	}

	private void ScrollToSelection(List<Row> rows)
	{
		float num = ((rows.Count == 0) ? 0f : (rows[rows.Count - 1].Y + RowHeight(rows[rows.Count - 1])));
		if (_row >= 0)
		{
			Row row = rows[_row];
			int seat = SeatOf(row, _row, _col);
			float num2 = SeatY(row, seat) - ((LineOf(row, seat) == 0) ? 0.035f : 0.005f);
			float num3 = SeatY(row, seat) + CH;
			if (num2 - _scrollY < 0.27299997f)
			{
				_scrollY = num2 - 0.27299997f;
			}
			if (num3 - _scrollY > 0.848f)
			{
				_scrollY = num3 - 0.848f;
			}
		}
		_scrollY = Math.Max(0f, Math.Min(_scrollY, Math.Max(0f, num - 0.848f)));
	}

	private bool HandleDetailKey(Keys key)
	{
		int count = DetailActions().Count;
		switch (key)
		{
		case Keys.Left:
		case Keys.Up:
			_action = (_action - 1 + count) % count;
			_confirmForget = false;
			return true;
		case Keys.Right:
		case Keys.Down:
			_action = (_action + 1) % count;
			_confirmForget = false;
			return true;
		case Keys.Return:
			ActivateDetail();
			return true;
		case Keys.Back:
			_detail = null;
			_confirmForget = false;
			return true;
		case Keys.E:
		case Keys.Q:
			StepPerson((key == Keys.E) ? 1 : (-1));
			return true;
		case Keys.M:
		case Keys.R:
			if (_histView)
			{
				_histView = false;
				_mindView = true;
			}
			else if (_mindView)
			{
				_mindView = false;
				_crimeView = true;
			}
			else if (_crimeView)
			{
				_crimeView = false;
				_storyView = true;
			}
			else if (_storyView)
			{
				_storyView = false;
			}
			else
			{
				_histView = true;
			}
			_crimeScroll = 0;
			_storyScroll = 0;
			return true;
		case Keys.Prior:
		case Keys.Subtract:
		case Keys.OemMinus:
			if (_storyView)
			{
				_storyScroll = Math.Max(0, _storyScroll - 3);
				return true;
			}
			if (_crimeView)
			{
				_crimeScroll = Math.Max(0, _crimeScroll - 3);
				return true;
			}
			_historyScroll = Math.Max(0, _historyScroll - 3);
			return true;
		case Keys.Next:
		case Keys.Add:
		case Keys.Oemplus:
		{
			if (_storyView)
			{
				_storyScroll = Math.Min(Math.Max(0, _storyTotal - 1), _storyScroll + 3);
				return true;
			}
			if (_crimeView)
			{
				_crimeScroll = Math.Min(Math.Max(0, _crimeTotal - 1), _crimeScroll + 3);
				return true;
			}
			_historyScroll = Math.Min(Math.Max(0, DetailLines(_detail, out var _, out var _).Count - 1), _historyScroll + 3);
			return true;
		}
		default:
			return false;
		}
	}

	private void StepPerson(int dir)
	{
		List<NemesisRecord> list = (_worldPage ? WorldPeople(SelectedEvent()) : ((Faction != null) ? (from n in BuildRows().SelectMany((Row r) => r.Items)
			where n != null
			select n).Distinct().ToList() : (from n in Entries().Select(delegate(ListEntry e)
			{
				NemesisRecord nemesisRecord = e.Rec;
				if (nemesisRecord == null)
				{
					if (!_listAll)
					{
						return (NemesisRecord)null;
					}
					nemesisRecord = _mod.PersonRecord(e.Acq);
				}
				return nemesisRecord;
			})
			where n != null
			select n).ToList()));
		if (list.Count < 2)
		{
			return;
		}
		int num = list.IndexOf(_detail);
		NemesisRecord next = list[(num >= 0) ? ((num + dir + list.Count) % list.Count) : 0];
		_detail = next;
		_action = 0;
		_confirmForget = false;
		_historyScroll = 0;
		_crimeScroll = 0;
		if (_worldPage)
		{
			_worldPerson = list.IndexOf(next);
			return;
		}
		if (Faction == null)
		{
			List<ListEntry> list2 = Entries();
			int num2 = list2.FindIndex((ListEntry e) => e.Rec == next || (e.Acq != null && next.Person && next.PersonAcq == e.Acq));
			if (num2 >= 0)
			{
				_listIndex = num2;
				_listKey = KeyOf(list2[num2]);
			}
			return;
		}
		List<Row> list3 = BuildRows();
		for (int i = 0; i < list3.Count; i++)
		{
			int num3 = list3[i].Items.IndexOf(next);
			if (num3 >= 0)
			{
				_row = i;
				_col = num3;
				break;
			}
		}
	}

	private void ActivateDetail()
	{
		_action = Math.Min(_action, DetailActions().Count - 1);
		switch (DetailActions()[_action])
		{
		case "Promote":
			_mod.Promote(_detail);
			break;
		case "Summon Now":
			_mod.RequestSummon(_detail);
			Toggle();
			break;
		case "Track Camp":
			_mod.TrackCamp(_detail);
			Toggle();
			break;
		case "X-Rays":
			if (_detail.Person)
			{
				_mod.OpenPersonXRays(_detail.PersonAcq);
			}
			else
			{
				_mod.OpenXRays(_detail);
			}
			break;
		case "Forget Him":
		case "Forget Her":
			if (!_confirmForget)
			{
				_confirmForget = true;
				break;
			}
			_mod.Forget(_detail);
			_detail = null;
			_confirmForget = false;
			break;
		default:
			_detail = null;
			break;
		}
	}

	private List<string> DetailActions()
	{
		List<string> list = new List<string>();
		if (_detail.Person && _mod.XRayOnPerson(_detail.PersonAcq) > 0)
		{
			list.Add("X-Rays");
		}
		if (_detail.Story || _detail.Person || _detail.LeaderPage)
		{
			list.Add("Back");
			return list;
		}
		if (_mod.DebugOn && _detail.IsAlive && _detail.Rank < 5)
		{
			list.Add("Promote");
		}
		if (_mod.DebugOn && _detail.CanHunt && _mod.ActiveRecord == null)
		{
			list.Add("Summon Now");
		}
		if (_mod.CanTrackCamp(_detail))
		{
			list.Add("Track Camp");
		}
		if (_mod.XRayShotsOn(_detail) > 0)
		{
			list.Add("X-Rays");
		}
		if (_mod.DebugOn)
		{
			list.Add(Models.Female(_detail.ModelHash) ? "Forget Her" : "Forget Him");
		}
		list.Add("Back");
		return list;
	}

	public void Draw()
	{
		if (_detail != null && !_detail.Person && !_detail.LeaderPage && !_mod.Roster.Contains(_detail) && !_mod.StoryRoster.Contains(_detail))
		{
			_detail = null;
		}
		Theme.Window(0.04f, ((_detail != null) ? 0.868f : 0.868f) + 0.034f);
		if (_detail != null)
		{
			DrawDetail();
		}
		else if (_worldPage)
		{
			DrawWorld();
		}
		else
		{
			DrawHierarchy();
		}
		if (_resetOpen)
		{
			DrawResetPanel();
		}
	}

	private void DrawHierarchy()
	{
		if (Faction == null)
		{
			DrawUnaffiliatedList();
			return;
		}
		List<Row> list = BuildRows();
		EnsureSelection(list);
		if (_row >= 0)
		{
			KeepVisible(list[_row], _row);
		}
		ScrollToSelection(list);
		Gang faction = Faction;
		List<NemesisRecord> list2 = MembersOf(faction);
		if (!faction.StoryOnly)
		{
			list2.Count((NemesisRecord n) => n.CanHunt && !n.PresumedDead);
		}
		if (_zoomIndex >= 0)
		{
			Loc.T("menu.zoom", "  -  zoom {percent}%", ("percent", (int)Math.Round(_z * 100f)));
		}
		bool flag;
		if (!faction.StoryOnly)
		{
			flag = _mod.LeaderCard(faction).vacant;
		}
		else
		{
			_ = faction.LeaderName;
			flag = false;
		}
		DrawHeader(FactionName(faction).ToUpperInvariant(), faction.Placeholder ? Loc.T("menu.hierarchy_coming_soon", "Hierarchy  -  coming soon") : (_mod.IsDestroyed(faction) ? null : (flag ? Loc.T("menu.no_leader_the_seat_is", "No leader - the seat is open") : null)), AccentOf(faction));
		_mod.NotorietyOf(faction);
		DrawFactionBar(null);
		Theme.PanelRect(0.07f, 0.26099998f, 0.86f, 0.607f);
		if (faction.Placeholder)
		{
			UiDraw.Text(Loc.T("menu.the_hierarchy_is_coming_their", "The {gang} hierarchy is coming: their ranks will rise, fall and shift on their own. Nobody has joined yet.", ("gang", faction.Name)), 0.089999996f, 0.838f, 0.24f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		else if (list2.Count == 0)
		{
			UiDraw.Text(Loc.T("menu.nobody_of_the_has_crossed", "Nobody of the {gang} has crossed you yet. Kill one - or let one kill you - and he takes his place here.", ("gang", faction.Name)), 0.089999996f, 0.838f, 0.24f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		DrawFooter(0.868f, MainFooter(list: false));
		DrawConnectors(list);
		int num = 0;
		foreach (Row item in list)
		{
			if (item.LoreName != null)
			{
				continue;
			}
			for (int i = 0; i < Shown(item); i++)
			{
				if (((item.Tier == Tier.Fallen) ? (_offsets[list.IndexOf(item)] + i) : i) < item.Items.Count && Visible(Sy(SeatY(item, i)), CH))
				{
					num++;
				}
			}
		}
		int num2 = UiDraw.TextSlotsLeft - 40;
		_leanStat = faction.OrdersNotFeelings || faction.StoryOnly || num2 < num * 6;
		_leanTitle = num2 < num * 4;
		_rawNames = num2 < num * 2;
		if ((double)UiDraw.RealMs - _textLogAt > 5000.0 || _textLogFor != faction.Id)
		{
			_textLogAt = UiDraw.RealMs;
			_textLogFor = faction.Id;
			_mod.MenuLog(string.Format("TEXT hierarchy {0}: last frame {1}/{2} slots, {3} texts cut, {4} rects ({5} before the cards) - now {6} used before the cards, {7} cards shown, lean{8}{9}{10}", faction.Id, UiDraw.LastFrameSlots, UiDraw.TextSlotLimit, UiDraw.LastFrameSkipped, UiDraw.LastFrameRects, UiDraw.RectsThisFrame, UiDraw.TextSlotsThisFrame, num, _leanStat ? " stat" : "", _leanTitle ? " title" : "", _rawNames ? " names" : ""));
		}
		for (int j = 0; j < 5; j++)
		{
			for (int k = 0; k < list.Count; k++)
			{
				DrawRow(list[k], k, j);
			}
		}
		_ = Theme.Dim;
		float num3 = list[list.Count - 1].Y + RowHeight(list[list.Count - 1]) - 0.27299997f;
		float num4 = 0.57500005f;
		if (num3 > num4 + 0.001f)
		{
			Theme.ScrollBar(0.919f, 0.27299997f, num4, _scrollY / num3, num4 / num3);
		}
	}

	private void DrawRow(Row row, int r, int pass)
	{
		var (r2, g, b) = LabelColor;
		if (pass > 0)
		{
			if (row.LoreName != null || row.Items.Count == 0)
			{
				return;
			}
			for (int i = 0; i < Shown(row); i++)
			{
				int num = ((row.Tier == Tier.Fallen) ? (_offsets[r] + i) : i);
				float y = Sy(SeatY(row, i));
				if (num < row.Items.Count && Visible(y, CH))
				{
					DrawCard(row.Items[num], SeatX(row, i), y, r == _row && num == _col, row.Tier == Tier.Fallen, pass);
				}
			}
			return;
		}
		float num2 = Sy(row.Y) - 0.028f;
		if (num2 >= 0.26799998f && num2 + 0.02f <= 0.848f)
		{
			Theme.Section(row.Label, 0.085999995f, num2, 0.07f, (row.Tier == Tier.Fallen) ? Theme.Faint : AccentOf(Faction));
		}
		if (row.LoreName != null)
		{
			if (!Visible(Sy(row.Y), CH))
			{
				return;
			}
			float x = RowStartX(row);
			float y2 = Sy(row.Y);
			DrawLoreLeader(row, x, y2, r == _row && _col == 0 && row.Items.Count > 0);
			if (row.Items.Count > 0)
			{
				int rr = r;
				UiMouse.Region(x, y2, CW, CH, () => HoverCard(rr, 0), delegate
				{
					UiMouse.Send(Keys.Return);
				});
			}
			return;
		}
		if (!row.FixedSeats && row.Items.Count == 0)
		{
			if (Visible(Sy(row.Y), CH))
			{
				UiDraw.Text(Loc.T("menu.none_yet", "None yet"), 0.5f - Theme.MixedWidth(Loc.T("menu.none_yet", "None yet"), 0.26f, 0.0222f) / 2f, Sy(row.Y) + CH / 2f - 0.012f, 0.26f, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b);
			}
			return;
		}
		int num3 = Shown(row);
		for (int j = 0; j < num3; j++)
		{
			int num4 = ((row.Tier == Tier.Fallen) ? (_offsets[r] + j) : j);
			float x2 = SeatX(row, j);
			float y3 = Sy(SeatY(row, j));
			if (!Visible(y3, CH))
			{
				continue;
			}
			if (num4 < row.Items.Count)
			{
				DrawCard(row.Items[num4], x2, y3, r == _row && num4 == _col, row.Tier == Tier.Fallen, 0);
				int ci = num4;
				UiMouse.Region(x2, y3, CW, CH, () => HoverCard(r, ci), delegate
				{
					UiMouse.Send(Keys.Return);
				});
			}
			else
			{
				DrawVacant(x2, y3);
			}
		}
		if (row.Tier == Tier.Fallen && Visible(Sy(row.Y), CH))
		{
			if (_offsets[r] > 0)
			{
				Chevron(SeatX(row, 0) - 0.014f, Sy(row.Y) + CH / 2f, left: true, r2, g, b);
			}
			if (_offsets[r] + PerLine < row.Items.Count)
			{
				Chevron(SeatX(row, num3 - 1) + CW + 0.006f, Sy(row.Y) + CH / 2f, left: false, r2, g, b);
			}
		}
	}

	private static void Chevron(float x, float cy, bool left, int r, int g, int b)
	{
		if (!Theme.MenuArrow((!left) ? Theme.ArrowDir.Right : Theme.ArrowDir.Left, x + 0.0048f, cy, 0.02f, (r: r, g: g, b: b), 230))
		{
			float num = 0.0016f;
			float num2 = 0.026f;
			for (int i = 0; i < 6; i++)
			{
				float num3 = num2 * (float)(6 - i) / 6f;
				UiDraw.Rect(left ? (x + (float)i * num) : (x + (float)(5 - i) * num), cy - num3 / 2f, num, num3, r, g, b, 230);
			}
		}
	}

	private void DrawConnectors(List<Row> rows)
	{
		(int, int, int) lineColor = LineColor;
		int cr = lineColor.Item1;
		int cg = lineColor.Item2;
		int cb = lineColor.Item3;
		for (int i = 0; i + 1 < rows.Count; i++)
		{
			Row row = rows[i];
			Row row2 = rows[i + 1];
			if (row2.Tier == Tier.Fallen)
			{
				break;
			}
			int num = Shown(row2);
			int num2 = Math.Min(PerLine, num);
			if (num2 != 0)
			{
				float num3 = Sy(row2.Y) - 0.034f * Math.Max(_z, 0.75f);
				V(0.5f, Sy(row.Y + RowHeight(row)), num3);
				if (num3 >= 0.27299997f && num3 <= 0.848f)
				{
					UiDraw.HLine(SeatX(row2, 0) + CW / 2f, SeatX(row2, num2 - 1) + CW / 2f, num3, cr, cg, cb, 210);
				}
				for (int j = 0; j < num2; j++)
				{
					V(SeatX(row2, j) + CW / 2f, num3, Sy(row2.Y));
				}
				for (int k = PerLine; k < num; k++)
				{
					V(SeatX(row2, k) + CW / 2f, Sy(SeatY(row2, k - PerLine)) + CH, Sy(SeatY(row2, k)));
				}
			}
		}
		void V(float x, float y1, float y2)
		{
			y1 = Math.Max(y1, 0.27299997f);
			y2 = Math.Min(y2, 0.848f);
			if (y2 > y1)
			{
				UiDraw.VLine(x, y1, y2, cr, cg, cb, 210);
			}
		}
	}

	private static string FitText(string s, float scale, float width, bool name)
	{
		return Fit(s, scale, width, name, (string x) => Theme.MixedWidth(x, scale, 0.0222f));
	}

	private static string FitTitle(string s, float scale, float width, bool name = true)
	{
		return Fit(s, scale, width, name, (string x) => Theme.TitleWidth(x, scale));
	}

	private static string Fit(string s, float scale, float width, bool name, Func<string, float> w)
	{
		s = Loc.Show(s);
		if (string.IsNullOrEmpty(s) || w(s) <= width)
		{
			return s ?? "";
		}
		int num = s.IndexOf(' ');
		if (name && num > 0)
		{
			string text = s[0] + ". " + s.Substring(num + 1);
			if (w(text) <= width)
			{
				return text;
			}
		}
		if (!name)
		{
			string text2 = Theme.Marquee(s, width, w);
			if (text2 != null)
			{
				return text2;
			}
		}
		string text3 = s;
		while (text3.Length > 4 && w(text3 + "...") > width)
		{
			int num2 = text3.LastIndexOf(' ');
			text3 = (((double)num2 > (double)text3.Length * 0.6) ? text3.Substring(0, num2) : text3.Substring(0, text3.Length - 1));
		}
		return text3.TrimEnd(' ', ',', '-', ';', ':') + "...";
	}

	private static List<string> WrapFit(string s, float scale, float width, int max)
	{
		s = Loc.Show(s);
		List<string> list = WrapBody(s, scale, width);
		if (list.Count <= max)
		{
			return list;
		}
		List<string> list2 = list.Take(max).ToList();
		list2[max - 1] = FitText(Loc.Joined(list2[max - 1] + " " + string.Join(" ", list.Skip(max))), scale, width, name: false);
		return list2;
	}

	private static string GoneNote(NemesisRecord r)
	{
		if (r == null)
		{
			return null;
		}
		bool flag = r.IsAlive && r.PresumedDead && !NemesisRecord.ShowSecrets;
		if (r.IsAlive && !r.PresumedDead)
		{
			return null;
		}
		if (r.IsAlive && NemesisRecord.ShowSecrets)
		{
			return Loc.T("menu.presumed_dead", "presumed dead");
		}
		if (r.StoryGone != null)
		{
			return r.StoryGone.ToLowerInvariant();
		}
		if (r.Fate != null)
		{
			return r.Fate.ToLowerInvariant();
		}
		HistoryEntry historyEntry = r.History?.LastOrDefault((HistoryEntry h) => h.Text != null && h.Text.StartsWith("KILLED BY "));
		if ((flag || !r.KilledByPlayer) && (historyEntry == null || !historyEntry.Text.StartsWith("KILLED BY YOU")))
		{
			return Loc.T("menu.dead_2", "dead");
		}
		return Loc.T("menu.dead_killed_by_you", "dead - killed by you");
	}

	internal static string TierWord(NemesisRecord n)
	{
		Gang gang = Gangs.Of(n);
		if (gang == null)
		{
			return null;
		}
		(string, int, int)[] tiers = gang.Tiers;
		for (int i = 0; i < tiers.Length; i++)
		{
			(string, int, int) tuple = tiers[i];
			if (n.Rank >= tuple.Item2)
			{
				return Backstory.Singular(tuple.Item1);
			}
		}
		return null;
	}

	internal static string RankText(NemesisRecord n)
	{
		string text = TierWord(n);
		if (text == null)
		{
			return Loc.T("menu.rank", "Rank {rank}", ("rank", n.Rank));
		}
		return Loc.T("menu.rank_tier", "{tier} ({rank})", ("tier", text), ("rank", n.Rank));
	}

	internal static string StatusText(NemesisRecord n)
	{
		return n.Status switch
		{
			"Dead" => Loc.T("menu.status.dead", "Dead"), 
			"Presumed dead" => Loc.T("menu.status.presumed_dead", "Presumed dead"), 
			"Paralyzed" => Loc.T("menu.status.paralyzed", "Paralyzed"), 
			"Alive" => Loc.T("menu.status.alive", "Alive"), 
			_ => n.Status, 
		};
	}

	internal static string HateText(HateTier t)
	{
		return t switch
		{
			HateTier.Vengeful => Loc.T("menu.hate.vengeful", "Vengeful"), 
			HateTier.Murderous => Loc.T("menu.hate.murderous", "Murderous"), 
			_ => Loc.T("menu.hate.resentful", "Resentful"), 
		};
	}

	private static string TraitText(string t)
	{
		return t switch
		{
			"Introvert" => Loc.T("trait.introvert", "Introvert"), 
			"Outgoing" => Loc.T("trait.outgoing", "Outgoing"), 
			"Friendly" => Loc.T("trait.friendly", "Friendly"), 
			"Neutral" => Loc.T("trait.neutral", "Neutral"), 
			"Surly" => Loc.T("trait.surly", "Surly"), 
			"Dim" => Loc.T("trait.dim", "Dim"), 
			"Average" => Loc.T("trait.average", "Average"), 
			"Sharp" => Loc.T("trait.sharp", "Sharp"), 
			"Violent" => Loc.T("trait.violent", "Violent"), 
			"Restless" => Loc.T("trait.restless", "Restless"), 
			"Calm" => Loc.T("trait.calm", "Calm"), 
			_ => t, 
		};
	}

	private static string DevotionText(Devotion d)
	{
		return d switch
		{
			Devotion.Lapsed => Loc.T("trait.lapsed", "lapsed"), 
			Devotion.Churchgoer => Loc.T("trait.churchgoer", "churchgoer"), 
			Devotion.Devout => Loc.T("trait.devout", "devout"), 
			_ => Loc.T("trait.godless", "godless"), 
		};
	}

	private static string ActionText(string a)
	{
		return a switch
		{
			"Back" => Theme.HintBack, 
			"Track Camp" => Loc.T("menu.button.track_camp", "Track Camp"), 
			"X-Rays" => Loc.T("menu.button.xrays", "X-Rays"), 
			_ => a, 
		};
	}

	private static string CardName(NemesisRecord n)
	{
		if (!(n.Id == "vdl_dutch"))
		{
			if (!(n.Id == "vdl_arthur"))
			{
				if (!(n.Id == "vdl_john"))
				{
					if (!(n.Id == "vdl_hosea"))
					{
						return n.Name;
					}
					return "Hosea";
				}
				return "John";
			}
			return "Arthur";
		}
		return "Dutch";
	}

	private void DrawCard(NemesisRecord n, float x, float y, bool selected, bool fallen, int pass)
	{
		float cW = CW;
		float cH = CH;
		float z = _z;
		float num = 0.009f * z;
		switch (pass)
		{
		case 0:
		{
			(int, int, int) card = Theme.Card;
			UiDraw.Rect(x, y, cW, cH, card.Item1, card.Item2, card.Item3, fallen ? 150 : 240);
			if (!fallen)
			{
				(int, int, int) tuple = (n.Paralyzed ? (150, 150, 175) : UiDraw.HateColor(n.HateTier));
				Theme.Hairline(x, y, cW, cH, tuple.Item1, tuple.Item2, tuple.Item3, 255, 2);
			}
			float num2 = CardIcons(n, x, y, cW, num, z, fallen, draw: false);
			(int, int, int) tuple2 = (fallen ? Theme.Dim : Theme.Title);
			UiDraw.TextFont(FitTitle(CardName(n), T(0.3f), cW - 2f * num - num2 - 0.004f), _rawNames ? null : UiDraw.TitleFont, x + num, y + 0.007f * z, T(0.3f), tuple2.Item1, tuple2.Item2, tuple2.Item3);
			return;
		}
		case 3:
			if (selected)
			{
				Theme.RedFrame(x - 0.00052083336f, y - (float)Theme.CardFrameUp * 0.0009259259f, cW + 0.0010416667f, cH, 0.95f, 5);
			}
			return;
		case 4:
			if (!fallen)
			{
				CardIcons(n, x, y, cW, num, z, fallen, draw: true);
				DrawPips(n, x, y, cW, cH, num, z);
			}
			return;
		}
		if (fallen ? (pass == 2) : (pass == 1))
		{
			if (!_leanTitle || fallen)
			{
				(int, int, int) tuple3 = (fallen ? Theme.Faint : Theme.Dim);
				UiDraw.Text(FitText(n.Title, T(0.21f), cW - 2f * num, name: false), x + num, y + 0.029f * z, T(0.21f), tuple3.Item1, tuple3.Item2, tuple3.Item3);
			}
		}
		else if (!(fallen ? (pass != 1) : (pass != 2)))
		{
			float y2 = y + cH - 0.021f * z;
			if (fallen)
			{
				bool flag = n.Status == "Presumed dead";
				UiDraw.Text(FitText(Loc.T("menu.fallen_card", "{fate} - {rank}", ("fate", flag ? Loc.T("menu.status.presumed_dead", "Presumed dead") : (n.StoryGone ?? n.Fate ?? Loc.T("menu.status.dead", "Dead"))), ("rank", RankText(n))), T(0.21f), cW - 2f * num, name: false), x + num, y2, T(0.21f), flag ? 200 : 190, flag ? 150 : 60, flag ? 60 : 50);
			}
			else if (n.Paralyzed)
			{
				int r = 150;
				int g = 150;
				int b = 175;
				UiDraw.TextFont(FitTitle(Loc.T("menu.paralyzed", "PARALYZED"), T(0.19f), cW - 2f * num - 0.05f * z), UiDraw.TitleFont, x + num, y2, T(0.19f), r, g, b);
			}
		}
	}

	private float CardIcons(NemesisRecord n, float x, float y, float w, float pad, float z, bool fallen, bool draw)
	{
		float num = 0f;
		if (fallen || !n.Personality.HasValue || (!n.TemperKnown && !_mod.DebugOn && !_mod.LifeStoriesAll))
		{
			return 0f;
		}
		float num2 = 0.016f * z;
		float num3 = num2 / UiDraw.Aspect;
		float num4 = x + w - pad - num3;
		float y2 = y + 0.008f * z;
		List<(string, (int, int, int))> list = new List<(string, (int, int, int))> { (Theme.TemperIcon(n.Personality), NemesisMod.TemperColor(n.Personality.Value)) };
		if (n.TraitsRolled)
		{
			list.Add((Theme.TraitIcon(Traits.Aggr(n.Aggression)), Theme.Dim));
			string trait = ((n.Disposition == Disposition.Friendly || n.Disposition == Disposition.Surly) ? n.Disposition.ToString() : n.Sociability.ToString());
			list.Add((Theme.TraitIcon(trait), Theme.Dim));
		}
		for (int num5 = list.Count - 1; num5 >= 0; num5--)
		{
			if (list[num5].Item1 != null)
			{
				if (draw)
				{
					Theme.Icon(list[num5].Item1, num4, y2, num2, list[num5].Item2, 235);
				}
				num4 -= num3 + 0.003f;
				num += num3 + 0.003f;
			}
		}
		return num;
	}

	private void DrawPips(NemesisRecord n, float x, float y, float w, float h, float pad, float z)
	{
		float num = y + h - 0.021f * z;
		int num2 = Math.Max(0, Math.Min(5, n.Rank));
		float num3 = Math.Max(0.0115f, 0.016f * z);
		float num4 = num3 / UiDraw.Aspect;
		float num5 = Math.Max(0.0004f, 0.0012f * z);
		if (5f * num4 + 4f * num5 > w * 0.42f)
		{
			num5 = 0.0003f;
			num4 = Math.Min(num4, (w * 0.42f - 4f * num5) / 5f);
			num3 = num4 * UiDraw.Aspect;
		}
		float num6 = num + T(0.19f) * 0.0375f - 0.004f * z;
		float num7 = x + w - pad - 5f * num4 - 4f * num5;
		bool flag = UiDraw.EnsureTextureDict("generic_textures");
		for (int i = 0; i < 5; i++)
		{
			float num8 = num7 + (float)i * (num4 + num5) + num4 / 2f;
			bool flag2 = i < num2;
			if (flag)
			{
				UiDraw.Sprite("generic_textures", "star", num8, num6, num4, num3, 0f, flag2 ? Theme.Gold.r : 78, flag2 ? Theme.Gold.g : 75, flag2 ? Theme.Gold.b : 70, flag2 ? 255 : 235);
			}
			else
			{
				UiDraw.Rect(num8 - num4 * 0.3f, num6 - num3 * 0.3f, num4 * 0.6f, num3 * 0.6f, flag2 ? Theme.Gold.r : 70, flag2 ? Theme.Gold.g : 68, flag2 ? Theme.Gold.b : 64, 230);
			}
		}
	}

	private void DrawLoreLeader(Row row, float x, float y, bool selected = false)
	{
		(int, int, int) tuple = AccentOf(Faction);
		float z = _z;
		Theme.CardRect(x, y, CW, CH, 245);
		Theme.Hairline(x, y, CW, CH, tuple.Item1, tuple.Item2, tuple.Item3, 255, 2);
		Theme.Hairline(x + 0.0020833334f, y + 0.0037037036f, CW - 0.004166667f, CH - 1f / 135f, Theme.Border.r, Theme.Border.g, Theme.Border.b, 220);
		(int, int, int) tuple2 = (row.LoreVacant ? Theme.Faint : Theme.Title);
		UiDraw.TextFont(FitTitle(row.LoreName, T(0.3f), CW - 0.016f * z), UiDraw.TitleFont, x + 0.009f * z, y + 0.008f * z, T(0.3f), tuple2.Item1, tuple2.Item2, tuple2.Item3);
		if (row.LoreVacant && !_mod.IsDestroyed(Faction))
		{
			UiDraw.TextFont(Loc.T("menu.seat_open", "SEAT OPEN"), UiDraw.TitleFont, x + 0.009f * z, y + 0.036f * z, T(0.2f), Theme.Warn.r, Theme.Warn.g, Theme.Warn.b);
		}
		if (selected)
		{
			Theme.RedFrame(x - 0.00052083336f, y - (float)Theme.CardFrameUp * 0.0009259259f, CW + 0.0010416667f, CH, 0.95f, 5);
		}
		float num = x + CW + 0.014f;
		UiDraw.Text(FitText(row.LoreBlurb ?? "", 0.22f, 0.908f - num, name: false), num, y + CH / 2f - 0.01f, 0.22f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
	}

	private void DrawVacant(float x, float y)
	{
		Theme.Hairline(x, y, CW, CH, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b, 200);
		UiDraw.Text(Loc.T("menu.vacant", "Vacant"), x + CW / 2f - Theme.MixedWidth(Loc.T("menu.vacant", "Vacant"), T(0.24f), 0.0222f) / 2f, y + CH / 2f - 0.011f * _z, T(0.24f), Theme.Faint.r, Theme.Faint.g, Theme.Faint.b);
	}

	private void DrawDetail()
	{
		NemesisRecord i = _detail;
		Gang gang = Gangs.ById(i.Gang);
		DrawHeader(i.Name.ToUpperInvariant(), string.IsNullOrEmpty(i.Title) ? StandingOf(i) : i.Title, AccentOf(gang));
		Theme.PanelRect(0.07f, 0.13499999f, 0.86f, 0.733f);
		bool num = !_mindView && !_crimeView && !_storyView;
		UiMouse.WheelHandler = delegate(int d)
		{
			UiMouse.Send((d > 0) ? Keys.Prior : Keys.Next);
		};
		string text2 = (num ? Loc.T("menu.history", "History") : ((_crimeView || _storyView) ? Loc.T("menu.scroll", "Scroll") : null));
		DrawFooter(0.868f, UsingPad ? Theme.Hints(("D-pad", Theme.HintNavigate), ("A", Theme.HintSelect), ("LB/RB", Theme.HintPrevNext), ("Y", NextViewName), ("LT/RT", text2), ("LS", (text2 != null) ? Theme.HintTop : null), ("B", Theme.HintBack)) : Theme.Hints(("Arrows", Theme.HintNavigate), ("Enter", Theme.HintSelect), ("Q/E", Theme.HintPrevNext), ("R", NextViewName), ("PgUp/PgDn", text2), ("Ctrl+Up", (text2 != null) ? Theme.HintTop : null), ("Backspace", Theme.HintBack)));
		List<string> list = DetailActions();
		_action = Math.Min(_action, list.Count - 1);
		float num2 = 0.09f;
		float num3 = 0.81299996f;
		for (int j = 0; j < list.Count; j++)
		{
			string text3 = ((list[j].StartsWith("Forget ") && _confirmForget) ? Loc.T("menu.confirm_forget", "Confirm Forget") : ActionText(list[j]));
			bool num4 = j == _action;
			int ai = j;
			UiMouse.Region(num2, num3, 0.115f, 0.036f, delegate
			{
				if (_action == ai)
				{
					return false;
				}
				_action = ai;
				_confirmForget = false;
				return true;
			}, delegate
			{
				UiMouse.Send(Keys.Return);
			});
			if (num4)
			{
				Theme.SelectBox(num2, num3, 0.115f, 0.036f);
			}
			else
			{
				UiDraw.Rect(num2, num3, 0.115f, 0.036f, Theme.Card.r, Theme.Card.g, Theme.Card.b, 230);
				Theme.Hairline(num2, num3, 0.115f, 0.036f, Theme.Border.r, Theme.Border.g, Theme.Border.b, 230);
			}
			int num5 = (num4 ? 245 : 200);
			UiDraw.TextFont(text3, UiDraw.TitleFont, num2 + 0.01f, num3 + 0.008f, 0.26f, num5, num5, num5);
			num2 += 0.127f;
		}
		(int r, int g, int b) acc = AccentOf(gang);
		float lx = 0.09f;
		float num6 = 0.52f;
		float y = 0.15499999f;
		var (lr, lg, lb) = LabelColor;
		if (_gapFor != i.Id)
		{
			_gapFor = i.Id;
			_rowGap = 0f;
			_secGap = 0f;
		}
		int lRows = 0;
		int lSecs = 0;
		float lExtra = 0f;
		float leftLimit = 0.801f;
		_histHold = ((!_mindView && !_crimeView && !_storyView) ? 44 : 0);
		UiDraw.FrameReserve += _histHold;
		int num7 = _mod.FollowerCount(i.Rank);
		Theme.Chip((gang != null) ? gang.Name.ToUpperInvariant() : Loc.T("menu.unaffiliated_2", "UNAFFILIATED"), lx, y, acc, gang != null);
		y += 0.034f;
		long nowM;
		if (i.Story)
		{
			Sec(lx, Loc.T("menu.with_the_gang", "WITH THE GANG"));
			Row(lx, Loc.T("menu.role", "ROLE"), string.IsNullOrEmpty(i.Title) ? StandingOf(i) : i.Title);
			PastEntry pastEntry = i.Past?.FirstOrDefault((PastEntry e) => e.Kind == "gang");
			if (pastEntry != null)
			{
				Row(lx, Loc.T("menu.since", "SINCE"), $"{pastEntry.Year}  -  {pastEntry.Text}", null, 0.21f);
			}
			if (i.BornYear > 0)
			{
				Row(lx, Loc.T("menu.age", "AGE"), Loc.T("menu.born", "{age} (born {year})", ("age", NemesisMod.GameYear() - i.BornYear), ("year", i.BornYear)), null, 0.22f);
			}
			if (i.IsAlive && i.Id != NemesisMod.YouId)
			{
				int num8 = _mod.RegardOfRecord(i);
				(int, int, int) value2 = ((num8 >= 10) ? (110, 200, 120) : ((num8 <= -10) ? (215, 90, 70) : Theme.Dim));
				Row(lx, Loc.T("menu.toward_you", "TOWARD YOU"), string.Format("{0}  ({1}{2})", NemesisMod.RegardWord(num8), (num8 > 0) ? "+" : "", num8), value2, 0.23f);
				float num9 = lx + 0.095f;
				float num10 = 0.275f;
				float num11 = num9 + num10 / 2f;
				float num12 = 0.0046296297f;
				UiDraw.Rect(num9, y - 0.004f, num10, num12, 52, 50, 46, 235);
				float num13 = num10 / 2f * (float)Math.Abs(num8) / 100f;
				UiDraw.Rect((num8 >= 0) ? num11 : (num11 - num13), y - 0.004f, num13, num12, value2.Item1, value2.Item2, value2.Item3, 255);
				UiDraw.Rect(num11 - 0.00052083336f, y - 0.004f - 0.0018518518f, 0.0010416667f, num12 + 0.0037037036f, 235, 230, 220, 230);
				y += 0.01f;
				string key = i.Id.Substring(4);
				int num14 = _mod.RegardBase(key);
				int num15 = _mod.RegardEarned(key);
				UiDraw.Text(Loc.T("menu.regard_split", "chapter {chapter}: the story has him at {base},  your doing {earned}", ("chapter", _mod.RegardChapter), ("base", num14.ToString("+0;-0;0")), ("earned", num15.ToString("+0;-0;0"))), num9, y - 0.002f, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				y += 0.018f;
			}
			y += 0.01f;
			Sec(lx, Loc.T("menu.ties", "TIES"));
			foreach (Tie item3 in (i.Ties ?? new List<Tie>()).OrderByDescending((Tie t) => Math.Abs(t.Strength)).Take(6))
			{
				NemesisRecord nemesisRecord = _mod.FindRecord(item3.Id);
				if (nemesisRecord != null)
				{
					BadgeRow(Loc.Upper(item3.Type), nemesisRecord.Name + "  -  " + item3.Note, (item3.Strength < 0) ? Theme.Warn : Theme.Dim, (item3.Strength < 0) ? Theme.Warn : Theme.Text);
				}
			}
		}
		else if (i.LeaderPage)
		{
			Sec(lx, Loc.T("menu.leads_the", "LEADS THE {gang}", ("gang", (gang?.Name ?? "").ToUpperInvariant().Replace("THE ", ""))));
			Row(lx, Loc.T("menu.role", "ROLE"), i.Title);
			foreach (var (label2, value3) in _mod.LeaderFacts(i))
			{
				Row(lx, label2, value3, null, 0.21f);
			}
			y += 0.01f;
			if (gang != null && !string.IsNullOrEmpty(gang.LoreBlurb ?? gang.LeaderBlurb))
			{
				Sec(lx, Loc.T("menu.whats_said_of_him", "WHAT'S SAID OF HIM"));
				Row(lx, "", gang.LoreBlurb ?? gang.LeaderBlurb, Theme.Dim, 0.21f);
			}
		}
		else if (i.Person && i.PersonAcq != null)
		{
			Acquaintance personAcq = i.PersonAcq;
			bool female = Models.Female(personAcq.Model);
			Sec(lx, Loc.G("menu.who_he_is_to_you", female, "WHO HE IS TO YOU", "WHO SHE IS TO YOU"));
			Row(lx, Loc.T("menu.status", "STATUS"), personAcq.Dead ? Loc.T("menu.dead", "Dead") : (personAcq.Met ? Loc.T("menu.youve_met", "You've met") : Loc.G("menu.you_know_him_by_sight", female, "You know him by sight", "You know her by sight")), personAcq.Dead ? new(int, int, int)?(Theme.Dim) : null);
			Row(lx, Loc.T("menu.town", "TOWN"), string.IsNullOrEmpty(personAcq.Town) ? Loc.T("menu.unknown_2", "unknown") : personAcq.Town);
			Gang gang2 = Gangs.ShownFor(personAcq.Model);
			if (gang2 != null && !gang2.StoryOnly)
			{
				Row(lx, Loc.T("menu.outfit", "OUTFIT"), gang2.Name);
			}
			DateTime dateTime = GameDate.FromMinutes(personAcq.LastGameMin);
			string text4 = Loc.N("menu.seen_times", Math.Max(1, personAcq.TimesSeen), "seen {n} time", "seen {n} times");
			Row(lx, Loc.T("menu.known", "KNOWN"), (personAcq.LastGameMin > 0) ? Loc.T("menu.seen_last_seen", "{seen}  -  last seen {date}", ("seen", text4), ("date", Loc.DayMonth(dateTime.Month, dateTime.Day))) : text4, null, 0.21f);
			if (!string.IsNullOrEmpty(personAcq.Note))
			{
				Row(lx, Loc.T("menu.note", "NOTE"), personAcq.Note, null, 0.21f);
			}
			if (!string.IsNullOrEmpty(personAcq.Affil) && Gangs.ShownFor(personAcq.Model) == null && (personAcq.Met || _mod.DebugOn || _mod.LifeStoriesAll))
			{
				Row(lx, Loc.T("menu.runs_with", "RUNS WITH"), Loc.T("menu.friendly_with", "friendly with the {gang}", ("gang", Gangs.ById(personAcq.Affil)?.Name ?? personAcq.Affil)) + ((personAcq.Met || !_mod.DebugOn) ? "" : " (debug)"), Theme.Warn, 0.21f);
			}
			y += 0.01f;
			Sec(lx, Loc.T("menu.feelings", "FEELINGS"));
			Gauge(Loc.T("menu.grudge", "GRUDGE"), (personAcq.Grudge >= 60) ? Loc.T("menu.bitter", "BITTER") : ((personAcq.Grudge >= 30) ? Loc.T("menu.sore", "SORE") : ((personAcq.Grudge > 0) ? Loc.T("menu.mild", "MILD") : Loc.T("menu.none", "NONE"))), personAcq.Grudge, (personAcq.Grudge > 0) ? (r: 215, g: 120, b: 70) : Theme.Dim, (personAcq.Grudge > 0 && personAcq.GrudgeSettled) ? Loc.T("menu.let_it_go", "let it go") : null, null);
			Gauge(Loc.T("menu.fear", "FEAR"), (personAcq.Fear >= 60) ? Loc.T("menu.terrified", "TERRIFIED") : ((personAcq.Fear >= 30) ? Loc.T("menu.afraid", "AFRAID") : ((personAcq.Fear > 0) ? Loc.T("menu.wary", "WARY") : Loc.T("menu.none", "NONE"))), personAcq.Fear, (r: 120, g: 150, b: 210), null, null);
			Gauge(Loc.T("menu.likes_you_2", "LIKES YOU"), (personAcq.Like >= 60) ? Loc.T("menu.friendly", "FRIENDLY") : ((personAcq.Like >= 25) ? Loc.T("menu.warm", "WARM") : ((personAcq.Like > 0) ? Loc.T("menu.a_little", "A LITTLE") : Loc.T("menu.no", "NO"))), personAcq.Like, (r: 110, g: 200, b: 120), null, null);
			if (personAcq.Favours > 0)
			{
				Row(lx, Loc.T("menu.favours", "FAVOURS"), (personAcq.FavourNotes != null && personAcq.FavourNotes.Count > 0) ? string.Join(",  ", personAcq.FavourNotes.Take(3)) : $"{personAcq.Favours}", null, 0.21f);
			}
			if (personAcq.Witnessed != null && personAcq.Witnessed.Count > 0)
			{
				for (int k = 0; k < personAcq.Witnessed.Count && k < 3; k++)
				{
					BadgeRow((k == 0) ? (personAcq.Witnessed[k].StartsWith("saw") ? Loc.T("menu.saw_you", "SAW YOU") : Loc.T("menu.heard", "HEARD")) : "", personAcq.Witnessed[k], Theme.Warn);
				}
			}
			if (personAcq.Reported)
			{
				Row(lx, "", Loc.G("menu.he_told_the_law_about", female, "He told the law about you.", "She told the law about you."), Theme.Warn, 0.21f);
			}
			if (personAcq.KeptQuiet)
			{
				Row(lx, "", Loc.G("menu.hes_keeping_quiet_you_saw", female, "He's keeping quiet - you saw to that.", "She's keeping quiet - you saw to that."), Theme.Dim, 0.21f);
			}
		}
		else
		{
			Sec(lx, Loc.T("menu.standing", "STANDING"));
			string word2 = Loc.Upper(TierWord(i) ?? Loc.T("menu.rank", "Rank {rank}", ("rank", i.Rank)));
			float num16 = WordRow(Loc.T("menu.rank_2", "RANK"), word2, Theme.Title);
			if (num16 > 0f)
			{
				Stars(num16, y + 0.012f, i.Rank);
				if (i.Rank < 5)
				{
					string text5 = Loc.T("menu.next_rank", "next rank {xp}/{need}", ("xp", i.RankXp), ("need", NemesisMod.XpNeed(i.Rank)));
					UiDraw.Text(text5, lx + 0.4f - 0.01f - Theme.MixedWidth(text5, 0.2f, 0.0222f), y + 0.004f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				}
				y += 0.03f;
			}
			if (i.Gang != null)
			{
				Row(lx, _mod.ShowsLaidUp(i) ? Loc.T("menu.laid_up", "LAID UP") : (NemesisMod.IsOfficer(i) ? Loc.T("menu.camp", "CAMP") : Loc.T("menu.rides_with", "RIDES WITH")), _mod.CampLine(i));
			}
			(int, int, int) c2 = ((!i.IsAlive) ? Theme.Dim : (i.PresumedDead ? Theme.Dim : (i.Paralyzed ? (130, 150, 175) : Theme.Good)));
			float num17 = WordRow(Loc.T("menu.status", "STATUS"), Loc.Upper(StatusText(i)), c2);
			if (num17 > 0f)
			{
				if (i.IsAlive && _mod.Resting(i))
				{
					num17 += Theme.Chip(Loc.T("menu.chip_lying_low", "LYING LOW {hours}H", ("hours", Math.Max(1L, (i.RestUntil - _mod.GameMinutesNow() + 59) / 60))), num17, y + 0.002f, (r: 120, g: 150, b: 210)) + 0.006f;
				}
				if (i.Recovering)
				{
					num17 += Theme.Chip(Loc.T("menu.chip_recovering", "RECOVERING {hours}H", ("hours", Math.Max(1L, (i.RecoverMinutesLeft + 59) / 60))), num17, y + 0.002f, Theme.Warn) + 0.006f;
				}
				if (i.Limp)
				{
					num17 += Theme.Chip(Loc.T("menu.limp", "LIMP"), num17, y + 0.002f, Theme.Warn) + 0.006f;
				}
				y += 0.03f;
			}
			if (num7 > 0)
			{
				Row(lx, Loc.T("menu.crew", "CREW"), Loc.N("menu.rides_with_men", num7, "rides with {n} man", "rides with {n} men"));
			}
			y += 0.01f;
			Sec(lx, Loc.T("menu.feelings", "FEELINGS"));
			if (i.IsAlive)
			{
				List<Thought> item = _mod.MoodOf(i).thoughts;
				nowM = _mod.GameMinutesNow();
				if (item.Count == 0)
				{
					MoodRow(Loc.T("menu.mood", "MOOD"), Loc.T("menu.steady", "STEADY"), Loc.G("menu.nothing_on_his_mind", Models.Female(i.ModelHash), "nothing much on his mind", "nothing much on her mind"), null, Theme.Dim);
				}
				for (int l = 0; l < item.Count && l < 3; l++)
				{
					Thought thought = item[l];
					MoodRow((l == 0) ? Loc.T("menu.mood", "MOOD") : "", Loc.Upper(NemesisMod.MoodText(thought.Mood)), thought.Text, Left(thought) + ((l == 2 && item.Count > 3) ? $"  +{item.Count - 3}" : ""), NemesisMod.MoodColor(thought.Mood));
				}
				y += 0.006f;
			}
			(int, int, int) c3 = _mod.HateColorOf(i);
			Intent intent = _mod.IntentOf(i);
			bool flag = Gangs.Orders(i);
			if (flag)
			{
				Gauge(Loc.T("menu.orders", "ORDERS"), Loc.Upper(_mod.HateWordOf(i)), _mod.NotorietyOf(Gangs.Army), c3, Loadout.DescribeText(i), null);
				if (i.Origin != GrudgeOrigin.GangMember || i.ScarredByYou)
				{
					Row(lx, "", Loc.T("menu.holds_it_against_you", "Holds it against you"), Theme.Warn, 0.22f);
				}
			}
			else
			{
				Gauge(Loc.T("menu.hate", "HATE"), Loc.Upper(HateText(i.HateTier)), i.Hate, c3, Loadout.DescribeText(i), new int[2]
				{
					Loadout.BladeAt(i),
					Loadout.GunAt(i)
				});
			}
			if (!flag && _mod.DebugOn)
			{
				Row(lx, "", $"blade at {Loadout.BladeAt(i)}, gun at {Loadout.GunAt(i)}  ({Loadout.ShiftWhy(i)})  -  hate gains x{_mod.HateGainOf(i):0.00}", Theme.Dim, 0.2f);
			}
			int num18 = _mod.EffectiveFear(i);
			Gauge(Loc.T("menu.fear", "FEAR"), (num18 >= 60) ? Loc.T("menu.terrified", "TERRIFIED") : ((num18 >= 30) ? Loc.T("menu.afraid", "AFRAID") : ((num18 > 0) ? Loc.T("menu.wary", "WARY") : Loc.T("menu.none", "NONE"))), num18, (r: 150, g: 170, b: 210), null, null);
			y += 0.004f;
			Gang gang3 = Gangs.Of(i);
			bool flag2 = intent == Intent.Hunts && gang3 != null && gang3.NeedsReason && !_mod.ReasonMet(gang3);
			string word3 = (flag2 ? Loc.T("menu.on_duty", "ON DUTY") : (intent switch
			{
				Intent.ProvokedOnly => Loc.T("menu.only_if_provoked", "ONLY IF PROVOKED"), 
				Intent.WontHunt => Loc.T("menu.waits_for_you", "WAITS FOR YOU"), 
				Intent.Hunts => Loc.T("menu.hunts_you", "HUNTS YOU"), 
				_ => Loc.T("menu.none", "NONE"), 
			}));
			(int, int, int) c4 = (flag2 ? Theme.Dim : (intent switch
			{
				Intent.WontHunt => Theme.Warn, 
				Intent.Hunts => Theme.Blood, 
				_ => Theme.Dim, 
			}));
			if (WordRow(Loc.T("menu.intent", "INTENT"), word3, c4) > 0f)
			{
				y += 0.03f;
				if (flag2 || intent == Intent.WontHunt || intent == Intent.ProvokedOnly)
				{
					string text6 = ((!flag2) ? Traits.Describe(intent, Models.Female(i.ModelHash)) : (gang3.ReasonFromBounty ? Loc.T("menu.on_duty_why_bounty", "sent after you only at notoriety {gate} with them or a ${bounty} bounty", ("gate", Balance.ArmyNotorietyGate), ("bounty", Balance.ArmyBountyGate)) : Loc.T("menu.on_duty_why", "sent after you only at notoriety {gate} with them", ("gate", Balance.ArmyNotorietyGate))));
					text6 = char.ToUpperInvariant(text6[0]) + text6.Substring(1);
					if (y + 0.022f <= leftLimit)
					{
						UiDraw.Text(FitText(text6, 0.21f, 0.29500002f, name: false), lx + 0.095f, y - 0.004f, 0.21f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
						y += 0.022f;
					}
				}
			}
			Row(lx, Loc.T("menu.reach", "REACH"), _mod.RoamText(i), Theme.Dim);
			y += 0.01f;
			if (y + 0.03f + 0.056f <= leftLimit)
			{
				Sec(lx, Loc.T("menu.record", "RECORD"));
			}
			List<(string, string, (int, int, int))> tiles = new List<(string, string, (int, int, int))>
			{
				T(i.TimesKilledPlayer, Loc.T("menu.killed_you", "KILLED YOU"), Theme.Blood),
				T(i.TimesAmbushed, Loc.T("menu.came_for_you", "CAME FOR YOU"), Theme.Text),
				T((!i.PresumedDead) ? i.TimesCheatedDeath : 0, Loc.T("menu.cheated_death", "CHEATED DEATH"), Theme.Warn)
			};
			List<(string, string, (int, int, int))> tiles2 = new List<(string, string, (int, int, int))>
			{
				T(i.TimesKnockedOutByPlayer, Loc.T("menu.kod", "KO'D"), Theme.Text),
				T(i.TimesHogtied, Loc.T("menu.tied_up", "TIED UP"), Theme.Text),
				T(i.TimesRobbed, Loc.T("menu.robbed", "ROBBED"), Theme.Text),
				T(i.TimesInterrogated, Loc.T("menu.questioned", "QUESTIONED"), Theme.Text)
			};
			if (y + 0.056f <= leftLimit)
			{
				y = StatTiles(lx, 0.4f, y, tiles, 3);
			}
			if (y + 0.056f <= leftLimit)
			{
				y = StatTiles(lx, 0.4f, y, tiles2, 4);
			}
			if (y + 0.03f <= leftLimit)
			{
				Row(lx, Loc.T("menu.words", "WORDS"), Loc.T("menu.words_counts", "antagonized {antagonized}   greeted {greeted}", ("antagonized", i.TimesAntagonized), ("greeted", i.TimesGreeted)) + (_mod.DebugOn ? $"   fury {i.Fury}/{3}" : ""));
			}
			_leftEnd = y;
		}
		float num19 = y - lExtra;
		float num20 = leftLimit - 0.006f - num19;
		float num21 = ((num20 > 0f) ? Math.Min(0.006f, num20 * 0.35f / (float)Math.Max(1, lRows)) : 0f);
		float val = ((num20 > 0f) ? Math.Min(0.045f, (num20 - num21 * (float)lRows) / (float)Math.Max(1, lSecs - 1)) : 0f);
		_rowGap = Math.Max(0f, num21);
		_secGap = ((lSecs > 1) ? Math.Max(0f, val) : 0f);
		y = 0.15499999f;
		bool flag3 = i.TemperKnown || _mod.DebugOn || _mod.LifeStoriesAll;
		if (_mindView)
		{
			DrawMind(i, num6, 0.4f, 0.095f, 0.026f, ref y, 0.803f, acc, flag3);
			return;
		}
		if (_crimeView)
		{
			y = DrawCrimeSheet(i, num6, 0.4f, y, 0.798f, acc);
			return;
		}
		if (_storyView)
		{
			y = DrawStory(i, num6, 0.4f, y, 0.798f, acc);
			return;
		}
		if (_histView)
		{
			_leftEnd = 0f;
		}
		else
		{
			Sec(num6, Loc.T("menu.nature", "NATURE"));
			if (flag3 && i.Personality.HasValue)
			{
				UiDraw.TextFont(Loc.T("menu.temper", "TEMPER"), UiDraw.TitleFont, num6 + 0.006f, y + 0.002f, 0.2f, lr, lg, lb);
				float num22 = num6 + 0.095f;
				num22 += Theme.Icon(Theme.TemperIcon(i.Personality), num22, y - 0.003f, 0.026f, NemesisMod.TemperColor(i.Personality.Value)) + 0.006f;
				UiDraw.Text(FitText(Personalities.Describe(i.Personality.Value, Models.Female(i.ModelHash)), 0.23f, 0.26500002f, name: false), num22, y, 0.23f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
				y += 0.030000001f;
			}
			else
			{
				Row(num6, Loc.T("menu.temper", "TEMPER"), Loc.T("menu.unknown", "Unknown"), null, 0.23f);
			}
			if (flag3 && i.TraitsRolled)
			{
				UiDraw.TextFont(Loc.T("menu.traits", "TRAITS"), UiDraw.TitleFont, num6 + 0.006f, y + 0.002f, 0.2f, lr, lg, lb);
				float num23 = num6 + 0.095f;
				string[] array = new string[4]
				{
					i.Sociability.ToString(),
					i.Disposition.ToString(),
					Traits.Aggr(i.Aggression),
					i.Smarts.ToString()
				};
				foreach (string text7 in array)
				{
					num23 += Theme.IconChip(TraitText(text7), Theme.TraitIcon(text7), num23, y - 0.003f, Theme.Dim) + 0.006f;
				}
				y += 0.030000001f;
			}
			else
			{
				Row(num6, Loc.T("menu.traits", "TRAITS"), Loc.G("menu.unknown_face_him_or_make", Models.Female(i.ModelHash), "Unknown - face him, or make him talk", "Unknown - face her, or make her talk"), Theme.Dim, 0.22f);
			}
			if (flag3)
			{
				List<string> quirks = i.Quirks;
				if (quirks != null && quirks.Count > 0)
				{
					UiDraw.TextFont(Loc.T("menu.quirks", "QUIRKS"), UiDraw.TitleFont, num6 + 0.006f, y + 0.002f, 0.2f, lr, lg, lb);
					float num24 = num6 + 0.095f;
					foreach (string quirk in i.Quirks)
					{
						num24 += Theme.IconChip(Quirks.LabelText(quirk), Theme.QuirkIcon(quirk), num24, y - 0.003f, (r: 170, g: 150, b: 220)) + 0.006f;
					}
					y += 0.030000001f;
				}
			}
			List<string> skills = i.Skills;
			if (skills != null && skills.Count > 0)
			{
				Row(num6, Loc.T("menu.skills", "SKILLS"), string.Join(",  ", i.Skills.Select(Quirks.SkillTextShown)), Theme.Gold, 0.21f);
			}
			if (i.LiedToYou > 0 || i.Informant || i.OwesYou)
			{
				Row(num6, Loc.T("menu.with_you", "WITH YOU"), string.Join(",  ", new string[3]
				{
					(i.LiedToYou > 0) ? Loc.T("menu.lied_to_you", "lied to you {n}x", ("n", i.LiedToYou)) : null,
					i.Informant ? Loc.T("menu.your_informer", "your informer") : null,
					i.OwesYou ? Loc.G("menu.owes_you_his_life", Models.Female(i.ModelHash), "owes you his life", "owes you her life") : null
				}.Where((string x) => x != null)), Theme.Warn, 0.21f);
			}
			if (!i.Story && !i.Person)
			{
				string text8 = _mod.KnownHabitText(i);
				if (text8 != null)
				{
					string[] array2 = text8.Split(new string[1] { ";  " }, StringSplitOptions.RemoveEmptyEntries);
					for (int n = 0; n < array2.Length; n++)
					{
						Row(num6, (n == 0) ? Loc.T("menu.habits", "HABITS") : "", char.ToUpperInvariant(array2[n][0]) + array2[n].Substring(1), Theme.Gold, 0.21f);
					}
				}
			}
			y += 0.01f;
			Sec(num6, Loc.T("menu.background", "BACKGROUND"));
			if (flag3 && i.TraitsRolled)
			{
				if (i.BornYear > 0)
				{
					Row(num6, Loc.T("menu.born_label", "BORN"), Loc.T("menu.born_where_age", "{year}, {place}  -  age {age}", ("year", i.BornYear), ("place", i.Birthplace ?? Loc.T("menu.who_knows_where", "who knows where")), ("age", NemesisMod.GameYear() - i.BornYear)), null, 0.22f);
				}
				string item2 = ((i.Wealth == Wealth.Rich) ? Loc.T("menu.rich", "Rich") : ((i.Wealth == Wealth.Comfortable) ? Loc.T("menu.comfortable", "Comfortable") : ((i.Wealth == Wealth.Working) ? Loc.T("menu.working_man", "Working man") : Loc.T("menu.poor", "Poor"))));
				Row(num6, Loc.T("menu.living", "LIVING"), Loc.T("menu.trade_wealth", "{trade}  -  {wealth}", ("trade", _mod.TradeName(i) ?? Loc.T("menu.drifter", "Drifter")), ("wealth", item2)));
				Row(num6, Loc.T("menu.faith", "FAITH"), (i.Faith == "none") ? Loc.T("menu.none_godless", "None - godless") : Loc.T("menu.faith_devotion", "{faith}, {devotion}", ("faith", i.Faith), ("devotion", DevotionText(i.Devotion))));
				bool female2 = Models.Female(i.ModelHash);
				Row(num6, Loc.T("menu.family", "FAMILY"), (i.Family == "single") ? Loc.G("menu.single", female2, "Single", "Single") : Loc.T("menu.family_children", "{status}, {children}", ("status", (i.Family == "married") ? Loc.G("menu.married", female2, "Married", "Married") : Loc.G("menu.widower", female2, "Widower", "Widow")), ("children", (i.Children > 0) ? Loc.N("menu.n_children", i.Children, "{n} child", "{n} children") : Loc.T("menu.no_children", "no children"))));
				List<(NemesisRecord, string)> list2 = new List<(NemesisRecord, string)>();
				NemesisRecord nemesisRecord2 = ((i.KinId != null) ? _mod.FindRecord(i.KinId) : null);
				if (nemesisRecord2 != null)
				{
					list2.Add((nemesisRecord2, Traits.WordText(i.KinRelation, female2)));
				}
				foreach (NemesisRecord item4 in (i.Story ? _mod.StoryRoster : _mod.Roster).Where((NemesisRecord r) => r.KinId == i.Id))
				{
					list2.Add((item4, Traits.WordText(Traits.Inverse(item4.KinRelation), female2)));
				}
				for (int num25 = 0; num25 < list2.Count && num25 < 3; num25++)
				{
					string text9 = GoneNote(list2[num25].Item1);
					Row(num6, (num25 == 0) ? Loc.T("menu.kin", "KIN") : "", Loc.T("menu.kin_row", "{relation} of {name}", ("relation", list2[num25].Item2), ("name", list2[num25].Item1.Name)) + ((text9 == null) ? "" : (" (" + text9 + ")")), (text9 == null) ? Theme.Text : Theme.Blood, 0.23f);
				}
				if (i.Person && i.PersonAcq != null)
				{
					List<(string, string, string, bool)> list3 = _mod.KnownFamily(i.PersonAcq);
					for (int num26 = 0; num26 < list3.Count && num26 < 4; num26++)
					{
						Row(num6, (num26 == 0 && list2.Count == 0) ? Loc.T("menu.kin", "KIN") : "", Loc.T("menu.family_row", "{relation} {name}", ("relation", list3[num26].Item1), ("name", list3[num26].Item2)) + (list3[num26].Item4 ? Loc.T("menu.dead_paren", " (dead)") : ((list3[num26].Item3 != null) ? ("  -  " + list3[num26].Item3) : "")), list3[num26].Item4 ? Theme.Blood : Theme.Text, 0.23f);
					}
				}
				List<NemesisRecord> list4 = _mod.FriendsOf(i);
				if (list4.Count > 0)
				{
					Row(num6, Loc.T("menu.friends", "FRIENDS"), string.Join(",  ", list4.Take(3).Select(delegate(NemesisRecord f)
					{
						string name = f.Name;
						string text12 = GoneNote(f);
						return name + ((text12 != null) ? (" (" + text12 + ")") : "") + ((f.Gang != i.Gang) ? (" [" + (Gangs.ById(f.Gang)?.Name ?? Loc.T("menu.loner", "loner")) + "]") : "");
					})), null, 0.22f);
				}
				if (i.Pet != null)
				{
					Row(num6, Loc.T("menu.pet", "PET"), i.Pet);
				}
			}
			else
			{
				Row(num6, "", Loc.G("menu.unknown_learn_more", Models.Female(i.ModelHash), "Unknown - learn more by facing him or making him talk", "Unknown - learn more by facing her or making her talk"), Theme.Dim, 0.22f);
			}
			y += 0.01f;
			if (!i.Story && !i.Person)
			{
				Sec(num6, Loc.T("menu.grudge", "GRUDGE"));
				Row(num6, Loc.T("menu.why", "WHY"), Pron.Her(i.GrudgeSummary, Models.Female(i.ModelHash)), null, 0.22f);
				List<Scar> list5 = (i.PresumedDead ? i.Scars.Take(i.Scars.Count - 1).ToList() : i.Scars);
				if (list5.Count == 0)
				{
					Row(num6, Loc.T("menu.scars", "SCARS"), Loc.T("menu.none_2", "None"), Theme.Dim);
				}
				for (int num27 = 0; num27 < list5.Count && num27 < 3; num27++)
				{
					if (!(y < 0.783f))
					{
						break;
					}
					Row(num6, (num27 == 0) ? Loc.T("menu.scars", "SCARS") : "", list5[num27].Description + "  (" + list5[num27].Location + ")" + ((num27 == 2 && list5.Count > 3) ? Loc.T("menu.plus_more", "  +{n} more", ("n", list5.Count - 3)) : ""), null, 0.22f);
				}
				y += 0.01f;
			}
		}
		UiDraw.FrameReserve = Math.Max(0, UiDraw.FrameReserve - _histHold);
		_histHold = 0;
		int pastCount;
		int hidden;
		List<HistoryEntry> list6 = DetailLines(i, out pastCount, out hidden);
		float val2 = ((i.Story || _leftEnd <= 0f) ? 0.803f : Math.Min(0.838f, Math.Max(_leftEnd, y + 0.15f)));
		val2 = Math.Max(val2, Math.Min(0.838f, y + 0.12f));
		_leftEnd = 0f;
		int num28 = 0;
		if (y >= val2 - 0.05f)
		{
			PageNote(i, $"history not drawn - no room (y {y:0.000}, bottom {val2:0.000})");
		}
		if (!(y < val2 - 0.05f))
		{
			return;
		}
		Theme.Section(Loc.T("menu.history_2", "HISTORY"), num6, y, num6 + 0.4f, acc);
		y += 0.03f;
		int num29 = Math.Max(1, Math.Min((int)((val2 - y) / 0.0275f), (UiDraw.TextSlotsLeft - 30) / 4));
		int num30 = Math.Max(1, Math.Min(num29, list6.Count));
		float num31 = Math.Max(0.0275f, Math.Min(0.04f, (val2 - y) / (float)num30));
		float num32 = (num31 - 0.0275f) / 0.012499999f;
		float num33 = 0.205f + 0.03f * num32;
		float num34 = 0.235f + 0.04f * num32;
		_historyScroll = Math.Max(0, Math.Min(_historyScroll, Math.Max(0, list6.Count - 1)));
		float num35 = y;
		if (list6.Count == 0)
		{
			UiDraw.Text((hidden > 0) ? Loc.G("menu.nothing_yet_past", Models.Female(i.ModelHash), "Nothing yet - he has a past, but you don't know it. Face him, or make him talk.", "Nothing yet - she has a past, but you don't know it. Face her, or make her talk.") : Loc.G("menu.nothing_yet_written", Models.Female(i.ModelHash), "Nothing yet - what you do to him is written here.", "Nothing yet - what you do to her is written here."), num6 + 0.006f, y, 0.21f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		float num36 = num34 * 0.075f;
		float width = 0.312f;
		for (int num37 = _historyScroll; num37 < list6.Count && num37 < _historyScroll + num29; num37++)
		{
			HistoryEntry historyEntry = list6[num37];
			(int, int, int) color = historyEntry.Color;
			List<string> list7 = ((UiDraw.TextSlotsLeft > 80) ? WrapFit(historyEntry.Text ?? "", num34, width, 2) : new List<string> { FitText(historyEntry.Text ?? "", num34, width, name: false) });
			float num38 = ((list7.Count > 1) ? (num31 + num36) : num31);
			if (y + num38 > val2 + 0.002f || UiDraw.TextSlotsLeft < 24)
			{
				if (num28 == 0)
				{
					PageNote(i, "history rows not drawn - " + ((UiDraw.TextSlotsLeft < 24) ? $"text budget ({UiDraw.TextSlotsLeft} slots left)" : "no room"));
				}
				break;
			}
			num28++;
			float num39 = y + (num38 - 0.004f) / 2f;
			UiDraw.Rect(num6, y + 0.003f, 0.0015625001f, num38 - 0.008f, color.Item1, color.Item2, color.Item3, 255);
			string text10 = historyEntry.When ?? "";
			int num40 = text10.IndexOf("  ", StringComparison.Ordinal);
			UiDraw.Text((num40 > 0) ? (text10.Substring(0, num40) + " " + text10.Substring(num40 + 2)) : text10, num6 + 0.007f, num39 - num33 * 0.0375f, num33, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			float num41 = num39 - num34 * 0.0375f - (float)(list7.Count - 1) * num36 / 2f;
			for (int num42 = 0; num42 < list7.Count; num42++)
			{
				UiDraw.Text(list7[num42], num6 + 0.082f, num41 + (float)num42 * num36, num34, color.Item1, color.Item2, color.Item3);
			}
			if (num37 == list6.Count - 1 && hidden > 0 && !_mod.DebugOn && y + num38 + num31 < val2)
			{
				UiDraw.Text(Loc.G("menu.more_past_unknown", Models.Female(i.ModelHash), "... and more of his past you don't know yet", "... and more of her past you don't know yet"), num6 + 0.082f, y + num38, 0.21f, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b);
			}
			y += num38;
		}
		Theme.ScrollBar(num6 + 0.4f + 0.004f, num35, Math.Max(num31, y - num35), _historyScroll, num29, list6.Count);
		if (list6.Count > 0)
		{
			PageNote(i, string.Format("drew {0} of {1} history rows (scroll {2}, fit {3}, top {4:0.000}, bottom {5:0.000}, slots left {6}, texts cut last frame {7}, view {8})", num28, list6.Count, _historyScroll, num29, num35, val2, UiDraw.TextSlotsLeft, UiDraw.LastFrameSkipped, _mindView ? "mind" : (_crimeView ? "crimes" : (_storyView ? "story" : "history"))));
		}
		void BadgeRow(string badge, string value, (int r, int g, int b) bcol, (int r, int g, int b)? vcol = null)
		{
			if (!(y + 0.03f > leftLimit) && UiDraw.TextSlotsLeft >= 12)
			{
				LeftGap();
				if (!string.IsNullOrEmpty(badge))
				{
					Theme.Badge(badge, lx + 0.004f, y - 0.002f, 0.083f, bcol, filled: false);
				}
				(int, int, int) tuple3 = vcol ?? Theme.Text;
				UiDraw.Text(FitText(value, 0.245f, 0.29500002f, name: false), lx + 0.095f, y, 0.245f, tuple3.Item1, tuple3.Item2, tuple3.Item3);
				y += 0.03f;
			}
		}
		void Gauge(string label, string word, int value, (int r, int g, int b) c, string note, int[] marks)
		{
			if (UiDraw.TextSlotsLeft < 14)
			{
				y += 0.046f;
			}
			else
			{
				LeftGap();
				float num48 = lx + 0.095f;
				float num49 = lx + 0.4f - 0.01f;
				float num50 = num49 - num48;
				UiDraw.TextFont(label, UiDraw.TitleFont, lx + 0.006f, y + 0.002f, 0.2f, lr, lg, lb);
				UiDraw.TextFont(word, UiDraw.TitleFont, num48, y + 0.001f, 0.22f, c.r, c.g, c.b);
				string text11 = Math.Max(0, Math.Min(100, value)).ToString();
				UiDraw.TextFont(text11, UiDraw.TitleFont, num49 - Theme.CapsWidth(text11, 0.22f), y + 0.001f, 0.22f, c.r, c.g, c.b);
				y += 0.024f;
				float num51 = 0.0046296297f;
				float num52 = (float)Math.Max(0, Math.Min(100, value)) / 100f;
				UiDraw.Rect(num48, y, num50, num51, 52, 50, 46, 235);
				UiDraw.Rect(num48, y, num50 * num52, num51, c.r, c.g, c.b, 255);
				for (int num53 = 1; num53 < 4; num53++)
				{
					UiDraw.Rect(num48 + num50 * (float)num53 / 4f, y, 0.00052083336f, num51, 12, 12, 12, 200);
				}
				if (marks != null)
				{
					foreach (int num55 in marks)
					{
						if (num55 > 0 && num55 < 100)
						{
							UiDraw.Rect(num48 + num50 * (float)num55 / 100f - 0.00052083336f, y - 0.0018518518f, 0.0010416667f, num51 + 0.0037037036f, 235, 230, 220, 230);
						}
					}
				}
				y += num51 + 0.006f;
				if (!string.IsNullOrEmpty(note))
				{
					UiDraw.Text(FitText(note, 0.2f, num50, name: false), num48, y - 0.001f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
					y += 0.02f;
				}
				y += 0.004f;
			}
		}
		string Left(Thought t)
		{
			long num43 = t.Until - nowM;
			if (num43 < 1440)
			{
				return $"{Math.Max(1L, num43 / 60)}h";
			}
			return $"{(num43 + 720) / 1440}d";
		}
		void LeftGap()
		{
			y += _rowGap;
			lRows++;
			lExtra += _rowGap;
		}
		void MoodRow(string label, string word, string text, string left, (int r, int g, int b) c)
		{
			if (UiDraw.TextSlotsLeft < 14)
			{
				y += 0.026f;
			}
			else
			{
				LeftGap();
				if (label != "")
				{
					UiDraw.TextFont(label, UiDraw.TitleFont, lx + 0.006f, y + 0.002f, 0.2f, lr, lg, lb);
				}
				float num44 = lx + 0.095f;
				float num45 = lx + 0.4f - 0.01f;
				UiDraw.TextFont(word, UiDraw.TitleFont, num44, y + 0.002f, 0.2f, c.r, c.g, c.b);
				float num46 = num44 + Math.Max(0.062f, Theme.CapsWidth(word, 0.2f) + 0.01f);
				float num47 = ((left != null) ? Theme.MixedWidth(left, 0.19f, 0.0222f) : 0f);
				if (left != null)
				{
					UiDraw.Text(left, num45 - num47, y + 0.002f, 0.19f, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b);
				}
				UiDraw.Text(FitText(text ?? "", 0.21f, num45 - num46 - num47 - 0.01f, name: false), num46, y + 0.001f, 0.21f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
				y += 0.024f;
			}
		}
		void Row(float x, string label, string value, (int r, int g, int b)? col = null, float scale = 0.25f)
		{
			bool flag4 = x == lx;
			float num56 = (flag4 ? 0.03f : 0.026f);
			if (!flag4 || !(y + num56 > leftLimit))
			{
				if (flag4)
				{
					LeftGap();
				}
				if (UiDraw.TextSlotsLeft < 12)
				{
					y += num56;
				}
				else
				{
					if (flag4)
					{
						scale = Math.Max(scale, 0.245f);
					}
					UiDraw.TextFont(label, UiDraw.TitleFont, x + 0.006f, y + (flag4 ? 0.003f : 0.002f), flag4 ? 0.21f : 0.2f, lr, lg, lb);
					(int, int, int) tuple4 = col ?? Theme.Text;
					UiDraw.Text(FitText(value, scale, 0.29500002f, name: false), x + 0.095f, y, scale, tuple4.Item1, tuple4.Item2, tuple4.Item3);
					y += num56;
				}
			}
		}
		void Sec(float x, string title)
		{
			if (x == lx && lSecs++ > 0)
			{
				y += _secGap;
				lExtra += _secGap;
			}
			Theme.Section(title, x, y, x + 0.4f, acc);
			y += 0.03f;
		}
		static (string, string, (int r, int g, int b)) T(int v, string label, (int r, int g, int b) on)
		{
			return (v.ToString(), label, (v > 0) ? on : Theme.Dim);
		}
		float WordRow(string label, string word, (int r, int g, int b) c)
		{
			if (y + 0.03f > leftLimit || UiDraw.TextSlotsLeft < 12)
			{
				return -1f;
			}
			LeftGap();
			UiDraw.TextFont(label, UiDraw.TitleFont, lx + 0.006f, y + 0.003f, 0.21f, lr, lg, lb);
			UiDraw.TextFont(word, UiDraw.TitleFont, lx + 0.095f, y + 0.001f, 0.24f, c.r, c.g, c.b);
			return lx + 0.095f + Theme.CapsWidth(word, 0.24f) + 0.012f;
		}
	}

	private void PageNote(NemesisRecord n, string why)
	{
		if (n != null && n.Name != null && _pageNoted.Add(n.Name + why.Split(' ')[0]))
		{
			_mod.MenuLog("PAGE " + n.Name + ": " + why);
		}
	}

	private List<HistoryEntry> DetailLines(NemesisRecord n, out int pastCount, out int hidden)
	{
		return P4Hooks.RosterMenu_DetailLines(this, n, out pastCount, out hidden);
	}

	private void DrawMind(NemesisRecord n, float rx, float colW, float labelW, float line, ref float y, float bottom, (int r, int g, int b) acc, bool known)
	{
		(int r, int g, int b) labelColor = LabelColor;
		int item = labelColor.r;
		int item2 = labelColor.g;
		int item3 = labelColor.b;
		float yy = y;
		bool fem = Models.Female(n.ModelHash);
		if (!n.MindRolled)
		{
			Sec(Loc.T("menu.mind", "MIND"));
			Text(Loc.T("menu.not_read_yet_give_it", "Not read yet - give it a moment."), Theme.Dim);
			y = yy;
			return;
		}
		bool dbg = _mod.DebugOn;
		Sec(Loc.T("menu.mind", "MIND"));
		if (!known)
		{
			Text(Loc.G("menu.unknown_face_him", fem, "Unknown - face him, or make him talk.", "Unknown - face her, or make her talk."), Theme.Dim);
		}
		else
		{
			Text(Mind.Describe(n), Theme.Title, 0.23f);
			for (int i = 0; i < Mind.FacetNames.Length; i += 2)
			{
				if (!(yy < bottom))
				{
					break;
				}
				for (int j = 0; j < 2 && i + j < Mind.FacetNames.Length; j++)
				{
					string text = Mind.FacetNames[i + j];
					int num = Mind.F(n, text);
					float num2 = rx + 0.006f + (float)j * (colW / 2f);
					float num3 = Theme.Icon(Theme.FacetIcon(text), num2, yy - 0.002f, 0.02f, Theme.Dim);
					UiDraw.TextFont(text.ToUpperInvariant(), UiDraw.TitleFont, num2 + num3 + 0.004f, yy + 0.001f, 0.18f, item, item2, item3);
					float num4 = num2 + 0.075f;
					float num5 = colW / 2f - 0.11f;
					UiDraw.Rect(num4, yy + 0.009f, num5, 0.0037037036f, Theme.CardHi.r, Theme.CardHi.g, Theme.CardHi.b, 230);
					(int, int, int) tuple = ((num >= 75 || num <= 25) ? Theme.Warn : Theme.Dim);
					UiDraw.Rect(num4, yy + 0.009f, num5 * (float)num / 100f, 0.0037037036f, tuple.Item1, tuple.Item2, tuple.Item3, 255);
					UiDraw.Text(num.ToString(), num4 + num5 + 0.005f, yy + 0.001f, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				}
				yy += 0.021f;
			}
			yy += 0.004f;
			Text(Loc.T("menu.values", "Values:  {list}", ("list", string.Join("   ", Mind.ValueNames.Select((string v) => $"{Mind.ValueShown(v)} {Mind.V(n, v):+0;-0;0}")))), Theme.Text, 0.21f);
		}
		yy += 0.008f;
		Sec(Loc.T("menu.needs_and_stress", "NEEDS AND STRESS"));
		if (!known && !dbg)
		{
			Text(Loc.T("menu.unknown_dot", "Unknown."), Theme.Dim);
		}
		else
		{
			(int, int, int) c2 = ((n.Stress >= 70) ? Theme.Blood : ((n.Stress >= 45) ? Theme.Warn : Theme.Good));
			Text(Loc.T("menu.stress", "Stress {stress} - {state}", ("stress", n.Stress), ("state", (n.Stress >= 85) ? Loc.T("menu.stress.snap", "about to snap") : ((n.Stress >= 70) ? Loc.T("menu.stress.edge", "on edge") : ((n.Stress >= 45) ? Loc.T("menu.stress.strained", "strained") : Loc.T("menu.stress.steady", "steady"))))), c2);
			UiDraw.Rect(rx + 0.006f, yy - 0.004f, colW - 0.03f, 0.0037037036f, Theme.CardHi.r, Theme.CardHi.g, Theme.CardHi.b, 230);
			UiDraw.Rect(rx + 0.006f, yy - 0.004f, (colW - 0.03f) * (float)n.Stress / 100f, 0.0037037036f, c2.Item1, c2.Item2, c2.Item3, 255);
			yy += 0.008f;
			Text(Loc.T("menu.needs", "Needs:  {list}", ("list", string.Join("   ", Mind.NeedNames.Select((string x) => string.Format("{0} {1}{2}", Mind.NeedShown(x), Mind.N(n, x), (Mind.N(n, x) >= 70) ? "!" : ""))))), Theme.Text, 0.21f);
		}
		yy += 0.008f;
		Sec(Loc.G("menu.what_he_wants", fem, "WHAT HE WANTS", "WHAT SHE WANTS"));
		if (!(n.WantsKnown || dbg) && !_mod.LifeStoriesAll)
		{
			List<Goal> goals = n.Goals;
			Text((goals != null && goals.Count > 0) ? Loc.G("menu.wants_something", fem, "He wants something - make him talk to find out what.", "She wants something - make her talk to find out what.") : Loc.T("menu.nothing_you_know_of", "Nothing you know of."), Theme.Dim);
		}
		else if (n.Goals == null || n.Goals.Count == 0)
		{
			Text(Loc.T("menu.nothing_in_particular_just_to", "Nothing in particular - just to get by."), Theme.Dim);
		}
		else
		{
			foreach (Goal goal in n.Goals)
			{
				Text(Loc.Upper(goal.Type) + "  -  " + goal.Text, (goal.Target == "you") ? Theme.Blood : Theme.Gold);
			}
		}
		yy += 0.008f;
		Sec(Loc.G("menu.who_he_is_to_others", fem, "WHO HE IS TO OTHERS", "WHO SHE IS TO OTHERS"));
		List<Tie> list = (n.Ties ?? new List<Tie>()).OrderByDescending((Tie t) => Math.Abs(t.Strength)).ToList();
		List<Tie> list2 = list.Where((Tie t) => dbg || known || t.Type == "kin").Take(5).ToList();
		if (list2.Count == 0)
		{
			Text((list.Count > 0) ? "Unknown." : Loc.T("menu.nobody_on_your_roster", "Nobody on your roster."), Theme.Dim);
		}
		foreach (Tie item4 in list2)
		{
			NemesisRecord nemesisRecord = _mod.FindRecord(item4.Id);
			if (nemesisRecord != null)
			{
				(int, int, int) c3 = ((item4.Strength >= 30) ? Theme.Good : ((item4.Strength <= -30) ? Theme.Blood : Theme.Text));
				Text(string.Format("{0}  {1}{2}  {3:+0;-0;0}{4}", item4.Type, nemesisRecord.Name, nemesisRecord.IsAlive ? "" : " (dead)", item4.Strength, string.IsNullOrEmpty(item4.Note) ? "" : ("  (" + item4.Note + ")")), c3);
			}
		}
		yy += 0.008f;
		Sec(Loc.G("menu.what_he_remembers", fem, "WHAT HE REMEMBERS", "WHAT SHE REMEMBERS"));
		List<Memory> list3 = (from m in n.Memories ?? new List<Memory>()
			where dbg || !n.PresumedDead || m.At < n.PresumedDeadAt
			where dbg || m.Cause == "you" || known
			orderby m.Intensity + (m.LongTerm ? 20 : 0) descending
			select m).ToList();
		if (list3.Count == 0)
		{
			Text(Loc.T("menu.nothing_you_know_of", "Nothing you know of."), Theme.Dim);
		}
		foreach (Memory item5 in list3)
		{
			if (yy > bottom)
			{
				break;
			}
			Text(string.Format("{0} {1}{2}:  {3}{4}", Mind.Felt(item5.Emotion), item5.Intensity, item5.LongTerm ? " - for good" : "", item5.Text, (item5.Cause == "you") ? "  (you)" : ""), Mind.EmotionColor(item5.Emotion));
		}
		y = yy;
		void Sec(string title)
		{
			Theme.Section(Pron.Her(title, fem), rx, yy, rx + colW, acc);
			yy += 0.03f;
		}
		void Text(string s, (int r, int g, int b) c, float scale = 0.22f)
		{
			if (!(yy > bottom) && UiDraw.TextSlotsLeft >= 10)
			{
				UiDraw.Text(FitText(s, scale, colW - 0.012f, name: false), rx + 0.006f, yy, scale, c.r, c.g, c.b);
				yy += 0.022f;
			}
		}
	}

	private void DrawHeader(string title, string subtitle, (int r, int g, int b) accent)
	{
		Theme.Header(title, subtitle, _worldPage ? MenuTab.World : MenuTab.Hierarchy, accent);
	}

	private WorldEvent SelectedEvent()
	{
		List<WorldEvent> list = _mod.ChronicleFor(_worldFilter);
		if (list.Count == 0)
		{
			return null;
		}
		_worldIndex = Math.Max(0, Math.Min(_worldIndex, list.Count - 1));
		return list[_worldIndex];
	}

	private List<NemesisRecord> WorldPeople(WorldEvent ev)
	{
		if (ev != null)
		{
			return (from p in ev.People
				select _mod.Roster.FirstOrDefault((NemesisRecord r) => r.Id == p.Id) into r
				where r != null
				select r).Distinct().ToList();
		}
		return new List<NemesisRecord>();
	}

	private bool HandleWorldKey(Keys key)
	{
		if (_worldFilter == WarsFilter && HandleWarsKey(key))
		{
			return true;
		}
		List<WorldEvent> list = _mod.ChronicleFor(_worldFilter);
		int num = Math.Max(0, list.Count - 1);
		List<NemesisRecord> list2 = WorldPeople(SelectedEvent());
		if (key == Keys.Up || key == Keys.Down || key == Keys.Prior || key == Keys.Next || key == Keys.Q || key == Keys.E)
		{
			_worldMouseTop = -1;
		}
		switch (key)
		{
		case Keys.Up:
			if (_worldPerson >= 0)
			{
				_worldPerson = ((_worldPerson <= 0) ? Math.Max(0, list2.Count - 1) : (_worldPerson - 1));
			}
			else
			{
				_worldIndex = ((_worldIndex <= 0) ? num : (_worldIndex - 1));
			}
			break;
		case Keys.Down:
			if (_worldPerson >= 0)
			{
				_worldPerson = ((_worldPerson < list2.Count - 1) ? (_worldPerson + 1) : 0);
			}
			else
			{
				_worldIndex = ((_worldIndex < num) ? (_worldIndex + 1) : 0);
			}
			break;
		case Keys.Prior:
			_worldIndex = Math.Max(0, _worldIndex - WorldRows);
			_worldPerson = -1;
			break;
		case Keys.Next:
			_worldIndex = Math.Min(num, _worldIndex + WorldRows);
			_worldPerson = -1;
			break;
		case Keys.Right:
			if (_worldPerson < 0 && list2.Count > 0)
			{
				_worldPerson = 0;
			}
			break;
		case Keys.Return:
			if (_worldPerson < 0)
			{
				if (list2.Count > 0)
				{
					_worldPerson = 0;
				}
			}
			else if (_worldPerson < list2.Count)
			{
				_detail = list2[_worldPerson];
				_action = 0;
				_confirmForget = false;
				_historyScroll = 0;
				_crimeScroll = 0;
			}
			break;
		case Keys.Left:
			_worldPerson = -1;
			break;
		case Keys.Back:
			if (_worldPerson >= 0)
			{
				_worldPerson = -1;
			}
			else
			{
				Toggle();
			}
			break;
		case Keys.E:
		case Keys.Q:
		{
			int num2 = Gangs.All.Length + 4;
			_worldFilter = FilterOf((DispOf(_worldFilter) + ((key == Keys.E) ? 1 : (num2 - 1))) % num2);
			_worldIndex = 0;
			_worldPerson = -1;
			break;
		}
		case Keys.K:
			if (_mod.DebugOn)
			{
				_mod.CycleMarkerLook();
			}
			break;
		case Keys.M:
		case Keys.P:
		case Keys.R:
			_mod.ToggleMark(SelectedEvent());
			break;
		case Keys.Subtract:
		case Keys.OemMinus:
			if (_mod.DebugOn)
			{
				_mod.SimulateWorldEventNow();
				_worldIndex = 0;
				_worldPerson = -1;
			}
			break;
		case Keys.N:
			if (_mod.DebugOn && XPad.RecentlyUsed)
			{
				_resetOpen = true;
				_resetSel = 0;
				_resetConfirm = false;
			}
			else
			{
				_mod.CycleWorldNews();
			}
			break;
		case Keys.C:
			_mod.CycleNameCards();
			break;
		case Keys.Z:
			if (_mod.DebugOn)
			{
				_resetOpen = true;
				_resetSel = 0;
				_resetConfirm = false;
			}
			break;
		default:
			return false;
		}
		return true;
	}

	private bool HandleResetKey(Keys key)
	{
		switch (key)
		{
		case Keys.Up:
			_resetSel = (_resetSel + ResetRows.Length - 1) % ResetRows.Length;
			_resetConfirm = false;
			break;
		case Keys.Down:
			_resetSel = (_resetSel + 1) % ResetRows.Length;
			_resetConfirm = false;
			break;
		case Keys.Left:
		case Keys.Right:
		case Keys.E:
		case Keys.Q:
			if (_resetSel == 3)
			{
				int num = Gangs.All.Length + 1;
				_resetFaction = (_resetFaction + ((key == Keys.Right || key == Keys.E) ? 1 : (num - 1))) % num;
				_resetConfirm = false;
			}
			break;
		case Keys.Return:
			if (_resetSel == ResetRows.Length - 1)
			{
				_resetOpen = false;
				break;
			}
			if (!_resetConfirm)
			{
				_resetConfirm = true;
				break;
			}
			_resetConfirm = false;
			_resetOpen = false;
			if (_resetSel == 0)
			{
				_mod.DebugReset("all");
			}
			else if (_resetSel == 1)
			{
				_mod.DebugReset("xray");
			}
			else if (_resetSel == 2)
			{
				_mod.DebugReset("world");
			}
			else if (_resetSel == 4)
			{
				_mod.DebugReset("loners");
			}
			else if (_resetSel == 5)
			{
				_mod.DebugReset("safecamps");
			}
			else
			{
				_mod.DebugReset("faction", (_resetFaction < Gangs.All.Length) ? Gangs.All[_resetFaction] : null);
			}
			_worldIndex = 0;
			_worldPerson = -1;
			_row = -1;
			_listIndex = 0;
			break;
		case Keys.Back:
		case Keys.Z:
			_resetOpen = false;
			break;
		default:
			return true;
		}
		return true;
	}

	private void DrawResetPanel()
	{
		float num = 0.075f + (float)ResetRows.Length * 0.04f + 0.05f;
		float num2 = 0.3f;
		float num3 = 0.5f - num / 2f;
		UiDraw.Rect(num2, num3, 0.4f, num, 12, 11, 10, 248);
		Theme.Hairline(num2, num3, 0.4f, num, Theme.Blood.r, Theme.Blood.g, Theme.Blood.b, 255, 2);
		UiDraw.TextFont("DEBUG  -  RESET", UiDraw.TitleFont, num2 + 0.016f, num3 + 0.012f, 0.34f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		UiDraw.Text("Rosters are backed up first (nemeses.before-*.json).", num2 + 0.016f, num3 + 0.046f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		float num4 = num3 + 0.075f;
		for (int i = 0; i < ResetRows.Length; i++)
		{
			bool num5 = i == _resetSel;
			string text = ((i == 3) ? ("Reset one faction:   " + ResetFactionName + "   (Left / Right)") : ResetRows[i]);
			if (num5 && _resetConfirm)
			{
				text = ((i == 3) ? ("Reset " + ResetFactionName) : ResetRows[i]) + "  -  press again to confirm";
			}
			if (num5)
			{
				(int, int, int) tuple = (_resetConfirm ? Theme.Blood : Theme.Selected);
				UiDraw.Rect(num2 + 0.01f, num4, 0.38f, 0.033999998f, tuple.Item1, tuple.Item2, tuple.Item3, 245);
			}
			(int, int, int) tuple2 = (num5 ? (_resetConfirm ? Theme.Title : Theme.SelectedText) : ((i == 0) ? Theme.Blood : Theme.Text));
			UiDraw.TextFont(text, UiDraw.TitleFont, num2 + 0.02f, num4 + 0.007f, 0.25f, tuple2.Item1, tuple2.Item2, tuple2.Item3);
			num4 += 0.04f;
		}
		UiDraw.Text(UsingPad ? "D-pad  Navigate     Left/Right  Faction     A  Select (twice)     B  Close" : "Up/Down  Navigate     Left/Right  Faction     Enter  Select (twice)     Backspace  Close", num2 + 0.016f, num3 + num - 0.034f, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
	}

	private static string OutcomeLabel(WorldPart p)
	{
		if (!string.IsNullOrEmpty(p.Outcome))
		{
			return p.Outcome;
		}
		return "";
	}

	private static (int r, int g, int b) OutcomeColor(string o)
	{
		switch (o)
		{
		default:
			return Theme.Dim;
		case "MOURNS":
			return (r: 150, g: 170, b: 210);
		case "DISTINGUISHED":
		case "WON":
		case "PROMOTED":
		case "JOINED":
			return Theme.Good;
		case "SURRENDERED":
			return Theme.Good;
		case "WOUNDED":
		case "TALKED":
		case "CAMP LOST":
		case "GIVEN UP":
		case "KNOCKED OUT":
		case "ROBBED":
		case "HOGTIED":
			return Theme.Warn;
		case "KILLED":
		case "KILLED YOU":
		case "NEMESIS":
			return Theme.Blood;
		}
	}

	private static (int r, int g, int b) EffectColor(string fx)
	{
		(int, int, int) tuple = NemesisMod.MoodColor(fx.Split(' ')[0]);
		(int, int, int) tuple2 = tuple;
		(int, int, int) dim = Theme.Dim;
		if (tuple2.Item1 != dim.Item1 || tuple2.Item2 != dim.Item2 || tuple2.Item3 != dim.Item3)
		{
			return tuple;
		}
		if (fx.StartsWith("scar") || fx.StartsWith("limp"))
		{
			return Theme.Blood;
		}
		if (fx.StartsWith("fear"))
		{
			return (r: 150, g: 170, b: 210);
		}
		if (fx.StartsWith("hate"))
		{
			return Theme.Warn;
		}
		if (fx.StartsWith("laid up"))
		{
			return (r: 150, g: 170, b: 110);
		}
		if (fx.StartsWith("rank") || fx.StartsWith("married") || fx.Contains("child") || fx.StartsWith("friends with"))
		{
			return Theme.Good;
		}
		return Theme.Gold;
	}

	private void DrawWorld()
	{
		List<WorldEvent> list = _mod.ChronicleFor(_worldFilter);
		WorldEvent worldEvent = SelectedEvent();
		List<NemesisRecord> people = WorldPeople(worldEvent);
		if (_worldPerson >= people.Count)
		{
			_worldPerson = people.Count - 1;
		}
		DrawHeader(Loc.T("menu.the_world", "THE WORLD"), Loc.T("menu.what_happens_while_youre_away", "What happens while you're away"), Theme.Gold);
		List<string> names = new List<string>
		{
			Loc.T("menu.all", "All"),
			Loc.T("menu.wars", "Wars")
		}.Concat(Gangs.All.Select((Gang g) => g.Name)).Concat(new string[2]
		{
			Loc.T("menu.van_der_linde", "Van der Linde"),
			Loc.T("menu.unaffiliated", "Unaffiliated")
		}).ToList();
		(int, int, int) accent = ((_worldFilter == 0) ? Theme.Gold : ((_worldFilter <= Gangs.All.Length) ? Gangs.All[_worldFilter - 1].Accent : ((_worldFilter == Gangs.All.Length + 1) ? NemesisMod.VdlAccent : ((_worldFilter == WarsFilter) ? Theme.NativeRed : UnaffiliatedGrey))));
		Theme.FactionBar(0.13499999f, names, DispOf(_worldFilter), isGang: true, accent, null, GameDate.NowText(), chipAsText: true, delegate(int i)
		{
			int num50 = FilterOf(i);
			if (num50 != _worldFilter)
			{
				NemesisMod.UiSound((i > DispOf(_worldFilter)) ? "BUMPER_RIGHT" : "BUMPER_LEFT");
				_worldFilter = num50;
				_worldIndex = 0;
				_worldPerson = -1;
				_worldMouseTop = -1;
			}
		});
		float num = 0.17499998f;
		List<(string, Gang, Gang)> list2 = _mod.WarsNow();
		if (list2.Count > 0)
		{
			string text = Loc.T("menu.at_war", "AT WAR");
			string text2 = "   -   ";
			int num2 = 0;
			foreach (var item3 in list2)
			{
				string text3 = Loc.T("menu.war_part", "{where}: {a} vs {b}", ("where", item3.Item1), ("a", Short(item3.Item2)), ("b", Short(item3.Item3)));
				string text4 = text + ((num2 == 0) ? text2 : "     ") + text3;
				string text5 = ((list2.Count - num2 - 1 > 0) ? Loc.T("menu.plus_more_wide", "     +{n} more", ("n", list2.Count - num2 - 1)) : "");
				if (Theme.MixedWidth(text4 + text5, 0.21f, 0.0222f) > 0.82f && num2 > 0)
				{
					text += Loc.T("menu.plus_more_wide", "     +{n} more", ("n", list2.Count - num2));
					num2 = -1;
					break;
				}
				text = text4;
				num2++;
			}
			Theme.NoteBand(num, text, Theme.Warn);
			num += 0.032f;
		}
		Theme.PanelRect(0.07f, num, 0.86f, 0.868f - num);
		if (_worldFilter == WarsFilter)
		{
			string what = NemesisSettings.WorldNewsText(_mod.Config.WorldNews);
			DrawFooter(0.868f, UsingPad ? Theme.Hints(("D-pad", Theme.HintNavigate), ("LS", Theme.HintTop), ("LT/RT", Theme.HintEvents), ("LB/RB", Theme.HintFilter), ("LS", Theme.HintHeld(Theme.HintWorldNews(what))), ("B", Theme.HintClose)) : Theme.Hints(("Up/Down", Theme.HintNavigate), ("Ctrl+Up", Theme.HintTop), ("PgUp/PgDn", Theme.HintEvents), ("Q/E", Theme.HintFilter), ("N", Theme.HintWorldNews(what)), ("Backspace", Theme.HintClose)));
			DrawWarsPage(num);
			return;
		}
		string item = ((worldEvent == null || !worldEvent.HasPos) ? null : (worldEvent.Marked ? Loc.T("menu.unmark", "Unmark") : Loc.T("menu.mark_on_map", "Mark on Map")));
		string what2 = NemesisMod.NameCardText(_mod.Config.NameCards);
		string what3 = NemesisSettings.WorldNewsText(_mod.Config.WorldNews);
		string text6 = Theme.Hints(("X", NemesisMod.YouShort), ("Y", item), ("LS", _mod.DebugOn ? null : Theme.HintHeld(Theme.HintWorldNews(what3))), ("RS", Theme.HintNameCards(what2))) + (_mod.DebugOn ? "     LT  Event Now     LS  Reset (hold)" : "");
		string text7 = Theme.Hints(("A", NemesisMod.YouShort), ("P", item), ("N", Theme.HintWorldNews(what3)), ("C", Theme.HintNameCards(what2))) + (_mod.DebugOn ? "     -  Event Now     Z  Reset" : "");
		DrawFooter(0.868f, (!UsingPad) ? ((_worldPerson >= 0) ? Theme.Hints(("Up/Down", Theme.HintNavigate), ("Enter", Theme.HintPage), ("Backspace", Theme.HintBack)) : (Theme.Hints(("Up/Down", Theme.HintNavigate), ("Ctrl+Up", Theme.HintTop), ("Enter", Theme.HintThePeople), ("Q/E", Theme.HintFilter)) + "     " + text7 + "     Backspace  " + Theme.HintClose)) : ((_worldPerson >= 0) ? Theme.Hints(("D-pad", Theme.HintNavigate), ("A", Theme.HintPage), ("B", Theme.HintBack)) : (Theme.Hints(("D-pad", Theme.HintNavigate), ("LS", Theme.HintTop), ("A", Theme.HintThePeople), ("LB/RB", Theme.HintFilter)) + "     " + text6 + "     B  " + Theme.HintClose)));
		float num3 = 0.084f;
		float num4 = 0.455f;
		float num5 = num + 0.012f;
		float num6 = num5;
		float num7 = 0.85599995f;
		int num8 = Math.Max(4, Math.Min((int)((num7 - num6 - 0f) / 0.036f), (UiDraw.TextSlotsLeft - 70) / 4));
		float num9 = num7 - num6 - 0f;
		float num10 = Math.Max(0.032f, Math.Min(0.05f, num9 / (float)Math.Max(1, num8)));
		if (list.Count < num8)
		{
			num10 = Math.Max(0.032f, Math.Min(0.044f, num9 / (float)Math.Max(8, list.Count)));
		}
		float num11 = (num10 - 0.032f) / 0.018f;
		int num12 = Math.Min(num8, list.Count);
		float num13 = num6 + 0f + ((list.Count < num8) ? 0f : Math.Max(0f, (num9 - (float)num12 * num10) / 2f));
		float num14 = 0.19f + 0.035f * num11;
		float num15 = 0.22f + 0.05f * num11;
		if (list.Count == 0)
		{
			UiDraw.Text(_mod.Config.WorldEvents ? Loc.T("menu.nothing_yet_the_world_moves", "Nothing yet - the world moves while you ride.") : Loc.T("menu.world_events_are_switched_off", "World events are switched off in the settings ({settingsText} - World - Events).", ("settingsText", KeyCombo.SettingsText)), num3 + 0.006f, num5 + 0.006f, 0.23f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			return;
		}
		int num16 = Math.Max(0, Math.Min(_worldIndex - num8 / 2, list.Count - num8));
		if (_worldMouseTop >= 0 && _worldIndex >= _worldMouseTop && _worldIndex < _worldMouseTop + num8)
		{
			num16 = Math.Max(0, Math.Min(_worldMouseTop, Math.Max(0, list.Count - num8)));
		}
		else
		{
			_worldMouseTop = -1;
		}
		Theme.ScrollBar(num3 + num4 + 0.004f, num13, (float)num12 * num10, num16, num8, list.Count);
		for (int j = num16; j < list.Count && j < num16 + num8; j++)
		{
			WorldEvent worldEvent2 = list[j];
			float num17 = num13 + (float)(j - num16) * num10;
			bool flag = j == _worldIndex;
			(int, int, int) tuple = NemesisMod.KindColor(worldEvent2.Kind);
			int wi = j;
			int wtop = num16;
			UiMouse.Region(num3 - 0.0031250003f, num17, num4 + 0.0031250003f, num10 - 0.004f, delegate
			{
				if (_worldIndex == wi)
				{
					return false;
				}
				_worldIndex = wi;
				_worldPerson = -1;
				_worldMouseTop = wtop;
				return true;
			}, delegate
			{
				UiMouse.Send(Keys.Return);
			});
			if (flag && _worldPerson < 0)
			{
				Theme.SelectFill(num3 - 0.0031250003f, num17, num4 + 0.0031250003f, num10 - 0.004f);
			}
			else if (flag)
			{
				UiDraw.Rect(num3, num17, num4, num10 - 0.004f, Theme.CardHi.r, Theme.CardHi.g, Theme.CardHi.b, 240);
			}
			UiDraw.Rect(num3, num17, 0.0015625001f, num10 - 0.004f, tuple.Item1, tuple.Item2, tuple.Item3, 255);
			if (flag && _worldPerson < 0)
			{
				Theme.RedFrame(num3 - 0.0031250003f, num17, num4 + 0.0031250003f, num10 - 0.004f);
			}
			float num18 = num17 + (num10 - 0.004f) / 2f;
			(int, int, int) tuple2 = ((flag && _worldPerson < 0) ? Theme.SelectedText : Theme.Text);
			(int, int, int) tuple3 = ((flag && _worldPerson < 0) ? Theme.SelectedText : Theme.Dim);
			UiDraw.Text((worldEvent2.When ?? "").Replace("  ", " "), num3 + 0.01f, num18 - num14 * 0.0375f, num14, tuple3.Item1, tuple3.Item2, tuple3.Item3);
			int num19 = worldEvent2.People.Count((WorldPart p) => p.Outcome == "KILLED");
			string text8 = worldEvent2.Title + ((num19 > 0) ? Loc.T("menu.n_dead", "  -  {n} dead", ("n", num19)) : "");
			float num20 = num3 + 0.092f + 0.016f * num11;
			float num21 = num3 + num4 - 0.008f - num20;
			float num22 = num15;
			while (num22 > num15 * 0.85f && Theme.MixedWidth(text8, num22, 0.0222f) > num21)
			{
				num22 -= 0.005f;
			}
			float num23 = Math.Min(num15 * 0.85f, (num10 - 0.006f) / 0.15f);
			if (Theme.MixedWidth(text8, num22, 0.0222f) <= num21)
			{
				UiDraw.Text(text8, num20, num18 - num22 * 0.0375f, num22, tuple2.Item1, tuple2.Item2, tuple2.Item3);
			}
			else if (num23 >= 0.165f)
			{
				List<string> list3 = WrapFit(text8, num23, num21, 2);
				float num24 = num23 * 0.075f;
				float num25 = num18 - num23 * 0.0375f - (float)(list3.Count - 1) * num24 / 2f;
				for (int k = 0; k < list3.Count; k++)
				{
					UiDraw.Text(list3[k], num20, num25 + (float)k * num24, num23, tuple2.Item1, tuple2.Item2, tuple2.Item3);
				}
			}
			else
			{
				UiDraw.Text(FitText(text8, num22, num21, name: false), num20, num18 - num22 * 0.0375f, num22, tuple2.Item1, tuple2.Item2, tuple2.Item3);
			}
		}
		if (worldEvent == null)
		{
			return;
		}
		float num26 = 0.56f;
		float rw = 0.356f;
		float ry = num5;
		(int, int, int) tuple4 = NemesisMod.KindColor(worldEvent.Kind);
		float mx = num26 + rw / 2f;
		long num27 = _mod.GameMinutesNow();
		int num28 = Math.Min(2, Wrap(worldEvent.Title.ToUpperInvariant(), 0.3f, rw * 0.92f).Count);
		int num29 = ((worldEvent.UnnamedDead.Count > 0) ? 1 : 0) + (worldEvent.Marked ? 1 : 0) + ((worldEvent.AftermathUntil > 0) ? 1 : 0);
		List<List<string>> source = (from l in worldEvent.Lines.Take(4)
			select WrapFit(l, 0.24f, rw * 0.94f, 2)).ToList();
		int num30 = Math.Min(5, source.Sum((List<string> l) => l.Count));
		float num31 = 0.066f + (float)num28 * 0.031f + 0.018f + (float)num30 * 0.026f + (float)num29 * 0.023f + 0.01f;
		ry = num13 + 0.01f;
		float num32 = 0.85599995f - (ry - 0.01f);
		(WorldEvent, int, bool, long) storyKey = (worldEvent, (worldEvent?.People?.Count).GetValueOrDefault() * 1000 + Loc.Version, _mod.DebugOn, worldEvent?.AftermathUntil ?? 0);
		if (_storyFor != worldEvent || !storyKey.Equals(_storyKey))
		{
			_storyFor = worldEvent;
			_storyKey = storyKey;
			string text9 = _mod.ThreadBecause(worldEvent);
			_story = WrapBody(string.Join(" ", EventStory.Build(worldEvent, _mod.FindRecord, num27, _mod.DebugOn)) + ((text9 != null) ? (" " + text9) : ""), 0.225f, rw - 0.04f);
		}
		float num33 = ((worldEvent.People.Count > 0) ? (0.044f + (float)Math.Min(2, worldEvent.People.Count) * 0.062f) : 0f);
		int val = Math.Max(0, Math.Min(_story.Count, (int)((num32 - num31 - 0.03f - num33 - 0.02f) / 0.0235f)));
		val = Math.Min(val, Math.Max(0, (UiDraw.TextSlotsLeft - 60) / 2));
		if (val > 0)
		{
			num31 += 0.012f + (float)val * 0.0235f + 0.006f;
		}
		float num34 = 0f;
		if (worldEvent.People.Count > 0)
		{
			num34 = 0.044f;
			foreach (WorldPart person in worldEvent.People)
			{
				float num35 = 0.052f + (((person.Effects?.Count ?? 0) > 0) ? 0.024f : 0f) + 0.008f;
				if (num31 + num34 + num35 > num32 - 0.03f)
				{
					num34 += 0.024f;
					break;
				}
				num34 += num35;
			}
		}
		float y = ry - 0.01f;
		UiDraw.Rect(num26, y, rw, num31 + 0.01f, 22, 21, 19, 200);
		Theme.Hairline(num26, y, rw, num31 + 0.01f, Theme.Border.r, Theme.Border.g, Theme.Border.b, 140);
		bool flag2 = !string.IsNullOrEmpty(worldEvent.Place) && (worldEvent.Title ?? "").IndexOf(worldEvent.Place, StringComparison.OrdinalIgnoreCase) >= 0;
		string s2 = (worldEvent.When ?? "").Replace("  ", " ") + ((string.IsNullOrEmpty(worldEvent.Place) || flag2) ? "" : ("  -  " + EventStory.WhereShown(worldEvent.Place)));
		string text10 = NemesisMod.KindLabel(worldEvent.Kind);
		float num36 = Theme.CapsWidth(text10, 0.21f) + 0.014f;
		Theme.Chip(text10, mx - num36 / 2f, ry, tuple4, filled: true);
		ry += 0.028f;
		Centre(s2, 0.21f, Theme.Dim);
		ry += 0.038f;
		foreach (string item4 in Wrap(worldEvent.Title.ToUpperInvariant(), 0.3f, rw * 0.92f).Take(2))
		{
			Centre(item4, 0.3f, Theme.Title, title: true);
			ry += 0.031f;
		}
		ry += 0.004f;
		Theme.CenterRule(num26, ry, rw, 0.06f, 130);
		ry += 0.014f;
		List<string> list4 = source.SelectMany((List<string> l) => l).ToList();
		for (int m = 0; m < num30; m++)
		{
			bool flag3 = m == num30 - 1 && list4.Count > num30;
			Centre(flag3 ? FitText(list4[m] + " ...", 0.24f, rw * 0.94f, name: false) : list4[m], 0.24f, Theme.Text);
			ry += 0.026f;
		}
		if (val > 0)
		{
			ry += 0.004f;
			UiDraw.Rect(num26 + 0.02f, ry, rw - 0.04f, 0.0009259259f, Theme.Border.r, Theme.Border.g, Theme.Border.b, 160);
			ry += 0.008f;
			for (int n = 0; n < val; n++)
			{
				string text11 = _story[n];
				if (n == val - 1 && val < _story.Count)
				{
					text11 = text11.TrimEnd('.', ',', ' ') + " ...";
				}
				UiDraw.Text(text11, num26 + 0.02f, ry, 0.225f, 214, 208, 194);
				ry += 0.0235f;
			}
			ry += 0.006f;
		}
		if (worldEvent.UnnamedDead.Count > 0)
		{
			string item2 = string.Join(",  ", worldEvent.UnnamedDead.Select((KeyValuePair<string, int> kv) => $"{Gangs.ById(kv.Key)?.Name ?? kv.Key} {kv.Value}"));
			Centre(FitText(Loc.T("menu.unnamed_dead", "Unnamed dead:  {count}", ("count", item2)), 0.21f, rw * 0.94f, name: false), 0.21f, Theme.Dim);
			ry += 0.023f;
		}
		long num37 = num27;
		if (worldEvent.Marked)
		{
			Centre(Loc.T("menu.marked_on_your_map", "Marked on your map."), 0.21f, Theme.Gold);
			ry += 0.023f;
		}
		if (worldEvent.AftermathUntil > 0)
		{
			string s3 = (worldEvent.Visited ? Loc.T("menu.youve_seen_the_aftermath", "You've seen the aftermath.") : ((worldEvent.AftermathUntil > num37) ? Loc.T("menu.the_bodies_still_lie_there", "The bodies still lie there - mark it to find it (a ? shows when you're near).") : Loc.T("menu.the_bodies_are_gone_by", "The bodies are gone by now.")));
			(int, int, int) c2 = ((!worldEvent.Visited && worldEvent.AftermathUntil > num37) ? Theme.Warn : Theme.Faint);
			Centre(FitText(s3, 0.21f, rw * 0.94f, name: false), 0.21f, c2);
			ry += 0.023f;
		}
		ry += 0.024f;
		if (worldEvent.People.Count == 0)
		{
			return;
		}
		Theme.Section(Loc.T("menu.people", "PEOPLE"), num26, ry, num26 + rw, tuple4);
		ry += 0.03f;
		float num38 = 0.83399993f;
		if (_peopleFor != worldEvent)
		{
			_peopleFor = worldEvent;
			_peopleStart = 0;
		}
		int num39 = ((_worldPerson >= 0 && _worldPerson < people.Count) ? worldEvent.People.FindIndex((WorldPart wp) => wp.Id == people[_worldPerson].Id) : (-1));
		if (num39 >= 0)
		{
			if (num39 < _peopleStart)
			{
				_peopleStart = num39;
			}
			while (_peopleStart < num39 && ry + 0.022f + worldEvent.People.Skip(_peopleStart).Take(num39 - _peopleStart + 1).Sum((Func<WorldPart, float>)CardH) > num38)
			{
				_peopleStart++;
			}
		}
		else
		{
			_peopleStart = 0;
		}
		int num40 = 0;
		float num41 = ry;
		foreach (WorldPart p2 in worldEvent.People.Skip(_peopleStart))
		{
			List<string> list5 = p2.Effects ?? new List<string>();
			float num42 = 0.052f + ((list5.Count > 0) ? 0.024f : 0f);
			if (ry + num42 > num38 || UiDraw.TextSlotsLeft < 18)
			{
				break;
			}
			num40++;
			NemesisRecord nemesisRecord = _mod.Roster.FirstOrDefault((NemesisRecord r) => r.Id == p2.Id);
			bool selected = nemesisRecord != null && _worldPerson >= 0 && people.IndexOf(nemesisRecord) == _worldPerson;
			string text12 = OutcomeLabel(p2);
			(int, int, int) color = ((text12 != "") ? OutcomeColor(text12) : Theme.Faint);
			Theme.CardRect(num26, ry, rw, num42, 235, selected);
			if (nemesisRecord != null)
			{
				int pi = people.IndexOf(nemesisRecord);
				UiMouse.Region(num26, ry, rw, num42, delegate
				{
					if (_worldPerson == pi)
					{
						return false;
					}
					_worldPerson = pi;
					return true;
				}, delegate
				{
					UiMouse.Send(Keys.Return);
				});
			}
			UiDraw.Rect(num26 + 0.0010416667f, ry + 0.0018518518f, 0.0015625001f, num42 - 0.0037037036f, color.Item1, color.Item2, color.Item3, 255);
			float num43 = num26 + 0.012f;
			float width = rw - 0.024f - ((text12 != "") ? 0.11f : 0f);
			(int, int, int) tuple5 = ((nemesisRecord != null) ? Theme.Title : Theme.Dim);
			UiDraw.TextFont(FitTitle(p2.Name + ((nemesisRecord != null && !string.IsNullOrEmpty(nemesisRecord.Title)) ? ("  -  " + nemesisRecord.Title) : ""), 0.24f, width), UiDraw.TitleFont, num43, ry + 0.006f, 0.24f, tuple5.Item1, tuple5.Item2, tuple5.Item3);
			string text13 = p2.Note + ((_mod.DebugOn && p2.SecretlyLived) ? "  (debug: secretly lived)" : "");
			if (nemesisRecord != null && nemesisRecord.IsAlive && !nemesisRecord.PresumedDead)
			{
				var (text14, list6) = _mod.MoodOf(nemesisRecord);
				if (list6.Count > 0)
				{
					text13 = text13 + ((text13 != "") ? "   -   " : "") + text14 + ": " + list6[0].Text;
				}
			}
			if (text13 != "")
			{
				UiDraw.Text(FitText(text13, 0.2f, width, name: false), num43, ry + 0.029f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			}
			if (text12 != "")
			{
				Theme.Badge(text12, num26 + rw - 0.01f - 0.1f, ry + (num42 - 0.024f) / 2f, 0.1f, color, text12 == "KILLED" || text12 == "KILLED YOU");
			}
			if (list5.Count > 0)
			{
				float num44 = num43;
				float num45 = ry + 0.052f - 0.002f;
				float num46 = num26 + rw - 0.012f;
				for (int num47 = 0; num47 < list5.Count; num47++)
				{
					string text15 = list5[num47];
					float num48 = Theme.MixedWidth(text15, 0.17f, 0.0222f) + 0.014f;
					if (num44 + num48 > num46)
					{
						if (num47 < list5.Count)
						{
							UiDraw.Text($"+{list5.Count - num47}", num44, num45 + 0.002f, 0.17f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
						}
						break;
					}
					num44 += Theme.Tag(text15, num44, num45, EffectColor(text15)) + 0.005f;
				}
			}
			ry += num42 + 0.008f;
		}
		Theme.ScrollBar(num26 + rw + 0.004f, num41, Math.Max(0.02f, ry - num41 - 0.008f), _peopleStart, num40, worldEvent.People.Count);
		static float CardH(WorldPart wp)
		{
			return 0.052f + (((wp.Effects?.Count ?? 0) > 0) ? 0.024f : 0f) + 0.008f;
		}
		void Centre(string s, float scale, (int r, int g, int b) c, bool title = false)
		{
			float num49 = (title ? Theme.CapsWidth(s, scale) : Theme.MixedWidth(s, scale, 0.0222f));
			if (title)
			{
				UiDraw.TextFont(s, UiDraw.TitleFont, mx - num49 / 2f, ry, scale, c.r, c.g, c.b);
			}
			else
			{
				UiDraw.Text(s, mx - num49 / 2f, ry, scale, c.r, c.g, c.b);
			}
		}
		static string Short(Gang g)
		{
			if (!g.Name.StartsWith("The "))
			{
				return g.Name;
			}
			return g.Name.Substring(4);
		}
	}

	private static List<string> WrapBody(string s, float scale, float width)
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

	private static List<string> Wrap(string s, float scale, float width)
	{
		return WrapBody(Loc.Show(s), scale, width);
	}

	private string MainFooter(bool list)
	{
		string text = (_mod.Config.RandomAmbushes ? "On" : "Off");
		_ = NemesisSettings.MessageLevelShort[_mod.Config.MessageLevel];
		_ = NemesisMod.NameCardModes[_mod.Config.NameCards];
		string text2 = Theme.Hints(("X", NemesisMod.YouShort)) + (_mod.DebugOn ? ("     Y  Ambushes: " + text) : "");
		string text3 = Theme.Hints(("A", NemesisMod.YouShort)) + (_mod.DebugOn ? ("     P  Promote     R  Ambushes: " + text) : "");
		string what = (_listAll ? Loc.T("menu.show_everyone", "Everyone") : Loc.T("menu.show_nemeses", "Nemeses"));
		string what2 = Loc.Lines("menu.sorts", ListSorts)[_listSort];
		string text4 = (_mod.DebugOn ? "" : Theme.Hints(("Y", Theme.HintGuide)));
		if (UsingPad)
		{
			if (!list)
			{
				return Theme.Hints(("D-pad", Theme.HintNavigate), ("A", Theme.HintDetails), ("Start", Theme.HintSettings)) + "     " + text2 + "     " + text4 + "     " + Theme.Hints(("LT/RT", Theme.HintZoom), ("B", Theme.HintClose));
			}
			return Theme.Hints(("D-pad", Theme.HintNavigate), ("LS", Theme.HintTop), ("A", Theme.HintDetails), ("Start", Theme.HintSettings), ("LT/RT", Theme.HintShow(what)), ("DLeft/DRight", Theme.HintSort(what2))) + "     " + text2 + "     " + text4 + "     B  " + Theme.HintClose;
		}
		if (!list)
		{
			return Theme.Hints(("Arrows", Theme.HintNavigate), ("Enter", Theme.HintDetails), ("O", Theme.HintSettings)) + "     " + text3 + "     " + Theme.Hints(("G", Theme.HintGuide), ("+/-", Theme.HintZoom), ("Z", Theme.HintFit), ("Backspace", Theme.HintClose));
		}
		return Theme.Hints(("Up/Down", Theme.HintNavigate), ("Ctrl+Up", Theme.HintTop), ("Enter", Theme.HintDetails), ("O", Theme.HintSettings), ("F", Theme.HintShow(what)), ("S", Theme.HintSort(what2))) + "     " + text3 + "     " + Theme.Hints(("G", Theme.HintGuide), ("Backspace", Theme.HintClose));
	}

	private static void DrawFooter(float y, string help)
	{
		Theme.Footer(y, help);
	}

	private float DrawStory(NemesisRecord n, float rx, float colW, float y, float bottom, (int r, int g, int b) acc)
	{
		int unknown;
		List<NemesisMod.StoryLine> list = _mod.ThreadStory(n, out unknown);
		bool female = Models.Female(n.ModelHash);
		float num = rx + colW;
		Theme.Section(Loc.G("story.his_story", female, "HIS STORY", "HER STORY"), rx, y, num, acc);
		y += 0.032f;
		if (list.Count == 0)
		{
			foreach (string item in WrapFit((unknown > 0) ? Loc.G("story.more_than_you_know", female, "There's more to him than you know. Ask him what he's mixed up in, or ask his kin.", "There's more to her than you know. Ask her what she's mixed up in, or ask her kin.") : Loc.G("story.nothing_yet", female, "Nothing you know of. What happens to him, and what he does about it, is written here as you learn it.", "Nothing you know of. What happens to her, and what she does about it, is written here as you learn it."), 0.21f, colW - 0.014f, 3))
			{
				UiDraw.Text(item, rx + 0.006f, y, 0.21f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				y += 0.022f;
			}
			_storyTotal = 0;
			return y;
		}
		_storyTotal = list.Count;
		_storyScroll = Math.Max(0, Math.Min(_storyScroll, list.Count - 1));
		float num2 = y;
		float num3 = 0.07f;
		int num4 = 0;
		for (int i = _storyScroll; i < list.Count; i++)
		{
			NemesisMod.StoryLine storyLine = list[i];
			if (UiDraw.TextSlotsLeft < 14)
			{
				break;
			}
			if (storyLine.Head)
			{
				float num5 = y + ((i > _storyScroll) ? 0.01f : 0f);
				if (num5 + 0.03f > bottom)
				{
					break;
				}
				string text = storyLine.Chip ?? "";
				float num6 = Theme.CapsWidth(text, 0.19f) + 0.014f;
				UiDraw.TextFont(FitText(storyLine.Text.ToUpperInvariant(), 0.22f, colW - num6 - 0.024f, name: true), UiDraw.TitleFont, rx + 0.006f, num5, 0.22f, storyLine.Color.r, storyLine.Color.g, storyLine.Color.b);
				if (text != "")
				{
					Theme.Chip(text, num - num6 - 0.004f, num5 - 0.002f, storyLine.ChipColor, storyLine.Chip == "OPEN");
				}
				y = num5 + 0.03f;
				num4++;
				continue;
			}
			float num7 = (storyLine.Small ? 0.19f : 0.215f);
			float num8 = num7 * 0.075f + 0.003f;
			float num9 = rx + 0.01f + (float)storyLine.Indent * 0.016f;
			float num10 = ((storyLine.When != null) ? (num9 + num3) : num9);
			List<string> list2 = WrapFit(storyLine.Text ?? "", num7, num - num10 - 0.006f, storyLine.Small ? 1 : 2);
			float num11 = (float)list2.Count * num8 + 0.004f;
			if (y + num11 > bottom)
			{
				break;
			}
			(int, int, int) tuple = (storyLine.Faint ? Theme.Faint : storyLine.Color);
			if (storyLine.Indent > 0 && !storyLine.Small)
			{
				UiDraw.Rect(num9 - 0.008f, y + 0.003f, 0.0010416667f, num11 - 0.006f, ThreadBar.r, ThreadBar.g, ThreadBar.b, 200);
			}
			if (storyLine.When != null)
			{
				UiDraw.Text(storyLine.When, num9, y, Math.Min(num7, 0.2f), Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			}
			for (int j = 0; j < list2.Count; j++)
			{
				UiDraw.Text(list2[j], num10, y + (float)j * num8, num7, tuple.Item1, tuple.Item2, tuple.Item3);
			}
			y += num11;
			num4++;
		}
		Theme.ScrollBar(num + 0.004f, num2, Math.Max(0.03f, y - num2), _storyScroll, Math.Max(1, num4), list.Count);
		if (unknown > 0 && !_mod.DebugOn && y + 0.024f < bottom && UiDraw.TextSlotsLeft >= 6)
		{
			UiDraw.Text((unknown == 1) ? Loc.G("story.one_more_unknown", female, "... and something else in his life you don't know of", "... and something else in her life you don't know of") : Loc.G("story.more_unknown", female, "... and {n} more things in his life you don't know of", "... and {n} more things in her life you don't know of", ("n", unknown), ("@n", unknown)), rx + 0.006f, y + 0.006f, 0.2f, Theme.Faint.r, Theme.Faint.g, Theme.Faint.b);
		}
		return y;
	}

	private (string text, (int r, int g, int b) c) WarVerdict(WarRecord w, bool live, Gang a, Gang b, District d)
	{
		if (live)
		{
			int num = ((d != null) ? _mod.HoldOf(d, w.A) : w.HoldA0) - w.HoldA0;
			int num2 = ((d != null) ? _mod.HoldOf(d, w.B) : w.HoldB0) - w.HoldB0;
			if (num - num2 >= 3)
			{
				return (text: Loc.T("wars.ongoing_ahead", "ONGOING  -  {gang} AHEAD", ("gang", Up(a))), c: a.Accent);
			}
			if (num2 - num >= 3)
			{
				return (text: Loc.T("wars.ongoing_ahead", "ONGOING  -  {gang} AHEAD", ("gang", Up(b))), c: b.Accent);
			}
			return (text: Loc.T("wars.ongoing_even", "ONGOING  -  NEITHER SIDE AHEAD"), c: Theme.Dim);
		}
		switch (w.Result)
		{
		case "met":
			return (text: Loc.T("wars.won_by", "WON BY {gang}", ("gang", Up(a))), c: a.Accent);
		case "defended":
			return (text: Loc.T("wars.won_held", "WON BY {gang}  -  THEY HELD", ("gang", Up(b))), c: b.Accent);
		case "gave up":
			return (text: Loc.T("wars.won_gave_up", "WON BY {gang}  -  THE ATTACKERS GAVE UP", ("gang", Up(b))), c: b.Accent);
		case "broken":
			return (text: Loc.T("wars.won_broken", "WON BY {winner}  -  {loser} RAN OUT OF MEN", ("winner", Up(a)), ("loser", Up(b))), c: a.Accent);
		case "merged":
			return (text: Loc.T("wars.merged", "NO WINNER  -  JOINED THEIR OTHER WAR"), c: Theme.Dim);
		case "spent":
			return (text: Loc.T("wars.won_spent", "WON BY {gang}  -  THE ATTACKERS RAN OUT OF MEN", ("gang", Up(b))), c: b.Accent);
		case "peace":
			return (text: Loc.T("wars.peace", "NO WINNER  -  PEACE WAS MADE"), c: Theme.Dim);
		case "moot":
			return (text: Loc.T("wars.moot", "NO WINNER  -  NOTHING LEFT TO FIGHT FOR"), c: Theme.Dim);
		default:
			if (_mod.IsDestroyed(b) && !_mod.IsDestroyed(a))
			{
				return (text: Loc.T("wars.won_finished", "WON BY {winner}  -  {loser} ARE FINISHED", ("winner", Up(a)), ("loser", Up(b))), c: a.Accent);
			}
			if (_mod.IsDestroyed(a) && !_mod.IsDestroyed(b))
			{
				return (text: Loc.T("wars.won_finished", "WON BY {winner}  -  {loser} ARE FINISHED", ("winner", Up(b)), ("loser", Up(a))), c: b.Accent);
			}
			if (w.EndHoldA >= 0 && w.EndHoldB >= 0)
			{
				int num = w.EndHoldA - w.HoldA0;
				int num2 = w.EndHoldB - w.HoldB0;
				if (num - num2 >= 3)
				{
					return (text: Loc.T("wars.came_out_ahead", "{gang} CAME OUT AHEAD", ("gang", Up(a))), c: a.Accent);
				}
				if (num2 - num >= 3)
				{
					return (text: Loc.T("wars.came_out_ahead", "{gang} CAME OUT AHEAD", ("gang", Up(b))), c: b.Accent);
				}
			}
			return (text: Loc.T("wars.no_clear_winner", "NO CLEAR WINNER"), c: Theme.Dim);
		}
		static string Up(Gang g)
		{
			if (!(Loc.Code == "en"))
			{
				return Loc.Upper(NemesisMod.BareName(g));
			}
			return UiDraw.TheFix("the " + g.Name).ToUpperInvariant();
		}
	}

	private int DispOf(int f)
	{
		if (f != WarsFilter)
		{
			if (f != 0)
			{
				return f + 1;
			}
			return 0;
		}
		return 1;
	}

	private int FilterOf(int d)
	{
		return d switch
		{
			1 => WarsFilter, 
			0 => 0, 
			_ => d - 1, 
		};
	}

	private bool HandleWarsKey(Keys key)
	{
		int num = Math.Max(1, _mod.WarList().Count);
		switch (key)
		{
		case Keys.Up:
			_warSel = (_warSel - 1 + num) % num;
			return true;
		case Keys.Down:
			_warSel = (_warSel + 1) % num;
			return true;
		case Keys.Prior:
		case Keys.Subtract:
		case Keys.OemMinus:
			_warEvScroll = Math.Max(0, _warEvScroll - 3);
			return true;
		case Keys.Next:
		case Keys.Add:
		case Keys.Oemplus:
			_warEvScroll = Math.Min(Math.Max(0, _warEvCount - 1), _warEvScroll + 3);
			return true;
		case Keys.Return:
		case Keys.Left:
		case Keys.Right:
		case Keys.M:
		case Keys.P:
			return true;
		default:
			return false;
		}
	}

	private void DrawWarsPage(float bodyTop)
	{
		List<(WarRecord, bool)> list = _mod.WarList();
		float num = 0.084f;
		float num2 = 0.3f;
		float num3 = bodyTop + 0.014f;
		float bottom = 0.854f;
		if (list.Count == 0)
		{
			UiDraw.Text(Loc.T("wars.no_wars_not_yet_when", "No wars - not yet. When two outfits that hate each other share ground, one may come for the other."), num + 0.006f, num3 + 0.006f, 0.23f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			return;
		}
		_warSel = Math.Max(0, Math.Min(_warSel, list.Count - 1));
		if (_warEvFor != _warSel)
		{
			_warEvFor = _warSel;
			_warEvScroll = 0;
		}
		UiMouse.WheelHandler = delegate(int d)
		{
			UiMouse.Send((d > 0) ? Keys.Prior : Keys.Next);
		};
		int num4 = Math.Max(4, Math.Min((int)((bottom - num3) / 0.052f), (UiDraw.TextSlotsLeft - 150) / 4));
		int num5 = Math.Max(0, Math.Min(_warSel - num4 / 2, list.Count - num4));
		Theme.ScrollBar(num + num2 + 0.004f, num3, (float)Math.Min(num4, list.Count) * 0.052f, num5, num4, list.Count);
		for (int i = num5; i < list.Count && i < num5 + num4; i++)
		{
			(WarRecord, bool) tuple = list[i];
			WarRecord item = tuple.Item1;
			bool item2 = tuple.Item2;
			Gang g = Gangs.ById(item.A);
			Gang g2 = Gangs.ById(item.B);
			District district = _mod.DistrictByKey(item.District);
			float num6 = num3 + (float)(i - num5) * 0.052f;
			bool num7 = i == _warSel;
			int wi = i;
			UiMouse.Region(num - 0.0031250003f, num6, num2 + 0.0031250003f, 0.048f, delegate
			{
				if (_warSel == wi)
				{
					return false;
				}
				_warSel = wi;
				return true;
			}, delegate
			{
			});
			(int, int, int) tuple2 = (item2 ? NemesisMod.HeatColor(item.Heat) : Theme.Faint);
			if (num7)
			{
				Theme.SelectFill(num - 0.0031250003f, num6, num2 + 0.0031250003f, 0.048f);
			}
			UiDraw.Rect(num, num6, 0.0015625001f, 0.048f, tuple2.Item1, tuple2.Item2, tuple2.Item3, 255);
			if (num7)
			{
				Theme.RedFrame(num - 0.0031250003f, num6, num2 + 0.0031250003f, 0.048f);
			}
			(int, int, int) tuple3 = (num7 ? Theme.SelectedText : (item2 ? Theme.Text : Theme.Dim));
			UiDraw.TextFont(FitTitle(Loc.Upper(_mod.WarName(item)), 0.24f, num2 - 0.024f), UiDraw.TitleFont, num + 0.012f, num6 + 0.005f, 0.24f, tuple3.Item1, tuple3.Item2, tuple3.Item3);
			UiDraw.Text(FitText(Loc.T("wars.sides", "{where}  -  {a} vs {b}  -  {when}", ("where", district?.Name ?? item.District), ("a", Short(g)), ("b", Short(g2)), ("when", item2 ? Loc.T("wars.day_n", "Day {n}", ("n", _mod.WarDay(item))) : Loc.T("wars.over", "Over"))), 0.2f, num2 - 0.024f, name: false), num + 0.012f, num6 + 0.028f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		(WarRecord, bool) tuple4 = list[_warSel];
		WarRecord item3 = tuple4.Item1;
		bool item4 = tuple4.Item2;
		Gang gang = Gangs.ById(item3.A);
		Gang gang2 = Gangs.ById(item3.B);
		District district2 = _mod.DistrictByKey(item3.District);
		if (gang == null || gang2 == null)
		{
			return;
		}
		float num8 = 0.415f;
		float num9 = 0.5f;
		float ry = num3 + 0.01f;
		float mx = num8 + num9 / 2f;
		string s2 = Loc.Upper(_mod.WarName(item3));
		float num10 = 0.38f;
		while (Theme.CapsWidth(s2, num10) > num9 * 0.95f && num10 > 0.28f)
		{
			num10 -= 0.01f;
		}
		Centre(s2, num10, Theme.Title, title: true);
		ry += num10 * 0.075f + 0.01f;
		var (s3, c2) = WarVerdict(item3, item4, gang, gang2, district2);
		Centre(s3, 0.3f, c2, title: true);
		ry += 0.032f;
		long n = Math.Max(1L, (((item3.EndMin > 0) ? item3.EndMin : _mod.GameMinutesNow()) - item3.StartMin) / 1440 + (item4 ? 1 : 0));
		DateTime dateTime = GameDate.FromMinutes(item3.EndMin);
		string s4 = (item4 ? Loc.T("wars.status_live", "{where}  -  Day {day}, since {since}", ("where", district2?.Name ?? item3.District), ("day", _mod.WarDay(item3)), ("since", NemesisMod.WarSinceShown(item3))) : Loc.N("wars.status_over", n, "{where}  -  over {date} after {n} day", "{where}  -  over {date} after {n} days", ("where", district2?.Name ?? item3.District), ("date", Loc.DayMonth(dateTime.Month, dateTime.Day))));
		Centre(FitText(s4, 0.24f, num9 * 0.95f, name: false), 0.24f, Theme.Dim);
		ry += 0.028f;
		if (!item4 && !string.IsNullOrEmpty(item3.EndHow))
		{
			Centre(FitText(Cap(item3.EndHow), 0.22f, num9 * 0.95f, name: false), 0.22f, Theme.Text);
			ry += 0.026f;
		}
		if (!string.IsNullOrEmpty(item3.Cause))
		{
			Centre(FitText(Loc.T("wars.why", "Why: {cause}", ("cause", Cap(item3.Cause))), 0.21f, num9 * 0.95f, name: false), 0.21f, Theme.Faint);
			ry += 0.026f;
		}
		ry += 0.006f;
		Rule(num8, ry, num9);
		ry += 0.012f;
		float num11 = 0.02f;
		float half = (num9 - num11) / 2f;
		float num12 = ry;
		float num13 = ry;
		int num14 = ((district2 != null) ? _mod.HoldOf(district2, item3.A) : item3.HoldA0);
		int num15 = ((district2 != null) ? _mod.HoldOf(district2, item3.B) : item3.HoldB0);
		float x2;
		float y2;
		for (int j = 0; j < 2; j++)
		{
			Gang gang3 = ((j == 0) ? gang : gang2);
			int num16 = ((j == 0) ? num14 : num15);
			int num17 = ((j == 0) ? item3.HoldA0 : item3.HoldB0);
			x2 = num8 + (float)j * (half + num11);
			y2 = num12;
			UiDraw.Rect(x2, y2, half, 0.0027777776f, gang3.Accent.r, gang3.Accent.g, gang3.Accent.b, 255);
			y2 += 0.008f;
			UiDraw.TextFont(FitTitle(gang3.Name.ToUpperInvariant(), 0.27f, half - 0.09f), UiDraw.TitleFont, x2 + 0.002f, y2, 0.27f, gang3.Accent.r, gang3.Accent.g, gang3.Accent.b);
			string text = ((j == 0) ? Loc.T("wars.attacking", "ATTACKING") : Loc.T("wars.defending", "DEFENDING"));
			UiDraw.TextFont(text, UiDraw.TitleFont, x2 + half - Theme.CapsWidth(text, 0.19f) - 0.002f, y2 + 0.004f, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			y2 += 0.028f;
			if (item4)
			{
				Field(Loc.T("wars.leader", "LEADER"), _mod.WarLeader(gang3, shown: true), Theme.Text);
				Field(Loc.T("wars.aim", "AIM"), _mod.WarAim(gang3, shown: true), Theme.Text);
				Field(Loc.T("wars.purse", "PURSE"), _mod.WarPurse(gang3, shown: true), (r: 212, g: 176, b: 96));
				Field(Loc.T("wars.costs", "COSTS"), _mod.WarCosts(gang3), Theme.Dim);
				Field(Loc.T("wars.men", "MEN"), Loc.T("wars.men_of", "{men} of {start}  -  {strength}", ("men", _mod.MenOf(gang3)), ("start", _mod.MenStart(gang3)), ("strength", _mod.StrengthTextOf(gang3))), (_mod.Strength(gang3) < 30) ? Theme.Warn : Theme.Text);
			}
			else
			{
				Field(Loc.T("wars.leader", "LEADER"), (j == 0) ? item3.EndLeaderA : item3.EndLeaderB, Theme.Text);
				Field(Loc.T("wars.aim", "AIM"), (j == 0) ? item3.EndAimA : item3.EndAimB, Theme.Text);
				Field(Loc.T("wars.purse", "PURSE"), ((j == 0) ? item3.EndPurseA : item3.EndPurseB) ?? Loc.T("wars.not_recorded", "not recorded"), (r: 212, g: 176, b: 96));
				Field(Loc.T("wars.men", "MEN"), ((j == 0) ? item3.EndMenA : item3.EndMenB) ?? Loc.T("wars.not_recorded", "not recorded"), Theme.Text);
			}
			UiDraw.TextFont(Loc.T("wars.ground", "GROUND"), UiDraw.TitleFont, x2 + 0.002f, y2, 0.18f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			float num18 = x2 + 0.06f;
			float num19 = half - 0.064f;
			float num20 = y2 + 0.008f;
			UiDraw.Rect(num18, num20, num19, 0.006f, 40, 38, 35, 230);
			UiDraw.Rect(num18, num20, num19 * Math.Max(0.01f, Math.Min(1f, (float)num16 / 60f)), 0.006f, gang3.Accent.r, gang3.Accent.g, gang3.Accent.b, 255);
			UiDraw.Rect(num18 + num19 * Math.Min(1f, (float)num17 / 60f), num20 - 0.004f, 0.0010416667f, 0.014f, 230, 226, 216, 200);
			y2 += 0.024f;
			num13 = Math.Max(num13, y2);
		}
		ry = num13 + 0.006f;
		Rule(num8, ry, num9);
		ry += 0.012f;
		float lx2 = num8;
		float cwid = half;
		float num21 = num8 + half + num11;
		float ly = ry;
		float ry2 = ry;
		List<(WorldEvent, int)> list2 = _mod.WarFights(item3);
		List<(string, Gang, string, string)> list3 = _mod.WarNamedDead(item3);
		int num22 = 6 + Math.Min(list3.Count, 4) * 4;
		if (RoomR(0.05f, 20))
		{
			Theme.Section(Loc.T("wars.fights", "FIGHTS ({n})", ("n", list2.Count)), num21, ry2, num21 + cwid);
			ry2 += 0.028f;
			_warEvCount = list2.Count;
			_warEvScroll = Math.Max(0, Math.Min(_warEvScroll, Math.Max(0, list2.Count - 1)));
			float num23 = ry2;
			float num24 = (bottom - ry2) * 0.55f;
			int num25 = 0;
			for (int k = _warEvScroll; k < list2.Count; k++)
			{
				if (ry2 - num23 + 0.04f > num24)
				{
					break;
				}
				if (!RoomR(0.04f, 66 + num22))
				{
					break;
				}
				(WorldEvent, int) tuple6 = list2[k];
				WorldEvent item5 = tuple6.Item1;
				int item6 = tuple6.Item2;
				(int, int, int) tuple7 = NemesisMod.KindColor(item5.Kind);
				UiDraw.Rect(num21, ry2 + 0.003f, 0.0010416667f, 0.032f, tuple7.Item1, tuple7.Item2, tuple7.Item3, 255);
				DateTime dateTime2 = GameDate.FromMinutes(item5.GameMin);
				UiDraw.Text(Loc.DayMonth(dateTime2.Month, dateTime2.Day) + "  " + Loc.Clock(dateTime2.Hour, dateTime2.Minute), num21 + 0.008f, ry2, 0.18f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				string s5 = ((item6 == 0) ? Loc.T("wars.no_dead", "no dead") : Loc.N("wars.n_dead", item6, "{n} dead", "{n} dead"));
				(int, int, int) tuple8 = ((item6 == 0) ? Theme.Dim : Theme.Blood);
				UiDraw.TextFont(Loc.Upper(s5), UiDraw.TitleFont, num21 + cwid - Theme.CapsWidth(Loc.Upper(s5), 0.18f) - 0.004f, ry2, 0.18f, tuple8.Item1, tuple8.Item2, tuple8.Item3);
				UiDraw.Text(FitText(item5.Title ?? "", 0.2f, cwid - 0.014f, name: false), num21 + 0.008f, ry2 + 0.017f, 0.2f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
				ry2 += 0.04f;
				num25++;
			}
			if (list2.Count == 0)
			{
				UiDraw.Text(Loc.T("wars.no_fights_yet", "No fights yet."), num21 + 0.008f, ry2, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				ry2 += 0.024f;
			}
			if (num25 > 0 && num25 < list2.Count)
			{
				Theme.ScrollBar(num21 + cwid - 0.002f, num23, (float)num25 * 0.04f, _warEvScroll, num25, list2.Count);
			}
			ry2 += 0.008f;
		}
		if (RoomR(0.05f, 70))
		{
			List<(string, Gang, string, string)> list4 = list3;
			Theme.Section(Loc.T("wars.named_men_dead", "NAMED MEN DEAD ({dead})", ("dead", list4.Count)), num21, ry2, num21 + cwid);
			ry2 += 0.028f;
			int num26 = 0;
			foreach (var (text2, gang4, text3, text4) in list4)
			{
				if (!RoomR(0.024f, 66))
				{
					break;
				}
				(int, int, int) tuple10 = gang4?.Accent ?? Theme.Dim;
				UiDraw.Rect(num21, ry2 + 0.005f, 0.0026041667f, 0.0046296297f, tuple10.Item1, tuple10.Item2, tuple10.Item3, 255);
				UiDraw.Text(FitText(text2 + (string.IsNullOrEmpty(text3) ? "" : ("  -  " + text3)), 0.2f, cwid - 0.07f, name: false), num21 + 0.01f, ry2, 0.2f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
				UiDraw.Text(text4, num21 + cwid - Theme.MixedWidth(text4, 0.18f, 0.0222f) - 0.004f, ry2 + 0.001f, 0.18f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				ry2 += 0.024f;
				num26++;
			}
			if (list4.Count == 0)
			{
				UiDraw.Text(Loc.T("wars.none_yet", "None yet."), num21 + 0.008f, ry2, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				ry2 += 0.024f;
			}
			else if (num26 < list4.Count && RoomR(0.022f, 4))
			{
				UiDraw.Text(Loc.T("wars.and_more", "and {n} more", ("n", list4.Count - num26)), num21 + 0.01f, ry2, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				ry2 += 0.022f;
			}
		}
		if (item4 && RoomL(0.05f))
		{
			Theme.Section(Loc.T("wars.the_front", "THE FRONT"), lx2, ly, lx2 + cwid);
			ly += 0.028f;
			(int, int, int) tuple11 = NemesisMod.HeatColor(item3.Heat);
			UiDraw.TextFont(Loc.Upper(NemesisMod.HeatWord(item3.Heat)), UiDraw.TitleFont, lx2 + 0.004f, ly, 0.22f, tuple11.Item1, tuple11.Item2, tuple11.Item3);
			if (_mod.DebugOn)
			{
				UiDraw.Text($"{item3.Heat}", lx2 + cwid - 0.024f, ly, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			}
			float x3 = lx2 + 0.115f;
			float num27 = cwid - 0.145f;
			float y3 = ly + 0.009f;
			UiDraw.Rect(x3, y3, num27, 0.006f, 40, 38, 35, 230);
			UiDraw.Rect(x3, y3, num27 * Math.Max(0.02f, (float)item3.Heat / 100f), 0.006f, tuple11.Item1, tuple11.Item2, tuple11.Item3, 255);
			ly += 0.028f;
			int num28 = _mod.WarCampsTaken(item3);
			LeftLine(Loc.N("wars.n_fights", list2.Count, "{n} fight", "{n} fights") + ", " + Loc.N("wars.n_named_dead", list3.Count, "{n} named man dead", "{n} named men dead") + ((num28 > 0) ? (", " + Loc.N("wars.n_camps_overrun", num28, "{n} camp overrun", "{n} camps overrun")) : ""), 0.2f, Theme.Dim);
			ly += 0.008f;
		}
		if (RoomL(0.05f))
		{
			Theme.Section(Loc.T("wars.what_they_want", "WHAT THE {gang} WANT", ("gang", Short(gang).ToUpperInvariant())), lx2, ly, lx2 + cwid);
			ly += 0.028f;
			LeftLine(Cap(item3.GoalText ?? Loc.T("wars.nobodys_said", "nobody's said")), 0.21f, Theme.Text);
			HashSet<string> seenAims = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { (item3.GoalText ?? "").Trim() };
			foreach (string item7 in (from l in (item3.GoalLog ?? new List<string>()).AsEnumerable().Reverse()
				where seenAims.Add(AimOf(l))
				select l).Take(2))
			{
				LeftLine(Loc.T("wars.before", "before - {what}", ("what", item7)), 0.19f, Theme.Faint, 0.02f);
			}
			ly += 0.008f;
		}
		string text5 = _mod.WarDefenders(item3);
		if (text5 != null && RoomL(0.05f))
		{
			Theme.Section(Loc.T("wars.the_gang", "THE {gang}", ("gang", Short(gang2).ToUpperInvariant())), lx2, ly, lx2 + cwid);
			ly += 0.028f;
			LeftLine(text5, 0.21f, Theme.Text);
			ly += 0.008f;
		}
		string text6 = (item4 ? _mod.WarOutlook(item3) : null);
		if (text6 != null && RoomL(0.05f))
		{
			Theme.Section(Loc.T("wars.outlook", "OUTLOOK"), lx2, ly, lx2 + cwid);
			ly += 0.028f;
			LeftLine(text6, 0.21f, Theme.Text);
			ly += 0.008f;
		}
		if (RoomL(0.05f))
		{
			Theme.Section(Loc.T("wars.your_part", "YOUR PART"), lx2, ly, lx2 + cwid);
			ly += 0.028f;
			string t2 = ((item3.YouKilledA + item3.YouKilledB == 0) ? Loc.T("wars.kept_out", "You've kept out of it.") : ((item3.OfficersA + item3.OfficersB > 0) ? Loc.T("wars.you_killed_officers", "You've killed {a} of the {gangA} and {b} of the {gangB} - {officers} of them senior officers.", ("a", item3.YouKilledA), ("gangA", Short(gang)), ("b", item3.YouKilledB), ("gangB", Short(gang2)), ("officers", item3.OfficersA + item3.OfficersB)) : Loc.T("wars.you_killed", "You've killed {a} of the {gangA} and {b} of the {gangB}.", ("a", item3.YouKilledA), ("gangA", Short(gang)), ("b", item3.YouKilledB), ("gangB", Short(gang2)))));
			LeftLine(t2, 0.21f, Theme.Text);
			if (item3.FavourSaid)
			{
				Gang g3 = ((item3.YouKilledA > item3.YouKilledB) ? gang2 : gang);
				LeftLine(Loc.T("wars.helped", "The {gang} know you've been helping them.", ("gang", Short(g3))), 0.2f, Theme.Good);
			}
		}
		static string AimOf(string l)
		{
			int num29 = l.IndexOf(": ");
			string text7 = ((num29 >= 0) ? l.Substring(num29 + 2) : l);
			int num30 = text7.LastIndexOf(" (");
			return ((num30 > 0) ? text7.Substring(0, num30) : text7).Trim();
		}
		void Centre(string s, float sc, (int r, int g, int b) c, bool title = false)
		{
			float num31 = (title ? Theme.CapsWidth(s, sc) : Theme.MixedWidth(s, sc, 0.0222f));
			if (title)
			{
				UiDraw.TextFont(s, UiDraw.TitleFont, mx - num31 / 2f, ry, sc, c.r, c.g, c.b);
			}
			else
			{
				UiDraw.Text(s, mx - num31 / 2f, ry, sc, c.r, c.g, c.b);
			}
		}
		void Field(string label, string value, (int r, int g, int b) c)
		{
			if (value != null)
			{
				UiDraw.TextFont(label, UiDraw.TitleFont, x2 + 0.002f, y2 + 0.001f, 0.18f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				UiDraw.Text(FitText(value, 0.2f, half - 0.064f, name: false), x2 + 0.06f, y2, 0.2f, c.r, c.g, c.b);
				y2 += 0.022f;
			}
		}
		void LeftLine(string t, float sc, (int r, int g, int b) c, float step = 0.022f)
		{
			foreach (string item8 in WrapBody(t, sc, cwid - 0.006f).Take(3))
			{
				if (!RoomL(step, 6))
				{
					break;
				}
				UiDraw.Text(item8, lx2 + 0.004f, ly, sc, c.r, c.g, c.b);
				ly += step;
			}
		}
		bool RoomL(float need, int slots = 12)
		{
			if (ly + need <= bottom)
			{
				return UiDraw.TextSlotsLeft >= slots;
			}
			return false;
		}
		bool RoomR(float need, int slots = 12)
		{
			if (ry2 + need <= bottom)
			{
				return UiDraw.TextSlotsLeft >= slots;
			}
			return false;
		}
		static void Rule(float x, float y, float w, int alpha = 120)
		{
			UiDraw.Rect(x, y, w, 0.0009259259f, Theme.Rule.r, Theme.Rule.g, Theme.Rule.b, alpha);
		}
	}

	private static string Short(Gang g)
	{
		if (g != null)
		{
			if (!g.Name.StartsWith("The "))
			{
				return g.Name;
			}
			return g.Name.Substring(4);
		}
		return "?";
	}

	private static string Cap(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1) + (s.EndsWith(".") ? "" : ".");
		}
		return s;
	}

	internal List<HistoryEntry> DetailLines__orig(NemesisRecord n, out int pastCount, out int hidden)
	{
		bool fem = Models.Female(n.ModelHash);
		List<HistoryEntry> list = (from h in (n.History ?? new List<HistoryEntry>()).Where((HistoryEntry h) => _mod.DebugOn || ((!n.PresumedDead) ? (!h.Cover) : (!h.Secret))).Reverse()
			select new HistoryEntry
			{
				When = h.When,
				Text = Laid(h.Text),
				Color = h.Color
			}).ToList();
		if (n.Person && n.PersonAcq != null)
		{
			list.AddRange(from h in _mod.PersonHistory(n.PersonAcq)
				select (!fem) ? h : new HistoryEntry
				{
					When = h.When,
					Text = Pron.Her(h.Text, female: true),
					Color = h.Color
				});
		}
		List<PastEntry> source = (from e in (n.Past ?? new List<PastEntry>()).Where(NemesisMod.PastShown)
			orderby e.Year descending, e.Month descending
			select e).ToList();
		hidden = source.Count((PastEntry e) => !Learned(e));
		List<PastEntry> list2 = source.Where((PastEntry e) => _mod.DebugOn || Learned(e)).ToList();
		pastCount = list2.Count;
		foreach (PastEntry item in list2)
		{
			list.Add(new HistoryEntry
			{
				When = item.WhenText,
				Text = Pron.Her(((!Learned(item)) ? "* " : "") + item.Text, fem),
				Color = Backstory.KindColor(item.Kind)
			});
		}
		return list;
		string Laid(string t)
		{
			t = (fem ? Pron.Her(t, female: true) : t);
			if (!Loc.ShowsEnglish)
			{
				return HistoryFormat.Separate(Loc.Show(t));
			}
			return HistoryFormat.Lay(t, fem);
		}
		bool Learned(PastEntry e)
		{
			if (!e.Known && (!e.Public || !n.TemperKnown))
			{
				return _mod.LifeStoriesAll;
			}
			return true;
		}
	}
}

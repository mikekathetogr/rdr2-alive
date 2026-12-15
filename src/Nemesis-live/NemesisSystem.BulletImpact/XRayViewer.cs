using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace NemesisSystem.BulletImpact;

internal sealed class XRayViewer
{
	private sealed class Group
	{
		public string Key;

		public string Name;

		public string Sub;

		public string NemesisId;

		public string FollowerOf;

		public List<XRayEntry> Shots;

		public DateTime Last;
	}

	private const float FilterBarH = 0.04f;

	private const float BodyTop = 0.18299998f;

	private const float BodyBottom = 0.85999995f;

	private const float FooterY = 0.868f;

	private const float ListX = 0.07f;

	private const float ListW = 0.21f;

	private const float ViewX = 0.286f;

	private const float ViewW = 0.335f;

	private const float InfoX = 0.62700003f;

	private const float InfoW = 0.30299997f;

	private const float RowH = 0.034f;

	private readonly XRayLog _log;

	private readonly XRayRenderer _renderer = new XRayRenderer();

	private readonly Func<string, NemesisFate> _fateOf;

	private readonly Action<XRayQuality> _saveQuality;

	private readonly Action<int> _saveBudget;

	private bool _animals;

	private static readonly string[] FilterNames = new string[2] { "Humans", "Animals" };

	private string _groupKey;

	private int _shot = -1;

	private int _scroll;

	private bool _confirmClear;

	private string _builtFor;

	private XRayComposite _composite;

	private XRayQuality _quality;

	public static bool DebugOn;

	private int _rectLimit;

	public static float GlyphCost = 0.8f;

	public static Action<string> Diag;

	public static Func<string, (bool known, string side)> SideOf;

	private int _diagAt = -100000;

	private int _heldBudget;

	private string _diagFor;

	private bool _calibrating;

	private int _calRow;

	private int _calPage;

	private const int CalCols = 50;

	private const int CalRows = 40;

	private bool _dragOrbit;

	private List<Group> _groupsCache;

	private (bool animals, int count, int lastId) _groupsKey;

	private int _groupsAt;

	private const float ListHeadH = 0.032f;

	private const float CardH = 0.205f;

	private const float ListBottom = 0.64699996f;

	private float _lx;

	private float _ly;

	private const string CantStand = " - can't stand";

	private static readonly string[][] SpriteCandidates = new string[8][]
	{
		new string[2] { "generic_textures", "weapon_stats_bar" },
		new string[2] { "generic_textures", "menu_bar" },
		new string[2] { "generic_textures", "list_item_h_line_narrow" },
		new string[2] { "generic_textures", "divider_line" },
		new string[2] { "generic_textures", "selection_box_square" },
		new string[2] { "generic_textures", "translate_bg_1a" },
		new string[2] { "generic_textures", "inkroller_1a" },
		new string[2] { "feeds", "toast_bg" }
	};

	private float _fx;

	private float _fvx;

	private float _fy;

	internal static readonly (int, int, int) PunchColor = (175, 100, 215);

	internal static readonly (int, int, int) KickColor = (215, 140, 60);

	internal static readonly (int, int, int) GunColor = (100, 170, 235);

	internal static readonly (int, int, int) ChokeColor = (225, 75, 85);

	private XRayQuality Quality
	{
		get
		{
			if (!DebugOn)
			{
				return XRayQuality.Auto;
			}
			return _quality;
		}
	}

	public bool IsOpen { get; private set; }

	private float RowW => 0.27899998f;

	private static string XHumansAnimals => Loc.T("xray.hint.humans_animals", "Humans / Animals");

	private static string XProfile => Loc.T("xray.hint.their_page", "Their Page");

	private static string XRotate => Loc.T("xray.hint.rotate", "Rotate");

	private static string XSpin => Loc.T("xray.hint.spin", "Spin");

	private static string XReset => Loc.T("xray.hint.reset", "Reset");

	public event Action SwitchToHierarchy;

	public event Action<string, string, uint> OpenProfile;

	public XRayViewer(XRayLog log, XRayQuality quality, int rectBudget, Func<string, NemesisFate> fateOf, Action<int> saveBudget, Action<XRayQuality> saveQuality)
	{
		_saveBudget = saveBudget;
		_log = log;
		_quality = quality;
		_rectLimit = rectBudget;
		_fateOf = fateOf;
		_saveQuality = saveQuality;
	}

	public void Open(string nemesisId = null)
	{
		OutfitGang.PageOff();
		IsOpen = true;
		_confirmClear = false;
		_renderer.ReleaseAll();
		if (nemesisId != null && _animals)
		{
			SetFilter(animals: false);
		}
		List<Group> source = Groups();
		Group group = ((nemesisId != null) ? source.FirstOrDefault((Group x) => x.NemesisId == nemesisId) : null);
		if (group != null || _groupKey == null || source.All((Group x) => x.Key != _groupKey))
		{
			_groupKey = (group ?? source.FirstOrDefault())?.Key;
			_shot = -1;
			_renderer.ResetView();
		}
	}

	public void Close()
	{
		OutfitGang.PageOff();
		IsOpen = false;
		_renderer.ReleaseAll();
	}

	public List<(int entryId, string victim, int shots, bool animal, bool killed)> SearchRows()
	{
		List<(int, string, int, bool, bool)> list = new List<(int, string, int, bool, bool)>();
		bool[] array = new bool[2] { false, true };
		foreach (bool flag in array)
		{
			using List<Group>.Enumerator enumerator = Groups(flag).GetEnumerator();
			int id;
			string name;
			int count;
			int item;
			for (; enumerator.MoveNext(); list.Add((id, name, count, flag, (byte)item != 0)))
			{
				Group current = enumerator.Current;
				id = current.Shots[current.Shots.Count - 1].Id;
				name = current.Name;
				count = current.Shots.Count;
				if (current.Shots.Any((XRayEntry s) => s.Killed))
				{
					string text = ManStatus(current);
					if (text != null && text != "CHEATED DEATH")
					{
						item = ((text != "HUNTING YOU") ? 1 : 0);
						continue;
					}
				}
				item = 0;
			}
		}
		return list;
	}

	public void OpenAt(int entryId)
	{
		XRayEntry e = _log.Entries.FirstOrDefault((XRayEntry x) => x.Id == entryId);
		if (e != null)
		{
			SetFilter(e.Animal);
		}
		Open();
		if (e != null)
		{
			Group group = Groups().FirstOrDefault((Group x) => x.Shots.Contains(e));
			if (group != null)
			{
				_groupKey = group.Key;
				_shot = -1;
				_scroll = 0;
				_renderer.ResetView();
			}
		}
	}

	private List<Group> Groups(bool? animals = null)
	{
		bool flag = animals ?? _animals;
		(bool, int, int) groupsKey = (flag, _log.Entries.Count, (_log.Entries.Count > 0) ? _log.Entries[_log.Entries.Count - 1].Id : 0);
		if (_groupsCache != null && groupsKey.Equals(_groupsKey) && Environment.TickCount - _groupsAt < 250)
		{
			return _groupsCache;
		}
		_groupsKey = groupsKey;
		_groupsAt = Environment.TickCount;
		return _groupsCache = GroupsNow(flag);
	}

	private List<Group> GroupsNow(bool wantAnimals)
	{
		Dictionary<int, string> nemesisOfVictim = new Dictionary<int, string>();
		foreach (XRayEntry entry in _log.Entries)
		{
			if (entry.NemesisId != null && entry.VictimId > 0)
			{
				nemesisOfVictim[entry.VictimId] = entry.NemesisId;
			}
		}
		return (from g in _log.Entries.Where((XRayEntry e) => e.Animal == wantAnimals).GroupBy(KeyOf).Select(delegate(IGrouping<string, XRayEntry> g)
			{
				List<XRayEntry> list = g.OrderBy((XRayEntry e) => e.Time).ToList();
				XRayEntry xRayEntry = list[list.Count - 1];
				XRayEntry xRayEntry2 = list.LastOrDefault((XRayEntry s) => s.NemesisName != null);
				Group obj = new Group
				{
					Key = g.Key,
					Shots = list,
					Last = xRayEntry.Time,
					NemesisId = xRayEntry2?.NemesisId,
					FollowerOf = list.Select((XRayEntry s) => s.FollowerOf).FirstOrDefault((string f) => f != null),
					Name = (xRayEntry2?.NemesisName ?? ShownVictim(xRayEntry))
				};
				object sub;
				if (xRayEntry2 == null)
				{
					sub = xRayEntry.Location;
				}
				else
				{
					(bool, string)? tuple = SideOf?.Invoke(xRayEntry2.NemesisId);
					if (tuple.HasValue)
					{
						(bool, string) valueOrDefault = tuple.GetValueOrDefault();
						if (valueOrDefault.Item1)
						{
							sub = valueOrDefault.Item2 ?? Loc.T("xray.unaffiliated", "Unaffiliated");
							goto IL_019f;
						}
					}
					sub = Gangs.ShownFor(xRayEntry.VictimModel)?.Name ?? Loc.T("xray.unaffiliated", "Unaffiliated");
				}
				goto IL_019f;
				IL_019f:
				obj.Sub = (string)sub;
				return obj;
			})
			orderby g.Last descending
			select g).ToList();
		string KeyOf(XRayEntry e)
		{
			string value;
			string text = e.NemesisId ?? ((e.VictimId > 0 && nemesisOfVictim.TryGetValue(e.VictimId, out value)) ? value : null);
			if (text == null)
			{
				if (e.VictimId <= 0)
				{
					return "e:" + e.Id;
				}
				return "v:" + e.VictimId;
			}
			return "n:" + text;
		}
	}

	private static string ShownVictim(XRayEntry e)
	{
		if (!string.IsNullOrEmpty(e.Victim) && !(e.Victim == BulletImpactModule.ModelLabel(e.VictimModel)))
		{
			return e.Victim;
		}
		return BulletImpactModule.PrettyVictim(e.VictimModel);
	}

	private static string WhenText(XRayEntry e, bool seconds = false)
	{
		if (e.GameMin <= 0)
		{
			return e.Time.ToString(seconds ? "HH:mm:ss" : "HH:mm");
		}
		DateTime dateTime = GameDate.FromMinutes(e.GameMin);
		return $"{GameDate.Month(dateTime.Month)} {dateTime.Day}, {dateTime:HH:mm}";
	}

	private List<(Group g, int shot)> Rows(List<Group> groups)
	{
		List<(Group, int)> list = new List<(Group, int)>();
		foreach (Group group in groups)
		{
			list.Add((group, -1));
			if (group.Key == _groupKey)
			{
				for (int i = 0; i < group.Shots.Count; i++)
				{
					list.Add((group, i));
				}
			}
		}
		return list;
	}

	public bool HandleKey(Keys key)
	{
		if (OutfitGang.PageKey(key))
		{
			return true;
		}
		if (_calibrating)
		{
			switch (key)
			{
			case Keys.Up:
				_calRow = Math.Max(0, _calRow - 1);
				break;
			case Keys.Down:
				_calRow = Math.Min(39, _calRow + 1);
				break;
			case Keys.Left:
			case Keys.Right:
				_calPage = 1 - _calPage;
				break;
			case Keys.Return:
				_rectLimit = (_calRow + 1) * 50;
				_saveBudget(_rectLimit);
				_calibrating = false;
				break;
			case Keys.Back:
			case Keys.K:
				_calibrating = false;
				break;
			}
			return true;
		}
		if (key == Keys.K && DebugOn)
		{
			_calibrating = true;
			_calRow = Math.Max(0, Math.Min(39, _rectLimit / 50 - 1));
			return true;
		}
		if (_renderer.SetHeld(key, down: true))
		{
			return true;
		}
		List<Group> groups = Groups();
		List<(Group, int)> list = Rows(groups);
		int num = list.FindIndex(((Group g, int shot) r) => r.g.Key == _groupKey && r.shot == _shot);
		if (key <= Keys.Down)
		{
			if (key <= Keys.Return)
			{
				if (key != Keys.Back)
				{
					if (key != Keys.Tab)
					{
						if (key != Keys.Return)
						{
							goto IL_03dc;
						}
						if (!_animals && num >= 0 && num < list.Count)
						{
							Group item = list[num].Item1;
							XRayEntry xRayEntry = item.Shots?.LastOrDefault();
							this.OpenProfile?.Invoke(item.NemesisId ?? xRayEntry?.NemesisId, xRayEntry?.Victim ?? item.Name, xRayEntry?.VictimModel ?? 0);
						}
					}
					else
					{
						this.SwitchToHierarchy?.Invoke();
					}
				}
				else
				{
					Close();
				}
			}
			else if (key != Keys.Space)
			{
				if (key != Keys.Up)
				{
					if (key != Keys.Down)
					{
						goto IL_03dc;
					}
					if (list.Count > 0)
					{
						Select(list, (num < list.Count - 1) ? (num + 1) : 0);
					}
				}
				else if (list.Count > 0)
				{
					Select(list, (num <= 0) ? (list.Count - 1) : (num - 1));
				}
			}
			else
			{
				_renderer.AutoSpin = !_renderer.AutoSpin;
			}
		}
		else if (key <= Keys.F)
		{
			if (key != Keys.Delete)
			{
				if (key == Keys.E)
				{
					goto IL_0291;
				}
				if (key != Keys.F || !DebugOn)
				{
					goto IL_03dc;
				}
				_quality = ((_quality == XRayQuality.Auto) ? XRayQuality.High : ((_quality == XRayQuality.Low) ? XRayQuality.Auto : (_quality - 1)));
				_builtFor = null;
				_saveQuality(_quality);
			}
			else
			{
				if (!DebugOn)
				{
					goto IL_03dc;
				}
				if (!_confirmClear)
				{
					_confirmClear = true;
					return true;
				}
				_log.Clear();
				_groupKey = null;
				_builtFor = null;
			}
		}
		else if (key <= Keys.R)
		{
			if (key == Keys.Q)
			{
				goto IL_0291;
			}
			if (key != Keys.R)
			{
				goto IL_03dc;
			}
			_renderer.ResetView();
		}
		else if (key != Keys.F23)
		{
			if (key != Keys.F24)
			{
				goto IL_03dc;
			}
			if (list.Count > 0)
			{
				Select(list, 0);
				_scroll = 0;
			}
		}
		else if (list.Count > 0)
		{
			Select(list, list.Count - 1);
		}
		goto IL_03de;
		IL_03de:
		_confirmClear = false;
		return true;
		IL_03dc:
		return false;
		IL_0291:
		SetFilter(!_animals);
		goto IL_03de;
	}

	public void HandleKeyUp(Keys key)
	{
		_renderer.SetHeld(key, down: false);
	}

	private void SetFilter(bool animals)
	{
		if (_animals != animals)
		{
			_animals = animals;
			_groupKey = null;
			_shot = -1;
			_scroll = 0;
			_builtFor = null;
			_confirmClear = false;
			_renderer.ResetView();
		}
	}

	public void Orbit(float dYaw, float dPitch)
	{
		_renderer.Orbit(dYaw, dPitch);
	}

	private void Select(List<(Group g, int shot)> rows, int index)
	{
		if (index >= 0 && index < rows.Count)
		{
			bool num = rows[index].g.Key != _groupKey;
			_groupKey = rows[index].g.Key;
			_shot = rows[index].shot;
			if (num)
			{
				_renderer.ResetView();
			}
		}
	}

	public void Draw()
	{
		if (OutfitGang.PageDraw())
		{
			return;
		}
		if (_calibrating)
		{
			DrawCalibration();
			return;
		}
		List<Group> list = Groups();
		int num = _log.Entries.Count((XRayEntry x) => x.Animal == _animals);
		UiDraw.ScreenRect(0, 0, 0, 150);
		Theme.Window(0.04f, 0.90199995f);
		string subtitle = (_animals ? Loc.N("xray.n_animals_shot", list.Count, "{n} animal shot", "{n} animals shot") : Loc.N("xray.n_men_shot", list.Count, "{n} man shot", "{n} men shot")) + "  -  " + Loc.N("xray.n_wounds_on_record", num, "{n} wound on record", "{n} wounds on record");
		Theme.Header(Loc.T("xray.title", "X-RAY LOG"), subtitle, MenuTab.XRay);
		Theme.FactionBar(0.13499999f, Loc.Lines("xray.filters", FilterNames), _animals ? 1 : 0, isGang: false, Theme.NativeRed, null, null, chipAsText: false, delegate(int i)
		{
			SetFilter(i == 1);
		});
		if (list.Count == 0)
		{
			Theme.PanelRect(0.07f, 0.18299998f, 0.86f, 0.677f);
			Theme.Body(_animals ? Loc.T("xray.no_animals_logged_yet_shoot", "No animals logged yet. Shoot, cut or blow up a four-legged animal and the wound is recorded here.") : Loc.T("xray.no_wounds_logged_yet_every", "No wounds logged yet. Every time you shoot, cut or blow up a person, the wound is recorded here."), 0.085f, 0.20299998f);
			DrawFooter();
			return;
		}
		Group group = list.FirstOrDefault((Group x) => x.Key == _groupKey) ?? list[0];
		_groupKey = group.Key;
		if (_shot >= group.Shots.Count)
		{
			_shot = -1;
		}
		string text = $"{group.Key}|{_shot}|{group.Shots.Count}|{Quality}";
		if (text != _builtFor)
		{
			_composite = ((_shot < 0) ? XRayComposite.ForShots(group.Shots) : XRayComposite.ForEntry(group.Shots[_shot]));
			_renderer.Build(_composite.Body, _composite.Paths, _composite.Keys, Quality);
			_builtFor = text;
		}
		HandleMouse();
		DrawFooter();
		DrawList(list);
		DrawFacts(group);
		if (_shot < 0)
		{
			DrawManSummary(group);
		}
		else
		{
			DrawShot(group, _shot);
		}
		DrawXRay(group);
	}

	private void Fact(string label, string value, (int r, int g, int b)? color = null)
	{
		if (!string.IsNullOrEmpty(value))
		{
			(int, int, int) tuple = color ?? Theme.Text;
			if (!(_ly > 0.83399993f) && UiDraw.TextSlotsLeft >= 8)
			{
				Theme.Label(label, _lx, _ly + 0.002f, 0.18f);
				float num = Theme.CapsWidth(label, 0.18f) + 0.012f;
				float width = 0.188f - num;
				string text = Fit(value, 0.23f, width);
				UiDraw.Text(text, 0.269f - Theme.MixedWidth(text, 0.23f, 0.0222f), _ly, 0.23f, tuple.Item1, tuple.Item2, tuple.Item3);
				UiDraw.Rect(_lx, _ly + 0.023f, 0.188f, 0.0009259259f, Theme.Border.r, Theme.Border.g, Theme.Border.b, 110);
				_ly += 0.027f;
			}
		}
	}

	private void DrawFacts(Group g)
	{
		float num = 0.655f;
		Theme.PanelRect(0.07f, num, 0.21f, 0.205f);
		bool num2 = _shot < 0;
		XRayEntry xRayEntry = (num2 ? null : g.Shots[_shot]);
		bool flag = xRayEntry != null && Anatomy.IsBlade(xRayEntry.WeaponClass);
		bool flag2 = xRayEntry != null && Anatomy.IsBlunt(xRayEntry.WeaponClass);
		Theme.Label((!num2) ? (flag2 ? Loc.T("xray.this_beating", "THIS BEATING") : (flag ? Loc.T("xray.this_strike", "THIS STRIKE") : Loc.T("xray.this_shot", "THIS SHOT"))) : ((g.Shots.Count == 1) ? Loc.T("xray.the_shot", "THE SHOT") : Loc.T("xray.all_shots", "ALL SHOTS")), 0.078f, num + 0.007f, 0.25f);
		UiDraw.Rect(0.076f, num + 0.032f - 0.004f, 0.198f, 0.0015f, Theme.Gold.r, Theme.Gold.g, Theme.Gold.b, 200);
		_lx = 0.081f;
		_ly = num + 0.032f + 0.004f;
		if (num2)
		{
			string value = ((g.Shots.Count == 1) ? $"{g.Shots[0].Distance:0.0} m" : $"{g.Shots.Min((XRayEntry s) => s.Distance):0.0} - {g.Shots.Max((XRayEntry s) => s.Distance):0.0} m");
			string value2 = ((g.Shots.Count == 1) ? WhenText(g.Shots[0]) : $"{WhenText(g.Shots[0])}  ({(g.Last - g.Shots[0].Time).TotalSeconds:0} s)");
			Fact(Loc.T("xray.weapons", "WEAPONS"), string.Join(", ", g.Shots.Select((XRayEntry s) => PrettyWeapon(s.WeaponName)).Distinct()));
			Fact(Loc.T("xray.range", "RANGE"), value);
			Fact(Loc.T("xray.where", "WHERE"), g.Shots[0].Location);
			Fact(Loc.T("xray.when", "WHEN"), value2);
			string text = ManStatus(g);
			XRayEntry xRayEntry2 = g.Shots.LastOrDefault((XRayEntry s) => s.Effect != null);
			XRayEntry e = g.Shots.LastOrDefault((XRayEntry s) => s.FatalShot);
			e = WoundsXray.FatalOf(g.Shots, e);
			if (xRayEntry2 != null)
			{
				Fact(Loc.T("xray.condition", "CONDITION"), Healed(xRayEntry2.Effect, g.NemesisId, xRayEntry2.GameMin) ?? xRayEntry2.Effect, Theme.Warn);
			}
			else if (text == "KNOCKED OUT")
			{
				Fact(Loc.T("xray.condition", "CONDITION"), Loc.T("xray.knocked_out_cold", "Knocked out cold"), Theme.Warn);
			}
			if (e != null)
			{
				DamageItem damageItem = e.Analysis?.Main?.Damage.FirstOrDefault((DamageItem d) => !d.Chipped);
				string text2 = (Anatomy.IsBlunt(e.WeaponClass) ? Loc.T("xray.beaten_to_death", "Beaten to death") : ((damageItem != null) ? Tidy(damageItem.Name) : Loc.T("xray.blood_loss", "Blood loss")));
				text2 = WoundsXray.Cause(text2, e);
				if (text == "PRESUMED DEAD")
				{
					text2 = Loc.T("xray.down_with", "Down with {cause}", ("cause", Loc.LowerEn(text2)));
				}
				Fact((text == "PRESUMED DEAD") ? Loc.T("xray.last_seen", "LAST SEEN") : Loc.T("xray.cause", "CAUSE"), text2, Theme.Blood);
			}
			return;
		}
		Fact(Loc.T("xray.weapon", "WEAPON"), PrettyWeapon(xRayEntry.WeaponName));
		if (flag2)
		{
			Fact(Loc.T("xray.blows", "BLOWS"), BlowKinds(xRayEntry));
			if (xRayEntry.KnockedOut && !xRayEntry.Killed)
			{
				Fact(Loc.T("xray.ended", "ENDED"), Loc.T("xray.knocked_out_cold", "Knocked out cold"), Theme.Warn);
			}
		}
		else
		{
			Fact(flag ? Loc.T("xray.strike", "STRIKE") : Loc.T("xray.round", "ROUND"), RoundName(xRayEntry.WeaponClass, Ammo.Of(xRayEntry)));
		}
		if (!flag2)
		{
			if (Anatomy.IsArea(xRayEntry.WeaponClass))
			{
				Fact(Loc.T("xray.from_it", "FROM IT"), (xRayEntry.WeaponClass == WeaponClass.Burn) ? Loc.N("xray.dist_burns", Math.Max(1, xRayEntry.Pellets), "{dist:0.0} m  -  {n} burn (est.)", "{dist:0.0} m  -  {n} burns (est.)", ("dist", xRayEntry.Distance)) : Loc.N("xray.dist_fragments", Math.Max(1, xRayEntry.Pellets), "{dist:0.0} m  -  {n} fragment (est.)", "{dist:0.0} m  -  {n} fragments (est.)", ("dist", xRayEntry.Distance)));
			}
			else if (xRayEntry.WeaponClass == WeaponClass.Shotgun)
			{
				Fact(Loc.T("xray.range", "RANGE"), (xRayEntry.Pellets > 1) ? Loc.T("xray.dist_pellets", "{dist:0.0} m  -  {n} pellets ({est} est.)", ("dist", xRayEntry.Distance), ("n", xRayEntry.Pellets), ("est", xRayEntry.Pellets - 1), ("@n", xRayEntry.Pellets)) : Loc.T("xray.dist_one_pellet", "{dist:0.0} m  -  1 pellet", ("dist", xRayEntry.Distance)));
			}
			else
			{
				Fact(Loc.T("xray.range", "RANGE"), $"{xRayEntry.Distance:0.0} m");
			}
		}
		Fact(Loc.T("xray.when", "WHEN"), WhenText(xRayEntry, xRayEntry.GameMin <= 0));
		Fact(Loc.T("xray.where", "WHERE"), xRayEntry.Location);
		if (xRayEntry.Effect != null)
		{
			Fact(Loc.T("xray.effect", "EFFECT"), (Healed(xRayEntry.Effect, xRayEntry.NemesisId, xRayEntry.GameMin) != null) ? Loc.T("xray.healed_since_limps", "{effect} (healed since, limps)", ("effect", xRayEntry.Effect)) : xRayEntry.Effect, Theme.Warn);
		}
	}

	private string Healed(string effect, string nemesisId, long gameMin)
	{
		if (effect == null || nemesisId == null || gameMin <= 0 || !effect.EndsWith(" - can't stand"))
		{
			return null;
		}
		NemesisFate nemesisFate = _fateOf(nemesisId);
		if (nemesisFate != NemesisFate.Hunting && nemesisFate != NemesisFate.CheatedDeath)
		{
			return null;
		}
		if ((NemesisRecord.GameClock?.Invoke() ?? 0) - gameMin < 1440)
		{
			return null;
		}
		return effect.Substring(0, effect.Length - " - can't stand".Length) + " - healed, limps";
	}

	private static (int r, int g, int b) ShotChipColor(XRayEntry e)
	{
		List<DamageItem> list = e.Analysis?.AllDamage.Where((DamageItem d) => !d.Chipped).ToList();
		if (list == null || list.Count == 0)
		{
			return Theme.Dim;
		}
		return SeverityColor(list.Max((DamageItem d) => d.Severity));
	}

	private void DrawList(List<Group> groups)
	{
		Theme.PanelRect(0.07f, 0.18299998f, 0.21f, 0.464f);
		Theme.Label(_animals ? Loc.T("xray.animals", "ANIMALS") : Loc.T("xray.victims", "VICTIMS"), 0.078f, 0.18999998f, 0.25f);
		UiDraw.Rect(0.076f, 0.211f, 0.198f, 0.0015f, Theme.Gold.r, Theme.Gold.g, Theme.Gold.b, 200);
		List<(Group, int)> list = Rows(groups);
		int num = list.FindIndex(((Group g, int shot) r) => r.g.Key == _groupKey && r.shot == _shot);
		float num2 = 0.21499999f;
		float num3 = 0.64699996f - num2 - 0.022f;
		int num4 = Math.Max(4, Math.Min((int)(num3 / 0.034f), (UiDraw.TextSlotsLeft - 110) / 2));
		float num5 = Math.Max(0.034f, Math.Min(0.042f, num3 / (float)Math.Max(1, Math.Min(num4, Math.Max(list.Count, 8)))));
		float num6 = 1.18f * Math.Min(1.12f, num5 / 0.034f);
		if (num < _scroll)
		{
			_scroll = num;
		}
		if (num >= _scroll + num4)
		{
			_scroll = num - num4 + 1;
		}
		_scroll = Math.Max(0, Math.Min(_scroll, Math.Max(0, list.Count - num4)));
		float num7 = num2 + 0.002f;
		float num8 = -1f;
		float num9 = -1f;
		int num10 = _scroll;
		while (num10 < Math.Min(list.Count, _scroll + num4))
		{
			(Group, int) tuple = list[num10];
			Group item = tuple.Item1;
			int item2 = tuple.Item2;
			string gk = item.Key;
			int sh = item2;
			UiMouse.Region(0.073f, num7, 0.198f, num5, () => UiMouse.Moved && SelectRow(gk, sh), delegate
			{
				SelectRow(gk, sh);
			});
			bool flag = num10 == num;
			float num11 = num7 + (num5 - 0.002f) / 2f;
			if (item2 < 0)
			{
				(int, int, int) tuple2 = StatusColor(ManStatus(item));
				if (flag)
				{
					Theme.SelectFill(0.069875f, num7, 0.19812499f, num5 - 0.002f);
				}
				UiDraw.Rect(0.073f, num7, 0.003f, num5 - 0.002f, tuple2.Item1, tuple2.Item2, tuple2.Item3, 255);
				if (flag)
				{
					Theme.RedFrame(0.069875f, num7, 0.19812499f, num5 - 0.002f);
				}
				int r2;
				int g;
				int b;
				if (flag)
				{
					(r2, g, b) = Theme.SelectedText;
				}
				else if (item.NemesisId != null)
				{
					(r2, g, b) = Theme.Gold;
				}
				else
				{
					(r2, g, b) = Theme.Title;
				}
				string obj = ((item.NemesisId != null) ? "* " : "");
				float num12 = 0.25f * num6;
				UiDraw.Text(Fit(obj + item.Name, num12, 0.17799999f), 0.081f, num11 - num12 * 0.0375f, num12, r2, g, b);
			}
			else
			{
				XRayEntry xRayEntry = item.Shots[item2];
				if (num8 < 0f)
				{
					num8 = num7;
				}
				num9 = num11;
				if (flag)
				{
					Theme.SelectBox(0.086f, num7 + 0.001f, 0.182f, num5 - 0.004f);
				}
				(int, int, int) tuple6 = ShotChipColor(xRayEntry);
				UiDraw.Rect(0.0825f, num11 - 0.0008f, 0.0035f, 0.0016f, Theme.Line.r, Theme.Line.g, Theme.Line.b, 220);
				UiDraw.Rect(0.091f, num11 - 0.005f, 0.004f, 0.01f, tuple6.Item1, tuple6.Item2, tuple6.Item3, 255);
				int num13 = (flag ? 245 : 200);
				float num14 = 0.22f * num6;
				string arg = WoundsXray.RowLabel(Short(xRayEntry.Analysis?.Main?.EntryText ?? Anatomy.RegionText(Anatomy.RegionOfBone(xRayEntry.RecordedBoneId))), xRayEntry);
				UiDraw.Text(Fit($"{item2 + 1}  {arg}", num14, 0.16399999f), 0.099f, num11 - num14 * 0.0375f, num14, num13, num13 - 5, num13 - 15);
			}
			num10++;
			num7 += num5;
		}
		if (num8 >= 0f)
		{
			UiDraw.Rect(0.0818f, num8 - 0.002f, 0.0014f, num9 - num8 + 0.002f, Theme.Line.r, Theme.Line.g, Theme.Line.b, 220);
		}
		Theme.ScrollBar(0.273f, num2 + 0.002f, (float)Math.Min(num4, list.Count) * num5, _scroll, num4, list.Count);
	}

	private void DrawXRay(Group g)
	{
		float num = 0.677f;
		UiDraw.Rect(0.286f, 0.18299998f, 0.335f, num, 5, 8, 11, 245);
		for (int i = 1; i < 6; i++)
		{
			UiDraw.Rect(0.286f, 0.18299998f + num * (float)i / 6f, 0.335f, 0.001f, 25, 40, 48, 140);
		}
		for (int j = 1; j < 4; j++)
		{
			UiDraw.Rect(0.286f + 0.335f * (float)j / 4f, 0.18299998f, 0.0007f, num, 25, 40, 48, 140);
		}
		UiDraw.Outline(0.286f, 0.18299998f, 0.335f, num, Theme.Line.r, Theme.Line.g, Theme.Line.b, 220);
		int num2 = (int)((float)UiDraw.GlyphsThisFrame * GlyphCost) + 25;
		UiMouse.DrawCursorNow();
		int num3 = Math.Max(350, (_rectLimit * 85 / 100 - UiDraw.RectsThisFrame - num2) / 50 * 50);
		if (_heldBudget > 0 && num3 >= _heldBudget - 40 && num3 <= _heldBudget + 100)
		{
			num3 = _heldBudget;
		}
		else
		{
			_heldBudget = num3;
		}
		int num4 = _renderer.Draw(0.29000002f, 0.21299998f, 0.32700002f, num - 0.06f, UiDraw.RealDt, UiDraw.RealMs, num3);
		string text = $"{g.Key}|{_shot}|{num3}|{_renderer.ActiveLevel}|{_renderer.LastCut > 0}";
		if (UiDraw.RealMs - _diagAt > 4000 && text != _diagFor)
		{
			_diagAt = UiDraw.RealMs;
			_diagFor = text;
			Diag?.Invoke($"XRAY frame: limit {_rectLimit}, before the skeleton {UiDraw.RectsThisFrame - num4} rects + {UiDraw.GlyphsThisFrame} letters (x{GlyphCost:0.0}) -> budget {num3}, drew {num4}, smoothness {_renderer.LastStepCap}, level {_renderer.ActiveLevel}, zoom {_renderer.Zoom:0.00}, cut {_renderer.LastCut}, plans so far {_renderer.PlanCount}");
		}
		if (DebugOn)
		{
			UiDraw.Text(string.Format("{0}/{1} rects   smoothness {2}{3}", num4, num3, _renderer.LastStepCap, (_renderer.LastDropped > 0) ? $"   {_renderer.LastDropped} extras skipped" : ""), 0.294f, 0.81399995f, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		Theme.Label((_shot < 0) ? Loc.T("xray.all_wounds", "ALL WOUNDS") : Loc.T("xray.shot_of", "SHOT {v} OF {shots}", ("v", _shot + 1), ("shots", g.Shots.Count)), 0.294f, 0.18899998f, 0.24f);
		if (DebugOn)
		{
			UiDraw.Text((_quality == XRayQuality.Auto) ? $"Auto detail: {_renderer.ActiveLevel}" : $"{_quality} detail", 0.5360001f, 0.18899998f, 0.21f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		}
		if (_composite.Paths.Any(((PathResult path, bool thin) p) => p.path.Estimated))
		{
			UiDraw.Text(Loc.T("xray.thin_dimmed_paths_are_estimated", "thin / dimmed paths are estimated"), 0.294f, 0.83599997f, 0.2f, 190, 160, 90);
		}
		UiDraw.Text(_renderer.AutoSpin ? Loc.T("xray.spinning", "spinning") : "", 0.57600003f, 0.83599997f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
	}

	private void HandleMouse()
	{
		_renderer.PanX = (_renderer.PanY = 0f);
		if (!UiMouse.On)
		{
			_dragOrbit = false;
			return;
		}
		UiMouse.WheelHandler = delegate(int d)
		{
			_renderer.ZoomBy((d > 0) ? 1.15f : 0.86956525f);
		};
		if (UiMouse.Clicked && UiMouse.Over(0.286f, 0.18299998f, 0.335f, 0.677f))
		{
			_dragOrbit = true;
		}
		if (!UiMouse.Down)
		{
			_dragOrbit = false;
		}
		if (_dragOrbit && UiMouse.Moved)
		{
			_renderer.Orbit((0f - UiMouse.DX) * 300f, UiMouse.DY * 200f);
		}
	}

	private void DrawCalibration()
	{
		if (_calPage == 1)
		{
			DrawSpriteTest();
			return;
		}
		for (int i = 0; i < 40; i++)
		{
			for (int j = 0; j < 50; j++)
			{
				UiDraw.Rect(0.12f + (float)j * 0.0152f, 0.1f + (float)i * 0.02f, 0.01216f, 0.0139999995f, (i == _calRow) ? 235 : 110, (i == _calRow) ? 200 : 190, (i == _calRow) ? 90 : 110, 255);
			}
		}
		UiDraw.Text("PAGE 1/2  RECT LIMIT - find the FIRST row with any missing cell, put the arrows on the row ABOVE it, press Enter.", 0.03f, 0.035f, 0.3f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		UiDraw.Text("Backspace cancels.  Left/Right: page 2 (sprite test).", 0.62f, 0.065f, 0.24f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		UiDraw.Text($"Currently saved limit: {_rectLimit}.   Selected: {(_calRow + 1) * 50}", 0.03f, 0.065f, 0.26f, Theme.Gold.r, Theme.Gold.g, Theme.Gold.b);
		for (int k = 0; k < 40; k++)
		{
			bool num = k == _calRow;
			(int, int, int) tuple = (num ? Theme.Gold : Theme.Dim);
			UiDraw.Text($"{(k + 1) * 50}", 0.07f, 0.1f + (float)k * 0.02f - 0.003f, 0.22f, tuple.Item1, tuple.Item2, tuple.Item3);
			if (num)
			{
				UiDraw.Text(">>", 0.1f, 0.1f + (float)k * 0.02f - 0.004f, 0.25f, tuple.Item1, tuple.Item2, tuple.Item3);
				UiDraw.Text("<<", 0.885f, 0.1f + (float)k * 0.02f - 0.004f, 0.25f, tuple.Item1, tuple.Item2, tuple.Item3);
			}
		}
	}

	private bool SelectRow(string group, int shot)
	{
		if (group == _groupKey && shot == _shot)
		{
			return false;
		}
		if (group != _groupKey)
		{
			_renderer.ResetView();
		}
		_groupKey = group;
		_shot = shot;
		return true;
	}

	private void DrawSpriteTest()
	{
		bool flag = UiDraw.EnsureTextureDict("generic_textures");
		bool flag2 = UiDraw.EnsureTextureDict("feeds");
		UiDraw.Text("PAGE 2/2  SPRITE TEST - tell me which numbers show clean SOLID bars in columns A, B and C.  Left/Right: page 1.", 0.03f, 0.035f, 0.3f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
		UiDraw.Text("textures loaded: generic_textures " + (flag ? "YES" : "no") + ", feeds " + (flag2 ? "YES" : "no"), 0.03f, 0.065f, 0.24f, Theme.Gold.r, Theme.Gold.g, Theme.Gold.b);
		float[] array = new float[3] { 0.32f, 0.56f, 0.8f };
		string[] array2 = new string[3] { "A: on its own", "B: over a dark box", "C: dark box + draw order" };
		for (int i = 0; i < 3; i++)
		{
			UiDraw.Text(array2[i], array[i] - 0.08f, 0.095f, 0.26f, Theme.Gold.r, Theme.Gold.g, Theme.Gold.b);
		}
		for (int j = 0; j < SpriteCandidates.Length; j++)
		{
			float num = 0.16f + (float)j * 0.095f;
			UiDraw.Text($"{j + 1}  {SpriteCandidates[j][1]}", 0.03f, num - 0.012f, 0.25f, Theme.Title.r, Theme.Title.g, Theme.Title.b);
			for (int k = 0; k < 3; k++)
			{
				if (k > 0)
				{
					UiDraw.Rect(array[k] - 0.09f, num - 0.04f, 0.18f, 0.08f, 25, 25, 30, 255);
				}
				if (k == 2)
				{
					UiDraw.SetDrawOrder(7);
				}
				float[] array3 = new float[3] { 0f, 45f, 90f };
				foreach (float num2 in array3)
				{
					float cx = array[k] + (num2 - 45f) / 45f * 0.05f;
					UiDraw.Sprite(SpriteCandidates[j][0], SpriteCandidates[j][1], cx, num, 0.045f, 0.008f, num2, 255, 255, 255, 255);
				}
				if (k == 2)
				{
					UiDraw.SetDrawOrder(4);
				}
			}
		}
	}

	private void FieldStart(float y)
	{
		_fx = 0.63900006f;
		_fvx = 0.712f;
		_fy = y;
	}

	private void Field(string label, string value, (int r, int g, int b)? color = null)
	{
		Theme.Label(label, _fx, _fy, 0.23f);
		(int, int, int) tuple = color ?? Theme.Text;
		UiDraw.Text(value, _fvx, _fy - 0.001f, 0.26f, tuple.Item1, tuple.Item2, tuple.Item3);
		_fy += 0.026f;
	}

	private void Section(string title)
	{
		_fy += 0.006f;
		UiDraw.Rect(_fx, _fy + 0.024f, 0.27899998f, 0.0015f, Theme.Line.r, Theme.Line.g, Theme.Line.b, 200);
		Theme.Label(title, 0.7785f - Theme.CapsWidth(title, 0.27f) / 2f - 0.0008f, _fy, 0.27f);
		_fy += 0.032f;
	}

	private static string Fit(string text, float scale, float width)
	{
		text = Loc.Show(text);
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		int num = Math.Max(4, (int)(width / (scale * 0.0175f)));
		if (text.Length > num)
		{
			return text.Substring(0, num - 3).TrimEnd(' ', ',', '-') + "...";
		}
		return text;
	}

	private void Banner(string text, (int r, int g, int b) c, string right = null)
	{
		UiDraw.Rect(_fx, _fy, RowW, 0.038f, c.r / 4, c.g / 4, c.b / 4, 220);
		UiDraw.Rect(_fx, _fy, 0.004f, 0.038f, c.r, c.g, c.b, 255);
		if (right != null)
		{
			UiDraw.TextFont(text, UiDraw.TitleFont, _fx + 0.012f, _fy + 0.004f, 0.38f, c.r, c.g, c.b);
			UiDraw.Text(right, _fx + RowW - 0.01f - Theme.MixedWidth(right, 0.25f, 0.0222f), _fy + 0.01f, 0.25f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
		}
		else
		{
			UiDraw.TextFont(text, UiDraw.TitleFont, _fx + RowW / 2f - Theme.CapsWidth(text, 0.38f) / 2f - 0.0008f, _fy + 0.004f, 0.38f, c.r, c.g, c.b);
		}
		_fy += 0.048f;
	}

	private void Pair(string l1, string v1, string l2, string v2, (int r, int g, int b)? c2 = null)
	{
		float num = RowW / 2f;
		Theme.Label(l1, _fx, _fy, 0.2f);
		UiDraw.Text(Fit(v1, 0.25f, (l2 != null) ? (num - 0.008f) : RowW), _fx, _fy + 0.015f, 0.25f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
		if (l2 != null)
		{
			(int, int, int) tuple = c2 ?? Theme.Text;
			Theme.Label(l2, _fx + num, _fy, 0.2f);
			UiDraw.Text(Fit(v2, 0.25f, num), _fx + num, _fy + 0.015f, 0.25f, tuple.Item1, tuple.Item2, tuple.Item3);
		}
		_fy += 0.042f;
	}

	private void WoundTrack(PathResult m, bool blade, WeaponClass w)
	{
		Section(blade ? Loc.T("xray.wound_track", "WOUND TRACK") : ((w == WeaponClass.Bow) ? Loc.T("xray.arrow_path", "ARROW PATH") : Loc.T("xray.bullet_path", "BULLET PATH")));
		float num = (m.End - m.Entry).Length() * 100f;
		float markW = 0.008f / UiDraw.Aspect * 1.6f;
		float fy = _fy;
		Mark(255, 255, 255);
		Theme.Label(blade ? Loc.T("xray.in", "IN") : Loc.T("xray.entry", "ENTRY"), _fx + 0.012f, _fy, 0.2f);
		UiDraw.Text(Fit(Capitalize(m.EntryText) + (m.Estimated ? Loc.T("xray.est", "  (est.)") : ""), 0.24f, RowW - 0.06f), _fx + 0.06f, _fy - 0.001f, 0.24f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
		_fy += 0.022f;
		UiDraw.Text((!m.Exited) ? Loc.T("xray.cm_through", "{cm:0} cm through the body", ("cm", num)) : (blade ? Loc.T("xray.cm_cut_through", "{cm:0} cm through the body, cut clean through", ("cm", num)) : Loc.T("xray.cm_over_penetrated", "{cm:0} cm through the body, over-penetrated", ("cm", num))), _fx + 0.012f, _fy - 0.004f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		_fy += 0.016f;
		float num2 = 0.0010416667f;
		float num3 = fy + 0.004f + 0.012f + 0.003f;
		float num4 = _fy + 0.004f - 0.003f;
		UiDraw.Rect(_fx + markW / 2f - num2 / 2f, num3, num2, num4 - num3, Theme.Line.r, Theme.Line.g, Theme.Line.b, 220);
		if (m.Exited)
		{
			Mark(240, 140, 50);
		}
		else
		{
			Mark(255, 215, 70);
		}
		Theme.Label(m.Exited ? Loc.T("xray.exit", "EXIT") : (blade ? Loc.T("xray.stop", "STOP") : Loc.T("xray.lodged", "LODGED")), _fx + 0.012f, _fy, 0.2f);
		UiDraw.Text(Fit(Capitalize(m.EndWhere ?? m.EndText), 0.24f, RowW - 0.06f), _fx + 0.06f, _fy - 0.001f, 0.24f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
		_fy += 0.026f;
		void Mark(int r, int g, int b)
		{
			UiDraw.Rect(_fx, _fy + 0.004f, markW, 0.012f, r, g, b, 255);
		}
	}

	private void BouncedOff(PathResult m)
	{
		Section(Loc.T("xray.arrow", "ARROW"));
		float w = 0.008f / UiDraw.Aspect * 1.6f;
		UiDraw.Rect(_fx, _fy + 0.004f, w, 0.012f, PunchColor.Item1, PunchColor.Item2, PunchColor.Item3, 255);
		Theme.Label(Loc.T("xray.struck", "STRUCK"), _fx + 0.012f, _fy, 0.2f);
		UiDraw.Text(Fit(Capitalize(m.EntryText) + (m.Estimated ? Loc.T("xray.est", "  (est.)") : ""), 0.24f, RowW - 0.06f), _fx + 0.06f, _fy - 0.001f, 0.24f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
		_fy += 0.022f;
		UiDraw.Text(Loc.T("xray.a_blunt_tip_it_bounced", "A blunt tip - it bounced off, nothing went in"), _fx + 0.012f, _fy - 0.004f, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
		_fy += 0.026f;
	}

	private static string BlowKinds(XRayEntry e)
	{
		List<Blow> list = e.Blows ?? new List<Blow>();
		if (list.Count == 0)
		{
			return $"{Math.Max(1, e.Pellets)}";
		}
		int num = list.Count((Blow x) => x.Kind == BlowKind.Punch);
		int num2 = list.Count((Blow x) => x.Kind == BlowKind.Kick);
		int num3 = list.Count((Blow x) => x.Kind == BlowKind.Gun);
		int num4 = list.Count((Blow x) => x.Kind == BlowKind.Choke);
		int num5 = list.Count((Blow x) => x.Stomp);
		List<string> list2 = new string[4]
		{
			(num == 0) ? null : Loc.N("xray.n_punches", num, "{n} punch", "{n} punches"),
			(num2 == 0) ? null : ((num5 > 0) ? Loc.N("xray.n_kicks_stomps", num2, "{n} kick ({stomps})", "{n} kicks ({stomps})", ("stomps", Loc.N("xray.n_stomps", num5, "{n} stomp", "{n} stomps"))) : Loc.N("xray.n_kicks", num2, "{n} kick", "{n} kicks")),
			(num3 == 0) ? null : Loc.N("xray.n_gun_blows", num3, "{n} gun blow", "{n} gun blows"),
			(num4 == 0) ? null : Loc.N("xray.n_chokes", num4, "{n} choke", "{n} chokes")
		}.Where((string p) => p != null).ToList();
		if (list2.Count != 1)
		{
			return string.Format("{0}: {1}", list.Count, string.Join(", ", list2));
		}
		return list2[0];
	}

	private void BlowsByRegion(XRayEntry e, XRayAnalysis a)
	{
		Section(Loc.T("xray.blows", "BLOWS"));
		float w = 0.008f / UiDraw.Aspect * 1.6f;
		List<Blow> source = e.Blows ?? new List<Blow>();
		(BlowKind, string, (int, int, int))[] array = new(BlowKind, string, (int, int, int))[4]
		{
			(BlowKind.Punch, Loc.T("xray.punches", "Punches"), PunchColor),
			(BlowKind.Kick, Loc.T("xray.kicks", "Kicks"), KickColor),
			(BlowKind.Gun, Loc.T("xray.with_the_gun", "With the gun"), GunColor),
			(BlowKind.Choke, Loc.T("xray.choked", "Choked"), ChokeColor)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(BlowKind, string, (int, int, int)) tuple = array[i];
			BlowKind kind = tuple.Item1;
			string item = tuple.Item2;
			(int, int, int) item2 = tuple.Item3;
			int num = source.Count((Blow x) => x.Kind == kind);
			if (num != 0)
			{
				UiDraw.Rect(_fx, _fy + 0.004f, w, 0.012f, item2.Item1, item2.Item2, item2.Item3, 255);
				int num2 = ((kind == BlowKind.Kick) ? source.Count((Blow x) => x.Stomp) : 0);
				UiDraw.Text((num2 > 0) ? Loc.T("xray.label_stomps", "{label} ({stomps})", ("label", item), ("stomps", Loc.N("xray.n_stomps", num2, "{n} stomp", "{n} stomps"))) : item, _fx + 0.012f, _fy - 0.001f, 0.24f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
				string text = $"{num}";
				UiDraw.Text(text, _fx + RowW - Theme.MixedWidth(text, 0.22f, 0.0222f), _fy, 0.22f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
				_fy += 0.022f;
			}
		}
		_fy += 0.004f;
		Theme.Label(Loc.T("xray.where", "WHERE"), _fx, _fy, 0.2f);
		_fy += 0.02f;
		foreach (var (r, num3) in a.Blows.Take(5))
		{
			UiDraw.Rect(_fx, _fy + 0.004f, w, 0.012f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b, 255);
			UiDraw.Text(Capitalize(BlowRegionText(r)), _fx + 0.012f, _fy - 0.001f, 0.24f, Theme.Text.r, Theme.Text.g, Theme.Text.b);
			string text2 = Loc.N("xray.n_blows", num3, "{n} blow", "{n} blows");
			UiDraw.Text(text2, _fx + RowW - Theme.MixedWidth(text2, 0.22f, 0.0222f), _fy, 0.22f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			_fy += 0.022f;
		}
		_fy += 0.006f;
	}

	private void TraumaMeter(List<DamageItem> dmg)
	{
		dmg = dmg.Where((DamageItem d) => d.Key != "verdict").ToList();
		int num = Math.Min(100, dmg.Where((DamageItem d) => !d.Chipped).Sum((DamageItem d) => SeverityWeight(d.Severity)) + dmg.Count((DamageItem d) => d.Chipped) * 2);
		(int, int, int) tuple = SeverityColor((from d in dmg
			where !d.Chipped
			select d.Severity).DefaultIfEmpty(Severity.Minor).Max());
		Theme.Label(Loc.T("xray.trauma", "TRAUMA"), _fx, _fy, 0.23f);
		float num2 = _fx + 0.066f;
		float num3 = RowW - 0.066f - 0.048f;
		UiDraw.Rect(num2, _fy + 0.005f, num3, 0.011f, 40, 34, 28, 230);
		UiDraw.Rect(num2, _fy + 0.005f, num3 * (float)num / 100f, 0.011f, tuple.Item1, tuple.Item2, tuple.Item3, 255);
		UiDraw.Text($"{num}", num2 + num3 + 0.008f, _fy - 0.001f, 0.27f, tuple.Item1, tuple.Item2, tuple.Item3);
		_fy += 0.03f;
	}

	private static int SeverityWeight(Severity s)
	{
		return s switch
		{
			Severity.Moderate => 8, 
			Severity.Severe => 18, 
			Severity.Critical => 35, 
			Severity.Fatal => 100, 
			_ => 3, 
		};
	}

	private static string SeverityTag(DamageItem d)
	{
		if (!d.Chipped)
		{
			if (d.Severity != Severity.Fatal)
			{
				if (d.Severity != Severity.Critical)
				{
					if (d.Severity != Severity.Severe)
					{
						if (d.Severity != Severity.Moderate)
						{
							return Loc.T("xray.tag.minor", "MINOR");
						}
						return Loc.T("xray.tag.moderate", "MODERATE");
					}
					return Loc.T("xray.tag.severe", "SEVERE");
				}
				return Loc.T("xray.tag.critical", "CRITICAL");
			}
			return Loc.T("xray.tag.fatal", "FATAL");
		}
		if (!d.Nicked)
		{
			return Loc.T("xray.tag.chipped", "CHIPPED");
		}
		return Loc.T("xray.tag.nicked", "NICKED");
	}

	private static bool IsVessel(string key)
	{
		if (!key.StartsWith("carotid") && !key.StartsWith("femoral"))
		{
			return WoundsXray.Vessel(key == "windpipe", key);
		}
		return WoundsXray.Vessel(r: true, key);
	}

	private void InjuryList(IEnumerable<DamageItem> items, int max, bool notes)
	{
		List<DamageItem> list = items.ToList();
		if (list.Count == 0)
		{
			Theme.Body(Loc.T("xray.flesh_wound_only_nothing_vital", "Flesh wound only - nothing vital hit"), _fx, _fy, 0.23f);
			_fy += 0.024f;
			return;
		}
		(string, List<DamageItem>)[] obj = new(string, List<DamageItem>)[5]
		{
			(Loc.T("xray.how_it_went_down", "HOW IT WENT DOWN"), list.Where((DamageItem d) => d.Key == "verdict").ToList()),
			(Loc.T("xray.skeletal", "SKELETAL"), list.Where((DamageItem d) => d.IsBone).ToList()),
			(Loc.T("xray.organs", "ORGANS"), list.Where((DamageItem d) => !d.IsBone && !IsVessel(d.Key) && d.Key != "flesh" && d.Key != "verdict").ToList()),
			(Loc.T("xray.vessels_airway", "VESSELS & AIRWAY"), list.Where((DamageItem d) => !d.IsBone && IsVessel(d.Key)).ToList()),
			(Loc.T("xray.soft_tissue", "SOFT TISSUE"), list.Where((DamageItem d) => d.Key == "flesh").ToList())
		};
		int num = 0;
		(string, List<DamageItem>)[] array = obj;
		for (int i = 0; i < array.Length; i++)
		{
			var (arg, list2) = array[i];
			if (list2.Count == 0 || num >= max)
			{
				continue;
			}
			Theme.Label($"{arg}  ({list2.Count})", _fx, _fy, 0.22f);
			_fy += 0.023f;
			foreach (DamageItem item in list2.OrderByDescending((DamageItem x) => (int)((!x.Chipped) ? x.Severity : ((Severity)(-1)))))
			{
				if (num >= max || UiDraw.TextSlotsLeft < 10 || _fy > 0.81499994f)
				{
					max = num;
					break;
				}
				num++;
				(int, int, int) tuple2 = (item.Chipped ? Theme.Dim : SeverityColor(item.Severity));
				UiDraw.Rect(_fx, _fy + 0.006f, 0.005f, 0.014f, tuple2.Item1, tuple2.Item2, tuple2.Item3, 255);
				string text = SeverityTag(item);
				float num2 = Theme.CapsWidth(text, 0.235f);
				UiDraw.Text(Fit(Tidy(item.Name), 0.275f, RowW - 0.022f - num2), _fx + 0.011f, _fy, 0.275f, item.Chipped ? Theme.Dim.r : Theme.Text.r, item.Chipped ? Theme.Dim.g : Theme.Text.g, item.Chipped ? Theme.Dim.b : Theme.Text.b);
				UiDraw.TextFont(text, UiDraw.TitleFont, _fx + RowW - num2 - 0.0008f, _fy + 0.003f, 0.235f, tuple2.Item1, tuple2.Item2, tuple2.Item3);
				_fy += 0.025f;
				string text2 = (notes ? Consequence(item) : null);
				if (text2 != null)
				{
					UiDraw.Text(text2, _fx + 0.009f, _fy - 0.002f, 0.19f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
					_fy += 0.016f;
				}
			}
			_fy += 0.004f;
		}
		if (list.Count > num)
		{
			UiDraw.Text(Loc.T("xray.more", "+{v} more", ("v", list.Count - num)), _fx, _fy, 0.2f, Theme.Dim.r, Theme.Dim.g, Theme.Dim.b);
			_fy += 0.02f;
		}
	}

	private static string Consequence(DamageItem d)
	{
		if (d.Chipped)
		{
			if (!d.Key.StartsWith("spine") && !(d.Key == "cervical"))
			{
				return Loc.T("xray.bone_bruised_not_broken_still", "Bone bruised, not broken - still works");
			}
			return Loc.T("xray.bone_bruised_cord_intact_he", "Bone bruised; cord intact - he can still move");
		}
		return ((d.Key.Length > 2 && d.Key[d.Key.Length - 2] == '_') ? d.Key.Substring(0, d.Key.Length - 2) : d.Key) switch
		{
			"brain" => Loc.T("xray.death_is_instant", "Death is instant"), 
			"heart" => Loc.T("xray.heart_stops_within_seconds", "Heart stops within seconds"), 
			"carotid" => Loc.T("xray.bleeds_out_in_under_a", "Bleeds out in under a minute"), 
			"femoral" => Loc.T("xray.bleeds_out_in_minutes_without", "Bleeds out in minutes without a tourniquet"), 
			"windpipe" => Loc.T("xray.choking_on_his_own_blood", "Choking on his own blood"), 
			"lung" => Loc.T("xray.lung_collapses_drowning_in_blood", "Lung collapses - drowning in blood"), 
			"liver" => Loc.T("xray.heavy_internal_bleeding", "Heavy internal bleeding"), 
			"kidney" => Loc.T("xray.internal_bleeding_slow_decline", "Internal bleeding, slow decline"), 
			"stomach" => Loc.T("xray.gut_wound_infection_agonising_death", "Gut wound - infection, agonising death"), 
			"intestines" => Loc.T("xray.gut_wound_sepsis_within_days", "Gut wound - sepsis within days"), 
			"bladder" => Loc.T("xray.painful_rarely_fatal", "Painful, rarely fatal"), 
			"skull" => Loc.T("xray.concussion_likely_brain_damage", "Concussion, likely brain damage"), 
			"jaw" => Loc.T("xray.cant_speak_or_eat_properly", "Can't speak or eat properly"), 
			"cervical" => Loc.T("xray.paralysed_from_the_neck_down", "Paralysed from the neck down"), 
			"spine" => Loc.T("xray.paralysed_below_the_wound", "Paralysed below the wound"), 
			"ribs" => Loc.T("xray.every_breath_hurts", "Every breath hurts"), 
			"sternum" => Loc.T("xray.crushed_chest_laboured_breathing", "Crushed chest, laboured breathing"), 
			"scapula" => Loc.T("xray.shoulder_weak_arm_hard_to", "Shoulder weak, arm hard to raise"), 
			"clavicle" => Loc.T("xray.cant_raise_the_arm", "Can't raise the arm"), 
			"humerus" => Loc.T("xray.arm_useless", "Arm useless"), 
			"forearm" => Loc.T("xray.cant_hold_a_weapon_in", "Can't hold a weapon in that hand"), 
			"hand" => Loc.T("xray.cant_grip", "Can't grip"), 
			"pelvis" => Loc.T("xray.cant_stand", "Can't stand"), 
			"femur" => Loc.T("xray.leg_cant_bear_weight", "Leg can't bear weight"), 
			"knee" => Loc.T("xray.leg_locked_cant_stand", "Leg locked - can't stand"), 
			"tibia" => Loc.T("xray.cant_put_weight_on_the", "Can't put weight on the leg"), 
			"foot" => Loc.T("xray.walks_with_a_limp", "Walks with a limp"), 
			"flesh" => Loc.T("xray.bleeds_but_nothing_vital", "Bleeds, but nothing vital"), 
			_ => null, 
		};
	}

	private void InfoHeader(string name, string sub, bool nemesis)
	{
		Theme.PanelRect(0.62700003f, 0.18299998f, 0.30299997f, 0.677f);
		(int, int, int) tuple = (nemesis ? Theme.Gold : Theme.Title);
		string text = name.ToUpperInvariant();
		float num = 0.44f;
		while (num > 0.3f && Theme.CapsWidth(text, num) > 0.27299997f)
		{
			num -= 0.02f;
		}
		float num2 = 0.7785f;
		UiDraw.TextFont(text, UiDraw.TitleFont, num2 - Theme.CapsWidth(text, num) / 2f - 0.0008f, 0.19099998f, num, tuple.Item1, tuple.Item2, tuple.Item3);
		sub = Fit(sub, 0.25f, 0.27299997f);
		UiDraw.Text(sub, num2 - Theme.MixedWidth(sub, 0.25f, 0.0222f) / 2f, 0.22899999f, 0.25f, Theme.Subtitle.r, Theme.Subtitle.g, Theme.Subtitle.b);
		FieldStart(0.26299998f);
	}

	private static string ManSub(Group g)
	{
		if (g.NemesisId == null)
		{
			if (g.FollowerOf == null)
			{
				return g.Sub;
			}
			return Loc.T("xray.rode_with", "Rode with {followerOf}", ("followerOf", g.FollowerOf));
		}
		return Loc.T("xray.nemesis", "Nemesis  -  {sub}", ("sub", g.Sub));
	}

	private void DrawManSummary(Group g)
	{
		InfoHeader(g.Name, ManSub(g), g.NemesisId != null);
		string text = ManStatus(g);
		g.Shots.Sum((XRayEntry s) => Math.Max(1, s.Pellets));
		g.Shots.Any((XRayEntry s) => s.WeaponClass == WeaponClass.Shotgun);
		Banner(VerdictText(text), StatusColor(text));
		List<DamageItem> list = _composite.Damage.ToList();
		Section(WoundsXray.ManTitle(Loc.T("xray.all_injuries", "ALL INJURIES"), g.Shots));
		TraumaMeter(list);
		InjuryList(list, 16, notes: false);
	}

	private void DrawShot(Group g, int index)
	{
		XRayEntry xRayEntry = g.Shots[index];
		XRayAnalysis analysis = xRayEntry.Analysis;
		bool blade = Anatomy.IsBlade(xRayEntry.WeaponClass);
		InfoHeader(g.Name, ManSub(g), g.NemesisId != null);
		string text = ShotVerdict(xRayEntry);
		Banner(VerdictText(text), StatusColor(text));
		if (analysis?.Main == null)
		{
			Section(Loc.T("xray.wound", "WOUND"));
			Theme.Body(Loc.T("xray.grazed", "Grazed {region}.", ("region", Anatomy.RegionText(Anatomy.RegionOfBone(xRayEntry.RecordedBoneId)))), _fx, _fy, 0.25f);
			return;
		}
		if (Anatomy.IsBlunt(xRayEntry.WeaponClass))
		{
			BlowsByRegion(xRayEntry, analysis);
		}
		else if (analysis.Main.Blunt)
		{
			BouncedOff(analysis.Main);
		}
		else
		{
			WoundTrack(WoundsXray.ShotPath(analysis.Main, xRayEntry), blade, xRayEntry.WeaponClass);
		}
		List<DamageItem> list = WoundsXray.ShotDamage(analysis.AllDamage.ToList(), xRayEntry);
		Section(WoundsXray.DamageTitle(Loc.T("xray.damage", "DAMAGE"), xRayEntry));
		TraumaMeter(list);
		InjuryList(list, 11, notes: false);
	}

	private string ManStatus(Group g)
	{
		if (g.NemesisId != null)
		{
			switch (_fateOf(g.NemesisId))
			{
			case NemesisFate.PresumedDead:
				return WoundsXray.ManStatus("PRESUMED DEAD", g.Shots);
			case NemesisFate.Dead:
				return WoundsXray.ManStatus("DEAD", g.Shots);
			case NemesisFate.CheatedDeath:
				if (!g.Shots.Any((XRayEntry s) => s.FatalShot))
				{
					return WoundsXray.ManStatus("HUNTING YOU", g.Shots);
				}
				return WoundsXray.ManStatus("CHEATED DEATH", g.Shots);
			case NemesisFate.Hunting:
				if (!g.Shots.Any((XRayEntry s) => s.FatalShot))
				{
					return WoundsXray.ManStatus("HUNTING YOU", g.Shots);
				}
				return WoundsXray.ManStatus("CHEATED DEATH", g.Shots);
			}
		}
		if (!g.Shots.Any((XRayEntry s) => s.Killed))
		{
			if (!g.Shots.Any((XRayEntry s) => s.KnockedOut))
			{
				return WoundsXray.ManStatus("SURVIVED", g.Shots);
			}
			return WoundsXray.ManStatus("KNOCKED OUT", g.Shots);
		}
		return WoundsXray.ManStatus("KILLED", g.Shots);
	}

	private string ShotVerdict(XRayEntry e)
	{
		if (e.NemesisId != null && (e.FatalShot || e.Killed))
		{
			NemesisFate nemesisFate = _fateOf(e.NemesisId);
			if (e.FatalShot && nemesisFate == NemesisFate.PresumedDead)
			{
				return WoundsXray.Verdict("PRESUMED DEAD", e);
			}
			if (nemesisFate == NemesisFate.CheatedDeath || nemesisFate == NemesisFate.Hunting)
			{
				if (!e.FatalShot)
				{
					return WoundsXray.Verdict("SURVIVED", e);
				}
				return WoundsXray.Verdict("HE SURVIVED THIS", e);
			}
		}
		if (Anatomy.IsBlunt(e.WeaponClass))
		{
			if (e.Blows != null && e.Blows.Count > 0 && e.Blows.All((Blow b) => b.Choke))
			{
				if (!e.FatalShot)
				{
					if (!e.Killed)
					{
						if (!e.KnockedOut)
						{
							return WoundsXray.Verdict("CHOKED", e);
						}
						return WoundsXray.Verdict("CHOKED OUT", e);
					}
					return WoundsXray.Verdict("DIED LATER", e);
				}
				return WoundsXray.Verdict("STRANGLED", e);
			}
			if (e.LeftForDead)
			{
				return WoundsXray.Verdict("STOMPED TO DEATH", e);
			}
			if (!e.FatalShot)
			{
				if (!e.Killed)
				{
					if (!e.KnockedOut)
					{
						return WoundsXray.Verdict("BEATEN", e);
					}
					return WoundsXray.Verdict("KNOCKED OUT", e);
				}
				return WoundsXray.Verdict("DIED LATER", e);
			}
			return WoundsXray.Verdict("BEATEN TO DEATH", e);
		}
		if (!e.FatalShot)
		{
			if (!e.Killed)
			{
				return WoundsXray.Verdict("SURVIVED", e);
			}
			return WoundsXray.Verdict("DIED LATER", e);
		}
		return WoundsXray.Verdict("KILLING SHOT", e);
	}

	private static (int r, int g, int b) StatusColor(string status)
	{
		switch (status)
		{
		case "STOMPED TO DEATH":
		case "KILLING SHOT":
		case "KILLED":
		case "DEAD":
		case "BEATEN TO DEATH":
			return Theme.Blood;
		case "PRESUMED DEAD":
		case "KNOCKED OUT":
		case "DIED LATER":
			return Theme.Warn;
		case "HE SURVIVED THIS":
		case "CHEATED DEATH":
		case "HUNTING YOU":
			return Theme.Gold;
		default:
			return Theme.Good;
		}
	}

	private static (int r, int g, int b) SeverityColor(Severity s)
	{
		return s switch
		{
			Severity.Fatal => (r: 255, g: 75, b: 60), 
			Severity.Critical => (r: 240, g: 120, b: 60), 
			Severity.Severe => (r: 230, g: 175, b: 75), 
			Severity.Moderate => (r: 220, g: 210, b: 160), 
			_ => (r: 190, g: 185, b: 175), 
		};
	}

	private static string RoundName(WeaponClass w, AmmoKind a)
	{
		string text = Round(w);
		object obj;
		switch (a)
		{
		case AmmoKind.Slug:
			return Loc.T("xray.round.slug", "Shotgun Slug");
		case AmmoKind.Incendiary:
			return Loc.T("xray.round.incendiary", "Incendiary Buckshot");
		case AmmoKind.MachineGun:
			return Loc.T("xray.round.machine_gun", "Machine-gun round");
		case AmmoKind.FireArrow:
			return Loc.T("xray.round.fire_arrow", "Fire Arrow");
		case AmmoKind.PoisonArrow:
			return Loc.T("xray.round.poison_arrow", "Poison Arrow");
		case AmmoKind.SmallGameArrow:
			return Loc.T("xray.round.small_game_arrow", "Small Game Arrow");
		case AmmoKind.ImprovedArrow:
			return Loc.T("xray.round.improved_arrow", "Improved Arrow");
		default:
			obj = null;
			break;
		case AmmoKind.Explosive:
			obj = Loc.T("xray.ammo.explosive", "Explosive");
			break;
		case AmmoKind.HighVelocity:
			obj = Loc.T("xray.ammo.high_velocity", "High Velocity");
			break;
		case AmmoKind.Express:
			obj = Loc.T("xray.ammo.express", "Express");
			break;
		case AmmoKind.SplitPoint:
			obj = Loc.T("xray.ammo.split_point", "Split Point");
			break;
		}
		string text2 = (string)obj;
		if (text2 == null)
		{
			return text;
		}
		string item = ((Loc.Code == "en") ? CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.ToLowerInvariant()) : text);
		return Loc.T("xray.round.ammo_round", "{ammo} {round}", ("ammo", text2), ("round", item));
	}

	private static string Round(WeaponClass w)
	{
		return w switch
		{
			WeaponClass.Pistol => Loc.T("xray.pistol_cartridge", "Pistol cartridge"), 
			WeaponClass.Revolver => Loc.T("xray.revolver_cartridge", "Revolver cartridge"), 
			WeaponClass.Repeater => Loc.T("xray.repeater_cartridge", "Repeater cartridge"), 
			WeaponClass.Rifle => Loc.T("xray.rifle_cartridge", "Rifle cartridge"), 
			WeaponClass.Sniper => Loc.T("xray.high_velocity_rifle_round", "High-velocity rifle round"), 
			WeaponClass.Shotgun => Loc.T("xray.buckshot", "Buckshot"), 
			WeaponClass.Stab => Loc.T("xray.blade_thrust", "Blade - thrust"), 
			WeaponClass.Slash => Loc.T("xray.blade_slash", "Blade - slash"), 
			WeaponClass.Chop => Loc.T("xray.heavy_blade_chop", "Heavy blade - chop"), 
			WeaponClass.Blast => Loc.T("xray.explosion_shrapnel", "Explosion - shrapnel"), 
			WeaponClass.Burn => Loc.T("xray.fire", "Fire"), 
			WeaponClass.Blunt => Loc.T("xray.fists", "Fists"), 
			_ => Loc.T("xray.arrow_2", "Arrow"), 
		};
	}

	internal static string PrettyWeapon(string enumName)
	{
		if (string.IsNullOrEmpty(enumName) || enumName.StartsWith("0x"))
		{
			return Loc.T("xray.unknown_weapon", "Unknown weapon");
		}
		List<string> list = (from Match m in Regex.Matches(enumName, "[A-Z][a-z0-9]*")
			select m.Value).ToList();
		if (list.Count > 1 && list[0] == "Turret")
		{
			string text = string.Join(" ", list.Skip(1));
			if (!text.EndsWith("Cannon"))
			{
				return Loc.T("xray.gun_name", "{gun} gun", ("gun", text));
			}
			return Tidy(text);
		}
		if (list.Count >= 2)
		{
			return string.Join(" ", list.Skip(1)) + " " + list[0];
		}
		return enumName;
	}

	private static string Tidy(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1).ToLowerInvariant();
		}
		return s;
	}

	private static string Capitalize(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1);
		}
		return s;
	}

	private static string Short(string region)
	{
		return (region ?? "").Replace("the front of the ", "").Replace("the ", "");
	}

	private void DrawFooter()
	{
		if (_confirmClear)
		{
			Theme.Footer(0.868f, Loc.T("xray.confirm_clear", "Press Delete again to erase the whole X-ray log"), warn: true);
		}
		else if (XPad.RecentlyUsed)
		{
			Theme.Footer(0.868f, Theme.Hints(("D-pad", Theme.HintNavigate), ("LS", Theme.HintTop), ("A", XProfile), ("Start", Theme.HintSettings), ("LB/RB", XHumansAnimals), ("Right stick", XRotate), ("LT/RT", Theme.HintZoom), ("Y", XSpin), ("RS", XReset), ("X", "Arthur"), ("B", Theme.HintClose)));
		}
		else
		{
			Theme.Footer(0.868f, Theme.Hints(("Up/Down", Theme.HintNavigate), ("Ctrl+Up", Theme.HintTop), ("Enter", XProfile), ("O", Theme.HintSettings), ("Q/E", XHumansAnimals), ("A/D W/S", XRotate), ("Z/X", Theme.HintZoom), ("Space", XSpin), ("R", XReset)) + (DebugOn ? "     F  Detail     K  Calibrate     Del  Clear" : "") + "     Backspace  " + Theme.HintClose);
		}
	}

	private static string VerdictText(string v)
	{
		return v switch
		{
			"KILLING SHOT" => Loc.T("xray.verdict.killing_shot", "KILLING SHOT"), 
			"KILLED" => Loc.T("xray.verdict.killed", "KILLED"), 
			"DEAD" => Loc.T("xray.verdict.dead", "DEAD"), 
			"BEATEN TO DEATH" => Loc.T("xray.verdict.beaten_to_death", "BEATEN TO DEATH"), 
			"STOMPED TO DEATH" => Loc.T("xray.verdict.stomped_to_death", "STOMPED TO DEATH"), 
			"STRANGLED" => Loc.T("xray.verdict.strangled", "STRANGLED"), 
			"PRESUMED DEAD" => Loc.T("xray.verdict.presumed_dead", "PRESUMED DEAD"), 
			"DIED LATER" => Loc.T("xray.verdict.died_later", "DIED LATER"), 
			"KNOCKED OUT" => Loc.T("xray.verdict.knocked_out", "KNOCKED OUT"), 
			"CHOKED OUT" => Loc.T("xray.verdict.choked_out", "CHOKED OUT"), 
			"CHOKED" => Loc.T("xray.verdict.choked", "CHOKED"), 
			"BEATEN" => Loc.T("xray.verdict.beaten", "BEATEN"), 
			"HE SURVIVED THIS" => Loc.T("xray.verdict.he_survived_this", "HE SURVIVED THIS"), 
			"CHEATED DEATH" => Loc.T("xray.verdict.cheated_death", "CHEATED DEATH"), 
			"HUNTING YOU" => Loc.T("xray.verdict.hunting_you", "HUNTING YOU"), 
			"SURVIVED" => Loc.T("xray.verdict.survived", "SURVIVED"), 
			_ => v, 
		};
	}

	private static string BlowRegionText(string r)
	{
		return r switch
		{
			"face" => Loc.T("xray.blow.face", "face"), 
			"throat" => Loc.T("xray.blow.throat", "throat"), 
			"chest" => Loc.T("xray.blow.chest", "chest"), 
			"stomach" => Loc.T("xray.blow.stomach", "stomach"), 
			"back" => Loc.T("xray.blow.back", "back"), 
			"left arm" => Loc.T("xray.blow.left_arm", "left arm"), 
			"right arm" => Loc.T("xray.blow.right_arm", "right arm"), 
			"left leg" => Loc.T("xray.blow.left_leg", "left leg"), 
			"right leg" => Loc.T("xray.blow.right_leg", "right leg"), 
			"body" => Loc.T("xray.blow.body", "body"), 
			_ => r, 
		};
	}
}

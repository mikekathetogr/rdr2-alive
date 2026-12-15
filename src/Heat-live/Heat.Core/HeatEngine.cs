using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Heat.Core;

internal sealed class HeatEngine
{
	public const string ModVersion = "0.1.3";

	public const string Format = "KATHETO.Heat.save";

	public const int SchemaVersion = 1;

	public static readonly Dictionary<string, int> ActionGrudge = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
	{
		{ "burn_shop", 20 },
		{ "kill_10", 15 },
		{ "hold_lieutenant", 15 },
		{ "public_execution", 20 },
		{ "rob_caravan", 10 },
		{ "take_town", 30 },
		{ "kill_boss", 40 },
		{ "kill_lieutenant", 25 },
		{ "kill_member", 5 },
		{ "high_tension", 0 }
	};

	public static readonly string[] TurningKinds = new string[5] { "take_town", "kill_lieutenant", "kill_boss", "burn_shop", "high_tension" };

	public readonly HeatConfig Cfg;

	public float PlayerX;

	public float PlayerY;

	public bool PlayerKnown;

	public int TipsSent;

	public int TipsHeldBack;

	public readonly HeatSaveStore Store;

	public IWorldBus World = new NoWorldBus();

	public IIntelBus Intel = new NoIntelBus();

	public Action<string, string> Log = delegate
	{
	};

	public ulong Seed;

	public int Day = 1;

	public int Hour = 12;

	public int LocalAnchorTickDay = -1;

	public int SquadSize;

	public int Seq;

	public bool Lookouts;

	public bool Asleep;

	public int Minute;

	public int RealMs;

	public int WakeGraceUntilGameMin = -1;

	public int WakeGraceUntilRealMs = int.MinValue;

	public readonly List<GangHeat> Gangs = new List<GangHeat>();

	public readonly List<HitSquad> Squads = new List<HitSquad>();

	public readonly List<Sleeper> Sleepers = new List<Sleeper>();

	public readonly List<Vendetta> Vendettas = new List<Vendetta>();

	public readonly List<NewsItem> News = new List<NewsItem>();

	public readonly List<DiceRoll> Rolls = new List<DiceRoll>();

	public readonly List<TraceEntry> Trace = new List<TraceEntry>();

	public readonly List<string> LoadProblems = new List<string>();

	public string LoadSource = "fresh";

	public string CorruptCopy;

	public bool Dirty;

	private static readonly HashSet<string> SquadStates = new HashSet<string> { "pending", "warned", "held", "arrived", "defeated", "fled", "called_off" };

	private static readonly HashSet<string> SleeperStates = new HashSet<string> { "hidden", "struck", "exposed", "captured", "dead", "gone" };

	public static bool IsTurning(string kind)
	{
		return TurningKinds.Any((string k) => string.Equals(k, kind, StringComparison.OrdinalIgnoreCase));
	}

	public void SetPlayer(float x, float y)
	{
		if (!float.IsNaN(x) && !float.IsNaN(y) && !float.IsInfinity(x) && !float.IsInfinity(y) && (x != 0f || y != 0f))
		{
			PlayerX = x;
			PlayerY = y;
			PlayerKnown = true;
		}
	}

	public int LeadCapM()
	{
		int leadsMaxDistM = Cfg.LeadsMaxDistM;
		if (leadsMaxDistM >= 100)
		{
			if (leadsMaxDistM <= 1500)
			{
				return leadsMaxDistM;
			}
			return 1500;
		}
		return 100;
	}

	private bool PlaceInRange(string place)
	{
		PlacePoint placePoint = Pools.PointOf(place);
		if (placePoint == null)
		{
			return false;
		}
		double num = placePoint.X - PlayerX;
		double num2 = placePoint.Y - PlayerY;
		double num3 = LeadCapM();
		return num * num + num2 * num2 <= num3 * num3;
	}

	public HeatEngine(HeatConfig cfg, HeatSaveStore store)
	{
		Cfg = cfg ?? HeatConfig.Defaults();
		Store = store;
	}

	private static bool Same(string a, string b)
	{
		return string.Equals(a ?? "", b ?? "", StringComparison.OrdinalIgnoreCase);
	}

	public GangHeat G(string gang)
	{
		return Gangs.FirstOrDefault((GangHeat g) => Same(g.Gang, gang));
	}

	private string NextId(string prefix)
	{
		int num = ++Seq;
		return prefix + num;
	}

	public void NewWorld(ulong seed)
	{
		Seed = ((seed == 0L) ? 1 : seed);
		Gangs.Clear();
		Squads.Clear();
		Sleepers.Clear();
		Vendettas.Clear();
		News.Clear();
		Rolls.Clear();
		Seq = 0;
		SquadSize = 0;
		Lookouts = false;
		foreach (string gang in Cfg.Gangs)
		{
			Gangs.Add(new GangHeat
			{
				Gang = gang,
				Grudge = HeatRng.Range(Seed, "grudge0:" + gang, 0, 0, 0, 10),
				Tension = HeatRng.Range(Seed, "tension0:" + gang, 0, 0, 0, 10)
			});
		}
		Dirty = true;
		Note("SEED", "heat seeded: " + string.Join(", ", Gangs.Select((GangHeat g) => g.Gang + " grudge=" + g.Grudge + " tension=" + g.Tension)) + " (seed " + Seed.ToString("X16") + ")");
	}

	public string AddGrudge(string gang, int delta, string reason)
	{
		GangHeat gangHeat = G(gang);
		if (gangHeat == null)
		{
			return "unknown gang '" + gang + "'";
		}
		reason = (reason ?? "").Trim();
		if (delta == 0 && ActionGrudge.TryGetValue(reason, out var value))
		{
			delta = value;
		}
		if (delta == 0)
		{
			return "delta is 0 and '" + reason + "' is not a known action";
		}
		ApplyGrudge(gangHeat, delta, reason);
		BusNote("The " + Pools.GangName(gangHeat.Gang) + ((delta > 0) ? " grudge against you grows" : " cool off a little") + ((reason.Length > 0) ? (" (" + reason.Replace('_', ' ') + ").") : "."));
		if (delta > 0 && IsTurning(reason) && reason != "high_tension")
		{
			Turning(gangHeat, reason.ToLowerInvariant(), "", addGrudge: false);
		}
		CheckThreshold(gangHeat);
		return "ok";
	}

	private void ApplyGrudge(GangHeat g, int delta, string reason)
	{
		int grudge = g.Grudge;
		g.Grudge = HeatRng.Clamp(g.Grudge + delta, 0, 100);
		if (delta > 0)
		{
			g.Tension = HeatRng.Clamp(g.Tension + delta / 2, 0, 100);
		}
		Dirty = true;
		Note("GRUDGE", g.Gang + " " + grudge + " -> " + g.Grudge + " (" + ((delta > 0) ? "+" : "") + delta + " " + reason + ") tension=" + g.Tension);
	}

	private void CheckThreshold(GangHeat g)
	{
		if (g.Grudge < Cfg.SquadGrudgeThreshold)
		{
			g.ThresholdSquadArmed = true;
		}
		else if (g.ThresholdSquadArmed && OpenSquad(g.Gang) == null)
		{
			g.ThresholdSquadArmed = false;
			ScheduleSquad(g, "grudge " + g.Grudge);
			ProcessTimed();
		}
	}

	public void SetTension(string gang, int value)
	{
		GangHeat gangHeat = G(gang);
		if (gangHeat != null)
		{
			gangHeat.Tension = HeatRng.Clamp(value, 0, 100);
			Dirty = true;
		}
	}

	public string TriggerTurningPoint(string gang, string kind, string detail)
	{
		GangHeat gangHeat = G(gang);
		if (gangHeat == null)
		{
			return "unknown gang '" + gang + "'";
		}
		kind = (kind ?? "").Trim().ToLowerInvariant();
		if (!IsTurning(kind))
		{
			return "unknown turning point '" + kind + "' (" + string.Join(", ", TurningKinds) + ")";
		}
		string result = Turning(gangHeat, kind, detail ?? "", addGrudge: true);
		CheckThreshold(gangHeat);
		return result;
	}

	private string Turning(GangHeat g, string kind, string detail, bool addGrudge)
	{
		if (addGrudge && ActionGrudge[kind] > 0)
		{
			ApplyGrudge(g, ActionGrudge[kind], kind);
		}
		bool highAlert = g.HighAlert;
		g.HighAlert = true;
		if (!highAlert)
		{
			g.AlertSinceDay = Day;
		}
		g.AlertUntilDay = Math.Max(g.AlertUntilDay, Day + Cfg.AlertDays);
		g.TurningPoints++;
		g.LastTurningPoint = kind;
		Dirty = true;
		StringBuilder stringBuilder = new StringBuilder("ok: " + g.Gang + " on 24/7 high alert until day " + g.AlertUntilDay);
		HitSquad hitSquad = OpenSquad(g.Gang);
		if (hitSquad == null)
		{
			hitSquad = ScheduleSquad(g, kind);
		}
		stringBuilder.Append("; hit squad " + hitSquad.Id + " (" + hitSquad.Size + " men, warning day " + hitSquad.WarnDay + ", strike from day " + hitSquad.StrikeDay + ")");
		int num = SeedSleepers(g);
		stringBuilder.Append("; sleepers +" + num + " (" + Sleepers.Count((Sleeper s) => s.Hidden && Same(s.Gang, g.Gang)) + " hidden in " + Cfg.Town + ")");
		if (kind == "kill_boss" || kind == "kill_lieutenant")
		{
			Vendetta vendetta = ScheduleRevenge(g.Gang, detail, (kind == "kill_boss") ? "boss" : "lieutenant");
			if (vendetta != null)
			{
				stringBuilder.Append("; vendetta " + vendetta.Id);
			}
		}
		Note("TURN", g.Gang + " " + kind + ((detail.Length > 0) ? (" (" + detail + ")") : "") + " -> " + stringBuilder);
		BusNote("Turning point with the " + Pools.GangName(g.Gang) + ": " + kind.Replace('_', ' ') + ((detail.Length > 0) ? (" (" + detail + ")") : "") + ". They will not forget. Watch every face in " + Cfg.Town + ", day and night.");
		ProcessTimed();
		return stringBuilder.ToString();
	}

	public HitSquad OpenSquad(string gang)
	{
		return Squads.FirstOrDefault((HitSquad s) => s.Open && Same(s.Gang, gang));
	}

	private HitSquad ScheduleSquad(GangHeat g, string reason)
	{
		int size = HeatRng.Clamp(Cfg.SquadMin + g.Grudge / 20 + g.SquadsSent, Cfg.SquadMin, Cfg.SquadMax);
		int num = HeatRng.Range(Seed, "squadlead:" + g.Gang, Day, g.SquadsSent, Cfg.WarnLeadDaysMin, Cfg.WarnLeadDaysMax);
		HitSquad hitSquad = new HitSquad
		{
			Id = NextId(g.Gang + ".hs"),
			Gang = g.Gang,
			Reason = reason,
			Size = size,
			CreatedDay = Day,
			WarnDay = Day,
			StrikeDay = Day + num,
			Target = ((HeatRng.Roll(Seed, "squadtarget:" + g.Gang, Day, g.SquadsSent) < 50) ? "you" : "hideout"),
			LedBy = "a " + Pools.GangName(g.Gang) + " lieutenant's gunman (the boss never rides himself)",
			BossRides = false
		};
		g.SquadsSent++;
		Squads.Add(hitSquad);
		Dirty = true;
		Note("SQUAD", "scheduled " + hitSquad.Id + " size=" + hitSquad.Size + " target=" + hitSquad.Target + " warn=d" + hitSquad.WarnDay + " strike>=d" + hitSquad.StrikeDay + " reason=" + reason);
		return hitSquad;
	}

	private void ProcessSquads()
	{
		foreach (HitSquad item in Squads.Where((HitSquad x) => x.Open).ToList())
		{
			if (item.State == "pending")
			{
				if (Day >= item.WarnDay)
				{
					item.State = "warned";
					item.WarnedOn = Day;
					item.WarningText = Pools.Pick(Pools.Warnings, Seed, "warn:" + item.Id, Day, 0) + ": " + item.Size + " " + Pools.GangName(item.Gang) + " guns are coming for " + ((item.Target == "you") ? "you" : "your hideout") + " within " + Math.Max(1, item.StrikeDay - Day) + " day(s).";
					AddNews("warning", item.WarningText, item.Gang, -1);
					Note("SQUAD", item.Id + " warned: " + item.WarningText);
					BusNote(item.WarningText);
					Dirty = true;
				}
			}
			else
			{
				if (Day < item.StrikeDay || Day <= item.WarnedOn)
				{
					continue;
				}
				if (Asleep)
				{
					if (!Lookouts)
					{
						if (item.State != "held")
						{
							item.State = "held";
							Note("SQUAD", item.Id + " held: you are asleep and nobody keeps watch - they wait until you are up (never a silent ambush in your sleep)");
							Dirty = true;
						}
						continue;
					}
					item.LookoutWoke = true;
					AddNews("lookout", "Your lookout shakes you awake: " + item.Size + " " + Pools.GangName(item.Gang) + " riders coming for " + ((item.Target == "you") ? "you" : "the hideout") + "!", item.Gang, -1);
					Note("SQUAD", item.Id + " lookout woke you before the raid");
				}
				if (InWakeGrace())
				{
					if (item.DeferLoggedUntil != WakeGraceUntilGameMin)
					{
						item.DeferLoggedUntil = WakeGraceUntilGameMin;
						Note("SQUAD", item.Id + " deferred: wake grace (" + Cfg.SquadGraceRealMs + " real ms / " + Cfg.SquadGraceGameHours + " game hours) until game min " + WakeGraceUntilGameMin);
					}
					continue;
				}
				item.State = "arrived";
				item.ArrivedOn = Day;
				AddNews("raid", "Hit squad: " + item.Size + " " + Pools.GangName(item.Gang) + " guns hit " + ((item.Target == "you") ? "you" : "your hideout") + ", led by " + item.LedBy + ".", item.Gang, -1);
				Note("SQUAD", item.Id + " arrived (" + item.Size + " men, target " + item.Target + ")");
				BusNote("A " + Pools.GangName(item.Gang) + " hit squad of " + item.Size + " came for " + ((item.Target == "you") ? "you" : "your hideout") + ".");
				Dirty = true;
			}
		}
	}

	private int SeedSleepers(GangHeat g)
	{
		int num = HeatRng.Range(Seed, "sleepers:" + g.Gang, Day, g.TurningPoints, Cfg.SleepersMin, Cfg.SleepersMax);
		int num2 = Sleepers.Count((Sleeper s) => s.Hidden && Same(s.Gang, g.Gang) && Same(s.Town, Cfg.Town));
		int num3 = 0;
		for (int i = num2; i < num; i++)
		{
			Sleeper sleeper = new Sleeper
			{
				Id = NextId(g.Gang + ".sl"),
				Gang = g.Gang,
				Town = Cfg.Town,
				CreatedDay = Day
			};
			sleeper.Cover = Pools.Pick(Pools.Covers, Seed, "cover:" + sleeper.Id, Day, i);
			Sleepers.Add(sleeper);
			num3++;
			Note("SLEEPER", "planted " + sleeper.Id + " as '" + sleeper.Cover + "' in " + sleeper.Town + " (no marker)");
		}
		if (num3 > 0)
		{
			Dirty = true;
		}
		return num3;
	}

	public int Penalty(int squad)
	{
		if (squad <= 0)
		{
			return 0;
		}
		return squad switch
		{
			1 => Cfg.SquadPenalty1, 
			2 => Cfg.SquadPenalty2, 
			_ => Cfg.SquadPenalty3, 
		};
	}

	public int StrikeChance(GangHeat g, int squad)
	{
		return HeatRng.Clamp(Cfg.StrikeBase + g.Grudge * 4 / 10 + g.Tension * 3 / 10 + (g.HighAlert ? 10 : 0) - Penalty(squad), Cfg.StrikeMin, Cfg.StrikeMax);
	}

	public int InterceptChance(int squad)
	{
		if (squad > 0)
		{
			return Math.Min(Cfg.InterceptMax, squad * Cfg.InterceptPerMan);
		}
		return 0;
	}

	public SleeperCheck CheckSleeper(string town, int squadSize)
	{
		town = (string.IsNullOrWhiteSpace(town) ? Cfg.Town : town.Trim());
		int num = ((squadSize < 0) ? SquadSize : HeatRng.Clamp(squadSize, 0, 10));
		SleeperCheck sleeperCheck = new SleeperCheck
		{
			Squad = num
		};
		List<Sleeper> list = Sleepers.Where((Sleeper s) => s.Hidden && Same(s.Town, town)).ToList();
		if (list.Count == 0)
		{
			sleeperCheck.Text = "no hidden sleepers in " + town;
			return sleeperCheck;
		}
		Sleeper sleeper = (from s in list
			orderby G(s.Gang)?.Grudge ?? 0 descending, s.CreatedDay
			select s).ThenBy((Sleeper s) => s.Id, StringComparer.Ordinal).First();
		GangHeat gangHeat = G(sleeper.Gang) ?? new GangHeat
		{
			Gang = sleeper.Gang
		};
		int salt = sleeper.Attempts++;
		int num2 = StrikeChance(gangHeat, num);
		int num3 = HeatRng.Roll(Seed, "sleeper:" + sleeper.Id, Day, salt);
		bool flag = num3 < num2;
		sleeperCheck.Sleeper = sleeper;
		sleeperCheck.Roll = num3;
		sleeperCheck.StrikeChance = num2;
		sleeperCheck.Grudge = gangHeat.Grudge;
		sleeperCheck.Tension = gangHeat.Tension;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("roll=").Append(num3).Append(" vs strikeChance=")
			.Append(num2)
			.Append(flag ? " -> strike" : " -> hesitate")
			.Append("; grudge=")
			.Append(gangHeat.Grudge)
			.Append(" tension=")
			.Append(gangHeat.Tension)
			.Append(" squad=")
			.Append(num)
			.Append(" alert=")
			.Append(gangHeat.HighAlert ? 1 : 0)
			.Append(" penalty=")
			.Append(Penalty(num));
		if (!flag)
		{
			sleeperCheck.Outcome = "hesitate";
			sleeperCheck.Text = "nothing happened (the " + sleeper.Cover + " let you pass this time)";
		}
		else if (num > 0)
		{
			int num4 = InterceptChance(num);
			int num5 = HeatRng.Roll(Seed, "intercept:" + sleeper.Id, Day, salt);
			bool flag2 = num5 < num4;
			stringBuilder.Append("; intercept roll=").Append(num5).Append(" vs interceptChance=")
				.Append(num4)
				.Append(flag2 ? " -> intercepted" : " -> missed");
			if (flag2)
			{
				sleeperCheck.Outcome = "intercepted";
				sleeper.State = "exposed";
				sleeperCheck.Text = "your crew spotted the " + sleeper.Cover + " reaching for his gun - a " + Pools.GangName(sleeper.Gang) + " sleeper";
			}
			else
			{
				sleeperCheck.Outcome = "strike";
				sleeper.State = "struck";
				sleeperCheck.Text = "the " + sleeper.Cover + " turns on you - a " + Pools.GangName(sleeper.Gang) + " sleeper";
			}
		}
		else
		{
			sleeperCheck.Outcome = "strike";
			sleeper.State = "struck";
			sleeperCheck.Text = "the " + sleeper.Cover + " turns on you - a " + Pools.GangName(sleeper.Gang) + " sleeper";
		}
		sleeperCheck.Trace = stringBuilder.ToString();
		AddRoll("sleeper", sleeper.Id, sleeperCheck.Trace);
		if (sleeperCheck.Outcome != "hesitate")
		{
			BusNote("In " + town + " " + sleeperCheck.Text + ".");
		}
		Dirty = true;
		return sleeperCheck;
	}

	public string CaptureSleeper(string sleeperId)
	{
		Sleeper sleeper = Sleepers.FirstOrDefault((Sleeper x) => Same(x.Id, sleeperId));
		if (sleeper == null)
		{
			return "unknown sleeper '" + sleeperId + "'";
		}
		if (sleeper.State == "dead")
		{
			return "dead (dead stays dead)";
		}
		if (sleeper.State == "captured")
		{
			return "already captured";
		}
		if (sleeper.State == "gone")
		{
			return "he is gone (the alert ended)";
		}
		if (sleeper.Hidden)
		{
			return "still hidden - you do not know he is a sleeper yet";
		}
		sleeper.State = "captured";
		Dirty = true;
		string text = PushIntelClue(sleeper);
		Note("CAPTURE", sleeper.Id + " (" + sleeper.Cover + ") captured alive; intel: " + text);
		BusNote("Took a " + Pools.GangName(sleeper.Gang) + " sleeper alive (" + sleeper.Cover + "). He talked about who sent him.");
		return "ok: captured " + sleeper.Id + "; intel: " + text;
	}

	private string PushIntelClue(Sleeper s)
	{
		try
		{
			if (Intel == null || !Intel.Available)
			{
				return "Intel not loaded (kept in Heat's trace only)";
			}
			string text = null;
			int tier = 1;
			string[] array = (Intel.Query("hierarchy", s.Gang) ?? "").Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				Dictionary<string, string> d = Fields(array[i]);
				if (!(Get(d, "alive") != "true") && !(Get(d, "role") != "lieutenant"))
				{
					int.TryParse(Get(d, "tier"), out var result);
					text = Get(d, "id");
					tier = HeatRng.Clamp(result + 1, 1, 2);
					if (result < 2)
					{
						break;
					}
				}
			}
			if (text == null)
			{
				text = Get(Fields(Intel.Query("boss", s.Gang) ?? ""), "id");
				if (string.IsNullOrEmpty(text))
				{
					text = s.Gang + ".boss";
				}
				tier = 1;
			}
			string text2 = Intel.AddClue(text, tier, "sleeper:" + s.Id, null, isLie: false) ?? "no answer";
			return (text2 == "ok") ? ("ok (" + text + " tier " + tier + ")") : text2;
		}
		catch (Exception ex)
		{
			Log("ERROR", "Intel.AddClue: " + ex.Message);
			return "Intel error: " + ex.Message;
		}
	}

	internal static Dictionary<string, string> Fields(string row)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string[] array = (row ?? "").Split(';');
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (num > 0)
			{
				dictionary[text.Substring(0, num).Trim()] = text.Substring(num + 1).Trim();
			}
		}
		return dictionary;
	}

	private static string Get(Dictionary<string, string> d, string k)
	{
		if (!d.TryGetValue(k, out var value))
		{
			return "";
		}
		return value;
	}

	public int RevengeChance(string role)
	{
		string text = (role ?? "").ToLowerInvariant();
		if (!(text == "boss"))
		{
			if (text == "lieutenant")
			{
				return Cfg.RevengeLieutenant;
			}
			return Cfg.RevengeMember;
		}
		return Cfg.RevengeBoss;
	}

	public string RecordKill(string gang, string victim, string role)
	{
		GangHeat gangHeat = G(gang);
		if (gangHeat == null)
		{
			return "unknown gang '" + gang + "'";
		}
		role = (role ?? "member").Trim().ToLowerInvariant();
		if (role == "boss")
		{
			return TriggerTurningPoint(gang, "kill_boss", victim);
		}
		if (role == "lieutenant")
		{
			return TriggerTurningPoint(gang, "kill_lieutenant", victim);
		}
		ApplyGrudge(gangHeat, ActionGrudge["kill_member"], "kill_member");
		Vendetta vendetta = ScheduleRevenge(gang, victim, "member");
		CheckThreshold(gangHeat);
		return "ok: grudge " + gangHeat.Grudge + ((vendetta != null) ? ("; vendetta " + vendetta.Id + " due day " + vendetta.DueDay) : "; no vendetta");
	}

	private Vendetta ScheduleRevenge(string gang, string victim, string role)
	{
		victim = (string.IsNullOrWhiteSpace(victim) ? (gang + "." + role) : victim.Trim());
		if (Vendettas.Any((Vendetta v) => Same(v.VictimId, victim)))
		{
			Note("REVENGE", "already a vendetta for " + victim);
			return null;
		}
		int num = RevengeChance(role);
		int num2 = HeatRng.Roll(Seed, "revenge:" + victim, Day, 0);
		bool flag = num2 < num;
		AddRoll("revenge", victim, "roll=" + num2 + " vs revengeChance=" + num + (flag ? " -> vendetta" : " -> nobody comes") + "; role=" + role);
		if (!flag)
		{
			return null;
		}
		string text = VictimName(gang, victim);
		string text2 = (text.Contains(' ') ? text.Substring(text.LastIndexOf(' ') + 1) : "");
		Vendetta vendetta = new Vendetta
		{
			Id = NextId(gang + ".v"),
			Gang = gang,
			VictimId = victim,
			VictimName = text,
			VictimRole = role,
			CreatedDay = Day,
			Relation = Pools.Pick(Pools.Relations, Seed, "rel:" + victim, Day, 0),
			DueDay = Day + HeatRng.Range(Seed, "revdays:" + victim, Day, 0, Cfg.RevengeDaysMin, Cfg.RevengeDaysMax)
		};
		string text3 = Pools.Pick(Pools.First, Seed, "avenger:" + victim, Day, 0);
		vendetta.Avenger = (((vendetta.Relation == "brother" || vendetta.Relation == "son" || vendetta.Relation == "cousin") && text2.Length > 0) ? (text3 + " " + text2) : text3);
		Vendettas.Add(vendetta);
		Dirty = true;
		Note("REVENGE", "scheduled " + vendetta.Id + ": " + vendetta.Avenger + " (" + vendetta.Relation + " of " + vendetta.VictimName + ") due day " + vendetta.DueDay);
		BusNote("Somebody will want blood for " + vendetta.VictimName + ".");
		return vendetta;
	}

	private string VictimName(string gang, string victim)
	{
		try
		{
			if (Intel != null && Intel.Available && victim.IndexOf('.') > 0)
			{
				string[] array = (Intel.Query("hierarchy", gang) ?? "").Split('\n');
				for (int i = 0; i < array.Length; i++)
				{
					Dictionary<string, string> d = Fields(array[i]);
					if (Same(Get(d, "id"), victim) && Get(d, "name").Length > 0)
					{
						return Get(d, "name");
					}
				}
			}
		}
		catch
		{
		}
		return victim;
	}

	private void ProcessVendettas()
	{
		foreach (Vendetta item in Vendettas.Where((Vendetta x) => x.State == "pending" && Day >= x.DueDay).ToList())
		{
			item.State = "arrived";
			string text = item.Avenger + ", " + item.VictimName + "'s " + item.Relation + ", rode into " + Cfg.Town + " asking for you by name.";
			AddNews("vendetta", text, item.Gang, -1);
			Note("REVENGE", item.Id + " arrived on day " + Day + ": " + text);
			BusNote(text);
			Dirty = true;
		}
	}

	public NewsItem AddNews(string kind, string text, string gang, int deadline)
	{
		NewsItem newsItem = new NewsItem
		{
			Id = NextId("n"),
			Kind = kind,
			Text = text,
			Gang = (gang ?? ""),
			Day = Day,
			Deadline = deadline
		};
		News.Add(newsItem);
		while (News.Count > Cfg.NewsKept)
		{
			NewsItem item = News.FirstOrDefault((NewsItem x) => x.State != "open") ?? News[0];
			News.Remove(item);
		}
		Dirty = true;
		return newsItem;
	}

	private void DailyNews()
	{
		int num = HeatRng.Roll(Seed, "news", Day, 0);
		if (num >= Cfg.NewsChancePerDay || Gangs.Count == 0)
		{
			return;
		}
		GangHeat gangHeat = Gangs[HeatRng.Range(Seed, "newsgang", Day, 0, 0, Gangs.Count - 1)];
		int deadline = Day + HeatRng.Range(Seed, "newsdl", Day, 0, Cfg.NewsDeadlineMin, Cfg.NewsDeadlineMax);
		string text = Pools.Pick(Pools.Targets, Seed, "newst", Day, 0);
		string text2 = Pools.Pick(Pools.Places, Seed, "newsp", Day, 0);
		if (Cfg.LeadsMaxDistEnabled)
		{
			bool flag = PlayerKnown && PlaceInRange(text2);
			int num2 = 1;
			while (PlayerKnown && !flag && num2 <= 20)
			{
				text2 = Pools.Pick(Pools.Places, Seed, "newsp", Day, num2);
				flag = PlaceInRange(text2);
				num2++;
			}
			if (PlayerKnown && !flag)
			{
				string[] places = Pools.Places;
				foreach (string text3 in places)
				{
					if (PlaceInRange(text3))
					{
						text2 = text3;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				TipsHeldBack++;
				Note("NEWS", "no tip today: no place within " + LeadCapM() + " m of the player" + (PlayerKnown ? "" : " (position not known yet)"));
				return;
			}
		}
		string text4;
		if (Cfg.NewsPlaces)
		{
			int num3 = 1;
			while (Pools.PointOf(text2) == null && num3 <= 20)
			{
				text2 = Pools.Pick(Pools.Places, Seed, "newsp", Day, num3);
				num3++;
			}
			text4 = Pools.TipLine(gangHeat.Gang, text, text2, deadline);
		}
		else
		{
			text4 = "Messenger: " + Pools.GangName(gangHeat.Gang) + " " + text + " at " + text2 + " - hit it before day " + deadline + ".";
		}
		NewsItem newsItem = AddNews("opportunity", text4, gangHeat.Gang, deadline);
		if (PlayerKnown)
		{
			newsItem.RX = PlayerX;
			newsItem.RY = PlayerY;
			newsItem.RSet = true;
		}
		TipsSent++;
		if (Cfg.NewsPlaces && Pools.PointOf(text2) != null)
		{
			newsItem.Place = text2;
			newsItem.Target = text;
		}
		Note("NEWS", newsItem.Line() + " (roll=" + num + " vs " + Cfg.NewsChancePerDay + ")");
		BusNote(text4);
	}

	private void ExpireNews()
	{
		foreach (NewsItem item in News.Where((NewsItem x) => x.State == "open" && x.Deadline >= 0 && Day > x.Deadline).ToList())
		{
			item.State = "expired";
			Note("NEWS", item.Id + " expired: " + item.Text);
			BusNote("Missed it: " + item.Text.Replace("Messenger: ", "") + " The world moved on.");
			Dirty = true;
		}
	}

	public string Resolve(string id, string outcome)
	{
		outcome = (outcome ?? "").Trim().ToLowerInvariant();
		HitSquad hitSquad = Squads.FirstOrDefault((HitSquad x) => Same(x.Id, id));
		if (hitSquad != null)
		{
			if (outcome != "defeated" && outcome != "fled" && outcome != "called_off")
			{
				return "squad outcome must be defeated / fled / called_off";
			}
			if (!hitSquad.Open && hitSquad.State != "arrived")
			{
				return "squad already " + hitSquad.State;
			}
			hitSquad.State = outcome;
			Dirty = true;
			Note("SQUAD", hitSquad.Id + " " + outcome);
			BusNote("The " + Pools.GangName(hitSquad.Gang) + " hit squad: " + outcome.Replace('_', ' ') + ".");
			return "ok";
		}
		Vendetta vendetta = Vendettas.FirstOrDefault((Vendetta x) => Same(x.Id, id));
		if (vendetta != null)
		{
			if (vendetta.State == "settled")
			{
				return "already settled";
			}
			vendetta.State = "settled";
			Dirty = true;
			Note("REVENGE", vendetta.Id + " settled (" + outcome + ")");
			return "ok";
		}
		NewsItem newsItem = News.FirstOrDefault((NewsItem x) => Same(x.Id, id));
		if (newsItem != null)
		{
			if (newsItem.State != "open")
			{
				return "news already " + newsItem.State;
			}
			newsItem.State = "done";
			Dirty = true;
			Note("NEWS", newsItem.Id + " done");
			return "ok";
		}
		Sleeper sleeper = Sleepers.FirstOrDefault((Sleeper x) => Same(x.Id, id));
		if (sleeper != null)
		{
			if (outcome != "dead")
			{
				return "sleeper outcome must be dead (use CaptureSleeper to take him alive)";
			}
			if (sleeper.State == "dead")
			{
				return "already dead (dead stays dead)";
			}
			sleeper.State = "dead";
			Dirty = true;
			Note("SLEEPER", sleeper.Id + " dead");
			return "ok";
		}
		return "unknown id '" + id + "'";
	}

	public string SetSquadSize(int size)
	{
		SquadSize = HeatRng.Clamp(size, 0, 10);
		Dirty = true;
		Note("SQUAD", "riding with " + SquadSize + " men");
		return "ok: squad=" + SquadSize;
	}

	public string SetLookouts(bool on)
	{
		Lookouts = on;
		Dirty = true;
		Note("LOOKOUT", on ? "lookouts posted at the hideout" : "no lookouts");
		ProcessTimed();
		return "ok: lookouts=" + (on ? "on" : "off");
	}

	public static int GameMinutes(int day, int hour, int minute)
	{
		if (day < 0)
		{
			day = 0;
		}
		if (hour < 0)
		{
			hour = 0;
		}
		if (minute < 0)
		{
			minute = 0;
		}
		return day * 24 * 60 + hour * 60 + minute;
	}

	public int NowGameMinutes()
	{
		return GameMinutes(Day, Hour, Minute);
	}

	public void MarkWake(int day, int hour, int minute, int realMs, string reason)
	{
		RealMs = realMs;
		if (!Cfg.SquadWakeGrace)
		{
			WakeGraceUntilGameMin = -1;
			WakeGraceUntilRealMs = int.MinValue;
			return;
		}
		int num = GameMinutes(day, hour, minute);
		int num2 = ((Cfg.SquadGraceGameHours >= 0) ? Cfg.SquadGraceGameHours : 0);
		int num3 = ((Cfg.SquadGraceRealMs >= 0) ? Cfg.SquadGraceRealMs : 0);
		WakeGraceUntilGameMin = num + num2 * 60;
		WakeGraceUntilRealMs = realMs + num3;
		Dirty = true;
		Note("SQUAD", "wake grace armed: " + (reason ?? "wake") + " until +" + num2 + " game hours / +" + num3 + " real ms (now game min " + num + ")");
	}

	public bool InWakeGrace()
	{
		if (!Cfg.SquadWakeGrace)
		{
			return false;
		}
		if (WakeGraceUntilGameMin < 0 && WakeGraceUntilRealMs == int.MinValue)
		{
			return false;
		}
		bool num = WakeGraceUntilGameMin >= 0 && NowGameMinutes() < WakeGraceUntilGameMin;
		bool flag = WakeGraceUntilRealMs != int.MinValue && WakeGraceUntilRealMs - RealMs > 0;
		return num || flag;
	}

	public void SetDay(int day, int hour)
	{
		if (hour >= 0 && hour < 24)
		{
			Hour = hour;
		}
		if (day > 0 && day > Day)
		{
			int num = 0;
			while (Day < day && num++ < 400)
			{
				Day++;
				DailyTick();
			}
			if (Day < day)
			{
				Day = day;
			}
			Dirty = true;
		}
		else if (day > 0 && day < Day)
		{
			Day = day;
			Dirty = true;
			Note("DAY", "clock went back to day " + day + " (no ticks replayed)");
		}
		ProcessTimed();
	}

	public void Tick(bool asleep)
	{
		Asleep = asleep;
		ProcessTimed();
	}

	public void ProcessTimed()
	{
		ProcessSquads();
		ProcessVendettas();
		ExpireNews();
	}

	private void DailyTick()
	{
		Note("DAY", "day " + Day);
		foreach (GangHeat g in Gangs)
		{
			if (!g.HighAlert && g.Grudge > 0)
			{
				g.Grudge = Math.Max(0, g.Grudge - Cfg.GrudgeDecayPerDay);
			}
			if (g.Tension >= Cfg.HighTension && !g.HighAlert)
			{
				Turning(g, "high_tension", "sustained tension " + g.Tension, addGrudge: false);
			}
			else if (g.HighAlert && Day > g.AlertUntilDay)
			{
				if (g.Tension >= Cfg.HighTension)
				{
					g.AlertUntilDay = Day + 1;
				}
				else
				{
					g.HighAlert = false;
					int num = 0;
					foreach (Sleeper item in Sleepers.Where((Sleeper x) => x.Hidden && Same(x.Gang, g.Gang)))
					{
						item.State = "gone";
						num++;
					}
					Note("ALERT", g.Gang + " stands down (day " + Day + "), " + num + " sleepers pulled out");
					BusNote("The " + Pools.GangName(g.Gang) + " seem to have calmed down. For now.");
				}
			}
			if (g.Tension > 0)
			{
				g.Tension = Math.Max(0, g.Tension - Cfg.TensionDecayPerDay);
			}
			CheckThreshold(g);
		}
		DailyNews();
		ExpireNews();
	}

	private void AddRoll(string kind, string subject, string trace)
	{
		Rolls.Add(new DiceRoll
		{
			Day = Day,
			Kind = kind,
			Subject = subject,
			Trace = trace
		});
		while (Rolls.Count > Cfg.RollsKept)
		{
			Rolls.RemoveAt(0);
		}
		Note("DICE", kind + " " + subject + ": " + trace);
	}

	public void Note(string cat, string text)
	{
		Trace.Add(new TraceEntry
		{
			Day = Day,
			Cat = cat,
			Text = text
		});
		while (Trace.Count > Cfg.TraceKept)
		{
			Trace.RemoveAt(0);
		}
		if (!Cfg.LogVerbose)
		{
			switch (cat)
			{
			default:
				return;
			case "DICE":
			case "TURN":
			case "SQUAD":
			case "REVENGE":
			case "CAPTURE":
				break;
			}
		}
		Log("INFO", cat + " " + text);
	}

	private void BusNote(string text)
	{
		try
		{
			if (World != null && World.Available)
			{
				World.Note(Cfg.Town, "HEAT", text);
			}
		}
		catch (Exception ex)
		{
			Log("ERROR", "WorldSim.Note: " + ex.Message);
		}
	}

	private static string F1(float v)
	{
		return v.ToString("0.0#", CultureInfo.InvariantCulture);
	}

	public string Query(string what, string arg)
	{
		arg = (arg ?? "").Trim();
		switch ((what ?? "").Trim().ToLowerInvariant())
		{
		case "version":
			return "0.1.3";
		case "grudge":
		{
			if (arg.Length == 0)
			{
				return string.Join(",", Gangs.Select((GangHeat g) => g.Gang + ":" + Inv.S(g.Grudge)));
			}
			GangHeat gangHeat2 = G(arg);
			if (gangHeat2 != null)
			{
				return Inv.S(gangHeat2.Grudge);
			}
			return "";
		}
		case "tension":
		{
			if (arg.Length == 0)
			{
				return string.Join(",", Gangs.Select((GangHeat g) => g.Gang + ":" + Inv.S(g.Tension)));
			}
			GangHeat gangHeat = G(arg);
			if (gangHeat != null)
			{
				return Inv.S(gangHeat.Tension);
			}
			return "";
		}
		case "alert":
			return string.Join(",", from g in Gangs
				where g.HighAlert
				select g.Gang + ":until=" + Inv.S(g.AlertUntilDay));
		case "squad":
			return Inv.S(SquadSize);
		case "lookouts":
			if (!Lookouts)
			{
				return "off";
			}
			return "on";
		case "sleepers":
			return string.Join("\n", from s in Sleepers
				where s.State != "gone" && (arg.Length == 0 || Same(s.Town, arg) || Same(s.Gang, arg))
				select "id=" + s.Id + ";gang=" + s.Gang + ";town=" + s.Town + ";cover=" + s.Cover + ";state=" + s.State + ";attempts=" + Inv.S(s.Attempts));
		case "hitsquads":
			return string.Join("\n", from s in Squads
				where arg.Length == 0 || Same(arg, "all") || s.Open || s.State == "arrived"
				select "id=" + s.Id + ";gang=" + s.Gang + ";size=" + Inv.S(s.Size) + ";target=" + s.Target + ";state=" + s.State + ";warnDay=" + Inv.S(s.WarnDay) + ";strikeDay=" + Inv.S(s.StrikeDay) + ";bossRides=" + (s.BossRides ? "true" : "false"));
		case "revenge":
			return string.Join("\n", Vendettas.Select((Vendetta v) => "id=" + v.Id + ";gang=" + v.Gang + ";victim=" + v.VictimName + ";avenger=" + v.Avenger + ";relation=" + v.Relation + ";due=" + Inv.S(v.DueDay) + ";state=" + v.State));
		case "news":
		{
			List<NewsItem> source = News.Where((NewsItem n) => Same(arg, "all") || n.State == "open").ToList();
			return string.Join("\n", source.Select((NewsItem n) => n.Line()));
		}
		case "news_places":
		{
			if (!Cfg.NewsPlaces)
			{
				return "";
			}
			List<string> list = new List<string>();
			foreach (NewsItem item in News)
			{
				if (!(item.Kind != "opportunity") && (!(item.State != "open") || Same(arg, "all")))
				{
					string text = item.Place;
					string text2 = "saved";
					string text3 = item.Target;
					if (string.IsNullOrEmpty(text))
					{
						text = Pools.PlaceIn(item.Text);
						text2 = "text";
					}
					if (string.IsNullOrEmpty(text3))
					{
						text3 = Pools.TargetIn(item.Text);
					}
					PlacePoint placePoint = Pools.PointOf(text);
					if (placePoint != null)
					{
						list.Add("id=" + item.Id + ";gang=" + item.Gang + ";target=" + text3 + ";place=" + placePoint.Name + ";x=" + F1(placePoint.X) + ";y=" + F1(placePoint.Y) + ";z=" + F1(placePoint.Z) + ";day=" + Inv.S(item.Day) + ";deadline=" + Inv.S(item.Deadline) + ";state=" + item.State + ";src=" + text2 + (item.RSet ? (";rx=" + F1(item.RX) + ";ry=" + F1(item.RY)) : "") + ";verified=" + (placePoint.Verified ? "true" : "false"));
					}
				}
			}
			return string.Join("\n", list);
		}
		case "leadcap":
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("leadcap;enabled=" + (Cfg.LeadsMaxDistEnabled ? "true" : "false") + ";capm=" + Inv.S(LeadCapM()) + ";player=" + (PlayerKnown ? (F1(PlayerX) + "," + F1(PlayerY)) : "unknown") + ";tips_sent=" + Inv.S(TipsSent) + ";tips_held_back=" + Inv.S(TipsHeldBack));
			foreach (NewsItem item2 in News)
			{
				if (!(item2.Kind != "opportunity") && !(item2.State != "open") && !string.IsNullOrEmpty(item2.Place) && item2.RSet)
				{
					PlacePoint placePoint2 = Pools.PointOf(item2.Place);
					if (placePoint2 != null)
					{
						double num = placePoint2.X - item2.RX;
						double num2 = placePoint2.Y - item2.RY;
						stringBuilder.Append("\n" + item2.Id + ";place=" + placePoint2.Name + ";dist_from_receipt_m=" + Inv.S((int)Math.Round(Math.Sqrt(num * num + num2 * num2))));
					}
				}
			}
			return stringBuilder.ToString();
		}
		case "debug":
		{
			if (!int.TryParse(arg, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result <= 0)
			{
				result = 10;
			}
			return string.Join("\n", from r in Rolls.Skip(Math.Max(0, Rolls.Count - result))
				select r.Line());
		}
		case "status":
			return "Heat 0.1.3;day=" + Inv.S(Day) + ";hour=" + Inv.S(Hour) + ";grudge=" + Query("grudge", null) + ";alert=" + string.Join("+", from g in Gangs
				where g.HighAlert
				select g.Gang) + ";squad=" + Inv.S(SquadSize) + ";lookouts=" + (Lookouts ? "on" : "off") + ";asleep=" + (Asleep ? "yes" : "no") + ";hiddenSleepers=" + Inv.S(Sleepers.Count((Sleeper s) => s.Hidden)) + ";openSquads=" + Inv.S(Squads.Count((HitSquad s) => s.Open)) + ";vendettas=" + Inv.S(Vendettas.Count((Vendetta v) => v.State == "pending")) + ";news=" + Inv.S(News.Count((NewsItem x) => x.State == "open")) + ";worldsim=" + ((World != null && World.Available) ? "up" : "down") + ";intel=" + ((Intel != null && Intel.Available) ? "up" : "down") + ";load=" + LoadSource;
		default:
			return null;
		}
	}

	public static uint Fnv(string s)
	{
		uint num = 2166136261u;
		for (int i = 0; i < s.Length; i++)
		{
			num ^= s[i];
			num *= 16777619;
		}
		return num;
	}

	public void Load()
	{
		Load(() => HeatRng.NewSeed(DateTime.Now));
	}

	public void Load(Func<ulong> freshSeed)
	{
		LoadProblems.Clear();
		string source = "fresh";
		HeatSnapshot heatSnapshot = null;
		if (Store != null)
		{
			heatSnapshot = Store.Load(FromFileText, out source, LoadProblems, out CorruptCopy);
		}
		LoadSource = ((heatSnapshot == null) ? "fresh" : source);
		if (heatSnapshot == null)
		{
			NewWorld(freshSeed());
			Note("SYSTEM", "fresh save" + ((LoadProblems.Count > 0) ? (" (" + string.Join("; ", LoadProblems) + ")") : ""));
			return;
		}
		Seed = heatSnapshot.Seed;
		Day = heatSnapshot.Day;
		Hour = heatSnapshot.Hour;
		LocalAnchorTickDay = heatSnapshot.LocalAnchorTickDay;
		SquadSize = heatSnapshot.SquadSize;
		Seq = heatSnapshot.Seq;
		Lookouts = heatSnapshot.Lookouts;
		WakeGraceUntilGameMin = heatSnapshot.WakeGraceUntilGameMin;
		Gangs.Clear();
		Gangs.AddRange(heatSnapshot.Gangs);
		foreach (string gang in Cfg.Gangs)
		{
			if (G(gang) == null)
			{
				Gangs.Add(new GangHeat
				{
					Gang = gang
				});
			}
		}
		Squads.Clear();
		Squads.AddRange(heatSnapshot.Squads);
		Sleepers.Clear();
		Sleepers.AddRange(heatSnapshot.Sleepers);
		Vendettas.Clear();
		Vendettas.AddRange(heatSnapshot.Vendettas);
		News.Clear();
		News.AddRange(heatSnapshot.News);
		Rolls.Clear();
		Rolls.AddRange(heatSnapshot.Rolls);
		Dirty = false;
		Note("SYSTEM", "loaded " + LoadSource);
	}

	public void Save(bool rotate)
	{
		if (Store != null && !Store.Write(ToFileText(), rotate))
		{
			Log("ERROR", "SAVE failed: " + Store.LastError);
		}
		Dirty = false;
	}

	public string ToFileText()
	{
		string text = DataJson();
		StringBuilder stringBuilder = new StringBuilder(text.Length + 200);
		stringBuilder.Append("{\n  \"format\": \"").Append("KATHETO.Heat.save").Append("\",\n  \"version\": ")
			.Append(1)
			.Append(",\n  \"check\": \"")
			.Append(Fnv(text).ToString("X8", CultureInfo.InvariantCulture))
			.Append("\",\n  \"data\": ")
			.Append(text)
			.Append("\n}\n");
		return stringBuilder.ToString();
	}

	public string DataJson()
	{
		return DataJson(new HeatSnapshot
		{
			Seed = Seed,
			Day = Day,
			Hour = Hour,
			LocalAnchorTickDay = LocalAnchorTickDay,
			SquadSize = SquadSize,
			Seq = Seq,
			Lookouts = Lookouts,
			WakeGraceUntilGameMin = WakeGraceUntilGameMin,
			Gangs = Gangs,
			Squads = Squads,
			Sleepers = Sleepers,
			Vendettas = Vendettas,
			News = News,
			Rolls = Rolls
		});
	}

	private static void Q(StringBuilder sb, string k, string v, bool first = false)
	{
		sb.Append(first ? "" : ", ").Append('"').Append(k)
			.Append("\": ");
		MiniJson.Q(sb, v ?? "");
	}

	private static void N(StringBuilder sb, string k, long v, bool first = false)
	{
		sb.Append(first ? "" : ", ").Append('"').Append(k)
			.Append("\": ")
			.Append(Inv.S(v));
	}

	private static void Bo(StringBuilder sb, string k, bool v)
	{
		sb.Append(", \"").Append(k).Append("\": ")
			.Append(v ? "true" : "false");
	}

	private static void Arr<T>(StringBuilder sb, string name, List<T> list, Action<StringBuilder, T> one)
	{
		sb.Append(",\n    \"").Append(name).Append("\": [");
		bool flag = true;
		foreach (T item in list)
		{
			sb.Append(flag ? "\n      {" : ",\n      {");
			flag = false;
			one(sb, item);
			sb.Append('}');
		}
		sb.Append(flag ? "]" : "\n    ]");
	}

	private static string DataJson(HeatSnapshot s)
	{
		StringBuilder stringBuilder = new StringBuilder(4096);
		stringBuilder.Append("{\n    \"writtenBy\": ");
		MiniJson.Q(stringBuilder, "Heat 0.1.3");
		stringBuilder.Append(",\n    \"seed\": ");
		MiniJson.Q(stringBuilder, s.Seed.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append(",\n    \"day\": ").Append(Inv.S(s.Day));
		stringBuilder.Append(",\n    \"hour\": ").Append(Inv.S(s.Hour));
		stringBuilder.Append(",\n    \"localAnchorTickDay\": ").Append(Inv.S(s.LocalAnchorTickDay));
		stringBuilder.Append(",\n    \"squadSize\": ").Append(Inv.S(s.SquadSize));
		stringBuilder.Append(",\n    \"seq\": ").Append(Inv.S(s.Seq));
		stringBuilder.Append(",\n    \"lookouts\": ").Append(s.Lookouts ? "true" : "false");
		stringBuilder.Append(",\n    \"wakeGraceUntilGameMin\": ").Append(Inv.S(s.WakeGraceUntilGameMin));
		Arr(stringBuilder, "gangs", s.Gangs, delegate(StringBuilder b, GangHeat g)
		{
			Q(b, "gang", g.Gang, first: true);
			N(b, "grudge", g.Grudge);
			N(b, "tension", g.Tension);
			Bo(b, "highAlert", g.HighAlert);
			N(b, "alertSince", g.AlertSinceDay);
			N(b, "alertUntil", g.AlertUntilDay);
			Q(b, "lastTurn", g.LastTurningPoint);
			N(b, "turningPoints", g.TurningPoints);
			N(b, "squadsSent", g.SquadsSent);
			Bo(b, "armed", g.ThresholdSquadArmed);
		});
		Arr(stringBuilder, "squads", s.Squads, delegate(StringBuilder b, HitSquad x)
		{
			Q(b, "id", x.Id, first: true);
			Q(b, "gang", x.Gang);
			Q(b, "reason", x.Reason);
			Q(b, "target", x.Target);
			N(b, "size", x.Size);
			N(b, "created", x.CreatedDay);
			N(b, "warnDay", x.WarnDay);
			N(b, "strikeDay", x.StrikeDay);
			N(b, "warnedOn", x.WarnedOn);
			N(b, "arrivedOn", x.ArrivedOn);
			Q(b, "state", x.State);
			Q(b, "warning", x.WarningText);
			Q(b, "ledBy", x.LedBy);
			Bo(b, "bossRides", x.BossRides);
			Bo(b, "lookoutWoke", x.LookoutWoke);
		});
		Arr(stringBuilder, "sleepers", s.Sleepers, delegate(StringBuilder b, Sleeper x)
		{
			Q(b, "id", x.Id, first: true);
			Q(b, "gang", x.Gang);
			Q(b, "town", x.Town);
			Q(b, "cover", x.Cover);
			N(b, "created", x.CreatedDay);
			N(b, "attempts", x.Attempts);
			Q(b, "state", x.State);
		});
		Arr(stringBuilder, "vendettas", s.Vendettas, delegate(StringBuilder b, Vendetta x)
		{
			Q(b, "id", x.Id, first: true);
			Q(b, "gang", x.Gang);
			Q(b, "victimId", x.VictimId);
			Q(b, "victimName", x.VictimName);
			Q(b, "victimRole", x.VictimRole);
			Q(b, "avenger", x.Avenger);
			Q(b, "relation", x.Relation);
			N(b, "created", x.CreatedDay);
			N(b, "due", x.DueDay);
			Q(b, "state", x.State);
		});
		Arr(stringBuilder, "news", s.News, delegate(StringBuilder b, NewsItem x)
		{
			Q(b, "id", x.Id, first: true);
			Q(b, "kind", x.Kind);
			Q(b, "text", x.Text);
			Q(b, "gang", x.Gang);
			N(b, "day", x.Day);
			N(b, "deadline", x.Deadline);
			Q(b, "state", x.State);
			if (x.RSet)
			{
				Q(b, "rx", x.RX.ToString("0.0", CultureInfo.InvariantCulture));
				Q(b, "ry", x.RY.ToString("0.0", CultureInfo.InvariantCulture));
			}
			if (!string.IsNullOrEmpty(x.Place))
			{
				Q(b, "place", x.Place);
				Q(b, "target", x.Target ?? "");
			}
		});
		Arr(stringBuilder, "rolls", s.Rolls, delegate(StringBuilder b, DiceRoll x)
		{
			N(b, "day", x.Day, first: true);
			Q(b, "kind", x.Kind);
			Q(b, "subject", x.Subject);
			Q(b, "trace", x.Trace);
		});
		stringBuilder.Append("\n  }");
		return stringBuilder.ToString();
	}

	public static HeatSnapshot FromFileText(string text)
	{
		Dictionary<string, object> d = MiniJson.Obj(MiniJson.Parse(text), "root");
		if (MiniJson.Text(d, "format") != "KATHETO.Heat.save")
		{
			throw new FormatException("not a Heat save");
		}
		int num = MiniJson.Int(d, "version");
		if (num < 1 || num > 1)
		{
			throw new FormatException("save version " + num + " not supported (this build reads 1.." + 1 + ")");
		}
		Dictionary<string, object> dictionary = MiniJson.Obj(MiniJson.Field(d, "data"), "data");
		HeatSnapshot heatSnapshot = new HeatSnapshot();
		MiniJson.Text(dictionary, "writtenBy");
		if (!ulong.TryParse(MiniJson.Text(dictionary, "seed"), NumberStyles.Integer, CultureInfo.InvariantCulture, out heatSnapshot.Seed) || heatSnapshot.Seed == 0L)
		{
			throw new FormatException("seed");
		}
		heatSnapshot.Day = MiniJson.Int(dictionary, "day");
		heatSnapshot.Hour = MiniJson.Int(dictionary, "hour");
		heatSnapshot.LocalAnchorTickDay = MiniJson.Int(dictionary, "localAnchorTickDay");
		heatSnapshot.SquadSize = MiniJson.Int(dictionary, "squadSize");
		heatSnapshot.Seq = MiniJson.Int(dictionary, "seq");
		heatSnapshot.Lookouts = Bool(dictionary, "lookouts");
		heatSnapshot.WakeGraceUntilGameMin = -1;
		if (dictionary.ContainsKey("wakeGraceUntilGameMin"))
		{
			heatSnapshot.WakeGraceUntilGameMin = MiniJson.Int(dictionary, "wakeGraceUntilGameMin");
		}
		foreach (Dictionary<string, object> item in List(dictionary, "gangs"))
		{
			GangHeat gangHeat = new GangHeat
			{
				Gang = MiniJson.Text(item, "gang"),
				Grudge = MiniJson.Int(item, "grudge"),
				Tension = MiniJson.Int(item, "tension"),
				HighAlert = Bool(item, "highAlert"),
				AlertSinceDay = MiniJson.Int(item, "alertSince"),
				AlertUntilDay = MiniJson.Int(item, "alertUntil"),
				LastTurningPoint = MiniJson.Text(item, "lastTurn"),
				TurningPoints = MiniJson.Int(item, "turningPoints"),
				SquadsSent = MiniJson.Int(item, "squadsSent"),
				ThresholdSquadArmed = Bool(item, "armed")
			};
			if (gangHeat.Grudge < 0 || gangHeat.Grudge > 100 || gangHeat.Tension < 0 || gangHeat.Tension > 100)
			{
				throw new FormatException("grudge/tension out of range for " + gangHeat.Gang);
			}
			heatSnapshot.Gangs.Add(gangHeat);
		}
		foreach (Dictionary<string, object> item2 in List(dictionary, "squads"))
		{
			HitSquad hitSquad = new HitSquad
			{
				Id = MiniJson.Text(item2, "id"),
				Gang = MiniJson.Text(item2, "gang"),
				Reason = MiniJson.Text(item2, "reason"),
				Target = MiniJson.Text(item2, "target"),
				Size = MiniJson.Int(item2, "size"),
				CreatedDay = MiniJson.Int(item2, "created"),
				WarnDay = MiniJson.Int(item2, "warnDay"),
				StrikeDay = MiniJson.Int(item2, "strikeDay"),
				WarnedOn = MiniJson.Int(item2, "warnedOn"),
				ArrivedOn = MiniJson.Int(item2, "arrivedOn"),
				State = MiniJson.Text(item2, "state"),
				WarningText = MiniJson.Text(item2, "warning"),
				LedBy = MiniJson.Text(item2, "ledBy"),
				BossRides = Bool(item2, "bossRides"),
				LookoutWoke = Bool(item2, "lookoutWoke")
			};
			if (!SquadStates.Contains(hitSquad.State))
			{
				throw new FormatException("squad state " + hitSquad.State);
			}
			heatSnapshot.Squads.Add(hitSquad);
		}
		foreach (Dictionary<string, object> item3 in List(dictionary, "sleepers"))
		{
			Sleeper sleeper = new Sleeper
			{
				Id = MiniJson.Text(item3, "id"),
				Gang = MiniJson.Text(item3, "gang"),
				Town = MiniJson.Text(item3, "town"),
				Cover = MiniJson.Text(item3, "cover"),
				CreatedDay = MiniJson.Int(item3, "created"),
				Attempts = MiniJson.Int(item3, "attempts"),
				State = MiniJson.Text(item3, "state")
			};
			if (!SleeperStates.Contains(sleeper.State))
			{
				throw new FormatException("sleeper state " + sleeper.State);
			}
			heatSnapshot.Sleepers.Add(sleeper);
		}
		foreach (Dictionary<string, object> item4 in List(dictionary, "vendettas"))
		{
			heatSnapshot.Vendettas.Add(new Vendetta
			{
				Id = MiniJson.Text(item4, "id"),
				Gang = MiniJson.Text(item4, "gang"),
				VictimId = MiniJson.Text(item4, "victimId"),
				VictimName = MiniJson.Text(item4, "victimName"),
				VictimRole = MiniJson.Text(item4, "victimRole"),
				Avenger = MiniJson.Text(item4, "avenger"),
				Relation = MiniJson.Text(item4, "relation"),
				CreatedDay = MiniJson.Int(item4, "created"),
				DueDay = MiniJson.Int(item4, "due"),
				State = MiniJson.Text(item4, "state")
			});
		}
		foreach (Dictionary<string, object> item5 in List(dictionary, "news"))
		{
			heatSnapshot.News.Add(new NewsItem
			{
				Id = MiniJson.Text(item5, "id"),
				Kind = MiniJson.Text(item5, "kind"),
				Text = MiniJson.Text(item5, "text"),
				Gang = MiniJson.Text(item5, "gang"),
				Day = MiniJson.Int(item5, "day"),
				Deadline = MiniJson.Int(item5, "deadline"),
				State = MiniJson.Text(item5, "state"),
				Place = MiniJson.TextOr(item5, "place", ""),
				Target = MiniJson.TextOr(item5, "target", "")
			});
			NewsItem newsItem = heatSnapshot.News[heatSnapshot.News.Count - 1];
			if (float.TryParse(MiniJson.TextOr(item5, "rx", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && float.TryParse(MiniJson.TextOr(item5, "ry", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
			{
				newsItem.RX = result;
				newsItem.RY = result2;
				newsItem.RSet = true;
			}
		}
		foreach (Dictionary<string, object> item6 in List(dictionary, "rolls"))
		{
			heatSnapshot.Rolls.Add(new DiceRoll
			{
				Day = MiniJson.Int(item6, "day"),
				Kind = MiniJson.Text(item6, "kind"),
				Subject = MiniJson.Text(item6, "subject"),
				Trace = MiniJson.Text(item6, "trace")
			});
		}
		string text2 = MiniJson.Text(d, "check");
		string text3 = Fnv(DataJson(heatSnapshot)).ToString("X8", CultureInfo.InvariantCulture);
		if (!string.Equals(text2, text3, StringComparison.OrdinalIgnoreCase))
		{
			throw new FormatException("check mismatch (file " + text2 + ", content " + text3 + ")");
		}
		return heatSnapshot;
	}

	private static List<Dictionary<string, object>> List(Dictionary<string, object> d, string k)
	{
		List<object> obj = (MiniJson.Field(d, k) as List<object>) ?? throw new FormatException(k + ": array expected");
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (object item in obj)
		{
			list.Add(MiniJson.Obj(item, k + " entry"));
		}
		return list;
	}

	private static bool Bool(Dictionary<string, object> d, string k)
	{
		object obj = MiniJson.Field(d, k);
		if (!(obj is bool))
		{
			throw new FormatException(k + ": bool expected");
		}
		return (bool)obj;
	}
}

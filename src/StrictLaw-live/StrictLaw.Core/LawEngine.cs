using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace StrictLaw.Core;

internal sealed class LawEngine
{
	public const string ModVersion = "0.1.0";

	public const string Format = "KATHETO.StrictLaw.save";

	public const int SchemaVersion = 1;

	public static readonly string[] CrimeKinds = new string[5] { "murder", "robbery", "kidnap", "arson", "law_kill" };

	public static readonly string[] Ladder = new string[6] { "Clear", "Watched", "Warrant", "Manhunt", "Jail", "Hanging" };

	public readonly LawConfig Cfg;

	public readonly LawSaveStore Store;

	public IWorldBus World = new NoWorldBus();

	public Action<string, string> Log = delegate
	{
	};

	public ulong Seed;

	public int Day = 1;

	public int Hour = 12;

	public int LocalAnchorTickDay = -1;

	public int SquadSize;

	public int Seq;

	public string LastSuccession = "";

	public Character Char = new Character();

	public readonly List<TownLaw> Towns = new List<TownLaw>();

	public readonly List<Fallen> FallenList = new List<Fallen>();

	public readonly List<DeathCost> DeathCosts = new List<DeathCost>();

	public readonly List<DiceRoll> Rolls = new List<DiceRoll>();

	public readonly List<TraceEntry> Trace = new List<TraceEntry>();

	public readonly List<string> LoadProblems = new List<string>();

	public string LoadSource = "fresh";

	public string CorruptCopy;

	public bool Dirty;

	private static readonly HashSet<string> CharStates = new HashSet<string> { "alive", "jailed", "permadead" };

	private static readonly HashSet<string> SuccStates = new HashSet<string> { "", "pending", "underboss_takeover", "new_character_same_world" };

	private static readonly HashSet<string> BribeStates = new HashSet<string> { "none", "active", "expired", "voided" };

	private static readonly HashSet<string> Outcomes = new HashSet<string> { "", "jail", "hanging" };

	public LawEngine(LawConfig cfg, LawSaveStore store)
	{
		Cfg = cfg ?? LawConfig.Defaults();
		Store = store;
	}

	private static bool Same(string a, string b)
	{
		return string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
	}

	public TownLaw T(string town)
	{
		return Towns.FirstOrDefault((TownLaw t) => Same(t.Town, town));
	}

	public TownLaw TownOrNew(string town)
	{
		TownLaw townLaw = T(town);
		if (townLaw != null || string.IsNullOrWhiteSpace(town))
		{
			return townLaw;
		}
		townLaw = SeedTown(town.Trim());
		Towns.Add(townLaw);
		Dirty = true;
		Note("SEED", "new town law " + townLaw.Town + " deputies=" + townLaw.Deputies + " bravery=" + townLaw.Bravery);
		return townLaw;
	}

	private TownLaw SeedTown(string name)
	{
		bool flag = Cfg.LargeTowns.Any((string x) => Same(x, name));
		return new TownLaw
		{
			Town = name,
			Deputies = LawRng.Range(Seed, "deputies:" + name.ToLowerInvariant(), 0, 0, Cfg.DeputiesMin, Cfg.DeputiesMax) + (flag ? Cfg.LargeTownExtra : 0),
			Bravery = LawRng.Range(Seed, "bravery:" + name.ToLowerInvariant(), 0, 0, Cfg.BraveryMin, Cfg.BraveryMax)
		};
	}

	public void NewWorld(ulong seed)
	{
		Seed = ((seed == 0L) ? 1 : seed);
		Towns.Clear();
		FallenList.Clear();
		DeathCosts.Clear();
		Rolls.Clear();
		Seq = 0;
		SquadSize = 0;
		LastSuccession = "";
		foreach (string town in Cfg.Towns)
		{
			if (T(town) == null)
			{
				Towns.Add(SeedTown(town));
			}
		}
		Char = new Character
		{
			Id = "c1",
			Name = Cfg.CharacterName,
			Generation = 1,
			BornDay = Day
		};
		Dirty = true;
		Note("SEED", "law seeded: " + string.Join(", ", Towns.Select((TownLaw t) => t.Town + " " + t.Deputies + "dep/brv" + t.Bravery)) + " (seed " + Seed.ToString("X16") + ")");
	}

	public int Weight(string kind)
	{
		return kind switch
		{
			"murder" => Cfg.MurderCharge, 
			"robbery" => Cfg.RobberyCharge, 
			"kidnap" => Cfg.KidnapCharge, 
			"arson" => Cfg.ArsonCharge, 
			"law_kill" => Cfg.LawKillCharge, 
			_ => 0, 
		};
	}

	private int BountyOf(string kind)
	{
		return kind switch
		{
			"murder" => Cfg.MurderBounty, 
			"robbery" => Cfg.RobberyBounty, 
			"kidnap" => Cfg.KidnapBounty, 
			"arson" => Cfg.ArsonBounty, 
			"law_kill" => Cfg.LawKillBounty, 
			_ => 0, 
		};
	}

	private int HeatOf(string kind)
	{
		return kind switch
		{
			"murder" => Cfg.MurderHeat, 
			"robbery" => Cfg.RobberyHeat, 
			"kidnap" => Cfg.KidnapHeat, 
			"arson" => Cfg.ArsonHeat, 
			"law_kill" => Cfg.LawKillHeat, 
			_ => 0, 
		};
	}

	public int Points(TownLaw t)
	{
		if (t == null)
		{
			return 0;
		}
		return t.Murder * Cfg.MurderCharge + t.Robbery * Cfg.RobberyCharge + t.Kidnap * Cfg.KidnapCharge + t.Arson * Cfg.ArsonCharge + t.LawKill * Cfg.LawKillCharge;
	}

	public bool Capital(TownLaw t)
	{
		if (t != null)
		{
			if (Points(t) < Cfg.CapitalCharges)
			{
				return t.LawKill >= Cfg.CapitalLawKills;
			}
			return true;
		}
		return false;
	}

	public int HeatFloor(TownLaw t)
	{
		return Math.Min(100, Points(t) * Cfg.HeatFloorPerCharge);
	}

	public string Stage(TownLaw t)
	{
		if (t == null)
		{
			return "Clear";
		}
		if (t.Outcome == "hanging")
		{
			return "Hanging";
		}
		if (t.Outcome == "jail" && Char.State == "jailed" && Same(Char.JailTown, t.Town))
		{
			return "Jail";
		}
		int num = Points(t);
		if (num >= Cfg.ManhuntCharges || (num >= Cfg.WarrantCharges && t.Heat >= Cfg.PosseHeat))
		{
			return "Manhunt";
		}
		if (num >= Cfg.WarrantCharges)
		{
			return "Warrant";
		}
		if (num > 0 || t.Heat >= Cfg.WatchedHeat)
		{
			return "Watched";
		}
		return "Clear";
	}

	public static int StageIndex(string s)
	{
		return Array.IndexOf(Ladder, s);
	}

	private string LivingCheck()
	{
		if (Char.Permadead)
		{
			return "dead stays dead: " + Char.Name + " is gone (" + Char.Cause + ") - choose a successor first";
		}
		if (Char.State == "jailed")
		{
			return Char.Name + " is in jail in " + Char.JailTown + " until day " + Char.JailedUntilDay;
		}
		return null;
	}

	public string RecordCrime(string town, string kind, bool witnessed, string detail)
	{
		kind = (kind ?? "").Trim().ToLowerInvariant();
		if (kind == "lawkill" || kind == "kill_lawman")
		{
			kind = "law_kill";
		}
		if (kind == "kidnapping")
		{
			kind = "kidnap";
		}
		if (!CrimeKinds.Contains(kind))
		{
			return "unknown crime '" + kind + "' (" + string.Join(", ", CrimeKinds) + ")";
		}
		if (string.IsNullOrWhiteSpace(town))
		{
			return "town required";
		}
		string text = LivingCheck();
		if (text != null)
		{
			return "refused: " + text;
		}
		TownLaw townLaw = TownOrNew(town);
		detail = (detail ?? "").Trim();
		Dirty = true;
		townLaw.LastCrimeDay = Day;
		if (!witnessed)
		{
			townLaw.Unwitnessed++;
			if (!townLaw.Bribed(Day))
			{
				townLaw.Heat = LawRng.Clamp(townLaw.Heat + Cfg.UnwitnessedHeat, 0, 100);
			}
			Note("CRIME", townLaw.Town + " " + kind + " unwitnessed (no charge) heat=" + townLaw.Heat + ((detail.Length > 0) ? (" - " + detail) : ""));
			return "ok: unwitnessed " + kind + " in " + townLaw.Town + " - no charge, only talk; heat=" + townLaw.Heat + "; stage=" + Stage(townLaw);
		}
		if (townLaw.Bribed(Day))
		{
			if (!(kind == "law_kill") || !Cfg.LawKillVoidsBribe)
			{
				townLaw.SuppressedByBribe++;
				Note("CRIME", townLaw.Town + " " + kind + " witnessed but covered by bribe (until day " + townLaw.BribeUntilDay + ")");
				return "ok: covered - the law in " + townLaw.Town + " looked the other way (bribe until day " + townLaw.BribeUntilDay + "); charges=" + Points(townLaw) + "; stage=" + Stage(townLaw);
			}
			townLaw.BribeState = "voided";
			townLaw.BribeUntilDay = -1;
			Note("BRIBE", townLaw.Town + " bribe VOIDED - a lawman was killed");
			BusNote(townLaw.Town, "Word is the sheriff of " + townLaw.Town + " has torn up his arrangement. One of his own is dead.");
		}
		string text2 = Stage(townLaw);
		bool flag = Capital(townLaw);
		switch (kind)
		{
		case "murder":
			townLaw.Murder++;
			break;
		case "robbery":
			townLaw.Robbery++;
			break;
		case "kidnap":
			townLaw.Kidnap++;
			break;
		case "arson":
			townLaw.Arson++;
			break;
		case "law_kill":
			townLaw.LawKill++;
			break;
		}
		townLaw.Bounty += BountyOf(kind);
		townLaw.Heat = LawRng.Clamp(townLaw.Heat + HeatOf(kind), 0, 100);
		if (townLaw.Heat < HeatFloor(townLaw))
		{
			townLaw.Heat = HeatFloor(townLaw);
		}
		string text3 = Stage(townLaw);
		Note("CRIME", townLaw.Town + " " + kind + " witnessed: charges=" + Points(townLaw) + " bounty=$" + townLaw.Bounty + " heat=" + townLaw.Heat + " stage " + text2 + " -> " + text3 + (Capital(townLaw) ? " CAPITAL" : "") + ((detail.Length > 0) ? (" - " + detail) : ""));
		BusNote(townLaw.Town, "The law in " + townLaw.Town + " adds " + Pools.CrimeName(kind) + " to the charges against you. Bounty now $" + townLaw.Bounty + ".");
		if (text3 != text2)
		{
			Note("LADDER", townLaw.Town + " " + text2 + " -> " + text3);
			BusNote(townLaw.Town, (text3 == "Manhunt") ? ("A manhunt is organised in " + townLaw.Town + ". Men are being sworn in.") : ((text3 == "Warrant") ? ("A warrant with your description is posted in " + townLaw.Town + ".") : ("The law in " + townLaw.Town + " has started watching you.")));
		}
		if (Capital(townLaw) && !flag)
		{
			Note("LADDER", townLaw.Town + " capital warrant: capture now means the rope");
			BusNote(townLaw.Town, "The charges in " + townLaw.Town + " are now a hanging matter.");
		}
		return "ok: " + kind + " in " + townLaw.Town + "; charges=" + Points(townLaw) + "; bounty=$" + townLaw.Bounty + "; heat=" + townLaw.Heat + "; stage=" + text3 + (Capital(townLaw) ? "; CAPITAL (capture = hanging)" : "");
	}

	public int BribeMinimum(TownLaw t, int days)
	{
		if (t == null)
		{
			return 0;
		}
		return Cfg.BribeBase + Cfg.BribePerDay * Math.Max(1, days) + t.Bounty * Cfg.BribeBountyPct / 100;
	}

	public string Bribe(string town, int amount, int days)
	{
		if (string.IsNullOrWhiteSpace(town))
		{
			return "town required";
		}
		string text = LivingCheck();
		if (text != null)
		{
			return "refused: " + text;
		}
		TownLaw townLaw = TownOrNew(town);
		if (days <= 0)
		{
			days = Cfg.BribeDefaultDays;
		}
		days = Math.Min(days, Cfg.BribeMaxDays);
		int num = BribeMinimum(townLaw, days);
		if (amount < num)
		{
			Note("BRIBE", townLaw.Town + " refused $" + amount + " (needs $" + num + " for " + days + " days)");
			return "refused: the law in " + townLaw.Town + " wants at least $" + num + " for " + days + " days (offered $" + Math.Max(0, amount) + ")";
		}
		int num2 = (townLaw.Bribed(Day) ? townLaw.BribeUntilDay : Day);
		townLaw.BribeUntilDay = num2 + days;
		townLaw.BribeState = "active";
		townLaw.BribePaid = amount;
		townLaw.BribeTotal += amount;
		townLaw.Bribes++;
		Dirty = true;
		Note("BRIBE", townLaw.Town + " paid $" + amount + " -> covered until day " + townLaw.BribeUntilDay + " (charges stay " + Points(townLaw) + ", frozen)");
		BusNote(townLaw.Town, "Money changed hands with the law in " + townLaw.Town + ". They will look the other way until day " + townLaw.BribeUntilDay + ".");
		return "ok: bribed " + townLaw.Town + " $" + amount + " until day " + townLaw.BribeUntilDay + "; charges frozen at " + Points(townLaw) + "; stage=" + Stage(townLaw);
	}

	public int Courage(TownLaw t, int squad, int bounty, bool posse, out string parts)
	{
		int num = Math.Min(Cfg.BountyCourageMax, Math.Max(0, bounty) / Math.Max(1, Cfg.BountyCourageDiv));
		int num2 = Cfg.SquadFear * Math.Max(0, squad);
		int num3 = Math.Min(Cfg.NotorietyMax, Points(t) * Cfg.NotorietyPerCharge);
		int result = LawRng.Clamp(t.Bravery + (posse ? Cfg.PosseResolve : 0) + num - num2 - num3, Cfg.CourageMin, Cfg.CourageMax);
		parts = "bravery=" + t.Bravery + " posse=+" + (posse ? Cfg.PosseResolve : 0) + " bounty=+" + num + " squad=-" + num2 + " notoriety=-" + num3;
		return result;
	}

	public bool PosseReady(TownLaw t, int bounty)
	{
		if (t != null)
		{
			if (Math.Max(0, bounty) < Cfg.PosseBounty)
			{
				return t.Heat >= Cfg.PosseHeat;
			}
			return true;
		}
		return false;
	}

	public LawResponse CheckLawmenResponse(string town, int playerSquadSize, int bounty)
	{
		LawResponse lawResponse = new LawResponse
		{
			Town = (town ?? "")
		};
		if (string.IsNullOrWhiteSpace(town))
		{
			lawResponse.Text = "town required";
			return lawResponse;
		}
		TownLaw townLaw = TownOrNew(town);
		lawResponse.Town = townLaw.Town;
		if (bounty < 0)
		{
			bounty = townLaw.Bounty;
		}
		int num = LawRng.Clamp((playerSquadSize < 0) ? SquadSize : playerSquadSize, 0, 20);
		if (!Char.Alive)
		{
			lawResponse.Text = "no living outlaw to chase (" + Char.State + ")";
			return lawResponse;
		}
		if (townLaw.Bribed(Day))
		{
			lawResponse.Outcome = "looked_away";
			lawResponse.Text = "The law in " + townLaw.Town + " is paid until day " + townLaw.BribeUntilDay + " and looks the other way.";
			Note("LAWMEN", townLaw.Town + " looked away (bribe)");
			return lawResponse;
		}
		if (Points(townLaw) == 0 && bounty <= 0 && townLaw.Heat < Cfg.WatchedHeat)
		{
			lawResponse.Text = "The law in " + townLaw.Town + " has no business with you.";
			return lawResponse;
		}
		bool flag = PosseReady(townLaw, bounty);
		int num2 = (flag ? LawRng.Range(Seed, "posse:" + townLaw.Town.ToLowerInvariant(), Day, ++Seq, Cfg.PosseExtraMin, Cfg.PosseExtraMax) : 0);
		lawResponse.Posse = flag;
		lawResponse.Lawmen = townLaw.Deputies + num2;
		lawResponse.Courage = Courage(townLaw, num, bounty, flag, out var parts);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("lawmen=").Append(lawResponse.Lawmen).Append(" posse=")
			.Append(flag ? "yes" : "no")
			.Append(" squad=")
			.Append(num)
			.Append(" bounty=$")
			.Append(bounty)
			.Append(" heat=")
			.Append(townLaw.Heat)
			.Append(" courage=")
			.Append(lawResponse.Courage)
			.Append(" (")
			.Append(parts)
			.Append(')');
		int num3 = ++Seq * 32;
		for (int i = 0; i < lawResponse.Lawmen; i++)
		{
			int num4 = LawRng.Roll(Seed, "lawman:" + townLaw.Town.ToLowerInvariant(), Day, num3 + i);
			bool flag2 = num4 < lawResponse.Courage;
			if (flag2)
			{
				lawResponse.Engaged++;
			}
			stringBuilder.Append("; ").Append((i == 0) ? "sheriff" : ("man" + (i + 1))).Append(" roll=")
				.Append(num4)
				.Append(" vs courage=")
				.Append(lawResponse.Courage)
				.Append(" -> ")
				.Append(flag2 ? "engage" : "back_down");
		}
		lawResponse.Trace = stringBuilder.ToString();
		Dirty = true;
		if (lawResponse.Engaged == 0)
		{
			lawResponse.Outcome = "backed_down";
			lawResponse.Text = lawResponse.Lawmen + " lawmen in " + townLaw.Town + " take one look at you" + ((num > 0) ? (" and your " + num + " men") : "") + " and find somewhere else to be.";
		}
		else if (flag)
		{
			lawResponse.Outcome = "posse";
			lawResponse.Text = "A posse of " + lawResponse.Lawmen + " rides out of " + townLaw.Town + " - " + lawResponse.Engaged + " of them mean it.";
			BusNote(townLaw.Town, "A posse of " + lawResponse.Lawmen + " rode out of " + townLaw.Town + " after you.");
		}
		else
		{
			lawResponse.Outcome = "confront";
			lawResponse.Text = lawResponse.Engaged + " of " + lawResponse.Lawmen + " lawmen in " + townLaw.Town + " step up; the rest hang back.";
		}
		AddRoll("lawmen", townLaw.Town, lawResponse.Outcome + "; " + lawResponse.Trace);
		return lawResponse;
	}

	public string RecordCapture(string town)
	{
		if (string.IsNullOrWhiteSpace(town))
		{
			return "town required";
		}
		string text = LivingCheck();
		if (text != null)
		{
			return "refused: " + text;
		}
		TownLaw townLaw = TownOrNew(town);
		townLaw.Captures++;
		Dirty = true;
		int num = Points(townLaw);
		if (num == 0)
		{
			Note("CAPTURE", townLaw.Town + " captured with no charges -> released");
			return "released: the law in " + townLaw.Town + " holds nothing against you";
		}
		if (Capital(townLaw))
		{
			if (Cfg.PermadeathMode == "off")
			{
				string text2 = DeathCore(townLaw.Town, "law", 0, "hanged (PermadeathMode=off: normal death cost)");
				ClearCharges(townLaw, 0);
				townLaw.Outcome = "";
				Note("CAPTURE", townLaw.Town + " capital capture, PermadeathMode=off -> normal death cost");
				return "hanging (permadeath off): treated as a normal death; " + text2;
			}
			townLaw.Outcome = "hanging";
			Permadeath("hanged", townLaw.Town);
			BusNote(townLaw.Town, Char.Name + " was hanged in " + townLaw.Town + " on " + Points(townLaw) + " charges. Dead stays dead.");
			return "hanging: " + Char.Name + " was hanged in " + townLaw.Town + " (charges=" + num + ", lawmen killed=" + townLaw.LawKill + ") - PERMADEATH; succession pending";
		}
		int num2 = LawRng.Clamp(num * Cfg.JailDaysPerCharge, Cfg.JailDaysMin, Cfg.JailDaysMax);
		Char.State = "jailed";
		Char.JailedUntilDay = Day + num2;
		Char.JailTown = townLaw.Town;
		townLaw.Outcome = "jail";
		ClearCharges(townLaw, Math.Min(townLaw.Heat, 20));
		Note("CAPTURE", townLaw.Town + " jail " + num2 + " days (charges=" + num + " served)");
		BusNote(townLaw.Town, Char.Name + " was locked up in " + townLaw.Town + " for " + num2 + " days.");
		return "jail: " + num2 + " days in " + townLaw.Town + " (charges=" + num + " served), out on day " + Char.JailedUntilDay;
	}

	private static void ClearCharges(TownLaw t, int heat)
	{
		t.Murder = (t.Robbery = (t.Kidnap = (t.Arson = (t.LawKill = 0))));
		t.Bounty = 0;
		t.Heat = heat;
	}

	private void Permadeath(string cause, string town)
	{
		Char.State = "permadead";
		Char.Cause = cause;
		Char.DiedDay = Day;
		Char.DiedTown = town ?? "";
		Char.Deaths++;
		Char.Succession = "pending";
		Char.JailedUntilDay = -1;
		FallenList.Add(new Fallen
		{
			Id = Char.Id,
			Name = Char.Name,
			Cause = cause,
			Town = (town ?? ""),
			Generation = Char.Generation,
			Day = Day
		});
		Dirty = true;
		Note("PERMADEATH", Char.Id + " " + Char.Name + " " + cause + " in " + town + " day " + Day);
		if (cause != "hanged")
		{
			BusNote(town, Char.Name + " died in " + town + ". Dead stays dead.");
		}
	}

	public string RecordDeath(string town, string killerGang, int cashOnHand)
	{
		if (Char.Permadead)
		{
			return "refused: dead stays dead: " + Char.Name + " is gone (" + Char.Cause + ") - choose a successor first";
		}
		town = (string.IsNullOrWhiteSpace(town) ? Cfg.Town : town.Trim());
		TownOrNew(town);
		string text = DeathCore(town, (killerGang ?? "").Trim().ToLowerInvariant(), cashOnHand, null);
		if (Cfg.PermadeathMode == "always")
		{
			Permadeath("killed", town);
			return "ok: PERMADEATH (mode always); " + text;
		}
		return "ok: " + text;
	}

	private string DeathCore(string town, string killer, int cash, string why)
	{
		cash = Math.Max(0, cash);
		DeathCost deathCost = new DeathCost
		{
			Day = Day,
			Town = (town ?? ""),
			KillerGang = (killer ?? ""),
			Character = Char.Name,
			CashOnHand = cash,
			CashLost = cash * Cfg.DeathCashLossPct / 100,
			PurseSafe = true,
			RespectLossTown = Cfg.DeathRespectTown,
			RespectLossElsewhere = Cfg.DeathRespectElsewhere,
			CrewLoyaltyHit = Cfg.DeathCrewLoyaltyHit,
			WeakCrewBelow = Cfg.WeakCrewBelow,
			WeakCrewLeaveChance = Cfg.WeakCrewLeaveChance,
			RivalWindowDays = Cfg.RivalWindowDays,
			KillerBraveryGain = ((!string.IsNullOrEmpty(killer) && !(killer == "law")) ? Cfg.KillerBraveryGain : 0),
			WakeInjured = true,
			GunsLost = Cfg.LoseGunsOnDeath,
			Permadeath = (Cfg.PermadeathMode == "always")
		};
		deathCost.CashKept = cash - deathCost.CashLost;
		DeathCosts.Add(deathCost);
		while (DeathCosts.Count > Cfg.DeathCostsKept)
		{
			DeathCosts.RemoveAt(0);
		}
		Char.Deaths++;
		Dirty = true;
		Note("DEATH", deathCost.Line() + ((why != null) ? (" (" + why + ")") : ""));
		BusNote(deathCost.Town, Char.Name + " went down in " + deathCost.Town + ((deathCost.KillerGang.Length > 0 && deathCost.KillerGang != "law") ? (" at the hands of the " + deathCost.KillerGang) : "") + ". Lost $" + deathCost.CashLost + (deathCost.GunsLost ? " and his guns" : "") + "; respect in " + deathCost.Town + " -" + deathCost.RespectLossTown + ".");
		return deathCost.Line();
	}

	public string WeakCrewRoll(string man, int loyalty)
	{
		if (loyalty >= Cfg.WeakCrewBelow)
		{
			return "stays: loyalty " + loyalty + " >= " + Cfg.WeakCrewBelow;
		}
		int num = LawRng.Roll(Seed, "crewleave:" + man, Day, ++Seq);
		bool flag = num < Cfg.WeakCrewLeaveChance;
		string text = "roll=" + num + " vs leaveChance=" + Cfg.WeakCrewLeaveChance + " -> " + (flag ? "leaves" : "stays") + "; loyalty=" + loyalty;
		AddRoll("crewleave", man ?? "", text);
		return (flag ? "leaves: " : "stays: ") + text;
	}

	public string ChooseSuccession(string mode, string newName)
	{
		if (!Char.Permadead || Char.Succession != "pending")
		{
			return "refused: no succession pending (" + Char.Name + " is " + Char.State + ")";
		}
		string text;
		switch ((mode ?? "").Trim().ToLowerInvariant())
		{
		case "underboss":
		case "underboss_takeover":
			text = "underboss_takeover";
			break;
		case "fresh":
		case "new":
		case "new_character_same_world":
			text = "new_character_same_world";
			break;
		default:
			return "unknown succession '" + mode + "' (underboss | fresh)";
		}
		string text2 = ((!string.IsNullOrWhiteSpace(newName)) ? newName.Trim() : ((text == "underboss_takeover") ? "Your underboss" : "A stranger"));
		Character @char = Char;
		@char.Succession = text;
		int generation = @char.Generation + 1;
		string id;
		for (id = "c" + generation; FallenList.Any((Fallen f) => f.Id == id); id += "b")
		{
		}
		Char = new Character
		{
			Id = id,
			Name = text2,
			Generation = generation,
			BornDay = Day
		};
		LastSuccession = text + ":" + @char.Id + "->" + id;
		foreach (TownLaw town in Towns)
		{
			bool num = town.Outcome == "hanging";
			ClearCharges(town, (text == "underboss_takeover") ? (town.Heat / 2) : 0);
			if (num || town.Outcome == "jail")
			{
				town.Outcome = "";
			}
			if (text == "new_character_same_world")
			{
				town.BribeState = "none";
				town.BribeUntilDay = -1;
				town.BribePaid = 0;
			}
		}
		Dirty = true;
		Note("SUCCESSION", @char.Id + " " + @char.Name + " -> " + id + " " + text2 + " (" + text + ")");
		BusNote(Cfg.Town, (text == "underboss_takeover") ? (text2 + " takes over what " + @char.Name + " left behind.") : ("A new face, " + text2 + ", rides into " + Cfg.Town + ". Nobody knows him yet."));
		return "ok: " + text + "; " + text2 + " (generation " + generation + ") - " + @char.Name + " stays dead";
	}

	public string SetSquadSize(int n)
	{
		SquadSize = LawRng.Clamp(n, 0, 20);
		Dirty = true;
		return "squad now " + SquadSize;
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
	}

	private void DailyTick()
	{
		Note("DAY", "day " + Day);
		foreach (TownLaw town in Towns)
		{
			if (town.BribeState == "active" && Day > town.BribeUntilDay)
			{
				town.BribeState = "expired";
				Note("BRIBE", town.Town + " bribe ran out (day " + Day + "), charges=" + Points(town) + " stacking again");
				BusNote(town.Town, "The arrangement with the law in " + town.Town + " has run out. They are watching again.");
			}
			if (town.Bribed(Day))
			{
				town.Heat = Math.Max(0, town.Heat - Cfg.BribedHeatDecayPerDay);
			}
			else
			{
				town.Heat = Math.Max(HeatFloor(town), Math.Max(0, town.Heat - Cfg.HeatDecayPerDay));
			}
		}
		if (Char.State == "jailed" && Day >= Char.JailedUntilDay)
		{
			TownLaw townLaw = T(Char.JailTown);
			if (townLaw != null && townLaw.Outcome == "jail")
			{
				townLaw.Outcome = "";
			}
			Note("JAIL", Char.Name + " released from " + Char.JailTown + " day " + Day);
			BusNote(Char.JailTown, Char.Name + " walked out of the " + Char.JailTown + " jail.");
			Char.State = "alive";
			Char.JailedUntilDay = -1;
			Char.JailTown = "";
		}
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
			case "CRIME":
			case "BRIBE":
			case "CAPTURE":
			case "DEATH":
			case "PERMADEATH":
			case "SUCCESSION":
			case "LADDER":
				break;
			}
		}
		Log("INFO", cat + " " + text);
	}

	private void BusNote(string town, string text)
	{
		try
		{
			if (World != null && World.Available)
			{
				World.Note(string.IsNullOrEmpty(town) ? Cfg.Town : town, "LAW", text);
			}
		}
		catch (Exception ex)
		{
			Log("ERROR", "WorldSim.Note: " + ex.Message);
		}
	}

	public string Query(string what, string arg)
	{
		what = (what ?? "").Trim().ToLowerInvariant();
		string text = (string.IsNullOrWhiteSpace(arg) ? null : arg.Trim());
		TownLaw townLaw = ((text == null) ? null : T(text));
		switch (what)
		{
		case "version":
			return "0.1.0";
		case "heat":
			if (text != null)
			{
				if (townLaw != null)
				{
					return Inv.S(townLaw.Heat);
				}
				return "0";
			}
			return string.Join(";", Towns.Select((TownLaw x) => x.Town + "=" + Inv.S(x.Heat)));
		case "stage":
			if (text != null)
			{
				return Stage(townLaw);
			}
			return string.Join(";", Towns.Select((TownLaw x) => x.Town + "=" + Stage(x)));
		case "bounty":
			if (text != null)
			{
				if (townLaw != null)
				{
					return Inv.S(townLaw.Bounty);
				}
				return "0";
			}
			return Inv.S(Towns.Sum((TownLaw x) => x.Bounty));
		case "charges":
			if (text != null)
			{
				if (townLaw != null)
				{
					return Charges(townLaw);
				}
				return "town=" + text + ";points=0";
			}
			return string.Join("\n", Towns.Where((TownLaw x) => Points(x) > 0).Select(Charges));
		case "lawmen":
			if (text != null)
			{
				if (townLaw != null)
				{
					return Lawmen(townLaw);
				}
				return "unknown town";
			}
			return string.Join("\n", Towns.Select(Lawmen));
		case "bribe":
			if (text != null)
			{
				if (townLaw != null)
				{
					return BribeLine(townLaw);
				}
				return "unknown town";
			}
			return string.Join("\n", Towns.Where((TownLaw x) => x.BribeState != "none").Select(BribeLine));
		case "character":
			return CharacterLine();
		case "fallen":
			return string.Join("\n", FallenList.Select((Fallen f) => "id=" + f.Id + ";name=" + f.Name + ";cause=" + f.Cause + ";town=" + f.Town + ";generation=" + Inv.S(f.Generation) + ";day=" + Inv.S(f.Day)));
		case "deathcost":
			if (DeathCosts.Count != 0)
			{
				return DeathCosts[DeathCosts.Count - 1].Line();
			}
			return "none";
		case "deathrules":
			return "cashLossPct=" + Inv.S(Cfg.DeathCashLossPct) + ";purseSafe=true;respectTown=" + Inv.S(Cfg.DeathRespectTown) + ";respectElsewhere=" + Inv.S(Cfg.DeathRespectElsewhere) + ";crewLoyalty=" + Inv.S(Cfg.DeathCrewLoyaltyHit) + ";loseGunsOnDeath=" + (Cfg.LoseGunsOnDeath ? "true" : "false") + ";permadeathMode=" + Cfg.PermadeathMode + ";inventoryWrites=none";
		case "squad":
			return Inv.S(SquadSize);
		case "debug":
		{
			if (!int.TryParse(arg ?? "", out var result) || result <= 0)
			{
				result = 10;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DiceRoll item in Rolls.Skip(Math.Max(0, Rolls.Count - result)))
			{
				stringBuilder.Append(item.Line()).Append('\n');
			}
			foreach (TraceEntry item2 in Trace.Skip(Math.Max(0, Trace.Count - result)))
			{
				stringBuilder.Append(item2.Line()).Append('\n');
			}
			return stringBuilder.ToString().TrimEnd('\n');
		}
		case "status":
			return "day=" + Inv.S(Day) + ";hour=" + Inv.S(Hour) + ";character=" + Char.Name + ";state=" + Char.State + ";towns=" + Inv.S(Towns.Count) + ";wanted=" + Inv.S(Towns.Count((TownLaw x) => Points(x) > 0)) + ";bribed=" + Inv.S(Towns.Count((TownLaw x) => x.Bribed(Day))) + ";fallen=" + Inv.S(FallenList.Count) + ";squad=" + Inv.S(SquadSize) + ";permadeath=" + Cfg.PermadeathMode + ";load=" + LoadSource;
		default:
			return null;
		}
	}

	private string Charges(TownLaw t)
	{
		return "town=" + t.Town + ";points=" + Inv.S(Points(t)) + ";murder=" + Inv.S(t.Murder) + ";robbery=" + Inv.S(t.Robbery) + ";kidnap=" + Inv.S(t.Kidnap) + ";arson=" + Inv.S(t.Arson) + ";law_kill=" + Inv.S(t.LawKill) + ";bounty=" + Inv.S(t.Bounty) + ";capital=" + (Capital(t) ? "true" : "false") + ";stage=" + Stage(t) + ";unwitnessed=" + Inv.S(t.Unwitnessed) + ";covered=" + Inv.S(t.SuppressedByBribe);
	}

	private string Lawmen(TownLaw t)
	{
		return "town=" + t.Town + ";deputies=" + Inv.S(t.Deputies) + ";bravery=" + Inv.S(t.Bravery) + ";heat=" + Inv.S(t.Heat) + ";posseReady=" + (PosseReady(t, t.Bounty) ? "true" : "false") + ";posseSize=" + Inv.S(t.Deputies + Cfg.PosseExtraMin) + ".." + Inv.S(t.Deputies + Cfg.PosseExtraMax);
	}

	private string BribeLine(TownLaw t)
	{
		return "town=" + t.Town + ";state=" + ((t.BribeState == "active" && !t.Bribed(Day)) ? "expired" : t.BribeState) + ";active=" + (t.Bribed(Day) ? "true" : "false") + ";until=" + Inv.S(t.BribeUntilDay) + ";paid=" + Inv.S(t.BribePaid) + ";total=" + Inv.S(t.BribeTotal) + ";minimum=" + Inv.S(BribeMinimum(t, Cfg.BribeDefaultDays)) + ";days=" + Inv.S(Cfg.BribeDefaultDays);
	}

	public string CharacterLine()
	{
		Character @char = Char;
		string text = ((!@char.Permadead) ? @char.State : ((@char.Cause == "hanged") ? "hanged" : "permadead"));
		return "id=" + @char.Id + ";name=" + @char.Name + ";state=" + text + ";permadead=" + (@char.Permadead ? "true" : "false") + ";cause=" + @char.Cause + ";generation=" + Inv.S(@char.Generation) + ";succession=" + ((@char.Succession.Length > 0) ? @char.Succession : "none") + ";jailedUntil=" + Inv.S(@char.JailedUntilDay) + ";jailTown=" + @char.JailTown + ";deaths=" + Inv.S(@char.Deaths) + ";fallen=" + Inv.S(FallenList.Count) + ";lastSuccession=" + LastSuccession;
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
		Load(() => LawRng.NewSeed(DateTime.Now));
	}

	public void Load(Func<ulong> freshSeed)
	{
		LoadProblems.Clear();
		string source = "fresh";
		LawSnapshot lawSnapshot = null;
		if (Store != null)
		{
			lawSnapshot = Store.Load(FromFileText, out source, LoadProblems, out CorruptCopy);
		}
		LoadSource = ((lawSnapshot == null) ? "fresh" : source);
		if (lawSnapshot == null)
		{
			NewWorld(freshSeed());
			Note("SYSTEM", "fresh save" + ((LoadProblems.Count > 0) ? (" (" + string.Join("; ", LoadProblems) + ")") : ""));
			return;
		}
		Seed = lawSnapshot.Seed;
		Day = lawSnapshot.Day;
		Hour = lawSnapshot.Hour;
		LocalAnchorTickDay = lawSnapshot.LocalAnchorTickDay;
		SquadSize = lawSnapshot.SquadSize;
		Seq = lawSnapshot.Seq;
		LastSuccession = lawSnapshot.LastSuccession;
		Char = lawSnapshot.Char;
		Towns.Clear();
		Towns.AddRange(lawSnapshot.Towns);
		foreach (string town in Cfg.Towns)
		{
			if (T(town) == null)
			{
				Towns.Add(SeedTown(town));
			}
		}
		FallenList.Clear();
		FallenList.AddRange(lawSnapshot.Fallen);
		DeathCosts.Clear();
		DeathCosts.AddRange(lawSnapshot.DeathCosts);
		Rolls.Clear();
		Rolls.AddRange(lawSnapshot.Rolls);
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
		stringBuilder.Append("{\n  \"format\": \"").Append("KATHETO.StrictLaw.save").Append("\",\n  \"version\": ")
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
		return DataJson(new LawSnapshot
		{
			Seed = Seed,
			Day = Day,
			Hour = Hour,
			LocalAnchorTickDay = LocalAnchorTickDay,
			SquadSize = SquadSize,
			Seq = Seq,
			LastSuccession = LastSuccession,
			Char = Char,
			Towns = Towns,
			Fallen = FallenList,
			DeathCosts = DeathCosts,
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

	private static string DataJson(LawSnapshot s)
	{
		StringBuilder stringBuilder = new StringBuilder(4096);
		stringBuilder.Append("{\n    \"writtenBy\": ");
		MiniJson.Q(stringBuilder, "StrictLaw 0.1.0");
		stringBuilder.Append(",\n    \"seed\": ");
		MiniJson.Q(stringBuilder, s.Seed.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append(",\n    \"day\": ").Append(Inv.S(s.Day));
		stringBuilder.Append(",\n    \"hour\": ").Append(Inv.S(s.Hour));
		stringBuilder.Append(",\n    \"localAnchorTickDay\": ").Append(Inv.S(s.LocalAnchorTickDay));
		stringBuilder.Append(",\n    \"squadSize\": ").Append(Inv.S(s.SquadSize));
		stringBuilder.Append(",\n    \"seq\": ").Append(Inv.S(s.Seq));
		stringBuilder.Append(",\n    \"lastSuccession\": ");
		MiniJson.Q(stringBuilder, s.LastSuccession ?? "");
		Character @char = s.Char;
		stringBuilder.Append(",\n    \"character\": {");
		Q(stringBuilder, "id", @char.Id, first: true);
		Q(stringBuilder, "name", @char.Name);
		N(stringBuilder, "generation", @char.Generation);
		Q(stringBuilder, "state", @char.State);
		Q(stringBuilder, "cause", @char.Cause);
		Q(stringBuilder, "succession", @char.Succession);
		N(stringBuilder, "jailedUntil", @char.JailedUntilDay);
		Q(stringBuilder, "jailTown", @char.JailTown);
		N(stringBuilder, "diedDay", @char.DiedDay);
		Q(stringBuilder, "diedTown", @char.DiedTown);
		N(stringBuilder, "deaths", @char.Deaths);
		N(stringBuilder, "born", @char.BornDay);
		stringBuilder.Append('}');
		Arr(stringBuilder, "towns", s.Towns, delegate(StringBuilder b, TownLaw t)
		{
			Q(b, "town", t.Town, first: true);
			N(b, "deputies", t.Deputies);
			N(b, "bravery", t.Bravery);
			N(b, "heat", t.Heat);
			N(b, "bounty", t.Bounty);
			N(b, "murder", t.Murder);
			N(b, "robbery", t.Robbery);
			N(b, "kidnap", t.Kidnap);
			N(b, "arson", t.Arson);
			N(b, "lawKill", t.LawKill);
			N(b, "unwitnessed", t.Unwitnessed);
			N(b, "suppressed", t.SuppressedByBribe);
			N(b, "bribeUntil", t.BribeUntilDay);
			N(b, "bribePaid", t.BribePaid);
			N(b, "bribeTotal", t.BribeTotal);
			N(b, "bribes", t.Bribes);
			Q(b, "bribeState", t.BribeState);
			N(b, "lastCrime", t.LastCrimeDay);
			N(b, "captures", t.Captures);
			Q(b, "outcome", t.Outcome);
		});
		Arr(stringBuilder, "fallen", s.Fallen, delegate(StringBuilder b, Fallen f)
		{
			Q(b, "id", f.Id, first: true);
			Q(b, "name", f.Name);
			Q(b, "cause", f.Cause);
			Q(b, "town", f.Town);
			N(b, "generation", f.Generation);
			N(b, "day", f.Day);
		});
		Arr(stringBuilder, "deathCosts", s.DeathCosts, delegate(StringBuilder b, DeathCost d)
		{
			N(b, "day", d.Day, first: true);
			Q(b, "town", d.Town);
			Q(b, "killer", d.KillerGang);
			Q(b, "character", d.Character);
			N(b, "cash", d.CashOnHand);
			N(b, "cashLost", d.CashLost);
			N(b, "cashKept", d.CashKept);
			Bo(b, "purseSafe", d.PurseSafe);
			N(b, "respectTown", d.RespectLossTown);
			N(b, "respectElsewhere", d.RespectLossElsewhere);
			N(b, "crewLoyalty", d.CrewLoyaltyHit);
			N(b, "weakCrewBelow", d.WeakCrewBelow);
			N(b, "weakCrewLeave", d.WeakCrewLeaveChance);
			N(b, "rivalWindow", d.RivalWindowDays);
			N(b, "killerBravery", d.KillerBraveryGain);
			Bo(b, "wakeInjured", d.WakeInjured);
			Bo(b, "gunsLost", d.GunsLost);
			Bo(b, "permadeath", d.Permadeath);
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

	public static LawSnapshot FromFileText(string text)
	{
		Dictionary<string, object> d = MiniJson.Obj(MiniJson.Parse(text), "root");
		if (MiniJson.Text(d, "format") != "KATHETO.StrictLaw.save")
		{
			throw new FormatException("not a StrictLaw save");
		}
		int num = MiniJson.Int(d, "version");
		if (num < 1 || num > 1)
		{
			throw new FormatException("save version " + num + " not supported (this build reads 1.." + 1 + ")");
		}
		Dictionary<string, object> d2 = MiniJson.Obj(MiniJson.Field(d, "data"), "data");
		LawSnapshot s = new LawSnapshot();
		MiniJson.Text(d2, "writtenBy");
		if (!ulong.TryParse(MiniJson.Text(d2, "seed"), NumberStyles.Integer, CultureInfo.InvariantCulture, out s.Seed) || s.Seed == 0L)
		{
			throw new FormatException("seed");
		}
		s.Day = MiniJson.Int(d2, "day");
		s.Hour = MiniJson.Int(d2, "hour");
		s.LocalAnchorTickDay = MiniJson.Int(d2, "localAnchorTickDay");
		s.SquadSize = MiniJson.Int(d2, "squadSize");
		s.Seq = MiniJson.Int(d2, "seq");
		s.LastSuccession = MiniJson.Text(d2, "lastSuccession");
		if (s.Day < 1 || s.Hour < 0 || s.Hour > 23 || s.SquadSize < 0 || s.SquadSize > 20 || s.Seq < 0)
		{
			throw new FormatException("day/hour/squad/seq out of range");
		}
		Dictionary<string, object> d3 = MiniJson.Obj(MiniJson.Field(d2, "character"), "character");
		s.Char = new Character
		{
			Id = MiniJson.Text(d3, "id"),
			Name = MiniJson.Text(d3, "name"),
			Generation = MiniJson.Int(d3, "generation"),
			State = MiniJson.Text(d3, "state"),
			Cause = MiniJson.Text(d3, "cause"),
			Succession = MiniJson.Text(d3, "succession"),
			JailedUntilDay = MiniJson.Int(d3, "jailedUntil"),
			JailTown = MiniJson.Text(d3, "jailTown"),
			DiedDay = MiniJson.Int(d3, "diedDay"),
			DiedTown = MiniJson.Text(d3, "diedTown"),
			Deaths = MiniJson.Int(d3, "deaths"),
			BornDay = MiniJson.Int(d3, "born")
		};
		if (!CharStates.Contains(s.Char.State))
		{
			throw new FormatException("character state " + s.Char.State);
		}
		if (!SuccStates.Contains(s.Char.Succession))
		{
			throw new FormatException("succession " + s.Char.Succession);
		}
		if (s.Char.Id.Length == 0 || s.Char.Generation < 1 || s.Char.Deaths < 0)
		{
			throw new FormatException("character id/generation");
		}
		if (s.Char.Permadead != (s.Char.Succession == "pending"))
		{
			throw new FormatException("permadead character must have succession pending (and only then)");
		}
		foreach (Dictionary<string, object> item in List(d2, "towns"))
		{
			TownLaw t = new TownLaw
			{
				Town = MiniJson.Text(item, "town"),
				Deputies = MiniJson.Int(item, "deputies"),
				Bravery = MiniJson.Int(item, "bravery"),
				Heat = MiniJson.Int(item, "heat"),
				Bounty = MiniJson.Int(item, "bounty"),
				Murder = MiniJson.Int(item, "murder"),
				Robbery = MiniJson.Int(item, "robbery"),
				Kidnap = MiniJson.Int(item, "kidnap"),
				Arson = MiniJson.Int(item, "arson"),
				LawKill = MiniJson.Int(item, "lawKill"),
				Unwitnessed = MiniJson.Int(item, "unwitnessed"),
				SuppressedByBribe = MiniJson.Int(item, "suppressed"),
				BribeUntilDay = MiniJson.Int(item, "bribeUntil"),
				BribePaid = MiniJson.Int(item, "bribePaid"),
				BribeTotal = MiniJson.Int(item, "bribeTotal"),
				Bribes = MiniJson.Int(item, "bribes"),
				BribeState = MiniJson.Text(item, "bribeState"),
				LastCrimeDay = MiniJson.Int(item, "lastCrime"),
				Captures = MiniJson.Int(item, "captures"),
				Outcome = MiniJson.Text(item, "outcome")
			};
			if (t.Town.Trim().Length == 0)
			{
				throw new FormatException("empty town");
			}
			if (t.Heat < 0 || t.Heat > 100 || t.Bounty < 0 || t.Deputies < 0 || t.Bravery < 0 || t.Bravery > 100)
			{
				throw new FormatException("town values out of range for " + t.Town);
			}
			if (t.Murder < 0 || t.Robbery < 0 || t.Kidnap < 0 || t.Arson < 0 || t.LawKill < 0 || t.Unwitnessed < 0 || t.SuppressedByBribe < 0)
			{
				throw new FormatException("negative charges for " + t.Town);
			}
			if (!BribeStates.Contains(t.BribeState))
			{
				throw new FormatException("bribe state " + t.BribeState);
			}
			if (!Outcomes.Contains(t.Outcome))
			{
				throw new FormatException("outcome " + t.Outcome);
			}
			if (s.Towns.Exists((TownLaw x) => string.Equals(x.Town, t.Town, StringComparison.OrdinalIgnoreCase)))
			{
				throw new FormatException("duplicate town " + t.Town);
			}
			s.Towns.Add(t);
		}
		foreach (Dictionary<string, object> item2 in List(d2, "fallen"))
		{
			s.Fallen.Add(new Fallen
			{
				Id = MiniJson.Text(item2, "id"),
				Name = MiniJson.Text(item2, "name"),
				Cause = MiniJson.Text(item2, "cause"),
				Town = MiniJson.Text(item2, "town"),
				Generation = MiniJson.Int(item2, "generation"),
				Day = MiniJson.Int(item2, "day")
			});
		}
		if (s.Fallen.Exists((Fallen f) => f.Id == s.Char.Id) && !s.Char.Permadead)
		{
			throw new FormatException("dead stays dead: fallen character " + s.Char.Id + " marked alive");
		}
		foreach (Dictionary<string, object> item3 in List(d2, "deathCosts"))
		{
			s.DeathCosts.Add(new DeathCost
			{
				Day = MiniJson.Int(item3, "day"),
				Town = MiniJson.Text(item3, "town"),
				KillerGang = MiniJson.Text(item3, "killer"),
				Character = MiniJson.Text(item3, "character"),
				CashOnHand = MiniJson.Int(item3, "cash"),
				CashLost = MiniJson.Int(item3, "cashLost"),
				CashKept = MiniJson.Int(item3, "cashKept"),
				PurseSafe = Bool(item3, "purseSafe"),
				RespectLossTown = MiniJson.Int(item3, "respectTown"),
				RespectLossElsewhere = MiniJson.Int(item3, "respectElsewhere"),
				CrewLoyaltyHit = MiniJson.Int(item3, "crewLoyalty"),
				WeakCrewBelow = MiniJson.Int(item3, "weakCrewBelow"),
				WeakCrewLeaveChance = MiniJson.Int(item3, "weakCrewLeave"),
				RivalWindowDays = MiniJson.Int(item3, "rivalWindow"),
				KillerBraveryGain = MiniJson.Int(item3, "killerBravery"),
				WakeInjured = Bool(item3, "wakeInjured"),
				GunsLost = Bool(item3, "gunsLost"),
				Permadeath = Bool(item3, "permadeath")
			});
		}
		foreach (Dictionary<string, object> item4 in List(d2, "rolls"))
		{
			s.Rolls.Add(new DiceRoll
			{
				Day = MiniJson.Int(item4, "day"),
				Kind = MiniJson.Text(item4, "kind"),
				Subject = MiniJson.Text(item4, "subject"),
				Trace = MiniJson.Text(item4, "trace")
			});
		}
		string text2 = MiniJson.Text(d, "check");
		string text3 = Fnv(DataJson(s)).ToString("X8", CultureInfo.InvariantCulture);
		if (!string.Equals(text2, text3, StringComparison.OrdinalIgnoreCase))
		{
			throw new FormatException("check mismatch (file " + text2 + ", content " + text3 + ")");
		}
		return s;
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

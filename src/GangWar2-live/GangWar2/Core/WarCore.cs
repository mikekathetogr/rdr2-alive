// GangWar v2 core (pure logic, unit tested): declared war with a timer, enemy strength, multi-squad assault plan,
// surrender terms (tribute / territory / the boss's head) with the boss's answer rolled on the human element only.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GangWar2.Core;

internal sealed class W2Config
{
	public bool Enabled = true, DebugLog = false, DirectAssault = true, TributeToWallet = true;
	public string MenuKey = "Ctrl+Shift+PageDown";
	public int WarDays = 5, StartStrengthMin = 40, StartStrengthMax = 100, SurrenderAt = 25, AssaultWinHit = 20, AllyBonusHit = 10, AssaultLossGain = 10, RegenPerDay = 5;
	public int TributeCentsPerDay = 1500, TributeDays = 5, TerritoryPoints = 15, TerritoryStep = 5, MaxSquads = 3, MinMenPerSquad = 2, AssaultMaxMen = 10, AssaultMinutesMax = 8;
	public int AcceptTribute = 90, AcceptTerritory = 70, AcceptHead = 35, AcceptPerPointBelow = 2, RefuseRegain = 5;
	public float ApproachM = 70f, CrewPickRadiusM = 90f, AssaultRadiusM = 60f, ArriveM = 20f, RideSpeed = 3f;
	public int ConvergeAfterSec = 75;
	public string Gangs = "odriscoll:O'Driscoll Boys;laramie:Laramie Gang;lemoyneraiders:Lemoyne Raiders;skinners:Skinner Brothers;murfree:Murfree Brood;delobo:Del Lobos";
	public List<string> Problems = new List<string>();
	public static W2Config From(Ini i)
	{
		var c = new W2Config();
		c.Enabled = i.B("Enabled", c.Enabled); c.DebugLog = i.B("DebugLog", c.DebugLog); c.DirectAssault = i.B("DirectAssault", c.DirectAssault); c.TributeToWallet = i.B("TributeToWallet", c.TributeToWallet);
		c.MenuKey = i.Key("MenuKey", c.MenuKey);
		c.WarDays = i.I("WarDays", c.WarDays, 1, 30); c.StartStrengthMin = i.I("StartStrengthMin", c.StartStrengthMin, 10, 100); c.StartStrengthMax = i.I("StartStrengthMax", c.StartStrengthMax, c.StartStrengthMin, 100);
		c.SurrenderAt = i.I("SurrenderAt", c.SurrenderAt, 0, 90); c.AssaultWinHit = i.I("AssaultWinHit", c.AssaultWinHit, 0, 100); c.AllyBonusHit = i.I("AllyBonusHit", c.AllyBonusHit, 0, 100);
		c.AssaultLossGain = i.I("AssaultLossGain", c.AssaultLossGain, 0, 100); c.RegenPerDay = i.I("RegenPerDay", c.RegenPerDay, 0, 50);
		c.TributeCentsPerDay = i.I("TributeCentsPerDay", c.TributeCentsPerDay, 0, 1000000); c.TributeDays = i.I("TributeDays", c.TributeDays, 1, 60);
		c.TerritoryPoints = i.I("TerritoryPoints", c.TerritoryPoints, 1, 100); c.TerritoryStep = i.I("TerritoryStep", c.TerritoryStep, 1, 5);
		c.MaxSquads = i.I("MaxSquads", c.MaxSquads, 1, 4); c.MinMenPerSquad = i.I("MinMenPerSquad", c.MinMenPerSquad, 1, 6); c.AssaultMaxMen = i.I("AssaultMaxMen", c.AssaultMaxMen, 1, 12); c.AssaultMinutesMax = i.I("AssaultMinutesMax", c.AssaultMinutesMax, 2, 30);
		c.AcceptTribute = i.I("AcceptTribute", c.AcceptTribute, 0, 100); c.AcceptTerritory = i.I("AcceptTerritory", c.AcceptTerritory, 0, 100); c.AcceptHead = i.I("AcceptHead", c.AcceptHead, 0, 100);
		c.AcceptPerPointBelow = i.I("AcceptPerPointBelow", c.AcceptPerPointBelow, 0, 10); c.RefuseRegain = i.I("RefuseRegain", c.RefuseRegain, 0, 50);
		c.ApproachM = i.F("ApproachM", c.ApproachM, 20, 200); c.CrewPickRadiusM = i.F("CrewPickRadiusM", c.CrewPickRadiusM, 10, 300); c.AssaultRadiusM = i.F("AssaultRadiusM", c.AssaultRadiusM, 15, 200);
		c.ArriveM = i.F("ArriveM", c.ArriveM, 5, 60); c.RideSpeed = i.F("RideSpeed", c.RideSpeed, 1, 3); c.ConvergeAfterSec = i.I("ConvergeAfterSec", c.ConvergeAfterSec, 10, 600);
		c.Gangs = i.S("Gangs", c.Gangs);
		c.Problems.AddRange(i.Problems); return c;
	}
	public List<(string id, string name)> GangList() => (Gangs ?? "").Split(';').Select(x => x.Split(':')).Where(p => p.Length >= 2 && p[0].Trim().Length > 0).Select(p => (p[0].Trim(), p[1].Trim())).ToList();
	public string NameOf(string id) => GangList().Where(g => g.id == id).Select(g => g.name).FirstOrDefault() ?? id;
}

internal sealed class War
{
	public int Id; public string Gang = "", State = "active", How = "", Term = ""; // active | surrendered | expired | called_off
	public int StartDay, EndDay, Strength, Assaults, Wins, LastRegenDay, OfferDay = -1, TributeLeft, TerritoryLeft, Refusals;
	public long TributePaidCents, TributeOwedCents;
}

internal static class Squads
{
	/// split men (nearest first) into up to max squads of at least minPer men; returns squad index per man
	public static List<List<int>> Split(IList<int> men, int maxSquads, int minPer)
	{
		int n = men.Count; var res = new List<List<int>>();
		if (n == 0) return res;
		int k = Math.Max(1, Math.Min(maxSquads, n / Math.Max(1, minPer)));
		for (int i = 0; i < k; i++) res.Add(new List<int>());
		for (int i = 0; i < n; i++) res[i % k].Add(men[i]);
		return res;
	}
	/// approach points on a ring around the target, the first one on Mike's side, the rest spread evenly
	public static List<(float x, float y)> Approaches(float tx, float ty, float fromX, float fromY, int squads, float radius)
	{
		var l = new List<(float, float)>();
		double baseA = Math.Atan2(fromY - ty, fromX - tx);
		for (int i = 0; i < squads; i++) { double a = baseA + i * (2 * Math.PI / Math.Max(1, squads)); l.Add(((float)(tx + Math.Cos(a) * radius), (float)(ty + Math.Sin(a) * radius))); }
		return l;
	}
}

internal sealed class W2State
{
	public const string Format = "katheto-gangwar2"; public const int Version = 1;
	public ulong Seed = 1; public int NextId = 1;
	public List<War> Wars = new List<War>();
	public List<string> News = new List<string>();
	public void Note(string s) { News.Add(s); while (News.Count > 40) News.RemoveAt(0); }
	public IEnumerable<War> Running => Wars.Where(w => w.State == "active");
	public IEnumerable<War> Paying => Wars.Where(w => w.State == "surrendered" && (w.TributeLeft > 0 || w.TerritoryLeft > 0));

	/// holdAvg = the gang's average turf hold where it is top rival (Nemesis), 0 if unknown
	public string Declare(W2Config c, string gang, int day, int holdAvg, bool allyIsThisGang)
	{
		if (string.IsNullOrEmpty(gang)) return "no:no gang";
		if (Running.Any(w => w.Gang == gang)) return "no:You are already at war with the " + c.NameOf(gang) + ".";
		if (allyIsThisGang) return "no:You have a pact with the " + c.NameOf(gang) + ". Break it first.";
		int str = Rng.Clamp(holdAvg > 0 ? (int)Math.Round(holdAvg * 1.2) : 70, c.StartStrengthMin, c.StartStrengthMax);
		var w = new War { Id = NextId++, Gang = gang, StartDay = day, EndDay = day + c.WarDays, Strength = str, LastRegenDay = day };
		Wars.Add(w); while (Wars.Count > 20) { int i = Wars.FindIndex(x => x.State != "active" && x.TributeLeft == 0 && x.TerritoryLeft == 0); if (i < 0) break; Wars.RemoveAt(i); }
		Note("day " + day + ": WAR declared on the " + c.NameOf(gang) + " (strength " + str + ", " + c.WarDays + " days)");
		return "ok:War on the " + c.NameOf(gang) + ". " + c.WarDays + " days to break them (strength " + str + ").";
	}
	public string Assaulted(W2Config c, War w, bool won, bool allyJoined, int day)
	{
		if (w == null || w.State != "active") return "no war";
		w.Assaults++;
		int before = w.Strength;
		if (won) { w.Wins++; w.Strength = Math.Max(0, w.Strength - c.AssaultWinHit - (allyJoined ? c.AllyBonusHit : 0)); }
		else w.Strength = Math.Min(100, w.Strength + c.AssaultLossGain);
		string s = "assault " + (won ? "won" : "lost") + (allyJoined ? " (ally rode with you)" : "") + ": strength " + before + " -> " + w.Strength;
		Note("day " + day + ": " + c.NameOf(w.Gang) + " " + s);
		return s;
	}
	/// once per game day: regen, timer. Returns event lines.
	public List<string> DayTick(W2Config c, int day)
	{
		var ev = new List<string>();
		foreach (var w in Running.ToList())
		{
			if (day > w.LastRegenDay) { int d = day - w.LastRegenDay; w.LastRegenDay = day; w.Strength = Math.Min(100, w.Strength + d * c.RegenPerDay); }
			if (day >= w.EndDay) { w.State = "expired"; w.How = "timer ran out"; ev.Add("EXPIRED " + w.Gang); Note("day " + day + ": the war with the " + c.NameOf(w.Gang) + " burned out - nobody won"); }
		}
		return ev;
	}
	public bool CanOffer(W2Config c, War w, int day) => w != null && w.State == "active" && w.Strength <= c.SurrenderAt && w.OfferDay != day;
	public int AcceptChance(W2Config c, War w, string term)
	{
		int b = term == "tribute" ? c.AcceptTribute : term == "territory" ? c.AcceptTerritory : c.AcceptHead;
		return Rng.Clamp(b + Math.Max(0, c.SurrenderAt - w.Strength) * c.AcceptPerPointBelow, 0, 100);
	}
	/// Mike names the term; the boss answers (dice). ok -> the war ends with that term owed.
	public string Offer(W2Config c, War w, string term, int day, out string trace)
	{
		trace = "";
		if (!CanOffer(c, w, day)) { trace = "not offerable"; return "no:" + (w == null ? "No war." : w.Strength > c.SurrenderAt ? "They're not beaten yet (strength " + w.Strength + ", surrender at " + c.SurrenderAt + ")." : "They already answered today."); }
		if (term != "tribute" && term != "territory" && term != "head") return "no:unknown term";
		w.OfferDay = day;
		int ch = AcceptChance(c, w, term), roll = Rng.Roll(Seed, "terms|" + w.Gang + "|" + term, day, w.Id * 31 + w.Refusals);
		trace = "roll=" + roll + " vs chance=" + ch + " term=" + term + " strength=" + w.Strength;
		if (roll >= ch) { w.Refusals++; w.Strength = Math.Min(100, w.Strength + c.RefuseRegain); Note("day " + day + ": the " + c.NameOf(w.Gang) + " refused " + term + " and fight on"); return "no:The " + c.NameOf(w.Gang) + " spit at your terms and fight on (strength " + w.Strength + ")."; }
		w.State = "surrendered"; w.Term = term; w.How = "surrendered: " + term;
		if (term == "tribute") w.TributeLeft = c.TributeDays;
		if (term == "territory") w.TerritoryLeft = c.TerritoryPoints;
		Note("day " + day + ": the " + c.NameOf(w.Gang) + " SURRENDER - " + term);
		return "ok:" + (term == "tribute" ? "They'll pay " + Kit.Money(c.TributeCentsPerDay) + " a day for " + c.TributeDays + " days." : term == "territory" ? "They pull out and cede ground (" + c.TerritoryPoints + " turf points to you)." : "They'll give up their boss. Go and collect him.");
	}
	/// daily tribute; returns cents due today (caller pays it out and calls Paid)
	public int TributeDue(W2Config c, War w, int day)
	{
		if (w.Term != "tribute" || w.TributeLeft <= 0 || w.LastRegenDay == day) return 0;
		w.LastRegenDay = day; w.TributeLeft--; return c.TributeCentsPerDay;
	}
	/// next territory step (0 = nothing left)
	public int TerritoryStep(W2Config c, War w)
	{
		if (w.Term != "territory" || w.TerritoryLeft <= 0) return 0;
		int s = Math.Min(c.TerritoryStep, w.TerritoryLeft); w.TerritoryLeft -= s; return s;
	}
	public string CallOff(W2Config c, string gang, int day)
	{
		var w = Running.FirstOrDefault(x => x.Gang == gang); if (w == null) return "no:no war";
		w.State = "called_off"; w.How = "Mike called it off"; Note("day " + day + ": Mike called off the war with the " + c.NameOf(gang));
		return "ok:You call off the war with the " + c.NameOf(gang) + ".";
	}

	public Dictionary<string, object> ToData() => new Dictionary<string, object>
	{
		["seed"] = Seed.ToString(CultureInfo.InvariantCulture), ["nextId"] = NextId, ["news"] = News.Cast<object>().ToList(),
		["wars"] = Wars.Select(w => (object)new Dictionary<string, object> { ["id"] = w.Id, ["gang"] = w.Gang, ["state"] = w.State, ["how"] = w.How, ["term"] = w.Term, ["start"] = w.StartDay, ["end"] = w.EndDay, ["strength"] = w.Strength, ["assaults"] = w.Assaults, ["wins"] = w.Wins, ["regen"] = w.LastRegenDay, ["offerDay"] = w.OfferDay, ["tributeLeft"] = w.TributeLeft, ["territoryLeft"] = w.TerritoryLeft, ["refusals"] = w.Refusals, ["paid"] = w.TributePaidCents, ["owed"] = w.TributeOwedCents }).ToList(),
	};
	public static W2State FromData(Dictionary<string, object> d)
	{
		var s = new W2State { Seed = CJson.U(d, "seed", 1), NextId = Math.Max(1, CJson.I(d, "nextId", 1)) };
		foreach (var o in CJson.L(d, "news")) s.News.Add(o as string ?? "");
		foreach (var o in CJson.L(d, "wars"))
		{
			var e = CJson.O(o);
			var w = new War { Id = CJson.I(e, "id"), Gang = CJson.S(e, "gang"), State = CJson.S(e, "state"), How = CJson.S(e, "how"), Term = CJson.S(e, "term"), StartDay = CJson.I(e, "start"), EndDay = CJson.I(e, "end"), Strength = CJson.I(e, "strength"), Assaults = CJson.I(e, "assaults"), Wins = CJson.I(e, "wins"), LastRegenDay = CJson.I(e, "regen"), OfferDay = CJson.I(e, "offerDay", -1), TributeLeft = CJson.I(e, "tributeLeft"), TerritoryLeft = CJson.I(e, "territoryLeft"), Refusals = CJson.I(e, "refusals"), TributePaidCents = CJson.Lg(e, "paid"), TributeOwedCents = CJson.Lg(e, "owed") };
			if (w.State != "active" && w.State != "surrendered" && w.State != "expired" && w.State != "called_off") throw new FormatException("war state " + w.State);
			s.Wars.Add(w);
		}
		return s;
	}
}

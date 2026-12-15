using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.466 (Mike 12 Dec 00:27-00:29 "ok keep it", the strategy tent "next to the cells and campfire ... wherever your camp
// or hideout is"): a new paid camp upgrade, "Strategy tent" (one tier, $80 from the camp chest, normal upkeep, can be
// damaged in a raid and repaired like the others). Once built, a tent, a table with a map and a lantern on it, and two
// chairs are laid out in front of your camp fire (front-left, clear of the tents, posts, cage and wagon) and at each of
// your hideouts (clear of the cage, post and fire). The camp menu gets "Read the map (strategy tent)": for every gang
// with a reason to come for you it tells you how strong they are, whether they know where you camp, which of your men
// they hold, and the odds they raid you each half day once the camp's quiet spell is over - the same numbers the
// raid roll uses. Kill switch: Outfit.ini StratTent=false (hides the upgrade, the props and the row).
public sealed partial class OutfitScript
{
	private sealed class StratProp07466
	{
		public string Label;
		public string[] Names;
		public int Pick = -1;
		public Vector3 At;
		public float Head;
		public bool OnTable;
		public int Obj;
		public bool Done;
	}

	private sealed class StratSite07466
	{
		public string Kind = "strat";

		public Vector3 Center;

		public Vector3 Anchor;
		public int Start;
		public int Table;
		public float TableTop = float.NaN;
		public bool Logged;
		public readonly List<StratProp07466> Props = new List<StratProp07466>();
	}

	private readonly Dictionary<string, StratSite07466> _strat07466 = new Dictionary<string, StratSite07466>();

	private int _stratNext07466;

	private static readonly string[] StTent07466 = new string[2] { "p_ambtentoilskin01x", "p_ambtentscrub01b" };

	private static readonly string[] StTable07466 = new string[3] { "p_table05x", "p_table01x", "p_table02x" };

	private static readonly string[] StMap07466 = new string[3] { "p_map01x", "p_map02x", "p_cs_map01x" };

	private static readonly string[] StLantern07466 = new string[2] { "p_lantern05x", "p_lantern09x" };

	private static readonly string[] StChair07466 = new string[3] { "p_chair05x", "p_woodenchair01x", "p_stool01x" };

	private bool StratOn07466()
	{
		return Cfg.UpgEnabled && Cfg.StratTent && Tier("strat") > 0;
	}

	// Called from UpgTick (camp set, no mission).
	private void StratTentTick07466()
	{
		int now = Game.GameTime;
		if (now < _stratNext07466)
		{
			return;
		}
		_stratNext07466 = now + 500;
		Dictionary<string, (Vector3 center, Vector3 anchor)> want = new Dictionary<string, (Vector3, Vector3)>();
		Vector3 pp = PPos;
		SaveData d = Store.Data;
		if (StratOn07466())
		{
			if (d.CampSet && Dist2D(pp, CampCenter) <= Cfg.CampSpawnRadius)
			{
				Vector3 c = CampCenter;
				double a = (double)Cfg.StratTentDeg * Math.PI / 180.0;
				Vector3 s = Offset(c, d.CampH, (float)Math.Cos(a) * Cfg.StratTentM, (float)Math.Sin(a) * Cfg.StratTentM);
				want["camp"] = (s, c);
			}
			if (Cfg.HideoutVisible && d.Districts != null)
			{
				foreach (DistrictState ds in d.Districts.Values)
				{
					if (ds != null && ds.HasHideout && Dist2D07460(pp, ds.HideX, ds.HideY) <= 120f)
					{
						Vector3 h = new Vector3(ds.HideX, ds.HideY, ds.HideZ);
						float a0 = (float)(Math.Abs((ds.Key ?? "").GetHashCode()) % 360);
						want["hide:" + ds.Key] = (Ring07446(h, a0 + 120f, 7f), h);
					}
				}
			}
		}
		if (InfOn07468() && d.CampSet && Dist2D(pp, CampCenter) <= Cfg.CampSpawnRadius)
		{
			Vector3 c2 = CampCenter;
			double a2 = (double)Cfg.InfirmaryDeg * Math.PI / 180.0;
			want["inf"] = (Offset(c2, d.CampH, (float)Math.Cos(a2) * Cfg.InfirmaryM, (float)Math.Sin(a2) * Cfg.InfirmaryM), c2);
		}
		if (BarrOn07469() && d.CampSet && Dist2D(pp, CampCenter) <= Cfg.CampSpawnRadius)
		{
			want["barr" + Tier("barr")] = (CampCenter, CampCenter);
		}
		if (CorralOn07473() && d.CampSet && Dist2D(pp, CampCenter) <= Cfg.CampSpawnRadius)
		{
			double a5 = (double)Cfg.CorralDeg * Math.PI / 180.0;
			want["corral"] = (Offset(CampCenter, d.CampH, (float)Math.Cos(a5) * Cfg.CorralM, (float)Math.Sin(a5) * Cfg.CorralM), CampCenter);
		}
		if (CookOn07472() && d.CampSet && Dist2D(pp, CampCenter) <= Cfg.CampSpawnRadius)
		{
			double a4 = (double)Cfg.CookDeg * Math.PI / 180.0;
			want["cook"] = (Offset(CampCenter, d.CampH, (float)Math.Cos(a4) * Cfg.CookM, (float)Math.Sin(a4) * Cfg.CookM), CampCenter);
		}
		if (BunkOn07471() && d.CampSet && Dist2D(pp, CampCenter) <= Cfg.CampSpawnRadius)
		{
			double a3 = (double)Cfg.BunkDeg * Math.PI / 180.0;
			want["bunk" + Tier("bunk")] = (Offset(CampCenter, d.CampH, (float)Math.Cos(a3) * Cfg.BunkM, (float)Math.Sin(a3) * Cfg.BunkM), CampCenter);
		}
		foreach (string k in _strat07466.Keys.ToList())
		{
			if (!want.TryGetValue(k, out var w) || Dist2D(w.center, _strat07466[k].Center) > 1f)
			{
				StratClear07466(k, "left / moved / switched off");
			}
		}
		foreach (KeyValuePair<string, (Vector3 center, Vector3 anchor)> kv in want)
		{
			if (!_strat07466.ContainsKey(kv.Key))
			{
				_strat07466[kv.Key] = (kv.Key.StartsWith("barr") ? BarrPlan07469(kv.Value.center, d.CampH) : kv.Key.StartsWith("bunk") ? BunkPlan07471(kv.Value.center, kv.Value.anchor) : (kv.Key == "cook") ? CookPlan07472(kv.Value.center, kv.Value.anchor) : (kv.Key == "corral") ? CorralPlan07473(kv.Value.center, kv.Value.anchor) : ((kv.Key == "inf") ? InfPlan07468(kv.Value.center, kv.Value.anchor) : StratPlan07466(kv.Value.center, kv.Value.anchor)));
			}
		}
		foreach (KeyValuePair<string, StratSite07466> kv2 in _strat07466)
		{
			StratSpawn07466(kv2.Key, kv2.Value, now);
		}
		InfPublishTick07468();
	}

	private StratSite07466 StratPlan07466(Vector3 s, Vector3 anchor)
	{
		StratSite07466 site = new StratSite07466
		{
			Center = s,
			Anchor = anchor,
			Start = Game.GameTime
		};
		float dx = s.X - anchor.X;
		float dy = s.Y - anchor.Y;
		float len = (float)Math.Sqrt(dx * dx + dy * dy);
		if (len < 0.1f)
		{
			dx = 1f;
			dy = 0f;
			len = 1f;
		}
		Vector3 u = new Vector3(dx / len, dy / len, 0f);
		Vector3 side = new Vector3(0f - u.Y, u.X, 0f);
		float faceFire = FaceTo07446(s, anchor);
		Vector3 tent = new Vector3(s.X + u.X * 2.8f, s.Y + u.Y * 2.8f, s.Z);
		Vector3 chair1 = new Vector3(s.X - u.X * 0.95f, s.Y - u.Y * 0.95f, s.Z);
		Vector3 chair2 = new Vector3(s.X + side.X * 1f, s.Y + side.Y * 1f, s.Z);
		Vector3 lamp = new Vector3(s.X - side.X * 0.35f, s.Y - side.Y * 0.35f, s.Z);
		Add("tent", StTent07466, tent, FaceTo07446(tent, s), onTable: false);
		Add("table", StTable07466, s, faceFire, onTable: false);
		Add("chair", StChair07466, chair1, FaceTo07446(chair1, s), onTable: false);
		Add("chair", StChair07466, chair2, FaceTo07446(chair2, s), onTable: false);
		Add("map", StMap07466, s, faceFire, onTable: true);
		Add("lantern", StLantern07466, lamp, faceFire, onTable: true);
		return site;
		void Add(string label, string[] names, Vector3 at, float head, bool onTable)
		{
			StratProp07466 p = new StratProp07466
			{
				Label = label,
				Names = names,
				At = at,
				Head = head,
				OnTable = onTable
			};
			StratNextModel07466(p);
			site.Props.Add(p);
		}
	}

	private static void StratNextModel07466(StratProp07466 p)
	{
		for (int i = p.Pick + 1; i < p.Names.Length; i++)
		{
			uint h = N.Hash2(p.Names[i]);
			bool ok = false;
			try
			{
				ok = h != 0 && STREAMING.IS_MODEL_IN_CDIMAGE(h);
			}
			catch
			{
			}
			if (ok)
			{
				p.Pick = i;
				N.RequestModel(h);
				return;
			}
		}
		p.Pick = p.Names.Length;
	}

	private void StratSpawn07466(string key, StratSite07466 site, int now)
	{
		int age = now - site.Start;
		foreach (StratProp07466 p in site.Props)
		{
			if (p.Done)
			{
				continue;
			}
			if (p.Pick < 0 || p.Pick >= p.Names.Length)
			{
				p.Done = true;
				continue;
			}
			if (p.OnTable && float.IsNaN(site.TableTop))
			{
				if (site.Table == 0 && site.Props.Where((StratProp07466 x) => x.Label == "table").All((StratProp07466 x) => x.Done))
				{
					p.Done = true;
				}
				continue;
			}
			uint h = N.Hash2(p.Names[p.Pick]);
			bool loaded = false;
			try
			{
				loaded = STREAMING.HAS_MODEL_LOADED(h);
			}
			catch
			{
			}
			if (!loaded)
			{
				if (age > 10000)
				{
					p.Done = true;
				}
				else
				{
					N.RequestModel(h);
				}
				continue;
			}
			try
			{
				Vector3 at = p.At;
				if (p.OnTable)
				{
					N.ModelDimensions(h, out var mn, out var _);
					at.Z = site.TableTop - mn.Z + 0.01f;
				}
				else
				{
					float gz = GroundZ(at.X, at.Y, site.Anchor.Z + 1.5f);
					at.Z = float.IsNaN(gz) ? site.Anchor.Z : gz;
				}
				int o = N.CreateObject(h, at, dynamic: false);
				if (o != 0)
				{
					N.SetMission(o);
					try
					{
						ENTITY.SET_ENTITY_HEADING(o, p.Head);
					}
					catch
					{
					}
					if (!p.OnTable)
					{
						try
						{
							OBJECT.PLACE_OBJECT_ON_GROUND_PROPERLY(o, p1: false);
						}
						catch
						{
						}
					}
					N.Freeze(o, on: true);
					p.Obj = o;
					if (p.Label == "table")
					{
						site.Table = o;
						try
						{
							N.ModelDimensions(h, out var _, out var mx);
							site.TableTop = N.Coords(o).Z + mx.Z;
						}
						catch
						{
							site.TableTop = at.Z + 0.78f;
						}
					}
				}
				STREAMING.SET_MODEL_AS_NO_LONGER_NEEDED(h);
			}
			catch (Exception ex)
			{
				Log.Dbg("[STRATTENT] prop " + p.Names[p.Pick] + ": " + ex.Message);
			}
			p.Done = true;
		}
		if (!site.Logged && site.Props.All((StratProp07466 x) => x.Done))
		{
			site.Logged = true;
			int placed = site.Props.Count((StratProp07466 x) => x.Obj != 0);
			string miss = string.Join(",", from x in site.Props
				where x.Obj == 0
				select x.Label);
			Log.Info("[STRATTENT] " + key + " laid out at " + V(site.Center) + ": " + placed + "/" + site.Props.Count + " props" + ((miss.Length > 0) ? (" (missing: " + miss + ")") : "") + ", table top z " + (float.IsNaN(site.TableTop) ? "?" : site.TableTop.ToString("0.00", CultureInfo.InvariantCulture)));
		}
	}

	private void StratClear07466(string key, string why)
	{
		if (!_strat07466.TryGetValue(key, out var site))
		{
			return;
		}
		foreach (StratProp07466 p in site.Props)
		{
			if (p.Obj != 0)
			{
				Delete(p.Obj);
				p.Obj = 0;
			}
		}
		_strat07466.Remove(key);
		Log.Info("[STRATTENT] " + key + " packed away (" + why + ")");
	}

	private void StratClearAll07466(string why)
	{
		foreach (string k in _strat07466.Keys.ToList())
		{
			StratClear07466(k, why);
		}
	}

	private bool NearStrat07466()
	{
		Vector3 pp = PPos;
		return _strat07466.Values.Any((StratSite07466 s) => s.Kind == "strat" && Dist2D(pp, s.Center) <= 8f);
	}

	// Camp menu row (Page2Items, at camp or beside a hideout's strategy tent).
	private void StratItems07466(List<(string label, Action act, bool on)> items, bool camp)
	{
		if (!StratOn07466() || (!camp && !NearStrat07466()))
		{
			return;
		}
		items.Add(("Read the map (strategy tent)", StratRead07466, true));
	}

	private void StratRead07466()
	{
		SaveData d = Store.Data;
		long gm = GameMin();
		List<string> gangs = new List<string>();
		Dictionary<string, List<string>> why = new Dictionary<string, List<string>>();
		void Reason(string g, string r)
		{
			if (string.IsNullOrEmpty(g) || g == "army" || g == "vdl" || g == "nobody")
			{
				return;
			}
			if (!why.TryGetValue(g, out var l))
			{
				l = (why[g] = new List<string>());
				gangs.Add(g);
			}
			if (!l.Contains(r))
			{
				l.Add(r);
			}
		}
		foreach (KeyValuePair<string, SightState> kv in d.OnSight ?? new Dictionary<string, SightState>())
		{
			if (!kv.Key.StartsWith("ped:") && kv.Value != null && kv.Value.UntilMin > gm)
			{
				Reason(kv.Key, "shoot on sight");
			}
		}
		foreach (Member m in d.Members.Where((Member x) => x.State == "held" && !string.IsNullOrEmpty(x.HeldBy)))
		{
			Reason(m.HeldBy, "hold " + m.Name);
		}
		string cg = null;
		try
		{
			cg = CaptiveRaidGang();
		}
		catch
		{
		}
		if (cg != null)
		{
			Reason(cg, "want their man back");
		}
		try
		{
			DistrictDef campDist = (d.CampSet ? Districts.At(CampCenter) : null);
			DistrictState ds = ((campDist != null) ? DS(campDist.Key) : null);
			if (ds != null && !ds.Owned && !string.IsNullOrEmpty(ds.Holder))
			{
				Reason(ds.Holder, "hold the land you camp on");
			}
		}
		catch
		{
		}
		foreach (string k in (d.CampKnown ?? new Dictionary<string, CampFind>()).Keys)
		{
			Reason(k, "know where you camp");
		}
		List<string> lines = new List<string>();
		if (gangs.Count == 0)
		{
			lines.Add("The map is quiet: no gang has a reason to come for you right now.");
		}
		else
		{
			long cdLeft = ((d.CampRaidLastMin > 0) ? ((long)Cfg.CampRaidCooldownHours * 60L - (gm - d.CampRaidLastMin)) : 0);
			lines.Add((cdLeft > 0) ? ("The map: camp raided " + (gm - d.CampRaidLastMin) / 60 + "h ago, no raid for about " + (cdLeft + 59) / 60 + "h more.") : "The map: your camp can be raided now (checked every " + Cfg.CampRaidCheckHours + "h).");
			foreach (string g in gangs.Take(4))
			{
				double econ = 0.0;
				try
				{
					econ = Econ01(g);
				}
				catch
				{
				}
				string strength = ((econ >= 0.67) ? "strong" : ((econ >= 0.34) ? "middling" : "weak"));
				bool knows = false;
				try
				{
					knows = CampKnownBy(g);
				}
				catch
				{
				}
				List<string> r = why[g].Where((string x) => x != "know where you camp").ToList();
				bool onSight = r.Contains("shoot on sight");
				bool reasonToRaid = onSight || g == cg || r.Contains("hold the land you camp on");
				string odds;
				if (!knows)
				{
					odds = "don't know where you camp (they'd send scouts first)";
				}
				else if (!reasonToRaid)
				{
					odds = "know your camp, no reason to hit it yet";
				}
				else
				{
					int chance = 0;
					try
					{
						chance = (int)Math.Round((double)Cfg.CampRaidBasePct + (double)Cfg.CampRaidEconPct * econ + (double)(onSight ? Cfg.CampRaidOnSightPct : 0)) + CampRaidRatPct() + CaptiveRaidBonus(g);
					}
					catch
					{
					}
					odds = "know your camp, about " + Math.Max(0, Math.Min(100, chance)) + "% to raid it each check";
				}
				lines.Add(Cfg.FactionName(g) + " (" + strength + "): " + ((r.Count > 0) ? (string.Join(", ", r) + "; ") : "") + odds + ".");
			}
		}
		foreach (string l2 in lines)
		{
			Say(l2);
		}
		Log.Info("[STRATTENT] read the map: " + string.Join(" | ", lines));
	}
}

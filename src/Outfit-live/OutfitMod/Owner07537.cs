using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;

namespace OutfitMod;

// 0.7.537 part 2 - OWNERSHIP.md (Mike 13 Dec 03:47 "GO. WE KNEW IT A MONTH AGO."). Outfit stops doing other owners' jobs:
//  1) Names: RandomName() asks Nemesis (NemesisMod.v1.NewName) first; Outfit's own list is only a logged fallback.
//     Every name Outfit gives a live man is Register-ed with Nemesis, so tags, cages, escorts and cards agree.
//  2) Law: Outfit no longer clears wanted itself. All four places call Downed (DownedMod.v1.ClearLaw).
//  3) Captives: every escort and cage captive is reported to Hostage (HostageMod.v1.CaptiveState) - a heartbeat every
//     5 s plus each change. A captive that vanishes is caught by Hostage, logged [CAPTIVELOST] and you're told.
//  4) F2 Human resources gets a "Captives" section: every captive and where he is.
//  5) Buses for Downed: OutfitMod.v1.CrewAlive (crew alive anywhere) and OutfitMod.v1.HostileNear (hostile gang posted
//     near a point) - used for crew pickup on Give up and to release you away from hostile towns.
// Kill switches (Outfit.ini): OwnerNames, OwnerLaw, OwnerCaptives, CaptivesSection, OwnerBuses.
public sealed partial class OutfitScript
{
	private bool _ownerBuses07537;

	private int _nextBeat07537;

	internal static int OwnerFallbackNames07537;

	internal string NemNewName07537(string faction)
	{
		if (!Cfg.OwnerNames07537)
		{
			return null;
		}
		try
		{
			string n = (AppDomain.CurrentDomain.GetData("NemesisMod.v1.NewName") as Func<string, string>)?.Invoke(faction);
			return string.IsNullOrWhiteSpace(n) ? null : n.Trim();
		}
		catch
		{
			return null;
		}
	}

	// OWNER-FALLBACK names: Nemesis gave nothing (not loaded / old build). Logged so the self-check sees it.
	private string LocalName07537()
	{
		OwnerFallbackNames07537++;
		string n = _first[Rng.Next(_first.Length)] + " " + _last[Rng.Next(_last.Length)];
		if (OwnerFallbackNames07537 <= 20 || OwnerFallbackNames07537 % 50 == 0)
		{
			Log.Info("[ONENAME] WARN Nemesis NewName unavailable - Outfit fallback name '" + n + "' (" + OwnerFallbackNames07537 + " so far)");
		}
		return n;
	}

	internal string Register07537(int ped, string name, string src)
	{
		if (!Cfg.OwnerNames07537 || ped == 0 || string.IsNullOrWhiteSpace(name))
		{
			return name;
		}
		try
		{
			string got = (AppDomain.CurrentDomain.GetData("NemesisMod.v1.Register") as Func<int, string, string, string>)?.Invoke(ped, name, "Outfit " + (src ?? ""));
			if (!string.IsNullOrWhiteSpace(got))
			{
				return got;
			}
		}
		catch
		{
		}
		return name;
	}

	internal void LawClear07537(string why)
	{
		if (!Cfg.OwnerLaw07537)
		{
			try
			{
				RDR2.Native.LAW.CLEAR_WANTED_SCORE(N.PlayerId()); // OWNER-FALLBACK law: only with OwnerLaw=false (old behaviour)
			}
			catch
			{
			}
			return;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("DownedMod.v1.ClearLaw") is Func<string, bool> f)
			{
				f("pursuit: Outfit " + why);
				return;
			}
		}
		catch
		{
		}
		if (Rng.Next(60) == 0)
		{
			Log.Info("[OWNERCHECK] Outfit wanted clear '" + why + "' skipped - Downed's ClearLaw bus is not up (Downed 0.1.35+ owns the law)");
		}
	}

	private void OwnerBusesTick07537()
	{
		bool want = Cfg.OwnerBuses07537;
		if (want == _ownerBuses07537)
		{
			return;
		}
		_ownerBuses07537 = want;
		try
		{
			AppDomain.CurrentDomain.SetData("OutfitMod.v1.CrewAlive", want ? new Func<int>(CrewAliveApi07537) : null);
			AppDomain.CurrentDomain.SetData("OutfitMod.v1.HostileNear", want ? new Func<float, float, float, float, string>(HostileNearApi07537) : null);
			Log.Info("[OWNERCHECK] buses OutfitMod.v1.CrewAlive / HostileNear " + (want ? "published" : "withdrawn"));
		}
		catch
		{
		}
	}

	private int CrewAliveApi07537()
	{
		try
		{
			return (Store.Data?.Members ?? new List<Member>()).Count((Member m) => m != null && (m.State ?? "") != "dead" && (m.State ?? "") != "held");
		}
		catch
		{
			return -1;
		}
	}

	private string HostileNearApi07537(float x, float y, float z, float radius)
	{
		try
		{
			Vector3 at = new Vector3(x, y, z);
			Dictionary<string, int> hits = new Dictionary<string, int>();
			foreach (PostMan pm in _postMen.ToList())
			{
				if (pm == null || pm.Ped == 0 || string.IsNullOrEmpty(pm.Gang) || !N.Exists(pm.Ped) || N.IsDead(pm.Ped))
				{
					continue;
				}
				if (Dist(N.Coords(pm.Ped), at) > radius)
				{
					continue;
				}
				bool hostile = false;
				try
				{
					hostile = WarOn(pm.Gang) || Dip07425.FromStanding(GangStandingOf(pm.Gang)) <= Dip07425.Band.Hostile;
				}
				catch
				{
				}
				if (hostile)
				{
					hits[pm.Gang] = (hits.TryGetValue(pm.Gang, out var c) ? c : 0) + 1;
				}
			}
			if (hits.Count == 0)
			{
				return null;
			}
			KeyValuePair<string, int> top = hits.OrderByDescending((KeyValuePair<string, int> k) => k.Value).First();
			return Cfg.FactionName(top.Key) + " (" + top.Value + " men)";
		}
		catch
		{
			return null;
		}
	}

	private Func<string, int, string, string, string, string> _capState07537;

	private int _capLook07537;

	internal void Captive07537(string id, int ped, string name, string state, string where)
	{
		if (!Cfg.OwnerCaptives07537 || string.IsNullOrEmpty(id))
		{
			return;
		}
		try
		{
			if (_capState07537 == null && Environment.TickCount - _capLook07537 > 5000)
			{
				_capLook07537 = Environment.TickCount;
				_capState07537 = AppDomain.CurrentDomain.GetData("HostageMod.v1.CaptiveState") as Func<string, int, string, string, string, string>;
			}
			_capState07537?.Invoke("outfit:" + id, ped, name ?? "?", state, where ?? "");
		}
		catch
		{
			_capState07537 = null;
		}
	}

	private void CaptiveBeat07537()
	{
		if (!Cfg.OwnerCaptives07537 || Now < _nextBeat07537)
		{
			return;
		}
		_nextBeat07537 = Now + 5000;
		Captive07537("__beat", 0, "-", "beat", "");
		try
		{
			foreach (CampCaptive c in CaptiveSave.ToList())
			{
				if (c?.Person == null)
				{
					continue;
				}
				HeldMan h = null;
				try
				{
					h = HeldOfSave(c);
				}
				catch
				{
				}
				Captive07537(c.Person.Id ?? c.Person.Name, h?.Ped ?? 0, c.Person.Name, "caged", (c.Hold ?? "pole") + " slot " + c.Slot);
			}
			foreach (CrewEscort e in Escorts.ToList())
			{
				if (e?.Person == null || e.Delivered)
				{
					continue;
				}
				EscortRun run = _escortRuns.FirstOrDefault((EscortRun r) => r?.Rec == e);
				Captive07537(e.Person.Id ?? e.Person.Name, run?.Ped ?? 0, e.Person.Name, "escorted", "with " + (e.RiderName ?? "your man") + EscortDistText07537(run));
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("captive beat: " + ex.Message);
		}
	}

	private string EscortDistText07537(EscortRun run)
	{
		try
		{
			SaveData d = Store.Data;
			if (run == null || run.Ped == 0 || !N.Exists(run.Ped) || d == null || !d.CampSet)
			{
				return "";
			}
			return ", " + (int)Dist(N.Coords(run.Ped), new Vector3(d.CampX, d.CampY, d.CampZ)) + " m from camp";
		}
		catch
		{
			return "";
		}
	}

	private void CaptivesSection07537(List<MenuItem> L)
	{
		if (!Cfg.CaptivesSection07537)
		{
			return;
		}
		L.Add(MenuItem.InfoRow("hr:h:caps", "-- Captives --", null));
		int n = 0;
		try
		{
			foreach (CampCaptive c in CaptiveSave.ToList())
			{
				if (c?.Person == null)
				{
					continue;
				}
				string where = "in your " + (c.Hold ?? "pole") + " (slot " + c.Slot + ")";
				MenuItem row = MenuItem.InfoRow("hr:c:" + n, c.Person.Name, where);
				row.Full = c.Person.Name + ": " + where;
				L.Add(row);
				n++;
			}
			foreach (CrewEscort e in Escorts.ToList())
			{
				if (e?.Person == null || e.Delivered)
				{
					continue;
				}
				EscortRun run = _escortRuns.FirstOrDefault((EscortRun r) => r?.Rec == e);
				string where2 = "on the way to camp with " + (e.RiderName ?? "your man") + EscortDistText07537(run);
				MenuItem row2 = MenuItem.InfoRow("hr:c:" + n, e.Person.Name, where2);
				row2.Full = e.Person.Name + ": " + where2;
				L.Add(row2);
				n++;
			}
			if (AppDomain.CurrentDomain.GetData("HostageMod.v1.CaptiveList") is Func<string[]> lost)
			{
				foreach (string line in lost() ?? new string[0])
				{
					if (string.IsNullOrEmpty(line) || line.StartsWith("outfit:caged") || line.StartsWith("outfit:escorted"))
					{
						continue;
					}
					int bar = line.IndexOf('|');
					string nm = (bar > 0) ? line.Substring(0, bar) : line;
					string wh = (bar > 0) ? line.Substring(bar + 1) : "";
					MenuItem row3 = MenuItem.InfoRow("hr:c:" + n, nm, wh);
					row3.Full = nm + ": " + wh;
					L.Add(row3);
					n++;
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("hr captives: " + ex.Message);
		}
		if (n == 0)
		{
			L.Add(MenuItem.InfoRow("hr:c:none", "No captives right now", null));
		}
	}

	private void OwnerTick07537()
	{
		OwnerBusesTick07537();
		CaptiveBeat07537();
	}

	internal static string CapKind07537(string why)
	{
		string w = (why ?? "").ToLowerInvariant();
		if (w.Contains("dead") || w.Contains("died") || w.Contains("kill") || w.Contains("execut") || w.Contains("hang") || w.Contains("shot"))
		{
			return "dead";
		}
		if (w.Contains("escap") || w.Contains("ran off") || w.Contains("broke free") || w.Contains("got loose"))
		{
			return "escaped";
		}
		return "released";
	}

	internal void CapGone07537(Prisoner p, int ped, string state, string where)
	{
		if (p == null)
		{
			return;
		}
		Captive07537(p.Id ?? p.Name, ped, p.Name, state, where);
	}
}
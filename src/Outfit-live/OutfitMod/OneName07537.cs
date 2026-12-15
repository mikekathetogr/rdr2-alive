using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;

namespace OutfitMod;

// 0.7.537 (Mike 13 Dec 03:35-03:43 Q66/Q67 "i captured one of their lieutenants and he is nowhere ... maybe his name
// changed" - Lorenzo Norwood was escorted as "Cy Coyle", the escort aborted "captive down" and he walked free).
//  1) One name per man. Every Outfit path that names a live ped (escort, cage, offers, captures, recruits) asks Nemesis
//     first (bus NemesisMod.v1.NameOf, then NemesisMod.v1.Stranger, which registers the man so everyone reads the same
//     name). A home-made random name is only the last resort and is logged as [ONENAME] WARN. The first name a ped got
//     is remembered; if a later lookup says something else, [NAMEMISMATCH] is logged and the FIRST name is kept.
//     Kill switch: Outfit.ini OneNameNemesis=false.
//  2) Escorts never drop a live captive. Captive down: patched up and tied over the saddle; rider down: the boys bring
//     him in. Both finish on paper and you're told. Only a dead captive ends an escort. Kill switch: EscortNeverDrop=false.
//  3) Norwood back: once, Lorenzo Norwood (Laramie lieutenant) goes into a free cage/pole/wagon slot as your captive.
//     Nemesis marks him your prisoner (NemesisMod 1.0.4.2). Kill switch: NorwoodBack=false. Log [RESTORE].
//  4) Bus OutfitMod.v1.TurfShareHere (Func<int>): your turf % in the district you stand in (-1 = none). Downed uses it
//     so the law leaves you alone where you hold 30%+. Kill switch: TurfShareBus=false.
public sealed partial class OutfitScript
{
	private static readonly Dictionary<int, string> _oneName07537 = new Dictionary<int, string>();

	private bool _turfSharePub07537;

	private bool _norwoodTried07537;

	internal string OneName07537(int ped, string given, string where)
	{
		if (!Cfg.OneNameNemesis07537 || ped == 0)
		{
			return string.IsNullOrEmpty(given) ? RandomName() : given;
		}
		string nem = null;
		try
		{
			nem = (AppDomain.CurrentDomain.GetData("NemesisMod.v1.NameOf") as Func<int, string>)?.Invoke(ped);
		}
		catch
		{
		}
		if (PlaceholderName07537(nem))
		{
			nem = null;
		}
		string pick = nem;
		if (pick == null && !PlaceholderName07537(given))
		{
			pick = given;
		}
		if (pick == null)
		{
			try
			{
				string res = (AppDomain.CurrentDomain.GetData("NemesisMod.v1.Stranger") as Func<int, string, string>)?.Invoke(ped, Here?.Town ?? Here?.Name ?? "");
				if (!string.IsNullOrEmpty(res) && res.IndexOf('|') > 0)
				{
					pick = res.Substring(res.IndexOf('|') + 1);
				}
			}
			catch
			{
			}
		}
		if (_oneName07537.TryGetValue(ped, out var first))
		{
			if (pick != null && !string.Equals(first, pick, StringComparison.OrdinalIgnoreCase))
			{
				Log.Info("[NAMEMISMATCH] ped " + ped + " (" + where + "): was '" + first + "', now offered '" + pick + "' (nemesis '" + (nem ?? "-") + "', given '" + (given ?? "-") + "') - keeping '" + first + "'");
			}
			return first;
		}
		if (pick == null)
		{
			pick = RandomName();
			Log.Info("[ONENAME] WARN ped " + ped + " (" + where + "): Nemesis had no name - fell back to '" + pick + "'");
		}
		pick = Register07537(ped, pick, where);
		_oneName07537[ped] = pick;
		if (_oneName07537.Count > 4000)
		{
			_oneName07537.Clear();
		}
		return pick;
	}

	private static bool PlaceholderName07537(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return true;
		}
		string t = s.Trim().ToLowerInvariant();
		return t == "a stranger" || t == "stranger" || t == "?" || t == "unknown" || t == "the man" || t == "a man" || t.StartsWith("a ") || t.StartsWith("the ");
	}

	private int TurfShareHereApi07537()
	{
		try
		{
			DistrictDef def = Districts.At(PPos);
			if (def == null)
			{
				return -1;
			}
			Dictionary<string, int> row = LiveRow(def.Key);
			if (row == null || row.Count == 0)
			{
				return -1;
			}
			return SharePct(row, "vdl");
		}
		catch
		{
			return -1;
		}
	}

	private void Tick07537()
	{
		bool want = Cfg.TurfShareBus07537;
		if (want != _turfSharePub07537)
		{
			_turfSharePub07537 = want;
			try
			{
				AppDomain.CurrentDomain.SetData("OutfitMod.v1.TurfShareHere", want ? new Func<int>(TurfShareHereApi07537) : null);
				Log.Info("[TURFSHARE] bus " + (want ? "published" : "withdrawn"));
			}
			catch
			{
			}
		}
		NorwoodBack07537();
	}

	private void NorwoodBack07537()
	{
		if (_norwoodTried07537 || !Cfg.NorwoodBack07537 || Store.Data == null || !Store.Data.CampSet)
		{
			return;
		}
		_norwoodTried07537 = true;
		try
		{
			if (Store.Data.NorwoodBack07537)
			{
				return;
			}
			const string name = "Lorenzo Norwood";
			if (CaptiveSave.Any((CampCaptive c) => c?.Person != null && string.Equals(c.Person.Name, name, StringComparison.OrdinalIgnoreCase)) || Escorts.Any((CrewEscort e) => e?.Person != null && string.Equals(e.Person.Name, name, StringComparison.OrdinalIgnoreCase)))
			{
				Store.Data.NorwoodBack07537 = true;
				Store.Dirty();
				Log.Info("[RESTORE] Lorenzo Norwood is already your captive - nothing to do");
				return;
			}
			if (!EscortPickSlot(out var kind, out var slot))
			{
				_norwoodTried07537 = false;
				Log.Info("[RESTORE] no free pole, cage or wagon for Lorenzo Norwood yet - will try again");
				return;
			}
			Prisoner pr = new Prisoner
			{
				Id = Store.NewId(),
				Name = name,
				Model = N.Hash("G_M_M_UNIRANCHERS_01"),
				Temper = "proud",
				Faction = "laramie",
				Rank = 3,
				Fear = 40,
				District = "camp",
				JailedMin = GameMin()
			};
			CampCaptive save = new CampCaptive
			{
				Hold = kind,
				Slot = slot,
				HeldMin = GameMin(),
				Shackled = true,
				Person = pr
			};
			CaptiveSave.Add(save);
			Store.Data.NorwoodBack07537 = true;
			Store.Dirty();
			if (_campUp)
			{
				try
				{
					RespawnOne(save);
				}
				catch (Exception ex)
				{
					Log.Error("[RESTORE] RespawnOne: " + ex.Message);
				}
			}
			try
			{
				AppDomain.CurrentDomain.SetData("KATHETO.CaptiveRestore.v1", name + "|laramie");
			}
			catch
			{
			}
			Report("Lorenzo Norwood is back in your " + kind + " - the boys never lost him after all.");
			Log.Info("[RESTORE] Lorenzo Norwood (Laramie lieutenant) put in " + kind + " slot " + slot + " as your captive");
		}
		catch (Exception ex2)
		{
			Log.Error("[RESTORE] " + ex2.Message);
		}
	}
}
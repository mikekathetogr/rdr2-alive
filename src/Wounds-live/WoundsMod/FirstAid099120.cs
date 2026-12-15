using System;
using System.Collections.Generic;
using System.Linq;

namespace WoundsMod;

// 0.9.9.120 (Mike 13 Dec 01:24 Q9: "i should click one button for all first aid starting from urgent and using the best
// materials at first, and if anything is missing i should see it"). The treat menu's first row is now "First aid": it
// stops every bleed worst-first with the best item you carry (tourniquet / chest seal before bandage), then splints,
// cleans and stabilizes, one after another. Anything you lack the item for is listed as missing. Drugs are never used
// by it. Also callable as AppDomain "Wounds.v1.FirstAid" (Func<string>) for the downed screen. Kill switch:
// Wounds.ini [Treat] FirstAidButton=false.
public sealed partial class WoundsScript
{
	private static readonly TreatKind[] FaOrder099120 = new TreatKind[6]
	{
		TreatKind.Tourniquet,
		TreatKind.ChestSeal,
		TreatKind.Bandage,
		TreatKind.Splint,
		TreatKind.Disinfect,
		TreatKind.Stabilize
	};

	private void FirstAidRow099120()
	{
		if (!Cfg.FirstAidButton099120 || _menuTarget == null || _menuTarget.State == PatientState.Dead)
		{
			return;
		}
		List<TreatOption> plan = FirstAidPlan099120(_menuTarget, _menuSelf, out string miss);
		if (Cfg.FirstAidAll099124 && plan.Count < 2)
		{
			// Q36 (13 Dec): the First aid row is always there when anything is wrong - one step, nothing you can
			// do with what you carry (says what's missing), or a wound only a doctor or time can fix (says so).
			if (plan.Count == 0)
			{
				List<Wound> left = _menuTarget.Wounds.Where((Wound w) => w != null && !w.LimbLost && !(w.Bandaged && w.Disinfected)).ToList();
				if (miss == null && left.Count == 0)
				{
					return;
				}
				_menuItems.Insert(0, new TreatOption
				{
					FirstAid = true,
					Kind = TreatKind.Bandage,
					Label = "First aid",
					Blocked = miss ?? ("nothing more you can do here - " + string.Join(", ", left.Select((Wound w) => w.Label).Distinct().Take(3)) + " needs a doctor or time"),
					Uses = miss ?? "see a doctor for what's left",
					DurationMs = 0
				});
				return;
			}
		}
		else if (plan.Count < 2)
		{
			return;
		}
		_menuItems.Insert(0, new TreatOption
		{
			FirstAid = true,
			Kind = TreatKind.Bandage,
			Label = "First aid - all of it, worst first (" + plan.Count + ((plan.Count == 1) ? " step)" : " steps)"),
			Uses = string.Join(", ", plan.GroupBy((TreatOption o) => o.Kind).Select((IGrouping<TreatKind, TreatOption> g) => g.Count() + "x " + g.Key.ToString().ToLowerInvariant())) + ((miss != null) ? (" | " + miss) : ""),
			DurationMs = plan.Sum((TreatOption o) => o.DurationMs)
		});
	}

	private List<TreatOption> FirstAidPlan099120(Patient p, bool self, out string missing)
	{
		missing = null;
		List<TreatOption> plan = new List<TreatOption>();
		if (p == null)
		{
			return plan;
		}
		Rules r = RulesFor(p);
		try
		{
			plan.AddRange(Treatment.StopBleedingPlan(p, r, Sup, Cfg.Durations));
		}
		catch (Exception ex)
		{
			Log.Dbg("first aid bleed plan: " + ex.Message);
		}
		List<TreatOption> opts;
		try
		{
			opts = Treatment.Options(p, self, r, Sup, Cfg.Durations, Cfg.AllowSelfStabilize, null, onlyRelevant: true);
		}
		catch (Exception ex2)
		{
			Log.Dbg("first aid options: " + ex2.Message);
			opts = new List<TreatOption>();
		}
		HashSet<Wound> covered = new HashSet<Wound>(plan.Where((TreatOption o) => o.Target != null).Select((TreatOption o) => o.Target));
		List<string> miss = new List<string>();
		foreach (TreatKind k in FaOrder099120)
		{
			foreach (TreatOption o in opts.Where((TreatOption x) => x.Kind == k && !x.IsExamine))
			{
				bool bleedKind = k == TreatKind.Tourniquet || k == TreatKind.ChestSeal || k == TreatKind.Bandage;
				if (bleedKind && o.Target != null && covered.Contains(o.Target))
				{
					continue;
				}
				if (o.Blocked != null)
				{
					if (o.Blocked.StartsWith("NEED ") || o.Blocked.StartsWith("NO "))
					{
						miss.Add(o.Label + " (" + o.Blocked.ToLowerInvariant() + ")");
					}
					continue;
				}
				if (plan.Any((TreatOption x) => x.Kind == o.Kind && x.Target == o.Target))
				{
					continue;
				}
				plan.Add(o);
				if (o.Target != null)
				{
					covered.Add(o.Target);
				}
			}
		}
		if (self && plan.Any((TreatOption o) => o.Kind == TreatKind.Stabilize))
		{
			foreach (TreatOption o2 in plan.Where((TreatOption o) => o.Kind == TreatKind.Stabilize))
			{
				o2.DurationMs = (int)((float)o2.DurationMs * Cfg.SelfStabilizeTimeMult);
			}
		}
		if (miss.Count > 0)
		{
			missing = "Missing: " + string.Join(", ", miss.Distinct());
		}
		return plan;
	}

	// Downed screen entry: treat yourself, no animation (you stay on the ground).
	private string FirstAidBus099120()
	{
		if (!Cfg.FirstAidButton099120)
		{
			return "off";
		}
		if (_action != null)
		{
			return "busy";
		}
		Patient p = null;
		if (!Patients.TryGetValue(_player, out p) || p == null)
		{
			return "no wounds to treat";
		}
		List<TreatOption> plan = FirstAidPlan099120(p, self: true, out string miss);
		if (plan.Count == 0)
		{
			Hint(miss ?? "Nothing you can treat right now.");
			return miss ?? "nothing";
		}
		Log.Info("[FIRSTAID] self from the downed screen: " + string.Join(", ", plan.Select((TreatOption o) => o.Label)) + ((miss != null) ? (" | " + miss) : ""));
		if (miss != null)
		{
			Hint(miss);
		}
		StartAction(p, self: true, plan);
		return "started " + plan.Count + " steps";
	}

	// 0.9.9.125 (Mike 13 Dec 12:46 #8 "I ASKED 12 TIMES TO CHANGE THE HUD ON THE HP THING", 14 Dec 02:46 "the hp menu is still the
	// same. i requested change 30 times"): First aid is always row 1, Examine goes last, and when First aid can do the work the
	// single tourniquet / bandage / splint / clean / stabilize rows it already covers are hidden. Wounds.ini [HCheck] CardTidy=false
	// brings the old card back.
	private void CardTidyRows099125()
	{
		if (!Cfg.CardTidy099125 || _menuItems.Count < 2)
		{
			return;
		}
		TreatOption fa = _menuItems.FirstOrDefault((TreatOption o) => o != null && o.FirstAid);
		TreatOption ex = _menuItems.FirstOrDefault((TreatOption o) => o != null && o.IsExamine);
		if (fa != null && fa.Blocked == null)
		{
			_menuItems.RemoveAll((TreatOption o) => o != null && !o.FirstAid && !o.IsExamine && FaOrder099120.Contains(o.Kind) && o.Blocked == null);
			fa.Label = "First aid (" + (fa.Label.Contains("(") ? fa.Label.Substring(fa.Label.LastIndexOf('(') + 1).TrimEnd(')') : "all") + ")";
		}
		if (fa != null)
		{
			_menuItems.Remove(fa);
			_menuItems.Insert(0, fa);
		}
		if (ex != null)
		{
			_menuItems.Remove(ex);
			_menuItems.Add(ex);
		}
	}
}

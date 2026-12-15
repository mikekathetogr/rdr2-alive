using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RDR2;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.102 (drugs step f, from the drug plan Mike approved 23:28): tonic and drug "body load" + a paid doctor's checkup.
//  - Every tonic, cure, Dead Eye item, liquor and doctor's drug adds to a hidden BODY LOAD (DrugCore.LoadGain, per dose:
//    opium 0.35, cocaine 0.5, strychnine 0.6, digitalis 0.5, chloral 0.4, snake oil 0.35, liquor 0.15, coffee 0.02 ...).
//    It halves every 2 game days. One cure a day never builds up; four a day for a week does.
//  - Load 2.5+: liver strained - aim a touch unsteady, blood comes back 15% slower.
//    6+: liver swelling, yellow eyes - shakier, stamina drains, blood back 30% slower.
//    10+: liver failing - worse again, blood back at half speed. A line tells you each time it gets worse.
//  - Doctor's shop: "Doctor's checkup" ($1.00 default). He tells you in 1899 words how your liver and heart are, which habits
//    you've got, and finds what you can't see (lead still in a wound, a wound going bad). He gives you calomel for the liver:
//    a third of the load gone.
// Kill switches: Wounds.ini [Drugs] BodyLoad=false, [Drugs] DoctorCheckup=false.
public sealed partial class WoundsScript
{
	private float _bodyHealMult09102 = 1f;

	private int _bodyOrganSaid09102;

	private void BodyLoadFx09102(int now, DrugFx fx)
	{
		_bodyHealMult09102 = Cfg.DrugBodyLoad09102 ? fx.HealMult : 1f;
		int lvl = Cfg.DrugBodyLoad09102 ? fx.Organ : 0;
		if (lvl > _bodyOrganSaid09102)
		{
			Hint(lvl switch
			{
				1 => "A dull ache under your right ribs - too many tonics and bottles.",
				2 => "The whites of your eyes have gone yellow. Your liver's swelling - lay off the bottles.",
				_ => "You're yellow, sick and weak. Your liver's failing - see a doctor and quit the bottles.",
			});
			Log.Info("[BODYLOAD] organ level " + _bodyOrganSaid09102 + " -> " + lvl + " | " + DrugCore.Describe(Drugs0993(), Cfg.DrugsHabit));
		}
		else if (lvl < _bodyOrganSaid09102)
		{
			Log.Info("[BODYLOAD] organ level eased " + _bodyOrganSaid09102 + " -> " + lvl);
			if (lvl == 0)
			{
				Hint("The ache under your ribs has gone.");
			}
		}
		_bodyOrganSaid09102 = lvl;
	}

	private float BodyLoadRegen09102(Patient p, float num, System.Text.StringBuilder sb)
	{
		if (p == null || !p.IsPlayer || !Cfg.DrugBodyLoad09102 || _bodyHealMult09102 >= 0.999f)
		{
			return num;
		}
		sb.Append(" bodyload x").Append(_bodyHealMult09102.ToString("0.00", CultureInfo.InvariantCulture));
		return num * _bodyHealMult09102;
	}

	private static string SubWord09102(Sub s)
	{
		return s switch
		{
			Sub.Alcohol => "liquor",
			Sub.Opiate => "opium",
			Sub.Cocaine => "cocaine",
			Sub.Tobacco => "tobacco",
			Sub.Caffeine => "coffee",
			Sub.Chloral => "chloral",
			_ => s.ToString().ToLowerInvariant(),
		};
	}

	private void BuyCheckup09102()
	{
		int price = Math.Max(0, Cfg.CheckupCents09102);
		int cash = Cash();
		if (cash < 0)
		{
			Log.Info("[CHECKUP] cash unreadable - no checkup");
			return;
		}
		if (cash < price)
		{
			Hint("Not enough cash for a checkup (" + Dollars(price) + ").");
			Log.Info("[CHECKUP] refused - cash " + Dollars(cash) + " < " + Dollars(price));
			return;
		}
		if (price > 0)
		{
			try
			{
				Function.Call(5074369816927824506uL, price);
			}
			catch (Exception ex)
			{
				Log.Error("[CHECKUP] charge failed: " + ex.Message);
				return;
			}
			int after = Cash();
			if (after >= 0 && after > cash - price)
			{
				Log.Info("[CHECKUP] charge didn't take - no checkup");
				Hint("The doctor couldn't take your money.");
				return;
			}
		}
		DrugState s = Drugs0993();
		bool habit = Cfg.DrugsHabit;
		List<string> said = new List<string>();
		float load = s.Body;
		if (!Cfg.DrugBodyLoad09102 || load < DrugCore.LoadAt[0])
		{
			said.Add("He presses under your ribs and listens to your chest: liver and heart sound fine.");
		}
		else if (load < DrugCore.LoadAt[1])
		{
			said.Add("Your liver's tender. Go easy on the tonics and the bottle.");
		}
		else if (load < DrugCore.LoadAt[2])
		{
			said.Add("Your liver's swollen and you're jaundiced. Lay off the tonics, or they'll be the death of you.");
		}
		else
		{
			said.Add("Your liver's failing, son. No more bottles of any kind.");
		}
		if (Cfg.DrugsEnabled && habit)
		{
			List<string> hooked = new List<string>();
			for (int i = 0; i < DrugState.N; i++)
			{
				if (s.Dep[i] >= DrugCore.HookedAt)
				{
					hooked.Add(SubWord09102((Sub)i));
				}
			}
			if (hooked.Count > 0)
			{
				said.Add("You've got a habit: " + string.Join(", ", hooked) + ".");
			}
		}
		Patients.TryGetValue(_player, out var p);
		if (p != null && p.Wounds != null)
		{
			Wound lead = p.Wounds.FirstOrDefault((Wound w) => w.Lodged);
			if (lead != null)
			{
				said.Add("There's still lead in your " + FallRules.PartWord(lead.Part) + ".");
			}
			Wound bad = p.Wounds.FirstOrDefault((Wound w) => w.Infected);
			if (bad != null)
			{
				said.Add("That wound in your " + FallRules.PartWord(bad.Part) + " is festering.");
			}
			if (HasOrganWounds(p))
			{
				said.Add("Something's torn inside you. You need surgery.");
			}
		}
		if (Cfg.DrugBodyLoad09102 && load >= 0.5f)
		{
			s.Body = load * (1f - Math.Max(0f, Math.Min(1f, Cfg.CheckupClearPct09102 / 100f)));
			_drugDirty0993 = true;
			said.Add("He gives you calomel for the liver.");
		}
		Hint("Doctor's checkup (" + Dollars(price) + "): " + string.Join(" ", said));
		Log.Info("[CHECKUP] paid " + Dollars(price) + ", body load " + load.ToString("0.00", CultureInfo.InvariantCulture) + " -> " + s.Body.ToString("0.00", CultureInfo.InvariantCulture) + " | " + string.Join(" | ", said) + " | " + DrugCore.Describe(s, habit));
	}
}

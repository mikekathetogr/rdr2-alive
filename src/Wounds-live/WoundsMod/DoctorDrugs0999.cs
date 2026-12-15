using System;
using System.Collections.Generic;
using System.Globalization;

namespace WoundsMod;

// 0.9.9.99 (Mike 23:28 "yes!! 100% ... add like 5-10", 23:29 "and add their real names", 23:34 "can i use the animations
// for each"): nine real 1899 doctor's drugs. The doctor sells them (Wounds doctor shop menu); you carry them in the Wounds
// kit and take them from the Wounds self-treatment menu ("Take ..."), with the game's stimulant-injection animation.
// Each goes through the drug model (tolerance, habit, withdrawal, overdose all apply):
//   Laudanum (tincture of opium)         oral   opiate 1.0  + strong pain relief 3 min
//   Morphine sulphate (hypodermic)       shot   opiate 1.5  + strong pain relief 5 min
//   Heroin (Bayer, cough syrup)          oral   opiate 2.5  + strong pain relief 5 min (twice morphine's strength)
//   Paregoric (camphorated opium)        oral   opiate 0.4  + mild pain relief 90 s
//   Chloral hydrate ("knockout drops")   oral   sedative: drowsy, dulled; breathing danger with liquor; calms the DTs
//   Cocaine hydrochloride (Merck)        shot   numbs the wound (pain relief 2 min) + cocaine 0.7
//   Strychnine tonic                     oral   nerve/heart stimulant, holds off fainting, counters opium poisoning;
//                                               3 in a row = convulsions, more can kill
//   Quinine                              oral   eases fever (it does NOT cure a wound infection); too much = ringing ears
//   Digitalis (foxglove)                 oral   steadies a failing heart in shock (holds off fainting); 2 = poisoning
//                                               (yellow vision, sick), 3 = arrhythmia that can kill
// The existing "disinfectant" is shown under its real name, carbolic acid. Kill switch: Wounds.ini [Drugs] DoctorDrugs=false
// (removes them from the shop and the menu; anything bought stays saved).
internal static class DoctorDrug
{
	public sealed class Info
	{
		public TreatKind Kind;

		public string Name;

		public string Take;

		public int PriceCents;

		public bool Shot;
	}

	public static readonly Info[] All = new Info[9]
	{
		new Info { Kind = TreatKind.Laudanum, Name = "laudanum", Take = "Take laudanum", PriceCents = 150, Shot = false },
		new Info { Kind = TreatKind.Morphine, Name = "morphine sulphate", Take = "Inject morphine", PriceCents = 250, Shot = true },
		new Info { Kind = TreatKind.Heroin, Name = "Bayer heroin", Take = "Take heroin", PriceCents = 300, Shot = false },
		new Info { Kind = TreatKind.Paregoric, Name = "paregoric", Take = "Take paregoric", PriceCents = 75, Shot = false },
		new Info { Kind = TreatKind.ChloralHydrate, Name = "chloral hydrate", Take = "Take chloral hydrate", PriceCents = 125, Shot = false },
		new Info { Kind = TreatKind.CocaineHcl, Name = "cocaine hydrochloride", Take = "Inject cocaine (numb it)", PriceCents = 200, Shot = true },
		new Info { Kind = TreatKind.Strychnine, Name = "strychnine tonic", Take = "Take strychnine tonic", PriceCents = 100, Shot = false },
		new Info { Kind = TreatKind.Quinine, Name = "quinine", Take = "Take quinine", PriceCents = 100, Shot = false },
		new Info { Kind = TreatKind.Digitalis, Name = "digitalis", Take = "Take digitalis", PriceCents = 200, Shot = false }
	};

	public static Info Get(TreatKind k)
	{
		for (int i = 0; i < All.Length; i++)
		{
			if (All[i].Kind == k)
			{
				return All[i];
			}
		}
		return null;
	}

	public static bool Is(TreatKind k)
	{
		return Get(k) != null;
	}
}

public sealed partial class WoundsScript
{
	private int _drugConvulseAt0999;

	private int _drugDigiAt0999;

	private bool _drugDigiSaid0999;

	private bool _drugCinchSaid0999;

	private TreatKind[] DoctorItemsNow0999()
	{
		List<TreatKind> list = new List<TreatKind>(DoctorItems);
		if (Cfg.DoctorDrugs0999)
		{
			foreach (DoctorDrug.Info info in DoctorDrug.All)
			{
				list.Add(info.Kind);
			}
		}
		if (Cfg.DoctorCheckup09102)
		{
			list.Add(TreatKind.Checkup);
		}
		if (Cfg.TraumaKit108)
		{
			list.Add(TreatKind.TraumaKit);
		}
		return list.ToArray();
	}

	private void DrugCareOptions0999(List<TreatOption> list)
	{
		if (!Cfg.DoctorDrugs0999 || !Cfg.DrugsEnabled)
		{
			return;
		}
		foreach (DoctorDrug.Info info in DoctorDrug.All)
		{
			if (Sup.Get(info.Kind) > 0 || Sup.Infinite)
			{
				list.Add(new TreatOption
				{
					Kind = info.Kind,
					Label = info.Take,
					DurationMs = (info.Shot || !Cfg.DrugTonicAnim09101) ? Cfg.StimulantMs : 3200
				});
			}
		}
	}

	private string ApplyDoctorDrug0999(Patient p, TreatOption opt)
	{
		int now = Now;
		DoctorDrug.Info info = DoctorDrug.Get(opt.Kind);
		string src = Sup.Use(opt.Kind);
		DrugState s = Drugs0993();
		DrugTick0993(now);
		bool habit = Cfg.DrugsHabit;
		string text;
		switch (opt.Kind)
		{
		case TreatKind.Laudanum:
			DrugDose0999(s, Sub.Opiate, 1f, now);
			PainFor0999(now, 180);
			text = "Laudanum - bitter, then warm. The pain backs off.";
			break;
		case TreatKind.Morphine:
			DrugDose0999(s, Sub.Opiate, 1.5f, now);
			PainFor0999(now, 300);
			text = "Morphine in. The pain goes distant.";
			break;
		case TreatKind.Heroin:
			DrugDose0999(s, Sub.Opiate, 2.5f, now);
			PainFor0999(now, 300);
			text = "Heroin - stronger than morphine. Everything goes soft and slow.";
			break;
		case TreatKind.Paregoric:
			DrugDose0999(s, Sub.Opiate, 0.4f, now);
			PainFor0999(now, 90);
			text = "Paregoric - camphor and a little opium. Takes the edge off.";
			break;
		case TreatKind.ChloralHydrate:
			DrugDose0999(s, Sub.Chloral, 1f, now);
			text = (s.Level[0] >= 1f) ? "Chloral on top of liquor - that's how men get knocked out cold." : "Chloral hydrate - your limbs go heavy and your head goes quiet.";
			break;
		case TreatKind.CocaineHcl:
			DrugDose0999(s, Sub.Cocaine, 0.7f, now);
			PainFor0999(now, 120);
			text = "Cocaine into the wound - it goes numb, and your heart picks up.";
			break;
		case TreatKind.Strychnine:
			DrugDose0999(s, Sub.Strychnine, 1f, now);
			text = (s.Level[8] >= 2.5f) ? "More strychnine - your jaw's tight and your muscles are twitching. That's poison now." : "Strychnine tonic - your nerves wake up and your breath comes easier.";
			break;
		case TreatKind.Quinine:
			DrugDose0999(s, Sub.Quinine, 1f, now);
			text = p.Infected ? "Quinine - the fever eases a little. It won't clean the wound; that infection needs a doctor." : "Quinine - bitter as anything. Good against fever.";
			break;
		case TreatKind.Digitalis:
			DrugDose0999(s, Sub.Digitalis, 1f, now);
			text = (s.Level[9] >= 2f) ? "More digitalis - that's too much foxglove. Your stomach turns." : "Digitalis - your heart beats slower and stronger.";
			break;
		default:
			text = "Nothing happens.";
			break;
		}
		_drugDirty0993 = true;
		Log.Info("[DOCDRUG] " + ((info != null) ? info.Name : opt.Kind.ToString()) + " (" + src + ") | " + DrugCore.Describe(s, habit) + " | " + Sup.Summary());
		return text;
	}

	private void DrugDose0999(DrugState s, Sub sub, float dose, int now)
	{
		bool wasHooked = Cfg.DrugsHabit && s.Dep[(int)sub] >= DrugCore.HookedAt;
		DrugCore.Use(s, sub, dose, Cfg.DrugsHabit);
		DrugHabitOnUse0997(now, s, sub, wasHooked);
	}

	private void PainFor0999(int now, int seconds)
	{
		_painUntil = Math.Max(_painUntil, now + seconds * 1000);
	}

	// called every drug tick (from the 0.9.9.98 overdose hook): strychnine convulsions, digitalis poisoning, quinine ears
	private void DoctorDrugTick0999(int now, Patient p, DrugState s, DrugFx fx)
	{
		if (fx.Convulse && (_drugConvulseAt0999 == 0 || now - _drugConvulseAt0999 > 30000))
		{
			_drugConvulseAt0999 = now;
			bool fatal = Cfg.DrugsCanKill0998 && s.Level[8] >= 4f && _rngOd0998.NextDouble() < 0.15;
			Log.Info("[DOCDRUG] strychnine convulsion (level " + s.Level[8].ToString("0.0", CultureInfo.InvariantCulture) + ")" + (fatal ? " - FATAL" : ""));
			if (fatal)
			{
				Kill(p, "strychnine poisoning - convulsions, couldn't breathe");
				return;
			}
			Hint((s.Level[8] >= 4f) ? "Your back arches and every muscle locks - this much strychnine can kill you." : "Your muscles lock up and you go down in a fit - that's strychnine poisoning.");
			try
			{
				N.Ragdoll(_player, 3000, 5000);
			}
			catch
			{
			}
		}
		if (fx.DigiToxic >= 1 && !_drugDigiSaid0999)
		{
			_drugDigiSaid0999 = true;
			Hint("Everything's tinged yellow and you feel sick - too much digitalis.");
			Log.Info("[DOCDRUG] digitalis poisoning, level " + s.Level[9].ToString("0.0", CultureInfo.InvariantCulture));
		}
		else if (fx.DigiToxic == 0)
		{
			_drugDigiSaid0999 = false;
		}
		if (fx.DigiToxic >= 2 && (_drugDigiAt0999 == 0 || now - _drugDigiAt0999 > 60000))
		{
			_drugDigiAt0999 = now;
			bool fatal = Cfg.DrugsCanKill0998 && _rngOd0998.NextDouble() < 0.1;
			Log.Info("[DOCDRUG] digitalis arrhythmia" + (fatal ? " - FATAL" : ""));
			if (fatal)
			{
				Kill(p, "digitalis poisoning - the heart stopped");
				return;
			}
			Hint("Your heart's skipping and fluttering. That much digitalis can stop it.");
		}
		if (fx.Cinchonism && !_drugCinchSaid0999)
		{
			_drugCinchSaid0999 = true;
			Hint("Your ears are ringing and the ground tilts - that's the quinine.");
		}
		else if (!fx.Cinchonism)
		{
			_drugCinchSaid0999 = false;
		}
	}
}

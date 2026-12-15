using System;
using System.Globalization;
using System.Linq;

namespace WoundsMod;

// 0.9.9.100 (Mike 23:28 "yes!! 100%" to the doctor's drugs): when the doctor treats YOU (Outfit's doctor visit -> Wounds
// HealAt(player, "doctor")), he now uses real 1899 medicine:
//  - Major work (organ wounds, a broken bone, or 3+ wounds): he puts you under. Ether normally; chloroform for organ wounds
//    (faster, but riskier). You wake sick from the ether / chloroform: dizzy and drained for about 2 game hours.
//    Chloroform: a small chance (0.5%, x3 if you're full of opium or liquor) you never wake up - only if [Drugs] CanKill.
//  - Any real wound: a morphine shot for the pain afterwards (counts toward tolerance and habit) - unless you're already
//    drowsy from opium, then he won't ("he looks at your pupils and puts the needle away").
//  - Blacked out / in a stupor from an opium overdose: strychnine and artificial respiration - you come round.
//  - In alcohol withdrawal or the DTs: a dose of chloral hydrate to hold the fits off.
// Kill switch: Wounds.ini [Drugs] DoctorUsesDrugs=false.
public sealed partial class WoundsScript
{
	private int _anaesSickUntil09100;

	private bool _anaesSickSaid09100;

	private readonly Random _rngDoc09100 = new Random();

	// returns true if the doctor's chloroform killed the player (then the caller must NOT heal)
	private bool DoctorVisitDrugs09100()
	{
		if (!Cfg.DoctorUsesDrugs09100 || !Cfg.DrugsEnabled)
		{
			return false;
		}
		int now = Now;
		Patients.TryGetValue(_player, out var p);
		DrugState s = Drugs0993();
		DrugTick0993(now);
		bool habit = Cfg.DrugsHabit;
		DrugFx before = DrugCore.Compute(s, habit, overdose: true);
		bool organs = p != null && HasOrganWounds(p);
		bool fracture = p != null && p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture);
		bool hurt = p != null && p.Wounds.Any((Wound w) => w.Type != WoundType.Bruise);
		bool major = p != null && (organs || fracture || p.Wounds.Count >= 3);
		string said = "";
		// overdose rescue first
		if (_odOut0998 || before.Breathing >= 0.6f)
		{
			DrugCore.Use(s, Sub.Strychnine, 1f, habit: false);
			s.Level[(int)Sub.Opiate] *= 0.5f;
			if (_odOut0998)
			{
				_odOut0998 = false;
				FaintEnd0994(now, "doctor: overdose rescue", wake: true);
			}
			_odStage0998 = 0;
			said += " He slaps you awake, pumps your arms to work your lungs and gives you strychnine - you were full of opium.";
			Log.Info("[DOCVISIT] overdose rescue: strychnine + artificial respiration (breathing was " + before.Breathing.ToString("0.00", CultureInfo.InvariantCulture) + ")");
		}
		if ((before.WdMask & 1) != 0 || _dtsOn0998)
		{
			DrugCore.Use(s, Sub.Chloral, 1f, habit);
			said += " He gives you chloral hydrate for the shakes.";
			Log.Info("[DOCVISIT] chloral for alcohol withdrawal" + (_dtsOn0998 ? " (DTs)" : ""));
		}
		if (major)
		{
			bool chloroform = organs;
			string agent = chloroform ? "chloroform" : "ether";
			float risk = chloroform ? 0.005f : 0f;
			if (chloroform && (s.Level[(int)Sub.Opiate] >= 1f || s.Level[(int)Sub.Alcohol] >= 2f))
			{
				risk *= 3f;
			}
			Log.Info("[DOCVISIT] surgery under " + agent + " (organs " + organs + ", fracture " + fracture + ", wounds " + p.Wounds.Count + ", death risk " + (risk * 100f).ToString("0.0", CultureInfo.InvariantCulture) + "%)");
			if (risk > 0f && Cfg.DrugsCanKill0998 && _rngDoc09100.NextDouble() < risk)
			{
				Log.Info("[DOCVISIT] CHLOROFORM DEATH - heart stopped under anaesthetic");
				_drugDirty0993 = true;
				Kill(p, "chloroform - the heart stopped under the doctor's mask");
				return true;
			}
			_anaesSickUntil09100 = now + (int)(120f * Math.Max(100f, _msPerGameMin));
			_anaesSickSaid09100 = false;
			said += " He puts you under with " + agent + " and gets to work.";
		}
		if (hurt)
		{
			DrugFx mid = DrugCore.Compute(s, habit, overdose: true);
			if (mid.Breathing >= 0.4f)
			{
				said += " He looks at your pupils and puts the morphine away - you've had enough opium.";
				Log.Info("[DOCVISIT] morphine withheld (breathing " + mid.Breathing.ToString("0.00", CultureInfo.InvariantCulture) + ")");
			}
			else
			{
				bool wasHooked = habit && s.Dep[(int)Sub.Opiate] >= DrugCore.HookedAt;
				DrugCore.Use(s, Sub.Opiate, 1f, habit);
				DrugHabitOnUse0997(now, s, Sub.Opiate, wasHooked);
				_painUntil = Math.Max(_painUntil, now + 300000);
				said += " A shot of morphine for the pain.";
				Log.Info("[DOCVISIT] morphine 1/4 grain for the pain");
			}
		}
		_drugDirty0993 = true;
		if (said.Length > 0)
		{
			Hint(said.Trim());
		}
		Log.Info("[DOCVISIT] done | " + DrugCore.Describe(s, habit));
		return false;
	}

	// after waking from ether / chloroform: dizzy and sick for about 2 game hours
	private void AnaesthesiaFx09100(int now, ref DrugFx fx)
	{
		if (_anaesSickUntil09100 == 0)
		{
			return;
		}
		if (now >= _anaesSickUntil09100 || !Cfg.DoctorUsesDrugs09100)
		{
			_anaesSickUntil09100 = 0;
			Log.Info("[DOCVISIT] anaesthetic sickness over");
			return;
		}
		fx.Sway += 0.2f;
		fx.StaminaPerSec -= 0.5f;
		if (!_anaesSickSaid09100)
		{
			_anaesSickSaid09100 = true;
			Hint("You come round from the anaesthetic sick to your stomach, and the room won't hold still.");
		}
	}
}

using System;
using System.Globalization;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.98 drugs step e (Mike 23:28: "can it kill?" -> "yes", only after clear warning signs). Player only.
// OPIUM OVERDOSE: breathing depression from the opiate level (laudanum / health cures), much worse with liquor on top
// (DrugCore.Compute(overdose) -> fx.Breathing; tolerance protects).
//   0.6  "eyelids heavy, breathing slow"          (warning)
//   0.8  stupor: aim sway, stamina drains          (second warning)
//   1.0  after at least 10 game minutes (20 real s) of stupor: you stop breathing properly and black out (fall + fade)
//   out cold: you come round once breathing recovers below 0.85 as the drug wears off; if it is still at 1.0+ after
//   OdDeathGameMin (60 game minutes = 2 real minutes) you die: "opium overdose - stopped breathing".
// DELIRIUM TREMENS: heavily hooked on liquor (dependency 3.5+, about 45 drinks over a few days) and in withdrawal for
// DtsAfterGameHours (48 game hours): "you're seeing things"; every 20 game minutes a 25% chance of a seizure (you drop shaking).
// From the 3rd seizure each one has a 10% chance your heart gives out. A drink stops it (for now); staying dry lets it pass
// as the dependency fades.
// Kill switches: Wounds.ini [Drugs] Overdose=false (no overdose/DTs at all), [Drugs] CanKill=false (all warnings and
// blackouts, never death).
public sealed partial class WoundsScript
{
	private int _odStage0998;

	private bool _odOut0998;

	private float _odOutGameMin0998;

	private float _alcWdGameMin0998;

	private bool _dtsOn0998;

	private float _dtsNextRollMin0998;

	private int _dtsSeizures0998;

	private readonly Random _rngOd0998 = new Random();

	partial void DrugExtraHook0993(int now, DrugState s, DrugFx fx)
	{
		if (!Cfg.DrugsOverdose)
		{
			if (_odOut0998)
			{
				_odOut0998 = false;
				FaintEnd0994(now, "overdose switch off", wake: true);
			}
			_odStage0998 = 0;
			_dtsOn0998 = false;
			return;
		}
		if (!Patients.TryGetValue(_player, out var p) || p == null || p.State == PatientState.Dead || N.IsDead(_player))
		{
			if (_odOut0998)
			{
				_odOut0998 = false;
				FaintEnd0994(now, "died", wake: false);
			}
			_odStage0998 = 0;
			_dtsOn0998 = false;
			_dtsSeizures0998 = 0;
			_alcWdGameMin0998 = 0f;
			return;
		}
		float gameMin = _drugLastGameMin0998;
		OverdoseTick0998(now, p, s, fx, gameMin);
		DtsTick0998(now, p, s, fx, gameMin);
		if (Cfg.DoctorDrugs0999 && p.State != PatientState.Dead)
		{
			DoctorDrugTick0999(now, p, s, fx);
		}
	}

	private float _drugLastGameMin0998;

	private float _odStuporMin0998;

	private void OverdoseTick0998(int now, Patient p, DrugState s, DrugFx fx, float gameMin)
	{
		float b = fx.Breathing;
		int stage = (b >= 1f) ? 3 : ((b >= 0.8f) ? 2 : ((b >= 0.6f) ? 1 : 0));
		if (_odOut0998)
		{
			_odOutGameMin0998 += gameMin;
			if (b < 0.85f)
			{
				_odOut0998 = false;
				_odStage0998 = (b >= 0.6f) ? 1 : 0;
				FaintEnd0994(now, "overdose: breathing recovered (" + b.ToString("0.00", CultureInfo.InvariantCulture) + ")", wake: true);
				Hint("You come round gasping. That was too much medicine.");
				return;
			}
			if (_odOutGameMin0998 >= Cfg.OdDeathGameMin0998)
			{
				if (Cfg.DrugsCanKill0998)
				{
					Log.Info("[OVERDOSE] DEATH - breathing " + b.ToString("0.00", CultureInfo.InvariantCulture) + " after " + _odOutGameMin0998.ToString("0", CultureInfo.InvariantCulture) + " game min out | " + DrugCore.Describe(s, Cfg.DrugsHabit));
					_odOut0998 = false;
					FaintEnd0994(now, "overdose death", wake: false);
					Kill(p, "opium overdose - stopped breathing" + ((s.Level[0] >= 1f) ? " (laudanum and liquor)" : ""));
				}
				else if (_odOutGameMin0998 >= Cfg.OdDeathGameMin0998 * 2f)
				{
					_odOut0998 = false;
					FaintEnd0994(now, "overdose (CanKill off): woken", wake: true);
				}
			}
			return;
		}
		if (stage > _odStage0998)
		{
			if (stage >= 1 && _odStage0998 < 1)
			{
				Hint("Your eyelids are heavy and your breathing's slow - that's enough medicine.");
			}
			if (stage >= 2 && _odStage0998 < 2)
			{
				Hint("You can barely hold your head up. Your breathing's shallow.");
			}
			Log.Info("[OVERDOSE] stage " + stage + " breathing " + b.ToString("0.00", CultureInfo.InvariantCulture) + " | " + DrugCore.Describe(s, Cfg.DrugsHabit));
		}
		_odStage0998 = stage;
		// never straight from fine to blacked out: at least OdStuporGameMin (10 game min = 20 real s) of stupor first
		_odStuporMin0998 = (stage >= 2) ? (_odStuporMin0998 + gameMin) : 0f;
		if (stage >= 3 && _odStuporMin0998 >= 10f && !PlayerBleedPaused(out var _))
		{
			_odOut0998 = true;
			_odOutGameMin0998 = 0f;
			Hint("Your breathing's stopping - you black out.");
			if (!_faintOn0994)
			{
				FaintStart0994(now, p, p.Blood);
			}
			Log.Info("[OVERDOSE] BLACKOUT - breathing " + b.ToString("0.00", CultureInfo.InvariantCulture) + "; dies after " + Cfg.OdDeathGameMin0998.ToString("0", CultureInfo.InvariantCulture) + " game min unless it eases below 0.85");
		}
	}

	private void DtsTick0998(int now, Patient p, DrugState s, DrugFx fx, float gameMin)
	{
		bool inAlcWd = (fx.WdMask & 1) != 0;
		if (!inAlcWd)
		{
			if (_dtsOn0998)
			{
				_dtsOn0998 = false;
				Hint("The shaking eases off. The worst is over.");
				Log.Info("[DTS] over (" + ((s.Level[0] >= DrugCore.WdAt[0]) ? "had a drink" : "dependency faded") + ")");
			}
			_alcWdGameMin0998 = 0f;
			_dtsSeizures0998 = 0;
			return;
		}
		_alcWdGameMin0998 += gameMin;
		if (!_dtsOn0998)
		{
			if (s.Dep[0] >= Cfg.DtsDep0998 && _alcWdGameMin0998 >= Cfg.DtsAfterGameHours0998 * 60f)
			{
				_dtsOn0998 = true;
				_dtsNextRollMin0998 = _alcWdGameMin0998 + 20f;
				Hint("Things are crawling at the edge of your sight. You're sweating, confused - it's the DTs.");
				Log.Info("[DTS] START after " + (_alcWdGameMin0998 / 60f).ToString("0", CultureInfo.InvariantCulture) + " game h dry, alcohol dependency " + s.Dep[0].ToString("0.00", CultureInfo.InvariantCulture));
			}
			return;
		}
		if (_alcWdGameMin0998 < _dtsNextRollMin0998 || PlayerBleedPaused(out var _))
		{
			return;
		}
		_dtsNextRollMin0998 = _alcWdGameMin0998 + 20f;
		if (s.Level[7] >= 0.5f)
		{
			Log.Info("[DTS] chloral holding the fits off");
			return;
		}
		if (_rngOd0998.NextDouble() >= 0.25)
		{
			return;
		}
		_dtsSeizures0998++;
		bool fatal = Cfg.DrugsCanKill0998 && _dtsSeizures0998 >= 3 && _rngOd0998.NextDouble() < 0.1;
		Log.Info("[DTS] seizure #" + _dtsSeizures0998 + (fatal ? " - FATAL" : ""));
		if (fatal)
		{
			Kill(p, "delirium tremens - heart gave out during a seizure");
			return;
		}
		Hint((_dtsSeizures0998 >= 2) ? "Another fit - you go down shaking. This could kill you. Get a drink or a doctor." : "Your body locks up and you go down shaking.");
		try
		{
			N.Ragdoll(_player, 4000, 6000);
		}
		catch
		{
		}
	}
}

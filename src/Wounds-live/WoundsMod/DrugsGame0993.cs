using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace WoundsMod;

// 0.9.9.93 (drugs step b; Mike 22:57 "full cover"): every consumable you use goes into the DrugCore model (see DrugCore0993.cs)
// and its blood level drives real effects on YOU:
//   alcohol: dulls pain; from the 2nd-3rd drink your aim sways          opiate (health cures / tonics = laudanum): strong pain relief,
//   from a full dose you get drowsy (stamina drains), big doses sway     cocaine gum: big stamina, holds off fainting, heart races
//   (bleed up to x1.3), then a CRASH for 90 s (drained, shaky)          chewing tobacco: steadies your aim (cancels the hurt-arm shake)
//   coffee / ginseng: as 0.9.9.92.   Snake oil: as before (adrenaline).
// Levels persist in Wounds.drugs.txt. Habit (tolerance / dependency / withdrawal) and overdose ship in later builds (switches below).
// Kill switch: Wounds.ini [Drugs] Enabled=false.
public sealed partial class WoundsScript
{
	private DrugState _drugs0993;

	private float _drugPain0993;

	private float _drugBleed0993 = 1f;

	private bool _drugSteady0993;

	private int _drugLastMs0993;

	private int _drugSaveAt0993;

	private bool _drugDirty0993;

	private float _drugSwayOn0993;

	private int _drugSaid0993;

	private long _drugClock0995 = -1L;

	private int _drugClockAt0995;

	private string DrugPath0993 => Path.Combine(_dir ?? "", "Wounds.drugs.txt");

	private DrugState Drugs0993()
	{
		if (_drugs0993 == null)
		{
			try
			{
				_drugs0993 = File.Exists(DrugPath0993) ? DrugState.Load(File.ReadAllText(DrugPath0993)) : new DrugState();
				Log.Info("[DRUGS] loaded: " + DrugCore.Describe(_drugs0993, Cfg.DrugsHabit));
			}
			catch (Exception ex)
			{
				_drugs0993 = new DrugState();
				Log.Error("[DRUGS] load: " + ex.Message);
			}
		}
		return _drugs0993;
	}

	private void DrugUsed0993(string item, int now)
	{
		if (!Cfg.DrugsEnabled)
		{
			return;
		}
		Sub? sub = DrugCore.Map(item, out var dose);
		if (!sub.HasValue)
		{
			return;
		}
		DrugState s = Drugs0993();
		DrugTick0993(now);
		bool wasHooked = Cfg.DrugsHabit && s.Dep[(int)sub.Value] >= DrugCore.HookedAt;
		DrugCore.Use(s, sub.Value, dose, Cfg.DrugsHabit);
		DrugHabitOnUse0997(now, s, sub.Value, wasHooked);
		_drugDirty0993 = true;
		Log.Info("[DRUGS] used " + item + " -> " + sub.Value.ToString().ToLowerInvariant() + " +" + dose.ToString("0.0", CultureInfo.InvariantCulture) + " | " + DrugCore.Describe(s, Cfg.DrugsHabit));
	}

	private void DrugTick0993(int now)
	{
		if (!Cfg.DrugsEnabled)
		{
			if (_drugSwayOn0993 > 0f)
			{
				N.StopCamShake("DRUNK_SHAKE");
				_drugSwayOn0993 = 0f;
			}
			_drugPain0993 = 0f;
			_drugBleed0993 = 1f;
			_drugSteady0993 = false;
			return;
		}
		DrugState s = Drugs0993();
		int dt = (_drugLastMs0993 == 0) ? 0 : (now - _drugLastMs0993);
		if (dt < 0 || dt > 60000)
		{
			dt = 0;
		}
		_drugLastMs0993 = now;
		float gameMin = DrugGameMinutes0995(now, dt);
		_drugLastGameMin0998 = gameMin;
		if (gameMin > 0f && DrugCore.Decay(s, gameMin))
		{
			Hint("The cocaine leaves you hard - you're wrung out and shaky.");
			Log.Info("[DRUGS] cocaine crash (about 1.5 game hours)");
		}
		DrugCore.Realism = Cfg.DrugsRealism0996;
		DrugCore.BodyLoad = Cfg.DrugBodyLoad09102;
		DrugFx fx = DrugCore.Compute(s, Cfg.DrugsHabit, Cfg.DrugsOverdose);
		AnaesthesiaFx09100(now, ref fx);
		DrugRealismTick0996(now, s, fx);
		BodyLoadFx09102(now, fx);
		_drugPain0993 = fx.PainMask;
		_drugBleed0993 = fx.BleedMult;
		_drugSteady0993 = fx.Steady;
		if (dt > 0 && Math.Abs(fx.StaminaPerSec) > 0.01f)
		{
			try
			{
				N.ChangeStamina(_player, fx.StaminaPerSec * (dt / 1000f));
			}
			catch
			{
			}
		}
		if (fx.BlackoutMask > 0.1f && Patients.TryGetValue(_player, out var p) && p != null)
		{
			if (p.StimMaskLoss < fx.BlackoutMask)
			{
				p.StimMaskLoss = fx.BlackoutMask;
			}
			if (p.StimUntilMs < now + 3000)
			{
				p.StimUntilMs = now + 3000;
			}
		}
		float sway = fx.Sway;
		try
		{
			if (sway < 0.05f && _drugSwayOn0993 > 0f)
			{
				N.StopCamShake("DRUNK_SHAKE");
				_drugSwayOn0993 = 0f;
			}
			else if (sway >= 0.1f && Math.Abs(sway - _drugSwayOn0993) >= 0.15f)
			{
				N.CamShake("DRUNK_SHAKE", sway);
				_drugSwayOn0993 = sway;
			}
		}
		catch
		{
		}
		DrugSay0993(s, fx);
		if (Cfg.DrugsHabit)
		{
			DrugWithdrawalSay0997(fx, s);
		}
		DrugExtraTick0993(now, s, fx);
		if (_drugDirty0993 || now >= _drugSaveAt0993)
		{
			_drugSaveAt0993 = now + 30000;
			_drugDirty0993 = false;
			try
			{
				File.WriteAllText(DrugPath0993, s.Save());
			}
			catch
			{
			}
		}
	}

	// One line each time a state starts (bits: 1 drunk, 2 drowsy, 4 high, 8 steady).
	private void DrugSay0993(DrugState s, DrugFx fx)
	{
		bool habit = Cfg.DrugsHabit;
		int bits = 0;
		if (DrugCore.Eff(s, Sub.Alcohol, habit) >= 2f)
		{
			bits |= 1;
		}
		if (DrugCore.Eff(s, Sub.Opiate, habit) >= 1f)
		{
			bits |= 2;
		}
		if (DrugCore.Eff(s, Sub.Cocaine, habit) >= 0.5f)
		{
			bits |= 4;
		}
		if (fx.Steady)
		{
			bits |= 8;
		}
		int fresh = bits & ~_drugSaid0993;
		_drugSaid0993 = bits;
		if ((fresh & 1) != 0)
		{
			Hint("The liquor's going to your head - your aim's not what it was.");
		}
		if ((fresh & 2) != 0)
		{
			Hint("The medicine takes the edge off. You feel heavy and slow.");
		}
		if ((fresh & 4) != 0)
		{
			Hint("Your heart's hammering - you could run all day.");
		}
		if ((fresh & 8) != 0)
		{
			Hint("A chew of tobacco steadies your hands.");
		}
		if (fresh != 0)
		{
			Log.Info("[DRUGS] effects now: pain mask " + fx.PainMask.ToString("0", CultureInfo.InvariantCulture) + ", faint mask " + fx.BlackoutMask.ToString("0", CultureInfo.InvariantCulture) + ", bleed x" + fx.BleedMult.ToString("0.00", CultureInfo.InvariantCulture) + ", stamina " + fx.StaminaPerSec.ToString("0.0", CultureInfo.InvariantCulture) + "/s, sway " + fx.Sway.ToString("0.00", CultureInfo.InvariantCulture) + (fx.Steady ? ", steady" : "") + " | " + DrugCore.Describe(s, habit));
		}
	}

	// 0.9.9.95: drug clocks run on GAME time. Read the game clock (at most every 500 ms) and pass on whole game minutes,
	// so sleeping or waiting 8 hours sleeps it off. Falls back to real time / ms-per-game-minute if the clock can't be read.
	// A backwards jump (load, date change) resets; a jump is capped at 7 game days.
	private float DrugGameMinutes0995(int now, int dtMs)
	{
		if (!Cfg.DrugsGameClock0995)
		{
			return dtMs / 60000f;
		}
		if (_drugClock0995 >= 0 && now - _drugClockAt0995 < 500)
		{
			return 0f;
		}
		_drugClockAt0995 = now;
		long clock = ReadGameClockMin();
		if (clock < 0)
		{
			return dtMs / Math.Max(100f, _msPerGameMin);
		}
		if (_drugClock0995 < 0 || clock < _drugClock0995)
		{
			_drugClock0995 = clock;
			return 0f;
		}
		long delta = clock - _drugClock0995;
		_drugClock0995 = clock;
		if (delta >= 60)
		{
			Log.Info("[DRUGS] game clock jumped " + delta + " game min (sleep / wait / travel) - drugs wear off accordingly");
		}
		return Math.Min(10080f, delta);
	}

	private bool _drugNauseaSaid0996;

	private int _drugSeizedAt0996;

	private void DrugRealismTick0996(int now, DrugState s, DrugFx fx)
	{
		if (fx.Nausea && !_drugNauseaSaid0996)
		{
			_drugNauseaSaid0996 = true;
			Hint("That chew's turned your stomach - you're green and dizzy.");
			Log.Info("[DRUGS] nicotine sickness (big chew, not used to it)");
		}
		else if (!fx.Nausea)
		{
			_drugNauseaSaid0996 = false;
		}
		if (fx.SeizureRisk && (_drugSeizedAt0996 == 0 || now - _drugSeizedAt0996 > 600000))
		{
			_drugSeizedAt0996 = now;
			if (_rngDrug0996.NextDouble() < 0.35)
			{
				Hint("Too much camphor - your body locks up and you go down shaking.");
				Log.Info("[DRUGS] camphor seizure (snake oil level " + s.Level[6].ToString("0.0", CultureInfo.InvariantCulture) + ")");
				try
				{
					N.Ragdoll(_player, 4000, 6000);
				}
				catch
				{
				}
			}
			else
			{
				Hint("Your hands are twitching - that's too much snake oil.");
				Log.Info("[DRUGS] camphor warning, no seizure this time");
			}
		}
	}

	private readonly Random _rngDrug0996 = new Random();

	private int _drugWdMask0997;

	private readonly int[] _drugTolSaidAt0997 = new int[7];

	// 0.9.9.125 (Mike 14 Dec 02:46 "im suffering from withdrawals but idk WHAT withdrawals"): every withdrawal names the
	// substance, what it does to you and what fixes it. The same words show on your health card while it lasts.
	internal static readonly string[] WdName099125 = new string[5] { "liquor", "laudanum / morphine", "cocaine gum", "chewing tobacco", "coffee" };

	internal static readonly string[] WdSymptom099125 = new string[5] { "shaking hands, shaky aim", "sweats, aches, cramps - pain hurts more", "flat and drained, less Dead Eye", "jumpy, short-tempered", "headache, drowsy" };

	internal static readonly string[] WdCure099125 = new string[5] { "a drink, or a doctor's chloral; it passes in days", "a dose of laudanum or morphine, or a doctor; it passes in 5-10 days", "cocaine gum, or rest it out over a few days", "a chew or a smoke, or wait it out", "a cup of coffee, or sleep it off" };

	private static readonly string[] WdStart0997 = new string[5]
	{
		"WITHDRAWAL from liquor: your hands won't stop shaking. Fix: a drink, or a doctor's chloral; it passes in days.",
		"WITHDRAWAL from laudanum / morphine: sweats, aches and cramps, pain hurts more. Fix: a dose of laudanum or morphine, or a doctor; it passes in 5-10 days.",
		"WITHDRAWAL from cocaine gum: flat and drained, less Dead Eye. Fix: cocaine gum, or rest it out over a few days.",
		"WITHDRAWAL from chewing tobacco: jumpy and short-tempered. Fix: a chew or a smoke, or wait it out.",
		"WITHDRAWAL from coffee: headache, can't keep your eyes open. Fix: a cup of coffee, or sleep it off."
	};

	internal string WdCardLine099125()
	{
		int m = _drugWdMask0997;
		if (m == 0)
		{
			return null;
		}
		List<string> parts = new List<string>();
		for (int i = 0; i < 5; i++)
		{
			if ((m & (1 << i)) != 0)
			{
				parts.Add(WdName099125[i] + " (" + WdSymptom099125[i] + "; fix: " + WdCure099125[i] + ")");
			}
		}
		return "Withdrawal: " + string.Join(" | ", parts);
	}

	private void DrugHabitOnUse0997(int now, DrugState s, Sub sub, bool wasHooked)
	{
		if (!Cfg.DrugsHabit)
		{
			return;
		}
		int i = (int)sub;
		if (!wasHooked && s.Dep[i] >= DrugCore.HookedAt)
		{
			Log.Info("[DRUGS] HOOKED on " + sub.ToString().ToLowerInvariant() + " (dependency " + s.Dep[i].ToString("0.00", CultureInfo.InvariantCulture) + ") - withdrawal once it wears off");
		}
		if (s.Tol[i] >= 0.6f && (_drugTolSaidAt0997[i] == 0 || now - _drugTolSaidAt0997[i] > 1800000))
		{
			_drugTolSaidAt0997[i] = now;
			Hint("It doesn't hit you like it used to.");
			Log.Info("[DRUGS] tolerance to " + sub.ToString().ToLowerInvariant() + " " + s.Tol[i].ToString("0.00", CultureInfo.InvariantCulture) + " - works at " + (100f / (1f + s.Tol[i])).ToString("0", CultureInfo.InvariantCulture) + "%");
		}
	}

	private void DrugWithdrawalSay0997(DrugFx fx, DrugState s)
	{
		int fresh = fx.WdMask & ~_drugWdMask0997;
		bool ended = _drugWdMask0997 != 0 && fx.WdMask == 0;
		_drugWdMask0997 = fx.WdMask;
		for (int i = 0; i < 5; i++)
		{
			if ((fresh & (1 << i)) != 0)
			{
				Hint(WdStart0997[i]);
				Log.Info("[DRUGS] WITHDRAWAL from " + ((Sub)i).ToString().ToLowerInvariant() + " (strength " + fx.Withdrawal.ToString("0.00", CultureInfo.InvariantCulture) + ") | " + DrugCore.Describe(s, true));
			}
		}
		if (ended)
		{
			Hint("The worst of the sickness has passed.");
			Log.Info("[DRUGS] withdrawal over | " + DrugCore.Describe(s, true));
		}
	}

	// Later steps (habit, overdose) hook in here.
	partial void DrugExtraHook0993(int now, DrugState s, DrugFx fx);

	private void DrugExtraTick0993(int now, DrugState s, DrugFx fx)
	{
		DrugExtraHook0993(now, s, fx);
	}
}
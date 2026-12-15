using System;
using System.Globalization;

namespace WoundsMod;

// 0.9.9.92 (drugs step a; Mike 22:57 "drugs i want full cover"): coffee, ginseng elixir, chewing tobacco and cocaine gum
// used to do nothing in Wounds (the blackout resist was set but never read). Now, for StaminaResistSeconds (120 s):
//  - you hold off fainting: StaminaBlackoutResist (0.35) of the gap between 'weak' and 'faint' blood loss is masked
//    (15 -> 45 % lost: about 10 % of blood loss), through the same mask the stimulant shot uses;
//  - your stamina drains slower: +StaminaTonicPerSec stamina each second it lasts;
//  - your heart races: bleeding x StaminaTonicBleedMult (1.15) while it lasts.
// Player only. Kill switch: Wounds.ini [Tonics] StaminaItemsWork=false.
public sealed partial class WoundsScript
{
	private int _stamLastTick0992;

	private bool _stamWasOn0992;

	private void StaminaUsed0992(string name, int now)
	{
		string n = (name ?? "").ToUpperInvariant();
		string what = n.Contains("COFFEE") ? "The coffee" : (n.Contains("TOBACCO") ? "The tobacco" : (n.Contains("COCAINE") ? "The gum" : "The elixir"));
		if (Cfg.DrugsRealism0996 && Cfg.DrugsEnabled)
		{
			Hint(n.Contains("COCAINE") ? "The gum sets your heart pounding." : (what + " perks you up - you feel less tired."));
		}
		else
		{
			Hint(what + " sharpens you up - you'll hold off fainting a while, but your heart's racing.");
		}
		Log.Info("[STAMINA] " + name + ": blackout resist " + Cfg.StaminaBlackoutResist.ToString("0.00", CultureInfo.InvariantCulture) + ", stamina +" + Cfg.StaminaTonicPerSec.ToString("0.0", CultureInfo.InvariantCulture) + "/s, bleed x" + Cfg.StaminaTonicBleedMult.ToString("0.00", CultureInfo.InvariantCulture) + " for " + Cfg.StaminaResistSeconds + "s (0.9.9.92)");
		_stamLastTick0992 = now;
		_stamWasOn0992 = true;
		StaminaApplyMask0992(now);
	}

	private void StaminaApplyMask0992(int now)
	{
		if (Cfg.DrugsRealism0996 && Cfg.DrugsEnabled)
		{
			return;
		}
		if (!Patients.TryGetValue(_player, out var p) || p == null || Cfg.Org == null)
		{
			return;
		}
		float mask = Cfg.StaminaBlackoutResist * Math.Max(0f, Cfg.Org.UnconsciousLoss - Cfg.Org.WeakLoss);
		if (p.StimMaskLoss < mask)
		{
			p.StimMaskLoss = mask;
		}
		if (p.StimBleedMult < Cfg.StaminaTonicBleedMult)
		{
			p.StimBleedMult = Cfg.StaminaTonicBleedMult;
		}
		if (p.StimUntilMs < _staminaResistUntil)
		{
			p.StimUntilMs = _staminaResistUntil;
		}
	}

	private void StaminaTick0992(int now)
	{
		if (!Cfg.StaminaItemsWork0992)
		{
			return;
		}
		if (!StaminaResistActive)
		{
			if (_stamWasOn0992)
			{
				_stamWasOn0992 = false;
				Hint("The edge wears off.");
				Log.Info("[STAMINA] stamina item wore off");
			}
			return;
		}
		StaminaApplyMask0992(now);
		int dt = now - _stamLastTick0992;
		if (dt < 1000)
		{
			return;
		}
		_stamLastTick0992 = now;
		try
		{
			N.ChangeStamina(_player, Cfg.StaminaTonicPerSec * Math.Min(5f, dt / 1000f));
		}
		catch
		{
		}
	}
}
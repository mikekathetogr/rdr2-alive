using System;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.101 (Mike 23:44 "games drinking animation could be the tonics animation bro"): the bottled doctor's drugs
// (laudanum, heroin syrup, paregoric, chloral, strychnine, quinine, digitalis) play the game's own tonic-drinking item
// interaction - USE_TONIC_SATCHEL_UNARMED_QUICK, or the _LEFT_HAND_QUICK (pistol in hand) / _RIFLE_QUICK (long arm) version -
// instead of the injection. No satchel item is passed, so nothing vanilla is used up. The game is asked first
// (CAN_START_ITEM_INTERACTION); if it says no, it falls back to the injection animation and logs why.
// The shots (morphine, cocaine) keep the injection. Kill switch: Wounds.ini [Drugs] TonicAnim=false.
public sealed partial class WoundsScript
{
	private int _drinkCheckAt09101;

	private bool _drinkBroken09101;

	// 700 ms after starting: if the game isn't actually running the tonic interaction, switch to the injection clip
	// for this dose and stop trying the tonic one until the next game load.
	private void DrinkVerify09101(ActionRun a, int now)
	{
		if (_drinkCheckAt09101 == 0 || now < _drinkCheckAt09101)
		{
			return;
		}
		_drinkCheckAt09101 = 0;
		bool running = false;
		try
		{
			running = TASK.IS_PED_RUNNING_TASK_ITEM_INTERACTION(_player);
		}
		catch
		{
		}
		Log.Info("[DOCDRUG] tonic animation check: running=" + running);
		if (running)
		{
			return;
		}
		_drinkBroken09101 = true;
		a.Dict = Cfg.StimulantDict;
		a.Anim = (((N.HeldWeapon(_player) == 0 || N.HeldWeapon(_player) == 2725352035u) && !string.IsNullOrEmpty(Cfg.StimulantAnimUnarmed)) ? Cfg.StimulantAnimUnarmed : Cfg.StimulantAnim);
		a.Flags = 48;
		a.AnimStarted = false;
		a.AnimDeadline = now + 1500;
		N.RequestAnimDict(a.Dict);
		a.Dicts.Add(a.Dict);
		Log.Info("[DOCDRUG] tonic animation didn't play - injection clip instead, tonic clip off until next load");
	}

	private bool TryDrinkInteraction09101(TreatKind k)
	{
		if (!Cfg.DrugTonicAnim09101 || _drinkBroken09101)
		{
			return false;
		}
		DoctorDrug.Info info = DoctorDrug.Get(k);
		if (info == null || info.Shot)
		{
			return false;
		}
		string name = "USE_TONIC_SATCHEL_UNARMED_QUICK";
		try
		{
			uint held = N.HeldWeapon(_player);
			if (held != 0 && held != 2725352035u)
			{
				name = WEAPON._IS_WEAPON_TWO_HANDED(held) ? "USE_TONIC_SATCHEL_RIFLE_QUICK" : "USE_TONIC_SATCHEL_LEFT_HAND_QUICK";
			}
		}
		catch
		{
		}
		try
		{
			uint h = MISC.GET_HASH_KEY(name);
			bool can = TASK.CAN_START_ITEM_INTERACTION(_player, 0u, h, 0);
			if (!can)
			{
				Log.Info("[DOCDRUG] tonic animation " + name + ": game says it can't start - using the injection animation");
				return false;
			}
			TASK.START_TASK_ITEM_INTERACTION(_player, 0u, h, 0, 0, -1f);
			_drinkCheckAt09101 = Now + 700;
			Log.Info("[DOCDRUG] " + info.Name + ": tonic animation " + name);
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("[DOCDRUG] tonic animation: " + ex.Message);
			return false;
		}
	}
}
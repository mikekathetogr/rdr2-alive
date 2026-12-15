using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Native;

namespace HostageMod;

// 0.6.155 (Mike 12 Dec 23:40 Q10 "if i took a henry repeater, where is it" -> 00:14 "the extra gun goes to the camp chest").
// Taking a gun you already own only added his rounds, but the line said "Took: Henry Repeater" as if it were a new gun.
// Now the rounds still go to you and the spare gun is sent straight to your camp chest (Outfit bus
// OutfitMod.v1.ChestAddGun); the line says "Henry Repeater: you have one - the spare went to your camp chest".
// With no camp or a full chest it says "took his rounds". Log in the DISARM line. Kill: Hostage.ini [Disarm] DupToChest=false.
public partial class HostageScript
{
	internal static bool DupToChest0155 = true;

	internal static bool NoGunAimSafe0156 = true;

	// 0.6.160 (Mike 14 Dec 02:13: "i dont have a repeater or anything on me. so the guns should first get enabled in MY menu and
	// if i have at least one gun already enabled on me of that type, then the spare could go on the horse -> camp"). "You have one"
	// used HAS_PED_GOT_WEAPON (owned anywhere, horse included). Now it only counts a gun actually on you (hand, holsters,
	// back or shoulder). Owned but not on you = it goes onto you first. Kill switch: Hostage.ini [Disarm] OnMeOnly=false.
	internal static bool OnMeOnly0160 = true;

	internal static bool KeepCaptiveBody0160 = true;

	// Mike 14 Dec 02:31 "take the execute away from the prisoner menu, not needed". [Menu] ShowExecute=true brings it back.
	internal static bool ShowExecute0160 = false;

	private static unsafe bool OnBody0160(int ped, uint w)
	{
		int[] points = new int[9] { 0, 1, 2, 3, 4, 9, 10, 11, 12 };
		foreach (int ap in points)
		{
			try
			{
				uint h = 0u;
				if (RDR2.Native.WEAPON.GET_CURRENT_PED_WEAPON(ped, &h, p2: true, ap, p4: false) && h == w)
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	private readonly Dictionary<uint, string> _dsRaw0155 = new Dictionary<uint, string>();

	private string DupGunToChest0155(uint hash, string pretty, int ammo)
	{
		if (!DupToChest0155)
		{
			return null;
		}
		string raw;
		if (!_dsRaw0155.TryGetValue(hash, out raw) || string.IsNullOrEmpty(raw))
		{
			return "kept rounds only (weapon name unknown)";
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.ChestAddGun") is Func<string, int, bool> add)
			{
				return add(raw, Math.Max(0, ammo)) ? ("sent spare " + raw + " to the camp chest") : "chest refused (no camp or full) - rounds only";
			}
		}
		catch (Exception ex)
		{
			return "chest bus error " + ex.Message;
		}
		return "Outfit chest bus not found (needs Outfit 0.7.518) - rounds only";
	}

	// 0.6.160 (Mike 14 Dec 02:53 "the cops fucking killed a hogtied laramie i hogtied": ped 8650500 gave up at 02:52:33, Mike
	// hogtied him 02:52:52, lawmen shot him 02:52:54-02:53:05). A hogtied or tied man who gave up to you or your crew, or is your
	// hostage or an Outfit captive, can only be hurt by you while he stays tied - no lawman, gang man or stray round kills him.
	// Hostage.ini [Restraint] ProtectTied=false turns it off.
	internal static bool ProtectTied0160On = true;

	internal static bool DownNoRearm0160 = true;

	// Stability 14 Dec 2026 (Mike: "ok go for stability"): rule checker, Hostage owns captive state.
	// Rule: a tied or hogtied man who is yours never holds a gun. Broken -> the gun is taken off him and it is logged as
	// [INVARIANT] tied-armed. A tied man in combat with you is logged as [INVARIANT] tied-combat (log only: clearing his
	// tasks would undo the hogtie). Hostage.ini [Rules] Enabled=false turns the checker off.
	internal static bool Rules0160On = true;

	private readonly Dictionary<int, int> _ruleLog0160 = new Dictionary<int, int>();

	private void TiedRule0160(int h, int pl)
	{
		if (!Rules0160On)
		{
			return;
		}
		int now = Environment.TickCount;
		try
		{
			if (N.HasWeaponInHand(h))
			{
				uint w = N.CurrentWeapon(h);
				N.RemoveWeapon(h, w);
				RuleLog0160("tied-armed", h, now, "had 0x" + w.ToString("X8") + " in hand - taken off him");
			}
		}
		catch
		{
		}
		try
		{
			if (PED.IS_PED_IN_COMBAT(h, pl))
			{
				RuleLog0160("tied-combat", h, now, "is in combat with you while tied (another script tasked him)");
			}
		}
		catch
		{
		}
	}

	private void RuleLog0160(string rule, int h, int now, string what)
	{
		int key = h ^ rule.GetHashCode();
		if (_ruleLog0160.TryGetValue(key, out var at) && now - at < 10000 && now >= at)
		{
			return;
		}
		if (_ruleLog0160.Count > 128)
		{
			_ruleLog0160.Clear();
		}
		_ruleLog0160[key] = now;
		Log.Info("[INVARIANT] " + rule + " ped=" + h + ": " + what);
	}

	private readonly HashSet<int> _protected0160 = new HashSet<int>();

	private int _protectAt0160;

	private void ProtectTied0160()
	{
		if (!ProtectTied0160On)
		{
			return;
		}
		int now = Environment.TickCount;
		if (now - _protectAt0160 < 1000 && now >= _protectAt0160)
		{
			return;
		}
		_protectAt0160 = now;
		int pl = N.PlayerPed();
		if (pl == 0)
		{
			return;
		}
		RDR2.Math.Vector3 me = N.Coords(pl);
		HashSet<int> keep = new HashSet<int>();
		foreach (Ped p in World.GetAllPeds())
		{
			int h = p?.Handle ?? 0;
			if (h == 0 || h == pl)
			{
				continue;
			}
			try
			{
				if (N.IsDead(h) || DistTo(h, me) > 80f)
				{
					continue;
				}
				bool tied = N.IsHogtied(h) || N.IsCuffed(h);
				if (!tied)
				{
					continue;
				}
				bool ours = (_captiveRel != 0 && N.RelGroup(h) == _captiveRel) || List.Any((Hostage x) => x != null && !x.Finished && x.Ped == h) || (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsCaptive") is Func<int, bool> oc && oc(h));
				if (!ours)
				{
					continue;
				}
				keep.Add(h);
				TiedRule0160(h, pl);
				if (_protected0160.Add(h))
				{
					ENTITY.SET_ENTITY_ONLY_DAMAGED_BY_PLAYER(h, true);
					Log.Info("[PROTECTTIED] ped " + h + " is tied and yours - only you can hurt him now");
				}
			}
			catch
			{
			}
		}
		foreach (int h in _protected0160.ToList())
		{
			if (keep.Contains(h))
			{
				continue;
			}
			_protected0160.Remove(h);
			try
			{
				if (N.Exists(h))
				{
					ENTITY.SET_ENTITY_ONLY_DAMAGED_BY_PLAYER(h, false);
				}
			}
			catch
			{
			}
		}
	}
}

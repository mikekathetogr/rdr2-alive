using System;
using DownedMod.Core;
using RDR2;
using RDR2.Math;

namespace DownedMod;

// 0.1.30 (Mike 12 Dec 21:12: "bleeding out should be like dying tbh. difference is by dying ill be losing more. bleeding out
// id wake up hostage or on a doctors office. otherwise id die if nobody was around. or id wake up where i was shot but in
// very bad shape but not bleeding."):
// Wounds 0.9.9.107 now reports a blood-loss faint as BodyState "bledout", and Downed takes it as a down ("bled out (Wounds)").
//  - Enemies or law around: the normal decider (rob / take you prisoner / arrest / execute-to-doctor), as for any down.
//  - Nobody hostile: after BledOutAloneSeconds (default 30 s) your fate is decided once:
//      somebody friendly or neutral within BledOutHelperRadius (townsfolk, your men, a passer-by) -> they get you to the doctor;
//      nobody -> a heart/aorta wound or no blood left = you die; otherwise BledOutDiePct (default 50) % you die,
//      else you come to where you fell, bleeding stopped, in a very bad way (BledOutWakeHealth, weak for twice as long).
// While out from blood loss: no crawl pose, no self-treat, and your health alone never "gets you up". Dying is a real death
// (vanilla respawn and its costs, plus Outfit's death losses), so it still costs more than bleeding out.
// Log [BLEDOUT]. Kill switch: Downed.ini [Downed] DownOnWoundsBledOut=false.
public partial class DownedScript
{
	private int _bledKillAt0130;

	private static bool IsBledOutDown(DownData d)
	{
		return d != null && d.Cause != null && d.Cause.StartsWith("bled out (Wounds)", StringComparison.Ordinal);
	}

	private bool WoundsSaysBledOut0130()
	{
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") is Func<int, string> func))
			{
				return false;
			}
			return (func(_player) ?? "") == "bledout";
		}
		catch
		{
			return false;
		}
	}

	// true = handled (DownTick returns)
	private bool BledOutTick0130(int now, DownData d)
	{
		if (!IsBledOutDown(d))
		{
			return false;
		}
		if (!WoundsSaysBledOut0130() && now - d.Since > 1500)
		{
			Hint("You come round. Somebody stopped the bleeding.");
			ExitDown(now, "bled out: came round (Wounds says the faint is over)", grace: true);
			return true;
		}
		if (d.Decider != 0 || PickDecider(now, d))
		{
			ThreatTick(now, d);
			return true;
		}
		if (now < d.ThreatAt)
		{
			return true;
		}
		d.ThreatAt = now + 2000;
		int left = Cfg.BledOutAloneSeconds * 1000 - (now - d.Since);
		if (left > 0)
		{
			if (now >= _nextBleedLog)
			{
				_nextBleedLog = now + 10000;
				Log.Info("[BLEDOUT] nobody hostile around, fate in " + left / 1000 + " s");
			}
			return true;
		}
		BledOutFate0130(now, d);
		return true;
	}

	private int HelperNear0130(out string who)
	{
		who = null;
		Vector3 me = N.Coords(_player);
		Ped[] peds;
		try
		{
			peds = World.GetAllPeds();
		}
		catch
		{
			return 0;
		}
		int n = 0;
		foreach (Ped p in peds)
		{
			if ((Entity)(object)p == (Entity)null || ++n > 400)
			{
				continue;
			}
			int h = ((PoolObject)p).Handle;
			if (h == 0 || h == _player || !N.Exists(h) || N.IsDead(h) || !N.IsHuman(h))
			{
				continue;
			}
			if (Dist(N.Coords(h), me) > Cfg.BledOutHelperRadius)
			{
				continue;
			}
			bool member = false;
			try
			{
				member = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") is Func<int, bool> f && f(h);
			}
			catch
			{
			}
			if (member)
			{
				who = "one of your men";
				return h;
			}
			if (N.InCombatWith(h, _player) || N.Relationship(h, _player) >= 4)
			{
				continue;
			}
			who = "a passer-by";
			return h;
		}
		return 0;
	}

	private void BledOutFate0130(int now, DownData d)
	{
		string who;
		int helper = HelperNear0130(out who);
		if (helper != 0)
		{
			Log.Info("[BLEDOUT] fate: " + who + " (ped " + helper + ") found you -> doctor");
			Hint("Somebody's lifting you... " + Cap0130(who) + " got you to the doctor.");
			StartTransition(now, Kind.Doctor, "bled out (" + who + " carried you in)", 0);
			return;
		}
		WoundsInfo wi = QueryWounds();
		string raw = (wi != null && wi.Valid) ? (wi.Raw ?? "") : "";
		bool lethal = (wi != null && wi.Valid && wi.Blood <= 0.01f) || raw.Contains("Heart@") || raw.Contains("Aorta@");
		int roll = new Random(Environment.TickCount).Next(100);
		if (lethal || roll < Cfg.BledOutDiePct)
		{
			Log.Info("[BLEDOUT] fate: nobody came" + (lethal ? " and the wound was lethal" : (" (roll " + roll + " < " + Cfg.BledOutDiePct + ")")) + " -> you die");
			Hint("Nobody came.");
			StopPose(immediate: true);
			ReleaseDecider();
			_down = null;
			_st = St.Normal;
			_protectUntil = 0;
			_armed = false;
			_rearmAt = now + 60000;
			_bledKillAt0130 = now + 400;
			return;
		}
		Log.Info("[BLEDOUT] fate: nobody came (roll " + roll + ") -> you come to where you fell, bleeding stopped");
		WoundsCommand("stabilize");
		WoundsCommand("wake");
		ExitDown(now, "bled out alone: came to where you fell", grace: true);
		try
		{
			N.SetHealth(_player, Math.Max(1, Cfg.BledOutWakeHealth));
		}
		catch
		{
		}
		_armed = false;
		_weakUntil = now + Cfg.WeakSeconds * 2000;
		Hint("You come to where you fell, cold and grey. The bleeding's stopped, but you're in a very bad way. Walk, don't run.");
	}

	private void BledKillTick0130(int now)
	{
		if (_bledKillAt0130 == 0 || now < _bledKillAt0130)
		{
			return;
		}
		if (_weSetInvincible)
		{
			N.SetPlayerInvincible(on: false);
			N.SetInvincible(_player, on: false);
			_weSetInvincible = false;
		}
		_bledKillAt0130 = 0;
		try
		{
			N.SetHealth(_player, 0);
			Log.Info("[BLEDOUT] you died where you fell");
		}
		catch (Exception ex)
		{
			Log.Error("[BLEDOUT] kill: " + ex.Message);
		}
	}

	private static string Cap0130(string s)
	{
		return string.IsNullOrEmpty(s) ? s : (char.ToUpperInvariant(s[0]) + s.Substring(1));
	}
}

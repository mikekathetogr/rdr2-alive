using System;

namespace WoundsMod;

// 0.9.9.107 (Mike 12 Dec 21:12: "bleeding out should be like dying ... bleeding out id wake up hostage or on a doctors office.
// otherwise id die if nobody was around. or id wake up where i was shot but in very bad shape but not bleeding."):
// tonight both bleed-outs ran only in Wounds (faint, 90 s, wake up) and Downed never heard of them. Now a blood-loss faint
// reads as BodyState "bledout" to Downed 0.1.30, which decides your fate (robbed / prisoner / arrest by whoever is around;
// doctor if somebody friendly finds you; alone = die or come to where you fell). While Downed holds you:
//  - no 90 s "max time" wake from Wounds (Downed decides), but a real stop (bandage, crew, doctor) still brings you round;
//  - your blood is held at BloodFloor (3) so Wounds doesn't kill you on its own; dying is Downed's call;
//  - a bus "wake" now also ends the faint, and the screen fade-in is left to Downed while it moves you.
// Without Downed 0.1.30 (or Downed off) the faint works exactly as before. Log [FAINT2DOWNED].
// Kill switch: Wounds.ini [Faint] HandToDowned=false.
public sealed partial class WoundsScript
{
	private bool _f2dLogged099107;

	private bool DownedHolds099107()
	{
		try
		{
			return AppDomain.CurrentDomain.GetData("DownedMod.v1.IsDowned") is Func<bool> f && f();
		}
		catch
		{
			return false;
		}
	}

	private string DownedState099107()
	{
		try
		{
			return (AppDomain.CurrentDomain.GetData("DownedMod.v1.State") is Func<string> f) ? (f() ?? "") : "";
		}
		catch
		{
			return "";
		}
	}

	internal bool FaintHanded099107()
	{
		return Cfg.FaintHandToDowned099107 && _faintOn0994 && AppDomain.CurrentDomain.GetData("DownedMod.v1.IsDowned") is Func<bool>;
	}

	// called each faint tick before the wake checks; true = skip Wounds' own max-time wake
	private bool FaintHeldByDowned099107(Patient p)
	{
		if (!FaintHanded099107() || !DownedHolds099107())
		{
			_f2dLogged099107 = false;
			return false;
		}
		if (!_f2dLogged099107)
		{
			_f2dLogged099107 = true;
			Log.Info("[FAINT2DOWNED] Downed holds you (state " + DownedState099107() + ") - Wounds waits for its decision, blood held at 3%");
		}
		if (p != null && p.Blood < 3f)
		{
			p.Blood = 3f;
		}
		return true;
	}

	private bool FaintFadeLeftToDowned099107()
	{
		return Cfg.FaintHandToDowned099107 && DownedState099107().StartsWith("transition", StringComparison.Ordinal);
	}
}

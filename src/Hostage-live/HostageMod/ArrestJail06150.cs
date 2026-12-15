using System;
using RDR2;
using RDR2.Native;

namespace HostageMod;

// 0.6.150 (Mike 12 Dec 20:41: "i just surrendered and the law took everytig i had and then healed me fully is this itented?";
// his call 21:26: fine from your cash, jail time for the rest if you're broke, wounds stay):
// the arrest fallback took min(cash, bounty capped $5-$100) = all of his $3.96, left the $385 bounty standing, and the release
// called the Wounds full heal. Now:
//  - the fine is the same amount (your bounty, $5 min, $100 max); you pay what you can from cash;
//  - anything you couldn't pay is served in the cells: JailBaseHours (6) + 1 hour per JailDollarsPerHour ($10) short, max 24;
//    the clock moves on by that much and you walk out where you gave up;
//  - paid or served, the bounty is settled (cleared), like a vanilla jail stay;
//  - no free heal: your wounds stay as they were (vanilla arrest and fallback both).
// Log [ARRESTJAIL]. Kill switches: Hostage.ini [Surrender] ArrestJail=false (old fine), ArrestKeepsWounds=false (old heal).
public partial class HostageScript
{
	private bool ArrestFine06150(int now, int pl, int cash, int bounty)
	{
		if (!Cfg.ArrestJail06150)
		{
			return false;
		}
		int fine = Math.Max(Cfg.SurrenderFineMinCents, Math.Min(Cfg.SurrenderFineMaxCents, bounty));
		int paid = Math.Max(0, Math.Min(cash, fine));
		if (paid > 0)
		{
			try
			{
				Function.Call<bool>(5074369816927824506uL, new InputArgument[1] { paid });
			}
			catch
			{
			}
		}
		int shortC = fine - paid;
		int hours = 0;
		if (shortC > 0)
		{
			hours = Math.Min(24, Cfg.JailBaseHours06150 + (int)Math.Ceiling(shortC / (double)Math.Max(100, Cfg.JailDollarsPerHour06150 * 100)));
			try
			{
				CLOCK.ADD_TO_CLOCK_TIME(hours, 0, 0);
			}
			catch (Exception ex)
			{
				Log.Info("[ARRESTJAIL] clock: " + ex.Message);
			}
		}
		HostageScript.LawClear0159("arrest jail (bounty settled)", settleBounty: true);
		string money = "$" + paid / 100 + "." + (paid % 100).ToString("00");
		Log.Info("[ARRESTJAIL] cash=" + cash + " bounty=" + bounty + " fine=" + fine + " paid=" + paid + " short=" + shortC + " jail=" + hours + " h (bounty settled, wounds kept)");
		if (shortC > 0)
		{
			Hint("You paid " + money + " and couldn't cover the rest. " + hours + " hours in the cells, then they let you go. Your bounty's settled.");
		}
		else
		{
			Hint("The law fined you " + money + " and let you go. Your bounty's settled.");
		}
		Release(now, pl, (shortC > 0) ? "jailed" : "fined");
		return true;
	}

	private bool ArrestNoHeal06150(string why)
	{
		if (!Cfg.ArrestKeepsWounds06150)
		{
			return false;
		}
		why = why ?? "";
		return why == "fined" || why == "jailed" || why == "arrest over";
	}
}

using System;

namespace OutfitMod;

internal static class HealRules
{
	public enum Who
	{
		Gang,
		Captive,
		CapturedLaw,
		Neutral,
		FreeEnemy,
		FreeLaw
	}

	public const int ChoiceGang = 0;

	public const int ChoiceHostages = 1;

	public const int ChoiceEveryone = 2;

	public static int MaxHealers = 2;

	public static int RadiusM = 40;

	public static int ClearMs = 8000;

	public static int JobSec = 60;

	public static int RetryOkMs = 5000;

	public static int RetryFailMs = 120000;

	public static int ScanMs = 1500;

	public static bool[] Offered = new bool[3] { true, true, true };

	public static int Default = 1;

	public static Who Classify(bool ourMan, bool captive, bool lawman, bool hostile)
	{
		if (ourMan)
		{
			return Who.Gang;
		}
		if (captive)
		{
			if (!lawman)
			{
				return Who.Captive;
			}
			return Who.CapturedLaw;
		}
		if (lawman)
		{
			return Who.FreeLaw;
		}
		if (hostile)
		{
			return Who.FreeEnemy;
		}
		return Who.Neutral;
	}

	public static int Rank(Who w, int choice, bool includeLaw)
	{
		switch (w)
		{
		case Who.Gang:
			return 0;
		case Who.Captive:
			if (choice < 1)
			{
				return -1;
			}
			return 10;
		case Who.CapturedLaw:
			if (!(choice >= 1 && includeLaw))
			{
				return -1;
			}
			return 11;
		case Who.Neutral:
			if (choice != 2)
			{
				return -1;
			}
			return 20;
		default:
			return -1;
		}
	}

	public static string Skip(Who w, int choice, bool includeLaw)
	{
		if (Rank(w, choice, includeLaw) >= 0)
		{
			return null;
		}
		switch (w)
		{
		case Who.FreeEnemy:
			return "free enemy - capture him first";
		case Who.FreeLaw:
			return "free lawman - capture him first";
		case Who.CapturedLaw:
			if (!includeLaw)
			{
				return "captured lawman (IncludeLaw=false)";
			}
			return "the choice is my gang";
		case Who.Captive:
			return "the choice is my gang";
		case Who.Neutral:
			return "neutral - only on everyone wounded";
		default:
			return "no";
		}
	}

	public static int Compare(int rankA, float sevA, float distA, int rankB, float sevB, float distB)
	{
		if (rankA != rankB)
		{
			return rankA.CompareTo(rankB);
		}
		if (Math.Abs(sevA - sevB) > 0.001f)
		{
			return sevB.CompareTo(sevA);
		}
		return distA.CompareTo(distB);
	}

	public static bool MayHeal(bool youFighting, bool riderFighting, int armedHostilesNear, int quietMs)
	{
		if (!youFighting && !riderFighting && armedHostilesNear == 0)
		{
			return quietMs >= ClearMs;
		}
		return false;
	}

	public static string HealerBlock(bool alive, bool downed, bool inCombat, bool posted, bool busyJob, bool medicBusy, bool isPatient, float distM)
	{
		if (!alive)
		{
			return "dead";
		}
		if (downed)
		{
			return "down";
		}
		if (inCombat)
		{
			return "in a fight";
		}
		if (posted)
		{
			return "posted";
		}
		if (busyJob)
		{
			return "busy";
		}
		if (medicBusy)
		{
			return "camp medic job";
		}
		if (isPatient)
		{
			return "he is the patient";
		}
		if (distM > (float)RadiusM)
		{
			return "too far";
		}
		return null;
	}

	public static bool IsOurMan(bool posse, bool campMan, bool homebound, bool memberPed, bool sentHomeCrewHeal)
	{
		if (!(posse || campMan || memberPed))
		{
			return sentHomeCrewHeal && homebound;
		}
		return true;
	}

	public static bool MayTreatDowned(bool sentHomeCrewHeal, bool ourMan, bool alive)
	{
		return MayTreatDowned(sentHomeCrewHeal, ourMan, captive: false, captiveBleed: false, alive);
	}

	public static bool MayTreatDowned(bool sentHomeCrewHeal, bool ourMan, bool captive, bool captiveBleed, bool alive)
	{
		return CaptiveBleed.MayTreatDowned(sentHomeCrewHeal, ourMan, captive, captiveBleed, alive);
	}

	public static string PatientSkip(bool exists, bool dead, bool handsOff, bool attached, bool mounted, bool ourMan, bool sentHomeCrewHeal)
	{
		return PatientSkip(exists, dead, handsOff, attached, mounted, ourMan, sentHomeCrewHeal, captive: false, captiveBleed: false);
	}

	public static string PatientSkip(bool exists, bool dead, bool handsOff, bool attached, bool mounted, bool ourMan, bool sentHomeCrewHeal, bool captive, bool captiveBleed)
	{
		if (!exists || dead)
		{
			return "gone";
		}
		if (attached)
		{
			return "carried";
		}
		if (mounted)
		{
			return "mounted";
		}
		if (handsOff && !MayTreatDowned(sentHomeCrewHeal, ourMan, captive, captiveBleed, !dead))
		{
			return "hands-off";
		}
		return null;
	}

	public static bool CampPatient(bool isPlayer, bool posse, bool captive, bool homebound, bool sentHomeCrewHeal)
	{
		if (!(isPlayer || posse || captive))
		{
			return sentHomeCrewHeal && homebound;
		}
		return true;
	}

	public static int Clamp(int c)
	{
		if (c >= 0 && c <= 2 && Offered[c])
		{
			return c;
		}
		if (Default >= 0 && Default <= 2 && Offered[Default])
		{
			return Default;
		}
		for (int i = 0; i < 3; i++)
		{
			if (Offered[i])
			{
				return i;
			}
		}
		return 0;
	}

	public static int Next(int c)
	{
		c = Clamp(c);
		for (int i = 1; i <= 3; i++)
		{
			int j = (c + i) % 3;
			if (Offered[j])
			{
				return j;
			}
		}
		return c;
	}

	public static int FromSave(int saved)
	{
		return Clamp((saved >= 1 && saved <= 3) ? (saved - 1) : Default);
	}

	public static int ToSave(int c)
	{
		return Clamp(c) + 1;
	}

	public static string RowLabel(int c)
	{
		return c switch
		{
			2 => "Heal wounded: everyone wounded", 
			0 => "Heal wounded: my gang", 
			_ => "Heal wounded: take hostages and heal them", 
		};
	}

	public static string RowAck(int c)
	{
		return c switch
		{
			2 => "Anyone hurt gets seen to - once it's quiet.", 
			0 => "We look after our own.", 
			_ => "We patch up our own, then the prisoners.", 
		};
	}

	public static string Token(int c)
	{
		return c switch
		{
			2 => "everyone", 
			0 => "gang", 
			_ => "gang_and_captives", 
		};
	}

	public static string Say(int c)
	{
		return c switch
		{
			2 => "Heal wounded: everyone wounded - your men first, then captives, then hurt bystanders. Free enemies never: capture them first.", 
			0 => "Heal wounded: my gang - after a fight your riders patch up your own men only.", 
			_ => "Heal wounded: take hostages and heal them - your men first, then your captives. Free enemies never: capture them first.", 
		};
	}
}

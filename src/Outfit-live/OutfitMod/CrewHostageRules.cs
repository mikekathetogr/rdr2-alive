using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class CrewHostageRules
{
	public const int ModeKillAll = 0;

	public const int ModeTake = 1;

	public const int ModeTargets = 2;

	public const int PrioHostages = 0;

	public const int PrioTargets = 1;

	public const int PrioKillAll = 2;

	public const int PrioAnyMeans = 3;

	public static int Migrate(int p, bool crewKillAllFlag = false)
	{
		if (!(p == 2 || crewKillAllFlag))
		{
			return p;
		}
		return 0;
	}

	public static int Clamp(int p, bool killAllOption, bool anyMeansOption = false)
	{
		p = Migrate(p);
		if (p != 1)
		{
			if (!(p == 3 && anyMeansOption))
			{
				return 0;
			}
			return 3;
		}
		return 1;
	}

	public static int Next(int p, bool killAllOption, bool anyMeansOption = false)
	{
		switch (Clamp(p, killAllOption: false, anyMeansOption))
		{
		case 0:
			if (!anyMeansOption)
			{
				return 1;
			}
			return 3;
		case 3:
			return 1;
		default:
			return 0;
		}
	}

	public static int BusModeOf(int p)
	{
		if (Migrate(p) != 1)
		{
			return 1;
		}
		return 2;
	}

	public static bool CrewClaims(int p)
	{
		p = Migrate(p);
		if (p != 0)
		{
			return p == 3;
		}
		return true;
	}

	public static bool ArrestsPaused(int p, bool targetsArrest)
	{
		if (Migrate(p) == 1)
		{
			return !targetsArrest;
		}
		return false;
	}

	public static string ModeName(int p)
	{
		if (Roe.Enabled)
		{
			return Roe.ModeName(p);
		}
		p = Migrate(p);
		return p switch
		{
			1 => "Prioritize targets", 
			3 => "Take hostages by any means necessary", 
			_ => "Take hostages", 
		};
	}

	public static string RowLabel(int p)
	{
		if (!Roe.Enabled)
		{
			return "Current: " + ModeName(p);
		}
		return Roe.CurrentLabel(p);
	}

	public static string RowAck(int p)
	{
		if (Roe.Enabled)
		{
			return Roe.Ack(p);
		}
		p = Migrate(p);
		return p switch
		{
			1 => "Prioritize targets - leave the ones who gave up.", 
			3 => "Take hostages by any means necessary - go tie the ones who give up.", 
			_ => "Take hostages - guns on the ones who give up.", 
		};
	}

	public static string Token(int p)
	{
		p = Migrate(p);
		return p switch
		{
			1 => "prioritize_targets", 
			3 => "any_means", 
			_ => "prioritize_hostages", 
		};
	}

	public static string PrioSay(int p)
	{
		if (Roe.Enabled)
		{
			return Roe.Ack(p);
		}
		p = Migrate(p);
		return p switch
		{
			1 => "Prioritize targets: when a man gives up your men hold fire on him and turn to the next enemy - nobody covers or ties him.", 
			3 => "Take hostages by any means necessary: your men ignore other enemies and go hogtie the man who has his hands up.", 
			_ => "Take hostages: your men keep their guns on men who give up, tie them and patch them up.", 
		};
	}

	public static int BusMode(bool killAll)
	{
		return 1;
	}

	public static string ToggleSay(bool killAllNow)
	{
		return "Take hostages: a man whose nerve breaks near your men gives up - they tie him and patch him up.";
	}

	public static string Refuse(bool enabled, bool killAll, bool mission)
	{
		if (!enabled)
		{
			return "off ([CrewHostages] Enabled=false)";
		}
		if (mission)
		{
			return "mission";
		}
		return null;
	}

	public static string RiderBlock(bool alive, bool downed, bool posted, bool busyJob, bool medicBusy, float distM, float maxM)
	{
		if (!alive)
		{
			return "dead";
		}
		if (downed)
		{
			return "down";
		}
		if (posted)
		{
			return "posted";
		}
		if (busyJob)
		{
			return "on a job";
		}
		if (medicBusy)
		{
			return "busy treating";
		}
		if (distM > maxM)
		{
			return "too far";
		}
		return null;
	}

	public static string JobEnd(bool captiveExists, bool captiveDead, bool captiveHandsOff, bool captiveHogtied, bool captiveCarried, bool crewAlive, bool crewDowned, bool recalled, bool mission, bool playerDead, int elapsedMs, int limitMs)
	{
		if (!captiveExists || captiveDead)
		{
			return "he is gone";
		}
		if (playerDead)
		{
			return "you died";
		}
		if (mission)
		{
			return "mission";
		}
		if (!crewAlive)
		{
			return "your man is dead";
		}
		if (crewDowned)
		{
			return "your man is down";
		}
		if (recalled)
		{
			return "you gave him another order";
		}
		if (captiveHandsOff)
		{
			return "he is down (Wounds owns him)";
		}
		if (captiveHogtied)
		{
			return "he is hogtied";
		}
		if (captiveCarried)
		{
			return "he is carried";
		}
		if (elapsedMs > limitMs)
		{
			return "took too long";
		}
		return null;
	}

	public static bool MayTouchCrew(bool crewAlive, bool crewDowned)
	{
		if (crewAlive)
		{
			return !crewDowned;
		}
		return false;
	}

	public static string FieldTreatment(IList<string> needed, IList<string> order)
	{
		if (needed == null || order == null)
		{
			return null;
		}
		foreach (string i in order)
		{
			foreach (string j in needed)
			{
				if (string.Equals(i, j, StringComparison.OrdinalIgnoreCase))
				{
					return i;
				}
			}
		}
		return null;
	}

	public static float FieldSkill(int medic, float cap)
	{
		float sk = Math.Min((float)medic / 100f, cap);
		if (!(sk < 0f))
		{
			if (!(sk > 1f))
			{
				return sk;
			}
			return 1f;
		}
		return 0f;
	}

	public static int CrewFromDetail(string d)
	{
		if (string.IsNullOrEmpty(d) || !d.StartsWith("crew:", StringComparison.Ordinal))
		{
			return 0;
		}
		if (!int.TryParse(d.Substring(5), out var c))
		{
			return 0;
		}
		return c;
	}
}

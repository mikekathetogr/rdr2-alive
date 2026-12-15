using System.Globalization;

namespace OutfitMod;

internal static class DeathReactRules
{
	public const float DefaultRangeM = 20f;

	public const float DefaultCampM = 60f;

	public const int DefaultMournMs = 8000;

	public const string LogTag = "[DEATHREACT]";

	public const string NoteLine = " is dead. Bury him: hold G at his body, or at camp from the F2 list.";

	public static bool AtCamp(bool campSet, float distToCampM, float campM)
	{
		if (campSet)
		{
			return distToCampM <= campM;
		}
		return false;
	}

	public static bool InRange(float distToBodyM, float rangeM)
	{
		return distToBodyM <= rangeM;
	}

	public static string BusyWhy(bool exists, bool alive, bool down, bool inCombat, bool healJob, bool escortJob, bool cprJob, bool medicJob, bool arrestJob)
	{
		if (!exists || !alive)
		{
			return "gone";
		}
		if (down)
		{
			return "down";
		}
		if (inCombat)
		{
			return "in a fight";
		}
		if (healJob)
		{
			return "heal";
		}
		if (escortJob)
		{
			return "escort";
		}
		if (cprJob)
		{
			return "cpr";
		}
		if (medicJob)
		{
			return "medic";
		}
		if (arrestJob)
		{
			return "arrest";
		}
		return null;
	}

	public static bool MayLook(bool enabled, string busy)
	{
		if (enabled)
		{
			return busy == null;
		}
		return false;
	}

	public static bool MayMourn(bool mayLook, bool idleInCamp)
	{
		return mayLook && idleInCamp;
	}

	public static string FuneralSkip(bool enabled, bool funeralsOn, string id, bool hasUnburiedForId, bool hasUnburiedForBody)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!funeralsOn)
		{
			return "funerals-off";
		}
		if (string.IsNullOrEmpty(id))
		{
			return "no-id";
		}
		if (hasUnburiedForId || hasUnburiedForBody)
		{
			return "exists";
		}
		return null;
	}

	public static string FuneralId(string memberId, int ped, bool buriedForId)
	{
		string id = (string.IsNullOrEmpty(memberId) ? ("dead-" + ped) : memberId);
		if (!buriedForId)
		{
			return id;
		}
		return id + "-" + ped;
	}

	public static string LogLine(string name, int ped, bool atCamp, float toCampM, string funeral, int nearby, int looked, int mourned, string skipped)
	{
		string s = "[DEATHREACT] " + (name ?? "Your man") + " ped=" + ped + (atCamp ? " at-camp " : " not-at-camp ") + toCampM.ToString("0", CultureInfo.InvariantCulture) + "m funeral=" + (funeral ?? "no") + " nearby=" + nearby + " look=" + looked + " mourn=" + mourned + " speech=note";
		if (!string.IsNullOrEmpty(skipped))
		{
			s = s + " skipped=" + skipped;
		}
		return s;
	}
}

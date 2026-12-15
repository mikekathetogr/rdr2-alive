using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class JobDrop
{
	public const int ConfirmMs = 8000;

	public const string DropLabel = "Drop this job";

	public const string LogTag = "[JOBDROP]";

	public static string ShortName(string qType, string kind, string asker)
	{
		string typ = First(qType) ?? First(kind) ?? "job";
		if (typ.Length > 0)
		{
			typ = char.ToLowerInvariant(typ[0]) + typ.Substring(1);
		}
		if (string.IsNullOrWhiteSpace(asker))
		{
			return typ;
		}
		return typ + " for " + asker.Trim();
	}

	public static string Title(string qType, string qTmpl, string kind, string asker, string target)
	{
		string head = ((!string.IsNullOrWhiteSpace(qType) && !string.IsNullOrWhiteSpace(qTmpl)) ? (qType.Trim() + "/" + qTmpl.Trim()) : ((!string.IsNullOrWhiteSpace(qType)) ? qType.Trim() : (string.IsNullOrWhiteSpace(kind) ? "Job" : kind.Trim())));
		if (!string.IsNullOrWhiteSpace(asker))
		{
			return head + " for " + asker.Trim();
		}
		if (!string.IsNullOrWhiteSpace(target))
		{
			return head + " - " + target.Trim();
		}
		return head;
	}

	public static string TimeLeft(long nowMin, long expiresMin)
	{
		if (expiresMin <= 0)
		{
			return null;
		}
		long left = expiresMin - nowMin;
		if (left <= 0)
		{
			return "expired";
		}
		if (left >= 60)
		{
			return "expires in " + left / 60 + " h";
		}
		return "expires in " + left + " min";
	}

	public static string Detail(float distM, int pay, string timeLeft)
	{
		List<string> parts = new List<string>();
		if (distM > 0.5f)
		{
			parts.Add((int)Math.Round(distM) + " m");
		}
		if (pay > 0)
		{
			parts.Add("$" + pay);
		}
		if (!string.IsNullOrWhiteSpace(timeLeft))
		{
			parts.Add(timeLeft);
		}
		return string.Join(", ", parts);
	}

	public static string ConfirmLabel(bool armed, string shortName)
	{
		if (!armed)
		{
			return "Drop this job";
		}
		if (string.IsNullOrWhiteSpace(shortName))
		{
			return "Confirm: drop this job";
		}
		return "Confirm: drop the " + shortName;
	}

	public static bool ConfirmReady(string armedId, int armedAt, int now, string id)
	{
		if (string.IsNullOrEmpty(armedId) || armedId != id)
		{
			return false;
		}
		int dt = now - armedAt;
		if (dt >= 0)
		{
			return dt <= 8000;
		}
		return false;
	}

	public static string LogLine(string id, string kind, string asker, string shortName, int loss)
	{
		return "[JOBDROP] " + (kind ?? "job") + " " + id + " for " + asker + " (" + shortName + ") dropped by you" + ((loss > 0) ? (", respect -" + loss) : ", no respect change");
	}

	private static string First(string s)
	{
		if (!string.IsNullOrWhiteSpace(s))
		{
			return s.Trim();
		}
		return null;
	}
}

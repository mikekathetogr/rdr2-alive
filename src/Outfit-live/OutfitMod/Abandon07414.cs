using System;

namespace OutfitMod;

internal static class Abandon07414
{
	public static bool Enabled = true;

	public static int LoyaltyLoss = 5;

	public const int ConfirmMs = 5000;

	public const string KeyAbandon = "ab07414:";

	public const string KeyGoBack = "gb07414:";

	public static bool Hidden(bool enabled, string state, bool abandoned)
	{
		if (enabled && abandoned)
		{
			return state == "held";
		}
		return false;
	}

	public static bool ShowsAbandon(bool enabled, string state, bool abandoned)
	{
		if (enabled && state == "held")
		{
			return !abandoned;
		}
		return false;
	}

	public static bool ShowsGoBack(bool enabled, string state, bool abandoned)
	{
		return enabled && state == "held" && abandoned;
	}

	public static bool Exempt(string key)
	{
		if (key != null)
		{
			if (!key.StartsWith("ab07414:", StringComparison.Ordinal))
			{
				return key.StartsWith("gb07414:", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	public static bool Armed(int armedAt, int now)
	{
		if (armedAt != 0 && now - armedAt >= 0)
		{
			return now - armedAt < 5000;
		}
		return false;
	}

	public static string AbandonLabel(bool armed, string name)
	{
		if (!armed)
		{
			return "Call off the rescue (leave " + (name ?? "him") + ")";
		}
		return "Press Enter again: leave " + (name ?? "him") + " to them";
	}

	public static string GoBackLabel(string name)
	{
		return "Go back for " + (name ?? "him");
	}

	public static string AbandonDetail(string gang)
	{
		return "nobody rides for him; the " + (string.IsNullOrEmpty(gang) ? "gang" : gang) + " keep him";
	}

	public static string GoBackDetail()
	{
		return "his camp goes back on your map";
	}

	public static bool LosesLoyalty(string state)
	{
		if (state != null && state != "dead")
		{
			return state != "gone";
		}
		return false;
	}

	public static int LoyaltyAfter(int loyalty, int loss)
	{
		return Math.Max(5, Math.Min(100, loyalty - Math.Max(0, loss)));
	}

	public static string SayAbandon(string name, bool crewSaw)
	{
		return "You call off the rescue. Nobody rides for " + (name ?? "him") + "." + (crewSaw ? " Word gets round the crew, and they don't like it." : "");
	}

	public static string SayGoBack(string name)
	{
		return "You go back for " + (name ?? "him") + ". His camp is on your map again.";
	}

	public static string CfgLine()
	{
		return "[RESCUE] cfg [Rescue] AbandonEnabled=" + Enabled + " AbandonLoyalty=" + LoyaltyLoss + (Enabled ? " (Call off the rescue / Go back rows on a held man's page)" : " (= 0.7.413: no call-off rows, a saved flag is ignored)");
	}
}

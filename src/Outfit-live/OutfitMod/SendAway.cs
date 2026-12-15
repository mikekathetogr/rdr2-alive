using System;

namespace OutfitMod;

internal static class SendAway
{
	public static string Block(bool enabled, SendAwayView v)
	{
		if (!enabled)
		{
			return "off";
		}
		if (v == null || !v.Exists || !v.Alive)
		{
			return "gone";
		}
		if (v.WoundsDown)
		{
			return "he's down";
		}
		if (v.Mission)
		{
			return "story mission";
		}
		if (v.SelfHealing)
		{
			return "patching himself up";
		}
		if (v.Arresting)
		{
			return "holding a man for you";
		}
		return null;
	}

	public static int Grudge(int like, int loyalty, int daysRidden, double baseG = 35.0, double likeCoef = 0.6, double perDay = 1.0, double dayCap = 20.0)
	{
		int i = ((like >= 0) ? Math.Min(100, like) : Math.Max(0, Math.Min(100, loyalty)));
		double g = baseG + (double)(50 - i) * likeCoef + Math.Min(Math.Max(0.0, dayCap), (double)Math.Max(0, daysRidden) * Math.Max(0.0, perDay));
		return (int)Math.Max(0.0, Math.Min(100.0, Math.Round(g, MidpointRounding.AwayFromZero)));
	}

	public static bool Salty(int grudge, int threshold)
	{
		return grudge >= threshold;
	}

	public static SendAwayPress Press(string armedId, int armedAt, string id, int now, int windowMs)
	{
		if (string.IsNullOrEmpty(id))
		{
			return SendAwayPress.None;
		}
		if (armedId == id && now - armedAt >= 0 && now - armedAt <= windowMs)
		{
			return SendAwayPress.Confirmed;
		}
		return SendAwayPress.Armed;
	}

	public static bool StillArmed(string armedId, int armedAt, string id, int now, int windowMs)
	{
		if (!string.IsNullOrEmpty(id) && armedId == id && now - armedAt >= 0)
		{
			return now - armedAt <= windowMs;
		}
		return false;
	}

	public static string Label(string name, bool armed)
	{
		if (!armed)
		{
			return "Send away for good";
		}
		return "Confirm: send " + (name ?? "him") + " away for good";
	}

	public static string Say(string name, bool salty)
	{
		return (string.IsNullOrEmpty(name) ? "He" : name) + (salty ? " spits in the dirt and rides off. He won't forget this." : " nods and rides off. No hard feelings.");
	}

	public static string BusLine(string id, string nemId, string acqId, string name, int grudge, bool salty, long sentMin)
	{
		return Clean(id) + "|" + Clean(nemId) + "|" + Clean(acqId) + "|" + Clean(name) + "|" + grudge + "|" + (salty ? 1 : 0) + "|" + sentMin;
	}

	private static string Clean(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Replace("|", "/").Replace("\n", " ");
		}
		return "";
	}
}

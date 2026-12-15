using System;

namespace OutfitMod;

public static class FavorsCrew
{
	public enum After
	{
		Wait,
		Settled,
		GoneHome
	}

	public const string Prefix = "fvm:";

	public static bool IsExt(string favourId)
	{
		return favourId?.StartsWith("fvm:", StringComparison.Ordinal) ?? false;
	}

	public static string ExtId(string favourId)
	{
		if (!IsExt(favourId))
		{
			return null;
		}
		return favourId.Substring("fvm:".Length);
	}

	public static bool Parse(string reply, out string[] parts)
	{
		if (string.IsNullOrEmpty(reply))
		{
			parts = new string[2] { "no", "no reply from Favors" };
			return false;
		}
		parts = reply.Split('|');
		if (parts.Length < 2)
		{
			parts = new string[2] { "no", reply };
			return false;
		}
		return parts[0] == "ok";
	}

	public static After AfterResolve(bool busFound, string reply, long gameMin, long etaMin)
	{
		if (!busFound)
		{
			if (gameMin < etaMin + 1440)
			{
				return After.Wait;
			}
			return After.GoneHome;
		}
		if (!Parse(reply, out var _))
		{
			return After.GoneHome;
		}
		return After.Settled;
	}

	public static string Label(bool armed, string names)
	{
		if (!armed)
		{
			return "[ Send men on it ]";
		}
		return "[ Enter again: send " + names + " ]";
	}
}

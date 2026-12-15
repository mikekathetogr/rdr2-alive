using System;

namespace HostageMod;

public static class TestRiderRules
{
	public const string IdPrefix = "tb-sim-";

	public static readonly string[] KnownNames = new string[7] { "Test rider", "Test healer", "Test wounded rider", "Test carrier", "Test carrier 2", "Test helper", "Test patient" };

	public static bool IsTestRider(string memberId, string name)
	{
		if (!string.IsNullOrEmpty(memberId) && memberId.StartsWith("tb-sim-", StringComparison.Ordinal))
		{
			return true;
		}
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		for (int i = 0; i < KnownNames.Length; i++)
		{
			if (string.Equals(name, KnownNames[i], StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CountsAsCrew(bool exclude, bool isTestRider)
	{
		if (exclude)
		{
			return !isTestRider;
		}
		return true;
	}

	public static bool CountsAsAlly(bool exclude, bool isTestRider)
	{
		if (exclude)
		{
			return !isTestRider;
		}
		return true;
	}
}

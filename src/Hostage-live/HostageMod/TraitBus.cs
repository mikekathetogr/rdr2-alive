using System;

namespace HostageMod;

internal static class TraitBus
{
	public const string Key = "HostageMod.v1.Trait";

	public const string VersionKey = "HostageMod.v1.Trait.Version";

	private static HoldUp _hu;

	private static bool _reg;

	public static string Text(string kind)
	{
		switch (kind)
		{
		case "stubborn":
		case "coward":
		case "normal":
			return kind;
		default:
			return "";
		}
	}

	internal static string Of(int ped)
	{
		try
		{
			return (ped == 0 || _hu == null) ? "" : Text(_hu.PersonalityKindOf(ped));
		}
		catch
		{
			return "";
		}
	}

	internal static void Register(HoldUp hu)
	{
		_hu = hu;
		if (_reg)
		{
			return;
		}
		_reg = true;
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.Trait", new Func<int, string>(Of));
			AppDomain.CurrentDomain.SetData("HostageMod.v1.Trait.Version", "hostage-trait 1.0 (0.6.123)");
		}
		catch
		{
		}
	}
}

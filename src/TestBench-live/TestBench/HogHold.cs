namespace TestBench;

public static class HogHold
{
	public static bool Enabled = true;

	public const int AimMs = 120000;

	public static bool HoldsFire(bool enabled, string kind)
	{
		if (enabled)
		{
			return kind == "hogonly";
		}
		return false;
	}

	public static string Note(string who)
	{
		return who + " holds his gun on him and does NOT fire until he puts his hands up; then your man hogties him.";
	}

	public static string Released(string who)
	{
		return who + " is released to Outfit now (he surrendered): crew hogtie.";
	}
}

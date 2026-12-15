namespace WoundsMod;

internal static class NotHurtRule
{
	public static bool Enabled = true;

	public const string Text = "He's not hurt.";

	public static bool Say(bool on, int ped, int player, bool exists, bool dead, bool qualifies, float dist, float range)
	{
		if (on && ped != 0 && ped != player && exists && !dead && !qualifies && dist >= 0f)
		{
			return dist <= range;
		}
		return false;
	}
}

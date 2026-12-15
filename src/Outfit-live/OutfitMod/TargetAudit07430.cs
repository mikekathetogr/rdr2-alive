namespace OutfitMod;

internal static class TargetAudit07430
{
	public static bool Enabled = true;

	public static bool SpareHim(bool enabled, bool invalidCrewTarget)
	{
		return enabled && invalidCrewTarget;
	}
}

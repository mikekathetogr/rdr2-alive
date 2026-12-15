namespace WoundsMod;

internal sealed class FallTuning
{
	public bool Enabled = true;

	public bool Npcs = true;

	public float MinSpeed = 5.5f;

	public float RefSpeed = 12f;

	public float HorizWeight = 0.35f;

	public float FractureBase = 0.05f;

	public float FractureK = 0.75f;

	public float FractureMax = 0.95f;

	public float ConcussBase = 0.35f;

	public float ConcussK = 0.6f;

	public float SpineMinIndex = 1f;

	public float SpineK = 0.25f;

	public float SpineMax = 0.5f;

	public float NpcRadiusM = 40f;

	public int MaxNpcs = 12;

	public float TeleportSpeed = 45f;
}

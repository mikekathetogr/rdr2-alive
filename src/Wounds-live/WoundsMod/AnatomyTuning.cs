namespace WoundsMod;

public sealed class AnatomyTuning
{
	public float Scale = 1f;

	public float MaxImpactDistance = 0.35f;

	public float BulletPenetration = 0.45f;

	public float MeleePenetration = 0.12f;

	public float ArteryRadius = 0.009f;

	public float AortaRadius = 0.014f;

	public float VenaCavaRadius = 0.012f;

	public float SvcRadius = 0.01f;

	public float CarotidRadius = 0.006f;

	public float JugularRadius = 0.008f;

	public float BrachialRadius = 0.006f;

	public float FemoralArteryRadius = 0.009f;

	public float FemurRadius = 0.02f;

	public float HumerusRadius = 0.017f;

	public float ShinRadius = 0.017f;

	public float ForearmBoneRadius = 0.015f;

	public float HandFootBoneRadius = 0.025f;

	public float SpineRadius = 0.03f;

	public float EstimatedPenetration = 0.07f;

	public AnatomyTuning Clone()
	{
		return (AnatomyTuning)MemberwiseClone();
	}
}

namespace WoundsMod;

public sealed class WoundRule
{
	public float BleedPerSec;

	public float BandageMult;

	public float StabilizeMult = 1f;

	public float DeathSeconds;

	public float DeathGameHours;

	public bool CanTourniquet;

	public bool CanBandage = true;

	public bool CanSeal;

	public bool Infects = true;

	public WoundRule Copy()
	{
		return (WoundRule)MemberwiseClone();
	}

	public WoundRule(float bleed)
	{
		BleedPerSec = bleed;
	}
}

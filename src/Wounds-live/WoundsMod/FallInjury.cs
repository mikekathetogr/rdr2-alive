namespace WoundsMod;

internal sealed class FallInjury
{
	public WoundType Type;

	public BodyPart Part;

	public string Bone = "";

	public float Severity = 1f;

	public string Label = "";

	public override string ToString()
	{
		return Label;
	}
}

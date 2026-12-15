namespace WoundsMod;

public sealed class TriageWound
{
	public Wound W;

	public string Location;

	public string Severity;

	public string Bleeding;

	public string Status;

	public override string ToString()
	{
		return W.Label + "  " + Severity + ", bleeding " + Bleeding + ((Status.Length > 0) ? (", " + Status) : "");
	}
}

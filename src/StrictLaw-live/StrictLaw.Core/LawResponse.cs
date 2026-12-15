namespace StrictLaw.Core;

internal sealed class LawResponse
{
	public string Town = "";

	public string Outcome = "none";

	public string Text = "";

	public string Trace = "";

	public int Lawmen;

	public int Engaged;

	public int Courage;

	public bool Posse;

	public string Summary()
	{
		return Outcome + " " + Town + ": " + Text + ((Trace.Length > 0) ? (" | " + Trace) : "");
	}
}

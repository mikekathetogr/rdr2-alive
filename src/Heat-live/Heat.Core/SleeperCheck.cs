namespace Heat.Core;

internal sealed class SleeperCheck
{
	public string Outcome = "none";

	public Sleeper Sleeper;

	public int Roll = -1;

	public int StrikeChance;

	public int Squad;

	public int Grudge;

	public int Tension;

	public string Trace = "";

	public string Text = "";

	public string Summary()
	{
		return Outcome + ((Sleeper != null) ? (" " + Sleeper.Id) : "") + ": " + Text + ((Trace.Length > 0) ? (" | " + Trace) : "");
	}
}

namespace Heat.Core;

internal sealed class Sleeper
{
	public string Id;

	public string Gang;

	public string Town;

	public string Cover;

	public int CreatedDay;

	public int Attempts;

	public string State = "hidden";

	public bool Hidden => State == "hidden";
}

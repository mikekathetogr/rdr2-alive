namespace StrictLaw.Core;

internal sealed class Character
{
	public string Id;

	public string Name;

	public int Generation = 1;

	public string State = "alive";

	public string Cause = "";

	public string Succession = "";

	public int JailedUntilDay = -1;

	public int DiedDay = -1;

	public int Deaths;

	public int BornDay = 1;

	public string JailTown = "";

	public string DiedTown = "";

	public bool Alive => State == "alive";

	public bool Permadead => State == "permadead";
}

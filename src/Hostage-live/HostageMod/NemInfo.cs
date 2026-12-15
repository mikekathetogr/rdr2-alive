namespace HostageMod;

internal sealed class NemInfo
{
	public string Source = "none";

	public string Name;

	public string Temper;

	public int Fear = -1;

	public int Bravery = -1;

	public int Anger = -1;

	public int Hate = -1;

	public int Grudge = -1;

	public int Aggression = -1;

	public float MotFear = -1f;

	public float MotAnger = -1f;

	public float MotBrave = -1f;

	public bool MindsApplied;

	public bool HasData => Source != "none";
}

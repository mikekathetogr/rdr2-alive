namespace StrictLaw.Core;

internal sealed class TraceEntry
{
	public int Day;

	public string Cat;

	public string Text;

	public string Line()
	{
		return "d" + Inv.S(Day) + " " + Cat + " " + Text;
	}
}

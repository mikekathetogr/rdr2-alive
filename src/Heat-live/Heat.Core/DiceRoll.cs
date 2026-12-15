namespace Heat.Core;

internal sealed class DiceRoll
{
	public int Day;

	public string Kind;

	public string Subject;

	public string Trace;

	public string Line()
	{
		return "d" + Day + " " + Kind + " " + Subject + ": " + Trace;
	}
}

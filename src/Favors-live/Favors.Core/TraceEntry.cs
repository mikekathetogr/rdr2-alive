namespace Favors.Core;

internal sealed class TraceEntry
{
	public int Day;

	public string Kind;

	public string Text;

	public string Line()
	{
		return "Day " + Day + " [" + Kind + "] " + Text;
	}
}

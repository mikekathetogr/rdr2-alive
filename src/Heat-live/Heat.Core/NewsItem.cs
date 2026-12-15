namespace Heat.Core;

internal sealed class NewsItem
{
	public string Id;

	public string Kind;

	public string Text;

	public string Gang = "";

	public string Place = "";

	public string Target = "";

	public float RX;

	public float RY;

	public bool RSet;

	public int Day;

	public int Deadline = -1;

	public string State = "open";

	public string Line()
	{
		return Id + " d" + Day + " " + Kind + ((Deadline >= 0) ? (" (until day " + Deadline + ")") : "") + " [" + State + "] " + Text;
	}
}

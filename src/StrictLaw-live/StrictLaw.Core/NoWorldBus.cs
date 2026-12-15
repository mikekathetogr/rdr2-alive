namespace StrictLaw.Core;

internal sealed class NoWorldBus : IWorldBus
{
	public bool Available => false;

	public int Day()
	{
		return 0;
	}

	public void Note(string place, string cat, string text)
	{
	}
}

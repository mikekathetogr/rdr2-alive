namespace Heat.Core;

internal sealed class NoIntelBus : IIntelBus
{
	public bool Available => false;

	public string Query(string what, string arg)
	{
		return null;
	}

	public string AddClue(string targetId, int tier, string source, string text, bool isLie)
	{
		return "Intel not loaded";
	}
}

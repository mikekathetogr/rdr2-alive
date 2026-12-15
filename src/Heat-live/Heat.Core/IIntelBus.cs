namespace Heat.Core;

internal interface IIntelBus
{
	bool Available { get; }

	string Query(string what, string arg);

	string AddClue(string targetId, int tier, string source, string text, bool isLie);
}

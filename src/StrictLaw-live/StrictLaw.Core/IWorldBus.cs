namespace StrictLaw.Core;

internal interface IWorldBus
{
	bool Available { get; }

	int Day();

	void Note(string place, string cat, string text);
}

namespace Favors.Core;

internal interface IWorldBus
{
	bool Available { get; }

	WorldSnap Snapshot(string town);

	string AddInfluence(InfluenceDelta d, string source);

	void Note(string place, string cat, string text);
}

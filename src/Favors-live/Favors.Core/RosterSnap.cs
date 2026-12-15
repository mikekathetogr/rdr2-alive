using System.Collections.Generic;

namespace Favors.Core;

internal sealed class RosterSnap
{
	public readonly List<RosterMan> People = new List<RosterMan>();

	public string Why = "";

	public bool Loaded;
}

using System.Collections.Generic;

namespace NemesisSystem;

internal sealed class P4LiveJob
{
	public string Id;

	public string Gang;

	public string Title;

	public bool Joined;

	public bool BackedOff;

	public int Since;

	public List<int> Cattle = new List<int>();
}

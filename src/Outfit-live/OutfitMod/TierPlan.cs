using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

public sealed class TierPlan
{
	public CallTierKind Kind;

	public string Squad;

	public int Slots;

	public readonly List<TierMan> Back = new List<TierMan>();

	public readonly List<TierMan> Pick = new List<TierMan>();

	public readonly List<KeyValuePair<TierMan, string>> Out = new List<KeyValuePair<TierMan, string>>();

	public int PostedStay => Out.Count((KeyValuePair<TierMan, string> x) => x.Value == "posted" || x.Value == "riding to his post");
}

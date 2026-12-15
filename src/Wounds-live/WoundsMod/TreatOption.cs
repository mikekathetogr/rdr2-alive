using System.Collections.Generic;

namespace WoundsMod;

public sealed class TreatOption
{
	public TreatKind Kind;

	public Wound Target;

	public string Label;

	public int DurationMs;

	public string Blocked;

	public string Uses;

	public bool IsExamine;

	public List<Wound> Also;

	// 0.9.9.120: the one-button First aid row
	public bool FirstAid;
}

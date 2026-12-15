using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal sealed class OutpostPlanResult
{
	public readonly List<OutpostAssign> Assign = new List<OutpostAssign>();

	public readonly List<string> Lines = new List<string>();

	public string Signature => string.Join(";", Assign.Select((OutpostAssign a) => a.Spot.Id + "=" + a.Gang + "x" + a.Men));

	public OutpostAssign For(string spotId)
	{
		return Assign.FirstOrDefault((OutpostAssign a) => a.Spot.Id == spotId);
	}

	public int MenFor(string gang)
	{
		return Assign.Where((OutpostAssign a) => a.Gang == gang).Sum((OutpostAssign a) => a.Men);
	}
}

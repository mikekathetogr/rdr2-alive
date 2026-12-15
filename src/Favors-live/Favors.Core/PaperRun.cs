using System.Collections.Generic;

namespace Favors.Core;

internal sealed class PaperRun
{
	public string FavorId;

	public string DefId;

	public string Who;

	public string SiteName;

	public string Town;

	public string Mark;

	public long StartMin;

	public long ArriveMin;

	public long ChoiceMin;

	public long DueMin;

	public int Beat;

	public string Pending = "";

	public string Chosen = "";

	public bool UsedChoices;

	public bool Finished;

	public string Fate = "";

	public string BranchId = "";

	public string LastToast = "";

	public int Aim = 50;

	public int Nerve = 50;

	public int Loyalty = 50;

	public readonly List<string> Updates = new List<string>();
}

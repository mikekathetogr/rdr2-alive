using System.Collections.Generic;

namespace Favors.Core;

internal sealed class FavorDef
{
	public string Id;

	public string Title;

	public string Setup;

	public TriggerKind Trigger;

	public readonly List<Branch> Branches = new List<Branch>();

	public string TwistText;

	public string GiverRole = "";

	public string Opener = "";

	public string MarkWho = "";

	public string Objective = "";

	public string WinBranchId = "";

	public string AliveBranchId = "";

	public bool MarkLieutenant;

	public int PayDollars = 35;

	public bool IsNew;
}

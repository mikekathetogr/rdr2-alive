using System.Collections.Generic;
using System.ComponentModel;

namespace NemesisSystem;

public class StepDef
{
	public string Id { get; set; }

	[DefaultValue(14)]
	public int After { get; set; } = 14;


	[DefaultValue(10)]
	public int Odds { get; set; } = 10;


	public int Fade { get; set; }

	public string When { get; set; }

	[DefaultValue(true)]
	public bool Past { get; set; } = true;


	public List<ReactionDef> Reactions { get; set; } = new List<ReactionDef>();

}

using System.Collections.Generic;
using System.ComponentModel;

namespace NemesisSystem;

public class ThreadDef
{
	public string Id { get; set; }

	public string About { get; set; }

	public string Other { get; set; } = "stranger";


	[DefaultValue(true)]
	public bool Secret { get; set; } = true;


	public List<string> OpenedBy { get; set; } = new List<string>();


	public string Who { get; set; }

	public string When { get; set; }

	[DefaultValue(100)]
	public int Chance { get; set; } = 100;


	[DefaultValue(100)]
	public int LinkChance { get; set; } = 100;


	public List<StepDef> Steps { get; set; } = new List<StepDef>();

}

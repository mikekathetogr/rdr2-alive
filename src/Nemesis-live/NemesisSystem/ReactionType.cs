using System.ComponentModel;

namespace NemesisSystem;

public class ReactionType
{
	public string Id { get; set; }

	public string About { get; set; }

	public string Lean { get; set; }

	[DefaultValue(1.0)]
	public double Patience { get; set; } = 1.0;

}

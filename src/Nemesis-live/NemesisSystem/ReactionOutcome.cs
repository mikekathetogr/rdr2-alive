using System.Collections.Generic;

namespace NemesisSystem;

public class ReactionOutcome
{
	public string Text { get; set; }

	public List<string> Texts { get; set; }

	public string Thought { get; set; }

	public string Mood { get; set; }

	public int Weight { get; set; }

	public bool? Public { get; set; }

	public List<string> Effects { get; set; } = new List<string>();


	public string Wire { get; set; }

	public List<string> Wires { get; set; }

	public string Then { get; set; }

	public List<string> Opens { get; set; } = new List<string>();

}

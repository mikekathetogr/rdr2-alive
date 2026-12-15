using System.Collections.Generic;
using System.ComponentModel;

namespace NemesisSystem;

public class ReactionDef
{
	public string Type { get; set; }

	public string Lean { get; set; }

	public string When { get; set; }

	public string Text { get; set; }

	public List<string> Texts { get; set; }

	public string Thought { get; set; }

	public string Mood { get; set; }

	public int Weight { get; set; }

	[DefaultValue(72)]
	public int Hours { get; set; } = 72;


	public bool? Public { get; set; }

	public List<string> Effects { get; set; } = new List<string>();


	public string Wire { get; set; }

	public List<string> Wires { get; set; }

	public string Roll { get; set; }

	public int RollBonus { get; set; }

	public ReactionOutcome Win { get; set; }

	public ReactionOutcome Lose { get; set; }

	public string Then { get; set; }

	public List<string> Opens { get; set; } = new List<string>();

}

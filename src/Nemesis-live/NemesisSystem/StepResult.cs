using System.Collections.Generic;

namespace NemesisSystem;

public class StepResult
{
	public ReactionDef Reaction;

	public string Type;

	public string Text;

	public string Thought;

	public string Mood;

	public string Wire;

	public string Then;

	public int Weight;

	public int Hours;

	public bool Public;

	public bool? Won;

	public List<string> Effects = new List<string>();

	public List<string> Opens = new List<string>();

	public string Scores;
}

using System.Collections.Generic;

namespace NemesisSystem;

public class LifeThread
{
	public string Id { get; set; }

	public string Kind { get; set; }

	public string Other { get; set; }

	public string OtherName { get; set; }

	public string Place { get; set; }

	public long Since { get; set; }

	public int SinceYear { get; set; }

	public int SinceMonth { get; set; }

	public string Cause { get; set; }

	public string CauseRef { get; set; }

	public string Step { get; set; }

	public long DueAt { get; set; }

	public bool Open { get; set; } = true;


	public long ClosedAt { get; set; }

	public Dictionary<string, string> Vars { get; set; } = new Dictionary<string, string>();


	public List<string> Refs { get; set; } = new List<string>();


	public bool Known { get; set; }

	public int Steps { get; set; }
}

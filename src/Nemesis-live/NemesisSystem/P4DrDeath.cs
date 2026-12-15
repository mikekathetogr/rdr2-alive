using System;
using System.Collections.Generic;

namespace NemesisSystem;

internal sealed class P4DrDeath
{
	public bool Test;

	public DateTime Utc;

	public string Clock = "unknown";

	public string Place = "unknown";

	public float X;

	public float Y;

	public float Z;

	public bool HasPos;

	public string Killer = "unknown";

	public string Cause = "unknown";

	public string WoundsCause;

	public List<string> RecentWounds = new List<string>();

	public Dictionary<string, int> Witnesses = new Dictionary<string, int>();

	public string WitnessWhy;

	public int WitnessKids;

	public List<string> NotorietyEvents = new List<string>();

	public List<string> HostageEvents = new List<string>();

	public string Respawn = "unknown";

	public float RespawnDist = -1f;

	public int DeadSeconds = -1;

	public string BaselineNote = "";
}

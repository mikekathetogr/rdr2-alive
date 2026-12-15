using System;
using System.Collections.Generic;

namespace NemesisSystem;

internal sealed class P4DrSnap
{
	public DateTime Utc;

	public int Tick;

	public string Clock = "unknown";

	public string Place = "unknown";

	public float X;

	public float Y;

	public float Z;

	public bool HasPos;

	public int Cash = -1;

	public string CashWhy = "not read";

	public string Purse;

	public List<string> Weapons = new List<string>();

	public string WeaponsWhy = "not read";

	public string Holding = "unknown";

	public List<P4DrPerson> Hostages = new List<P4DrPerson>();

	public string HostagesWhy = "not read";

	public Dictionary<string, string> Gone = new Dictionary<string, string>();

	public List<P4DrPerson> Crew = new List<P4DrPerson>();

	public string CrewWhy = "not read";

	public Dictionary<string, int> CrewHandles = new Dictionary<string, int>();

	public string CrewHandlesWhy = "not read";

	public Dictionary<string, string> Districts = new Dictionary<string, string>();

	public string DistrictsWhy = "not read";

	public Dictionary<string, string> Wars = new Dictionary<string, string>();

	public string WarsWhy = "not read";

	public Dictionary<string, int> Notoriety = new Dictionary<string, int>();

	public Dictionary<string, int> Camps = new Dictionary<string, int>();

	public Dictionary<string, string> GangNames = new Dictionary<string, string>();

	public string NemWhy = "not read";

	public List<P4DrRat> Rats = new List<P4DrRat>();

	public string RatsWhy = "not read";
}

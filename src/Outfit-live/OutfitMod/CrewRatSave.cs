using System.Collections.Generic;

namespace OutfitMod;

public sealed class CrewRatSave
{
	public string RatId;

	public string RatName;

	public string Contact;

	public long SinceMin;

	public long LastLeakMin;

	public long CooldownUntilMin;

	public long LastDayKey;

	public int Leaks;

	public int SkimmedCents;

	public int Caught;

	public int Wrong;

	public List<string> Cleared = new List<string>();

	public List<string> Clues = new List<string>();

	public List<string> Accused = new List<string>();

	public List<string> Confessed = new List<string>();

	public Dictionary<string, long> AskedMin = new Dictionary<string, long>();

	public Dictionary<string, int> LowDays = new Dictionary<string, int>();
}

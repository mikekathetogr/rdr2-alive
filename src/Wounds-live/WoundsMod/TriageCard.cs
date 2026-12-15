using System.Collections.Generic;

namespace WoundsMod;

public sealed class TriageCard
{
	public readonly List<TriageWound> Wounds = new List<TriageWound>();

	public string Pulse;

	public string Breathing;

	public string Consciousness;

	public string BloodText;

	public string BleedTotal;

	public string Outlook;

	public string Track;

	public float Blood;

	public TriageColor Color;

	public int AtMs;

	public bool RecordLost;

	public IEnumerable<string> Lines()
	{
		yield return (Color == TriageColor.Black && Outlook != null && Outlook.StartsWith("DEAD")) ? Outlook : ("Triage: " + Color.ToString().ToUpperInvariant() + "   " + Outlook);
		yield return "Pulse " + Pulse + "   Breathing " + Breathing;
		yield return "Consciousness: " + Consciousness;
		yield return "Blood " + BloodText + "   Bleeding " + BleedTotal;
		if (!string.IsNullOrEmpty(Track))
		{
			yield return "  " + Track;
		}
		if (Wounds.Count == 0)
		{
			yield return RecordLost ? "  Wound record lost (he died out of sight of Wounds)." : "  No wounds found.";
		}
		foreach (TriageWound wound in Wounds)
		{
			yield return "  - " + wound;
		}
	}
}

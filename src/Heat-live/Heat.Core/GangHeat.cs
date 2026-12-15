namespace Heat.Core;

internal sealed class GangHeat
{
	public string Gang;

	public int Grudge;

	public int Tension;

	public bool HighAlert;

	public int AlertSinceDay = -1;

	public int AlertUntilDay = -1;

	public string LastTurningPoint = "";

	public int TurningPoints;

	public int SquadsSent;

	public bool ThresholdSquadArmed = true;
}

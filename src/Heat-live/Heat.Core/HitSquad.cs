namespace Heat.Core;

internal sealed class HitSquad
{
	public string Id;

	public string Gang;

	public string Reason;

	public string Target;

	public int Size;

	public int CreatedDay;

	public int WarnDay;

	public int StrikeDay;

	public int WarnedOn = -1;

	public int ArrivedOn = -1;

	public string State = "pending";

	public string WarningText = "";

	public string LedBy = "";

	public bool BossRides;

	public bool LookoutWoke;

	public int DeferLoggedUntil;

	public bool Open
	{
		get
		{
			if (!(State == "pending") && !(State == "warned"))
			{
				return State == "held";
			}
			return true;
		}
	}
}

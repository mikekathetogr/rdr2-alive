namespace Honor.Core;

public sealed class VictimFacts
{
	public bool GangRel;

	public bool GangModel;

	public bool TestEnemy;

	public bool Surrendered;

	public bool Hogtied;

	public bool HandsUp;

	public bool Law;

	public bool Crew;

	public bool Player;

	public bool ArmyAttackedFirst;

	public string RelName = "";

	public string ModelName = "";

	public bool GaveUp
	{
		get
		{
			if (!Surrendered && !Hogtied)
			{
				return HandsUp;
			}
			return true;
		}
	}

	public bool GangOrTest
	{
		get
		{
			if (!GangRel && !GangModel)
			{
				return TestEnemy;
			}
			return true;
		}
	}
}

namespace StrictLaw.Core;

internal sealed class TownLaw
{
	public string Town;

	public int Deputies;

	public int Bravery;

	public int Heat;

	public int Bounty;

	public int Murder;

	public int Robbery;

	public int Kidnap;

	public int Arson;

	public int LawKill;

	public int Unwitnessed;

	public int SuppressedByBribe;

	public int BribeUntilDay = -1;

	public int BribePaid;

	public int BribeTotal;

	public int Bribes;

	public string BribeState = "none";

	public int LastCrimeDay = -1;

	public int Captures;

	public string Outcome = "";

	public bool Bribed(int day)
	{
		if (BribeState == "active")
		{
			return day <= BribeUntilDay;
		}
		return false;
	}
}

namespace WoundsMod;

internal struct HmMenuRow
{
	public string Line;

	public bool Blocked;

	public HmMenuRow(string line, bool blocked)
	{
		Line = line ?? "";
		Blocked = blocked;
	}
}

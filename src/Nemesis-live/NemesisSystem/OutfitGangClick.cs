namespace NemesisSystem;

public sealed class OutfitGangClick
{
	private readonly int _i;

	public OutfitGangClick(int i)
	{
		_i = i;
	}

	public void Click()
	{
		OutfitGang.ClickRow(_i);
	}
}

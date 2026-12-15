namespace OutfitMod;

internal sealed class CalmReason
{
	public string Kind;

	public string Text;

	public long LeftMin;

	public CalmReason(string kind, string text, long leftMin)
	{
		Kind = kind;
		Text = text;
		LeftMin = leftMin;
	}
}

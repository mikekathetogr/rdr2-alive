using System.Collections.Generic;

namespace OutfitMod;

public sealed class BooksDay
{
	public long Day;

	public int InCents;

	public int OutCents;

	public int NetCents;

	public int EndCents;

	public int WagesCents;

	public List<BookLine> Lines = new List<BookLine>();
}

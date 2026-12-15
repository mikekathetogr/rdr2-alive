using System;
using System.Collections.Generic;

namespace OutfitMod;

public sealed class Save07426
{
	public List<DipWhy07426> Why = new List<DipWhy07426>();

	public List<DipPend07426> Pend = new List<DipPend07426>();

	public Dictionary<string, double> RivalToday = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public long RivalDay;

	public Dictionary<string, int> TheyStarted = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
}

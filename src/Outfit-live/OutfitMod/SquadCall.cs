using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class SquadCall
{
	public static (int free, int withYou) Count(IEnumerable<(string state, bool riding)> men)
	{
		List<(string, bool)> i = (men ?? Enumerable.Empty<(string, bool)>()).ToList();
		return (free: i.Count<(string, bool)>(((string state, bool riding) m) => !m.riding && (m.state == "home" || m.state == "posted")), withYou: i.Count<(string, bool)>(((string state, bool riding) m) => m.riding));
	}
}

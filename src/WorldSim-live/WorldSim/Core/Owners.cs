// Owners - who is the ONE owner of each piece of shared state. Others only read from the owner (approved tree, 22 Nov).
// WorldSim never writes body state (Wounds is its sole master) and never touches peds at all.
using System;
using System.Collections.Generic;
using System.Linq;

namespace WorldSim.Core;

internal sealed class Owners
{
	private readonly Dictionary<string, string> _owner = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	public readonly List<string> Conflicts = new List<string>();

	public Owners()
	{
		Set("body", "Wounds"); Set("identity", "Nemesis"); Set("intel", "Nemesis"); Set("tension", "Nemesis");
		Set("captives", "Hostage"); Set("gang", "Outfit"); Set("purse", "Outfit"); Set("posts", "Outfit");
		Set("worldday", "WorldSim"); Set("chronicle", "WorldSim"); Set("worldrng", "WorldSim"); Set("influence", "?");
	}

	public void Set(string key, string mod) { _owner[key] = mod; }
	public string Of(string key) { return _owner.TryGetValue(key ?? "", out var m) ? m : null; }

	/// first claim wins; a different mod claiming an owned key is refused and recorded
	public bool Claim(string key, string mod)
	{
		if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(mod)) return false;
		if (!_owner.TryGetValue(key, out var cur) || cur == "?") { _owner[key] = mod; return true; }
		if (string.Equals(cur, mod, StringComparison.OrdinalIgnoreCase)) return true;
		string c = mod + " tried to own '" + key + "' but " + cur + " owns it - refused";
		if (Conflicts.Count < 50 && !Conflicts.Contains(c)) Conflicts.Add(c);
		return false;
	}

	public IEnumerable<KeyValuePair<string, string>> All() { return _owner.OrderBy(kv => kv.Key, StringComparer.Ordinal); }
}

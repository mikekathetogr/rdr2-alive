// SavePoints - snapshots of the WorldSim save keyed by game time, so loading an OLDER game save puts the world back to
// what it was then (the game gives mods no save hook; this follows the Nemesis/enRAGE save-point idea: the clock went
// back + a loading screen = a load). Files: <dir>\sp-<abs>.json, abs = game minutes since 1898-01-01 (sortable).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace WorldSim.Core;

internal sealed class SavePointStore
{
	public readonly string Dir;
	public int Writes, Failures;
	public string LastError = "";
	private readonly object _io = new object();

	public SavePointStore(string dir) { Dir = dir; }

	private string FileOf(long abs) { return Path.Combine(Dir, "sp-" + abs.ToString("D9", CultureInfo.InvariantCulture) + ".json"); }

	public List<long> List()
	{
		var r = new List<long>();
		lock (_io)
		{
			try
			{
				if (!Directory.Exists(Dir)) return r;
				foreach (var f in Directory.GetFiles(Dir, "sp-*.json"))
				{
					string n = Path.GetFileNameWithoutExtension(f).Substring(3);
					if (long.TryParse(n, NumberStyles.Integer, CultureInfo.InvariantCulture, out long a)) r.Add(a);
				}
			}
			catch (Exception ex) { LastError = ex.Message; }
		}
		r.Sort();
		return r;
	}

	public bool Put(long abs, string text, int keep)
	{
		lock (_io)
		{
			try
			{
				Directory.CreateDirectory(Dir);
				string f = FileOf(abs), tmp = f + ".tmp";
				File.WriteAllText(tmp, text, new UTF8Encoding(false));
				if (File.Exists(f)) File.Delete(f);
				File.Move(tmp, f);
				Writes++;
			}
			catch (Exception ex) { Failures++; LastError = ex.Message; return false; }
		}
		Prune(keep);
		return true;
	}

	public void Prune(int keep)
	{
		var all = List();
		lock (_io)
		{
			for (int i = 0; i + keep < all.Count; i++) { try { File.Delete(FileOf(all[i])); } catch { } }
		}
	}

	/// newest save point at or before abs that parses; damaged ones are skipped (and reported)
	public WorldState Best(long abs, out long at, List<string> problems)
	{
		at = -1;
		var all = List();
		for (int i = all.Count - 1; i >= 0; i--)
		{
			if (all[i] > abs) continue;
			try
			{
				string text;
				lock (_io) text = File.ReadAllText(FileOf(all[i]), Encoding.UTF8);
				var s = WorldState.FromFileText(text);
				at = all[i];
				return s;
			}
			catch (Exception ex) { problems?.Add("save point " + all[i] + " rejected: " + ex.Message); }
		}
		return null;
	}

	/// remove save points AFTER abs (a restore makes them a future that did not happen)
	public int DropAfter(long abs)
	{
		int n = 0;
		foreach (var a in List())
		{
			if (a <= abs) continue;
			lock (_io) { try { File.Delete(FileOf(a)); n++; } catch { } }
		}
		return n;
	}
}

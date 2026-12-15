// SaveStore - WorldSim's own save file (scripts\WorldSim.save.json). Game-independent.
//  * Atomic write: full text to WorldSim.save.json.tmp, flushed to disk, then File.Replace over the main file
//    (a crash mid-write leaves the previous main file intact; a stray .tmp is ignored on load).
//  * 3 backup generations (.1 newest .. .3 oldest), rotated on the first write of a session and on every daily-tick write,
//    so the copies span game days rather than seconds.
//  * Load: main, then .1, .2, .3; the first one that passes the strict parse + check wins. A damaged main is copied to
//    WorldSim.save.corrupt-<time>.json (newest 5 kept) for diagnosis, never deleted silently.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WorldSim.Core;

internal sealed class LoadResult
{
	public WorldState State;
	public string Source = "fresh";     // main / backup1 / backup2 / backup3 / fresh
	public readonly List<string> Problems = new List<string>();
	public string CorruptCopy;           // path of the kept damaged main file, if any
}

internal sealed class SaveStore
{
	public readonly string Path;
	public int Writes, Failures;
	public string LastError = "";
	public DateTime LastWriteLocal = DateTime.MinValue;
	private bool _rotatedThisSession;
	private readonly object _io = new object();

	public SaveStore(string path) { Path = path; }

	public string Backup(int n) { return Path.Substring(0, Path.Length - 5) + "." + n + ".json"; } // WorldSim.save.1.json
	public string Tmp { get { return Path + ".tmp"; } }

	public LoadResult Load(Func<WorldState> fresh)
	{
		var r = new LoadResult();
		lock (_io)
		{
			string[] cand = { Path, Backup(1), Backup(2), Backup(3) };
			string[] names = { "main", "backup1", "backup2", "backup3" };
			bool mainBad = false;
			for (int i = 0; i < cand.Length; i++)
			{
				if (!File.Exists(cand[i])) { if (i == 0) r.Problems.Add("main save not found"); continue; }
				try
				{
					string text = File.ReadAllText(cand[i], Encoding.UTF8);
					r.State = WorldState.FromFileText(text);
					r.Source = names[i];
					break;
				}
				catch (Exception ex)
				{
					r.Problems.Add(names[i] + " rejected: " + ex.GetType().Name + " " + ex.Message);
					if (i == 0) mainBad = true;
				}
			}
			if (mainBad)
			{
				try
				{
					string dir = System.IO.Path.GetDirectoryName(Path);
					string cc = System.IO.Path.Combine(dir, "WorldSim.save.corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json");
					File.Copy(Path, cc, true);
					r.CorruptCopy = cc;
					var old = new List<string>(Directory.GetFiles(dir, "WorldSim.save.corrupt-*.json"));
					old.Sort(StringComparer.Ordinal);
					for (int i = 0; i + 5 < old.Count; i++) { try { File.Delete(old[i]); } catch { } }
				}
				catch (Exception ex) { r.Problems.Add("could not keep the damaged file: " + ex.Message); }
			}
			if (r.State == null) { r.State = fresh(); r.Source = "fresh"; }
		}
		return r;
	}

	/// atomic write. rotate = also shift the 3 backup generations first (always done on the first write of a session)
	public bool Write(string text, bool rotate)
	{
		lock (_io)
		{
			try
			{
				string tmp = Tmp;
				byte[] bytes = new UTF8Encoding(false).GetBytes(text);
				using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
				{
					fs.Write(bytes, 0, bytes.Length);
					fs.Flush(true);
				}
				bool exists = File.Exists(Path);
				if (exists && (rotate || !_rotatedThisSession))
				{
					if (File.Exists(Backup(3))) File.Delete(Backup(3));
					if (File.Exists(Backup(2))) File.Move(Backup(2), Backup(3));
					if (File.Exists(Backup(1))) File.Move(Backup(1), Backup(2));
					File.Copy(Path, Backup(1), true);
					_rotatedThisSession = true;
				}
				if (exists) File.Replace(tmp, Path, null);
				else File.Move(tmp, Path);
				Writes++;
				LastWriteLocal = DateTime.Now;
				LastError = "";
				return true;
			}
			catch (Exception ex)
			{
				Failures++;
				LastError = ex.GetType().Name + ": " + ex.Message;
				return false;
			}
		}
	}
}

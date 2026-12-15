// BugMark config: a tiny ini reader plus the rules. Missing key = default. The key may never be K or F6 (Mike's hard rule),
// and never a combo another live mod already uses (Arson owns Ctrl+F9, StrictLaw the F12 combos, Hostage Ctrl+Shift+F12).
using System;
using System.Collections.Generic;
using System.IO;

namespace BugMark.Core;

internal sealed class Ini
{
	private readonly Dictionary<string, string> _v = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	public static Ini Parse(IEnumerable<string> lines)
	{
		var i = new Ini(); string sec = "";
		foreach (var raw in lines ?? Array.Empty<string>())
		{
			string l = raw ?? ""; int c = l.IndexOf(';'); if (c >= 0) l = l.Substring(0, c); l = l.Trim();
			if (l.Length == 0) continue;
			if (l.StartsWith("[") && l.EndsWith("]")) { sec = l.Substring(1, l.Length - 2).Trim(); continue; }
			int e = l.IndexOf('='); if (e <= 0) continue;
			i._v[sec + "." + l.Substring(0, e).Trim()] = l.Substring(e + 1).Trim();
		}
		return i;
	}
	public static Ini Load(string path) { try { return File.Exists(path) ? Parse(File.ReadAllLines(path)) : Parse(null); } catch { return Parse(null); } }
	public string S(string k, string d) => _v.TryGetValue(k, out var s) && s.Length > 0 ? s : d;
	public bool B(string k, bool d) { if (!_v.TryGetValue(k, out var s)) return d; if (bool.TryParse(s, out bool b)) return b; if (s == "1") return true; if (s == "0") return false; return d; }
	public int I(string k, int d, int lo, int hi) { if (!_v.TryGetValue(k, out var s) || !int.TryParse(s, out int n)) return d; return n < lo ? lo : n > hi ? hi : n; }
}

internal sealed class BmConfig
{
	public const string DefaultKey = "F12";
	public const string DefaultFolder = @"C:\Users\mikef\modder\bugmarks";
	public readonly List<string> Problems = new List<string>();
	public bool Enabled = true;           // KILL SWITCH: false = the mod reads no key and writes nothing
	public string Key = DefaultKey;       // one key or a combo, e.g. F12, Ctrl+Alt+B
	public bool Screenshot = true;        // false = only the text line
	public int JpegQuality = 85;          // 40..100
	public string Folder = DefaultFolder; // where marks and shots go
	public bool Toast = true;             // a short subtitle after the shot is taken (never in the shot)
	public bool AskNote = true;           // 0.1.1: after the shot, the game's own text box opens so Mike can type what went wrong (Esc = no note)
	public int NoteMaxLen = 1000;         // 20..2000 characters (0.1.2: Mike "F12 SHOULDNT HAVE A LIMITATION ON WORDS")
	public bool LockKeys = true;          // 0.1.2: other mods ignore keys while the note box is open

	/// combos other live mods already own on Mike's setup (from their ini comments, 10 Dec 2026)
	public static readonly string[] Taken = { "F3", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "Ctrl+F9", "Ctrl+Alt+F9", "Shift+F9", "Ctrl+Shift+F9", "Shift+Alt+F9", "Alt+F9", "Ctrl+Alt+Shift+F9",
		"Ctrl+F12", "Alt+F12", "Shift+F12", "Shift+Alt+F12", "Ctrl+Alt+F12", "Ctrl+Alt+Shift+F12", "Ctrl+Shift+F12", "Ctrl+Shift+F11", "Ctrl+F11", "Shift+F11", "Ctrl+F6", "Ctrl+F7", "Ctrl+F8", "Ctrl+F4", "Ctrl+F5", "F2", "Insert" };

	public static BmConfig From(Ini i)
	{
		var c = new BmConfig();
		c.Enabled = i.B("BugMark.Enabled", c.Enabled);
		c.Screenshot = i.B("BugMark.Screenshot", c.Screenshot);
		c.Toast = i.B("BugMark.Toast", c.Toast);
		c.JpegQuality = i.I("BugMark.JpegQuality", c.JpegQuality, 40, 100);
		c.Folder = i.S("BugMark.Folder", c.Folder);
		c.AskNote = i.B("BugMark.AskNote", c.AskNote);
		c.NoteMaxLen = i.I("BugMark.NoteMaxLen", c.NoteMaxLen, 20, 2000);
		c.LockKeys = i.I("BugMark.LockKeys", 1, 0, 1) == 1;
		string k = i.S("BugMark.Key", DefaultKey);
		string why = KeyProblem(k);
		if (why != null) { c.Problems.Add("Key '" + k + "' refused (" + why + ") - using " + DefaultKey); k = DefaultKey; }
		c.Key = k;
		return c;
	}

	/// null = fine; else the reason the key may not be used
	public static string KeyProblem(string combo)
	{
		if (string.IsNullOrWhiteSpace(combo)) return "empty";
		string n = Normal(combo);
		string main = n.Substring(n.LastIndexOf('+') + 1);
		if (main == "K") return "K is the surrender key";
		if (main == "F6") return "F6 is Photo Mode";
		if (main.Length == 0) return "no main key";
		foreach (var t in Taken) if (Normal(t) == n) return "already used by another mod";
		return null;
	}

	/// "shift + ctrl+f12" -> "CTRL+SHIFT+F12" (modifiers in a fixed order) so combos compare reliably
	public static string Normal(string combo)
	{
		bool ctrl = false, shift = false, alt = false; string main = "";
		foreach (var raw in (combo ?? "").Split('+'))
		{
			string p = raw.Trim().ToUpperInvariant();
			if (p == "CTRL" || p == "CONTROL") ctrl = true; else if (p == "SHIFT") shift = true; else if (p == "ALT") alt = true; else if (p.Length > 0) main = p;
		}
		return (ctrl ? "CTRL+" : "") + (shift ? "SHIFT+" : "") + (alt ? "ALT+" : "") + main;
	}
}

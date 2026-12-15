// Pure helpers for one bug mark: the text line, the file name, and the "is this screenshot black?" check.
using System;
using System.Globalization;

namespace BugMark.Core;

internal static class Mark
{
	static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	public static string ShotName(DateTime t, int n) => "bugmark-" + t.ToString("yyyyMMdd-HHmmss", Inv) + "-" + n.ToString("00", Inv) + ".jpg";

	public static string Line(DateTime t, int n, int gameH, int gameM, float x, float y, float z, float heading, string shot)
	{
		string game = gameH < 0 ? "game ?" : "game " + gameH.ToString("00", Inv) + ":" + gameM.ToString("00", Inv);
		return t.ToString("yyyy-MM-dd HH:mm:ss", Inv) + " | BUG MARK #" + n.ToString(Inv) + " | " + game
			+ " | pos " + x.ToString("0.0", Inv) + ", " + y.ToString("0.0", Inv) + ", " + z.ToString("0.0", Inv)
			+ " | heading " + heading.ToString("0", Inv) + " | shot " + (string.IsNullOrEmpty(shot) ? "none" : shot);
	}

	/// the note Mike typed for mark n, on its own line so the mark line is written even if the game crashes while he types
	public static string NoteLine(DateTime t, int n, string note)
	{
		string s = (note ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
		return t.ToString("yyyy-MM-dd HH:mm:ss", Inv) + " | NOTE #" + n.ToString(Inv) + " | " + (s.Length == 0 ? "(no note)" : s);
	}

	/// bgra = 32-bit BGRA pixels, stride bytes per row. Samples a grid; true when 98%+ of samples are near black.
	public static bool LooksBlack(byte[] bgra, int width, int height, int stride)
	{
		if (bgra == null || width <= 0 || height <= 0) return true;
		int total = 0, dark = 0;
		int sx = Math.Max(1, width / 40), sy = Math.Max(1, height / 30);
		for (int y = 0; y < height; y += sy)
			for (int x = 0; x < width; x += sx)
			{
				int o = y * stride + x * 4; if (o + 2 >= bgra.Length) continue;
				int lum = (bgra[o] * 11 + bgra[o + 1] * 59 + bgra[o + 2] * 30) / 100;
				total++; if (lum < 10) dark++;
			}
		return total == 0 || dark * 100 >= total * 98;
	}
}

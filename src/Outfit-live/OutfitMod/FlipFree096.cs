using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

public static class FlipFree096
{
	public sealed class Flip
	{
		public int Seq;

		public int Ped;

		public string Id;

		public string Name;
	}

	public const string Switch = "[Informants] FlipFreesCaptive";

	public const string BusKey = "NemesisMod.v1.InformantFlips";

	public static bool Enabled = true;

	public static Flip Parse(string line)
	{
		if (string.IsNullOrWhiteSpace(line))
		{
			return null;
		}
		string[] a = line.Trim('\r', ' ').Split('|');
		if (a.Length < 6 || a[0] != "FL" || a[1] != "1")
		{
			return null;
		}
		Flip f = new Flip();
		int.TryParse(a[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out f.Seq);
		int.TryParse(a[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out f.Ped);
		f.Id = a[4];
		f.Name = string.Join("|", a, 5, a.Length - 5);
		if (f.Ped == 0)
		{
			return null;
		}
		return f;
	}

	public static List<Flip> ParseAll(string s)
	{
		List<Flip> i = new List<Flip>();
		if (s == null)
		{
			return i;
		}
		string[] array = s.Split('\n');
		for (int j = 0; j < array.Length; j++)
		{
			Flip f = Parse(array[j]);
			if (f != null)
			{
				i.Add(f);
			}
		}
		return i;
	}

	public static bool Same(int heldPed, string heldNemId, Flip f)
	{
		if (f == null)
		{
			return false;
		}
		if (heldPed != 0 && heldPed == f.Ped)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(heldNemId) && !string.IsNullOrEmpty(f.Id))
		{
			return string.Equals(heldNemId, f.Id, StringComparison.Ordinal);
		}
		return false;
	}

	public static int Baseline(List<Flip> flips)
	{
		int i = 0;
		foreach (Flip f in flips)
		{
			if (f.Seq > i)
			{
				i = f.Seq;
			}
		}
		return i;
	}

	public static string FlippedLine(string name, int ped, string kind, int slot)
	{
		return "[INFORMANTS] flipped " + (name ?? "a captive") + " ped=" + ped + " - freed from the camp " + (kind ?? "hold") + " slot " + slot + ", Nemesis' own let-go plays, he walks off";
	}

	public static string ReleaseNoopLine(string name, int ped, string what)
	{
		return "[INFORMANTS] " + (what ?? "release") + " on " + (name ?? "a man") + " ped=" + ped + ": he already flipped (your informant) - no-op, he stays registered";
	}

	public static string CfgLine()
	{
		return "[INFORMANTS] cfg [Informants] FlipFreesCaptive=" + Enabled + " (false = 0.7.436: a flipped camp captive stays held)";
	}
}

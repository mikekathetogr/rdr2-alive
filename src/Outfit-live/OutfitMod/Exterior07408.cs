using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OutfitMod;

public static class Exterior07408
{
	public delegate bool Probe(float x, float y, out float ox, out float oy, out float oz);

	public sealed class Pt
	{
		public string Town;

		public string Kind;

		public float X;

		public float Y;

		public float Z;

		public bool Indoors;

		public bool Raw;

		public string Note;
	}

	public const string Switch = "[Spawn] ExteriorOnly";

	public static readonly float[] Radii = new float[6] { 3f, 6f, 10f, 16f, 24f, 36f };

	public const int Angles = 12;

	public static bool Find(float x, float y, Probe probe, out float ox, out float oy, out float oz, out int probes)
	{
		ox = (oy = (oz = 0f));
		probes = 0;
		if (probe == null)
		{
			return false;
		}
		probes++;
		if (probe(x, y, out ox, out oy, out oz))
		{
			return true;
		}
		float[] radii = Radii;
		foreach (float r in radii)
		{
			for (int i = 0; i < 12; i++)
			{
				double a = Math.PI * 2.0 * (double)i / 12.0;
				probes++;
				if (probe(x + (float)Math.Cos(a) * r, y + (float)Math.Sin(a) * r, out ox, out oy, out oz))
				{
					return true;
				}
			}
		}
		ox = (oy = (oz = 0f));
		return false;
	}

	public static bool Reject(bool exteriorOnly, bool indoors)
	{
		return exteriorOnly && indoors;
	}

	private static string F(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	public static string Report(IList<Pt> pts, int liveMen, int liveInside, int townsChecked, int townsFar, bool switchOn)
	{
		int usable = 0;
		int bad = 0;
		int rawBad = 0;
		int rawTotal = 0;
		StringBuilder fails = new StringBuilder();
		StringBuilder raws = new StringBuilder();
		foreach (Pt p in pts)
		{
			if (p.Raw)
			{
				rawTotal++;
				if (p.Indoors)
				{
					rawBad++;
					if (raws.Length < 400)
					{
						raws.Append((raws.Length > 0) ? "; " : "").Append(p.Town).Append(' ')
							.Append(p.Kind)
							.Append(' ')
							.Append(F(p.X))
							.Append(',')
							.Append(F(p.Y))
							.Append(',')
							.Append(F(p.Z))
							.Append(string.IsNullOrEmpty(p.Note) ? "" : (" -> " + p.Note));
					}
				}
				continue;
			}
			usable++;
			if (p.Indoors)
			{
				bad++;
				if (fails.Length < 500)
				{
					fails.Append((fails.Length > 0) ? "; " : "").Append(p.Town).Append(' ')
						.Append(p.Kind)
						.Append(' ')
						.Append(F(p.X))
						.Append(',')
						.Append(F(p.Y))
						.Append(',')
						.Append(F(p.Z));
				}
			}
		}
		StringBuilder sb = new StringBuilder();
		if (townsChecked == 0)
		{
			return "NOT RUN: no town within 350 m of you (the game only knows a shop is an interior near you) - go to Valentine and run it again.";
		}
		bool pass = bad == 0 && liveInside == 0 && usable > 0;
		sb.Append(pass ? "PASS" : "FAIL").Append(" spawncheck: ").Append(usable - bad)
			.Append('/')
			.Append(usable)
			.Append(" usable gang-man points outdoors in ")
			.Append(townsChecked)
			.Append((townsChecked == 1) ? " town" : " towns");
		if (townsFar > 0)
		{
			sb.Append(" (").Append(townsFar).Append(" farther towns not checked)");
		}
		sb.Append(", live post men inside a building: ").Append(liveInside).Append('/')
			.Append(liveMen);
		if (bad > 0)
		{
			sb.Append(". INDOORS: ").Append(fails);
		}
		if (rawBad > 0)
		{
			sb.Append(". Raw table points that ARE indoors (").Append(rawBad).Append('/')
				.Append(rawTotal)
				.Append(", the old bad coordinates; ")
				.Append(switchOn ? "now moved outdoors by the guard" : "guard is OFF")
				.Append("): ")
				.Append(raws);
		}
		if (!switchOn)
		{
			sb.Append(". NOTE: [Spawn] ExteriorOnly is OFF - this is the old behaviour.");
		}
		return sb.ToString();
	}
}

using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class ReportWhere
{
	public static ReportPlace Pick(string text, IEnumerable<(string name, float x, float y, float z)> towns, bool campSet, float cx, float cy, float cz, float px, float py, float pz)
	{
		string t = text ?? "";
		(string, float, float, float)? best = null;
		foreach (var d in towns ?? new(string, float, float, float)[0])
		{
			if (!string.IsNullOrEmpty(d.name) && t.IndexOf(d.name, StringComparison.OrdinalIgnoreCase) >= 0 && (!best.HasValue || d.name.Length > best.Value.Item1.Length))
			{
				best = d;
			}
		}
		if (best.HasValue)
		{
			return new ReportPlace
			{
				Text = t,
				X = best.Value.Item2,
				Y = best.Value.Item3,
				Z = best.Value.Item4,
				Where = best.Value.Item1,
				Source = "town"
			};
		}
		if (campSet && t.IndexOf("camp", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return new ReportPlace
			{
				Text = t,
				X = cx,
				Y = cy,
				Z = cz,
				Where = "your camp",
				Source = "camp"
			};
		}
		return new ReportPlace
		{
			Text = t,
			X = px,
			Y = py,
			Z = pz,
			Where = "where you were",
			Source = "player"
		};
	}

	public static void Trim(List<ReportPlace> places, IList<string> reports)
	{
		if (places != null)
		{
			places.RemoveAll((ReportPlace p) => p == null || reports == null || !reports.Contains(p.Text));
			if (places.Count > 40)
			{
				places.RemoveRange(0, places.Count - 40);
			}
		}
	}

	public static ReportPlace Find(List<ReportPlace> places, string text)
	{
		if (places == null)
		{
			return null;
		}
		for (int i = places.Count - 1; i >= 0; i--)
		{
			if (places[i] != null && places[i].Text == text)
			{
				return places[i];
			}
		}
		return null;
	}

	public static string Short(string body, int max = 40)
	{
		body = (body ?? "").Trim();
		if (body.Length > max)
		{
			return body.Substring(0, max - 1).TrimEnd() + ".";
		}
		return body;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;

namespace NemesisSystem;

internal static class P4SentAwayRules
{
	public const int AngryAt = 60;

	private static readonly Dictionary<string, string> _why = new Dictionary<string, string>();

	public const string AngryWhy = "you threw him out of your gang";

	public const string CalmWhy = "rode with your gang; you let him go on good terms";

	public static List<P4ExMember> Parse(string text)
	{
		List<P4ExMember> list = new List<P4ExMember>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('|');
			if (array2.Length >= 6 && array2[0].Length != 0)
			{
				P4ExMember p4ExMember = new P4ExMember();
				p4ExMember.Id = array2[0];
				p4ExMember.NemId = ((array2[1].Length > 0) ? array2[1] : null);
				p4ExMember.AcqId = ((array2[2].Length > 0) ? array2[2] : null);
				p4ExMember.Name = ((array2[3].Length > 0) ? array2[3] : "?");
				int.TryParse(array2[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
				p4ExMember.Grudge = Math.Max(0, Math.Min(100, result));
				p4ExMember.Salty = array2[5] == "1" || (array2[5] != "0" && p4ExMember.Grudge >= 60);
				long result2 = 0L;
				if (array2.Length > 6)
				{
					long.TryParse(array2[6], NumberStyles.Integer, CultureInfo.InvariantCulture, out result2);
				}
				p4ExMember.SentMin = result2;
				list.Add(p4ExMember);
			}
		}
		return list;
	}

	public static int HateFor(P4ExMember x)
	{
		if (!x.Salty)
		{
			return 0;
		}
		return Math.Max(0, Math.Min(100, x.Grudge));
	}

	public static string Marker(string id)
	{
		return "[ex:" + (id ?? "?") + "]";
	}

	public static bool HasMarker(List<HistoryEntry> log, string marker)
	{
		if (log == null)
		{
			return false;
		}
		for (int i = 0; i < log.Count; i++)
		{
			if (log[i] != null && log[i].Text != null && log[i].Text.IndexOf(marker, StringComparison.Ordinal) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static void SetSummary(string recId, bool angry)
	{
		if (!string.IsNullOrEmpty(recId))
		{
			lock (_why)
			{
				_why[recId] = (angry ? "you threw him out of your gang" : "rode with your gang; you let him go on good terms");
			}
		}
	}

	public static string Summary(string recId)
	{
		if (string.IsNullOrEmpty(recId))
		{
			return null;
		}
		lock (_why)
		{
			if (_why.Count == 0 || !_why.TryGetValue(recId, out var value))
			{
				return null;
			}
			return value;
		}
	}

	public static bool AngryLine(string text)
	{
		return text?.StartsWith("SENT AWAY from your gang", StringComparison.Ordinal) ?? false;
	}

	public static string HistoryLine(P4ExMember x)
	{
		if (!x.Salty)
		{
			return "Sent away from your gang on good terms (grudge " + x.Grudge + ")";
		}
		return "SENT AWAY from your gang and left angry (grudge " + x.Grudge + ") - swore to get even";
	}
}

using System;
using System.Collections.Generic;
using System.Text;

namespace OutfitMod;

public sealed class TieStat
{
	public int Ok;

	public int Fail;

	public readonly Dictionary<string, int> Reasons = new Dictionary<string, int>();

	public static string Bucket(string why)
	{
		if (string.IsNullOrEmpty(why))
		{
			return "other";
		}
		string w = why.ToLowerInvariant();
		if (w.StartsWith("tied", StringComparison.Ordinal) || w.Contains("hogtied+registered"))
		{
			return "ok";
		}
		if (w.Contains("dead") || w.Contains("gone") || w.Contains("killed"))
		{
			return "captive dead or gone";
		}
		if (w.Contains("reach"))
		{
			return "could not reach him";
		}
		if (w.Contains("did not take"))
		{
			return "tie did not take";
		}
		if (w.Contains("hostage said no"))
		{
			return "Hostage refused";
		}
		if (w.Contains("recalled"))
		{
			return "rider recalled";
		}
		if (w.Contains("broke off") || w.Contains("dangerous"))
		{
			return "broke off";
		}
		if (w.Contains("too long") || w.Contains("timed out"))
		{
			return "timeout";
		}
		return "other";
	}

	public string Add(string why)
	{
		string b = Bucket(why);
		if (b == "ok")
		{
			Ok++;
		}
		else
		{
			Fail++;
			Reasons.TryGetValue(b, out var i);
			Reasons[b] = i + 1;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("[TIESTAT] ok=").Append(Ok).Append(" fail=")
			.Append(Fail);
		if (Fail > 0)
		{
			sb.Append(" (success ").Append(Ok * 100 / Math.Max(1, Ok + Fail)).Append("%) why:");
			foreach (KeyValuePair<string, int> kv in Reasons)
			{
				sb.Append(' ').Append(kv.Key).Append('=')
					.Append(kv.Value);
			}
		}
		return sb.ToString();
	}
}

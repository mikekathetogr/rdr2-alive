using System;
using System.Collections.Generic;

namespace WoundsMod;

public static class WoundLabel
{
	public static string PlainEffect(IEnumerable<WoundType> types, bool legBroken)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		if (types != null)
		{
			using IEnumerator<WoundType> enumerator = types.GetEnumerator();
			while (enumerator.MoveNext())
			{
				switch (enumerator.Current)
				{
				case WoundType.Heart:
					flag = true;
					break;
				case WoundType.Aorta:
					flag2 = true;
					break;
				case WoundType.NeckArtery:
					flag3 = true;
					break;
				case WoundType.FemoralArtery:
					flag4 = true;
					break;
				case WoundType.Lung:
					flag5 = true;
					break;
				case WoundType.Liver:
				case WoundType.Kidney:
				case WoundType.Spleen:
				case WoundType.VenaCava:
					flag6 = true;
					break;
				case WoundType.Stomach:
				case WoundType.Gut:
				case WoundType.Bladder:
					flag7 = true;
					break;
				}
			}
		}
		if (flag)
		{
			return "heart: keeps going ~10 s on the oxygen in his brain, then collapses";
		}
		if (flag2)
		{
			return "aorta: collapses within ~15 s";
		}
		if (flag3)
		{
			return "carotid: weak in ~20 s, out in ~35 s";
		}
		if (flag4)
		{
			return "femoral artery: fights on, out in about a minute";
		}
		if (legBroken)
		{
			return "leg bone broken: can't stand";
		}
		if (flag5)
		{
			return "lung: fights on, short of breath over minutes";
		}
		if (flag6)
		{
			return "liver/spleen/kidney: fast internal bleed, fights on for now";
		}
		if (flag7)
		{
			return "gut: barely felt on adrenaline, bleeds inside - sways, stumbles, collapses in minutes untreated";
		}
		return "flesh: barely felt on adrenaline, fights on";
	}

	public static string CardTrack(string lastTrack, IEnumerable<string> woundTracks)
	{
		if (!string.IsNullOrEmpty(lastTrack))
		{
			return lastTrack;
		}
		if (woundTracks == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (string woundTrack in woundTracks)
		{
			if (!string.IsNullOrEmpty(woundTrack) && !list.Contains(woundTrack))
			{
				list.Add(woundTrack);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return string.Join("  ", list);
	}

	public static bool AllowsSkull(BodyPart part, string entryOrTrack)
	{
		switch (part)
		{
		case BodyPart.Neck:
			return false;
		default:
			return false;
		case BodyPart.Head:
		{
			if (string.IsNullOrEmpty(entryOrTrack))
			{
				return true;
			}
			string text = entryOrTrack.ToLowerInvariant();
			if (text.IndexOf("neck", StringComparison.Ordinal) >= 0)
			{
				return false;
			}
			if (text.IndexOf("trapezius", StringComparison.Ordinal) >= 0)
			{
				return false;
			}
			if (text.IndexOf("scapula", StringComparison.Ordinal) >= 0)
			{
				return false;
			}
			return true;
		}
		}
	}

	public static string FractureBone(BodyPart part, string entryOrTrack)
	{
		if (!AllowsSkull(part, entryOrTrack))
		{
			if (part == BodyPart.Neck || (!string.IsNullOrEmpty(entryOrTrack) && entryOrTrack.ToLowerInvariant().IndexOf("neck", StringComparison.Ordinal) >= 0))
			{
				return "neck";
			}
			if (!string.IsNullOrEmpty(entryOrTrack) && (entryOrTrack.ToLowerInvariant().IndexOf("trapezius", StringComparison.Ordinal) >= 0 || entryOrTrack.ToLowerInvariant().IndexOf("scapula", StringComparison.Ordinal) >= 0))
			{
				return "trapezius";
			}
			return "bone";
		}
		if (part == BodyPart.Head)
		{
			return "skull";
		}
		return "bone";
	}
}

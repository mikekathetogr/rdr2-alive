using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class ParleyOffer
{
	public sealed class LineGate
	{
		private readonly Dictionary<string, int> _at = new Dictionary<string, int>();

		public int RepeatMs = 15000;

		public bool Allow(string key, int nowMs)
		{
			if (_at.TryGetValue(key, out var t) && nowMs - t < RepeatMs && nowMs - t >= 0)
			{
				return false;
			}
			if (_at.Count >= 64)
			{
				_at.Clear();
			}
			_at[key] = nowMs;
			return true;
		}
	}

	public static string Run(IPersonSink sink, ParleyOfferArgs a)
	{
		if (a.MenuMode)
		{
			if (a.OfferJob)
			{
				sink.Show("job", "Offer a job ($" + a.JobPayDollars + "/day)", a.DoJob, a.TurnEnabled);
			}
			sink.Show("talk", "Talk business", a.OpenMenu);
			return a.Title;
		}
		if (a.LegacyOpen)
		{
			sink.Show("tribute", "Pay tribute ($" + a.TributeDollars + ")", a.DoTribute, a.PurseCents >= (long)a.TributeDollars * 100L);
			sink.Show("truce", "Ask for a truce", a.DoTruce);
			sink.Show("job", "Offer a job ($" + a.JobPayDollars + "/day)", a.DoJob, a.TurnEnabled);
			if (a.ParleyWar)
			{
				sink.Show("war", a.AtWar ? "Already at war" : "Start a war", a.DoWar, !a.AtWar);
			}
			return a.Title;
		}
		sink.Show("talk", "Talk business", a.OpenLegacy);
		return a.Title;
	}

	public static string OfferedLine(string who, string gang, string via, int ped, float dist)
	{
		return "PARLEY Talk business OFFERED to " + who + " (" + gang + ", gang read from " + via + ") ped=" + ped + " d=" + dist.ToString("0.0", CultureInfo.InvariantCulture) + " m";
	}

	public static string RefusedLine(string who, int ped, string why)
	{
		return "PARLEY Talk business REFUSED for " + (string.IsNullOrEmpty(who) ? ("ped " + ped) : (who + " (ped " + ped + ")")) + ": " + why;
	}

	public static string SlotTakenLine(string place, bool lockOnGroupShown, bool keyUsedElsewhere, bool otherSlotFree)
	{
		string who = (lockOnGroupShown ? "the game's lock-on group for him owns the active slot" : (keyUsedElsewhere ? "another visible prompt already uses G" : "the game did not draw it"));
		return "PARLEY Talk business REFUSED a slot: " + who + " (tried " + place + ")" + (otherSlotFree ? "; retrying in the lock-on group" : "; no other slot is free, will retry when his group shows");
	}
}

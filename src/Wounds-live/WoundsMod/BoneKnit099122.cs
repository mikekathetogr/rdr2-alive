using System;
using System.Collections.Generic;
using System.Linq;

namespace WoundsMod;

// 0.9.9.122 (Mike 13 Dec 01:52 Q22: "does sleeping fix the legs? also with upgrades can my guys take care of me?").
// Broken bones now knit by themselves over game days: splinted, 3 game days; not splinted, about 7 (a shattered bone takes
// longer). In your camp it goes 1.5x faster, and sleeping in camp 2.5x. A line tells you when a bone has knit.
// Camp medic: when you're in your camp with your men there (Outfit's CampHere bus), they patch you up with your own kit -
// stop bleeding, splint, clean, stabilize - about once a minute, no animation. Wounds stays master of the body; Outfit
// only says who's in camp. Kill switches: Wounds.ini [Bones] KnitOverDays=false, [Bones] CampMedic=false.
public sealed partial class WoundsScript
{
	private long _knitClock099122 = -1;

	private int _knitNext099122;

	private int _medicNext099122;

	private int CampHere099122(int ped)
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.CampHere") is Func<int, int> f)
			{
				return f(ped);
			}
		}
		catch
		{
		}
		return -1;
	}

	private void BoneKnitTick099122(int now)
	{
		if (now < _knitNext099122)
		{
			return;
		}
		_knitNext099122 = now + 2000;
		if (Cfg.KnitOverDays099122)
		{
			long clock = ReadGameClockMin();
			if (clock >= 0)
			{
				if (_knitClock099122 < 0 || clock < _knitClock099122)
				{
					_knitClock099122 = clock;
				}
				else
				{
					long delta = Math.Min(10080L, clock - _knitClock099122);
					_knitClock099122 = clock;
					if (delta > 0)
					{
						Knit099122(delta);
					}
				}
			}
		}
		if (Cfg.CampMedic099122 && now >= _medicNext099122)
		{
			_medicNext099122 = now + 60000;
			CampMedic099122();
		}
	}

	private void Knit099122(long delta)
	{
		int campMen = CampHere099122(_player);
		bool sleep = delta >= 60;
		float mult = (campMen >= 0) ? (sleep ? 2.5f : 1.5f) : 1f;
		foreach (Patient p in Patients.Values.ToList())
		{
			if (p == null || p.State == PatientState.Dead || p.Wounds == null)
			{
				continue;
			}
			float pm = p.IsPlayer ? mult : 1f;
			foreach (Wound w in p.Wounds.Where((Wound x) => x != null && x.Type == WoundType.Fracture && !x.LimbLost).ToList())
			{
				float rate = (w.Splinted ? 1f : 0.43f) * (w.Shattered ? 0.6f : 1f);
				w.KnitMin += (float)delta * pm * rate;
				if (w.KnitMin >= Cfg.KnitDays099122 * 1440f)
				{
					p.Wounds.Remove(w);
					Log.Info("[KNIT] ped " + p.Ped + (p.IsPlayer ? " (you)" : "") + ": broken " + Names.Part(w.Part) + " knit after " + (w.KnitMin / 1440f).ToString("0.0") + " effective game days");
					if (p.IsPlayer)
					{
						Hint("Your broken " + Names.Part(w.Part).ToLowerInvariant() + " has knit.");
					}
				}
			}
			if (p.IsPlayer && delta >= 60)
			{
				int n = p.Wounds.Count((Wound x) => x != null && x.Type == WoundType.Fracture);
				if (n > 0)
				{
					Log.Info("[KNIT] you slept/waited " + delta + " game min" + ((campMen >= 0) ? " in camp (x" + mult.ToString("0.0") + ")" : "") + " - " + n + " broken bone(s) still knitting");
				}
			}
		}
	}

	private void CampMedic099122()
	{
		if (_action != null || !Patients.TryGetValue(_player, out Patient p) || p == null || p.State == PatientState.Dead)
		{
			return;
		}
		int men = CampHere099122(_player);
		if (men <= 0)
		{
			return;
		}
		List<TreatOption> plan;
		string miss;
		try
		{
			plan = FirstAidPlan099120(p, self: false, out miss);
		}
		catch (Exception ex)
		{
			Log.Dbg("camp medic plan: " + ex.Message);
			return;
		}
		if (plan.Count == 0)
		{
			return;
		}
		List<string> done = new List<string>();
		Rules r = RulesFor(p);
		foreach (TreatOption o in plan)
		{
			try
			{
				Treatment.Apply(p, o, r, Sup);
				done.Add(o.Label);
			}
			catch (Exception ex2)
			{
				Log.Dbg("camp medic apply " + o.Label + ": " + ex2.Message);
			}
		}
		if (done.Count > 0)
		{
			Hint("Your men patch you up in camp: " + string.Join(", ", done) + "." + ((miss != null) ? (" " + miss) : ""));
			Log.Info("[CAMPMEDIC] " + men + " men in camp treated you: " + string.Join(", ", done) + ((miss != null) ? (" | " + miss) : ""));
		}
	}
}
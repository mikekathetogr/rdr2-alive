using System;
using System.Collections.Generic;
using System.Globalization;

namespace HostageMod;

internal static class HoldUpWounds
{
	private sealed class C
	{
		public float V;

		public string Why;

		public int At;
	}

	private static readonly Dictionary<int, C> _cache = new Dictionary<int, C>();

	private static readonly Dictionary<int, string> _lastWhy = new Dictionary<int, string>();

	private static readonly HashSet<string> Organs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"Head", "Heart", "Aorta", "Lung", "Liver", "Kidney", "Stomach", "Gut", "Spine", "Spleen",
		"VenaCava", "Bladder"
	};

	private static readonly HashSet<string> Arteries = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "NeckArtery", "FemoralArtery", "BrachialArtery" };

	public static float Condition(Config cfg, int ped, int now, out string why)
	{
		why = null;
		if (!cfg.WcEnabled)
		{
			return -1f;
		}
		if (_cache.TryGetValue(ped, out var c) && now - c.At < cfg.WcCacheMs && now >= c.At)
		{
			why = c.Why;
			return c.V;
		}
		string q = null;
		if (!WoundsBridge.Available())
		{
			return -1f;
		}
		try
		{
			q = WoundsBridge.Query(ped);
		}
		catch
		{
		}
		if (q == null)
		{
			return -1f;
		}
		float v;
		string w;
		if (q.Length == 0)
		{
			v = 1f;
			w = "no wounds";
		}
		else
		{
			v = Score(cfg, q, out w);
		}
		_cache[ped] = new C
		{
			V = v,
			Why = w,
			At = now
		};
		why = w;
		return v;
	}

	public static void LogIfChanged(int ped, float v, string why, string who)
	{
		if (why != null && (!_lastWhy.TryGetValue(ped, out var old) || !(old == why)))
		{
			_lastWhy[ped] = why;
			Log.Info("holdup: condition " + who + " = " + v.ToString("0.00", CultureInfo.InvariantCulture) + " (" + why + ")");
		}
	}

	private static float Score(Config cfg, string q, out string why)
	{
		float blood = 100f;
		bool cant = false;
		bool down = false;
		bool uncon = false;
		string cantWhy = null;
		int organ = 0;
		int artery = 0;
		int limb = 0;
		int legs = 0;
		int frac = 0;
		int conc = 0;
		int treated = 0;
		string[] array = q.Split(';');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq <= 0)
			{
				continue;
			}
			string i = part.Substring(0, eq);
			string val = part.Substring(eq + 1);
			switch (i)
			{
			case "blood":
				float.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out blood);
				break;
			case "cantstand":
				cant = val == "1";
				break;
			case "cantstandwhy":
				cantWhy = val;
				break;
			case "down":
				down = val == "1";
				break;
			case "unconscious":
				uncon = val == "1";
				break;
			case "wounds":
			{
				if (val.Length == 0)
				{
					break;
				}
				string[] array2 = val.Split('|');
				foreach (string wd in array2)
				{
					int at = wd.IndexOf('@');
					if (at > 0)
					{
						string type = wd.Substring(0, at);
						string rest = wd.Substring(at + 1);
						int plus = rest.IndexOf('+');
						string bodyPart = ((plus >= 0) ? rest.Substring(0, plus) : rest);
						if (rest.Contains("+bandaged") || rest.Contains("+tourniquet") || rest.Contains("+sealed") || rest.Contains("+splinted"))
						{
							treated++;
						}
						if (Organs.Contains(type))
						{
							organ++;
						}
						else if (Arteries.Contains(type))
						{
							artery++;
						}
						else if (type.Equals("Fracture", StringComparison.OrdinalIgnoreCase))
						{
							frac++;
						}
						else if (type.Equals("Concussion", StringComparison.OrdinalIgnoreCase))
						{
							conc++;
						}
						if (bodyPart.Contains("Thigh") || bodyPart.Contains("Calf") || bodyPart.Contains("Foot") || bodyPart.Contains("Leg"))
						{
							limb++;
							legs++;
						}
						else if (bodyPart.Contains("Arm") || bodyPart.Contains("Hand"))
						{
							limb++;
						}
					}
				}
				break;
			}
			}
		}
		float loss = Math.Max(0f, 100f - blood);
		int shock = ((loss < cfg.WcShock2) ? 1 : ((loss < cfg.WcShock3) ? 2 : ((loss < cfg.WcShock4) ? 3 : 4)));
		float treatMult = ((treated > 0) ? cfg.WcTreatedMult : 1f);
		float drop = loss * cfg.WcBloodPerPct + (float)(shock - 1) * cfg.WcShockStep + ((float)organ * cfg.WcOrgan + (float)artery * cfg.WcArtery + (float)frac * cfg.WcFracture + (float)limb * cfg.WcLimb + (float)legs * cfg.WcLegExtra + (float)conc * cfg.WcConcussion) * treatMult + (cant ? cfg.WcCantStand : 0f) + (down ? cfg.WcDown : 0f) + (uncon ? 1f : 0f);
		float v = Math.Max(0f, Math.Min(1f, 1f - drop));
		List<string> f = new List<string>();
		if (loss > 0.5f)
		{
			f.Add("blood -" + loss.ToString("0", CultureInfo.InvariantCulture) + "% shock " + (new string[4] { "I", "II", "III", "IV" })[shock - 1]);
		}
		if (organ > 0)
		{
			f.Add(organ + " organ");
		}
		if (artery > 0)
		{
			f.Add(artery + " artery");
		}
		if (frac > 0)
		{
			f.Add(frac + " fracture");
		}
		if (limb > 0)
		{
			f.Add(limb + " limb" + ((legs > 0) ? (" (" + legs + " leg)") : ""));
		}
		if (conc > 0)
		{
			f.Add("concussed");
		}
		if (treated > 0)
		{
			f.Add(treated + " treated");
		}
		if (cant)
		{
			f.Add("can't stand" + (string.IsNullOrEmpty(cantWhy) ? "" : (" (" + cantWhy + ")")));
		}
		if (down)
		{
			f.Add("down");
		}
		if (uncon)
		{
			f.Add("unconscious");
		}
		why = ((f.Count == 0) ? "unhurt" : string.Join(", ", f));
		return v;
	}
}

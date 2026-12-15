using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WoundsMod;

// 0.9.9.93+ (Mike 22:57 "drugs i want full cover"): pure drug model, no game calls (unit-testable).
// Every vanilla consumable you use is mapped to a substance (1899 patent medicines really were opium / alcohol / cocaine):
//   whiskey, gin, rum, brandy, moonshine, pirate rum, bitters -> ALCOHOL      health cures, tonics -> OPIATE (laudanum)
//   cocaine chewing gum -> COCAINE    chewing tobacco -> TOBACCO    coffee -> CAFFEINE    ginseng -> GINSENG    snake oil -> SNAKE OIL
// Each use adds to a blood LEVEL that halves on its own clock (alcohol 20 min, opiate 30, cocaine 8, tobacco 10 ...).
// Step b (0.9.9.93): effects from the level (pain relief here is ON TOP of the existing short tonic/whiskey windows, so it is kept small). Step c-d: TOLERANCE (works less) and DEPENDENCY -> WITHDRAWAL.
// Step e: OVERDOSE (opiate, worse with alcohol) -> slow breathing -> blackout -> death unless revived.
internal enum Sub
{
	Alcohol,
	Opiate,
	Cocaine,
	Tobacco,
	Caffeine,
	Ginseng,
	SnakeOil,
	Chloral,
	Strychnine,
	Digitalis,
	Quinine
}

internal sealed class DrugState
{
	public const int N = 11;

	public float[] Level = new float[N];

	public float[] Tol = new float[N];

	public float[] Dep = new float[N];

	public float[] Peak = new float[N];

	public float CrashLeftSec;

	public float OdSec;

	// 0.9.9.102: body load - what tonics and drugs take out of the liver and heart; drains over game days
	public float Body;

	public string Save()
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < N; i++)
		{
			sb.Append(((Sub)i).ToString()).Append('=').Append(Level[i].ToString("0.###", CultureInfo.InvariantCulture)).Append(',')
				.Append(Tol[i].ToString("0.###", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(Dep[i].ToString("0.###", CultureInfo.InvariantCulture))
				.Append('\n');
		}
		sb.Append("Load=").Append(Body.ToString("0.###", CultureInfo.InvariantCulture)).Append('\n');
		return sb.ToString();
	}

	public static DrugState Load(string text)
	{
		DrugState s = new DrugState();
		foreach (string raw in (text ?? "").Split('\n'))
		{
			string l = raw.Trim();
			int eq = l.IndexOf('=');
			if (eq > 0 && l.Substring(0, eq) == "Load" && float.TryParse(l.Substring(eq + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var ld))
			{
				s.Body = Math.Max(0f, Math.Min(15f, ld));
				continue;
			}
			if (eq <= 0 || !Enum.TryParse<Sub>(l.Substring(0, eq), out var sub))
			{
				continue;
			}
			string[] p = l.Substring(eq + 1).Split(',');
			if (p.Length >= 3 && float.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var lv) && float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var tl) && float.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var dp))
			{
				s.Level[(int)sub] = Math.Max(0f, Math.Min(20f, lv));
				s.Tol[(int)sub] = Math.Max(0f, Math.Min(10f, tl));
				s.Dep[(int)sub] = Math.Max(0f, Math.Min(10f, dp));
			}
		}
		return s;
	}
}

internal struct DrugFx
{
	public float PainMask;

	public float BlackoutMask;

	public float BleedMult;

	public float StaminaPerSec;

	public float Sway;

	public bool Steady;

	public float Withdrawal;

	public Sub WithdrawalFrom;

	public float Breathing;

	public bool Crash;

	public bool Nausea;

	public bool SeizureRisk;

	public int WdMask;

	// 0.9.9.102 body load: 0 fine, 1 strained, 2 liver swelling / jaundiced, 3 liver failing
	public int Organ;

	public float HealMult;

	// 0.9.9.99
	public bool Convulse;

	public int DigiToxic;

	public bool Cinchonism;
}

internal static class DrugCore
{
	// 0.9.9.95: GAME minutes (Mike 23:28 yes to the game clock; 1 game hour = 2 real minutes). Real-life half-lives:
	// alcohol ~1 drink an hour, morphine 2-3 h, cocaine ~1 h, nicotine ~2 h, caffeine ~5 h, ginseng elixir = alcohol, snake oil (camphor) ~1 h.
	// 0.9.9.99 doctor drugs appended: chloral hydrate (trichloroethanol ~9 h), strychnine ~10 h, digitalis (digitoxin, days), quinine ~11 h
	public static readonly float[] HalfLifeMin = new float[11] { 60f, 150f, 60f, 120f, 300f, 60f, 60f, 540f, 600f, 7200f, 660f };

	// cocaine comedown: about 1.5 game hours (3 real minutes)
	public const float CrashGameSec = 5400f;

	public static readonly float[] TolGain = new float[11] { 0.1f, 0.2f, 0.15f, 0.1f, 0.05f, 0.05f, 0.1f, 0.15f, 0f, 0f, 0f };

	// 0.9.9.97 dependency per dose (alcohol, opiate, cocaine, tobacco, caffeine, ginseng, snake oil): hooked at 1.5, so roughly
	// 19 drinks, 8 laudanum doses, 5 cocaine gums, 8 chews or 30 coffees spread over a few game days. Fades about 5 game days once clean.
	public static readonly float[] DepGain = new float[11] { 0.08f, 0.2f, 0.3f, 0.2f, 0.05f, 0f, 0f, 0.15f, 0f, 0f, 0f };

	// withdrawal starts below this level (alcohol, opiate, cocaine, tobacco, caffeine)
	public static readonly float[] WdAt = new float[5] { 0.1f, 0.2f, 0.3f, 0.2f, 0.2f };

	// withdrawal picture: alcohol = the shakes; opiate = sweats, aches, cramps (pain feels worse); cocaine = flat and drained;
	// tobacco = jumpy; caffeine = headache, tired
	public static readonly float[] WdSway = new float[5] { 0.4f, 0.25f, 0f, 0.1f, 0f };

	public static readonly float[] WdStamina = new float[5] { 0.4f, 0.8f, 0.8f, 0.2f, 0.3f };

	public static readonly float[] WdPain = new float[5] { 2f, 6f, 0f, 0f, 1f };

	// tolerance fades over about 3 game days, dependency over about 3 game days once clean (withdrawal 5-10 days)
	public const float TolHalfLifeMin = 4320f;

	public const float DepHalfLifeMin = 7200f;

	public const float HookedAt = 1.5f;

	// 0.9.9.102 body load per dose: what each substance takes out of the liver (alcohol, opium, chloral, quinine) or heart (stimulants, digitalis)
	public static readonly float[] LoadGain = new float[11] { 0.15f, 0.35f, 0.5f, 0.03f, 0.02f, 0.2f, 0.35f, 0.4f, 0.6f, 0.5f, 0.15f };

	public const float LoadHalfLifeMin = 2880f;

	public static readonly float[] LoadAt = new float[3] { 2.5f, 6f, 10f };

	public static bool BodyLoad = true;

	public static Sub? Map(string item, out float dose)
	{
		dose = 1f;
		string n = (item ?? "").ToUpperInvariant();
		if (n.Contains("COCAINE"))
		{
			return Sub.Cocaine;
		}
		if (n.Contains("TOBACCO"))
		{
			dose = n.Contains("POTENT") ? 1.5f : 1f;
			return Sub.Tobacco;
		}
		if (n.Contains("COFFEE"))
		{
			return Sub.Caffeine;
		}
		if (n.Contains("GINSENG"))
		{
			return Sub.Ginseng;
		}
		if (n.Contains("SNAKE_OIL"))
		{
			dose = (n.Contains("POTENT") || n.Contains("SPECIAL")) ? 1.5f : 1f;
			return Sub.SnakeOil;
		}
		if (n.Contains("MOONSHINE"))
		{
			dose = 1.5f;
			return Sub.Alcohol;
		}
		if (n.Contains("WHISKEY") || n.Contains("GIN") || n.Contains("RUM") || n.Contains("BRANDY"))
		{
			return Sub.Alcohol;
		}
		if (n.Contains("RESTORATIVE"))
		{
			dose = 0.5f;
			return Sub.Alcohol;
		}
		if (n.Contains("MEDICINE") || n.Contains("TONIC"))
		{
			dose = (n.Contains("SPECIAL") && n.Contains("MEDICINE")) ? 2f : (n.Contains("POTENT") ? 1.5f : 1f);
			return Sub.Opiate;
		}
		return null;
	}

	public static void Use(DrugState s, Sub sub, float dose, bool habit)
	{
		int i = (int)sub;
		s.Level[i] = Math.Min(20f, s.Level[i] + dose);
		s.Peak[i] = Math.Max(s.Peak[i], s.Level[i]);
		if (BodyLoad)
		{
			s.Body = Math.Min(15f, s.Body + dose * LoadGain[i]);
		}
		if (Realism && (sub == Sub.Ginseng || sub == Sub.SnakeOil))
		{
			s.Level[0] = Math.Min(20f, s.Level[0] + dose * ((sub == Sub.Ginseng) ? 0.5f : 0.3f));
		}
		if (habit)
		{
			s.Tol[i] = Math.Min(10f, s.Tol[i] + dose * TolGain[i]);
			s.Dep[i] = Math.Min(10f, s.Dep[i] + dose * DepGain[i]);
		}
	}

	private static float Halve(float v, float minutes, float halfLife)
	{
		return v * (float)Math.Pow(0.5, minutes / Math.Max(0.1f, halfLife));
	}

	// Advance time. Returns true when a cocaine crash starts.
	public static bool Decay(DrugState s, float minutes)
	{
		bool crash = false;
		for (int i = 0; i < DrugState.N; i++)
		{
			s.Level[i] = Halve(s.Level[i], minutes, HalfLifeMin[i]);
			if (s.Level[i] < 0.01f)
			{
				s.Level[i] = 0f;
			}
			s.Tol[i] = Halve(s.Tol[i], minutes, TolHalfLifeMin);
			if (s.Level[i] < 0.3f)
			{
				s.Dep[i] = Halve(s.Dep[i], minutes, DepHalfLifeMin);
			}
		}
		s.Body = Halve(s.Body, minutes, LoadHalfLifeMin);
		if (s.Body < 0.01f)
		{
			s.Body = 0f;
		}
		int c = 2;
		if (s.Peak[c] >= 0.8f && s.Level[c] < 0.3f)
		{
			s.Peak[c] = 0f;
			s.CrashLeftSec = CrashGameSec;
			crash = true;
		}
		if (s.Level[c] < 0.3f && s.Peak[c] < 0.8f)
		{
			s.Peak[c] = s.Level[c];
		}
		if (s.CrashLeftSec > 0f)
		{
			s.CrashLeftSec = Math.Max(0f, s.CrashLeftSec - minutes * 60f);
		}
		return crash;
	}

	public static float Eff(DrugState s, Sub sub, bool habit)
	{
		int i = (int)sub;
		return habit ? (s.Level[i] / (1f + s.Tol[i])) : s.Level[i];
	}

	public static bool Realism = true;

	public static DrugFx Compute(DrugState s, bool habit, bool overdose)
	{
		DrugFx fx = default(DrugFx);
		fx.BleedMult = 1f;
		float al = Eff(s, Sub.Alcohol, habit);
		float op = Eff(s, Sub.Opiate, habit);
		float co = Eff(s, Sub.Cocaine, habit);
		float tb = Eff(s, Sub.Tobacco, habit);
		fx.PainMask += Math.Min(6f, 2f * al);
		fx.Sway += Math.Max(0f, (al - 1.5f) * 0.25f);
		fx.PainMask += Math.Min(10f, 4f * op);
		if (op >= 1f)
		{
			fx.StaminaPerSec -= 0.4f * op;
		}
		fx.Sway += Math.Max(0f, (op - 2f) * 0.2f);
		if (co >= 0.3f)
		{
			fx.StaminaPerSec += Math.Min(3f, 2f * co);
			fx.BlackoutMask += Math.Min(12f, 6f * co);
			fx.BleedMult *= 1f + Math.Min(0.3f, 0.12f * co);
		}
		if (s.CrashLeftSec > 0f)
		{
			fx.Crash = true;
			fx.StaminaPerSec -= 1f;
			fx.Sway += 0.15f;
		}
		if (!Realism)
		{
			if (tb >= 0.5f)
			{
				fx.Steady = true;
				fx.StaminaPerSec += 0.3f;
			}
		}
		else
		{
			// 0.9.9.96: nicotine only 'steadies' a man who is hooked (it stops his withdrawal jitters); a big chew when you're not
			// used to it makes you sick (nausea, dizzy). Otherwise a small lift.
			bool hookedTb = habit && s.Dep[3] >= HookedAt;
			if (tb >= 0.5f)
			{
				fx.StaminaPerSec += 0.3f;
				if (!hookedTb && s.Level[3] >= 1.2f && s.Tol[3] < 0.3f)
				{
					fx.Nausea = true;
					fx.Sway += 0.15f;
					fx.StaminaPerSec -= 0.5f;
				}
			}
			if (hookedTb && s.Level[3] >= 0.5f)
			{
				fx.Steady = true;
			}
			// caffeine: alertness only (no faint resistance); 3+ cups = jitters
			float cf = Eff(s, Sub.Caffeine, habit);
			if (cf >= 0.3f)
			{
				fx.StaminaPerSec += Math.Min(0.6f, 0.3f * cf);
			}
			if (cf >= 3f)
			{
				fx.Sway += 0.1f;
			}
			// ginseng elixir: mild lift (its alcohol is counted by Map/Use)
			float gs = Eff(s, Sub.Ginseng, habit);
			if (gs >= 0.3f)
			{
				fx.StaminaPerSec += Math.Min(0.4f, 0.2f * gs);
			}
			// snake oil: camphor = mild stimulant; several doses = camphor poisoning (seizure risk)
			float so = Eff(s, Sub.SnakeOil, habit);
			if (so >= 0.3f)
			{
				fx.StaminaPerSec += Math.Min(0.8f, 0.4f * so);
			}
			if (s.Level[6] >= 3f)
			{
				fx.SeizureRisk = true;
			}
		}
		if (habit)
		{
			// 0.9.9.97: withdrawal starts once the level drops below WdAt (about 6 h after a laudanum dose, a few hours after
			// the last drink for a drinker, 1-2 h after cocaine) and grows with how hooked you are. Each drug has its own picture.
			for (int i = 0; i < 5; i++)
			{
				if (s.Dep[i] < HookedAt || s.Level[i] >= WdAt[i])
				{
					continue;
				}
				float w = Math.Max(0f, Math.Min(1f, (s.Dep[i] - HookedAt) / 2.5f + 0.25f));
				fx.WdMask |= 1 << i;
				fx.Sway += WdSway[i] * w;
				fx.StaminaPerSec -= WdStamina[i] * w;
				fx.PainMask -= WdPain[i] * w;
				if (w > fx.Withdrawal)
				{
					fx.Withdrawal = w;
					fx.WithdrawalFrom = (Sub)i;
				}
			}
		}
		// 0.9.9.99 doctor drugs
		float ch = Eff(s, Sub.Chloral, habit);
		if (ch >= 0.3f)
		{
			// chloral hydrate: sedative-hypnotic - drowsy, dulled, heavy-handed
			fx.StaminaPerSec -= Math.Min(1.5f, 0.5f * ch);
			fx.PainMask += Math.Min(4f, 2f * ch);
			fx.Sway += Math.Max(0f, (ch - 1f) * 0.2f);
		}
		float st = s.Level[8];
		if (st >= 0.3f)
		{
			// strychnine tonic: small doses whip up the nerves, breathing and heart; big doses = convulsions
			fx.StaminaPerSec += Math.Min(1f, 0.5f * st);
			fx.BlackoutMask += Math.Min(6f, 3f * st);
			if (st >= 2.5f)
			{
				fx.Convulse = true;
			}
		}
		float dg = s.Level[9];
		if (dg >= 0.3f)
		{
			// digitalis: a stronger, slower heartbeat - holds your pressure up in shock. Narrow margin: 2 = poisoning, 3 = arrhythmia
			fx.BlackoutMask += Math.Min(6f, 5f * dg);
			if (dg >= 2f)
			{
				fx.DigiToxic = (dg >= 3f) ? 2 : 1;
				fx.Sway += 0.15f;
				fx.StaminaPerSec -= 0.4f;
			}
		}
		if (s.Level[10] >= 3f)
		{
			// quinine: too much = cinchonism (ringing ears, dizzy)
			fx.Cinchonism = true;
			fx.Sway += 0.15f;
		}
		if (overdose)
		{
			float opRaw = s.Level[1] / (1f + (habit ? s.Tol[1] : 0f));
			float alRaw = s.Level[0] / (1f + (habit ? s.Tol[0] : 0f));
			fx.Breathing = opRaw / 4f + ((alRaw >= 1f) ? (opRaw * alRaw * 0.08f) : 0f);
			// chloral adds to the breathing depression; with liquor it is the 'Mickey Finn'
			fx.Breathing += ch / 4f + ((alRaw >= 1f) ? (ch * alRaw * 0.1f) : 0f);
			// strychnine was the 1899 doctor's stimulant against opium poisoning
			fx.Breathing = Math.Max(0f, fx.Breathing - 0.3f * st);
			if (fx.Breathing >= 0.8f)
			{
				fx.Sway += 0.3f;
				fx.StaminaPerSec -= 0.5f;
			}
		}
		fx.HealMult = 1f;
		if (BodyLoad)
		{
			fx.Organ = (s.Body >= LoadAt[2]) ? 3 : ((s.Body >= LoadAt[1]) ? 2 : ((s.Body >= LoadAt[0]) ? 1 : 0));
			switch (fx.Organ)
			{
			case 1:
				fx.Sway += 0.05f;
				fx.HealMult = 0.85f;
				break;
			case 2:
				fx.Sway += 0.12f;
				fx.StaminaPerSec -= 0.3f;
				fx.HealMult = 0.7f;
				break;
			case 3:
				fx.Sway += 0.2f;
				fx.StaminaPerSec -= 0.6f;
				fx.HealMult = 0.5f;
				break;
			}
		}
		fx.Sway = Math.Min(1f, fx.Sway);
		return fx;
	}

	public static string Describe(DrugState s, bool habit)
	{
		List<string> parts = new List<string>();
		for (int i = 0; i < DrugState.N; i++)
		{
			if (s.Level[i] >= 0.05f || s.Tol[i] >= 0.05f || s.Dep[i] >= 0.05f)
			{
				parts.Add(((Sub)i).ToString().ToLowerInvariant() + " lvl " + s.Level[i].ToString("0.00", CultureInfo.InvariantCulture) + (habit ? (" tol " + s.Tol[i].ToString("0.00", CultureInfo.InvariantCulture) + " dep " + s.Dep[i].ToString("0.00", CultureInfo.InvariantCulture)) : ""));
			}
		}
		if (s.Body >= 0.05f)
		{
			parts.Add("body load " + s.Body.ToString("0.00", CultureInfo.InvariantCulture));
		}
		return (parts.Count == 0) ? "clean" : string.Join("; ", parts);
	}
}

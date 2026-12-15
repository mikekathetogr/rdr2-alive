using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WoundsMod;

public static class PotionRule0970
{
	public enum Kind
	{
		None,
		Regular,
		Potent
	}

	public sealed class State
	{
		public long RegularUntilMin;

		public long PotentUntilMin;

		public float Pending;

		public int PendingSinceMs;

		public int LastDeliverMs;

		public readonly Dictionary<uint, int> SuppressCount = new Dictionary<uint, int>();

		public readonly Dictionary<uint, int> SuppressAtMs = new Dictionary<uint, int>();

		public int Drinks;

		public int Ignored;

		public float Delivered;

		public float Rate;

		public bool HasPending => Pending > 0.0001f;

		public bool AnyEffect
		{
			get
			{
				if (RegularUntilMin == 0L)
				{
					return PotentUntilMin != 0;
				}
				return true;
			}
		}
	}

	public const float BleedEpsilon = 0.0001f;

	public static bool Enabled = true;

	public static string RegularItems = "CONSUMABLE_MEDICINE,CONSUMABLE_MEDICINE_USED";

	public static string PotentItems = "CONSUMABLE_POTENT_MEDICINE";

	public static float RegularMult = 2f;

	public static float PotentMult = 3f;

	public static float RegularHours = 24f;

	public static float PotentHours = 24f;

	public static float PotentBlood = 10f;

	public static float PotentBloodSec = 60f;

	public static int PotentBloodWaitSec = 600;

	public static bool BloodOnlyWhenNotBleeding = true;

	public static bool OldBandageBonus = false;

	public static bool PotentPainkiller = false;

	public static bool IgnoreSatchelTreatmentUse = true;

	public static int IgnoreWindowMs = 3000;

	public static int TonicReliefSec = 0;

	public static string TonicReliefItems = "CONSUMABLE_TONIC";

	public const int DefaultTonicReliefSec = 240;

	public const float DefaultRegularMult = 2f;

	public const float DefaultPotentMult = 3f;

	public const float DefaultHours = 24f;

	public const float DefaultPotentBlood = 10f;

	public const float DefaultPotentBloodSec = 60f;

	public static int PainkillerSecondsFor(string itemName, int cfgSeconds)
	{
		if (!Enabled || TonicReliefSec <= 0 || !InList(TonicReliefItems, itemName))
		{
			return cfgSeconds;
		}
		return TonicReliefSec;
	}

	public static uint Joaat(string s)
	{
		uint num = 0u;
		string text = (s ?? "").ToLowerInvariant();
		foreach (char c in text)
		{
			num += (byte)c;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	private static bool InList(string csv, string name)
	{
		if (string.IsNullOrWhiteSpace(csv) || string.IsNullOrWhiteSpace(name))
		{
			return false;
		}
		string[] array = csv.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (string.Equals(array[i].Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static Kind Classify(string itemName)
	{
		if (InList(PotentItems, itemName))
		{
			return Kind.Potent;
		}
		if (InList(RegularItems, itemName))
		{
			return Kind.Regular;
		}
		return Kind.None;
	}

	public static Kind ClassifyHash(uint hash)
	{
		KeyValuePair<string, Kind>[] array = new KeyValuePair<string, Kind>[2]
		{
			new KeyValuePair<string, Kind>(PotentItems, Kind.Potent),
			new KeyValuePair<string, Kind>(RegularItems, Kind.Regular)
		};
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<string, Kind> keyValuePair = array[i];
			if (string.IsNullOrWhiteSpace(keyValuePair.Key))
			{
				continue;
			}
			string[] array2 = keyValuePair.Key.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array2.Length; j++)
			{
				if (Joaat(array2[j].Trim()) == hash)
				{
					return keyValuePair.Value;
				}
			}
		}
		return Kind.None;
	}

	public static bool ActiveAt(long untilMin, long nowMin, float hours)
	{
		if (untilMin == 0L || nowMin < 0)
		{
			return false;
		}
		long num = untilMin - nowMin;
		if (num > 0)
		{
			return num <= (long)Math.Ceiling(hours * 60f) + 1;
		}
		return false;
	}

	public static float Mult(State s, long nowMin)
	{
		if (!Enabled || s == null)
		{
			return 1f;
		}
		float num = 1f;
		if (ActiveAt(s.PotentUntilMin, nowMin, PotentHours))
		{
			num = Math.Max(num, Math.Max(1f, PotentMult));
		}
		if (ActiveAt(s.RegularUntilMin, nowMin, RegularHours))
		{
			num = Math.Max(num, Math.Max(1f, RegularMult));
		}
		return num;
	}

	public static float Apply(float gated, float potionMult)
	{
		if (gated <= 0f)
		{
			return gated;
		}
		return gated * Math.Max(1f, potionMult);
	}

	public static void Drink(State s, Kind k, long nowMin, int nowMs)
	{
		if (s != null && k != 0)
		{
			s.Drinks++;
			if (k == Kind.Regular)
			{
				s.RegularUntilMin = nowMin + (long)Math.Ceiling(RegularHours * 60f);
			}
			if (k == Kind.Potent)
			{
				s.PotentUntilMin = nowMin + (long)Math.Ceiling(PotentHours * 60f);
				s.Pending = Math.Max(0f, PotentBlood);
				s.Rate = 0f;
				s.PendingSinceMs = nowMs;
				s.LastDeliverMs = nowMs;
			}
		}
	}

	public static float Deliver(State s, int nowMs, bool bleeding, bool alive, float blood, float bloodMax)
	{
		if (!Enabled || s == null || !s.HasPending)
		{
			return 0f;
		}
		if (nowMs - s.PendingSinceMs > Math.Max(1, PotentBloodWaitSec) * 1000)
		{
			s.Pending = 0f;
			return 0f;
		}
		int num = nowMs - s.LastDeliverMs;
		s.LastDeliverMs = nowMs;
		if (num <= 0)
		{
			return 0f;
		}
		if (num > 1000)
		{
			num = 1000;
		}
		if (!alive)
		{
			return 0f;
		}
		if (BloodOnlyWhenNotBleeding && bleeding)
		{
			return 0f;
		}
		float num2 = bloodMax - blood;
		if (num2 <= 0f)
		{
			return 0f;
		}
		float num3 = Math.Max(0f, PotentBlood) / Math.Max(1f, PotentBloodSec);
		if (s.Rate > 0f)
		{
			num3 = s.Rate;
		}
		float num4 = Math.Min(num3 * (float)num / 1000f, Math.Min(s.Pending, num2));
		if (num4 <= 0f)
		{
			return 0f;
		}
		s.Pending -= num4;
		if (s.Pending < 0.0001f)
		{
			s.Pending = 0f;
		}
		s.Delivered += num4;
		return num4;
	}

	public static void NoteSatchelUse(State s, uint hash, int nowMs)
	{
		if (s != null && Enabled && IgnoreSatchelTreatmentUse && ClassifyHash(hash) != 0)
		{
			if (s.SuppressAtMs.TryGetValue(hash, out var value) && nowMs - value > IgnoreWindowMs)
			{
				s.SuppressCount[hash] = 0;
			}
			s.SuppressCount.TryGetValue(hash, out var value2);
			s.SuppressCount[hash] = value2 + 1;
			s.SuppressAtMs[hash] = nowMs;
		}
	}

	public static int TakeSuppressed(State s, uint hash, int used, int nowMs)
	{
		if (s == null || !Enabled || !IgnoreSatchelTreatmentUse || used <= 0)
		{
			return 0;
		}
		if (!s.SuppressCount.TryGetValue(hash, out var value) || value <= 0)
		{
			return 0;
		}
		if (s.SuppressAtMs.TryGetValue(hash, out var value2) && nowMs - value2 > IgnoreWindowMs)
		{
			s.SuppressCount[hash] = 0;
			return 0;
		}
		int num = Math.Min(value, used);
		s.SuppressCount[hash] = value - num;
		s.Ignored += num;
		return num;
	}

	private static string F1(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private static string F2(float v)
	{
		return v.ToString("0.00", CultureInfo.InvariantCulture);
	}

	public static string LoadLine()
	{
		if (!Enabled)
		{
			return "[Potions] Enabled=false (0.9.9.69 tonic behaviour: Health Cure = +1 bandage, Potent Health Cure = painkiller)";
		}
		return "[Potions] Enabled=true Health Cure: blood regen x" + F2(RegularMult) + " for " + F1(RegularHours) + " game h; Potent Health Cure: regen x" + F2(PotentMult) + " for " + F1(PotentHours) + " game h + " + F1(PotentBlood) + " blood over " + F1(PotentBloodSec) + " s (only while not bleeding=" + BloodOnlyWhenNotBleeding + "); blood only: no bleed, clot, seal, timer or health change; OldBandageBonus=" + OldBandageBonus + " PotentPainkiller=" + PotentPainkiller + " IgnoreSatchelTreatmentUse=" + IgnoreSatchelTreatmentUse + " TonicReliefSeconds=" + TonicReliefSec + ((TonicReliefSec > 0) ? (" (" + TonicReliefItems + " only)") : " (off: [Tonics] PainkillerSeconds applies)");
	}

	public static string DryCheck(State live, long nowMin, int nowMs)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool enabled = Enabled;
		State s = new State();
		long num = 100000L;
		bool flag = Mult(s, num) == 1f;
		Drink(s, Kind.Regular, num, 0);
		bool flag2 = Mult(s, num + 60) == Math.Max(1f, RegularMult) && Mult(s, num + (long)Math.Ceiling(RegularHours * 60f) + 5) == 1f;
		Drink(s, Kind.Potent, num, 0);
		float num2 = Mult(s, num + 60);
		bool flag3 = num2 == Math.Max(Math.Max(1f, RegularMult), Math.Max(1f, PotentMult));
		bool flag4 = Apply(0f, 3f) == 0f;
		State s2 = new State();
		Drink(s2, Kind.Potent, num, 0);
		float num3 = Deliver(s2, 1000, bleeding: true, alive: true, 50f, 100f);
		float num4 = Deliver(s2, 2000, bleeding: false, alive: true, 50f, 100f);
		bool flag5 = (!BloodOnlyWhenNotBleeding || num3 == 0f) && (PotentBlood <= 0f || num4 > 0f);
		State s3 = new State();
		Drink(s3, Kind.Potent, num, 0);
		float num5 = 0f;
		float num6 = 99.5f;
		for (int i = 1; i <= 1200; i++)
		{
			float num7 = Deliver(s3, i * 100, bleeding: false, alive: true, num6, 100f);
			num6 += num7;
			num5 += num7;
		}
		bool flag6 = num5 <= 0.5001f;
		State s4 = new State();
		NoteSatchelUse(s4, Joaat("CONSUMABLE_MEDICINE"), 0);
		bool flag7 = !IgnoreSatchelTreatmentUse || (TakeSuppressed(s4, Joaat("CONSUMABLE_MEDICINE"), 1, 500) == 1 && TakeSuppressed(s4, Joaat("CONSUMABLE_MEDICINE"), 1, 600) == 0);
		bool flag8 = Classify("CONSUMABLE_POTENT_MEDICINE") != Kind.Regular && Classify("CONSUMABLE_WHISKEY") == Kind.None;
		bool flag9 = PainkillerSecondsFor("CONSUMABLE_POTENT_TONIC", 180) == 180 && PainkillerSecondsFor("CONSUMABLE_POTENT_MEDICINE", 180) == 180 && PainkillerSecondsFor("CONSUMABLE_TONIC", 180) == ((TonicReliefSec > 0) ? TonicReliefSec : 180);
		enabled = enabled && flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7 && flag8 && flag9;
		stringBuilder.Append(enabled ? "PASS potions: " : "FAIL potions: ");
		stringBuilder.Append("Enabled=").Append(Enabled).Append(" Health Cure regen x")
			.Append(F2(RegularMult))
			.Append("/")
			.Append(F1(RegularHours))
			.Append("h")
			.Append(" Potent regen x")
			.Append(F2(PotentMult))
			.Append("/")
			.Append(F1(PotentHours))
			.Append("h +")
			.Append(F1(PotentBlood))
			.Append(" blood/")
			.Append(F1(PotentBloodSec))
			.Append("s")
			.Append(" onlyWhenNotBleeding=")
			.Append(BloodOnlyWhenNotBleeding)
			.Append(" oldBandageBonus=")
			.Append(OldBandageBonus)
			.Append(" potentPainkiller=")
			.Append(PotentPainkiller)
			.Append(" ignoreSatchelUse=")
			.Append(IgnoreSatchelTreatmentUse);
		stringBuilder.Append(" | now: regen x").Append(F2(Mult(live, nowMin))).Append((live != null && live.RegularUntilMin != 0L) ? " (regular running)" : "")
			.Append((live != null && live.PotentUntilMin != 0L) ? " (potent running)" : "")
			.Append(", potent blood pending ")
			.Append(F2(live?.Pending ?? 0f));
		stringBuilder.Append(" | dry run (throw-away state): none x1=").Append(flag).Append(", regular x")
			.Append(F2(RegularMult))
			.Append(" then gone after ")
			.Append(F1(RegularHours))
			.Append("h=")
			.Append(flag2)
			.Append(", both = strongest only (x")
			.Append(F2(num2))
			.Append(")=")
			.Append(flag3)
			.Append(", gated x0 stays 0=")
			.Append(flag4)
			.Append(", +blood waits while bleeding=")
			.Append(flag5)
			.Append(", never above 100%=")
			.Append(flag6)
			.Append(", treatment use not a drink=")
			.Append(flag7)
			.Append(", items sorted=")
			.Append(flag8)
			.Append(", tonic relief only for the regular tonic (")
			.Append((TonicReliefSec > 0) ? (TonicReliefSec + " s") : "off, 180 s")
			.Append(")=")
			.Append(flag9);
		stringBuilder.Append(" | session: drinks ").Append(live?.Drinks ?? 0).Append(", treatment uses ignored ")
			.Append(live?.Ignored ?? 0)
			.Append(", potent blood added ")
			.Append(F2(live?.Delivered ?? 0f));
		stringBuilder.Append(" | blood only: nothing here writes a wound, bleed, seal, timer, health, weapon, ammo or price");
		return stringBuilder.ToString();
	}
}

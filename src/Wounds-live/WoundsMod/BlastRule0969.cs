using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WoundsMod;

public static class BlastRule0969
{
	public enum Band
	{
		None,
		Close,
		Mid,
		Far
	}

	public sealed class Item
	{
		public WoundType Type;

		public BodyPart Part;

		public float Severity = 1f;

		public string Bone = "";

		public string Track = "";
	}

	public sealed class Plan
	{
		public Band Band;

		public readonly List<Item> Items = new List<Item>();

		public bool GoesDown;

		public int Shrapnel;

		public bool Burns;

		public bool Fracture;
	}

	public static bool Enabled = true;

	public static bool Throw = false;

	public static bool Molotov = true;

	public static float CloseM = 4f;

	public static float MidM = 9f;

	public static int CloseShrapMin = 3;

	public static int CloseShrapMax = 5;

	public static int MidShrapMin = 1;

	public static int MidShrapMax = 3;

	public static float CloseBleed = 1.6f;

	public static float MidBleed = 1f;

	public static int CloseFracturePct = 35;

	public static int CloseDownSec = 15;

	public static float FallbackCloseDmg = 250f;

	public static float FallbackMidDmg = 80f;

	public const int DedupeMs = 1500;

	public const int RbfExplosion = 32;

	public const int ReviveSettleMs = 3000;

	public static readonly float[] ProbeRadii = new float[15]
	{
		1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f,
		12f, 14f, 16f, 20f, 25f
	};

	public static readonly uint WeaponExplosion = Joaat("WEAPON_EXPLOSION");

	public static readonly uint WeaponDynamite = Joaat("WEAPON_THROWN_DYNAMITE");

	public static readonly uint WeaponMolotov = Joaat("WEAPON_THROWN_MOLOTOV");

	public static readonly uint AmmoDynamite = Joaat("AMMO_DYNAMITE");

	public static readonly uint AmmoDynamiteVolatile = Joaat("AMMO_DYNAMITE_VOLATILE");

	public static readonly uint AmmoMolotov = Joaat("AMMO_MOLOTOV");

	public static readonly uint AmmoMolotovVolatile = Joaat("AMMO_MOLOTOV_VOLATILE");

	public static readonly BodyPart[] ShrapParts = new BodyPart[11]
	{
		BodyPart.Torso,
		BodyPart.Torso,
		BodyPart.LUpperArm,
		BodyPart.LForearm,
		BodyPart.RUpperArm,
		BodyPart.RForearm,
		BodyPart.LThigh,
		BodyPart.LCalf,
		BodyPart.RThigh,
		BodyPart.RCalf,
		BodyPart.Head
	};

	public static readonly BodyPart[] FractureParts = new BodyPart[8]
	{
		BodyPart.LUpperArm,
		BodyPart.LForearm,
		BodyPart.RUpperArm,
		BodyPart.RForearm,
		BodyPart.LThigh,
		BodyPart.LCalf,
		BodyPart.RThigh,
		BodyPart.RCalf
	};

	public static uint Joaat(string s)
	{
		uint num = 0u;
		string text = s.ToLowerInvariant();
		foreach (char c in text)
		{
			num += c;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	public static bool IsExplosive(bool molotov, uint weapon, uint ammo)
	{
		if (weapon == WeaponExplosion || weapon == WeaponDynamite)
		{
			return true;
		}
		if (weapon == WeaponMolotov)
		{
			return molotov;
		}
		if (weapon == 0)
		{
			if (ammo == AmmoDynamite || ammo == AmmoDynamiteVolatile)
			{
				return true;
			}
			if (ammo == AmmoMolotov || ammo == AmmoMolotovVolatile)
			{
				return molotov;
			}
		}
		return false;
	}

	public static bool Routes(bool enabled, bool molotov, uint weapon, uint ammo)
	{
		if (enabled)
		{
			return IsExplosive(molotov, weapon, ammo);
		}
		return false;
	}

	public static string SourceName(uint weapon, uint ammo)
	{
		if (weapon == WeaponDynamite || ammo == AmmoDynamite || ammo == AmmoDynamiteVolatile)
		{
			return "dynamite";
		}
		if (weapon == WeaponMolotov || ammo == AmmoMolotov || ammo == AmmoMolotovVolatile)
		{
			return "fire bottle";
		}
		return "explosion";
	}

	public static Band Classify(float distM, float closeM, float midM)
	{
		if (distM < 0f || float.IsNaN(distM))
		{
			return Band.None;
		}
		if (distM <= closeM)
		{
			return Band.Close;
		}
		if (distM <= Math.Max(closeM, midM))
		{
			return Band.Mid;
		}
		return Band.Far;
	}

	public static Band FromDamage(float dmg, float closeDmg, float midDmg)
	{
		if (dmg >= closeDmg)
		{
			return Band.Close;
		}
		if (dmg >= midDmg)
		{
			return Band.Mid;
		}
		return Band.Far;
	}

	public static float EstimateDistance(Func<float, bool> explosionWithin)
	{
		float[] probeRadii = ProbeRadii;
		foreach (float num in probeRadii)
		{
			bool flag = false;
			try
			{
				flag = explosionWithin(num);
			}
			catch
			{
				flag = false;
			}
			if (flag)
			{
				return num;
			}
		}
		return -1f;
	}

	public static string BoneName(BodyPart p)
	{
		switch (p)
		{
		case BodyPart.LThigh:
		case BodyPart.RThigh:
			return "femur";
		case BodyPart.LCalf:
		case BodyPart.RCalf:
			return "shin";
		case BodyPart.LUpperArm:
		case BodyPart.RUpperArm:
			return "humerus";
		case BodyPart.LForearm:
		case BodyPart.RForearm:
			return "forearm";
		default:
			return "bone";
		}
	}

	public static Plan MakePlan(Band band, Func<int, int> rnd)
	{
		Plan plan = new Plan
		{
			Band = band
		};
		switch (band)
		{
		case Band.None:
			return plan;
		case Band.Close:
		case Band.Mid:
		{
			int val = ((band == Band.Close) ? CloseShrapMin : MidShrapMin);
			int val2 = ((band == Band.Close) ? CloseShrapMax : MidShrapMax);
			val = Math.Max(0, Math.Min(val, 12));
			val2 = Math.Max(val, Math.Min(val2, 12));
			int num = val + Rn(val2 - val + 1);
			float severity = Math.Max(0.1f, Math.Min((band == Band.Close) ? CloseBleed : MidBleed, 5f));
			for (int i = 0; i < num; i++)
			{
				plan.Items.Add(new Item
				{
					Type = WoundType.Flesh,
					Part = ShrapParts[Rn(ShrapParts.Length)],
					Severity = severity,
					Track = "blast shrapnel"
				});
			}
			plan.Shrapnel = num;
			break;
		}
		}
		if (band == Band.Close)
		{
			plan.Items.Add(new Item
			{
				Type = WoundType.Flesh,
				Part = BodyPart.Torso,
				Severity = 1f,
				Track = "blast burns"
			});
			plan.Burns = true;
			if (Rn(100) < Math.Max(0, Math.Min(CloseFracturePct, 100)))
			{
				BodyPart bodyPart = FractureParts[Rn(FractureParts.Length)];
				plan.Items.Add(new Item
				{
					Type = WoundType.Fracture,
					Part = bodyPart,
					Bone = BoneName(bodyPart),
					Track = "blast: broken " + BoneName(bodyPart)
				});
				plan.Fracture = true;
			}
			plan.GoesDown = true;
		}
		plan.Items.Add(new Item
		{
			Type = WoundType.Concussion,
			Part = BodyPart.Head,
			Track = ((band == Band.Far) ? "blast concussion, ears ringing" : "blast concussion")
		});
		return plan;
		int Rn(int n)
		{
			if (n <= 1)
			{
				return 0;
			}
			int num2 = rnd(n);
			if (num2 >= 0)
			{
				if (num2 < n)
				{
					return num2;
				}
				return n - 1;
			}
			return 0;
		}
	}

	public static string CardLine(Plan plan, string src, float distM, bool fromDamage)
	{
		string text = ((distM >= 0f) ? ("~" + distM.ToString("0", CultureInfo.InvariantCulture) + " m") : (fromDamage ? "close by (from the damage)" : "?"));
		if (plan.Band == Band.Far)
		{
			return src + " blast " + text + ": concussion, ears ringing - still on his feet";
		}
		List<string> list = new List<string>();
		if (plan.Shrapnel > 0)
		{
			list.Add("shrapnel x" + plan.Shrapnel);
		}
		if (plan.Burns)
		{
			list.Add("burns");
		}
		foreach (Item item in plan.Items)
		{
			if (item.Type == WoundType.Fracture)
			{
				list.Add("broken " + item.Bone);
			}
		}
		list.Add("concussion");
		return src + " blast " + text + ": " + string.Join(", ", list) + (plan.GoesDown ? " - down, alive" : "");
	}

	public static bool KeepAlive(bool enabled, bool isPlayer, bool human, bool organicBlocksKills, bool story, bool inVehicle, bool pinReleased, bool pendingDeath, bool woundsDead)
	{
		if (enabled && !isPlayer && human && organicBlocksKills && !story && !inVehicle && !pinReleased && !pendingDeath)
		{
			return !woundsDead;
		}
		return false;
	}

	public static bool BlockThrow(bool enabled, bool throwOn)
	{
		if (enabled)
		{
			return !throwOn;
		}
		return false;
	}

	public static string LoadLine(bool enabled, bool throwOn, bool molotov, float closeM, float midM)
	{
		if (!enabled)
		{
			return "[Blast] Enabled=false (explosions skipped as in 0.9.9.68: vanilla decides)";
		}
		return "[Blast] Enabled=true Throw=" + (throwOn ? "true (vanilla blast throw kept)" : "false (blast throw blocked)") + " Molotov=" + (molotov ? "true" : "false") + " close<=" + closeM.ToString("0.0", CultureInfo.InvariantCulture) + "m mid<=" + midM.ToString("0.0", CultureInfo.InvariantCulture) + "m far beyond (no instant blast death)";
	}

	public static string DryCheck(bool enabled, bool throwOn, bool molotov, float closeM, float midM)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(enabled ? "PASS blast: " : "INFO blast: ").Append("Enabled=").Append(enabled ? "true" : "false")
			.Append(" Throw=")
			.Append(throwOn ? "true" : "false")
			.Append(" Molotov=")
			.Append(molotov ? "true" : "false");
		float[] array = new float[7] { 1f, 3f, 4f, 6f, 9f, 12f, 20f };
		for (int i = 0; i < array.Length; i++)
		{
			float distM = array[i];
			stringBuilder.Append(" | ").Append(distM.ToString("0", CultureInfo.InvariantCulture)).Append("m=")
				.Append(enabled ? Classify(distM, closeM, midM).ToString() : "skipped");
		}
		stringBuilder.Append(" | routes dynamite=").Append(Routes(enabled, molotov, WeaponDynamite, 0u) ? "yes" : "no").Append(" pistol=")
			.Append(Routes(enabled, molotov, Joaat("WEAPON_REVOLVER_CATTLEMAN"), 0u) ? "YES(bad)" : "no");
		return stringBuilder.ToString();
	}
}

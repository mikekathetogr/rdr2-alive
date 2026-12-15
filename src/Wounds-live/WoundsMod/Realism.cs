using System;
using System.Collections.Generic;
using System.Globalization;

namespace WoundsMod;

internal sealed class Realism
{
	public string Mode = "organic";

	public int PinHealth = 2000;

	public float PinRadius = 90f;

	public int PinMaxPeds = 48;

	public float WeakLoss = 15f;

	public float StumbleLoss = 24f;

	public float CollapseLoss = 30f;

	public float UnconsciousLoss = 45f;

	public float DeathLoss = 60f;

	public float WakeLoss = 41f;

	public float SupineBleedMult = 0.5f;

	public float TorsoHoleStack = 0.5f;

	public float TorsoStackMax = 3f;

	public float InjuredWalkLoss = 20f;

	public float AdrenalineBaseSec = 60f;

	public float AdrenalineBravery = 0.5f;

	public float AdrenalineAnger = 0.4f;

	public float AdrenalineFear = 0.6f;

	public float AdrenalineMinMult = 0.3f;

	public float AdrenalineMaxMult = 2f;

	public float AdrenalineShockMask = 0.18f;

	public float CrashSec = 40f;

	public bool ReadNemesisMinds = true;

	public readonly Dictionary<WoundType, float> Bleed = new Dictionary<WoundType, float>
	{
		{
			WoundType.Heart,
			4f
		},
		{
			WoundType.Aorta,
			3f
		},
		{
			WoundType.NeckArtery,
			1.2f
		},
		{
			WoundType.FemoralArtery,
			0.6f
		},
		{
			WoundType.BrachialArtery,
			0.55f
		},
		{
			WoundType.Liver,
			0.2f
		},
		{
			WoundType.Kidney,
			0.16f
		},
		{
			WoundType.Spleen,
			0.18f
		},
		{
			WoundType.VenaCava,
			0.2f
		},
		{
			WoundType.Bladder,
			0.08f
		},
		{
			WoundType.Lung,
			0.12f
		},
		{
			WoundType.Stomach,
			0.12f
		},
		{
			WoundType.Gut,
			0.14f
		},
		{
			WoundType.Spine,
			0.05f
		},
		{
			WoundType.Head,
			0.06f
		},
		{
			WoundType.Flesh,
			0.012f
		},
		{
			WoundType.Fracture,
			0.02f
		},
		{
			WoundType.Bruise,
			0f
		},
		{
			WoundType.Concussion,
			0f
		}
	};

	public float HeartDeathSec = 45f;

	public float AortaDeathSec = 60f;

	public float NeckArteryDeathSec = 90f;

	public float LungDeathSec = 300f;

	public float ExitWoundMult = 1.6f;

	public float TorsoBleedFloor = 0.04f;

	public float LimbBleedCap = 0.04f;

	public bool NoCriticalHits = true;

	public bool HeartShotKills = true;

	public bool BlockGameKills = true;

	public bool StagedCollapse = true;

	public int SinkBendMs = 1000;

	public int SinkKneelMs = 1800;

	public int SinkStumbleMs = 1000;

	public int SinkStumbleRagdollMs = 500;

	public bool WoundDecals;

	public string HeadWoundPack = "";

	public string TorsoFrontPack = "";

	public string TorsoBackPack = "";

	public float DecalDamage;

	public string SinkKneelDict = "amb_work@world_human_crouch_inspect@male_a@idle_a";

	public string SinkKneelAnim = "idle_a";

	public bool BlockShotRagdoll = true;

	public float PelvisRadius = 0.11f;

	public float HeadBrainMaxMiss = 0.13f;

	public float ForceKnockShotgunM = 4f;

	public float ForceKnockEnergy = 1400f;

	public float ForceKnockRangeM = 3f;

	public readonly Dictionary<Caliber, float> CalBleed = new Dictionary<Caliber, float>
	{
		{
			Caliber.Unknown,
			1f
		},
		{
			Caliber.SmallPistol,
			0.9f
		},
		{
			Caliber.HeavyRevolver,
			1.1f
		},
		{
			Caliber.Repeater,
			1.15f
		},
		{
			Caliber.Rifle,
			1.4f
		},
		{
			Caliber.Sniper,
			1.6f
		},
		{
			Caliber.Shotgun,
			0.8f
		},
		{
			Caliber.Arrow,
			1f
		},
		{
			Caliber.Knife,
			1f
		}
	};

	public readonly Dictionary<string, float> BoneToughness = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase)
	{
		{ "hand", 25f },
		{ "foot", 35f },
		{ "ribs", 45f },
		{ "forearm", 90f },
		{ "humerus", 170f },
		{ "tibia", 180f },
		{ "pelvis", 220f },
		{ "femur", 280f },
		{ "clavicle", 60f },
		{ "sternum", 70f }
	};

	public float ShatterFactor = 3f;

	public float PelvisShatterEnergy = 300f;

	public float SkullPenEnergy = 70f;

	public float HeadGrazeRadius = 0.065f;

	public int GrazeKoMinSec = 8;

	public int GrazeKoMaxSec = 40;

	public float CervicalHighH = 0.97f;

	public float CervicalDeathSec = 120f;

	public string XrayEffects = "trust";

	public string CollapseStyle = "ragdoll";

	public bool KoClip;

	public bool StockKoUpgraded;

	public int KoRagdollMinMs = 8000;

	public int KoRagdollMaxMs = 14000;

	public int RagdollType;

	public bool KoDiag = true;

	public int KoDiagSec = 3;

	public int KoDiagMaxPerPed = 6;

	public int KoDiagMaxTotal = 20;

	public int KoDiagGapMs = 4000;

	public int KoDiagTaskScanMax = 700;

	public bool HostageKoClip = true;

	public int KoRagdollRetryCap = 5;

	public bool HostageKoClip2 = true;

	public float MaxDrunk = 1f;

	public bool InjuredLoco = true;

	public float StumbleChance = 0.1f;

	public int StumbleMinGapMs = 2500;

	public int DownRagdollMs = 7000;

	public readonly Dictionary<string, float> WeaponEnergy = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase)
	{
		{ "WEAPON_PISTOL_VOLCANIC", 80f },
		{ "WEAPON_PISTOL_SEMIAUTO", 330f },
		{ "WEAPON_PISTOL_MAUSER", 400f },
		{ "WEAPON_PISTOL_MAUSER_DRUNK", 400f },
		{ "WEAPON_PISTOL_M1899", 300f },
		{ "WEAPON_REVOLVER_CATTLEMAN", 350f },
		{ "WEAPON_REVOLVER_CATTLEMAN_JOHN", 350f },
		{ "WEAPON_REVOLVER_CATTLEMAN_MEXICAN", 350f },
		{ "WEAPON_REVOLVER_SCHOFIELD", 320f },
		{ "WEAPON_REVOLVER_SCHOFIELD_CALLOWAY", 320f },
		{ "WEAPON_REVOLVER_SCHOFIELD_GOLDEN", 320f },
		{ "WEAPON_REVOLVER_LEMAT", 230f },
		{ "WEAPON_REVOLVER_NAVY", 130f },
		{ "WEAPON_REVOLVER_NAVY_CROSSOVER", 130f },
		{ "WEAPON_REVOLVER_DOUBLEACTION", 180f },
		{ "WEAPON_REVOLVER_DOUBLEACTION_GAMBLER", 180f },
		{ "WEAPON_REVOLVER_DOUBLEACTION_EXOTIC", 180f },
		{ "WEAPON_REVOLVER_DOUBLEACTION_MICAH", 180f },
		{ "WEAPON_RIFLE_VARMINT", 100f },
		{ "WEAPON_REPEATER_CARBINE", 550f },
		{ "WEAPON_REPEATER_WINCHESTER", 600f },
		{ "WEAPON_REPEATER_HENRY", 550f },
		{ "WEAPON_REPEATER_EVANS", 450f },
		{ "WEAPON_RIFLE_SPRINGFIELD", 1500f },
		{ "WEAPON_RIFLE_BOLTACTION", 2000f },
		{ "WEAPON_RIFLE_ELEPHANT", 4500f },
		{ "WEAPON_SNIPERRIFLE_ROLLINGBLOCK", 1800f },
		{ "WEAPON_SNIPERRIFLE_ROLLINGBLOCK_EXOTIC", 1800f },
		{ "WEAPON_SNIPERRIFLE_CARCANO", 1900f },
		{ "WEAPON_SHOTGUN_DOUBLEBARREL", 150f },
		{ "WEAPON_SHOTGUN_DOUBLEBARREL_EXOTIC", 150f },
		{ "WEAPON_SHOTGUN_SAWEDOFF", 140f },
		{ "WEAPON_SHOTGUN_PUMP", 150f },
		{ "WEAPON_SHOTGUN_REPEATING", 150f },
		{ "WEAPON_SHOTGUN_SEMIAUTO", 150f },
		{ "WEAPON_BOW", 55f },
		{ "WEAPON_BOW_IMPROVED", 70f },
		{ "WEAPON_THROWN_THROWING_KNIVES", 30f },
		{ "WEAPON_THROWN_TOMAHAWK", 60f }
	};

	public readonly Dictionary<Caliber, float> ClassEnergy = new Dictionary<Caliber, float>
	{
		{
			Caliber.Unknown,
			300f
		},
		{
			Caliber.SmallPistol,
			250f
		},
		{
			Caliber.HeavyRevolver,
			350f
		},
		{
			Caliber.Repeater,
			550f
		},
		{
			Caliber.Rifle,
			1600f
		},
		{
			Caliber.Sniper,
			1900f
		},
		{
			Caliber.Shotgun,
			150f
		},
		{
			Caliber.Arrow,
			60f
		},
		{
			Caliber.Knife,
			30f
		}
	};

	public float HandgunFalloffPerM = 0.004f;

	public float RifleFalloffPerM = 0.0015f;

	public float PelletFalloffPerM = 0.02f;

	private Dictionary<uint, float> _energyByHash;

	public bool Organic => Mode == "organic";

	public float EnergyFor(uint weapon, Caliber cls)
	{
		if (_energyByHash == null)
		{
			_energyByHash = new Dictionary<uint, float>();
			foreach (KeyValuePair<string, float> item in WeaponEnergy)
			{
				_energyByHash[CaliberTable.Joaat(item.Key)] = item.Value;
			}
		}
		if (weapon != 0 && _energyByHash.TryGetValue(weapon, out var value))
		{
			return value;
		}
		if (!ClassEnergy.TryGetValue(cls, out var value2))
		{
			return 300f;
		}
		return value2;
	}

	public void Load(Config c)
	{
		Mode = (c.RS("Realism", "Mode", Mode) ?? "organic").Trim().ToLowerInvariant();
		if (Mode != "hp")
		{
			Mode = "organic";
		}
		PinHealth = Math.Max(500, c.RI("Realism", "PinHealth", PinHealth));
		PinRadius = c.RF("Realism", "PinRadius", PinRadius);
		PinMaxPeds = Math.Max(4, c.RI("Realism", "PinMaxPeds", PinMaxPeds));
		WeakLoss = c.RF("Realism", "WeakLoss", WeakLoss);
		StumbleLoss = c.RF("Realism", "StumbleLoss", StumbleLoss);
		CollapseLoss = c.RF("Realism", "CollapseLoss", CollapseLoss);
		UnconsciousLoss = c.RF("Realism", "UnconsciousLoss", UnconsciousLoss);
		DeathLoss = c.RF("Realism", "DeathLoss", DeathLoss);
		WakeLoss = c.RF("Realism", "WakeLoss", WakeLoss);
		SupineBleedMult = Math.Max(0f, Math.Min(1f, c.RF("Realism", "SupineBleedMult", SupineBleedMult)));
		TorsoHoleStack = Math.Max(0f, c.RF("Realism", "TorsoHoleStack", TorsoHoleStack));
		TorsoStackMax = Math.Max(1f, c.RF("Realism", "TorsoStackMax", TorsoStackMax));
		InjuredWalkLoss = c.RF("Realism", "InjuredWalkLoss", InjuredWalkLoss);
		AdrenalineBaseSec = c.RF("Realism", "AdrenalineBaseSec", AdrenalineBaseSec);
		AdrenalineBravery = c.RF("Realism", "AdrenalineBravery", AdrenalineBravery);
		AdrenalineAnger = c.RF("Realism", "AdrenalineAnger", AdrenalineAnger);
		AdrenalineFear = c.RF("Realism", "AdrenalineFear", AdrenalineFear);
		AdrenalineMinMult = c.RF("Realism", "AdrenalineMinMult", AdrenalineMinMult);
		AdrenalineMaxMult = c.RF("Realism", "AdrenalineMaxMult", AdrenalineMaxMult);
		AdrenalineShockMask = c.RF("Realism", "AdrenalineShockMask", AdrenalineShockMask);
		CrashSec = c.RF("Realism", "CrashSec", CrashSec);
		ReadNemesisMinds = c.RB("Realism", "ReadNemesisMinds", ReadNemesisMinds);
		foreach (WoundType item in new List<WoundType>(Bleed.Keys))
		{
			Bleed[item] = Math.Max(0f, c.RF("Realism", "Bleed" + item, Bleed[item]));
		}
		HeartDeathSec = c.RF("Realism", "HeartDeathSec", HeartDeathSec);
		AortaDeathSec = c.RF("Realism", "AortaDeathSec", AortaDeathSec);
		NeckArteryDeathSec = c.RF("Realism", "NeckArteryDeathSec", NeckArteryDeathSec);
		LungDeathSec = c.RF("Realism", "LungDeathSec", LungDeathSec);
		ExitWoundMult = c.RF("Realism", "ExitWoundMult", ExitWoundMult);
		TorsoBleedFloor = Math.Max(0f, c.RF("Realism", "TorsoBleedFloor", TorsoBleedFloor));
		LimbBleedCap = Math.Max(0f, c.RF("Realism", "LimbBleedCap", LimbBleedCap));
		NoCriticalHits = c.RB("Realism", "NoCriticalHits", NoCriticalHits);
		HeartShotKills = c.RB("Realism", "HeartShotKills", HeartShotKills);
		BlockGameKills = c.RB("Realism", "BlockGameKills", BlockGameKills);
		StagedCollapse = c.RB("Realism", "StagedCollapse", StagedCollapse);
		SinkBendMs = Math.Max(0, c.RI("Realism", "SinkBendMs", SinkBendMs));
		SinkKneelMs = Math.Max(0, c.RI("Realism", "SinkKneelMs", SinkKneelMs));
		SinkStumbleMs = Math.Max(0, c.RI("Realism", "SinkStumbleMs", SinkStumbleMs));
		SinkStumbleRagdollMs = Math.Max(100, c.RI("Realism", "SinkStumbleRagdollMs", SinkStumbleRagdollMs));
		WoundDecals = c.RB("Realism", "WoundDecals", WoundDecals);
		HeadWoundPack = c.RS("Realism", "HeadWoundPack", HeadWoundPack) ?? HeadWoundPack;
		if (string.Equals((HeadWoundPack ?? "").Trim(), "PD_headshot", StringComparison.OrdinalIgnoreCase))
		{
			HeadWoundPack = "";
		}
		TorsoFrontPack = c.RS("Realism", "TorsoFrontPack", TorsoFrontPack) ?? TorsoFrontPack;
		TorsoBackPack = c.RS("Realism", "TorsoBackPack", TorsoBackPack) ?? TorsoBackPack;
		DecalDamage = c.RF("Realism", "DecalDamage", DecalDamage);
		SinkKneelDict = c.RS("Realism", "SinkKneelDict", SinkKneelDict) ?? SinkKneelDict;
		SinkKneelAnim = c.RS("Realism", "SinkKneelAnim", SinkKneelAnim) ?? SinkKneelAnim;
		BlockShotRagdoll = c.RB("Realism", "BlockShotRagdoll", BlockShotRagdoll);
		PelvisRadius = c.RF("Realism", "PelvisRadius", PelvisRadius);
		HeadBrainMaxMiss = c.RF("Realism", "HeadBrainMaxMiss", HeadBrainMaxMiss);
		ForceKnockShotgunM = Math.Max(0f, c.RF("Realism", "ForceKnockShotgunM", ForceKnockShotgunM));
		ForceKnockEnergy = Math.Max(0f, c.RF("Realism", "ForceKnockEnergy", ForceKnockEnergy));
		ForceKnockRangeM = Math.Max(0f, c.RF("Realism", "ForceKnockRangeM", ForceKnockRangeM));
		foreach (Caliber item2 in new List<Caliber>(CalBleed.Keys))
		{
			CalBleed[item2] = c.RF("Realism", "CalBleed" + item2, CalBleed[item2]);
		}
		foreach (Caliber item3 in new List<Caliber>(ClassEnergy.Keys))
		{
			ClassEnergy[item3] = c.RF("Realism", "Energy" + item3, ClassEnergy[item3]);
		}
		foreach (string item4 in new List<string>(BoneToughness.Keys))
		{
			BoneToughness[item4] = Math.Max(1f, c.RF("Realism", "Bone" + char.ToUpperInvariant(item4[0]) + item4.Substring(1), BoneToughness[item4]));
		}
		ShatterFactor = c.RF("Realism", "ShatterFactor", ShatterFactor);
		PelvisShatterEnergy = c.RF("Realism", "PelvisShatterEnergy", PelvisShatterEnergy);
		SkullPenEnergy = c.RF("Realism", "SkullPenEnergy", SkullPenEnergy);
		HeadGrazeRadius = c.RF("Realism", "HeadGrazeRadius", HeadGrazeRadius);
		GrazeKoMinSec = c.RI("Realism", "GrazeKoMinSec", GrazeKoMinSec);
		GrazeKoMaxSec = Math.Max(GrazeKoMinSec, c.RI("Realism", "GrazeKoMaxSec", GrazeKoMaxSec));
		CervicalHighH = c.RF("Realism", "CervicalHighH", CervicalHighH);
		CervicalDeathSec = c.RF("Realism", "CervicalDeathSec", CervicalDeathSec);
		XrayEffects = (c.RS("Realism", "XrayEffects", XrayEffects) ?? "trust").Trim().ToLowerInvariant();
		string styleFromIni = (c.RS("Realism", "CollapseStyle", "ragdoll") ?? "ragdoll").Trim().ToLowerInvariant();
		KoClip = c.RB("Realism", "KoClip", KoClip);
		StockKoUpgraded = KoDropRule.StockKnockoutUpgraded(styleFromIni, KoClip);
		CollapseStyle = KoDropRule.Resolve(styleFromIni, KoClip);
		KoRagdollMinMs = Math.Max(1500, c.RI("Realism", "KoRagdollMinMs", KoRagdollMinMs));
		KoRagdollMaxMs = Math.Max(KoRagdollMinMs, c.RI("Realism", "KoRagdollMaxMs", KoRagdollMaxMs));
		RagdollType = c.RI("Realism", "RagdollType", RagdollType);
		KoDiag = c.RB("Realism", "KoDiag", KoDiag);
		KoDiagSec = Math.Max(1, Math.Min(10, c.RI("Realism", "KoDiagSec", KoDiagSec)));
		KoDiagMaxPerPed = Math.Max(1, Math.Min(50, c.RI("Realism", "KoDiagMaxPerPed", KoDiagMaxPerPed)));
		KoDiagMaxTotal = Math.Max(1, Math.Min(200, c.RI("Realism", "KoDiagMaxTotal", KoDiagMaxTotal)));
		KoDiagGapMs = Math.Max(500, Math.Min(60000, c.RI("Realism", "KoDiagGapMs", KoDiagGapMs)));
		KoDiagTaskScanMax = Math.Max(0, Math.Min(1200, c.RI("Realism", "KoDiagTaskScanMax", KoDiagTaskScanMax)));
		HostageKoClip = c.RB("Realism", "HostageKoClip", HostageKoClip);
		KoRagdollRetryCap = Math.Max(0, Math.Min(50, c.RI("Realism", "KoRagdollRetryCap", KoRagdollRetryCap)));
		HostageKoClip2 = c.RB("Realism", "HostageKoClip2", HostageKoClip2);
		MaxDrunk = c.RF("Realism", "MaxDrunk", MaxDrunk);
		InjuredLoco = c.RB("Realism", "InjuredLoco", InjuredLoco);
		StumbleChance = c.RF("Realism", "StumbleChance", StumbleChance);
		StumbleMinGapMs = c.RI("Realism", "StumbleMinGapMs", StumbleMinGapMs);
		DownRagdollMs = Math.Max(1500, c.RI("Realism", "DownRagdollMs", DownRagdollMs));
		HandgunFalloffPerM = c.RF("Realism", "HandgunFalloffPerM", HandgunFalloffPerM);
		RifleFalloffPerM = c.RF("Realism", "RifleFalloffPerM", RifleFalloffPerM);
		PelletFalloffPerM = c.RF("Realism", "PelletFalloffPerM", PelletFalloffPerM);
		foreach (KeyValuePair<string, string> item5 in c.Section("RealismWeaponEnergy"))
		{
			if (float.TryParse(item5.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				WeaponEnergy[item5.Key] = result;
			}
		}
		_energyByHash = null;
	}

	public Rules BuildRules(Rules baseRules)
	{
		Rules rules = baseRules.Clone();
		foreach (KeyValuePair<WoundType, float> item in Bleed)
		{
			if (rules.W.TryGetValue(item.Key, out var value))
			{
				value.BleedPerSec = item.Value;
			}
		}
		if (rules.W.TryGetValue(WoundType.Heart, out var value2))
		{
			value2.DeathSeconds = HeartDeathSec;
		}
		if (rules.W.TryGetValue(WoundType.Aorta, out var value3))
		{
			value3.DeathSeconds = AortaDeathSec;
		}
		if (rules.W.TryGetValue(WoundType.NeckArtery, out var value4))
		{
			value4.DeathSeconds = NeckArteryDeathSec;
		}
		if (rules.W.TryGetValue(WoundType.Lung, out var value5))
		{
			value5.DeathSeconds = LungDeathSec;
		}
		rules.HeadKills = false;
		return rules;
	}

	public string Summary()
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return "mode=" + Mode + " pin=" + PinHealth + " shock(weak/stumble/collapse/faint/death)=" + WeakLoss.ToString("0", invariantCulture) + "/" + StumbleLoss.ToString("0", invariantCulture) + "/" + CollapseLoss.ToString("0", invariantCulture) + "/" + UnconsciousLoss.ToString("0", invariantCulture) + "/" + DeathLoss.ToString("0", invariantCulture) + "% adrenaline=" + AdrenalineBaseSec.ToString("0", invariantCulture) + "s mask=" + AdrenalineShockMask.ToString("0.00", invariantCulture) + " supine=x" + SupineBleedMult.ToString("0.00", invariantCulture) + " stack=+" + TorsoHoleStack.ToString("0.00", invariantCulture) + "/hole(max x" + TorsoStackMax.ToString("0.0", invariantCulture) + ") crash=" + CrashSec.ToString("0", invariantCulture) + "s collapse=" + CollapseStyle + " xray=" + XrayEffects;
	}
}

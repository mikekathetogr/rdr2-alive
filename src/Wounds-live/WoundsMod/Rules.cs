using System.Collections.Generic;
using System.Reflection;

namespace WoundsMod;

public sealed class Rules
{
	public readonly Dictionary<WoundType, WoundRule> W = new Dictionary<WoundType, WoundRule>();

	public float BloodMax = 100f;

	public float ShockBlood = 35f;

	public float BloodRegenPerGameHour = 6f;

	public float InfectionGameHours = 8f;

	public float InfectionLethalGameHours = 48f;

	public bool InfectionKills = true;

	public float TourniquetLimbLossGameHours = 2f;

	public bool GutStabilizeCures;

	public bool HeadKills;

	public float PlayerMaxBleedPerSec = 1.5f;

	public float NpcMaxBleedPerSec = 1.7f;

	public bool HeartTreatable;

	public float CprWindowSeconds = 30f;

	public float CprMinBlood = 15f;

	public float CprMaxBleed = 0.05f;

	public float StabilizeMaxExternalBleed = 0.02f;

	public WoundRule R(WoundType t)
	{
		if (!W.TryGetValue(t, out var value))
		{
			return W[WoundType.Flesh];
		}
		return value;
	}

	public Rules Clone()
	{
		Rules rules = (Rules)MemberwiseClone();
		FieldInfo field = typeof(Rules).GetField("W");
		Dictionary<WoundType, WoundRule> dictionary = new Dictionary<WoundType, WoundRule>();
		foreach (KeyValuePair<WoundType, WoundRule> item in W)
		{
			dictionary[item.Key] = item.Value.Copy();
		}
		field.SetValue(rules, dictionary);
		return rules;
	}

	public static Rules Default()
	{
		Rules rules = new Rules();
		rules.W[WoundType.Head] = new WoundRule(0.4f)
		{
			BandageMult = 0.5f,
			StabilizeMult = 0f,
			DeathSeconds = 0f,
			Infects = false
		};
		rules.W[WoundType.Heart] = new WoundRule(8f)
		{
			DeathSeconds = 20f,
			CanBandage = false,
			Infects = false
		};
		rules.W[WoundType.Aorta] = new WoundRule(6f)
		{
			DeathSeconds = 35f,
			CanBandage = false,
			Infects = false
		};
		rules.W[WoundType.Lung] = new WoundRule(0.55f)
		{
			DeathSeconds = 180f,
			CanSeal = true,
			BandageMult = 0.2f,
			StabilizeMult = 0f
		};
		rules.W[WoundType.Liver] = new WoundRule(1.2f)
		{
			BandageMult = 0.6f,
			StabilizeMult = 0f
		};
		rules.W[WoundType.Spleen] = new WoundRule(1f)
		{
			BandageMult = 0.6f,
			StabilizeMult = 0f
		};
		rules.W[WoundType.VenaCava] = new WoundRule(1.2f)
		{
			BandageMult = 0.6f,
			StabilizeMult = 0f
		};
		rules.W[WoundType.Kidney] = new WoundRule(0.8f)
		{
			BandageMult = 0.6f,
			StabilizeMult = 0f
		};
		rules.W[WoundType.Stomach] = new WoundRule(0.3f)
		{
			BandageMult = 0.25f,
			StabilizeMult = 0f,
			DeathGameHours = 10f
		};
		rules.W[WoundType.Gut] = new WoundRule(0.15f)
		{
			BandageMult = 0.2f,
			StabilizeMult = 0f,
			DeathGameHours = 14f
		};
		rules.W[WoundType.Bladder] = new WoundRule(0.1f)
		{
			BandageMult = 0.3f,
			StabilizeMult = 0f,
			DeathGameHours = 18f
		};
		rules.W[WoundType.Spine] = new WoundRule(0.3f)
		{
			BandageMult = 0f
		};
		rules.W[WoundType.NeckArtery] = new WoundRule(4f)
		{
			DeathSeconds = 25f,
			BandageMult = 0.25f,
			StabilizeMult = 0f
		};
		rules.W[WoundType.FemoralArtery] = new WoundRule(3f)
		{
			CanTourniquet = true,
			BandageMult = 0.5f,
			StabilizeMult = 0f
		};
		rules.W[WoundType.BrachialArtery] = new WoundRule(1.5f)
		{
			CanTourniquet = true,
			BandageMult = 0.4f,
			StabilizeMult = 0f
		};
		rules.W[WoundType.Flesh] = new WoundRule(0.12f)
		{
			BandageMult = 0f
		};
		rules.W[WoundType.Fracture] = new WoundRule(0.05f)
		{
			BandageMult = 0f
		};
		rules.W[WoundType.Bruise] = new WoundRule(0f)
		{
			CanBandage = false,
			Infects = false
		};
		rules.W[WoundType.Concussion] = new WoundRule(0f)
		{
			CanBandage = false,
			Infects = false
		};
		return rules;
	}
}

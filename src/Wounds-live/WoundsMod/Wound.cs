using System;

namespace WoundsMod;

public sealed class Wound
{
	public WoundType Type;

	public BodyPart Part;

	public bool Bandaged;

	public bool Tourniquet;

	public bool Splinted;

	// 0.9.9.122: game minutes of knitting a broken bone has done
	public float KnitMin;

	public bool Sealed;

	public bool Disinfected;

	public bool Stabilized;

	public bool Infected;

	public bool LimbLost;

	public float AgeSec;

	public float TimerSec;

	public float GameMin;

	public float OpenGameMin;

	public float InfectedGameMin;

	public float TourniquetGameMin;

	public float Severity = 1f;

	public int Hits = 1;

	public bool Lodged;

	public float LodgedMult = 1f;

	public string Caliber = "";

	public string TrackText = "";

	public string Bone = "";

	public bool Shattered;

	public float BledPct;

	public bool HasAnchor;

	public int AnchorBone;

	public float AX;

	public float AY;

	public float AZ;

	public bool HasSoak;

	public int SoakZone;

	public float SoakU;

	public float SoakV;

	public float SoakRot;

	public int SoakLayers;

	public float SoakBledAt;

	public bool SoakPacked;

	public string Label
	{
		get
		{
			string text = ((Type == WoundType.Fracture && Bone.Length > 0) ? ((Shattered ? "shattered " : "broken ") + Bone + (Names.IsLimb(Part) ? (" (" + Names.Part(Part) + ")") : "") + (Lodged ? " [arrow in]" : "")) : ((Type == WoundType.Fracture && Part == BodyPart.Torso) ? ("broken ribs" + (Lodged ? " [arrow in]" : "")) : (Names.Wound(Type) + ((Type == WoundType.Flesh || Type == WoundType.Fracture) ? (" (" + Names.Part(Part) + ")") : (Names.IsLimb(Part) ? (" (" + Names.Part(Part) + ")") : "")) + (Lodged ? " [arrow in]" : ""))));
			if (Type == WoundType.Flesh && Hits > 1)
			{
				text = text + " x" + Hits;
			}
			return text;
		}
	}

	public bool Open
	{
		get
		{
			if (!Bandaged && !Tourniquet && !Sealed)
			{
				if (Type != WoundType.Fracture && Type != WoundType.Bruise)
				{
					return Type != WoundType.Concussion;
				}
				return false;
			}
			return false;
		}
	}

	public void ApplyCaliber(CaliberProfile prof)
	{
		if (prof != null)
		{
			Severity = Math.Max(Severity, prof.BleedMult);
			if (Caliber.Length == 0 || prof.BleedMult >= Severity)
			{
				Caliber = prof.Name;
			}
			if (prof.LodgedBleedMult < 1f && Type != WoundType.Fracture && !Bandaged && !Sealed)
			{
				Lodged = true;
				LodgedMult = prof.LodgedBleedMult;
			}
		}
	}

	public float Bleed(Rules r)
	{
		WoundRule woundRule = r.R(Type);
		if (Tourniquet)
		{
			return 0f;
		}
		if (Type == WoundType.Fracture && Splinted)
		{
			return 0f;
		}
		float num = woundRule.BleedPerSec * Severity;
		if (Lodged)
		{
			num *= LodgedMult;
		}
		if (Bandaged || Sealed)
		{
			num *= woundRule.BandageMult;
		}
		if (Stabilized)
		{
			num *= woundRule.StabilizeMult;
		}
		return num;
	}
}

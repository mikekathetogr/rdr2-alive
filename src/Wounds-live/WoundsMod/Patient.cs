using System;
using System.Collections.Generic;
using System.Linq;

namespace WoundsMod;

public sealed class Patient
{
	public int Ped;

	public bool IsPlayer;

	public readonly List<Wound> Wounds = new List<Wound>();

	public float Blood = 100f;

	public PatientState State;

	public float DeadSec;

	// 0.9.9.125 (Mike 13 Dec #11 + 14 Dec #3: a man seen bleeding out / shot in the head flips back to "NO PULSE"):
	// a ped's first death time is kept here, so a rebuilt record keeps its real time dead and never re-opens the CPR
	// window. Cleared only by a real revive. Kill switch: Wounds.ini [Treat] StickyDead=false.
	public static bool StickyDead099125 = true;
	public static readonly Dictionary<int, int> FirstDeadAt099125 = new Dictionary<int, int>();

	public string Cause;

	public bool KilledByUs;

	public bool Stabilized;

	public bool RecordLost;

	public bool Revived;

	public bool PinnedByUs;

	public bool PausedWrithe;

	public int HogtiedSeenMs;

	public int LastCareMs;

	public int RehogTries;

	public int LastHitMs;

	public int LastSeenMs;

	public int Killer;

	public float BleedMult = 1f;

	public int StimUntilMs;

	public int StimCrashUntilMs;

	public float StimMaskLoss;

	public float StimBleedMult = 1f;

	public float TonicBleedMult = 1f;

	public int TonicBleedUntilMs;

	public float BloodRegenMult = 1f;

	public bool FieldStabilizeStopsWorsening = true;

	public float TorsoStackMult = 1f;

	public float SupineMult = 1f;

	public string LastTrack = "";

	public string ImmediateCritical;

	public bool PlayerBrainGunshotKill;

	public TriageCard Card;

	public readonly HashSet<Wound> Examined = new HashSet<Wound>();

	public bool ExaminedDead;

	public int AccuracyOrig = -1;

	public bool DeathBlocked;

	public bool LeftForDead;

	public int StabilizedAtMs;

	public int NextKoMs;

	public int NextSpineMs;

	public int ReviveVerifyAt;

	public int LastHealth = -1;

	public string LastPathRec = "";

	public int LastPathMs;

	public static Action<int> OnDeadVerdict;

	public static Action<int> OnRevived;

	public bool ExamFresh
	{
		get
		{
			if (Card != null && ExaminedDead == (State == PatientState.Dead))
			{
				return Wounds.All((Wound w) => Examined.Contains(w));
			}
			return false;
		}
	}

	public bool Infected => Wounds.Any((Wound w) => w.Infected && !w.Disinfected);

	public bool LegBroken => Wounds.Any((Wound w) => Names.IsLeg(w.Part) && ((w.Type == WoundType.Fracture && !w.Splinted) || w.Tourniquet || w.LimbLost));

	public bool LegSplinted => Wounds.Any((Wound w) => Names.IsLeg(w.Part) && w.Type == WoundType.Fracture && w.Splinted);

	public bool LegHurt => Wounds.Any((Wound w) => Names.IsLeg(w.Part));

	public bool ArmUnusable => Wounds.Any((Wound w) => Names.IsArm(w.Part) && ((w.Type == WoundType.Fracture && !w.Splinted) || w.Tourniquet || w.LimbLost));

	public bool ArmHurt => Wounds.Any((Wound w) => Names.IsArm(w.Part));

	public int Breathless
	{
		get
		{
			if (!Wounds.Any((Wound w) => w.Type == WoundType.Lung && !w.Sealed))
			{
				return Wounds.Any((Wound w) => w.Type == WoundType.Lung) ? 1 : 0;
			}
			return 2;
		}
	}

	public bool HasSpine => Has(WoundType.Spine);

	public void RecordExam(TriageCard c)
	{
		Card = c;
		Examined.Clear();
		foreach (Wound wound in Wounds)
		{
			Examined.Add(wound);
		}
		ExaminedDead = State == PatientState.Dead;
	}

	public float TotalBleed(Rules r)
	{
		float num = 0f;
		foreach (Wound wound in Wounds)
		{
			num += WoundBleed(wound, r);
		}
		if (IsPlayer && r.PlayerMaxBleedPerSec > 0f && num > r.PlayerMaxBleedPerSec)
		{
			num = r.PlayerMaxBleedPerSec;
		}
		if (!IsPlayer && r.NpcMaxBleedPerSec > 0f && num > r.NpcMaxBleedPerSec)
		{
			num = r.NpcMaxBleedPerSec;
		}
		return num;
	}

	public float WoundBleed(Wound w, Rules r)
	{
		float num = w.Bleed(r);
		if (num <= 0f)
		{
			return num;
		}
		if (TorsoStackMult != 1f && IsTorsoOrgan(w.Type))
		{
			num *= TorsoStackMult;
		}
		if (SupineMult != 1f && w.Type != WoundType.Heart && w.Type != WoundType.Aorta)
		{
			num *= SupineMult;
		}
		return num;
	}

	public static bool IsTorsoOrgan(WoundType t)
	{
		if (t != WoundType.Liver && t != WoundType.Spleen && t != WoundType.VenaCava && t != WoundType.Kidney && t != WoundType.Stomach && t != WoundType.Gut && t != WoundType.Bladder)
		{
			return t == WoundType.Lung;
		}
		return true;
	}

	public float ExternalBleed(Rules r)
	{
		float num = 0f;
		foreach (Wound wound in Wounds)
		{
			if (!IsInternal(wound.Type))
			{
				num += wound.Bleed(r);
			}
		}
		return num;
	}

	public static bool IsInternal(WoundType t)
	{
		if (t != WoundType.Liver && t != WoundType.Spleen && t != WoundType.VenaCava && t != WoundType.Kidney && t != WoundType.Stomach && t != WoundType.Gut && t != WoundType.Bladder && t != WoundType.Lung && t != WoundType.Aorta)
		{
			return t == WoundType.Heart;
		}
		return true;
	}

	public bool Has(WoundType t)
	{
		return Wounds.Any((Wound w) => w.Type == t);
	}

	public Wound TopBleeder()
	{
		Wound wound = null;
		foreach (Wound wound2 in Wounds)
		{
			if (wound2.BledPct > 0.01f && (wound == null || wound2.BledPct > wound.BledPct))
			{
				wound = wound2;
			}
		}
		return wound;
	}

	public Wound AddWound(WoundType t, BodyPart p, int nowMs)
	{
		Wound wound = Wounds.FirstOrDefault((Wound w) => w.Type == t && w.Part == p);
		if (wound != null && t != WoundType.Flesh)
		{
			wound.Bandaged = false;
			wound.Sealed = false;
			wound.Stabilized = false;
			wound.Disinfected = false;
			return wound;
		}
		Wound wound2 = new Wound
		{
			Type = t,
			Part = p
		};
		Wounds.Add(wound2);
		if (Wounds.Count > 24)
		{
			Wounds.RemoveAt(0);
		}
		return wound2;
	}

	public string Advance(float dtSec, float dtGameMin, Rules r, float bloodGainCap = -1f)
	{
		if (State == PatientState.Dead)
		{
			DeadSec += dtSec;
			return null;
		}
		string text = null;
		float num = 0f;
		foreach (Wound wound in Wounds)
		{
			WoundRule woundRule = r.R(wound.Type);
			wound.AgeSec += dtSec;
			wound.GameMin += dtGameMin;
			float num2 = WoundBleed(wound, r);
			if (num2 > 0f)
			{
				wound.BledPct += num2 * BleedMult * StimBleedMult * dtSec;
			}
			num += num2;
			if (!(woundRule.DeathSeconds > 0f))
			{
				goto IL_0151;
			}
			int num3;
			if (FieldStabilizeStopsWorsening && wound.Stabilized && wound.Type != WoundType.Flesh && wound.Type != WoundType.Fracture && wound.Type != WoundType.Bruise && wound.Type != WoundType.Concussion)
			{
				num3 = 1;
			}
			else if (wound.Type != WoundType.Lung || !wound.Sealed)
			{
				if (wound.Type == WoundType.Heart && r.HeartTreatable)
				{
					num3 = (wound.Stabilized ? 1 : 0);
					if (num3 != 0)
					{
						goto IL_02f9;
					}
				}
				else
				{
					num3 = 0;
				}
				wound.TimerSec += dtSec;
			}
			else
			{
				num3 = 1;
			}
			goto IL_02f9;
			IL_02f9:
			if (num3 == 0 && wound.TimerSec >= woundRule.DeathSeconds && text == null)
			{
				text = ((wound.Type == WoundType.Lung) ? "drowned in his own blood (lung)" : Names.Wound(wound.Type));
			}
			goto IL_0151;
			IL_0151:
			if (woundRule.DeathGameHours > 0f && (!r.GutStabilizeCures || !wound.Stabilized) && wound.GameMin >= woundRule.DeathGameHours * 60f && text == null)
			{
				text = Names.Wound(wound.Type) + " (peritonitis)";
			}
			if (woundRule.Infects && wound.Open && !wound.Disinfected)
			{
				wound.OpenGameMin += dtGameMin;
				if (!wound.Infected && wound.OpenGameMin >= r.InfectionGameHours * 60f)
				{
					wound.Infected = true;
				}
			}
			if (wound.Infected && !wound.Disinfected)
			{
				wound.InfectedGameMin += dtGameMin;
				if (r.InfectionKills && wound.InfectedGameMin >= r.InfectionLethalGameHours * 60f && text == null)
				{
					text = "infection";
				}
			}
			if (wound.Tourniquet)
			{
				wound.TourniquetGameMin += dtGameMin;
				if (!wound.LimbLost && wound.TourniquetGameMin >= r.TourniquetLimbLossGameHours * 60f)
				{
					wound.LimbLost = true;
				}
			}
			if (wound.Type == WoundType.Head && text == null)
			{
				bool flag = !string.IsNullOrEmpty(wound.TrackText) && wound.TrackText.IndexOf("brain", StringComparison.OrdinalIgnoreCase) >= 0;
				if (r.HeadKills || (IsPlayer && flag && PlayerBrainGunshotKill))
				{
					text = (flag ? "brain destroyed (gunshot through the brain)" : "head");
				}
			}
			if (IsPlayer && !string.IsNullOrEmpty(ImmediateCritical) && text == null)
			{
				text = ImmediateCritical;
			}
		}
		float blood = Blood;
		float num4 = ((TonicBleedMult > 0f) ? TonicBleedMult : 1f);
		float num5 = num * BleedMult * StimBleedMult * num4;
		if (IsPlayer && r.PlayerMaxBleedPerSec > 0f && num5 > r.PlayerMaxBleedPerSec)
		{
			num5 = r.PlayerMaxBleedPerSec;
		}
		if (!IsPlayer && r.NpcMaxBleedPerSec > 0f && num5 > r.NpcMaxBleedPerSec)
		{
			num5 = r.NpcMaxBleedPerSec;
		}
		Blood -= num5 * dtSec;
		if (!Infected)
		{
			float num6 = ((BloodRegenMult >= 0f) ? BloodRegenMult : 1f);
			if (num6 > 0f && r.BloodRegenPerGameHour > 0f && dtGameMin > 0f)
			{
				Blood = Math.Min(r.BloodMax, Blood + r.BloodRegenPerGameHour / 60f * dtGameMin * num6);
			}
		}
		if (bloodGainCap >= 0f && Blood > blood + bloodGainCap)
		{
			Blood = blood + bloodGainCap;
		}
		if (Blood > r.BloodMax)
		{
			Blood = r.BloodMax;
		}
		if (Blood <= 0f)
		{
			Blood = 0f;
			if (text == null)
			{
				text = "blood loss";
			}
		}
		return text;
	}

	public void MarkDead(string cause, bool byUs)
	{
		if (State != PatientState.Dead)
		{
			State = PatientState.Dead;
			try
			{
				OnDeadVerdict?.Invoke(Ped);
			}
			catch
			{
			}
			DeadSec = 0f;
			if (StickyDead099125 && !IsPlayer)
			{
				int nowT = Environment.TickCount;
				if (FirstDeadAt099125.TryGetValue(Ped, out var t0) && (uint)(nowT - t0) < 1800000u)
				{
					DeadSec = (float)(nowT - t0) / 1000f;
				}
				else
				{
					FirstDeadAt099125[Ped] = nowT;
				}
			}
			Cause = cause;
			KilledByUs = byUs;
		}
	}

	public bool InShock(Rules r)
	{
		return Blood < r.ShockBlood;
	}

	public string CprBlocker(Rules r)
	{
		if (State != PatientState.Dead)
		{
			return "He's not dead.";
		}
		if (DeadSec > r.CprWindowSeconds)
		{
			return "Too late. He's been gone more than " + (int)r.CprWindowSeconds + "s.";
		}
		if (!Has(WoundType.Heart) || !r.HeartTreatable || !Wounds.Any((Wound w) => w.Type == WoundType.Heart && w.Stabilized))
		{
			if (Has(WoundType.Head))
			{
				return "Head wound. Nothing to bring back.";
			}
			if (Has(WoundType.Heart))
			{
				return "His heart is destroyed.";
			}
		}
		if (Has(WoundType.Aorta))
		{
			return "His aorta is torn.";
		}
		if (Blood < r.CprMinBlood)
		{
			return "He bled out. No blood left to pump.";
		}
		if (ExternalBleed(r) > r.CprMaxBleed)
		{
			return "Stop the bleeding first.";
		}
		if (Wounds.Any((Wound w) => w.Type == WoundType.Lung && !w.Sealed))
		{
			return "Seal his chest first.";
		}
		return null;
	}

	public string Unsurvivable(Rules r)
	{
		if (Has(WoundType.Head))
		{
			return "brain destroyed";
		}
		if (Has(WoundType.Heart) && (!r.HeartTreatable || !Wounds.Any((Wound w) => w.Type == WoundType.Heart && w.Stabilized)))
		{
			return "heart destroyed";
		}
		if (Has(WoundType.Aorta))
		{
			return "aorta torn";
		}
		if (Blood < r.CprMinBlood)
		{
			return "bled out";
		}
		return null;
	}

	public bool Revivable(Rules r)
	{
		if (State == PatientState.Dead && DeadSec <= r.CprWindowSeconds)
		{
			return Unsurvivable(r) == null;
		}
		return false;
	}

	public int ReviveSecondsLeft(Rules r)
	{
		return Math.Max(0, (int)Math.Ceiling(r.CprWindowSeconds - DeadSec));
	}

	public string DeadHeadline(Rules r)
	{
		if (State != PatientState.Dead)
		{
			return null;
		}
		if (!Revivable(r))
		{
			return "DEAD - cause: " + PostMortemCause(r);
		}
		return "NO PULSE - CRITICAL (" + ReviveSecondsLeft(r) + "s)";
	}

	public string PostMortemCause(Rules r)
	{
		string text = Unsurvivable(r);
		Wound wound = TopBleeder();
		string text2 = ((wound != null) ? Names.Wound(wound.Type) : null);
		switch (text)
		{
		case "brain destroyed":
			return "head";
		case "heart destroyed":
			return "heart";
		case "aorta torn":
			return "aorta";
		default:
		{
			string text3 = Cause ?? "";
			if (text == "bled out" || text3.IndexOf("blood", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("bled", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (text2 == null)
				{
					return "blood loss";
				}
				return text2 + "/blood loss";
			}
			if (text3.Length > 0)
			{
				if (text3.Length <= 40)
				{
					return text3;
				}
				return text3.Substring(0, 40);
			}
			if (text != null)
			{
				return text;
			}
			return text2 ?? "unknown";
		}
		}
	}

	public void Revive(Rules r)
	{
		try
		{
			OnRevived?.Invoke(Ped);
		}
		catch
		{
		}
		FirstDeadAt099125.Remove(Ped);
		State = PatientState.Alive;
		DeadSec = 0f;
		Revived = true;
		Cause = null;
		KilledByUs = false;
		foreach (Wound wound in Wounds)
		{
			WoundRule woundRule = r.R(wound.Type);
			if (woundRule.DeathSeconds > 0f)
			{
				wound.TimerSec = Math.Min(wound.TimerSec, woundRule.DeathSeconds * 0.5f);
			}
		}
	}
}

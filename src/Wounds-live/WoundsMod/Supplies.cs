using System;
using System.Collections.Generic;

namespace WoundsMod;

public sealed class Supplies
{
	public bool Infinite;

	public bool ImprovisedSplint;

	public static bool ReviveUsesStimulant = true;

	public readonly Dictionary<TreatKind, int> Count = new Dictionary<TreatKind, int>();

	public Func<TreatKind, int> SatchelCount;

	public Func<TreatKind, bool> SatchelUse;

	public int Own(TreatKind k)
	{
		if (!Count.TryGetValue(k, out var value))
		{
			return 0;
		}
		return value;
	}

	public int Satchel(TreatKind k)
	{
		if (SatchelCount == null)
		{
			return 0;
		}
		try
		{
			return Math.Max(0, SatchelCount(k));
		}
		catch
		{
			return 0;
		}
	}

	public int Get(TreatKind k)
	{
		return Own(k) + Satchel(k);
	}

	public string Use(TreatKind k, int n = 1)
	{
		TreatKind? treatKind = Need(k);
		if (Infinite || !treatKind.HasValue)
		{
			if (!Infinite)
			{
				return "none needed";
			}
			return "unlimited";
		}
		TreatKind value = treatKind.Value;
		string result = "";
		for (int i = 0; i < n; i++)
		{
			if (Own(value) > 0)
			{
				Count[value] = Own(value) - 1;
				result = "own stock";
			}
			else
			{
				result = ((SatchelUse != null && SatchelUse(value)) ? "satchel" : ((value == TreatKind.Splint && ImprovisedSplint) ? "improvised" : "none left"));
			}
		}
		return result;
	}

	public string OwnSummary()
	{
		return "bandages " + Own(TreatKind.Bandage) + ", tourniquets " + Own(TreatKind.Tourniquet) + ", splints " + Own(TreatKind.Splint) + ", chest seals " + Own(TreatKind.ChestSeal) + ", disinfectant " + Own(TreatKind.Disinfect) + ", stimulants " + Own(TreatKind.Stimulant);
	}

	public static string ItemName(TreatKind k)
	{
		return Need(k).GetValueOrDefault(k) switch
		{
			TreatKind.Bandage => "bandage", 
			TreatKind.Tourniquet => "tourniquet", 
			TreatKind.Splint => "splint", 
			TreatKind.ChestSeal => "chest seal", 
			TreatKind.Disinfect => "carbolic acid", 
			TreatKind.Stimulant => "stimulant", 
			TreatKind.Checkup => "doctor's checkup", 
			TreatKind.TraumaKit => "trauma kit", 
			_ => DoctorDrug.Get(k)?.Name ?? k.ToString().ToLowerInvariant(), 
		};
	}

	public static TreatKind? Need(TreatKind k)
	{
		switch (k)
		{
		case TreatKind.Bandage:
		case TreatKind.Stabilize:
			return TreatKind.Bandage;
		case TreatKind.Tourniquet:
			return TreatKind.Tourniquet;
		case TreatKind.Splint:
			return TreatKind.Splint;
		case TreatKind.ChestSeal:
			return TreatKind.ChestSeal;
		case TreatKind.Disinfect:
			return TreatKind.Disinfect;
		case TreatKind.Stimulant:
			return TreatKind.Stimulant;
		case TreatKind.TraumaKit:
			return TreatKind.TraumaKit;
		case TreatKind.Revive:
			if (!ReviveUsesStimulant)
			{
				return null;
			}
			return TreatKind.Stimulant;
		default:
			if (DoctorDrug.Is(k))
			{
				return k;
			}
			return null;
		}
	}

	public string Summary()
	{
		if (!Infinite)
		{
			return "bandages " + Get(TreatKind.Bandage) + ", tourniquets " + Get(TreatKind.Tourniquet) + ", splints " + Get(TreatKind.Splint) + ", chest seals " + Get(TreatKind.ChestSeal) + ", disinfectant " + Get(TreatKind.Disinfect) + ", stimulants " + Get(TreatKind.Stimulant);
		}
		return "unlimited supplies";
	}

	public bool HasFor(TreatKind k)
	{
		TreatKind? treatKind = Need(k);
		if (!Infinite && treatKind.HasValue)
		{
			if (Get(treatKind.Value) < 1)
			{
				if (treatKind.Value == TreatKind.Splint)
				{
					return ImprovisedSplint;
				}
				return false;
			}
			return true;
		}
		return true;
	}
}

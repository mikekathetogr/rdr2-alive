using System;
using System.Collections.Generic;
using System.Linq;

namespace WoundsMod;

public static class Treatment
{
	public sealed class Durations
	{
		public int Bandage = 5000;

		public int Tourniquet = 4000;

		public int Splint = 7000;

		public int ChestSeal = 5000;

		public int Disinfect = 3000;

		public int Stabilize = 10000;

		public int Cpr = 8000;
	}

	public static bool OneDressingPerLimb = true;

	// 0.9.9.108 trauma kit
	public static bool TraumaKitOn = true;

	public static int TraumaKitMs = 20000;

	public static List<TreatOption> Options(Patient p, bool self, Rules r, Supplies s, Durations d, bool allowSelfStabilize = true, ICollection<Wound> known = null, bool onlyRelevant = false)
	{
		List<TreatOption> list = OptionsRaw(p, self, r, s, d, allowSelfStabilize, known, onlyRelevant);
		list = MergeLimbDressings(list);
		foreach (TreatOption item in list)
		{
			item.Uses = UsesText(item, p, r, s, d);
		}
		return list;
	}

	private static List<TreatOption> MergeLimbDressings(List<TreatOption> list)
	{
		int count = list.Count;
		int[] array = new int[count];
		int[] array2 = new int[count];
		bool[] array3 = new bool[count];
		for (int i = 0; i < count; i++)
		{
			TreatOption treatOption = list[i];
			array[i] = (int)treatOption.Kind;
			array2[i] = (int)((treatOption.Target == null) ? ((BodyPart)(-1)) : treatOption.Target.Part);
			array3[i] = treatOption.Target != null && treatOption.Kind != TreatKind.StopBleeding && Names.IsLimb(treatOption.Target.Part);
		}
		int[] array4 = LimbDressingRules.Merge(OneDressingPerLimb, array, array2, array3, 1, 0);
		List<TreatOption> list2 = new List<TreatOption>(count);
		for (int j = 0; j < count; j++)
		{
			if (array4[j] < 0)
			{
				list2.Add(list[j]);
				continue;
			}
			TreatOption treatOption2 = list[array4[j]];
			if (treatOption2.Also == null)
			{
				treatOption2.Also = new List<Wound>();
			}
			treatOption2.Also.Add(list[j].Target);
		}
		foreach (TreatOption item in list2)
		{
			if (item.Also != null && item.Also.Count != 0)
			{
				item.Label = ((item.Kind == TreatKind.Tourniquet) ? "Tourniquet: " : "Bandage: ") + Names.Part(item.Target.Part) + " (" + (item.Also.Count + 1) + " wounds)";
			}
		}
		return list2;
	}

	public static string UsesText(TreatOption x, Patient p, Rules r, Supplies s, Durations d)
	{
		Func<TreatKind, string> func = delegate(TreatKind k)
		{
			string text = ((k == TreatKind.ChestSeal) ? "chest seal" : ((k == TreatKind.TraumaKit) ? "trauma kit" : k.ToString().ToLowerInvariant()));
			return (!s.Infinite) ? (text + ", " + s.Get(k) + " left") : (text + ", unlimited");
		};
		if (x.Kind == TreatKind.StopBleeding)
		{
			List<TreatOption> list = StopBleedingPlan(p, r, s, d);
			if (list.Count == 0)
			{
				return "nothing usable left";
			}
			return string.Join(" + ", from q in list
				group q by Supplies.Need(q.Kind) ?? q.Kind into g
				select g.Count() + " " + ((g.Key == TreatKind.ChestSeal) ? "chest seal" : g.Key.ToString().ToLowerInvariant()) + ((g.Count() > 1) ? "s" : "")) + (s.Infinite ? "" : (" (" + s.Summary() + ")"));
		}
		TreatKind? treatKind = Supplies.Need(x.Kind);
		if (treatKind.HasValue)
		{
			return func(treatKind.Value);
		}
		return "hands only";
	}

	private static List<TreatOption> OptionsRaw(Patient p, bool self, Rules r, Supplies s, Durations d, bool allowSelfStabilize, ICollection<Wound> known, bool onlyRelevant)
	{
		List<TreatOption> list = new List<TreatOption>();
		List<Wound> list2 = ((known == null) ? p.Wounds : p.Wounds.Where(known.Contains).ToList());
		int num = list2.Count((Wound w) => w.Bleed(r) > 0.0001f && (r.R(w.Type).CanBandage || r.R(w.Type).CanTourniquet || r.R(w.Type).CanSeal || LimbNeedsTourniquet(w, r)) && !w.Bandaged && !w.Tourniquet && !w.Sealed);
		if (p.State == PatientState.Dead)
		{
			if (!p.Revivable(r))
			{
				return list;
			}
			if (!self)
			{
				list.Add(new TreatOption
				{
					Kind = TreatKind.Cpr,
					Label = "Revive (CPR)",
					DurationMs = d.Cpr,
					Blocked = CprBlock(p, r, s)
				});
			}
			int num2 = ((num > 1) ? StopBleedingPlan(p, r, s, d).Count : 0);
			if (num2 > 1)
			{
				list.Add(new TreatOption
				{
					Kind = TreatKind.StopBleeding,
					Label = "Stop bleeding (" + num2 + ")",
					DurationMs = 0
				});
			}
			{
				foreach (Wound item in list2)
				{
					AddWoundOptions(list, item, r, s, d, dead: true);
				}
				return list;
			}
		}
		TraumaKitOption108(list, p, r, s);
		int num3 = ((num > 1) ? StopBleedingPlan(p, r, s, d).Count : 0);
		if (num3 > 1)
		{
			list.Add(new TreatOption
			{
				Kind = TreatKind.StopBleeding,
				Label = "Stop bleeding (" + num3 + ")",
				DurationMs = 0
			});
		}
		foreach (Wound item2 in list2)
		{
			AddWoundOptions(list, item2, r, s, d, dead: false);
		}
		bool flag = !onlyRelevant || (!p.Stabilized && (!self || list2.Any((Wound w) => Patient.IsInternal(w.Type)) || p.InShock(r)));
		if (!p.Stabilized && list2.Count == 0 && p.Wounds.Count == 0 && !p.InShock(r))
		{
			flag = false;
		}
		if ((!self || allowSelfStabilize) && flag)
		{
			TreatOption treatOption = new TreatOption
			{
				Kind = TreatKind.Stabilize,
				Label = (p.Stabilized ? "Stabilized" : "Stabilize"),
				DurationMs = d.Stabilize
			};
			if (p.Stabilized)
			{
				treatOption.Blocked = "Already stabilized.";
			}
			else if (p.ExternalBleed(r) > r.StabilizeMaxExternalBleed)
			{
				treatOption.Blocked = "Stop the outside bleeding first.";
			}
			else if (p.Wounds.Any((Wound w) => w.Type == WoundType.Lung && !w.Sealed))
			{
				treatOption.Blocked = "Seal his chest first.";
			}
			else if (!s.HasFor(TreatKind.Stabilize))
			{
				treatOption.Blocked = NeedText(TreatKind.Bandage);
			}
			list.Add(treatOption);
		}
		return list;
	}

	private static string CprBlock(Patient p, Rules r, Supplies s)
	{
		string text = p.CprBlocker(r);
		if (text == null)
		{
			return null;
		}
		if (text.StartsWith("Seal"))
		{
			if (!s.HasFor(TreatKind.ChestSeal))
			{
				return "chest open, NEED A CHEST SEAL";
			}
			return "seal chest first";
		}
		if (text.StartsWith("Stop the bleeding"))
		{
			return "stop bleeding first";
		}
		return text.TrimEnd('.');
	}

	public static bool LimbNeedsTourniquet(Wound w, Rules r)
	{
		if (w == null || w.Tourniquet || !Names.IsLimb(w.Part))
		{
			return false;
		}
		if (w.Type == WoundType.Bruise || w.Type == WoundType.Concussion)
		{
			return false;
		}
		return w.Bleed(r) > 0.0001f;
	}

	private static void AddWoundOptions(List<TreatOption> o, Wound w, Rules r, Supplies s, Durations d, bool dead)
	{
		WoundRule woundRule = r.R(w.Type);
		if (!w.Tourniquet && (woundRule.CanTourniquet || LimbNeedsTourniquet(w, r)))
		{
			o.Add(Opt(TreatKind.Tourniquet, w, "Tourniquet: " + w.Label, d.Tourniquet, s));
		}
		if (woundRule.CanSeal && !w.Sealed)
		{
			o.Add(Opt(TreatKind.ChestSeal, w, "Chest seal: " + w.Label, d.ChestSeal, s));
		}
		if (woundRule.CanBandage && !w.Bandaged && !w.Tourniquet && (w.Type != WoundType.Fracture || !w.Splinted) && (!woundRule.CanSeal || !w.Sealed))
		{
			o.Add(Opt(TreatKind.Bandage, w, ((w.Type == WoundType.NeckArtery) ? "Pressure dressing: " : "Bandage: ") + w.Label, d.Bandage, s));
		}
		if (!dead)
		{
			if (w.Type == WoundType.Fracture && !w.Splinted)
			{
				o.Add(Opt(TreatKind.Splint, w, "Splint: " + Names.Part(w.Part), d.Splint, s));
			}
			if (w.Infected && !w.Disinfected)
			{
				o.Add(Opt(TreatKind.Disinfect, w, "Disinfect (infected): " + w.Label, d.Disinfect, s));
			}
			else if (w.Open && !w.Disinfected && woundRule.Infects && w.Type != WoundType.Fracture)
			{
				o.Add(Opt(TreatKind.Disinfect, w, "Clean: " + w.Label, d.Disinfect, s));
			}
		}
	}

	private static TreatOption Opt(TreatKind k, Wound w, string label, int ms, Supplies s)
	{
		return new TreatOption
		{
			Kind = k,
			Target = w,
			Label = label,
			DurationMs = ms,
			Blocked = (s.HasFor(k) ? null : NeedText(k))
		};
	}

	public static string NeedText(TreatKind k)
	{
		string text = Supplies.ItemName(k);
		string text2 = ((text.Length > 0 && "aeiou".IndexOf(text[0]) >= 0) ? "AN " : "A ");
		return "NEED " + text2 + text.ToUpperInvariant();
	}

	public static string StopBleedingNeeds(Patient p, Rules r, Supplies s)
	{
		List<string> list = new List<string>();
		HashSet<TreatKind> hashSet = new HashSet<TreatKind>();
		foreach (Wound item in p.Wounds.OrderByDescending((Wound x) => x.Bleed(r)))
		{
			if (item.Bleed(r) <= 0.0001f || item.Bandaged || item.Tourniquet || item.Sealed)
			{
				continue;
			}
			WoundRule woundRule = r.R(item.Type);
			TreatKind treatKind;
			if (woundRule.CanTourniquet || LimbNeedsTourniquet(item, r))
			{
				treatKind = TreatKind.Tourniquet;
			}
			else if (woundRule.CanSeal)
			{
				treatKind = TreatKind.ChestSeal;
			}
			else
			{
				if (!woundRule.CanBandage)
				{
					continue;
				}
				treatKind = TreatKind.Bandage;
			}
			if (!s.HasFor(treatKind) && hashSet.Add(treatKind))
			{
				string text = Supplies.ItemName(treatKind);
				list.Add(((text.Length > 0 && "aeiou".IndexOf(text[0]) >= 0) ? "an " : "a ") + text + " (" + Names.Wound(item.Type) + ")");
				if (list.Count >= 2)
				{
					break;
				}
			}
		}
		if (list.Count == 0)
		{
			return "Nothing you carry stops this bleeding (internal - get him to a doctor).";
		}
		return "Need " + string.Join(" and ", list) + ".";
	}

	public static string Apply(Patient p, TreatOption opt, Rules r, Supplies s)
	{
		Wound target = opt.Target;
		switch (opt.Kind)
		{
		case TreatKind.Tourniquet:
			s.Use(TreatKind.Tourniquet);
			target.Tourniquet = true;
			target.TourniquetGameMin = 0f;
			if (opt.Also != null)
			{
				foreach (Wound item in opt.Also)
				{
					if (item != null && !item.Tourniquet)
					{
						item.Tourniquet = true;
						item.TourniquetGameMin = 0f;
					}
				}
			}
			if (target.Type != WoundType.FemoralArtery && target.Type != WoundType.BrachialArtery)
			{
				Log.Info("tourniquet: " + target.Label + " - stops the bleed fast, the clock is running");
			}
			return "Tourniquet on. " + Names.Part(target.Part) + " is out of action.";
		case TreatKind.Bandage:
		{
			bool lodged2 = target.Lodged;
			target.Lodged = false;
			s.Use(TreatKind.Bandage);
			target.Bandaged = true;
			if (opt.Also != null)
			{
				foreach (Wound item2 in opt.Also)
				{
					if (item2 != null)
					{
						item2.Lodged = false;
						item2.Bandaged = true;
					}
				}
			}
			return (lodged2 ? "Pulled the arrow out and bandaged " : "Bandaged ") + target.Label + ".";
		}
		case TreatKind.ChestSeal:
		{
			bool lodged = target.Lodged;
			target.Lodged = false;
			s.Use(TreatKind.ChestSeal);
			target.Sealed = true;
			return (lodged ? "Pulled the arrow out. " : "") + "Chest sealed. Breathing, barely.";
		}
		case TreatKind.Splint:
			s.Use(TreatKind.Splint);
			target.Splinted = true;
			return "Splinted " + Names.Part(target.Part) + ".";
		case TreatKind.Disinfect:
			s.Use(TreatKind.Disinfect);
			target.Disinfected = true;
			target.Infected = false;
			target.InfectedGameMin = 0f;
			return "Cleaned " + target.Label + ".";
		case TreatKind.Stabilize:
			s.Use(TreatKind.Stabilize);
			p.Stabilized = true;
			foreach (Wound wound in p.Wounds)
			{
				wound.Stabilized = true;
			}
			return "Stabilized. He'll live if nothing else goes wrong.";
		case TreatKind.TraumaKit:
			return TraumaKitApply108(p, r, s);
		case TreatKind.Cpr:
		{
			string text = p.CprBlocker(r);
			if (text != null)
			{
				return "CPR failed: " + text;
			}
			p.Revive(r);
			return "He's breathing again.";
		}
		default:
			return "";
		}
	}

	// 0.9.9.108: the trauma kit treats everything the menu would list, in one go, with one kit (no bandages/splints used):
	// outside bleeding dressed (chest wound sealed, artery that can't be dressed gets a tourniquet), fractures splinted,
	// open/infected wounds cleaned, then stabilized. It does NOT heal: wounds, pain and lost blood stay.
	private static bool TraumaKitNeeded108(Patient p, Rules r)
	{
		if (p.Wounds.Count == 0)
		{
			return !p.Stabilized && p.InShock(r);
		}
		foreach (Wound w in p.Wounds)
		{
			WoundRule wr = r.R(w.Type);
			if (w.Bleed(r) > 0.0001f && !w.Bandaged && !w.Tourniquet && !w.Sealed && (wr.CanBandage || wr.CanSeal || wr.CanTourniquet || LimbNeedsTourniquet(w, r)))
			{
				return true;
			}
			if ((w.Type == WoundType.Fracture && !w.Splinted) || (w.Infected && !w.Disinfected) || (w.Open && !w.Disinfected && wr.Infects && w.Type != WoundType.Fracture))
			{
				return true;
			}
		}
		return !p.Stabilized;
	}

	private static void TraumaKitOption108(List<TreatOption> list, Patient p, Rules r, Supplies s)
	{
		if (!TraumaKitOn || s.Infinite || s.Get(TreatKind.TraumaKit) <= 0 || !TraumaKitNeeded108(p, r))
		{
			return;
		}
		list.Insert(0, new TreatOption
		{
			Kind = TreatKind.TraumaKit,
			Label = "Trauma kit: treat every wound (" + s.Get(TreatKind.TraumaKit) + " left)",
			DurationMs = TraumaKitMs
		});
	}

	private static string TraumaKitApply108(Patient p, Rules r, Supplies s)
	{
		s.Use(TreatKind.TraumaKit);
		int dressed = 0;
		int splinted = 0;
		int cleaned = 0;
		foreach (Wound w in p.Wounds)
		{
			WoundRule wr = r.R(w.Type);
			if (w.Bleed(r) > 0.0001f && !w.Bandaged && !w.Tourniquet && !w.Sealed)
			{
				if (wr.CanSeal)
				{
					w.Lodged = false;
					w.Sealed = true;
					dressed++;
				}
				else if (wr.CanBandage)
				{
					w.Lodged = false;
					w.Bandaged = true;
					dressed++;
				}
				else if (wr.CanTourniquet || LimbNeedsTourniquet(w, r))
				{
					w.Tourniquet = true;
					w.TourniquetGameMin = 0f;
					dressed++;
				}
			}
			if (w.Type == WoundType.Fracture && !w.Splinted)
			{
				w.Splinted = true;
				splinted++;
			}
			if ((w.Infected && !w.Disinfected) || (w.Open && !w.Disinfected && wr.Infects && w.Type != WoundType.Fracture))
			{
				w.Disinfected = true;
				w.Infected = false;
				w.InfectedGameMin = 0f;
				cleaned++;
			}
		}
		p.Stabilized = true;
		foreach (Wound w2 in p.Wounds)
		{
			w2.Stabilized = true;
		}
		Log.Info("[TRAUMAKIT] used: dressed " + dressed + ", splinted " + splinted + ", cleaned " + cleaned + ", stabilized (" + p.Wounds.Count + " wounds; nothing healed)");
		return "Trauma kit: " + dressed + " dressed, " + splinted + " splinted, " + cleaned + " cleaned, stabilized. Still hurt - but you'll live.";
	}

	public static List<TreatOption> StopBleedingPlan(Patient p, Rules r, Supplies s, Durations d)
	{
		List<TreatOption> list = new List<TreatOption>();
		Dictionary<TreatKind, int> dictionary = new Dictionary<TreatKind, int>();
		foreach (Wound item in p.Wounds.OrderByDescending((Wound x) => x.Bleed(r)))
		{
			if (item.Bleed(r) <= 0.0001f || item.Bandaged || item.Tourniquet || item.Sealed)
			{
				continue;
			}
			WoundRule woundRule = r.R(item.Type);
			TreatKind treatKind;
			if (woundRule.CanTourniquet || LimbNeedsTourniquet(item, r))
			{
				treatKind = TreatKind.Tourniquet;
			}
			else if (woundRule.CanSeal)
			{
				treatKind = TreatKind.ChestSeal;
			}
			else
			{
				if (!woundRule.CanBandage)
				{
					continue;
				}
				treatKind = TreatKind.Bandage;
			}
			dictionary.TryGetValue(treatKind, out var value);
			if (!s.Infinite && s.Get(treatKind) - value < 1)
			{
				if (treatKind != TreatKind.Tourniquet || !woundRule.CanBandage || s.Get(TreatKind.Bandage) - (dictionary.ContainsKey(TreatKind.Bandage) ? dictionary[TreatKind.Bandage] : 0) < 1)
				{
					continue;
				}
				treatKind = TreatKind.Bandage;
				dictionary.TryGetValue(treatKind, out value);
			}
			dictionary[treatKind] = value + 1;
			int durationMs = treatKind switch
			{
				TreatKind.ChestSeal => d.ChestSeal, 
				TreatKind.Tourniquet => d.Tourniquet, 
				_ => d.Bandage, 
			};
			list.Add(new TreatOption
			{
				Kind = treatKind,
				Target = item,
				Label = treatKind.ToString() + ": " + item.Label,
				DurationMs = durationMs
			});
		}
		return list;
	}
}

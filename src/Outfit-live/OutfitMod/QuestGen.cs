using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class QuestGen
{
	public static readonly string[] TypeNames = new string[6] { "Legal", "Illegal", "Boring", "Funny", "Delivery", "Assassination" };

	public static readonly QuestTmpl[] Tmpls = new QuestTmpl[18]
	{
		new QuestTmpl
		{
			Id = "bounty",
			Type = QuestType.Legal,
			Runtime = "justice",
			Law = 3.0,
			Respect = 6,
			Ask = "{T} is wanted for horse theft and the sheriff's too lazy to go get him. Bring him in - alive pays better.",
			Accept = "Bring in {T}, alive if you can. The circle on your map is where he was seen."
		},
		new QuestTmpl
		{
			Id = "guard",
			Type = QuestType.Legal,
			Runtime = "watch",
			Law = 2.0,
			Respect = 4,
			Ask = "Stand guard by my store while the payroll sits in the safe. Nobody walks off with it.",
			Accept = "Stay near the circle on your map until the payroll's gone ({W} min)."
		},
		new QuestTmpl
		{
			Id = "horse",
			Type = QuestType.Legal,
			Runtime = "horse",
			Law = 1.0,
			Respect = 5,
			Ask = "{T} rode off on my mare. Get her back and you'll be paid fair.",
			Accept = "Deal with {T}, then bring the horse back here."
		},
		new QuestTmpl
		{
			Id = "lean",
			Type = QuestType.Illegal,
			Runtime = "landlord",
			Law = -2.0,
			Respect = 2,
			Ask = "{T} owes my boss and he's late. Lean on him. Don't kill him, dead men don't pay.",
			Accept = "Lean on {T} - scare him or rough him up, but don't kill him."
		},
		new QuestTmpl
		{
			Id = "smuggle",
			Type = QuestType.Illegal,
			Runtime = "deliver",
			Law = -3.0,
			Respect = 1,
			Cargo = "crate of moonshine",
			Dilemma = "expose",
			DilemmaPct = 100,
			Ask = "Run a crate of moonshine to {D}. Don't open it, don't get stopped, don't ask.",
			Accept = "Get the crate to the drop in {D} (marked)."
		},
		new QuestTmpl
		{
			Id = "heist",
			Type = QuestType.Illegal,
			Runtime = "deliver",
			Law = -4.0,
			Respect = 1,
			Cargo = "payroll strongbox",
			Dilemma = "pocket",
			DilemmaPct = 100,
			Ask = "There's a payroll strongbox stashed by {D}. Collect it and hand it to my man there. You get your cut.",
			Accept = "Ride to {D}, collect the strongbox and hand it over (marked)."
		},
		new QuestTmpl
		{
			Id = "fence",
			Type = QuestType.Boring,
			Runtime = "watch",
			Respect = 2,
			Ask = "Watch my fence line for coyotes. That's it. That's the job.",
			Accept = "Keep watch by the circle on your map ({W} min)."
		},
		new QuestTmpl
		{
			Id = "sacks",
			Type = QuestType.Boring,
			Runtime = "watch",
			Respect = 2,
			Ask = "Sit with my feed sacks while I'm at the bank. Nobody touches them. Not even the birds.",
			Accept = "Sit with the sacks by the circle on your map ({W} min)."
		},
		new QuestTmpl
		{
			Id = "mail",
			Type = QuestType.Boring,
			Runtime = "deliver_near",
			Respect = 2,
			Cargo = "bundle of letters",
			Ask = "Take these letters across town. Nothing exciting. Folks just like their mail.",
			Accept = "Drop the letters at the marked spot."
		},
		new QuestTmpl
		{
			Id = "pig",
			Type = QuestType.Funny,
			Runtime = "deliver_near",
			Respect = 3,
			Cargo = "pig",
			Ask = "My prize pig Duchess ran off in a huff. Go find her ladyship. She answers to 'Your Grace'.",
			Accept = "Find where Duchess ran off to (marked). Bow if you have to."
		},
		new QuestTmpl
		{
			Id = "poem",
			Type = QuestType.Funny,
			Runtime = "deliver",
			Respect = 3,
			Cargo = "love poem",
			Ask = "Deliver this love poem to the widow in {D}. If she won't read it, read it to her. Out loud. With feeling.",
			Accept = "Get the poem to {D} (marked). With feeling."
		},
		new QuestTmpl
		{
			Id = "hat",
			Type = QuestType.Funny,
			Runtime = "watch",
			Respect = 2,
			Ask = "Hold my hat while I settle things with my brother-in-law. If it gets dusty, you don't get paid.",
			Accept = "Hold the hat by the circle ({W} min). Keep it clean."
		},
		new QuestTmpl
		{
			Id = "parcel",
			Type = QuestType.Delivery,
			Runtime = "deliver",
			Respect = 3,
			Cargo = "parcel",
			Dilemma = "pocket",
			DilemmaPct = 35,
			Ask = "Get this parcel to the general store in {D}. Handle it gentle.",
			Accept = "Take the parcel to {D} (marked)."
		},
		new QuestTmpl
		{
			Id = "message",
			Type = QuestType.Delivery,
			Runtime = "deliver",
			Respect = 3,
			Cargo = "message",
			Ask = "Carry a message to the doctor in {D}. It's urgent, so ride like you mean it.",
			Accept = "Carry the message to {D} (marked)."
		},
		new QuestTmpl
		{
			Id = "medicine",
			Type = QuestType.Delivery,
			Runtime = "deliver",
			Respect = 4,
			Law = 1.0,
			Cargo = "medicine",
			Ask = "Run this medicine to {D} before the fever takes the Hale girl.",
			Accept = "Get the medicine to {D} (marked). Quick."
		},
		new QuestTmpl
		{
			Id = "hit",
			Type = QuestType.Assassination,
			Runtime = "hit",
			Law = -5.0,
			Respect = 0,
			Dilemma = "spare",
			Ask = "{T} needs to stop breathing. Quietly. Nobody asks where the money came from.",
			Accept = "{T} is out past town (circle). Finish him - or don't, and live with it."
		},
		new QuestTmpl
		{
			Id = "witness",
			Type = QuestType.Assassination,
			Runtime = "hit",
			Law = -6.0,
			Respect = -2,
			Dilemma = "spare",
			Ask = "{T} saw something he shouldn't have. Make sure he never testifies.",
			Accept = "Find {T} (circle). He can't testify if he's dead. Or tied up and scared enough."
		},
		new QuestTmpl
		{
			Id = "cheat",
			Type = QuestType.Assassination,
			Runtime = "hit",
			Law = -4.0,
			Respect = 0,
			Dilemma = "spare",
			Ask = "{T} has been cheating at my tables for a month. End him.",
			Accept = "{T} is out past town (circle). End him, or bring him in alive."
		}
	};

	public static readonly DilemmaDef[] Dilemmas = new DilemmaDef[3]
	{
		new DilemmaDef
		{
			Id = "pocket",
			Prompt = "The {C} is heavier than it should be. Coins.",
			A = "Hand it over",
			B = "Pocket it",
			PayA = 1.0,
			PayB = 2.0,
			RelA = 5.0,
			RelB = -25.0,
			RespectA = 1,
			RespectB = -5,
			BetrayB = true
		},
		new DilemmaDef
		{
			Id = "expose",
			Prompt = "A deputy is watching the drop in {D}.",
			A = "Keep quiet, finish the job",
			B = "Tip off the deputy",
			PayA = 1.0,
			PayB = 0.0,
			LawA = -2.0,
			LawB = 6.0,
			RelA = 5.0,
			RelB = -30.0,
			RespectA = 0,
			RespectB = 2,
			BetrayB = true
		},
		new DilemmaDef
		{
			Id = "spare",
			Prompt = "{T} is at your mercy.",
			A = "Finish him",
			B = "Spare him",
			PayA = 1.0,
			PayB = 0.4,
			LawA = 0.0,
			LawB = 3.0,
			RelA = 8.0,
			RelB = -10.0,
			RespectA = 0,
			RespectB = 2
		}
	};

	public static readonly int[] BasePay = new int[6] { 12, 20, 6, 5, 8, 45 };

	public static readonly int[] BaseRisk = new int[6] { 30, 50, 5, 10, 15, 70 };

	public static readonly double[] TierMult = new double[4] { 1.0, 1.0, 1.6, 2.4 };

	public static string Name(QuestType t)
	{
		return TypeNames[(int)t];
	}

	public static QuestTmpl Tmpl(string id)
	{
		return Tmpls.FirstOrDefault((QuestTmpl t) => t.Id == id);
	}

	public static DilemmaDef Dilemma(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			return Dilemmas.FirstOrDefault((DilemmaDef d) => d.Id == id);
		}
		return null;
	}

	public static Dictionary<QuestType, int> DefaultWeights()
	{
		return new Dictionary<QuestType, int>
		{
			{
				QuestType.Legal,
				3
			},
			{
				QuestType.Illegal,
				2
			},
			{
				QuestType.Boring,
				2
			},
			{
				QuestType.Funny,
				1
			},
			{
				QuestType.Delivery,
				3
			},
			{
				QuestType.Assassination,
				1
			}
		};
	}

	public static Dictionary<QuestType, int> ParseWeights(string spec)
	{
		Dictionary<QuestType, int> w = DefaultWeights();
		string[] array = (spec ?? "").Split(',');
		foreach (string p in array)
		{
			int c = p.IndexOf(':');
			if (c > 0 && Enum.TryParse<QuestType>(p.Substring(0, c).Trim(), ignoreCase: true, out var t) && int.TryParse(p.Substring(c + 1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
			{
				w[t] = Math.Max(0, v);
			}
		}
		return w;
	}

	public static Dictionary<QuestType, int> Adjust(Dictionary<QuestType, int> w, QuestCtx c)
	{
		Dictionary<QuestType, int> a = new Dictionary<QuestType, int>(w ?? DefaultWeights());
		if (c == null)
		{
			return a;
		}
		if (c.RelJobs < 1 && c.Respect < 10.0)
		{
			a[QuestType.Assassination] = 0;
		}
		if (c.Law == LawTier.Trusted)
		{
			a[QuestType.Illegal] /= 2;
		}
		if (c.Law == LawTier.Marked || c.Law == LawTier.Hot)
		{
			a[QuestType.Legal] /= 2;
		}
		if (c.Respect <= -30.0)
		{
			a[QuestType.Assassination] = 0;
			a[QuestType.Legal] = 0;
		}
		if (c.RelBetrayals >= 2)
		{
			a[QuestType.Illegal] = 0;
			a[QuestType.Assassination] = 0;
			a[QuestType.Delivery] = 0;
		}
		if (a.Values.Sum() <= 0)
		{
			a[QuestType.Boring] = 1;
		}
		return a;
	}

	public static QuestType PickType(Random r, Dictionary<QuestType, int> w)
	{
		int total = w.Values.Sum((int v) => Math.Max(0, v));
		if (total <= 0)
		{
			return QuestType.Boring;
		}
		int x = r.Next(total);
		foreach (KeyValuePair<QuestType, int> kv in w.OrderBy((KeyValuePair<QuestType, int> k) => (int)k.Key))
		{
			x -= Math.Max(0, kv.Value);
			if (x < 0)
			{
				return kv.Key;
			}
		}
		return QuestType.Boring;
	}

	public static int Tier(Random r, QuestType t, double respect, int relJobs)
	{
		int tier = 1 + Math.Min(2, Math.Max(0, relJobs) / 2);
		if (respect >= 40.0)
		{
			tier++;
		}
		if (r.Next(100) < 25)
		{
			tier--;
		}
		if (t == QuestType.Assassination)
		{
			tier = Math.Max(2, tier);
		}
		if (t == QuestType.Boring || t == QuestType.Funny)
		{
			tier = Math.Min(2, tier);
		}
		return Math.Max(1, Math.Min(3, tier));
	}

	public static (float min, float max) Band(int tier, bool travel)
	{
		tier = Math.Max(1, Math.Min(3, tier));
		if (travel)
		{
			return tier switch
			{
				2 => (min: 1200f, max: CloseJobs07539 ? 2200f : 3000f), 
				1 => (min: 150f, max: 1200f), 
				_ => (min: CloseJobs07539 ? 2200f : 3000f, max: CloseJobs07539 ? 4500f : 9000f), 
			};
		}
		return tier switch
		{
			2 => (min: 220f, max: 480f), 
			1 => (min: 90f, max: 220f), 
			_ => (min: 480f, max: 900f), 
		};
	}

	public static float Distance(Random r, int tier, bool travel)
	{
		(float, float) b = Band(tier, travel);
		return b.Item1 + (float)r.NextDouble() * (b.Item2 - b.Item1);
	}

	public static (string key, string town, float distM)? Dest(Random r, int tier, List<(string key, string town, float distM)> dests)
	{
		if (dests == null || dests.Count == 0)
		{
			return null;
		}
		(float min, float max) b = Band(tier, travel: true);
		List<(string, string, float)> inBand = dests.Where(((string key, string town, float distM) d) => d.distM >= b.min && d.distM <= b.max).ToList();
		if (inBand.Count > 0)
		{
			return inBand[r.Next(inBand.Count)];
		}
		var near = dests.OrderBy(((string key, string town, float distM) d) => (!(d.distM < b.min)) ? (d.distM - b.max) : (b.min - d.distM)).First();
		// 0.7.539 (Mike 14 Dec 02:41 "the jobs should be fuckign closer": a tier 1 job in Valentine sent him 1.9 km to Strawberry
		// because no town is inside 150-1200 m). If the nearest town is well past the tier's range, the job stays in this town.
		if (CloseJobs07539 && near.distM > b.max * 1.2f)
		{
			return null;
		}
		return near;
	}

	// Outfit.ini CloseJobs=false restores the old ranges.
	public static bool CloseJobs07539 = true;

	public static int Pay(QuestType t, int tier, float distM, double mult = 1.0)
	{
		tier = Math.Max(1, Math.Min(3, tier));
		double km = (double)Math.Max(0f, distM) / 1000.0;
		int num;
		switch (t)
		{
		default:
			num = 3;
			break;
		case QuestType.Boring:
		case QuestType.Funny:
			num = 2;
			break;
		case QuestType.Delivery:
			num = 6;
			break;
		}
		double perKm = num;
		double v = ((double)BasePay[(int)t] * TierMult[tier] + perKm * km) * Math.Max(0.1, mult);
		return Math.Max(1, (int)Math.Round(v));
	}

	public static int Risk(QuestType t, int tier, float distM)
	{
		double km = (double)Math.Max(0f, distM) / 1000.0;
		return Math.Max(0, Math.Min(95, (int)Math.Round((double)(BaseRisk[(int)t] + Math.Max(1, Math.Min(3, tier)) * 8) + km * 4.0)));
	}

	public static string RiskWord(int risk)
	{
		if (risk >= 20)
		{
			if (risk >= 45)
			{
				if (risk >= 70)
				{
					return "deadly";
				}
				return "dangerous";
			}
			return "some risk";
		}
		return "easy";
	}

	public static int WatchMinutes(QuestType t, int tier, string tmpl)
	{
		if (!(tmpl == "hat"))
		{
			return ((t == QuestType.Legal) ? 60 : 45) * Math.Max(1, Math.Min(3, tier));
		}
		return 20;
	}

	public static string Fill(string s, WorkQuest q)
	{
		return (s ?? "").Replace("{T}", q.Target ?? "him").Replace("{D}", q.Dest ?? "town").Replace("{C}", q.Cargo ?? "package")
			.Replace("{W}", q.WatchMin.ToString(CultureInfo.InvariantCulture));
	}

	public static WorkQuest Make(Random r, QuestCtx c, string forceTmpl = null)
	{
		c = c ?? new QuestCtx();
		QuestTmpl tm = ((forceTmpl != null) ? Tmpl(forceTmpl) : null);
		if (tm == null)
		{
			QuestType type = PickType(r, Adjust(c.Weights ?? DefaultWeights(), c));
			List<QuestTmpl> opts = Tmpls.Where((QuestTmpl x) => x.Type == type).ToList();
			if (c.Dests == null || c.Dests.Count == 0)
			{
				opts = opts.Where((QuestTmpl x) => x.Runtime != "deliver").ToList();
			}
			if (opts.Count == 0)
			{
				opts = Tmpls.Where((QuestTmpl x) => x.Runtime != "deliver").ToList();
			}
			tm = opts[r.Next(opts.Count)];
		}
		WorkQuest q = new WorkQuest
		{
			Type = tm.Type,
			Tmpl = tm.Id,
			Runtime = tm.Runtime,
			Target = c.Target,
			Cargo = tm.Cargo,
			Law = tm.Law,
			Respect = tm.Respect
		};
		q.Tier = Tier(r, tm.Type, c.Respect, c.RelJobs);
		if (tm.Runtime == "deliver")
		{
			(string, string, float)? d = Dest(r, q.Tier, c.Dests);
			if (d.HasValue)
			{
				q.Dest = d.Value.Item2;
				q.DestKey = d.Value.Item1;
				q.DistM = d.Value.Item3;
			}
			else
			{
				q.Runtime = "deliver_near";
				q.Dest = c.Town;
				q.DistM = Distance(r, q.Tier, travel: false);
			}
		}
		else
		{
			q.DistM = Distance(r, q.Tier, travel: false);
			q.Dest = c.Town;
		}
		if (q.Runtime == "watch")
		{
			q.WatchMin = WatchMinutes(q.Type, q.Tier, tm.Id);
			q.DistM = Math.Min(q.DistM, 60f);
		}
		q.Pay = Pay(q.Type, q.Tier, q.DistM + ((q.Runtime == "watch") ? ((float)q.WatchMin * 10f) : 0f), c.PayMult);
		q.Risk = Risk(q.Type, q.Tier, q.DistM);
		if (tm.Dilemma != null && r.Next(100) < tm.DilemmaPct)
		{
			q.Dilemma = tm.Dilemma;
		}
		q.Ask = Fill(tm.Ask, q);
		q.Accept = Fill(tm.Accept, q);
		q.Title = Name(q.Type) + " job (tier " + q.Tier + ") - $" + q.Pay + ", " + RiskWord(q.Risk) + ((q.Runtime == "deliver") ? (", " + (q.DistM / 1000f).ToString("0.0", CultureInfo.InvariantCulture) + " km") : "");
		return q;
	}

	public static (double pay, double law, double rel, int respect, bool betray) Choice(DilemmaDef d, bool choiceB)
	{
		if (d == null)
		{
			return (pay: 1.0, law: 0.0, rel: 0.0, respect: 0, betray: false);
		}
		if (!choiceB)
		{
			return (pay: d.PayA, law: d.LawA, rel: d.RelA, respect: d.RespectA, betray: d.BetrayA);
		}
		return (pay: d.PayB, law: d.LawB, rel: d.RelB, respect: d.RespectB, betray: d.BetrayB);
	}

	public static string DilemmaText(DilemmaDef d, WorkQuest q)
	{
		if (d != null)
		{
			return Fill(d.Prompt, q) + "   [1] " + d.A + "   [2] " + d.B;
		}
		return "";
	}
}

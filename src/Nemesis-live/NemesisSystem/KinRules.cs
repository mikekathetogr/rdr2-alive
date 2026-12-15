using System;
using System.Collections.Generic;
using System.Linq;

namespace NemesisSystem;

internal static class KinRules
{
	internal sealed class Planned
	{
		public string Rel;

		public int Born;

		public bool Female;

		public bool Away;

		public bool MarriedName;
	}

	internal static List<Planned> PlanHousehold(int year, int headBorn, bool headFemale, string family, int marriedYear, IList<(int year, bool daughter)> kids, Random rng)
	{
		List<Planned> list = new List<Planned>();
		List<Planned> list2 = new List<Planned>();
		List<Planned> list3 = new List<Planned>();
		List<Planned> list4 = new List<Planned>();
		kids = kids ?? new List<(int, bool)>();
		if (family == "married")
		{
			int num = ((kids.Count > 0) ? kids.Min(((int year, bool daughter) k) => k.year) : int.MaxValue);
			int num2 = ((kids.Count > 0) ? kids.Max(((int year, bool daughter) k) => k.year) : int.MinValue);
			int num3;
			if (!headFemale)
			{
				num3 = headBorn + ((rng.Next(100) < 15) ? (-(1 + rng.Next(2))) : rng.Next(7));
				int num4 = Math.Min((marriedYear > 0) ? (marriedYear - 16) : int.MaxValue, (num == int.MaxValue) ? int.MaxValue : (num - 16));
				if (num3 > num4)
				{
					num3 = num4;
				}
				if (num2 != int.MinValue && num2 - num3 > 45)
				{
					num3 = num2 - 45;
				}
				if (num3 > year - 16)
				{
					num3 = year - 16;
				}
			}
			else
			{
				num3 = headBorn - rng.Next(9);
				if (marriedYear > 0 && num3 > marriedYear - 18)
				{
					num3 = marriedYear - 18;
				}
				if (num3 > year - 18)
				{
					num3 = year - 18;
				}
			}
			if (year - num3 <= 80)
			{
				list.Add(new Planned
				{
					Rel = (headFemale ? "husband" : "wife"),
					Born = num3,
					Female = !headFemale
				});
			}
		}
		foreach (var item in kids.OrderBy(((int year, bool daughter) k) => k.year))
		{
			int num5 = year - item.year;
			if (num5 >= 18)
			{
				list2.Add(new Planned
				{
					Rel = (item.daughter ? "daughter" : "son"),
					Born = item.year,
					Female = item.daughter,
					Away = (rng.Next(100) < (item.daughter ? 50 : 40)),
					MarriedName = (item.daughter && num5 >= 19 && rng.Next(100) < 55)
				});
			}
		}
		if (year - headBorn <= 38 && rng.Next(100) < 40)
		{
			bool flag = rng.Next(2) == 0;
			int num6 = headBorn - (flag ? (17 + rng.Next(13)) : (20 + rng.Next(14)));
			if (year - num6 <= 74)
			{
				list3.Add(new Planned
				{
					Rel = (flag ? "mother" : "father"),
					Born = num6,
					Female = flag,
					Away = (rng.Next(100) < 25)
				});
			}
		}
		if (rng.Next(100) < 30)
		{
			bool flag2 = rng.Next(2) == 0;
			int num7 = headBorn + ((rng.Next(2) == 0) ? 1 : (-1)) * (1 + rng.Next(8));
			int num8 = year - num7;
			if (num8 >= 16 && num8 <= 78)
			{
				list4.Add(new Planned
				{
					Rel = (flag2 ? "sister" : "brother"),
					Born = num7,
					Female = flag2,
					Away = (rng.Next(100) < 45),
					MarriedName = (flag2 && num8 >= 19 && rng.Next(100) < 60)
				});
			}
		}
		return list.Concat(list2).Concat(list3).Concat(list4)
			.Take(4)
			.ToList();
	}

	internal static string HeadIsTo(string rel, bool headFemale)
	{
		switch (rel)
		{
		case "wife":
			return "husband";
		case "husband":
			return "wife";
		case "son":
		case "daughter":
			if (!headFemale)
			{
				return "father";
			}
			return "mother";
		case "brother":
		case "sister":
			if (!headFemale)
			{
				return "brother";
			}
			return "sister";
		case "father":
		case "mother":
			if (!headFemale)
			{
				return "son";
			}
			return "daughter";
		default:
			return "kin";
		}
	}

	private static char Kind(string rel)
	{
		switch (rel)
		{
		case "husband":
		case "wife":
			return 'S';
		case "son":
		case "daughter":
			return 'C';
		case "brother":
		case "sister":
			return 'B';
		case "father":
		case "mother":
			return 'P';
		default:
			return '?';
		}
	}

	internal static string RelationBetween(string xRel, string yRel, bool yFemale, bool headFemale)
	{
		if (xRel == null)
		{
			return yRel ?? "self";
		}
		if (yRel == null)
		{
			return HeadIsTo(xRel, headFemale);
		}
		switch (Kind(xRel).ToString() + Kind(yRel))
		{
		case "SC":
			return G("son", "daughter");
		case "CS":
			return G("father", "mother");
		case "CC":
			return G("brother", "sister");
		case "BC":
			return G("nephew", "niece");
		case "CB":
			return G("uncle", "aunt");
		case "PC":
			return G("grandson", "granddaughter");
		case "CP":
			return G("grandfather", "grandmother");
		case "SB":
		case "BS":
			return G("brother-in-law", "sister-in-law");
		case "SP":
			return G("father-in-law", "mother-in-law");
		case "PS":
			return G("son-in-law", "daughter-in-law");
		case "BB":
			return G("brother", "sister");
		case "PP":
			return G("husband", "wife");
		case "BP":
			return G("father", "mother");
		case "PB":
			return G("son", "daughter");
		default:
			return "kin";
		}
		string G(string man, string woman)
		{
			if (!yFemale)
			{
				return man;
			}
			return woman;
		}
	}

	internal static double Closeness(string rel)
	{
		switch (rel)
		{
		case "husband":
		case "wife":
		case "son":
		case "daughter":
			return 3.0;
		case "father":
		case "mother":
			return 2.5;
		case "brother":
		case "sister":
			return 2.0;
		default:
			return 1.0;
		}
	}

	internal static double AvengeWeight(string rel, string temper)
	{
		double num;
		switch (temper)
		{
		default:
			num = 1.0;
			break;
		case "Coward":
			num = 0.5;
			break;
		case "Drifter":
			num = 0.7;
			break;
		case "Greedy":
			num = 1.5;
			break;
		case "Cold":
			num = 2.0;
			break;
		case "Proud":
		case "Loyal":
			num = 2.5;
			break;
		case "Hothead":
			num = 3.0;
			break;
		}
		double num2 = num;
		return Closeness(rel) * num2;
	}

	internal static bool ErrandRel(string rel)
	{
		switch (rel)
		{
		default:
			return rel == "granddaughter";
		case "son":
		case "daughter":
		case "brother":
		case "sister":
		case "father":
		case "mother":
		case "grandson":
			return true;
		}
	}

	internal static int Order(string rel)
	{
		return Kind(rel) switch
		{
			'S' => 0, 
			'C' => 1, 
			'P' => 2, 
			'B' => 3, 
			_ => 4, 
		};
	}

	internal static string RollTemper(Random rng)
	{
		int num = rng.Next(100);
		if (num >= 14)
		{
			if (num >= 28)
			{
				if (num >= 42)
				{
					if (num >= 58)
					{
						if (num >= 70)
						{
							if (num >= 88)
							{
								return "Drifter";
							}
							return "Loyal";
						}
						return "Greedy";
					}
					return "Cold";
				}
				return "Proud";
			}
			return "Coward";
		}
		return "Hothead";
	}

	internal static bool Male(string rel)
	{
		switch (rel)
		{
		default:
			return rel == "son-in-law";
		case "husband":
		case "son":
		case "brother":
		case "father":
		case "nephew":
		case "uncle":
		case "grandson":
		case "grandfather":
		case "brother-in-law":
		case "father-in-law":
			return true;
		}
	}
}

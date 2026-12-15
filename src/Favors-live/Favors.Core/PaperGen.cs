using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Favors.Core;

internal static class PaperGen
{
	public static string Where(FavorInstance f, MissionPlan p)
	{
		if (p != null && !string.IsNullOrEmpty(p.SiteName))
		{
			return p.SiteName + (string.IsNullOrEmpty(f?.Town) ? "" : (", out of " + f.Town));
		}
		if (!string.IsNullOrEmpty(f?.Town))
		{
			return f.Town;
		}
		return "town";
	}

	public static string FirstName(string who)
	{
		if (string.IsNullOrWhiteSpace(who) || who == "crew")
		{
			return "Your man";
		}
		string text = who.Trim();
		int num = text.IndexOf(',');
		if (num > 0)
		{
			text = text.Substring(0, num).Trim();
		}
		int num2 = text.IndexOf(' ');
		if (num2 <= 0)
		{
			return text;
		}
		return text.Substring(0, num2);
	}

	public static List<PaperChoice> Choices(string defId, string who)
	{
		string text = FirstName(who);
		List<PaperChoice> list = new List<PaperChoice>();
		if (!(defId == "witness"))
		{
			if (defId == "debt")
			{
				list.Add(new PaperChoice
				{
					Id = "look",
					Label = "Tell " + text + " to look closer at the paper",
					BranchId = "look",
					Risk = "talk"
				});
				list.Add(new PaperChoice
				{
					Id = "collect",
					Label = "Tell " + text + " to collect the debt",
					BranchId = "collect",
					Risk = "talk"
				});
				list.Add(new PaperChoice
				{
					Id = "threaten",
					Label = "Tell " + text + " to threaten the lieutenant",
					BranchId = "look",
					Risk = "violence"
				});
				list.Add(new PaperChoice
				{
					Id = "pay",
					Label = "Tell " + text + " to pay the note off quietly",
					BranchId = "pay",
					Risk = "coin"
				});
			}
			else
			{
				FavorDef favorDef = Catalog.Find(defId);
				if (favorDef != null && favorDef.IsNew)
				{
					foreach (Branch branch in favorDef.Branches)
					{
						list.Add(new PaperChoice
						{
							Id = branch.Id,
							Label = "Tell " + text + " to " + (string.IsNullOrEmpty(branch.Order) ? branch.Label : branch.Order),
							BranchId = branch.Id,
							Risk = (string.IsNullOrEmpty(branch.Risk) ? (branch.IsFail ? "violence" : "talk") : branch.Risk)
						});
					}
				}
				else
				{
					list.Add(new PaperChoice
					{
						Id = "extract",
						Label = "Tell " + text + " to get the deserter out",
						BranchId = "extract",
						Risk = "talk"
					});
					list.Add(new PaperChoice
					{
						Id = "turn",
						Label = "Tell " + text + " to send the deserter back",
						BranchId = "turnin",
						Risk = "talk"
					});
					list.Add(new PaperChoice
					{
						Id = "kill",
						Label = "Tell " + text + " to kill the man they sent",
						BranchId = "extract",
						Risk = "violence"
					});
				}
			}
		}
		else
		{
			list.Add(new PaperChoice
			{
				Id = "sheriff",
				Label = "Tell " + text + " to walk the witness to the sheriff",
				BranchId = "sheriff",
				Risk = "talk"
			});
			list.Add(new PaperChoice
			{
				Id = "sell",
				Label = "Tell " + text + " to sell the witness to the gang",
				BranchId = "sell",
				Risk = "talk"
			});
			list.Add(new PaperChoice
			{
				Id = "silence",
				Label = "Tell " + text + " to kill the witness",
				BranchId = "kill",
				Risk = "violence"
			});
			list.Add(new PaperChoice
			{
				Id = "threaten",
				Label = "Tell " + text + " to threaten the lieutenant to back off",
				BranchId = "sheriff",
				Risk = "talk"
			});
			list.Add(new PaperChoice
			{
				Id = "pay",
				Label = "Tell " + text + " to pay the witness to disappear",
				BranchId = "sheriff",
				Risk = "coin"
			});
		}
		return list;
	}

	public static PaperChoice Find(string defId, string who, string id)
	{
		foreach (PaperChoice item in Choices(defId, who))
		{
			if (item.Id == id)
			{
				return item;
			}
		}
		return null;
	}

	public static PaperRun Start(FavorInstance f, MissionPlan plan, string who, long gameMin, ManStats stats, int hours)
	{
		if (f == null)
		{
			return null;
		}
		if (gameMin <= 0)
		{
			gameMin = 1L;
		}
		int num = Math.Max(2, hours) * 60;
		PaperRun paperRun = new PaperRun
		{
			FavorId = f.Id,
			DefId = f.DefId,
			Who = (string.IsNullOrWhiteSpace(who) ? "crew" : who.Trim()),
			SiteName = Where(f, plan),
			Town = (f.Town ?? ""),
			Mark = ((plan != null) ? (plan.Mark ?? "") : ""),
			StartMin = gameMin,
			ArriveMin = gameMin + num / 4,
			ChoiceMin = gameMin + num / 2,
			DueMin = gameMin + num,
			Aim = Clamp(stats?.Aim ?? 50),
			Nerve = Clamp(stats?.Nerve ?? 50),
			Loyalty = Clamp(stats?.Loyalty ?? 50)
		};
		if (stats != null && !string.IsNullOrWhiteSpace(stats.Name) && paperRun.Who == "crew")
		{
			paperRun.Who = stats.Name;
		}
		Push(paperRun, FirstName(paperRun.Who) + " rides out on " + f.Title + ", toward " + paperRun.SiteName + ".");
		return paperRun;
	}

	public static string Tick(PaperRun r, long gameMin)
	{
		if (r == null || r.Finished || gameMin <= 0)
		{
			return null;
		}
		string result = null;
		if (r.Beat < 1 && gameMin >= r.ArriveMin)
		{
			r.Beat = 1;
			string text = (string.IsNullOrEmpty(r.Mark) ? "the mark" : r.Mark);
			result = Push(r, FirstName(r.Who) + " has reached " + r.SiteName + ". The job is " + text + ".");
		}
		if (r.Beat < 2 && gameMin >= r.ChoiceMin)
		{
			r.Beat = 2;
			r.Pending = "orders";
			string line = FirstName(r.Who) + " is at " + r.SiteName + " and waits on your word (Ctrl+F7).";
			result = Push(r, line);
		}
		if (r.Beat < 4 && gameMin >= r.DueMin && r.Pending == "orders")
		{
			r.Pending = "";
			r.Beat = 3;
			r.Chosen = AutoId(r);
			result = Push(r, FirstName(r.Who) + " had to make the call himself (" + LabelOf(r, r.Chosen) + ").");
		}
		if (r.Beat < 4 && gameMin >= r.DueMin && r.Pending == "")
		{
			r.Beat = 4;
		}
		return result;
	}

	public static string Choose(PaperRun r, string choiceId)
	{
		if (r == null || r.Finished)
		{
			return null;
		}
		if (r.Pending != "orders")
		{
			return null;
		}
		PaperChoice paperChoice = Find(r.DefId, r.Who, choiceId);
		if (paperChoice == null)
		{
			return null;
		}
		r.Chosen = paperChoice.Id;
		r.UsedChoices = true;
		r.Pending = "";
		r.Beat = Math.Max(r.Beat, 3);
		return Push(r, "You told " + FirstName(r.Who) + ": " + paperChoice.Label + ".");
	}

	public static string AutoId(PaperRun r)
	{
		List<PaperChoice> list = Choices(r.DefId, r.Who);
		if (list.Count == 0)
		{
			return "";
		}
		if (r.Loyalty >= 60)
		{
			return list[0].Id;
		}
		if (r.Loyalty < 40 && list.Count > 1)
		{
			return list[1].Id;
		}
		return list[0].Id;
	}

	private static string LabelOf(PaperRun r, string id)
	{
		PaperChoice paperChoice = Find(r.DefId, r.Who, id);
		string text;
		if (paperChoice == null)
		{
			text = id;
			if (text == null)
			{
				return "his own call";
			}
		}
		else
		{
			text = paperChoice.Label;
		}
		return text;
	}

	public static PaperOutcome Roll(PaperRun r, int roll)
	{
		PaperOutcome paperOutcome = new PaperOutcome();
		if (r == null)
		{
			paperOutcome.Text = "no paper job";
			return paperOutcome;
		}
		PaperChoice paperChoice = Find(r.DefId, r.Who, string.IsNullOrEmpty(r.Chosen) ? AutoId(r) : r.Chosen);
		if (paperChoice == null)
		{
			paperOutcome.Text = "no order";
			return paperOutcome;
		}
		int num = 40 + r.Loyalty / 5;
		if (paperChoice.Risk == "violence")
		{
			num += (r.Aim - 50) / 4 + (r.Nerve - 50) / 5;
		}
		else if (paperChoice.Risk == "talk")
		{
			num += (r.Nerve - 50) / 4 + r.Loyalty / 10;
		}
		else if (paperChoice.Risk == "coin")
		{
			num += r.Loyalty / 8;
		}
		if (num < 8)
		{
			num = 8;
		}
		if (num > 92)
		{
			num = 92;
		}
		int num2 = Math.Abs(roll) % 100;
		paperOutcome.Chance = num;
		paperOutcome.Roll = num2;
		paperOutcome.Won = num2 < num;
		paperOutcome.BranchId = paperChoice.BranchId;
		paperOutcome.Fate = "ok";
		string text = FirstName(r.Who);
		if (paperOutcome.Won)
		{
			paperOutcome.Text = text + " carried out your order at " + r.SiteName + ".";
		}
		else
		{
			if (paperChoice.Risk == "violence" && num2 >= 85 && r.Aim < 45)
			{
				paperOutcome.Fate = "dead";
				paperOutcome.Text = text + " was killed at " + r.SiteName + " carrying out your order.";
			}
			else if (num2 >= 70 && r.Nerve < 50)
			{
				paperOutcome.Fate = "caught";
				paperOutcome.Text = text + " got caught at " + r.SiteName + " and the job fell through.";
			}
			else
			{
				paperOutcome.Fate = "ok";
				paperOutcome.Text = text + " botched the job at " + r.SiteName + " and rode home.";
			}
			_ = paperChoice.BranchId == "kill";
			paperOutcome.Won = false;
			paperOutcome.BranchId = "";
		}
		r.Fate = paperOutcome.Fate;
		r.BranchId = (paperOutcome.Won ? paperOutcome.BranchId : "");
		r.Finished = true;
		Push(r, paperOutcome.Text);
		return paperOutcome;
	}

	public static int Clamp(int n)
	{
		if (n < 0)
		{
			return 50;
		}
		if (n > 100)
		{
			return 100;
		}
		return n;
	}

	private static string Push(PaperRun r, string line)
	{
		r.Updates.Add(line);
		r.LastToast = line;
		return line;
	}

	public static void Write(StringBuilder sb, PaperRun r)
	{
		if (r == null)
		{
			sb.Append("null");
			return;
		}
		sb.Append("{");
		S("favorId", r.FavorId, first: true);
		S("defId", r.DefId);
		S("who", r.Who);
		S("siteName", r.SiteName);
		S("town", r.Town);
		S("mark", r.Mark);
		N("startMin", r.StartMin.ToString(CultureInfo.InvariantCulture));
		N("arriveMin", r.ArriveMin.ToString(CultureInfo.InvariantCulture));
		N("choiceMin", r.ChoiceMin.ToString(CultureInfo.InvariantCulture));
		N("dueMin", r.DueMin.ToString(CultureInfo.InvariantCulture));
		N("beat", r.Beat.ToString(CultureInfo.InvariantCulture));
		S("pending", r.Pending);
		S("chosen", r.Chosen);
		N("usedChoices", r.UsedChoices ? "true" : "false");
		N("finished", r.Finished ? "true" : "false");
		S("fate", r.Fate);
		S("branchId", r.BranchId);
		N("aim", r.Aim.ToString(CultureInfo.InvariantCulture));
		N("nerve", r.Nerve.ToString(CultureInfo.InvariantCulture));
		N("loyalty", r.Loyalty.ToString(CultureInfo.InvariantCulture));
		sb.Append(", \"updates\": [");
		for (int i = 0; i < r.Updates.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(", ");
			}
			MiniJson.Q(sb, r.Updates[i]);
		}
		sb.Append("]}");
		void N(string k, string v)
		{
			sb.Append(", ");
			MiniJson.Q(sb, k);
			sb.Append(": ").Append(v);
		}
		void S(string k, string v, bool first = false)
		{
			if (!first)
			{
				sb.Append(", ");
			}
			MiniJson.Q(sb, k);
			sb.Append(": ");
			MiniJson.Q(sb, v ?? "");
		}
	}

	public static PaperRun Read(Dictionary<string, object> o)
	{
		if (o == null)
		{
			return null;
		}
		PaperRun paperRun = new PaperRun
		{
			FavorId = T("favorId"),
			DefId = T("defId"),
			Who = T("who"),
			SiteName = T("siteName"),
			Town = T("town"),
			Mark = T("mark"),
			StartMin = (long)Math.Round(D("startMin")),
			ArriveMin = (long)Math.Round(D("arriveMin")),
			ChoiceMin = (long)Math.Round(D("choiceMin")),
			DueMin = (long)Math.Round(D("dueMin")),
			Beat = (int)Math.Round(D("beat")),
			Pending = T("pending"),
			Chosen = T("chosen"),
			UsedChoices = B("usedChoices"),
			Finished = B("finished"),
			Fate = T("fate"),
			BranchId = T("branchId"),
			Aim = (int)Math.Round((D("aim") == 0.0 && V("aim") == null) ? 50.0 : D("aim")),
			Nerve = (int)Math.Round((D("nerve") == 0.0 && V("nerve") == null) ? 50.0 : D("nerve")),
			Loyalty = (int)Math.Round((D("loyalty") == 0.0 && V("loyalty") == null) ? 50.0 : D("loyalty"))
		};
		if (o.TryGetValue("updates", out var value) && value is List<object> list)
		{
			foreach (object item in list)
			{
				if (item != null)
				{
					paperRun.Updates.Add(Convert.ToString(item, CultureInfo.InvariantCulture) ?? "");
				}
			}
		}
		return paperRun;
		bool B(string k)
		{
			object obj = V(k);
			if (obj is bool)
			{
				return (bool)obj;
			}
			return string.Equals(T(k), "true", StringComparison.OrdinalIgnoreCase);
		}
		double D(string k)
		{
			object obj2 = V(k);
			if (obj2 is double)
			{
				return (double)obj2;
			}
			double.TryParse(T(k), NumberStyles.Float, CultureInfo.InvariantCulture, out var result);
			return result;
		}
		string T(string k)
		{
			if (V(k) != null)
			{
				return Convert.ToString(V(k), CultureInfo.InvariantCulture);
			}
			return "";
		}
		object V(string k)
		{
			if (!o.TryGetValue(k, out var value2))
			{
				return null;
			}
			return value2;
		}
	}

	public static void ParseWho(string arg, out string who, out ManStats stats)
	{
		who = (string.IsNullOrWhiteSpace(arg) ? "crew" : arg.Trim());
		stats = new ManStats
		{
			Name = who
		};
		int num = who.IndexOf(';');
		if (num >= 0)
		{
			string text = who.Substring(num + 1);
			who = who.Substring(0, num).Trim();
			stats.Name = who;
			string[] array = text.Split(';');
			foreach (string text2 in array)
			{
				if (text2.Length >= 2 && int.TryParse(text2.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					switch (char.ToLowerInvariant(text2[0]))
					{
					case 'a':
						stats.Aim = result;
						break;
					case 'n':
						stats.Nerve = result;
						break;
					case 'l':
						stats.Loyalty = result;
						break;
					}
				}
			}
		}
		stats.Name = ((FirstName(who) == "Your man") ? who : who);
	}
}

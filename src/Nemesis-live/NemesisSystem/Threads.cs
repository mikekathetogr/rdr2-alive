using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace NemesisSystem;

public static class Threads
{
	public sealed class PastStep
	{
		public int Year;

		public int Month;

		public string StepId;

		public StepResult Result;
	}

	public static List<ReactionType> Types = new List<ReactionType>();

	public static List<ThreadDef> Defs = new List<ThreadDef>();

	public static int AddedFromBuiltIn;

	public static Func<string, NemesisRecord, LifeThread, bool?> WorldWord;

	public const int RepeatAway = 20;

	public const double PickPower = 1.6;

	private static readonly string[] WapitiUnfitWords = new string[14]
	{
		"saloon", "drank", "drunk", "drink", "whiskey", "bottle", "shave", "poker", "faro", "card",
		"gambl", "betting", "dance hall", "barber"
	};

	public const double LivelyWait = 0.25;

	public const int LivelyMinWaitMin = 720;

	public const int StepVisitsMax = 3;

	public static ThreadDef Def(string id)
	{
		if (id != null)
		{
			return Defs.FirstOrDefault((ThreadDef d) => d.Id == id);
		}
		return null;
	}

	public static ReactionType Type(string id)
	{
		if (id != null)
		{
			return Types.FirstOrDefault((ReactionType t) => t.Id == id);
		}
		return null;
	}

	public static IEnumerable<ThreadDef> OpenedBy(string hook)
	{
		if (string.IsNullOrEmpty(hook))
		{
			yield break;
		}
		string bare = ((hook.Contains(':') && (hook.StartsWith("life:") || hook.StartsWith("past:"))) ? hook.Substring(hook.IndexOf(':') + 1) : null);
		foreach (ThreadDef def in Defs)
		{
			if (def.OpenedBy != null && def.OpenedBy.Any((string o) => o == hook || (bare != null && o == bare)))
			{
				yield return def;
			}
		}
	}

	public static StepDef StepOf(ThreadDef d, string stepId)
	{
		if (d?.Steps != null && d.Steps.Count != 0)
		{
			if (stepId != null)
			{
				return d.Steps.FirstOrDefault((StepDef s) => s.Id == stepId);
			}
			return d.Steps[0];
		}
		return null;
	}

	public static string NextStepAfter(ThreadDef d, string stepId)
	{
		int num = d.Steps.FindIndex((StepDef s) => s.Id == stepId);
		if (num < 0 || num + 1 >= d.Steps.Count)
		{
			return null;
		}
		return d.Steps[num + 1].Id;
	}

	public static int Lean(string lean, NemesisRecord r, LifeThread t)
	{
		if (string.IsNullOrWhiteSpace(lean))
		{
			return 0;
		}
		double num = 0.0;
		string[] array = lean.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			int num2 = text.IndexOf('*');
			if (num2 > 0)
			{
				if (double.TryParse(text.Substring(num2 + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					num += (double)(FacetOf(r, text.Substring(0, num2)) - 50) * result;
				}
				continue;
			}
			int num3 = text.LastIndexOf(':');
			if (num3 > 0 && int.TryParse(text.Substring(num3 + 1), out var result2) && Fits(text.Substring(0, num3), r, t))
			{
				num += (double)result2;
			}
		}
		return (int)Math.Round(num);
	}

	public static int FacetOf(NemesisRecord r, string name)
	{
		if (r == null)
		{
			return 50;
		}
		string text = name.Trim().ToLowerInvariant();
		if (text == "stress")
		{
			return r.Stress;
		}
		string key = char.ToUpperInvariant(text[0]) + text.Substring(1);
		if (r.Facets == null || !r.Facets.TryGetValue(key, out var value))
		{
			return 50;
		}
		return value;
	}

	public static bool Fits(string word, NemesisRecord r, LifeThread t)
	{
		if (string.IsNullOrWhiteSpace(word) || r == null)
		{
			return false;
		}
		string text = word.Trim().ToLowerInvariant().Replace('_', ' ');
		if (text.StartsWith("goal="))
		{
			if (r.Goals != null)
			{
				return r.Goals.Any((Goal g) => string.Equals(g.Type, word.Trim().Substring(5), StringComparison.OrdinalIgnoreCase));
			}
			return false;
		}
		switch (text)
		{
		case "scarred":
			if (r.Scars != null)
			{
				return r.Scars.Count > 0;
			}
			return false;
		case "outfit":
			return r.Gang != null;
		case "loner":
			return r.Gang == null;
		case "kin":
			return r.KinId != null;
		case "friend":
			if (r.FriendIds != null)
			{
				return r.FriendIds.Count > 0;
			}
			return false;
		case "you":
		case "other=you":
			return t?.Other == "you";
		case "officer":
			return r.Rank >= 3;
		case "widower":
			return r.Family == "widower";
		case "man":
			return !Backstory.Woman(r);
		case "woman":
			return Backstory.Woman(r);
		default:
		{
			if (text == "again")
			{
				return Again(r, t);
			}
			if (text.StartsWith("before="))
			{
				return Before(r, t, text.Substring(7));
			}
			bool? flag = WorldWord?.Invoke(text, r, t);
			if (flag.HasValue)
			{
				return flag.Value;
			}
			int num = text.IndexOf('=');
			if (num > 0 && !text.Contains(">=") && !text.Contains("<"))
			{
				string key = text.Substring(0, num);
				string b = text.Substring(num + 1);
				if (t?.Vars != null && t.Vars.TryGetValue(key, out var value))
				{
					return string.Equals(value, b, StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
			if (Quirks.All.Contains(text))
			{
				return Quirks.Has(r, text);
			}
			return LifeCond.Eval(text, r);
		}
		}
	}

	public static bool Holds(string cond, NemesisRecord r, LifeThread t)
	{
		if (string.IsNullOrWhiteSpace(cond))
		{
			return true;
		}
		string[] array = cond.Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].Split('|').Any((string x) => Fits(x, r, t)))
			{
				return false;
			}
		}
		return true;
	}

	private static IEnumerable<LifeThread> Earlier(NemesisRecord r, LifeThread t)
	{
		if (t != null && r?.Threads != null)
		{
			return r.Threads.Where((LifeThread x) => x != null && x != t && (t.Id == null || x.Id != t.Id) && x.Kind == t.Kind);
		}
		return Enumerable.Empty<LifeThread>();
	}

	public static bool Again(NemesisRecord r, LifeThread t)
	{
		return Earlier(r, t).Any();
	}

	public static bool Before(NemesisRecord r, LifeThread t, string type)
	{
		return Earlier(r, t).Any((LifeThread x) => x.Vars != null && x.Vars.Any((KeyValuePair<string, string> kv) => kv.Key.StartsWith("last:") && string.Equals(kv.Value, type, StringComparison.OrdinalIgnoreCase)));
	}

	public static int Score(ReactionDef x, NemesisRecord r, LifeThread t)
	{
		return Math.Max(1, 50 + Lean(Type(x.Type)?.Lean, r, t) + Lean(x.Lean, r, t) - ((x.Type != null && Before(r, t, x.Type)) ? 20 : 0));
	}

	public static ReactionDef Pick(IList<ReactionDef> options, NemesisRecord r, LifeThread t, Random rng, out string why, bool pastOnly = false)
	{
		why = "";
		List<ReactionDef> list = options.Where((ReactionDef x) => x != null && Holds(x.When, r, t) && (!pastOnly || PastSafe(x))).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		if (r?.Gang == "wapiti")
		{
			List<ReactionDef> list2 = list.Where((ReactionDef x) => !WapitiUnfit(x)).ToList();
			if (list2.Count > 0)
			{
				list = list2;
			}
		}
		Dictionary<string, int> kinds = (from x in list
			group x by x.Type ?? "").ToDictionary((IGrouping<string, ReactionDef> g) => g.Key, (IGrouping<string, ReactionDef> g) => g.Count());
		List<(ReactionDef x, int s, double weight)> list3 = list.Select(delegate(ReactionDef x)
		{
			int num2 = Score(x, r, t);
			return (x: x, s: num2, weight: Math.Pow(num2, 1.6) / (double)kinds[x.Type ?? ""]);
		}).ToList();
		double total = list3.Sum<(ReactionDef x, int s, double weight)>(((ReactionDef x, int s, double weight) x) => x.weight);
		why = string.Join(", ", from x in list3
			orderby x.weight descending
			select string.Format("{0}{1} {2}%", x.x.Type ?? "?", (kinds[x.x.Type ?? ""] > 1) ? ("/" + (x.x.Roll ?? x.x.When ?? "plain")) : "", Math.Round(100.0 * x.weight / total)));
		double num = rng.NextDouble() * total;
		foreach (var item in list3)
		{
			num -= item.Item3;
			if (num <= 0.0)
			{
				return item.Item1;
			}
		}
		return list3.Last().Item1;
	}

	public static bool WapitiUnfitText(string s)
	{
		if (s != null)
		{
			return WapitiUnfitWords.Any((string w) => s.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		return false;
	}

	private static bool WapitiUnfit(ReactionDef x)
	{
		List<string> list = (from s in new string[1] { x.Text }.Concat(x.Texts ?? new List<string>()).Concat(All(x.Win)).Concat(All(x.Lose))
			where s != null
			select s).ToList();
		if (list.Count > 0)
		{
			return list.All(WapitiUnfitText);
		}
		return false;
		static IEnumerable<string> All(ReactionOutcome o)
		{
			if (o != null)
			{
				return new string[1] { o.Text }.Concat(o.Texts ?? new List<string>());
			}
			return Enumerable.Empty<string>();
		}
	}

	public static bool PastSafe(ReactionDef x)
	{
		if (!Bad(x.Effects) && !Bad(x.Win?.Effects))
		{
			return !Bad(x.Lose?.Effects);
		}
		return false;
		static bool Bad(IEnumerable<string> fx)
		{
			return fx?.Any(delegate(string e)
			{
				switch (e)
				{
				default:
					if (!e.StartsWith("jail"))
					{
						return e.StartsWith("goal");
					}
					break;
				case "die":
				case "quit":
				case "wire":
				case "newhabits":
				case "move":
					break;
				}
				return true;
			}) ?? false;
		}
	}

	public static double Patience(NemesisRecord r, ReactionType lastType = null)
	{
		return r?.Personality switch
		{
			Personality.Hothead => 0.5, 
			Personality.Proud => 0.8, 
			Personality.Cold => 2.0, 
			Personality.Coward => 1.5, 
			Personality.Drifter => 1.2, 
			_ => 1.0, 
		} * (lastType?.Patience ?? 1.0);
	}

	public static int DaysUntil(StepDef s, NemesisRecord r, ReactionType lastType, Random rng)
	{
		if (s != null)
		{
			return Math.Max(1, (int)Math.Round((double)s.After * Patience(r, lastType) * (0.75 + rng.NextDouble() * 0.5)));
		}
		return 0;
	}

	public static double PaceWait(int pace)
	{
		if (pace != 1)
		{
			return 1.0;
		}
		return 0.25;
	}

	public static long WaitMinutes(int days, int pace)
	{
		if (pace != 1)
		{
			return (long)days * 1440L;
		}
		return Math.Max(720L, (long)Math.Round((double)((long)days * 1440L) * 0.25));
	}

	public static int DayOdds(StepDef s, int pace)
	{
		return Math.Min(95, s.Odds * ((pace != 1) ? 1 : 2));
	}

	public static int WinChance(string roll, NemesisRecord r, int bonus = 0)
	{
		return Math.Max(10, Math.Min(90, (roll ?? "").ToLowerInvariant() switch
		{
			"fight" => 45 + (r.Aggression - 50) / 2 + (FacetOf(r, "bravery") - 50) / 3 + r.Rank * 3 - (r.Scars?.Count ?? 0), 
			"nerve" => 40 + (FacetOf(r, "bravery") - 50) / 2 + (FacetOf(r, "pride") - 50) / 4 - r.Fear / 4, 
			"cunning" => 45 + ((r.Smarts == Smarts.Sharp) ? 20 : ((r.Smarts == Smarts.Dim) ? (-20) : 0)) + (50 - FacetOf(r, "honesty")) / 5, 
			_ => 50, 
		} + bonus));
	}

	public static int Visits(LifeThread t, string stepId)
	{
		if (t?.Vars == null || !t.Vars.TryGetValue("did:" + stepId, out var value) || !int.TryParse(value, out var result))
		{
			return 0;
		}
		return result;
	}

	public static StepResult Resolve(StepDef s, NemesisRecord r, LifeThread t, Random rng, bool past)
	{
		if (s?.Reactions == null || s.Reactions.Count == 0)
		{
			return null;
		}
		List<ReactionDef> options = s.Reactions;
		if (t?.Vars != null && t.Vars.TryGetValue("last:" + s.Id, out var lastType))
		{
			HashSet<string> lastTexts = new HashSet<string>(from o in s.Reactions
				where o.Type == lastType && o.Text != null
				select o.Text);
			List<ReactionDef> list = s.Reactions.Where((ReactionDef o) => o.Type != lastType && (o.Text == null || !lastTexts.Contains(o.Text))).ToList();
			if (list.Any((ReactionDef o) => Holds(o.When, r, t) && (!past || PastSafe(o))))
			{
				options = list;
			}
		}
		string why;
		ReactionDef reactionDef = Pick(options, r, t, rng, out why, past);
		if (reactionDef == null)
		{
			return null;
		}
		ThreadDef threadDef = Def(t.Kind);
		StepResult stepResult = new StepResult
		{
			Reaction = reactionDef,
			Type = reactionDef.Type,
			Thought = reactionDef.Thought,
			Mood = reactionDef.Mood,
			Weight = reactionDef.Weight,
			Hours = reactionDef.Hours,
			Public = (reactionDef.Public ?? (!(threadDef?.Secret ?? true))),
			Then = reactionDef.Then,
			Scores = why
		};
		stepResult.Effects.AddRange(reactionDef.Effects ?? new List<string>());
		stepResult.Opens.AddRange(reactionDef.Opens ?? new List<string>());
		ReactionOutcome reactionOutcome = null;
		if (!string.IsNullOrEmpty(reactionDef.Roll) && (reactionDef.Win != null || reactionDef.Lose != null))
		{
			int num = WinChance(reactionDef.Roll, r, reactionDef.RollBonus);
			stepResult.Won = rng.Next(100) < num;
			reactionOutcome = (stepResult.Won.GetValueOrDefault() ? reactionDef.Win : reactionDef.Lose);
			stepResult.Scores += string.Format(" | {0} {1}% - {2}", reactionDef.Roll, num, stepResult.Won.GetValueOrDefault() ? "won" : "lost");
			if (reactionOutcome != null)
			{
				if (reactionOutcome.Thought != null)
				{
					stepResult.Thought = reactionOutcome.Thought;
				}
				if (reactionOutcome.Mood != null)
				{
					stepResult.Mood = reactionOutcome.Mood;
					stepResult.Weight = reactionOutcome.Weight;
				}
				if (reactionOutcome.Public.HasValue)
				{
					stepResult.Public = reactionOutcome.Public.Value;
				}
				if (reactionOutcome.Then != null)
				{
					stepResult.Then = reactionOutcome.Then;
				}
				stepResult.Effects.AddRange(reactionOutcome.Effects ?? new List<string>());
				stepResult.Opens.AddRange(reactionOutcome.Opens ?? new List<string>());
			}
		}
		bool flag = reactionOutcome != null && (reactionOutcome.Text != null || reactionOutcome.Texts != null);
		stepResult.Text = (flag ? PickLine(reactionOutcome.Text, reactionOutcome.Texts, r, t, rng) : PickLine(reactionDef.Text, reactionDef.Texts, r, t, rng));
		stepResult.Wire = ((reactionOutcome != null && (reactionOutcome.Wire != null || reactionOutcome.Wires != null)) ? PickAny(reactionOutcome.Wire, reactionOutcome.Wires, rng) : PickAny(reactionDef.Wire, reactionDef.Wires, rng));
		return stepResult;
	}

	public static string PickLine(string text, List<string> texts, NemesisRecord r, LifeThread t, Random rng)
	{
		List<string> list = Lines(text, texts);
		if (r?.Gang == "wapiti")
		{
			List<string> list2 = list.Where((string l) => !WapitiUnfitText(l)).ToList();
			if (list2.Count > 0)
			{
				list = list2;
			}
		}
		if (list.Count == 0)
		{
			return text;
		}
		List<string> list3 = ((list.Count == 1) ? list : list.Where((string x) => !Said(r, t, x)).ToList());
		List<string> list4 = ((list3.Count > 0) ? list3 : list);
		string text2 = list4[rng.Next(list4.Count)];
		if (t != null)
		{
			if (t.Vars == null)
			{
				t.Vars = new Dictionary<string, string>();
			}
			t.Vars["said:" + LineKey(text2)] = "1";
		}
		return text2;
	}

	public static string PickAny(string text, List<string> texts, Random rng)
	{
		List<string> list = Lines(text, texts);
		if (list.Count != 0)
		{
			return list[rng.Next(list.Count)];
		}
		return text;
	}

	private static List<string> Lines(string text, List<string> texts)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		if (texts != null)
		{
			foreach (string text2 in texts)
			{
				if (!string.IsNullOrEmpty(text2) && !list.Contains(text2))
				{
					list.Add(text2);
				}
			}
		}
		return list;
	}

	public static string LineKey(string s)
	{
		uint num = 2166136261u;
		string text = s ?? "";
		foreach (char c in text)
		{
			num ^= c;
			num *= 16777619;
		}
		return num.ToString("x8");
	}

	private static bool Said(NemesisRecord r, LifeThread t, string line)
	{
		string i = "said:" + LineKey(line);
		if (t?.Vars != null && t.Vars.ContainsKey(i))
		{
			return true;
		}
		if (r?.Threads != null)
		{
			return r.Threads.Any((LifeThread x) => x?.Vars != null && x.Vars.ContainsKey(i));
		}
		return false;
	}

	public static string After(ThreadDef d, StepResult res, string stepId, LifeThread t = null)
	{
		string then = res?.Then;
		if (then == "close" || (then != null && then.StartsWith("open:")))
		{
			return null;
		}
		string text = (string.IsNullOrEmpty(then) ? NextStepAfter(d, stepId) : (d.Steps.Any((StepDef s) => s.Id == then) ? then : null));
		if (text == null || Visits(t, text) < 3)
		{
			return text;
		}
		return null;
	}

	public static List<PastStep> SimulatePast(LifeThread t, NemesisRecord r, int nowYear, int nowMonth, Random rng, out int dueDays, out bool open)
	{
		List<PastStep> list = new List<PastStep>();
		dueDays = 0;
		open = true;
		ThreadDef threadDef = Def(t.Kind);
		if (threadDef == null)
		{
			open = false;
			return list;
		}
		int num = Day(nowYear, nowMonth);
		int num2 = Day(t.SinceYear, t.SinceMonth);
		ReactionType lastType = null;
		string text = t.Step;
		for (int i = 0; i < 12; i++)
		{
			StepDef stepDef = StepOf(threadDef, text);
			if (stepDef == null)
			{
				open = false;
				break;
			}
			int num3 = num2 + DaysUntil(stepDef, r, lastType, rng);
			if (num3 > num)
			{
				dueDays = num3 - num;
				break;
			}
			if (!stepDef.Past || !Holds(stepDef.When, r, t))
			{
				dueDays = 0;
				break;
			}
			int num4 = num - num3;
			double val = 1.0 - Math.Pow(1.0 - Math.Min(0.95, (double)stepDef.Odds / 100.0), Math.Max(1, num4));
			if (rng.NextDouble() > Math.Min(0.9, val))
			{
				dueDays = -Math.Min(num4, 30);
				break;
			}
			int num5 = num3 + (int)(rng.NextDouble() * (double)Math.Min(num4, 730) * 0.5);
			StepResult stepResult = Resolve(stepDef, r, t, rng, past: true);
			if (stepResult == null)
			{
				dueDays = 0;
				break;
			}
			int num6 = num5 / 365;
			int num7 = Math.Min(12, 1 + num5 % 365 / 30);
			if (num6 > nowYear || (num6 == nowYear && num7 > nowMonth))
			{
				num6 = nowYear;
				num7 = Math.Max(1, nowMonth);
			}
			list.Add(new PastStep
			{
				Year = num6,
				Month = num7,
				StepId = stepDef.Id,
				Result = stepResult
			});
			Note(t, stepResult);
			lastType = Type(stepResult.Type);
			num2 = num5;
			NoteStep(t, stepDef.Id, stepResult);
			string text2 = After(threadDef, stepResult, stepDef.Id, t);
			if (text2 == null)
			{
				open = false;
				break;
			}
			text = text2;
		}
		t.Step = text;
		return list;
		static int Day(int y, int m)
		{
			return y * 365 + Math.Max(0, ((m <= 0) ? 6 : m) - 1) * 30 + 15;
		}
	}

	public static void Note(LifeThread t, StepResult res)
	{
		if (t.Vars == null)
		{
			t.Vars = new Dictionary<string, string>();
		}
		if (res.Type != null)
		{
			t.Vars["chose"] = res.Type;
		}
		if (res.Won.HasValue)
		{
			t.Vars["won"] = (res.Won.GetValueOrDefault() ? "1" : "0");
		}
		t.Steps++;
	}

	public static void NoteStep(LifeThread t, string stepId, StepResult res)
	{
		if (t != null && stepId != null)
		{
			if (t.Vars == null)
			{
				t.Vars = new Dictionary<string, string>();
			}
			t.Vars["did:" + stepId] = (Visits(t, stepId) + 1).ToString();
			if (res != null && res.Type != null)
			{
				t.Vars["last:" + stepId] = res.Type;
			}
		}
	}

	public static ThreadsContent BuiltIn()
	{
		try
		{
			using Stream stream = typeof(Threads).Assembly.GetManifestResourceStream("threads.json");
			if (stream != null)
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					return JsonConvert.DeserializeObject<ThreadsContent>(streamReader.ReadToEnd());
				}
			}
		}
		catch
		{
		}
		return new ThreadsContent();
	}

	public static ThreadsContent Export()
	{
		ThreadsContent threadsContent = BuiltIn();
		return new ThreadsContent
		{
			Reactions = threadsContent.Reactions,
			Threads = threadsContent.Threads
		};
	}

	public static int Import(ThreadsContent c)
	{
		if (c == null)
		{
			return 0;
		}
		ThreadsContent threadsContent = BuiltIn();
		HashSet<string> hashSet = new HashSet<string>(c.Removed ?? new List<string>());
		List<ReactionType> list = (c.Reactions ?? new List<ReactionType>()).Where((ReactionType x) => x?.Id != null).ToList();
		foreach (ReactionType bt in threadsContent.Reactions ?? new List<ReactionType>())
		{
			if (!list.Any((ReactionType x) => x.Id == bt.Id))
			{
				list.Add(bt);
			}
		}
		List<ThreadDef> list2 = (c.Threads ?? new List<ThreadDef>()).Where((ThreadDef x) => x != null && x.Id != null && x.Steps != null && x.Steps.Count > 0).ToList();
		AddedFromBuiltIn = 0;
		foreach (ThreadDef bd in threadsContent.Threads ?? new List<ThreadDef>())
		{
			if (!list2.Any((ThreadDef x) => x.Id == bd.Id) && !hashSet.Contains(bd.Id))
			{
				list2.Add(bd);
				AddedFromBuiltIn++;
			}
		}
		foreach (ThreadDef item in list2)
		{
			foreach (StepDef step in item.Steps)
			{
				step.Reactions = (step.Reactions ?? new List<ReactionDef>()).Where((ReactionDef x) => x != null).ToList();
			}
		}
		Types = list;
		Defs = list2;
		return list2.Count;
	}

	public static void UseBuiltIn()
	{
		ThreadsContent threadsContent = BuiltIn();
		Types = threadsContent.Reactions ?? new List<ReactionType>();
		Defs = threadsContent.Threads ?? new List<ThreadDef>();
	}
}

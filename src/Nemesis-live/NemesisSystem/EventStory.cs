using System;
using System.Collections.Generic;
using System.Linq;

namespace NemesisSystem;

internal static class EventStory
{
	public static List<string> Build(WorldEvent ev, Func<string, NemesisRecord> find, long now, bool debug)
	{
		Random r = new Random(Seeds.Stable("story/" + (ev.Id ?? ev.Title ?? "") + "/" + ev.GameMin));
		List<string> list = new List<string>();
		int h = HourOf(ev.When);
		string tod = TimeOfDay(r, h);
		string placeEn = PlacePhrase(ev.Place);
		string place = PlaceShown(ev.Place);
		List<string> list2 = (from x in ev.Gangs.Select(SideName)
			where x != null
			select x).Distinct().ToList();
		List<WorldPart> list3 = ev.People.Where((WorldPart p) => p.Outcome == "KILLED").ToList();
		List<WorldPart> list4 = ev.People.Where((WorldPart p) => p.Outcome == "WOUNDED").ToList();
		List<WorldPart> source = ev.People.Where((WorldPart p) => p.Outcome == "DISTINGUISHED").ToList();
		List<WorldPart> source2 = ev.People.Where((WorldPart p) => p.Outcome == "FLED" || p.Outcome == "RAN").ToList();
		List<WorldPart> list5 = ev.People.Where((WorldPart p) => p.Outcome == "MOURNS").ToList();
		List<WorldPart> list6 = ev.People.Where((WorldPart p) => p.Outcome == "UNHURT" || p.Outcome == "WON").ToList();
		int num = ev.UnnamedDead.Values.Sum();
		switch (ev.Kind)
		{
		case "CLASH":
		case "RAID":
		case "CAMP OVERRUN":
		{
			string text = ((list2.Count > 0) ? list2[0] : Loc.T("story.side.two_outfits", "two outfits"));
			string item3 = ((list2.Count > 1) ? list2[1] : Loc.T("story.side.their_rivals", "their rivals"));
			list.Add(Loc.Pick("story.clash.open", r, new string[5] { "{Time}, {side} and {other} ran into each other {place}.", "It started {time} {place}, when {side} came upon {other}.", "{Place}, {time}: {side} against {other}.", "Nobody can agree who fired first. {Time}, {place}, {side} and {other} were shooting at each other.", "{Side} had been looking for {other} for weeks. {Time}, {place}, they found them." }, Sl(new(string, object)[3]
			{
				("side", text),
				("Side", Cap(text)),
				("other", item3)
			})));
			list.Add(Loc.Pick("story.clash.fight", r, new string[5] { "What followed was short and ugly - men behind wagons, behind rocks, behind each other.", "The shooting went on longer than anyone there would admit.", "Horses bolted at the first shots; most of the men were left to fight it out on foot.", "Powder smoke hung low over the ground long after the last shot.", "It was over in minutes. The quiet afterwards lasted longer." }));
			if (ev.Kind == "CAMP OVERRUN")
			{
				list.Add(Loc.Pick("story.clash.camp_lost", r, new string[3] { "By the end the camp had changed hands - tents cut down, the fire kicked out, what could be carried carried off.", "The camp did not hold. Whoever was left standing took what they could and left the rest to burn.", "The defenders broke and scattered into the trees, and the camp was theirs no longer." }));
			}
			break;
		}
		case "FEUD":
			list.Add(Loc.Pick("story.feud.open", r, new string[4] { "Bad blood inside {side} came to a head {time} {place}.", "It had been building for a while. {Time}, {place}, it finally boiled over.", "Men who ride together don't always like each other. {Time}, {place}, that showed.", "A card game, a word too many, an old debt - the reason changes depending on who tells it. It happened {time} {place}." }, Side((list2.Count > 0) ? list2[0] : Loc.T("story.side.the_outfit", "the outfit"))));
			list.Add(Loc.Pick("story.feud.after", r, new string[4] { "The rest of the outfit stood back and let them settle it.", "Somebody tried to pull them apart and caught a fist for his trouble.", "Knives came out before anyone could stop it.", "Their boss has said nothing about it since, which says plenty." }));
			break;
		case "BRAWL":
		case "DUEL":
		case "RIVALRY":
			list.Add(Loc.Pick("story.brawl.open", r, new string[4] { "{Time}, {place}, two men decided they'd had enough of one another.", "It began over nothing much, {time} {place}, and it didn't stay that way.", "There'd been words between them for a while. {Time}, {place}, the words ran out.", "Half the street turned out to watch, {time} {place}." }, Sl(Array.Empty<(string, object)>())));
			list.Add(Loc.Pick("story.brawl.after", r, new string[4] { "Folk still argue about who threw the first punch.", "The sheriff showed up late, the way he always does.", "A bartender swept up the glass and said it was the third time that month.", "By the time anyone thought to stop it, it was finished." }));
			break;
		case "LIFE":
		{
			WorldPart worldPart = ev.People.FirstOrDefault();
			if (worldPart != null)
			{
				string item = Who(worldPart);
				string item2 = LifeOpen(r, ev.Place, placeEn, Sl(Man(worldPart, Array.Empty<(string, object)>())));
				list.Add(Loc.Pick("story.life.open", r, new string[3] { "{who} - {rest}", "{Time}, {place}: news of {name}.", "This is the sort of thing that happens to {name} when nobody's shooting at him." }, Sl(Man(worldPart, new(string, object)[2]
				{
					("who", item),
					("rest", item2)
				}))));
			}
			break;
		}
		case "JOB":
			list.Add(Loc.Pick("story.job", r, new string[3] { "{They} had been planning it for days. {Time}, {place}, they went ahead.", "{Time}, {place}, {side} did the job they'd been talking about.", "The word was out on the road for a week before it happened - {time}, {place}." }, Sl(new(string, object)[2]
			{
				("They", (list2.Count > 0) ? Cap(list2[0]) : Loc.T("story.side.they", "They")),
				("side", (list2.Count > 0) ? list2[0] : Loc.T("story.side.the_outfit", "the outfit"))
			})));
			break;
		case "WORD":
			list.Add(Loc.Pick("story.word", r, new string[4] { "Talk travels faster than a horse in this country.", "Someone talked. Someone always does.", "{Time}, in a saloon {place}, a story about you went round the room.", "It started with one man who'd seen it, and grew with every telling." }, Sl(Array.Empty<(string, object)>())));
			break;
		case "YOU":
			list.Add(Loc.Pick("story.you", r, new string[4] { "That was your doing, {time} {place}.", "{Time}, {place} - you were there, and so was this.", "You'll remember it one way. The people who saw it will remember it another.", "It happened {time} {place}, and it has your name on it." }, Sl(Array.Empty<(string, object)>())));
			break;
		case "WITNESSED":
			list.Add(Loc.Pick("story.witnessed", r, new string[3] { "You saw it with your own eyes, {time} {place}.", "{Time}, {place}, you watched it happen.", "You weren't the reason for it this time - you only saw it." }, Sl(Array.Empty<(string, object)>())));
			break;
		case "RANKS":
			list.Add(Loc.Pick("story.ranks", r, new string[4] { "{Side} shuffled its men about {time}.", "Every outfit has its pecking order. It changed.", "Somebody moved up. Somebody was told to wait his turn.", "Men who'd been passed over before are counting the days again." }, Side((list2.Count > 0) ? list2[0] : Loc.T("story.side.the_outfit", "the outfit"))));
			break;
		case "WHISPER":
			list.Add(Loc.Pick("story.whisper", r, new string[3] { "It's only talk. There's nobody left to say otherwise.", "Nobody rides under that name now. People still say it.", "Stories outlive the men in them." }));
			break;
		case "VDL":
			if (Gangs.Era >= 1907)
			{
				list.Add(Loc.Pick("story.vdl_later", r, new string[3] { "Eight years on, the Van der Linde gang is a story told in saloons.", "Most of them are dead, and the rest have new names.", "Some of it is true. Most of it grew in the telling." }));
			}
			else
			{
				list.Add(Loc.Pick("story.vdl", r, new string[3] { "Stories about Dutch's gang are everywhere this spring.", "Folk talk about the Van der Linde boys like they're a ghost story.", "Some of it is true. Some of it is Dutch's own legend, told back to him." }));
			}
			break;
		case "TURMOIL":
			list.Add(Loc.Pick("story.turmoil.open", r, new string[5] { "Word went round {time} that something had shifted {place}.", "{Time}, {place}, the ground moved under {side}.", "Nobody planned for it. Everybody had to live with it.", "It's the kind of news men stop talking about when a stranger walks in.", "Loyalties in this country last about as long as a bottle." }, Side((list2.Count > 0) ? list2[0] : Loc.T("story.side.the_outfits", "the outfits"))));
			list.Add(Loc.Pick("story.turmoil.after", r, new string[4] { "There will be men who profit from it, and men who don't live to see how it ends.", "Old debts got called in. New ones were made.", "Some saw it coming. Most didn't.", "By the next morning every camp in the territory had heard a version of it." }));
			break;
		case "WAR":
			list.Add(Loc.Pick("story.war.open", r, new string[5] { "{Time}, {place}, the war took another turn.", "The fighting {place} went on {time}, the way it has for days.", "{Sides} kept at it {time}.", "Nobody in that country sleeps easy while this goes on.", "Farmers keep their doors barred and their children inside now." }, Sl(new(string, object)[1] { ("Sides", (list2.Count > 1) ? Loc.T("story.side.both_named", "{Side} and {other}", ("Side", Cap(list2[0])), ("side", list2[0]), ("other", list2[1])) : Loc.T("story.side.both", "Both sides")) })));
			list.Add(Loc.Pick("story.war.after", r, new string[5] { "Graves are being dug faster than anyone can mark them.", "The roads there aren't safe for anyone wearing the wrong colours.", "Every man in it swears he knows how it ends.", "Each side says the other started it.", "Somewhere a leader is counting men he doesn't have." }));
			break;
		default:
			list.Add(Loc.Pick("story.other", r, new string[3] { "It happened {time} {place}.", "{Time}, {place}.", "Not everyone remembers it the same way." }, Sl(Array.Empty<(string, object)>())));
			break;
		}
		foreach (WorldPart item11 in list3.Take(3))
		{
			NemesisRecord nemesisRecord = find(item11.Id);
			bool flag = debug && item11.SecretlyLived;
			string item4 = Who(item11);
			string item5 = Who(item11);
			string item6 = Loc.Pick("story.killed.how", r, new string[5] { "where he stood", "trying to reach his horse", "in the first exchange", "near the end", "covering the others" }, Man(item11, Array.Empty<(string, object)>()));
			string item7 = Loc.Pick("story.killed.grave", r, new string[5] { "the next morning", "where he fell", "without a marker", "in a shallow grave", "with his boots on" }, Man(item11, Array.Empty<(string, object)>()));
			list.Add(r.Next(4) switch
			{
				0 => Loc.T("story.killed.down", "{who} went down and didn't get up.", Man(item11, new(string, object)[1] { ("who", item4) })), 
				1 => Loc.T("story.killed.how_line", "{who} was killed {how}.", Man(item11, new(string, object)[2]
				{
					("who", item5),
					("how", item6)
				})), 
				2 => Loc.T("story.killed.buried", "They buried {name} {grave}.", Man(item11, new(string, object)[1] { ("grave", item7) })), 
				_ => (nemesisRecord != null && nemesisRecord.Personality.GetValueOrDefault() == Personality.Proud) ? Loc.T("story.killed.died_proud", "{name} died there, too proud to run.", Man(item11, Array.Empty<(string, object)>())) : ((nemesisRecord != null && nemesisRecord.Personality == Personality.Hothead) ? Loc.T("story.killed.died_hothead", "{name} died there, charging when he should have been crouching.", Man(item11, Array.Empty<(string, object)>())) : ((nemesisRecord != null && nemesisRecord.Personality.GetValueOrDefault() == Personality.Coward) ? Loc.T("story.killed.died_coward", "{name} died there, shot in the back as he ran.", Man(item11, Array.Empty<(string, object)>())) : Loc.T("story.killed.died", "{name} died there.", Man(item11, Array.Empty<(string, object)>())))), 
			} + (flag ? (" " + Loc.T("story.debug_lived", "(Debug: he lived.)")) : ""));
		}
		if (list3.Count > 3)
		{
			list.Add(Loc.N("story.killed.more", list3.Count - 3, "{n} more named men fell with them.", "{n} more named men fell with them."));
		}
		foreach (WorldPart item12 in list4.Take(2))
		{
			string item8 = Who(item12);
			list.Add(Loc.Pick("story.wounded", r, new string[4] { "{who} took a wound but walked away from it.", "{name} was hit and patched up afterwards - he'll carry that one.", "{name} came out of it bleeding, but alive.", "A doctor dug lead out of {name} that night." }, Man(item12, new(string, object)[1] { ("who", item8) })));
		}
		foreach (WorldPart item13 in source.Take(2))
		{
			string item9 = Who(item13);
			list.Add(Loc.Pick("story.distinguished", r, new string[4] { "{who} made a name for himself that day.", "Men are still telling how {name} held his ground.", "{name} was the one they'll talk about - he didn't flinch.", "If anyone came out of it better than they went in, it was {name}." }, Man(item13, new(string, object)[1] { ("who", item9) })));
		}
		foreach (WorldPart item14 in source2.Take(2))
		{
			list.Add(Loc.Pick("story.fled", r, new string[3] { "{name} ran. Nobody who saw it will let him forget.", "{name} was gone before the smoke cleared.", "{name} lit out at the first chance." }, Man(item14, Array.Empty<(string, object)>())));
		}
		if (list6.Count > 0 && list3.Count + list4.Count > 0 && r.Next(2) == 0)
		{
			string item10 = string.Join(Loc.T("list.sep", ", "), from p in list6.Take(3)
				select p.Name);
			list.Add((list6.Count > 3) ? Loc.T("story.unhurt_more", "{names} came through without a scratch, among others.", ("names", item10)) : Loc.T("story.unhurt", "{names} came through without a scratch.", ("names", item10), ("@n", list6.Count)));
		}
		if (num > 0)
		{
			list.Add(Loc.Pick("story.unnamed", r, new string[3] { "{n} other men nobody bothered to name died with them.", "Besides those, {n} more lay dead when it was done.", "The undertaker counted {n} more. Nobody came to claim them." }, ("n", num), ("@n", num)));
		}
		if (list5.Count > 0)
		{
			list.Add(Loc.Pick("story.mourns", r, new string[3] { "{names} took the news hard.", "Far from there, {name} heard and went quiet for a long while.", "Word reached {name} a day later. He hasn't been the same." }, Man(list5[0], new(string, object)[2]
			{
				("names", string.Join(Loc.T("list.and", " and "), from p in list5.Take(2)
					select p.Name)),
				("@n", Math.Min(2, list5.Count))
			})));
		}
		WorldPart worldPart2 = ev.People.FirstOrDefault((WorldPart p) => p.Effects != null && p.Effects.Any((string e) => e.StartsWith("scar") || e.StartsWith("Grieving") || e.StartsWith("fear") || e.Contains("rank")));
		if (worldPart2 != null)
		{
			string text2 = worldPart2.Effects.First((string e) => e.StartsWith("scar") || e.StartsWith("Grieving") || e.StartsWith("fear") || e.Contains("rank"));
			string text3 = (text2.StartsWith("scar") ? text2.Substring(Math.Min(text2.Length, 6)).Trim().TrimStart(':')
				.Trim() : null);
			if (text3 == "")
			{
				list.Add(Loc.T("story.left.a_scar", "{name} carries a scar from it now.", Man(worldPart2, Array.Empty<(string, object)>())));
			}
			else if (text3 != null)
			{
				list.Add(Loc.T("story.left.scar", "{name} carries {scar} from it now.", Man(worldPart2, new(string, object)[1] { ("scar", text3) })));
			}
			else if (text2.StartsWith("Grieving"))
			{
				list.Add(Loc.T("story.left.grieving", "{name} is grieving.", Man(worldPart2, Array.Empty<(string, object)>())));
			}
			else if (text2.StartsWith("fear"))
			{
				list.Add(Loc.T("story.left.fear", "It left {name} jumpier than he was.", Man(worldPart2, Array.Empty<(string, object)>())));
			}
			else
			{
				list.Add(Loc.T("story.left.rank", "{name}'s standing changed because of it.", Man(worldPart2, Array.Empty<(string, object)>())));
			}
		}
		if (ev.AftermathUntil > 0)
		{
			list.Add(ev.Visited ? Loc.T("story.after.visited", "You've been to the spot since.") : ((ev.AftermathUntil > now) ? Loc.Pick("story.after.bodies", r, new string[3] { "The bodies are still out there for anyone who goes looking.", "Nobody has cleared the ground yet.", "The buzzards found it before the law did." }) : Loc.T("story.after.cleared", "Whatever was left there has been cleared away.")));
		}
		if (ev.Kind == "CLASH" || ev.Kind == "CAMP OVERRUN" || ev.Kind == "FEUD" || ev.Kind == "RAID")
		{
			list.Add(Loc.Pick("story.closing", r, new string[5] { "Neither side will forget it.", "It won't be the last time.", "Somebody will want to even the score.", "The next time these men meet, it'll be worse.", "In this country a fight like that is never really finished." }));
		}
		return list;
		bool Fem(WorldPart p)
		{
			NemesisRecord nemesisRecord2 = find(p.Id);
			if (nemesisRecord2 != null)
			{
				return Models.Female(nemesisRecord2.ModelHash);
			}
			return false;
		}
		(string name, object value)[] Man(WorldPart p, (string name, object value)[] own)
		{
			return new(string, object)[2]
			{
				("name", p.Name),
				("@f", Fem(p))
			}.Concat<(string, object)>(own).ToArray();
		}
		(string name, object value)[] Side(string one)
		{
			return Sl(new(string, object)[2]
			{
				("side", one),
				("Side", Cap(one))
			});
		}
		(string name, object value)[] Sl((string name, object value)[] own)
		{
			return new(string, object)[4]
			{
				("time", tod),
				("Time", Cap(tod)),
				("place", place),
				("Place", Cap(place))
			}.Concat<(string, object)>(own).ToArray();
		}
		string Who(WorldPart p)
		{
			return Describe(r, p, find);
		}
	}

	private static string LifeOpen(Random r, string rawPlace, string placeEn, (string name, object value)[] sl)
	{
		string text = placeEn.Replace("near ", "").Replace("at ", "");
		string item = ((text == placeEn) ? PlaceShown(rawPlace) : (((!placeEn.StartsWith("near ") && !placeEn.StartsWith("at ")) || !(placeEn.Substring(placeEn.IndexOf(' ') + 1) == text)) ? text : text));
		return Loc.Pick("story.life.rest", r, new string[4] { "{time} {place}, this is what was going on with him.", "life went on for him, the way it does.", "word of him came from {from}.", "even outlaws have the rest of their lives to live." }, sl.Concat<(string, object)>(new(string, object)[1] { ("from", item) }).ToArray());
	}

	private static string Describe(Random r, WorldPart p, Func<string, NemesisRecord> find)
	{
		NemesisRecord nemesisRecord = find(p.Id);
		if (nemesisRecord == null)
		{
			return p.Name;
		}
		string text = null;
		string text2 = null;
		bool flag = Models.Female(nemesisRecord.ModelHash);
		if (!string.IsNullOrEmpty(nemesisRecord.Trade) && r.Next(3) > 0)
		{
			text = Loc.T("story.who.trade", "a {trade}", ("trade", Loc.LowerEn(nemesisRecord.Trade)), ("@f", flag));
		}
		else if (nemesisRecord.Personality.HasValue && r.Next(2) == 0)
		{
			text = TemperWord(nemesisRecord.Personality.Value, flag);
		}
		if (!string.IsNullOrEmpty(nemesisRecord.Birthplace) && r.Next(2) == 0)
		{
			text2 = nemesisRecord.Birthplace;
		}
		if (text == null && text2 == null)
		{
			return p.Name;
		}
		if (text2 == null)
		{
			return Loc.T("story.who.what", "{name}, {what},", ("name", p.Name), ("what", text), ("@f", flag));
		}
		if (text == null)
		{
			return Loc.T("story.who.from", "{name}, out of {from},", ("name", p.Name), ("from", text2), ("@f", flag));
		}
		return Loc.T("story.who.what_from", "{name}, {what} out of {from},", ("name", p.Name), ("what", text), ("from", text2), ("@f", flag));
	}

	private static string TemperWord(Personality p, bool fem)
	{
		return p switch
		{
			Personality.Hothead => Loc.T("story.who.hothead", "a hothead", ("@f", fem)), 
			Personality.Coward => Loc.T("story.who.coward", "never the bravest", ("@f", fem)), 
			Personality.Proud => Loc.T("story.who.proud", "a proud man", ("@f", fem)), 
			Personality.Cold => Loc.T("story.who.cold", "a cold one", ("@f", fem)), 
			Personality.Greedy => Loc.T("story.who.greedy", "always counting his money", ("@f", fem)), 
			Personality.Loyal => Loc.T("story.who.loyal", "loyal to a fault", ("@f", fem)), 
			_ => Loc.T("story.who.drifter", "a drifter", ("@f", fem)), 
		};
	}

	private static string SideName(string id)
	{
		if (id == null)
		{
			return null;
		}
		if (id == "")
		{
			return Loc.T("story.side.loners", "some loners");
		}
		Gang gang = Gangs.ById(id);
		if (gang != null)
		{
			return Loc.T("story.side.outfit", "the {outfit}", ("outfit", gang.Name.StartsWith("The ") ? gang.Name.Substring(4) : gang.Name));
		}
		return null;
	}

	private static bool NoPlace(string place)
	{
		if (!string.IsNullOrWhiteSpace(place))
		{
			return place.TrimStart().StartsWith("(");
		}
		return true;
	}

	private static string PlacePhrase(string place)
	{
		if (NoPlace(place))
		{
			return "out in the country";
		}
		string text = place.Trim();
		string text2 = text.ToLowerInvariant();
		if (text2.StartsWith("near ") || text2.StartsWith("outside ") || text2.StartsWith("in ") || text2.StartsWith("at ") || text2.StartsWith("on ") || text2.StartsWith("by "))
		{
			return text;
		}
		return "near " + text;
	}

	internal static string PlaceShown(string place)
	{
		if (NoPlace(place))
		{
			return Loc.T("story.place.country", "out in the country");
		}
		string text = place.Trim();
		string text2 = text.ToLowerInvariant();
		if (text2.StartsWith("near ") || text2.StartsWith("outside ") || text2.StartsWith("in ") || text2.StartsWith("at ") || text2.StartsWith("on ") || text2.StartsWith("by "))
		{
			return WhereShown(text);
		}
		return Loc.T("story.place.near", "near {place}", ("place", text));
	}

	internal static string WhereShown(string place)
	{
		if (string.IsNullOrEmpty(place) || Loc.ShowsEnglish)
		{
			return place;
		}
		string text = place.Trim();
		if (text == "(rides alone)")
		{
			return Loc.T("story.place.rides_alone", "(rides alone)");
		}
		string text2 = Loc.Show(text);
		if (text2 != text)
		{
			return text2;
		}
		int num = text.IndexOf(' ');
		if (num < 0)
		{
			return text;
		}
		string text3 = text.Substring(num + 1);
		if (text3.StartsWith("the ") && text3.Length > 4 && char.IsUpper(text3[4]))
		{
			text3 = text3.Substring(4);
		}
		if (text3.Length == 0 || !char.IsUpper(text3[0]))
		{
			return text;
		}
		return text.Substring(0, num) switch
		{
			"near" => Loc.T("story.place.near", "near {place}", ("place", text3)), 
			"outside" => Loc.T("story.place.outside", "outside {place}", ("place", text3)), 
			"in" => Loc.T("story.place.in", "in {place}", ("place", text3)), 
			"at" => Loc.T("story.place.at", "at {place}", ("place", text3)), 
			"on" => Loc.T("story.place.on", "on {place}", ("place", text3)), 
			"by" => Loc.T("story.place.by", "by {place}", ("place", text3)), 
			_ => text, 
		};
	}

	private static int HourOf(string when)
	{
		if (string.IsNullOrEmpty(when))
		{
			return -1;
		}
		int num = when.LastIndexOf(':');
		if (num < 2)
		{
			return -1;
		}
		if (!int.TryParse(when.Substring(num - 2, 2).Trim(), out var result))
		{
			return -1;
		}
		return result;
	}

	private static string TimeOfDay(Random r, int h)
	{
		if (h < 0)
		{
			return Loc.T("story.time.unknown", "one day");
		}
		if (h < 5)
		{
			return Loc.Pick("story.time.night", r, new string[3] { "in the dead of night", "a little before dawn", "in the small hours" });
		}
		if (h < 8)
		{
			return Loc.Pick("story.time.dawn", r, new string[3] { "at first light", "early in the morning", "as the sun came up" });
		}
		if (h < 12)
		{
			return Loc.Pick("story.time.morning", r, new string[3] { "in the morning", "mid-morning", "before noon" });
		}
		if (h < 14)
		{
			return Loc.Pick("story.time.midday", r, new string[3] { "around noon", "in the heat of the day", "at midday" });
		}
		if (h < 18)
		{
			return Loc.Pick("story.time.afternoon", r, new string[3] { "in the afternoon", "late in the afternoon", "while the sun was still high" });
		}
		if (h < 21)
		{
			return Loc.Pick("story.time.evening", r, new string[3] { "towards evening", "as the light was going", "at sundown" });
		}
		return Loc.Pick("story.time.night_late", r, new string[3] { "after dark", "late at night", "in the evening" });
	}

	private static string Cap(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return Loc.Upper(s.Substring(0, 1)) + s.Substring(1);
		}
		return s;
	}
}

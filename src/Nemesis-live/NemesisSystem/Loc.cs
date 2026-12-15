using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NemesisSystem;

public static class Loc
{
	private sealed class SavedPat
	{
		public string Key;

		public string En;

		public string Male;

		public string Chunk;

		public Regex Rx;

		public Regex Loose;

		public Regex Legacy;

		public Regex Wide;

		public Regex AnyCase;

		public string[] Slots;

		public bool Female;

		public int Weight;
	}

	public static bool LogMissing;

	private static Dictionary<string, JToken> _lines;

	private static readonly Random _rng = new Random();

	private static readonly object _lock = new object();

	[ThreadStatic]
	private static int _english;

	private static List<SavedPat> _saved;

	private static Dictionary<string, SavedPat> _exact;

	private static List<SavedPat> _exactFor;

	private static Dictionary<string, List<KeyValuePair<string, string>>> _savedTags = new Dictionary<string, List<KeyValuePair<string, string>>>();

	private static readonly Dictionary<string, string> _shown = new Dictionary<string, string>();

	private static int _shownVersion = -1;

	private static readonly Regex SlotRx = new Regex("\\{([A-Za-z0-9_]+)(?::[^}]*)?\\}");

	private const int PartsMax = 64;

	private static readonly Regex WhenTailRx = new Regex("^(.+) - (?:([A-Z][^,;:]*), )?(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec) (\\d{1,2})$");

	public static string[] WordKeys = new string[10] { "mood.", "kinword.", "word.", "rank.", "strength.", "temper.", "trait.", "quirk.", "stat.", "side." };

	private static readonly Regex DateRx = new Regex("^(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec) (\\d{1,2})(?:, (\\d{4})|\\s+(\\d{1,2}):(\\d{2}))?$");

	private static readonly Regex WordRx = new Regex("^([A-Za-z'-]+(?: [A-Za-z']+){0,2})(\\s+\\d+[dh])?$");

	private static readonly Dictionary<string, string> _parts = new Dictionary<string, string>();

	private static int _partsVersion = -1;

	private static readonly Regex SmallWordRx = new Regex("(?<![A-Za-z'])[a-z][a-z']+(?![A-Za-z])");

	private static readonly Regex StatListRx = new Regex("^[A-Za-z]+ \\d+%?(?: ?-> ?\\d+%?)?(?: \\(x\\d+\\.\\d+\\))?(?:, [A-Za-z]+ \\d+%?(?: ?-> ?\\d+%?)?(?: \\(x\\d+\\.\\d+\\))?)*$");

	private static readonly Regex ListItemRx = new Regex("^(\\+\\d+ |x\\d+\\.\\d+ )?(.+?)( x\\d+| \\d+%?(?: ?-> ?\\d+%?)?)?$");

	private const string NameRx = "[A-Z][A-Za-z'.-]*(?: (?:[A-Z][A-Za-z'.-]*|de|di|da|del|van|der|von|du|la|le))*";

	private static readonly Dictionary<string, (string a, string b)[]> Contractions = new Dictionary<string, (string, string)[]>
	{
		["de"] = new(string, string)[26]
		{
			("am der ", "am "),
			("am die ", "an der "),
			("am das ", "am "),
			("am ein ", "an einem "),
			("am eine ", "an einer "),
			("an der ", "am "),
			("an die ", "an der "),
			("an das ", "am "),
			("auf der ", "auf dem "),
			("auf die ", "auf der "),
			("auf das ", "auf dem "),
			("bei der ", "beim "),
			("bei die ", "bei der "),
			("bei das ", "beim "),
			("bei ein ", "bei einem "),
			("bei eine ", "bei einer "),
			("in der ", "im "),
			("in die ", "in der "),
			("in das ", "im "),
			("in ein ", "in einem "),
			("in eine ", "in einer "),
			("von der ", "vom "),
			("von die ", "von der "),
			("von das ", "vom "),
			("von ein ", "von einem "),
			("von eine ", "von einer ")
		},
		["it"] = new(string, string)[28]
		{
			("su il ", "sul "),
			("su lo ", "sullo "),
			("su la ", "sulla "),
			("su l'", "sull'"),
			("su i ", "sui "),
			("su gli ", "sugli "),
			("su le ", "sulle "),
			("a il ", "al "),
			("a lo ", "allo "),
			("a la ", "alla "),
			("a l'", "all'"),
			("a i ", "ai "),
			("a gli ", "agli "),
			("a le ", "alle "),
			("in il ", "nel "),
			("in lo ", "nello "),
			("in la ", "nella "),
			("in l'", "nell'"),
			("in i ", "nei "),
			("in gli ", "negli "),
			("in le ", "nelle "),
			("di il ", "del "),
			("di lo ", "dello "),
			("di la ", "della "),
			("di l'", "dell'"),
			("di i ", "dei "),
			("di gli ", "degli "),
			("di le ", "delle ")
		},
		["fr"] = new(string, string)[4]
		{
			("à le ", "au "),
			("à les ", "aux "),
			("de le ", "du "),
			("de les ", "des ")
		},
		["es"] = new(string, string)[2]
		{
			("a el ", "al "),
			("de el ", "del ")
		}
	};

	private static readonly Regex PrepRx = new Regex("^(on|at|in|near|outside|by) (?=[a-z])(.{6,})$");

	private static readonly Regex NameListRx = new Regex("^[A-Z][A-Za-z'.-]*(?: (?:[A-Z][A-Za-z'.-]*|de|di|da|del|van|der|von|du|la|le))*(?:, [A-Z][A-Za-z'.-]*(?: (?:[A-Z][A-Za-z'.-]*|de|di|da|del|van|der|von|du|la|le))*)* (and|AND) [A-Z][A-Za-z'.-]*(?: (?:[A-Z][A-Za-z'.-]*|de|di|da|del|van|der|von|du|la|le))*$");

	private static readonly Regex TagRx = new Regex("^[A-Za-z][A-Za-z' -]*$");

	private static int _savedBuilding;

	private const string CauseStart = "(?=over(?![\\p{L}\\p{N}]))";

	private static readonly Dictionary<string, string> SlotStarts = new Dictionary<string, string>
	{
		["place"] = "(?=(?:in|at|near|outside|on|by|past|above|across|along|around|off|through|into|beside|behind|under|over|the)(?![\\p{L}\\p{N}]))",
		["p"] = "(?=(?:in|at|near|outside|on|by|past|above|across|along|around|off|through|into|beside|behind|under|over|the)(?![\\p{L}\\p{N}]))",
		["cause"] = "(?=over(?![\\p{L}\\p{N}]))"
	};

	private const string OutfitSlot = "((?-i:[A-Z]|the\\s|law\\b)[^:;]{0,48}?)";

	private const string GreedyMark = "\u0002";

	private const string NonEmptyMark = "\u0003";

	private const string LeadNoPlace = "(?!(?-i:at|in|near|outside|on|by|past|above)\\s)";

	private const string PlaceStart = "(?=(?:in|at|near|outside|on|by|past|above|across|along|around|off|through|into|beside|behind|under|over|the)(?![\\p{L}\\p{N}]))";

	private static Dictionary<string, string[]> _listCache = new Dictionary<string, string[]>();

	private const string Vowels = "AEIOUYÀÂÉÈÊËÎÏÔÛÙaeiouyàâéèêëîïôûù";

	private const string NoBreakBefore = "，。、；：！？）」』”’》〉…·,.;:!?)]}";

	private const string NoBreakAfter = "（「『“‘《〈([{";

	private static readonly Regex JoinRx = new Regex("(?<=[\\u2E80-\\u9FFF\\uF900-\\uFAFF\\uFE30-\\uFE4F\\uFF00-\\uFFEF]) +| +(?=[\\u2E80-\\u9FFF\\uF900-\\uFAFF\\uFE30-\\uFE4F\\uFF00-\\uFFEF])");

	public static Func<string, string> SlotName;

	public static Func<string, string> WarNames;

	private const string Plain = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

	private const string Accented = "ábçdéfghíjkłmñöpqrśtüvwxýżÁBÇDÉFGHÍJKŁMÑÖPQRŚTÜVWXÝŻ";

	private static readonly string[] MonthsEn = new string[12]
	{
		"January", "February", "March", "April", "May", "June", "July", "August", "September", "October",
		"November", "December"
	};

	private static readonly string[] MonthsShortEn = new string[12]
	{
		"Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct",
		"Nov", "Dec"
	};

	private static readonly string[] DaysEn = new string[7] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

	private static readonly string[] GameCodes = new string[13]
	{
		"en", "fr", "de", "it", "es", "pt", "pl", "ru", "ko", "zh-hant",
		"ja", "es-mx", "zh"
	};

	private static readonly Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["auto"] = "auto",
		[""] = "auto",
		["english"] = "en",
		["pseudo"] = "pseudo",
		["french"] = "fr",
		["français"] = "fr",
		["german"] = "de",
		["deutsch"] = "de",
		["italian"] = "it",
		["italiano"] = "it",
		["spanish"] = "es",
		["español"] = "es",
		["mexican"] = "es-mx",
		["portuguese"] = "pt",
		["brazilian"] = "pt",
		["português"] = "pt",
		["português (brasil)"] = "pt",
		["brazilian portuguese"] = "pt",
		["pt-br"] = "pt",
		["polish"] = "pl",
		["polski"] = "pl",
		["russian"] = "ru",
		["русский"] = "ru",
		["ukrainian"] = "uk",
		["українська"] = "uk",
		["korean"] = "ko",
		["japanese"] = "ja",
		["chinese"] = "zh",
		["traditional chinese"] = "zh-hant",
		["turkish"] = "tr",
		["czech"] = "cs",
		["dutch"] = "nl"
	};

	private static string[] _dirs = new string[0];

	private static readonly SortedDictionary<string, JToken> _missing = new SortedDictionary<string, JToken>(StringComparer.Ordinal);

	private static bool _missingDirty;

	private static int _missingSavedAt;

	public static string Code { get; private set; } = "en";


	public static string Name { get; private set; } = "English";


	public static bool Pseudo => Code == "pseudo";

	public static CultureInfo Culture { get; private set; } = CultureInfo.InvariantCulture;


	public static int LineCount => _lines?.Count ?? 0;

	public static int Version { get; private set; }

	private static bool InEnglish => _english > 0;

	public static bool ShowsEnglish
	{
		get
		{
			if (!InEnglish)
			{
				return Code == "en";
			}
			return true;
		}
	}

	private static CultureInfo Cult
	{
		get
		{
			if (_english <= 0)
			{
				return Culture;
			}
			return CultureInfo.InvariantCulture;
		}
	}

	public static string DataDir
	{
		get
		{
			if (_dirs.Length == 0)
			{
				return null;
			}
			return _dirs[_dirs.Length - 1];
		}
	}

	public static string T(string key, string en, params (string name, object value)[] args)
	{
		return Line(key, en, args, null, null, null);
	}

	public static string G(string key, bool female, string enMale, string enFemale, params (string name, object value)[] args)
	{
		return Line(key, female ? enFemale : enMale, args, female, null, null);
	}

	public static string N(string key, long n, string enOne, string enOther, params (string name, object value)[] args)
	{
		return Line(key, (n == 1) ? enOne : enOther, args, null, n, null);
	}

	public static string Pick(string key, Random rng, string[] en, params (string name, object value)[] args)
	{
		rng = rng ?? _rng;
		string en2 = ((en == null || en.Length == 0) ? "" : en[Next(rng, en.Length)]);
		return Line(key, en2, args, null, null, rng);
	}

	public static string English(Func<string> build)
	{
		_english++;
		try
		{
			return build();
		}
		finally
		{
			_english--;
		}
	}

	public static string[] Pool(string key, string[] en, bool? female = null)
	{
		if (en == null || InEnglish)
		{
			return en;
		}
		if (Pseudo)
		{
			return en.Select(Pseudify).ToArray();
		}
		Dictionary<string, JToken> lines = _lines;
		if (lines == null || key == null)
		{
			return en;
		}
		if (lines.TryGetValue(key, out var value) && value is JArray { Count: >0 } jArray)
		{
			return (from x in jArray
				select (!(x is JArray)) ? Resolve(x, female, null, null) : null into x
				where !string.IsNullOrEmpty(x)
				select x).ToArray();
		}
		NoteMissing(key, JArray.FromObject(en));
		return en;
	}

	public static string Row(string key, string en, params (string name, object value)[] args)
	{
		if (en != null)
		{
			return Line(key, en, args, null, null, null);
		}
		return null;
	}

	public static (string a, string b)[] Pairs(string key, (string a, string b)[] en)
	{
		if (en == null || InEnglish)
		{
			return en;
		}
		if (Pseudo)
		{
			return en.Select(((string a, string b) p) => (Pseudify(p.a), Pseudify(p.b))).ToArray();
		}
		Dictionary<string, JToken> lines = _lines;
		if (lines == null || key == null)
		{
			return en;
		}
		if (lines.TryGetValue(key, out var value) && value is JArray { Count: >0 } jArray)
		{
			return (from x in jArray.OfType<JArray>()
				where x.Count >= 2
				select (Resolve(x[0], null, null, null) ?? "", Resolve(x[1], null, null, null) ?? "")).ToArray();
		}
		NoteMissing(key, new JArray(en.Select(((string a, string b) p) => new JArray(p.a, p.b))));
		return en;
	}

	public static string[] PoolOf<TKey>(string prefix, IDictionary<TKey, string[]> table, TKey k, bool? female = null)
	{
		if (table == null || !table.TryGetValue(k, out var value))
		{
			return null;
		}
		return Pool(prefix + "." + KeyPart(k?.ToString()), value, female);
	}

	public static string KeyPart(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "none";
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		string text = s.ToLowerInvariant();
		foreach (char c in text)
		{
			stringBuilder.Append(((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_' || c == '-') ? c : '_');
		}
		return stringBuilder.ToString();
	}

	private static SavedPat ExactPat(string saved, List<SavedPat> pats)
	{
		Dictionary<string, SavedPat> dictionary = _exact;
		if (_exactFor != pats || dictionary == null)
		{
			dictionary = new Dictionary<string, SavedPat>(StringComparer.OrdinalIgnoreCase);
			foreach (SavedPat pat in pats)
			{
				if (pat.Slots.Length == 0 && !dictionary.ContainsKey(pat.En))
				{
					dictionary[pat.En] = pat;
				}
			}
			lock (_lock)
			{
				_exact = dictionary;
				_exactFor = pats;
			}
		}
		if (!dictionary.TryGetValue(saved, out var value) || !value.Rx.IsMatch(saved))
		{
			return null;
		}
		return value;
	}

	public static void UseSaved(IEnumerable<KeyValuePair<string, string>> patterns)
	{
		List<SavedPat> saved = BuildSaved(patterns);
		lock (_lock)
		{
			_saved = saved;
			_shownVersion = -1;
			_partsVersion = -1;
		}
	}

	public static int BuildSavedNow()
	{
		return SavedPats().Count;
	}

	public static string Show(string saved)
	{
		if (string.IsNullOrEmpty(saved) || InEnglish || Code == "en")
		{
			return saved;
		}
		if (_saved == null)
		{
			BuildSavedSoon();
			return saved;
		}
		lock (_lock)
		{
			if (_shownVersion != Version)
			{
				_shown.Clear();
				_shownVersion = Version;
			}
			if (_shown.TryGetValue(saved, out var value))
			{
				return value;
			}
		}
		Match match = Regex.Match(saved, "^[*\\-\\s]+");
		string text = saved.Substring(match.Length);
		string text2 = ((text.Length == 0) ? saved : (match.Value + ShowParts(text, new Dictionary<string, string>())));
		if (text2 != saved && text.Any(char.IsLetter) && text == text.ToUpperInvariant())
		{
			text2 = Upper(text2);
		}
		else if (text2 != saved && char.IsUpper(text[0]) && text2.Length > match.Length && char.IsLower(text2[match.Length]))
		{
			text2 = text2.Substring(0, match.Length) + char.ToUpperInvariant(text2[match.Length]) + text2.Substring(match.Length + 1);
		}
		lock (_lock)
		{
			if (_shown.Count > 4000)
			{
				_shown.Clear();
			}
			_shown[saved] = text2;
			return text2;
		}
	}

	private static string ShowParts(string s, Dictionary<string, string> seen)
	{
		if (seen.TryGetValue(s, out var value))
		{
			return value;
		}
		if (seen.Count >= 64)
		{
			return s;
		}
		seen[s] = s;
		return seen[s] = ShowPartsNow(s, seen);
	}

	private static int WordsLeft(string en, string shown)
	{
		HashSet<string> have = new HashSet<string>(from Match x in Regex.Matches(shown, "[A-Za-z']{3,}")
			select x.Value);
		return Regex.Matches(en, "[A-Za-z']{3,}").Cast<Match>().Count((Match x) => have.Contains(x.Value));
	}

	private static string ShowPartsNow(string s, Dictionary<string, string> seen)
	{
		Match match = WhenTailRx.Match(s);
		if (match.Success)
		{
			string text = ShowParts(match.Groups[1].Value, seen);
			string text2 = (match.Groups[2].Success ? (ShowParts(match.Groups[2].Value, seen) + ", ") : "");
			return text + " - " + text2 + DayMonth(Array.IndexOf(MonthsShortEn, match.Groups[3].Value) + 1, int.Parse(match.Groups[4].Value));
		}
		string text3 = ShowNow(s, 0);
		if (s.Length > 2 && s.EndsWith(".") && !s.EndsWith(".."))
		{
			string text4 = s.Substring(0, s.Length - 1);
			string text5 = ShowNow(text4, 0);
			if (text5 != text4)
			{
				text5 = (text5.EndsWith(".") ? text5 : (text5 + "."));
				if (text3 == s || WordsLeft(s, text5) < WordsLeft(s, text3))
				{
					return text5;
				}
			}
		}
		if (text3 != s)
		{
			return text3;
		}
		string[] array = new string[4] { "; ", " - ", ": ", "  " };
		foreach (string text6 in array)
		{
			int num = s.LastIndexOf(text6, StringComparison.Ordinal);
			if (num > 0 && num + text6.Length < s.Length && (!(text6 == "  ") || (!s.Substring(num + 2).TrimStart().StartsWith("->") && !s.Substring(0, num).TrimEnd().EndsWith("->"))))
			{
				string text7 = ShowParts(s.Substring(0, num), seen);
				string text8 = ShowParts(s.Substring(num + text6.Length), seen);
				if (text7 != s.Substring(0, num) || text8 != s.Substring(num + text6.Length))
				{
					return text7 + text6 + text8;
				}
			}
		}
		return s;
	}

	private static void SavedWords()
	{
		T("word.you", "you");
		T("word.him", "him");
		T("word.her", "her");
		T("word.his", "his");
		T("word.he_ll", "he'll");
		T("word.she_ll", "she'll");
		T("word.knives", "knives");
		T("word.blows", "blows");
		T("word.hideout", "hideout");
		T("word.camp", "camp");
		T("word.riding", "riding");
		T("word.running", "running");
		T("word.gave_up", "gave up");
		T("word.ran", "ran");
		T("word.won", "won");
		T("word.lost", "lost");
		T("word.cut", "cut");
		T("word.beaten", "beaten");
		T("word.died", "died");
		T("word.gun", "gun");
		T("word.knife", "knife");
		T("word.blade", "blade");
		T("word.destroyed", "destroyed");
		T("word.made_off_with", "made off with");
		T("word.hogtied", "hogtied");
		T("word.carried_off", "carried off");
		T("word.blood_feud", "blood feud");
		T("word.at_war", "at war");
		T("word.hostile", "hostile");
		T("word.wary", "wary");
		T("word.on_terms", "on terms");
		T("word.friendly", "friendly");
		T("word.he", "he");
		T("word.she", "she");
		T("word.north", "north");
		T("word.north_east", "north-east");
		T("word.east", "east");
		T("word.south_east", "south-east");
		T("word.south", "south");
		T("word.south_west", "south-west");
		T("word.west", "west");
		T("word.north_west", "north-west");
		T("side.left", "left");
		T("side.right", "right");
		T("word.dying_down", "dying down");
		T("word.smouldering", "smouldering");
		T("word.burning", "burning");
		T("word.raging", "raging");
		T("word.at_its_worst", "at its worst");
		T("word.once", "once");
		T("word.fled", "fled");
		T("word.slipped_away", "slipped away");
		T("word.surrendered", "surrendered");
		T("word.taken", "taken");
		T("word.fighting", "fighting");
		T("word.falling_back", "falling back");
		T("word.hanging_back", "hanging back");
		T("mood.angry", "Angry");
		T("mood.afraid", "Afraid");
		T("mood.glad", "Glad");
		T("stat.anger", "anger");
		T("stat.cruelty", "cruelty");
		T("stat.loyalty", "loyalty");
		T("stat.humour", "humour");
		T("stat.bravery", "bravery");
		T("stat.pride", "pride");
		T("stat.greed", "greed");
		T("stat.hate", "hate");
		T("stat.fear", "fear");
		T("stat.nerve", "nerve");
		T("stat.like", "like");
		T("stat.tie", "tie");
		T("stat.camp", "camp");
		T("stat.family", "family");
		T("stat.grudge", "grudge");
		T("word.and", "and");
		T("word.someone", "someone");
		T("word.ambitious", "ambitious");
		T("word.now_wants", "now wants");
		T("word.the_fever", "the fever");
		T("word.childbirth", "childbirth");
		T("word.a_winter_cough", "a winter cough");
		T("word.cholera", "cholera");
		T("word.a_fall_from_a_wagon", "a fall from a wagon");
		T("word.poor", "poor");
		T("word.nothing_to_lose", "nothing to lose");
		T("word.scared", "scared");
		T("word.punch", "punch");
		T("word.antagonize", "antagonize");
		T("word.threatened", "threatened");
		T("word.told_you_nothing", "told you nothing");
		T("word.gun_on_him", "gun on him");
		T("word.shot_near_him", "shot near him");
		T("word.shot", "shot");
		T("word.shot_at", "shot at");
		T("word.fought_back", "fought back");
		T("word.horse_killed", "horse killed");
		T("word.horse_stolen", "horse stolen");
		T("word.wagon_stolen", "wagon stolen");
		T("word.knocked_out", "knocked out");
		T("word.draw_on", "draw on");
		T("word.stick_up", "stick-up");
		T("word.he_ran", "he ran");
		T("word.one_of_his_own", "one of his own");
		T("word.stranger", "stranger");
		T("word.answered_holedup", "told you where the boss is holed up");
		T("word.answered_orders", "told you the outfit's orders");
		T("word.answered_wants", "told you what he's after");
		T("word.answered_bossnature", "told you what his boss is like");
		T("word.answered_threads", "told you what he's mixed up in");
		T("word.answered_catch", "told you when to catch his boss");
		T("word.answered_news", "told you the outfit's news");
		T("word.answered_stores", "told you where the outfit keeps its supplies");
		T("word.answered_past", "told you his past");
		T("word.answered_people", "told you who he knows");
		T("word.answered_bargain", "made a deal");
		T("word.answered_worstgrudge", "told you who hates you most");
	}

	private static (string name, object value)[] SlotArgs(SavedPat p, Match m, int depth, out int placed)
	{
		(string, object)[] array = new(string, object)[p.Slots.Length + 1];
		placed = 0;
		for (int i = 0; i < p.Slots.Length; i++)
		{
			string value = m.Groups[i + 1].Value;
			string text = ((depth < 2 && value.Length > 0) ? ShowPart(value, depth + 1) : value);
			if (text != value)
			{
				placed++;
			}
			array[i] = (p.Slots[i], text);
		}
		return array;
	}

	private static string ShowPart(string v, int depth)
	{
		string key = depth + "\u0001" + v;
		lock (_lock)
		{
			if (_partsVersion != Version)
			{
				_parts.Clear();
				_partsVersion = Version;
			}
			if (_parts.TryGetValue(key, out var value))
			{
				return value;
			}
		}
		string text = ShowNow(v, depth);
		lock (_lock)
		{
			if (_parts.Count > 6000)
			{
				_parts.Clear();
			}
			_parts[key] = text;
			return text;
		}
	}

	private static int EnglishLeft(Match m, (string name, object value)[] args, int slots)
	{
		int num = 0;
		for (int i = 0; i < slots; i++)
		{
			string value = m.Groups[i + 1].Value;
			string text = (args[i].value as string) ?? "";
			if (value.Length == 0 || text.Length == 0)
			{
				continue;
			}
			HashSet<string> hashSet = new HashSet<string>(from Match w in SmallWordRx.Matches(text)
				select w.Value);
			foreach (Match item in SmallWordRx.Matches(value))
			{
				if (hashSet.Contains(item.Value))
				{
					num++;
				}
			}
		}
		return num;
	}

	private static string JoinArticle(string before, string place)
	{
		string text = before + place;
		if (InEnglish || !Contractions.TryGetValue(BaseCode(Code), out (string, string)[] value))
		{
			return text;
		}
		int length = before.Length;
		(string, string)[] array = value;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			for (int j = Math.Max(0, length - item.Length + 1); j < length && j + item.Length <= text.Length; j++)
			{
				if (string.CompareOrdinal(text, j, item, 0, item.Length) == 0 && (j == 0 || !char.IsLetter(text[j - 1])))
				{
					return text.Substring(0, j) + item2 + text.Substring(j + item.Length);
				}
			}
		}
		return text;
	}

	private static string TagLine(string s)
	{
		if (_lines == null || s.Length < 2 || !TagRx.IsMatch(s))
		{
			return null;
		}
		bool flag = s == s.ToUpperInvariant();
		bool flag2 = !flag && s.IndexOf(' ') < 0 && s.Skip(1).Any(char.IsUpper) && s.Any(char.IsLower);
		if (!flag && !flag2)
		{
			return null;
		}
		string text = new string((from c in s.ToLowerInvariant()
			where c >= 'a' && c <= 'z'
			select c).ToArray());
		if (text.Length < 2 || !_savedTags.TryGetValue(text, out var value))
		{
			return null;
		}
		foreach (KeyValuePair<string, string> item in flag ? value.OrderByDescending((KeyValuePair<string, string> c) => c.Value == c.Value.ToUpperInvariant()) : value.OrderBy((KeyValuePair<string, string> c) => c.Value == c.Value.ToUpperInvariant()))
		{
			if (_lines.TryGetValue(item.Key, out var value2))
			{
				string text2 = Resolve(value2, null, null, null);
				if (text2 != null && text2.Length > 0)
				{
					return flag ? Upper(text2) : text2;
				}
			}
		}
		return null;
	}

	private static string ShowNow(string saved, int depth)
	{
		if (saved.Length > 2 && ((saved[0] == '"' && saved[saved.Length - 1] == '"') || (saved[0] == '“' && saved[saved.Length - 1] == '”')))
		{
			string text = saved.Substring(1, saved.Length - 2);
			string text2 = ShowNow(text, depth);
			if (text2 == text && text.EndsWith("."))
			{
				string text3 = text.Substring(0, text.Length - 1);
				string text4 = ShowNow(text3, depth);
				if (text4 != text3)
				{
					text2 = (text4.EndsWith(".") ? text4 : (text4 + "."));
				}
			}
			if (text2 != text)
			{
				return saved[0] + text2 + saved[saved.Length - 1];
			}
		}
		if (_lines != null && StatListRx.IsMatch(saved))
		{
			bool all = true;
			string text5 = Regex.Replace(saved, "[A-Za-z]+", delegate(Match w)
			{
				if (_lines.TryGetValue("stat." + w.Value.ToLowerInvariant(), out var value7))
				{
					string text17 = Resolve(value7, null, null, null);
					if (text17 != null)
					{
						return text17;
					}
				}
				all = false;
				return w.Value;
			});
			if (all && text5 != saved)
			{
				return text5;
			}
		}
		Match match = DateRx.Match(saved);
		if (match.Success)
		{
			int month = Array.IndexOf(MonthsShortEn, match.Groups[1].Value) + 1;
			int day = int.Parse(match.Groups[2].Value);
			if (match.Groups[4].Success)
			{
				return T("date.day_month_time", "{date} {time}", ("date", DayMonth(month, day)), ("time", int.Parse(match.Groups[4].Value).ToString("00") + ":" + match.Groups[5].Value));
			}
			if (!match.Groups[3].Success)
			{
				return DayMonth(month, day);
			}
			return DayMonthYear(month, day, int.Parse(match.Groups[3].Value));
		}
		if (WarNames != null)
		{
			string text6 = WarNames(saved);
			if (text6 != null)
			{
				return text6;
			}
		}
		string text7 = TagLine(saved);
		if (text7 != null)
		{
			return text7;
		}
		Match match2 = WordRx.Match(saved);
		if (match2.Success && _lines != null)
		{
			string[] wordKeys = WordKeys;
			foreach (string text8 in wordKeys)
			{
				if ((!(text8 != "side.") && !(match2.Groups[1].Value == match2.Groups[1].Value.ToLowerInvariant())) || !_lines.TryGetValue(text8 + KeyPart(match2.Groups[1].Value), out var value))
				{
					continue;
				}
				string text9 = Resolve(value, null, null, null);
				if (text9 == null)
				{
					continue;
				}
				string value2 = match2.Groups[1].Value;
				if (value2.Length > 1 && value2 == value2.ToUpperInvariant())
				{
					text9 = Upper(text9);
				}
				else if (value2 == value2.ToLowerInvariant() && text9.Any(char.IsLetter) && text9 == Upper(text9))
				{
					text9 = text9.ToLower(Cult);
					if (Code == "de")
					{
						text9 = text9.Substring(0, 1).ToUpper(Cult) + text9.Substring(1);
					}
				}
				return text9 + match2.Groups[2].Value;
			}
		}
		if (match2.Success)
		{
			string word = match2.Groups[1].Value;
			int num = Array.FindIndex(DaysEn, (string d) => d == word || d.ToUpperInvariant() == word);
			if (num >= 0)
			{
				return Lines("date.days", DaysEn)[num] + match2.Groups[2].Value;
			}
			int num2 = Array.FindIndex(MonthsEn, (string d) => d == word || d.ToUpperInvariant() == word);
			if (num2 >= 0)
			{
				return Lines("date.months", MonthsEn)[num2] + match2.Groups[2].Value;
			}
		}
		List<SavedPat> list = SavedPats();
		SavedPat savedPat = ((depth == 0) ? ExactPat(saved, list) : null);
		for (int k = 0; k < 2; k++)
		{
			IEnumerable<SavedPat> enumerable;
			if (savedPat != null)
			{
				enumerable = new SavedPat[1] { savedPat }.Concat(list);
			}
			else
			{
				IEnumerable<SavedPat> enumerable2 = list;
				enumerable = enumerable2;
			}
			foreach (SavedPat item in enumerable)
			{
				if ((k == 1 && item.AnyCase == null) || saved.IndexOf(item.Chunk, StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				Match match3;
				if (k == 1)
				{
					match3 = item.AnyCase.Match(saved);
				}
				else
				{
					match3 = item.Rx.Match(saved);
					if (!match3.Success && item.Loose != null)
					{
						match3 = item.Loose.Match(saved);
					}
					if (!match3.Success && item.Legacy != null)
					{
						match3 = item.Legacy.Match(saved);
					}
				}
				if (!match3.Success)
				{
					continue;
				}
				int placed;
				(string, object)[] array = SlotArgs(item, match3, depth, out placed);
				if (k == 0 && item.Wide != null && placed < item.Slots.Length)
				{
					Match match4 = item.Wide.Match(saved);
					if (match4.Success && match4.Index == match3.Index)
					{
						int placed2;
						(string, object)[] array2 = SlotArgs(item, match4, depth, out placed2);
						int num3 = EnglishLeft(match3, array, item.Slots.Length);
						int num4 = EnglishLeft(match4, array2, item.Slots.Length);
						if (num4 < num3 || (num4 == num3 && placed2 > placed))
						{
							array = array2;
						}
					}
				}
				array[item.Slots.Length] = ("@f", item.Female);
				if (Pseudo)
				{
					return Fill(Pseudify(item.En), array, null);
				}
				Dictionary<string, JToken> lines = _lines;
				bool flag = item.Key.EndsWith("\u0001f");
				string key = (flag ? item.Key.Substring(0, item.Key.Length - 2) : item.Key);
				if (lines != null && lines.TryGetValue(key, out var value3))
				{
					string text10 = Resolve(value3, item.Female || flag, null, null);
					if (text10 != null)
					{
						return Fill(text10, array, null);
					}
				}
				else
				{
					NoteMissing(key, item.Male);
				}
				return saved;
			}
		}
		if (_lines != null && saved.IndexOf(", ", StringComparison.Ordinal) > 0)
		{
			bool flag2 = saved.StartsWith("(") && saved.EndsWith(")");
			string[] array3 = (flag2 ? saved.Substring(1, saved.Length - 2) : saved).Split(new string[1] { ", " }, StringSplitOptions.None);
			if (array3.Length >= 2 && array3.All((string i) => i.Length > 0 && i.Length <= 48 && i.IndexOfAny(new char[4] { '(', ')', ':', ';' }) < 0))
			{
				bool flag3 = false;
				for (int l = 0; l < array3.Length; l++)
				{
					Match match5 = ListItemRx.Match(array3[l]);
					if (match5.Success)
					{
						string value4 = match5.Groups[2].Value;
						string text11 = ShowNow(value4, Math.Min(depth + 1, 2));
						if (text11 != value4)
						{
							flag3 = true;
							array3[l] = match5.Groups[1].Value + text11 + match5.Groups[3].Value;
						}
					}
				}
				if (flag3)
				{
					return (flag2 ? "(" : "") + string.Join(", ", array3) + (flag2 ? ")" : "");
				}
			}
		}
		if (_lines != null && saved.Length > 2 && saved[0] == '(' && saved[saved.Length - 1] == ')' && saved.IndexOf('(', 1) < 0)
		{
			string text12 = saved.Substring(1, saved.Length - 2);
			string text13 = ShowNow(text12, Math.Min(depth + 1, 2));
			if (text13 != text12)
			{
				return "(" + text13 + ")";
			}
		}
		if (_lines != null)
		{
			Match match6 = PrepRx.Match(saved);
			if (match6.Success)
			{
				string value5 = match6.Groups[2].Value;
				string text14 = ShowNow(value5, Math.Min(depth + 1, 2));
				if (text14 != value5)
				{
					string text15 = match6.Groups[1].Value switch
					{
						"on" => T("story.place.on", "on {place}", ("place", "\u0005")), 
						"at" => T("story.place.at", "at {place}", ("place", "\u0005")), 
						"in" => T("story.place.in", "in {place}", ("place", "\u0005")), 
						"near" => T("story.place.near", "near {place}", ("place", "\u0005")), 
						"outside" => T("story.place.outside", "outside {place}", ("place", "\u0005")), 
						_ => T("story.place.by", "by {place}", ("place", "\u0005")), 
					};
					int num5 = text15.IndexOf('\u0005');
					if (num5 >= 0)
					{
						return JoinArticle(text15.Substring(0, num5), text14) + text15.Substring(num5 + 1);
					}
				}
			}
		}
		if (depth > 0 && _lines != null)
		{
			Match match7 = NameListRx.Match(saved);
			if (match7.Success && _lines.TryGetValue("word.and", out var value6))
			{
				string text16 = Resolve(value6, null, null, null);
				if (text16 != null && text16 != "and")
				{
					return saved.Substring(0, match7.Groups[1].Index) + ((match7.Groups[1].Value == "AND") ? Upper(text16) : text16) + saved.Substring(match7.Groups[1].Index + 3);
				}
			}
		}
		return saved;
	}

	private static void BuildSavedSoon()
	{
		if (_saved != null || Interlocked.Exchange(ref _savedBuilding, 1) == 1)
		{
			return;
		}
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				SavedPats();
			}
			catch
			{
			}
		});
	}

	private static List<SavedPat> SavedPats()
	{
		if (_saved != null)
		{
			return _saved;
		}
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		List<KeyValuePair<string, string>> list2 = new List<KeyValuePair<string, string>>();
		try
		{
			using Stream stream = typeof(Loc).Assembly.GetManifestResourceStream("localization.json");
			if (stream != null)
			{
				using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
				foreach (JProperty item in JObject.Parse(streamReader.ReadToEnd()).Properties())
				{
					if (item.Name.StartsWith("saved.") && item.Value.Type == JTokenType.String)
					{
						list.Add(new KeyValuePair<string, string>(item.Name, (string?)item.Value));
					}
					else if (!item.Name.StartsWith("_") && item.Value.Type == JTokenType.String)
					{
						list2.Add(new KeyValuePair<string, string>(item.Name, (string?)item.Value));
					}
					else if (!item.Name.StartsWith("_") && item.Value is JObject jObject && jObject["m"] != null && jObject["f"] != null)
					{
						list2.Add(new KeyValuePair<string, string>(item.Name, (string?)jObject["m"]));
						list2.Add(new KeyValuePair<string, string>(item.Name + "\u0001f", (string?)jObject["f"]));
					}
				}
			}
		}
		catch
		{
		}
		Dictionary<string, List<KeyValuePair<string, string>>> dictionary = new Dictionary<string, List<KeyValuePair<string, string>>>();
		foreach (KeyValuePair<string, string> item2 in list.Where((KeyValuePair<string, string> kv) => kv.Value.IndexOf('{') < 0 && kv.Value.Length <= 40))
		{
			string text = new string((from c in item2.Value.ToLowerInvariant()
				where c >= 'a' && c <= 'z'
				select c).ToArray());
			if (text.Length >= 2)
			{
				if (!dictionary.TryGetValue(text, out var value))
				{
					value = (dictionary[text] = new List<KeyValuePair<string, string>>());
				}
				value.Add(item2);
			}
		}
		_savedTags = dictionary;
		List<SavedPat> list4 = BuildSaved(list);
		list4.AddRange(from p in BuildSaved(list2)
			where !p.Key.StartsWith("date.") && !p.Key.StartsWith("list.") && !p.Key.StartsWith("side.") && !p.Key.StartsWith("story.") && !p.Key.StartsWith("war.")
			select p);
		lock (_lock)
		{
			return _saved ?? (_saved = list4);
		}
	}

	private static List<SavedPat> BuildSaved(IEnumerable<KeyValuePair<string, string>> patterns)
	{
		List<SavedPat> built = new List<SavedPat>();
		foreach (KeyValuePair<string, string> pattern2 in patterns)
		{
			Add(pattern2.Key, pattern2.Value, pattern2.Value, female: false);
			string text = Pron.Her(pattern2.Value, female: true);
			if (text != pattern2.Value)
			{
				Add(pattern2.Key, text, pattern2.Value, female: true);
			}
		}
		return built.OrderByDescending((SavedPat p) => p.Weight).ToList();
		void Add(string key, string en, string male, bool female)
		{
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder("^");
			if (en.StartsWith("{"))
			{
				stringBuilder.Append("(?!(?-i:at|in|near|outside|on|by|past|above)\\s)");
			}
			bool flag = false;
			bool flag2 = false;
			int num = 0;
			string text2 = "";
			int num2 = 0;
			int num3 = 0;
			foreach (Match item in SlotRx.Matches(en))
			{
				string text3 = en.Substring(num3, item.Index - num3);
				Match match2 = Regex.Match(text3, "(?<=^|\\s)[aA]\\s+$");
				if (list.Count > 0 && text3.Length > 0 && text3.Trim().Length == 0)
				{
					stringBuilder.Length -= num;
					stringBuilder.Append("(.+?)\\s+");
					if (SlotStarts.TryGetValue(item.Groups[1].Value, out var value))
					{
						stringBuilder.Append(value);
						flag = true;
					}
					else
					{
						stringBuilder.Append("\u0002");
						flag2 = true;
					}
				}
				else if (match2.Success)
				{
					stringBuilder.Append(LitRx(text3.Substring(0, match2.Index))).Append("(?<!\\p{L})an?(?!\\p{L})\\s*");
				}
				else
				{
					stringBuilder.Append(LitRx(text3));
				}
				num2 += text3.Trim().Length;
				if (text3.Trim().Length > text2.Length)
				{
					text2 = text3.Trim();
				}
				string text4 = ((list.Count > 0 && text3.Length > 0 && text3.Trim().Length == 0) ? "(.+?)\u0003" : ((item.Groups[1].Value == "gang" || item.Groups[1].Value == "outfit") ? "((?-i:[A-Z]|the\\s|law\\b)[^:;]{0,48}?)" : "(.*?)"));
				stringBuilder.Append(text4);
				num = text4.Length;
				list.Add(item.Groups[1].Value);
				num3 = item.Index + item.Length;
			}
			string text5 = en.Substring(num3);
			stringBuilder.Append(LitRx(text5)).Append('$');
			num2 += text5.Trim().Length;
			if (text5.Trim().Length > text2.Length)
			{
				text2 = text5.Trim();
			}
			if (text2.Length >= 3 || (text2.Length >= 2 && list.Count == 1 && en.StartsWith(text2 + " ")))
			{
				text2 = (from w in Regex.Split(text2, "\\s+")
					orderby w.Length descending
					select w).First();
				string text6 = SlotRx.Replace(en, "");
				bool flag3 = text6.Any(char.IsLetter) && text6 == text6.ToUpperInvariant();
				RegexOptions regexOptions = RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant;
				RegexOptions options = (flag3 ? (RegexOptions.Singleline | RegexOptions.CultureInvariant) : regexOptions);
				string text7 = stringBuilder.ToString();
				string pattern = Strip(text7);
				bool num4 = text7.Contains("\u0003");
				Regex loose = (flag ? new Regex(Strip(NoStarts(text7)), options) : null);
				Regex legacy = (num4 ? new Regex(Strip(NoStarts(text7).Replace("(.+?)\u0003", "(.*?)")), options) : null);
				string text8 = text7.Replace("(.+?)\\s+\u0002", "(.+)\\s+");
				foreach (string item2 in SlotStarts.Values.Distinct())
				{
					text8 = text8.Replace("(.+?)\\s+" + item2, "(.+)\\s+" + item2);
				}
				Regex wide = ((flag2 || flag) ? new Regex(Strip(text8), options) : null);
				Regex anyCase = (flag3 ? new Regex(Strip(NoStarts(text7).Replace("(.+?)\u0003", "(.*?)")), regexOptions) : null);
				built.Add(new SavedPat
				{
					Key = key,
					En = en,
					Male = male,
					Female = female,
					Slots = list.ToArray(),
					Chunk = text2,
					Weight = num2,
					Loose = loose,
					Legacy = legacy,
					Wide = wide,
					AnyCase = anyCase,
					Rx = new Regex(pattern, options)
				});
			}
		}
		static string NoStarts(string x)
		{
			return SlotStarts.Values.Aggregate(x, (string a, string s) => a.Replace(s, ""));
		}
		static string Strip(string x)
		{
			return x.Replace("\u0002", "").Replace("\u0003", "");
		}
	}

	private static string LitRx(string s)
	{
		string esc = Regex.Escape(s.Replace("{{", "{").Replace("}}", "}"));
		return Regex.Replace(esc, "(?:\\\\ |\\s)+", (Match m) => ((m.Index > 0 && char.IsLetterOrDigit(esc[m.Index - 1])) ? "(?![\\p{L}\\p{N}])" : "") + "\\s*" + ((m.Index + m.Length < esc.Length && char.IsLetterOrDigit(esc[m.Index + m.Length])) ? "(?<![\\p{L}\\p{N}])" : ""));
	}

	public static string PickAt(string key, int index, string[] en, params (string name, object value)[] args)
	{
		if (en == null || en.Length == 0)
		{
			return "";
		}
		string text = en[(index % en.Length + en.Length) % en.Length];
		Dictionary<string, JToken> dictionary = (InEnglish ? null : _lines);
		if (dictionary != null && dictionary.TryGetValue(key, out var value) && value is JArray { Count: >0 } jArray)
		{
			JToken v = jArray[(index % jArray.Count + jArray.Count) % jArray.Count];
			bool? female = null;
			long? n = null;
			if (args != null)
			{
				for (int i = 0; i < args.Length; i++)
				{
					(string, object) tuple = args[i];
					long x;
					if (tuple.Item1 == "@f" && tuple.Item2 is bool value2)
					{
						female = value2;
					}
					else if (tuple.Item1 == "@n" && TryLong(tuple.Item2, out x))
					{
						n = x;
					}
				}
			}
			string text2 = Resolve(v, female, n, null);
			if (text2 != null)
			{
				return Fill(text2, args, n);
			}
		}
		else if (dictionary != null)
		{
			NoteMissing(key, JArray.FromObject(en));
		}
		return Fill((Pseudo && !InEnglish) ? Pseudify(text) : text, args, null);
	}

	public static string[] Lines(string key, string[] en)
	{
		Dictionary<string, JToken> lines = _lines;
		if (InEnglish || (lines == null && !Pseudo))
		{
			return en;
		}
		Dictionary<string, string[]> listCache = _listCache;
		lock (_lock)
		{
			if (listCache.TryGetValue(key, out var value) && value.Length == en.Length)
			{
				return value;
			}
		}
		string[] array;
		JToken value2;
		if (Pseudo)
		{
			array = en.Select(Pseudify).ToArray();
		}
		else if (lines.TryGetValue(key, out value2) && value2 is JArray jArray && jArray.Count == en.Length && jArray.All((JToken x) => x.Type == JTokenType.String))
		{
			array = jArray.Select((JToken x) => (string?)x).ToArray();
		}
		else
		{
			if (LogMissing)
			{
				NoteMissing(key, JArray.FromObject(en));
			}
			array = en;
		}
		lock (_lock)
		{
			listCache[key] = array;
			return array;
		}
	}

	public static string LowerEn(string s)
	{
		if (s != null && (Code == "en" || Pseudo || InEnglish))
		{
			return s.ToLowerInvariant();
		}
		return s;
	}

	public static string Upper(string s)
	{
		return s?.ToUpper(Cult);
	}

	private static string Line(string key, string en, (string name, object value)[] args, bool? female, long? n, Random rng)
	{
		if (args != null)
		{
			for (int i = 0; i < args.Length; i++)
			{
				(string, object) tuple = args[i];
				long x;
				if (tuple.Item1 == "@f" && tuple.Item2 is bool value)
				{
					female = value;
				}
				else if (tuple.Item1 == "@n" && TryLong(tuple.Item2, out x))
				{
					n = x;
				}
			}
		}
		string text = null;
		Dictionary<string, JToken> dictionary = (InEnglish ? null : _lines);
		if (dictionary != null && key != null)
		{
			if (dictionary.TryGetValue(key, out var value2))
			{
				text = Resolve(value2, female, n, rng ?? _rng);
			}
			else
			{
				NoteMissing(key, en);
			}
		}
		if (text == null)
		{
			text = ((Pseudo && !InEnglish) ? Pseudify(en) : en);
		}
		return Fill(text ?? "", args, n);
	}

	internal static string Resolve(JToken v, bool? female, long? n, Random rng)
	{
		for (int i = 0; i < 6; i++)
		{
			if (v == null)
			{
				break;
			}
			switch (v.Type)
			{
			case JTokenType.String:
				return (string?)v;
			case JTokenType.Array:
			{
				JArray jArray = (JArray)v;
				if (jArray.Count == 0)
				{
					return null;
				}
				v = jArray[Next(rng, jArray.Count)];
				break;
			}
			case JTokenType.Object:
			{
				JObject jObject = (JObject)v;
				if (jObject["m"] != null || jObject["f"] != null)
				{
					v = (female.GetValueOrDefault() ? jObject["f"] : jObject["m"]) ?? jObject["m"] ?? jObject["f"];
					break;
				}
				string propertyName = (n.HasValue ? PluralOf(Code, n.Value) : "other");
				v = jObject[propertyName] ?? jObject["other"] ?? jObject["many"] ?? jObject.Properties().FirstOrDefault()?.Value;
				break;
			}
			case JTokenType.Null:
				return null;
			default:
				return v.ToString();
			}
		}
		return null;
	}

	internal static string PluralOf(string code, long n)
	{
		long num = Math.Abs(n);
		long num2 = num % 10;
		long num3 = num % 100;
		bool flag = num2 >= 2 && num2 <= 4 && (num3 < 12 || num3 > 14);
		switch (BaseCode(code))
		{
		case "ru":
		case "uk":
		case "be":
			if (num2 != 1 || num3 == 11)
			{
				if (!flag)
				{
					return "many";
				}
				return "few";
			}
			return "one";
		case "pl":
			if (num != 1)
			{
				if (!flag)
				{
					return "many";
				}
				return "few";
			}
			return "one";
		case "cs":
		case "sk":
			switch (num)
			{
			default:
				return "other";
			case 2L:
			case 3L:
			case 4L:
				return "few";
			case 1L:
				return "one";
			}
		case "pt":
		case "fr":
			if (num > 1)
			{
				return "other";
			}
			return "one";
		case "zh":
		case "ja":
		case "ko":
		case "vi":
		case "th":
		case "id":
			return "other";
		default:
			if (num != 1)
			{
				return "other";
			}
			return "one";
		}
	}

	private static string BaseCode(string code)
	{
		int num = (code ?? "").IndexOf('-');
		string text;
		if (num <= 0)
		{
			text = code;
			if (text == null)
			{
				return "";
			}
		}
		else
		{
			text = code.Substring(0, num);
		}
		return text;
	}

	internal static string Fill(string s, (string name, object value)[] args, long? n)
	{
		if (s.IndexOf('{') < 0 && s.IndexOf('}') < 0)
		{
			return s;
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length + 16);
		for (int i = 0; i < s.Length; i++)
		{
			char c = s[i];
			if ((c == '{' || c == '}') && i + 1 < s.Length && s[i + 1] == c)
			{
				stringBuilder.Append(c);
				i++;
				continue;
			}
			if (c != '{')
			{
				stringBuilder.Append(c);
				continue;
			}
			int num = s.IndexOf('}', i + 1);
			if (num < 0)
			{
				stringBuilder.Append(s, i, s.Length - i);
				break;
			}
			string text = s.Substring(i + 1, num - i - 1);
			string name = text;
			string fmt = null;
			int num2 = text.IndexOf(':');
			if (num2 >= 0)
			{
				name = text.Substring(0, num2);
				fmt = text.Substring(num2 + 1);
			}
			if (TryArg(args, name, n, out var val))
			{
				string text2 = Format(val, fmt);
				Elide(stringBuilder, text2);
				stringBuilder.Append(text2);
			}
			else
			{
				stringBuilder.Append(s, i, num - i + 1);
			}
			i = num;
		}
		return stringBuilder.ToString();
	}

	private static void Elide(StringBuilder sb, string next)
	{
		if (string.IsNullOrEmpty(next) || "AEIOUYÀÂÉÈÊËÎÏÔÛÙaeiouyàâéèêëîïôûù".IndexOf(next[0]) < 0 || BaseCode(Code) != "fr" || InEnglish)
		{
			return;
		}
		string[] array = new string[4] { "de ", "que ", "DE ", "QUE " };
		foreach (string text in array)
		{
			int num = sb.Length - text.Length;
			if (num >= 0 && !(sb.ToString(num, text.Length) != text) && (num <= 0 || !char.IsLetter(sb[num - 1])))
			{
				sb.Length -= 2;
				sb.Append('\'');
				break;
			}
		}
	}

	private static bool TryArg((string name, object value)[] args, string name, long? n, out object val)
	{
		if (args != null)
		{
			for (int i = 0; i < args.Length; i++)
			{
				(string, object) tuple = args[i];
				if (tuple.Item1 == name)
				{
					val = tuple.Item2;
					return true;
				}
			}
		}
		if (name == "n" && n.HasValue)
		{
			val = n.Value;
			return true;
		}
		val = null;
		return false;
	}

	private static string Format(object v, string fmt)
	{
		if (v != null)
		{
			if (!(v is string saved))
			{
				if (!(v is IFormattable formattable))
				{
					return v.ToString();
				}
				return formattable.ToString(fmt, Cult);
			}
			return Named(Show(saved));
		}
		return "";
	}

	public static bool IsCjk(char c)
	{
		if ((c < '⺀' || c > '\u9fff') && (c < '豈' || c > '\ufaff') && (c < '︰' || c > '\ufe4f'))
		{
			if (c >= '\uff00')
			{
				return c <= '\uffef';
			}
			return false;
		}
		return true;
	}

	public static string Breakable(string s)
	{
		if (string.IsNullOrEmpty(s) || !s.Any(IsCjk))
		{
			return s;
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length * 2);
		for (int i = 0; i < s.Length; i++)
		{
			char c = s[i];
			stringBuilder.Append(c);
			if (i + 1 >= s.Length)
			{
				break;
			}
			char c2 = s[i + 1];
			if (c != ' ' && c2 != ' ' && (IsCjk(c) || IsCjk(c2)) && "，。、；：！？）」』”’》〉…·,.;:!?)]}".IndexOf(c2) < 0 && "（「『“‘《〈([{".IndexOf(c) < 0)
			{
				stringBuilder.Append(' ');
			}
		}
		return stringBuilder.ToString();
	}

	public static string Joined(string line)
	{
		if (!string.IsNullOrEmpty(line) && line.Any(IsCjk))
		{
			return JoinRx.Replace(line, "");
		}
		return line;
	}

	private static string WholeWordRx(string word)
	{
		if (!word.Any(IsCjk))
		{
			return "(?<![\\p{L}-[\\u2E80-\\u9FFF\\uF900-\\uFAFF]])" + Regex.Escape(word) + "(?![\\p{L}-[\\u2E80-\\u9FFF\\uF900-\\uFAFF]])";
		}
		return Regex.Escape(word);
	}

	public static string ReplaceWord(string s, string word, string with)
	{
		if (!string.IsNullOrEmpty(s) && !string.IsNullOrEmpty(word))
		{
			return Regex.Replace(s, WholeWordRx(word), (with ?? "").Replace("$", "$$"));
		}
		return s;
	}

	public static bool HasWord(string s, string word)
	{
		if (!string.IsNullOrEmpty(s) && !string.IsNullOrEmpty(word))
		{
			return Regex.IsMatch(s, WholeWordRx(word));
		}
		return false;
	}

	private static string Named(string s)
	{
		if (SlotName != null && s != null && (s.StartsWith("The ") || s.EndsWith("'") || s.EndsWith("'s")) && !InEnglish && !(Code == "en"))
		{
			return SlotName(s);
		}
		return s;
	}

	private static bool TryLong(object v, out long x)
	{
		if (!(v is int num))
		{
			if (!(v is long num2))
			{
				if (!(v is short num3))
				{
					if (!(v is uint num4))
					{
						if (!(v is float num5))
						{
							if (v is double num6)
							{
								x = (long)num6;
								return true;
							}
							x = 0L;
							return false;
						}
						x = (long)num5;
						return true;
					}
					x = num4;
					return true;
				}
				x = num3;
				return true;
			}
			x = num2;
			return true;
		}
		x = num;
		return true;
	}

	private static int Next(Random rng, int n)
	{
		lock (_lock)
		{
			return (rng ?? _rng).Next(n);
		}
	}

	internal static string Pseudify(string en)
	{
		if (string.IsNullOrEmpty(en))
		{
			return en;
		}
		StringBuilder stringBuilder = new StringBuilder(en.Length * 2);
		stringBuilder.Append('[');
		int num = 0;
		for (int i = 0; i < en.Length; i++)
		{
			char c = en[i];
			if (c == '{' && i + 1 < en.Length && en[i + 1] != '{')
			{
				int num2 = en.IndexOf('}', i + 1);
				if (num2 > i)
				{
					stringBuilder.Append(en, i, num2 - i + 1);
					i = num2;
					continue;
				}
			}
			int num3 = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".IndexOf(c);
			if (num3 >= 0)
			{
				stringBuilder.Append("ábçdéfghíjkłmñöpqrśtüvwxýżÁBÇDÉFGHÍJKŁMÑÖPQRŚTÜVWXÝŻ"[num3]);
				num++;
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		stringBuilder.Append(' ').Append('~', Math.Max(1, num / 3)).Append(']');
		return stringBuilder.ToString();
	}

	public static string MonthLong(int month1)
	{
		return Lines("date.months", MonthsEn)[Math.Max(1, Math.Min(12, month1)) - 1];
	}

	public static string MonthShort(int month1)
	{
		return Lines("date.months.short", MonthsShortEn)[Math.Max(1, Math.Min(12, month1)) - 1];
	}

	public static string DayName(DayOfWeek d)
	{
		return Lines("date.days", DaysEn)[(int)d];
	}

	public static string DayMonth(int month1, int day)
	{
		return T("date.day_month", "{month} {day}", ("month", MonthShort(month1)), ("monthlong", MonthLong(month1)), ("day", day));
	}

	public static string DayMonthYear(int month1, int day, int year)
	{
		return T("date.day_month_year", "{month} {day}, {year}", ("month", MonthShort(month1)), ("monthlong", MonthLong(month1)), ("day", day), ("year", year));
	}

	public static string MonthYear(int month1, int year)
	{
		return T("date.month_year", "{month} {year}", ("month", MonthShort(month1)), ("monthlong", MonthLong(month1)), ("year", year));
	}

	public static string Clock(int hour, int minute)
	{
		return T("date.time", "{h12}:{mm} {ampm}", ("h12", (hour % 12 == 0) ? 12 : (hour % 12)), ("h24", hour), ("hh", hour.ToString("00")), ("mm", minute.ToString("00")), ("ampm", (hour < 12) ? T("date.am", "AM") : T("date.pm", "PM")));
	}

	public static string GameCode(int lang)
	{
		if (lang < 0 || lang >= GameCodes.Length)
		{
			return null;
		}
		return GameCodes[lang];
	}

	public static string CodeOf(string setting)
	{
		string text = (setting ?? "").Trim();
		if (!Names.TryGetValue(text, out var value))
		{
			return text.ToLowerInvariant().Replace('_', '-');
		}
		return value;
	}

	public static void Folders(params string[] dirs)
	{
		_dirs = dirs.Where((string d) => !string.IsNullOrEmpty(d)).ToArray();
	}

	public static string Select(string setting, int? gameLanguage)
	{
		string text = CodeOf(setting);
		string text3;
		if (text == "auto")
		{
			string text2 = (gameLanguage.HasValue ? GameCode(gameLanguage.Value) : null);
			if (text2 == null || text2 == "en")
			{
				Use("en", null, null);
				if (!gameLanguage.HasValue)
				{
					return "Auto: English till the game's language is read";
				}
				return string.Format("Auto: the game's is {0} ({1}) - English", text2 ?? "?", gameLanguage);
			}
			text = text2;
			text3 = $"Auto: the game's is {text2} ({gameLanguage})";
		}
		else
		{
			text3 = setting ?? "";
		}
		if (text == "en" || text == "pseudo")
		{
			Use(text, null, null);
			return text3 + " - " + ((text == "en") ? "English" : "pseudo (every line accented, bracketed and longer)");
		}
		foreach (string item in new string[3]
		{
			text,
			BaseCode(text),
			(text == "zh-hant") ? "zh" : null
		}.Where((string c) => !string.IsNullOrEmpty(c)).Distinct())
		{
			var (dictionary, name, text4, text5) = LoadFiles(item);
			if (text5 != null)
			{
				Use("en", null, null);
				return text3 + " - localization." + item + ".json can't be read (" + text5 + ") - English";
			}
			if (dictionary != null)
			{
				Use(item, name, dictionary);
				return $"{text3} - {Name}: {dictionary.Count} lines from {text4}";
			}
		}
		Use("en", null, null);
		return text3 + " - no localization." + text + ".json in " + string.Join(" or ", _dirs) + " - English";
	}

	private static void Use(string code, string name, Dictionary<string, JToken> lines)
	{
		Code = code;
		Name = ((code == "en") ? "English" : ((code == "pseudo") ? "Pseudo" : (string.IsNullOrWhiteSpace(name) ? code : name)));
		Culture = ((code == "en" || code == "pseudo") ? CultureInfo.InvariantCulture : CultureOf(code));
		_lines = lines;
		_listCache = new Dictionary<string, string[]>();
		Version++;
		if (code != "en")
		{
			BuildSavedSoon();
		}
		lock (_lock)
		{
			_missing.Clear();
			_missingDirty = false;
		}
	}

	private static CultureInfo CultureOf(string code)
	{
		try
		{
			return CultureInfo.GetCultureInfo(code switch
			{
				"pt" => "pt-BR", 
				"zh" => "zh-CN", 
				"zh-hant" => "zh-TW", 
				_ => code, 
			});
		}
		catch
		{
			return CultureInfo.InvariantCulture;
		}
	}

	private static (Dictionary<string, JToken> lines, string name, string files, string error) LoadFiles(string code)
	{
		Dictionary<string, JToken> dictionary = null;
		string text = null;
		List<string> list = new List<string>();
		string[] dirs = _dirs;
		for (int i = 0; i < dirs.Length; i++)
		{
			string text2 = Path.Combine(dirs[i], "localization." + code + ".json");
			if (!File.Exists(text2))
			{
				continue;
			}
			try
			{
				(Dictionary<string, JToken> lines, string name) tuple = Parse(File.ReadAllText(text2, Encoding.UTF8));
				Dictionary<string, JToken> item = tuple.lines;
				string item2 = tuple.name;
				dictionary = dictionary ?? new Dictionary<string, JToken>();
				foreach (KeyValuePair<string, JToken> item3 in item)
				{
					dictionary[item3.Key] = item3.Value;
				}
				text = item2 ?? text;
				list.Add(text2);
			}
			catch (Exception ex)
			{
				return (lines: null, name: null, files: null, error: text2 + ": " + ex.Message);
			}
		}
		return (lines: dictionary, name: text, files: string.Join(" + ", list), error: null);
	}

	internal static (Dictionary<string, JToken> lines, string name) Parse(string json)
	{
		JObject jObject = JObject.Parse(json, new JsonLoadSettings
		{
			CommentHandling = CommentHandling.Ignore,
			DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Replace
		});
		Dictionary<string, JToken> dictionary = new Dictionary<string, JToken>();
		foreach (JProperty item in jObject.Properties())
		{
			if (!item.Name.StartsWith("_"))
			{
				dictionary[item.Name] = item.Value;
			}
		}
		return (lines: dictionary, name: (string?)jObject["_language"]);
	}

	internal static void UseText(string code, string json)
	{
		var (lines, name) = Parse(json);
		Use(code, name, lines);
	}

	internal static void UseEnglish()
	{
		Use("en", null, null);
	}

	internal static void UsePseudo()
	{
		Use("pseudo", null, null);
	}

	public static List<string> Choices()
	{
		List<string> list = new List<string> { "Auto", "English" };
		string[] dirs = _dirs;
		foreach (string path in dirs)
		{
			try
			{
				if (!Directory.Exists(path))
				{
					continue;
				}
				string[] files = Directory.GetFiles(path, "localization.*.json");
				for (int j = 0; j < files.Length; j++)
				{
					string text = Path.GetFileName(files[j]).Substring("localization.".Length);
					text = text.Substring(0, text.Length - ".json".Length);
					if (!text.Contains(".") && !text.Equals("changes", StringComparison.OrdinalIgnoreCase) && !list.Contains(text, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(text);
					}
				}
			}
			catch
			{
			}
		}
		List<string> collection = list.Skip(1).OrderBy((string c) => NativeName(c), StringComparer.InvariantCultureIgnoreCase).ToList();
		list = new List<string> { "Auto" };
		list.AddRange(collection);
		list.Add("Pseudo");
		return list;
	}

	private static string NativeName(string setting)
	{
		return CodeOf(setting) switch
		{
			"en" => "English", 
			"de" => "Deutsch", 
			"es" => "Español", 
			"fr" => "Français", 
			"it" => "Italiano", 
			"ru" => "Русский", 
			"tr" => "Türkçe", 
			"pt" => "Português (Brasil)", 
			"zh" => "简体中文", 
			_ => setting, 
		};
	}

	public static string WriteMaster(string version)
	{
		string dataDir = DataDir;
		if (dataDir == null)
		{
			return "no data folder";
		}
		using Stream stream = typeof(Loc).Assembly.GetManifestResourceStream("localization.json");
		if (stream == null)
		{
			return "not in the DLL";
		}
		string text;
		using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
		{
			text = streamReader.ReadToEnd();
		}
		string text2 = Path.Combine(dataDir, "localization.json");
		try
		{
			if (File.Exists(text2) && (string?)JObject.Parse(File.ReadAllText(text2, Encoding.UTF8))["_version"] == version)
			{
				return null;
			}
		}
		catch
		{
		}
		Directory.CreateDirectory(dataDir);
		SafeFile.WriteLater(text2, text, keepBak: false, null);
		using (Stream stream2 = typeof(Loc).Assembly.GetManifestResourceStream("localization.changes.json"))
		{
			if (stream2 != null)
			{
				using StreamReader streamReader2 = new StreamReader(stream2, Encoding.UTF8);
				SafeFile.WriteLater(Path.Combine(dataDir, "changes.json"), streamReader2.ReadToEnd(), keepBak: false, null);
			}
		}
		return "written (" + text2 + ")";
	}

	private static void NoteMissing(string key, JToken en)
	{
		if (!LogMissing || key == null)
		{
			return;
		}
		lock (_lock)
		{
			if (!_missing.ContainsKey(key))
			{
				_missing[key] = en;
				_missingDirty = true;
			}
		}
	}

	public static void FlushMissing(bool force = false)
	{
		if (!_missingDirty || DataDir == null || (!force && Environment.TickCount - _missingSavedAt < 60000))
		{
			return;
		}
		string text;
		lock (_lock)
		{
			JObject jObject = new JObject { ["_note"] = "Lines enRAGE showed in English because localization." + Code + ".json doesn't have them yet." };
			foreach (KeyValuePair<string, JToken> item in _missing)
			{
				jObject[item.Key] = item.Value;
			}
			text = jObject.ToString(Formatting.Indented);
			_missingDirty = false;
		}
		_missingSavedAt = Environment.TickCount;
		try
		{
			Directory.CreateDirectory(DataDir);
			SafeFile.WriteLater(Path.Combine(DataDir, "localization." + Code + ".missing.json"), text, keepBak: false, null);
		}
		catch
		{
		}
	}
}

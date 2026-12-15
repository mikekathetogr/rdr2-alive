using System;
using System.Globalization;
using System.Text;

namespace TestBench;

public static class GiveUpCore
{
	public sealed class Reasons
	{
		public bool Found;

		public string Verdict = "";

		public int Pressure = -1;

		public int Required = -1;

		public float Health = -1f;

		public int Allies = -1;

		public float DistM = -1f;

		public int AimedMs = -1;

		public int Fear = int.MinValue;

		public string Gun = "";

		public string WouldGiveUp = "";

		public string CrewWho = "";

		public string FriendsWho = "";

		public string Grit = "";

		public string Raw = "";

		public bool? Close;

		public bool? Hurt;

		public bool? FreshKill;

		public bool? Alone;

		public bool? HeadAim;

		public bool? AimedLong;

		public bool? Afraid;

		public bool Inferred;
	}

	public const string RowId = "giveup";

	public const int ConfirmMs = 1000;

	public const int WatchMs = 90000;

	public static bool Enabled = true;

	public static readonly string[] Points = new string[7] { "close", "hurt", "fresh kill", "alone", "head aim", "gun on him long enough", "afraid" };

	public const float DefaultCloseM = 4f;

	public const float DefaultHurtHealth = 0.65f;

	public const int DefaultAimMs = 7000;

	public const int DefaultFearAt = 60;

	public static string SpawnPending(int n)
	{
		return "Spawned " + n + " " + EnemyWord(n) + " - confirming he is still here (alive check)...";
	}

	public static string SpawnedConfirmed(int n, bool onScreen)
	{
		string text = n + " " + EnemyWord(n);
		if (onScreen)
		{
			return "spawned " + text + ", visible/alive confirmed. Waiting for hands up.";
		}
		return "spawned " + text + ", visible/alive confirmed (off-screen; look for the blip). Waiting for hands up.";
	}

	public static string SpawnedNothing()
	{
		return "spawned nothing - the alive check failed (no living man after spawn).";
	}

	public static string PassText()
	{
		return "surrendered";
	}

	public static string FailText(string reasons)
	{
		string text = (string.IsNullOrWhiteSpace(reasons) ? "No matching Hostage.log line for this ped (pressure reasons unavailable)." : reasons.Trim());
		return "spawned but did NOT surrender. " + text;
	}

	public static string PassLog(int ped)
	{
		return "[GIVEUP] PASS ped=" + ped + " surrendered (Hands Up / Held)";
	}

	public static string FailLog(int ped, string reasons)
	{
		return "[GIVEUP] FAIL ped=" + ped + " spawned but did NOT surrender. " + (reasons ?? "").Trim();
	}

	public static string NothingLog(int ped)
	{
		return "[GIVEUP] FAIL ped=" + ped + " spawned nothing (alive check failed)";
	}

	public static string EnemyWord(int n)
	{
		if (n != 1)
		{
			return "enemies";
		}
		return "enemy";
	}

	public static bool IsSurrendered(bool held, bool bound, bool hogtied)
	{
		return held || bound || hogtied;
	}

	public static string AfterConfirm(bool alive, bool onScreen, int n, bool alreadyConfirmed)
	{
		if (alreadyConfirmed)
		{
			return null;
		}
		if (alive)
		{
			return SpawnedConfirmed(n, onScreen);
		}
		return SpawnedNothing();
	}

	public static bool IsNothingResult(string status)
	{
		return status?.StartsWith("spawned nothing", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	public static Reasons ParseHostageLog(string text, int ped)
	{
		Reasons reasons = new Reasons();
		if (string.IsNullOrEmpty(text) || ped == 0)
		{
			return reasons;
		}
		string value = "ped=" + ped;
		string text2 = null;
		string[] array = SplitLines(text);
		foreach (string text3 in array)
		{
			if (text3.IndexOf(value, StringComparison.Ordinal) >= 0)
			{
				string text4 = text3.ToLowerInvariant();
				if (text4.IndexOf("[crewhostage]", StringComparison.Ordinal) >= 0 || text4.IndexOf("[crewholdup]", StringComparison.Ordinal) >= 0 || text4.IndexOf("holdup: start", StringComparison.Ordinal) >= 0 || text4.IndexOf("won't give up", StringComparison.Ordinal) >= 0 || text4.IndexOf("pressure=", StringComparison.Ordinal) >= 0 || text4.IndexOf("pressure ", StringComparison.Ordinal) >= 0)
				{
					text2 = text3;
				}
			}
		}
		if (text2 == null)
		{
			return reasons;
		}
		reasons.Found = true;
		reasons.Raw = TrimLogPrefix(text2);
		FillFromLine(reasons, text2);
		InferPoints(reasons);
		return reasons;
	}

	public static string FormatReasons(Reasons r)
	{
		if (r == null || !r.Found)
		{
			return "No matching Hostage.log line for this ped (pressure reasons unavailable).";
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (r.Pressure >= 0 && r.Required >= 0)
		{
			stringBuilder.Append("pressure ").Append(r.Pressure).Append("/")
				.Append(r.Required)
				.Append(". ");
		}
		else if (r.Pressure >= 0)
		{
			stringBuilder.Append("pressure ").Append(r.Pressure).Append(". ");
		}
		stringBuilder.Append("Points");
		if (r.Inferred)
		{
			stringBuilder.Append(" (inferred from log facts using Hostage defaults; the log did not name each point)");
		}
		stringBuilder.Append(": ");
		stringBuilder.Append(PointBit("close", r.Close)).Append(", ");
		stringBuilder.Append(PointBit("hurt", r.Hurt)).Append(", ");
		stringBuilder.Append(PointBit("fresh kill", r.FreshKill)).Append(", ");
		stringBuilder.Append(PointBit("alone", r.Alone)).Append(", ");
		stringBuilder.Append(PointBit("head aim", r.HeadAim)).Append(", ");
		stringBuilder.Append(PointBit("gun on him long enough", r.AimedLong)).Append(", ");
		stringBuilder.Append(PointBit("afraid", r.Afraid)).Append(". ");
		if (r.Health >= 0f)
		{
			stringBuilder.Append("health ").Append(r.Health.ToString("0.00", CultureInfo.InvariantCulture)).Append(", ");
		}
		if (r.Allies >= 0)
		{
			stringBuilder.Append("allies ").Append(r.Allies).Append(", ");
		}
		if (r.Gun.Length > 0)
		{
			stringBuilder.Append("gun ").Append(r.Gun).Append(", ");
		}
		if (r.DistM >= 0f)
		{
			stringBuilder.Append("your man ").Append(r.DistM.ToString("0.0", CultureInfo.InvariantCulture)).Append(" m");
		}
		if (r.AimedMs >= 0)
		{
			stringBuilder.Append(" for ").Append(r.AimedMs / 1000).Append(" s");
		}
		if (r.DistM >= 0f || r.AimedMs >= 0)
		{
			stringBuilder.Append(". ");
		}
		if (r.Fear != int.MinValue)
		{
			stringBuilder.Append("fear ").Append(r.Fear).Append(". ");
		}
		if (r.WouldGiveUp.Length > 0)
		{
			stringBuilder.Append("would give up to you ").Append(r.WouldGiveUp).Append(". ");
		}
		if (r.Grit.Length > 0)
		{
			stringBuilder.Append("[GRIT] ").Append(r.Grit).Append(". ");
		}
		if (r.Verdict.Length > 0)
		{
			stringBuilder.Append("Holds out: ").Append(r.Verdict).Append(". ");
		}
		string value = WhoLine(r);
		stringBuilder.Append("Who counted as crew/friends: ").Append(value).Append(".");
		return stringBuilder.ToString().Trim();
	}

	private static string WhoLine(Reasons r)
	{
		bool flag = !string.IsNullOrWhiteSpace(r.CrewWho);
		bool flag2 = !string.IsNullOrWhiteSpace(r.FriendsWho);
		if (flag && flag2)
		{
			return "crew " + r.CrewWho + "; friends " + r.FriendsWho;
		}
		if (flag)
		{
			return "crew " + r.CrewWho;
		}
		if (flag2)
		{
			return "friends " + r.FriendsWho;
		}
		if (r.Allies > 0)
		{
			return "not listed in the Hostage log (allies " + r.Allies + ")";
		}
		if (r.Allies == 0)
		{
			return "not listed in the Hostage log (allies 0, alone)";
		}
		return "not listed in the Hostage log";
	}

	private static string PointBit(string name, bool? v)
	{
		if (v.GetValueOrDefault())
		{
			return name + "=true";
		}
		if (v == false)
		{
			return name + "=false";
		}
		return name + "=not listed";
	}

	private static void FillFromLine(Reasons r, string line)
	{
		int num = AfterInt(line, "pressure=");
		if (num < 0)
		{
			num = AfterInt(line, "pressure ");
		}
		if (num >= 0)
		{
			r.Pressure = num;
		}
		int num2 = IndexAfterNumber(line, "pressure");
		if (num2 >= 0 && num2 < line.Length && line[num2] == '/')
		{
			int num3 = ParseIntAt(line, num2 + 1);
			if (num3 >= 0)
			{
				r.Required = num3;
			}
		}
		r.Health = AfterFloat(line, "health=");
		if (r.Health < 0f)
		{
			r.Health = AfterFloat(line, "health ");
		}
		int num4 = AfterInt(line, "allies=");
		if (num4 < 0)
		{
			num4 = AfterInt(line, "allies ");
		}
		if (num4 >= 0)
		{
			r.Allies = num4;
		}
		r.DistM = AfterFloat(line, "your man ");
		if (r.DistM < 0f)
		{
			r.DistM = AfterFloat(line, "dist=");
		}
		if (r.DistM < 0f)
		{
			r.DistM = AfterFloat(line, "dist ");
		}
		int num5 = AfterInt(line, " for ");
		if (num5 >= 0 && line.ToLowerInvariant().IndexOf(" for " + num5, StringComparison.Ordinal) >= 0 && (line.IndexOf(" s", StringComparison.Ordinal) >= 0 || line.IndexOf("s,", StringComparison.Ordinal) >= 0))
		{
			r.AimedMs = num5 * 1000;
		}
		int num6 = AfterInt(line, "aimedMs=");
		if (num6 < 0)
		{
			num6 = AfterInt(line, "AimedMs=");
		}
		if (num6 >= 0)
		{
			r.AimedMs = num6;
		}
		int num7 = AfterSignedInt(line, "fear=");
		if (num7 == int.MinValue)
		{
			num7 = AfterSignedInt(line, "fear ");
		}
		if (num7 != int.MinValue)
		{
			r.Fear = num7;
		}
		r.FreshKill = AfterBool(line, "freshKill=");
		r.HeadAim = AfterBool(line, "head=");
		if (!r.HeadAim.HasValue)
		{
			r.HeadAim = AfterBool(line, "headAim=");
		}
		r.CrewWho = AfterToken(line, "crew=") ?? AfterToken(line, "to crew ped=");
		if (r.CrewWho != null)
		{
			r.CrewWho.StartsWith("ped=", StringComparison.Ordinal);
		}
		string text = ExtractToCrew(line);
		if (!string.IsNullOrEmpty(text))
		{
			r.CrewWho = text;
		}
		r.FriendsWho = AfterToken(line, "friends=") ?? AfterToken(line, "allies named=") ?? AfterToken(line, "friends named=");
		int num8 = IndexOfCI(line, "gun ");
		if (num8 >= 0)
		{
			string text2 = line.Substring(num8 + 4).TrimStart();
			int num9 = IndexOfAny(text2, ",;");
			r.Gun = ((num9 >= 0) ? text2.Substring(0, num9) : text2).Trim();
			if (r.Gun.Length > 40)
			{
				r.Gun = r.Gun.Substring(0, 40);
			}
		}
		int num10 = IndexOfCI(line, "would give up to you ");
		if (num10 >= 0)
		{
			string text3 = line.Substring(num10 + "would give up to you ".Length).TrimStart();
			int num11 = IndexOfAny(text3, ",;");
			r.WouldGiveUp = ((num11 >= 0) ? text3.Substring(0, num11) : text3).Trim();
		}
		int num12 = IndexOfCI(line, "[GRIT]");
		if (num12 >= 0)
		{
			string text4 = line.Substring(num12 + 6).TrimStart();
			int num13 = text4.IndexOf(')');
			r.Grit = ((num13 >= 0) ? text4.Substring(0, num13) : text4).Trim();
		}
		r.Verdict = ExtractVerdict(line);
		ParseExplicitPoints(r, line);
	}

	private static void ParseExplicitPoints(Reasons r, string l)
	{
		string text = l.ToLowerInvariant();
		bool flag = false;
		flag |= ApplyExplicit(ref r.Close, text, "close=");
		flag |= ApplyExplicit(ref r.Hurt, text, "hurt=");
		flag |= ApplyExplicit(ref r.FreshKill, text, "fresh kill=");
		flag |= ApplyExplicit(ref r.FreshKill, text, "freshkill=");
		flag |= ApplyExplicit(ref r.Alone, text, "alone=");
		flag |= ApplyExplicit(ref r.HeadAim, text, "head aim=");
		flag |= ApplyExplicit(ref r.AimedLong, text, "gun on him long enough=");
		flag |= ApplyExplicit(ref r.AimedLong, text, "aimedlong=");
		flag |= ApplyExplicit(ref r.Afraid, text, "afraid=");
		int num = text.IndexOf("points:", StringComparison.Ordinal);
		if (num >= 0)
		{
			string text2 = text.Substring(num + 7);
			int num2 = IndexOfAny(text2, ".;");
			if (num2 >= 0)
			{
				text2 = text2.Substring(0, num2);
			}
			SetFromList(r, text2);
			flag = true;
		}
		if (flag)
		{
			r.Inferred = false;
		}
	}

	private static bool ApplyExplicit(ref bool? slot, string low, string key)
	{
		int num = low.IndexOf(key, StringComparison.Ordinal);
		if (num < 0)
		{
			return false;
		}
		string text = low.Substring(num + key.Length).TrimStart();
		if (text.StartsWith("true") || text.StartsWith("yes") || text.StartsWith("1"))
		{
			slot = true;
			return true;
		}
		if (text.StartsWith("false") || text.StartsWith("no") || text.StartsWith("0"))
		{
			slot = false;
			return true;
		}
		return false;
	}

	private static void SetFromList(Reasons r, string list)
	{
		if (list.IndexOf("close", StringComparison.Ordinal) >= 0)
		{
			r.Close = true;
		}
		if (list.IndexOf("hurt", StringComparison.Ordinal) >= 0)
		{
			r.Hurt = true;
		}
		if (list.IndexOf("fresh", StringComparison.Ordinal) >= 0)
		{
			r.FreshKill = true;
		}
		if (list.IndexOf("alone", StringComparison.Ordinal) >= 0)
		{
			r.Alone = true;
		}
		if (list.IndexOf("head", StringComparison.Ordinal) >= 0)
		{
			r.HeadAim = true;
		}
		if (list.IndexOf("gun on him", StringComparison.Ordinal) >= 0 || list.IndexOf("aimed", StringComparison.Ordinal) >= 0)
		{
			r.AimedLong = true;
		}
		if (list.IndexOf("afraid", StringComparison.Ordinal) >= 0 || list.IndexOf("fear", StringComparison.Ordinal) >= 0)
		{
			r.Afraid = true;
		}
	}

	private static void InferPoints(Reasons r)
	{
		bool flag = r.Close.HasValue || r.Hurt.HasValue || r.FreshKill.HasValue || r.Alone.HasValue || r.HeadAim.HasValue || r.AimedLong.HasValue || r.Afraid.HasValue;
		bool flag2 = false;
		if (!r.Close.HasValue && r.DistM >= 0f)
		{
			r.Close = r.DistM <= 4f;
			flag2 = true;
		}
		if (!r.Hurt.HasValue && r.Health >= 0f)
		{
			r.Hurt = r.Health <= 0.65f;
			flag2 = true;
		}
		if (!r.Alone.HasValue && r.Allies >= 0)
		{
			r.Alone = r.Allies <= 0;
			flag2 = true;
		}
		if (!r.AimedLong.HasValue && r.AimedMs >= 0)
		{
			r.AimedLong = r.AimedMs >= 7000;
			flag2 = true;
		}
		if (!r.Afraid.HasValue && r.Fear != int.MinValue)
		{
			r.Afraid = r.Fear >= 60;
			flag2 = true;
		}
		if (flag2 && !flag)
		{
			r.Inferred = true;
		}
		else if (flag2)
		{
			r.Inferred = true;
		}
	}

	private static string ExtractVerdict(string l)
	{
		int num = IndexOfCI(l, "holds out:");
		if (num >= 0)
		{
			string text = l.Substring(num + "holds out:".Length).TrimStart();
			int num2 = text.IndexOf(" (", StringComparison.Ordinal);
			if (num2 < 0)
			{
				num2 = text.IndexOf('(');
			}
			return ((num2 >= 0) ? text.Substring(0, num2) : text).Trim().TrimEnd('.');
		}
		int num3 = IndexOfCI(l, "won't give up");
		if (num3 >= 0)
		{
			string text2 = l.Substring(num3);
			int num4 = text2.IndexOf(" (");
			if (num4 < 0)
			{
				num4 = text2.IndexOf(" ->");
			}
			if (num4 >= 0)
			{
				text2 = text2.Substring(0, num4);
			}
			return text2.Trim().TrimEnd('.');
		}
		if (IndexOfCI(l, "SURRENDER") >= 0)
		{
			return "SURRENDER";
		}
		return "";
	}

	private static string ExtractToCrew(string l)
	{
		int num = IndexOfCI(l, "to crew ped=");
		if (num < 0)
		{
			return null;
		}
		string text = l.Substring(num + "to crew ped=".Length);
		int num2 = text.IndexOf(':');
		if (num2 < 0)
		{
			num2 = text.IndexOf(',');
		}
		string text2 = ((num2 >= 0) ? text.Substring(0, num2) : text).Trim();
		if (text2.Length != 0)
		{
			return text2;
		}
		return null;
	}

	private static string TrimLogPrefix(string line)
	{
		int num = line.IndexOf("] ", StringComparison.Ordinal);
		if (num > 0 && num < 40)
		{
			return line.Substring(num + 2).Trim();
		}
		return line.Trim();
	}

	private static string[] SplitLines(string text)
	{
		if (text == null)
		{
			return Array.Empty<string>();
		}
		return text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
	}

	private static int IndexOfCI(string s, string n)
	{
		return s.IndexOf(n, StringComparison.OrdinalIgnoreCase);
	}

	private static int IndexOfAny(string s, string chars)
	{
		int num = -1;
		foreach (char value in chars)
		{
			int num2 = s.IndexOf(value);
			if (num2 >= 0 && (num < 0 || num2 < num))
			{
				num = num2;
			}
		}
		return num;
	}

	private static int AfterInt(string s, string key)
	{
		int num = IndexOfCI(s, key);
		if (num < 0)
		{
			return -1;
		}
		return ParseIntAt(s, num + key.Length);
	}

	private static int AfterSignedInt(string s, string key)
	{
		int num = IndexOfCI(s, key);
		if (num < 0)
		{
			return int.MinValue;
		}
		return ParseSignedIntAt(s, num + key.Length);
	}

	private static float AfterFloat(string s, string key)
	{
		int num = IndexOfCI(s, key);
		if (num < 0)
		{
			return -1f;
		}
		return ParseFloatAt(s, num + key.Length);
	}

	private static bool? AfterBool(string s, string key)
	{
		int num = IndexOfCI(s, key);
		if (num < 0)
		{
			return null;
		}
		string text = s.Substring(num + key.Length).TrimStart();
		if (text.StartsWith("True", StringComparison.OrdinalIgnoreCase) || text.StartsWith("yes", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (text.StartsWith("False", StringComparison.OrdinalIgnoreCase) || text.StartsWith("no", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return null;
	}

	private static string AfterToken(string s, string key)
	{
		int num = IndexOfCI(s, key);
		if (num < 0)
		{
			return null;
		}
		string text = s.Substring(num + key.Length).TrimStart();
		if (text.Length == 0)
		{
			return null;
		}
		int num2 = IndexOfAny(text, ",;");
		string text2 = ((num2 >= 0) ? text.Substring(0, num2) : text).Trim();
		if (text2.StartsWith("(") && text2.EndsWith(")"))
		{
			text2 = text2.Substring(1, text2.Length - 2).Trim();
		}
		while (text2.Length > 0 && (text2[text2.Length - 1] == ')' || text2[text2.Length - 1] == '.' || text2[text2.Length - 1] == ']'))
		{
			text2 = text2.Substring(0, text2.Length - 1).Trim();
		}
		if (text2.Length != 0)
		{
			return text2;
		}
		return null;
	}

	private static int ParseIntAt(string s, int i)
	{
		while (i < s.Length && (s[i] == ' ' || s[i] == '\t'))
		{
			i++;
		}
		int num = 0;
		int num2 = 0;
		while (i < s.Length && s[i] >= '0' && s[i] <= '9')
		{
			num = num * 10 + (s[i] - 48);
			i++;
			num2++;
		}
		if (num2 <= 0)
		{
			return -1;
		}
		return num;
	}

	private static int ParseSignedIntAt(string s, int i)
	{
		while (i < s.Length && (s[i] == ' ' || s[i] == '\t'))
		{
			i++;
		}
		int num = 1;
		if (i < s.Length && s[i] == '-')
		{
			num = -1;
			i++;
		}
		else if (i < s.Length && s[i] == '+')
		{
			i++;
		}
		int num2 = 0;
		int num3 = 0;
		while (i < s.Length && s[i] >= '0' && s[i] <= '9')
		{
			num2 = num2 * 10 + (s[i] - 48);
			i++;
			num3++;
		}
		if (num3 <= 0)
		{
			return int.MinValue;
		}
		return num * num2;
	}

	private static float ParseFloatAt(string s, int i)
	{
		while (i < s.Length && (s[i] == ' ' || s[i] == '\t'))
		{
			i++;
		}
		int num = i;
		if (i < s.Length && (s[i] == '-' || s[i] == '+'))
		{
			i++;
		}
		bool flag = false;
		while (i < s.Length)
		{
			char c = s[i];
			if (c >= '0' && c <= '9')
			{
				i++;
				continue;
			}
			if ((c != '.' && c != ',') || flag)
			{
				break;
			}
			flag = true;
			i++;
		}
		if (i == num || (i == num + 1 && (s[num] == '-' || s[num] == '+' || s[num] == '.' || s[num] == ',')))
		{
			return -1f;
		}
		if (float.TryParse(s.Substring(num, i - num).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return -1f;
	}

	private static int IndexAfterNumber(string s, string key)
	{
		int num = IndexOfCI(s, key);
		if (num < 0)
		{
			return -1;
		}
		for (num += key.Length; num < s.Length && (s[num] == ' ' || s[num] == '=' || s[num] == '\t'); num++)
		{
		}
		for (; num < s.Length && s[num] >= '0' && s[num] <= '9'; num++)
		{
		}
		return num;
	}
}

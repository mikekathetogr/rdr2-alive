using System.Text;

namespace OutfitMod;

internal static class JoinCrew
{
	public static string Context(string nem, string acq, string name, string temper, string faction, string town, string score, string need, string why, string path = "nemesis-talk")
	{
		StringBuilder stringBuilder = new StringBuilder();
		Kv(stringBuilder, "nem", nem);
		Kv(stringBuilder, "acq", acq);
		Kv(stringBuilder, "name", name);
		Kv(stringBuilder, "temper", temper);
		Kv(stringBuilder, "faction", faction);
		Kv(stringBuilder, "town", town);
		Kv(stringBuilder, "score", score);
		Kv(stringBuilder, "need", need);
		Kv(stringBuilder, "why", why);
		Kv(stringBuilder, "path", path);
		return stringBuilder.ToString();
	}

	private static void Kv(StringBuilder sb, string k, string val)
	{
		if (!string.IsNullOrEmpty(val))
		{
			if (sb.Length > 0)
			{
				sb.Append(';');
			}
			sb.Append(k).Append('=').Append(val.Replace(';', ',').Replace('=', ':').Replace('\n', ' ')
				.Replace('\r', ' '));
		}
	}

	public static JoinCtx Parse(string ctx)
	{
		JoinCtx c = new JoinCtx();
		if (string.IsNullOrEmpty(ctx))
		{
			return c;
		}
		string[] array = ctx.Split(';');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq > 0)
			{
				string i = part.Substring(0, eq).Trim();
				string v = part.Substring(eq + 1);
				switch (i)
				{
				case "nem":
					c.Nem = v;
					break;
				case "acq":
					c.Acq = v;
					break;
				case "name":
					c.Name = v;
					break;
				case "temper":
					c.Temper = v;
					break;
				case "faction":
					c.Faction = v;
					break;
				case "town":
					c.Town = v;
					break;
				case "score":
					c.Score = v;
					break;
				case "need":
					c.Need = v;
					break;
				case "why":
					c.Why = v;
					break;
				case "path":
					c.Path = v;
					break;
				}
			}
		}
		return c;
	}

	public static string Reply(string kind, string msg)
	{
		return Kind(kind) + "|" + msg;
	}

	public static string Kind(string reply)
	{
		if (string.IsNullOrEmpty(reply))
		{
			return "no";
		}
		int bar = reply.IndexOf('|');
		string i = ((bar < 0) ? reply : reply.Substring(0, bar)).Trim().ToLowerInvariant();
		switch (i)
		{
		case "ok":
		case "camp":
		case "no":
			return i;
		default:
			return "no";
		}
	}

	public static string Message(string reply)
	{
		if (string.IsNullOrEmpty(reply))
		{
			return "";
		}
		int bar = reply.IndexOf('|');
		if (bar >= 0)
		{
			return reply.Substring(bar + 1);
		}
		return reply;
	}

	public static string Decide(bool exists, bool alive, bool already, bool story, bool posseFull, bool downed, string name)
	{
		string who = (string.IsNullOrEmpty(name) ? "He" : name);
		if (!exists)
		{
			return Reply("no", "He's gone.");
		}
		if (!alive)
		{
			return Reply("no", who + " is dead.");
		}
		if (story)
		{
			return Reply("no", who + " is a story character.");
		}
		if (already)
		{
			return Reply("no", who + " already rides with you.");
		}
		if (downed)
		{
			return Reply("camp", who + " is with you. He'll come to camp once he's patched up.");
		}
		if (posseFull)
		{
			return Reply("camp", who + " is with you. Your posse is full, so he heads for camp.");
		}
		return Reply("ok", who + " rides with you now.");
	}

	public static string TemperOf(JoinCtx c)
	{
		if (!string.IsNullOrEmpty(c?.Temper))
		{
			return c.Temper.Trim().ToLowerInvariant();
		}
		return null;
	}
}

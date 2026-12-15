using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NemesisSystem;

// 1.0.3.0 (Mike 12 Dec 21:05: "i never check the world tab because its too much hassle. i should be able to see it from
// the f2 tabs"): publishes NemesisMod.v1.World (Func<int, string>) so Outfit can show the World page as an F2 tab.
// Result: lines separated by '\n'. "WAR|<where>|<gang a>|<gang b>" for each war now, then
// "EV|<when>|<kind>|<title>|<place>|<first line>" for the newest <n> events the World tab shows under "All".
// Read only; nothing changes in Nemesis. Kill switch: none needed (Outfit.ini WorldTabInF2=false hides the tab).
internal static class P4WorldBus
{
	private static bool _up;

	private static NemesisMod _mod;

	internal static void Tick(NemesisMod mod)
	{
		if (_up)
		{
			return;
		}
		_mod = mod;
		try
		{
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.World", new Func<int, string>(Read));
			_up = true;
			P4Log.Line("[WORLDBUS] bus published: NemesisMod.v1.World (WAR|where|a|b, EV|when|kind|title|place|line)");
		}
		catch (Exception ex)
		{
			P4Log.Err("worldbus publish", ex);
		}
	}

	internal static void Down()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.World", null);
		}
		catch
		{
		}
		_up = false;
	}

	private static string Clean(string s)
	{
		return (s ?? "").Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ').Trim();
	}

	private static string Read(int n)
	{
		try
		{
			NemesisMod mod = _mod;
			if (mod == null)
			{
				return "";
			}
			StringBuilder sb = new StringBuilder();
			foreach (var w in mod.WarsNow())
			{
				sb.Append("WAR|").Append(Clean(w.where)).Append('|').Append(Clean(w.a?.Name)).Append('|').Append(Clean(w.b?.Name)).Append('\n');
			}
			List<WorldEvent> list = mod.ChronicleFor(0);
			foreach (WorldEvent e in list.Take(Math.Max(1, Math.Min(60, n))))
			{
				string first = (e.Lines != null && e.Lines.Count > 0) ? e.Lines[0] : "";
				sb.Append("EV|").Append(Clean(e.When)).Append('|').Append(Clean(e.Kind)).Append('|').Append(Clean(e.Title)).Append('|').Append(Clean(e.Place)).Append('|').Append(Clean(first)).Append('\n');
			}
			return sb.ToString();
		}
		catch (Exception ex)
		{
			P4Log.Err("worldbus read", ex);
			return "";
		}
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OutfitMod;

internal static class PostCmd
{
	public static bool ParseArg(string arg, out string id, out int index)
	{
		id = null;
		index = -1;
		if (string.IsNullOrEmpty(arg))
		{
			return false;
		}
		int bar = arg.IndexOf('|');
		if (bar <= 0 || bar >= arg.Length - 1)
		{
			return false;
		}
		id = arg.Substring(0, bar);
		return int.TryParse(arg.Substring(bar + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out index);
	}

	public static string Arg(string manId, int destIndex)
	{
		return manId + "|" + destIndex.ToString(CultureInfo.InvariantCulture);
	}

	public static string DestLine(string label, string km)
	{
		return "D|" + Clean(label) + "|" + Clean(km ?? "");
	}

	public static string FormatKm(float meters)
	{
		return (Math.Max(0f, meters) / 1000f).ToString("0.0", CultureInfo.InvariantCulture);
	}

	public static string Lines(IEnumerable<(string label, string km)> dests)
	{
		if (dests == null)
		{
			return "";
		}
		StringBuilder sb = new StringBuilder();
		foreach (var d in dests)
		{
			if (!string.IsNullOrEmpty(d.label))
			{
				if (sb.Length > 0)
				{
					sb.Append('\n');
				}
				sb.Append(DestLine(d.label, d.km));
			}
		}
		return sb.ToString();
	}

	public static string Block(bool enabled, string state, bool hasModel)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!hasModel)
		{
			return "gone";
		}
		if (string.IsNullOrEmpty(state))
		{
			return "not now";
		}
		switch (state)
		{
		case "dead":
			return "dead";
		case "held":
			return "held";
		case "coming":
			return "coming";
		case "enroute":
			return "enroute";
		case "recovering":
			return "recovering";
		case "home":
		case "posted":
		case "posse":
			return null;
		default:
			return "not now";
		}
	}

	public static string Refuse(string code, string name, string heldBy, string postPlace)
	{
		string who = (string.IsNullOrEmpty(name) ? "He" : name);
		return code switch
		{
			"off" => "Post up isn't on.", 
			"gone" => "He's gone.", 
			"dead" => who + " is dead.", 
			"held" => who + " is held by the " + (heldBy ?? "rival gang") + ". Go get him.", 
			"coming" => who + " is already on his way.", 
			"enroute" => who + " is riding to his post at " + (postPlace ?? "a new spot") + ".", 
			"recovering" => who + " is still recovering at camp.", 
			_ => who + " can't post up right now.", 
		};
	}

	private static string Clean(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');
		}
		return "";
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class Letters07415
{
	public sealed class Place
	{
		public string Name;

		public float X;

		public float Y;

		public float Z;

		public Place(string n, float x, float y, float z)
		{
			Name = n;
			X = x;
			Y = y;
			Z = z;
		}
	}

	public static bool Keep = true;

	public static bool Trackers = true;

	public const int Max = 20;

	public static readonly Place[] HeatPlaces = new Place[7]
	{
		new Place("Emerald Ranch", 1432f, 318f, 89f),
		new Place("Flatneck Station", -305f, -352f, 88f),
		new Place("the Valentine stockyards", -225.97f, 642.59f, 113.21f),
		new Place("Dewberry Creek", 807.8f, -360.3f, 0f),
		new Place("Six Point Cabin road", -43.4f, 1230.9f, 172.7f),
		new Place("the Heartland oil fields", 515f, 645f, 115f),
		new Place("Cumberland Forest", 645.5f, 1298.7f, 197.1f)
	};

	public static Place PlaceIn(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		Place best = null;
		int at = int.MaxValue;
		Place[] heatPlaces = HeatPlaces;
		foreach (Place p in heatPlaces)
		{
			int i = text.IndexOf(p.Name, StringComparison.OrdinalIgnoreCase);
			if (i >= 0 && i < at)
			{
				at = i;
				best = p;
			}
		}
		return best;
	}

	public static bool FromLetter(bool known, string toldAbout)
	{
		if (known && !string.IsNullOrEmpty(toldAbout))
		{
			return toldAbout.IndexOf("letter", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public static bool HasPlace(float x, float y)
	{
		if ((x != 0f || y != 0f) && !float.IsNaN(x))
		{
			return !float.IsNaN(y);
		}
		return false;
	}

	public static string PlanText(string gang, string title, string place, string when)
	{
		string g = (string.IsNullOrEmpty(gang) ? "a gang" : ("the " + gang));
		string t = (string.IsNullOrEmpty(title) ? "pull a job" : title.Trim().TrimEnd('.'));
		return "A letter: " + g + " mean to " + t + (string.IsNullOrEmpty(place) ? "" : (" at " + place)) + (string.IsNullOrEmpty(when) ? "" : (" - " + when)) + ".";
	}

	public static string WireText(string from, string text)
	{
		return "A wire" + (string.IsNullOrEmpty(from) ? "" : (" from " + from)) + ": " + (text ?? "").Trim();
	}

	public static string MissedLine(string kind, string gang, string title, string place)
	{
		string head = "Your " + KindWord(kind).ToLowerInvariant() + "'s job came and went without you";
		string what = (string.IsNullOrEmpty(title) ? null : title.Trim().TrimEnd('.'));
		if (what == null && string.IsNullOrEmpty(place))
		{
			return head + ".";
		}
		return head + ": " + (string.IsNullOrEmpty(gang) ? "they" : ("the " + gang)) + " meant to " + (what ?? "move") + (string.IsNullOrEmpty(place) ? "" : (" at " + place)) + ".";
	}

	public static bool ParseHeat(string line, out string id, out string kind, out string state, out string text)
	{
		id = (kind = (state = (text = null)));
		if (string.IsNullOrWhiteSpace(line))
		{
			return false;
		}
		string s = line.Trim();
		int sp1 = s.IndexOf(' ');
		if (sp1 <= 0)
		{
			return false;
		}
		id = s.Substring(0, sp1);
		int sp2 = s.IndexOf(' ', sp1 + 1);
		if (sp2 <= 0)
		{
			return false;
		}
		int sp3 = s.IndexOf(' ', sp2 + 1);
		if (sp3 <= 0)
		{
			return false;
		}
		kind = s.Substring(sp2 + 1, sp3 - sp2 - 1);
		int b1 = s.IndexOf('[', sp3);
		int b2 = ((b1 >= 0) ? s.IndexOf(']', b1) : (-1));
		if (b1 < 0 || b2 < 0)
		{
			return false;
		}
		state = s.Substring(b1 + 1, b2 - b1 - 1);
		text = s.Substring(b2 + 1).Trim();
		if (id.Length > 0 && kind.Length > 0)
		{
			return text.Length > 0;
		}
		return false;
	}

	public static bool ParseHeatPlace(string row, out string id, out Place place)
	{
		id = null;
		place = null;
		if (string.IsNullOrWhiteSpace(row))
		{
			return false;
		}
		string name = null;
		float x = 0f;
		float y = 0f;
		float z = 0f;
		bool gx = false;
		bool gy = false;
		string[] array = row.Split(';');
		foreach (string kv in array)
		{
			int e = kv.IndexOf('=');
			if (e > 0)
			{
				string i = kv.Substring(0, e).Trim();
				string v = kv.Substring(e + 1).Trim();
				switch (i)
				{
				case "id":
					id = v;
					break;
				case "place":
					name = v;
					break;
				case "x":
					gx = float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out x);
					break;
				case "y":
					gy = float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out y);
					break;
				case "z":
					float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out z);
					break;
				}
			}
		}
		if (id == null || !gx || !gy || !HasPlace(x, y))
		{
			return false;
		}
		place = new Place(name ?? "the spot in the note", x, y, z);
		return true;
	}

	public static int Trim<T>(List<T> list, int max = 20)
	{
		if (list == null)
		{
			return 0;
		}
		int i = 0;
		while (list.Count > Math.Max(1, max))
		{
			list.RemoveAt(0);
			i++;
		}
		return i;
	}

	public static string KindWord(string kind)
	{
		return kind switch
		{
			"rat" => "Informant letter", 
			"note" => "Note", 
			"wire" => "Wire", 
			_ => "Letter", 
		};
	}

	public static string RowLabel(string kind, string from, string place)
	{
		return KindWord(kind) + (string.IsNullOrEmpty(from) ? "" : (" from " + from)) + (string.IsNullOrEmpty(place) ? "" : (" - " + place));
	}

	public static string TrackerLabel(bool on)
	{
		if (!on)
		{
			return "Put its marker back on the map";
		}
		return "Take its marker off the map";
	}

	public static string RouteLabel(bool on)
	{
		if (!on)
		{
			return "Set a route there";
		}
		return "Clear the route";
	}

	public static string PinLabel(string kind, string place)
	{
		return KindWord(kind) + ": " + (string.IsNullOrEmpty(place) ? "the place in it" : place);
	}

	public static string CfgLine()
	{
		return "[LETTERS] cfg [Letters] Keep=" + Keep + " Trackers=" + Trackers + (Keep ? (" (letters / wires / notes saved, last " + 20 + "; F2 > Reports > Letters)") : " (= 0.7.414: nothing saved, no trackers, no Letters section)");
	}
}

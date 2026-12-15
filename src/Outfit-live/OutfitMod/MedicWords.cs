using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class MedicWords
{
	public static bool On = true;

	private static string Verb(string kind)
	{
		return (kind ?? "").ToLowerInvariant() switch
		{
			"bandage" => "bandaged", 
			"tourniquet" => "tied a tourniquet on", 
			"splint" => "splinted", 
			"chestseal" => "sealed", 
			"disinfect" => "cleaned", 
			"stopbleeding" => "stopped the bleeding from", 
			_ => null, 
		};
	}

	private static string Noun(string kind)
	{
		return (kind ?? "").ToLowerInvariant() switch
		{
			"bandage" => "bandage", 
			"tourniquet" => "tourniquet", 
			"splint" => "splint", 
			"chestseal" => "chest seal", 
			"disinfect" => "cleaning", 
			"stopbleeding" => "bleeding stop", 
			_ => "treatment", 
		};
	}

	private static string The(string label)
	{
		if (!string.IsNullOrEmpty(label))
		{
			if (!label.StartsWith("the ", StringComparison.OrdinalIgnoreCase))
			{
				return "the " + label;
			}
			return label;
		}
		return "the wound";
	}

	public static string Line(string medic, string patientWord, string result)
	{
		string r = result ?? "";
		if (r.StartsWith("done:", StringComparison.Ordinal))
		{
			r = r.Substring(5);
		}
		else if (r.StartsWith("done", StringComparison.Ordinal))
		{
			r = r.Substring(4);
		}
		List<string> did = new List<string>();
		bool doctor = false;
		string[] array = r.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string s = array[i].Trim();
			if (s.Length == 0)
			{
				continue;
			}
			switch (s)
			{
			case "needs_doctor":
				doctor = true;
				continue;
			case "stabilized":
				did.Add("got " + (patientWord ?? "him") + " stable");
				continue;
			case "nothing to do":
			case "nothing":
				continue;
			}
			bool num = s.StartsWith("bad ", StringComparison.Ordinal);
			if (num)
			{
				s = s.Substring(4);
			}
			int sp = s.IndexOf(' ');
			string kind = ((sp > 0) ? s.Substring(0, sp) : s);
			string label = ((sp > 0) ? s.Substring(sp + 1).Trim() : "");
			string v = Verb(kind);
			if (num)
			{
				did.Add("botched the " + Noun(kind) + " on " + The(label));
			}
			else if (v != null)
			{
				did.Add(v + " " + The(label));
			}
			else
			{
				did.Add("treated " + The(label));
			}
		}
		string who = (string.IsNullOrEmpty(medic) ? "Your man" : medic);
		string t = ((did.Count == 0) ? (who + " is done - nothing more he can do here.") : (who + " " + string.Join(", ", did) + "."));
		if (doctor)
		{
			t += ((patientWord == "you") ? " You need a doctor." : (" " + Cap(patientWord ?? "he") + " needs a doctor."));
		}
		return t;
	}

	private static string Cap(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1);
		}
		return s;
	}
}

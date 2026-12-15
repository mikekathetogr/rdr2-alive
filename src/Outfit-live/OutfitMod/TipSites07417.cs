using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class TipSites07417
{
	public sealed class Tip
	{
		public string Id;

		public string Gang;

		public string Target;

		public string Place;

		public string State;

		public string Src;

		public float X;

		public float Y;

		public float Z;

		public int Day;

		public int Deadline;

		public bool Verified;

		public bool Test;

		public bool IsOpen => State == "open";
	}

	public enum Act
	{
		Idle,
		Spawn,
		Hold,
		Over,
		OverWait,
		Cleanup,
		Forget
	}

	public delegate bool GroundOk(float x, float y, out float z);

	public enum PickWhy
	{
		Found,
		Camp,
		Wait
	}

	public static bool Enabled = true;

	public static bool Circle = true;

	public static bool Spawn = true;

	public static bool ScaleGuards = true;

	public static bool Stash = true;

	public static bool RequireVerified = true;

	public static int GuardsMin = 2;

	public static int GuardsMax = 5;

	public static float TriggerM = 150f;

	public static float CircleR = 150f;

	public static float CleanupM = 400f;

	public static float CampGapM = 80f;

	public static float SearchM = 90f;

	public static float ForgetM = 1000f;

	public static float MinFromYouM = 35f;

	public static float OverNearM = 100f;

	public static string StashModels = "p_chest01x,p_trunk04x,p_trunk01x,p_strongbox01x";

	public const int SearchCap = 150;

	public static bool ParseRow(string row, out Tip t)
	{
		t = null;
		if (string.IsNullOrWhiteSpace(row))
		{
			return false;
		}
		Tip r = new Tip
		{
			State = "open"
		};
		bool gx = false;
		bool gy = false;
		string[] array = row.Split(';');
		foreach (string kv in array)
		{
			int e = kv.IndexOf('=');
			if (e > 0)
			{
				string i = kv.Substring(0, e).Trim().ToLowerInvariant();
				string v = kv.Substring(e + 1).Trim();
				switch (i)
				{
				case "id":
					r.Id = v;
					break;
				case "gang":
					r.Gang = v.ToLowerInvariant();
					break;
				case "target":
					r.Target = v;
					break;
				case "place":
					r.Place = v;
					break;
				case "state":
					r.State = v.ToLowerInvariant();
					break;
				case "src":
					r.Src = v;
					break;
				case "verified":
					r.Verified = v.Equals("true", StringComparison.OrdinalIgnoreCase);
					break;
				case "x":
					gx = float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out r.X);
					break;
				case "y":
					gy = float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out r.Y);
					break;
				case "z":
					float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out r.Z);
					break;
				case "day":
					int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out r.Day);
					break;
				case "deadline":
					int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out r.Deadline);
					break;
				}
			}
		}
		if (string.IsNullOrEmpty(r.Id) || string.IsNullOrEmpty(r.Gang) || !gx || !gy || (r.X == 0f && r.Y == 0f))
		{
			return false;
		}
		t = r;
		return true;
	}

	public static List<Tip> ParseRows(string rows)
	{
		List<Tip> i = new List<Tip>();
		if (string.IsNullOrWhiteSpace(rows))
		{
			return i;
		}
		string[] array = rows.Split('\n');
		for (int j = 0; j < array.Length; j++)
		{
			if (ParseRow(array[j].Trim('\r', ' '), out var t))
			{
				i.Add(t);
			}
		}
		return i;
	}

	public static bool Usable(Tip t)
	{
		if (t != null && t.IsOpen)
		{
			if (!t.Verified && !t.Test)
			{
				return !RequireVerified;
			}
			return true;
		}
		return false;
	}

	public static Act Step(Tip t, bool spawned, bool resolved, bool skipped, float dist)
	{
		if (!spawned)
		{
			if (!Enabled || !Spawn || !Usable(t) || skipped || resolved || !(dist <= TriggerM))
			{
				return Act.Idle;
			}
			return Act.Spawn;
		}
		if (t == null || !t.IsOpen)
		{
			if (!(dist > OverNearM))
			{
				return Act.OverWait;
			}
			return Act.Over;
		}
		if (resolved)
		{
			if (!(dist > CleanupM))
			{
				return Act.Hold;
			}
			return Act.Cleanup;
		}
		if (!(dist > ForgetM))
		{
			return Act.Hold;
		}
		return Act.Forget;
	}

	public static int Guards(int strength, double r01)
	{
		int b = ((strength <= 4) ? 2 : ((strength <= 8) ? 3 : ((strength <= 14) ? 4 : 5)));
		if (r01 < 0.2)
		{
			b--;
		}
		else if (r01 > 0.8)
		{
			b++;
		}
		int val = Math.Max(1, Math.Min(GuardsMin, GuardsMax));
		int hi = Math.Max(val, GuardsMax);
		return Math.Max(val, Math.Min(hi, b));
	}

	public static PickWhy Pick(double px, double py, IList<(float x, float y)> camps, double youX, double youY, Func<double> r01, GroundOk ground, float gap, float search, float minYou, out float ox, out float oy, out float oz)
	{
		ox = (float)px;
		oy = (float)py;
		oz = 0f;
		search = Math.Max(10f, Math.Min(150f, search));
		int tries = 41;
		int campNo = 0;
		for (int i = 0; i < tries; i++)
		{
			float x = (float)px;
			float y = (float)py;
			if (i > 0)
			{
				double a = r01() * Math.PI * 2.0;
				float d = 8f + (float)r01() * (search - 8f);
				x = (float)(px + Math.Cos(a) * (double)d);
				y = (float)(py + Math.Sin(a) * (double)d);
			}
			bool nearCamp = false;
			if (camps != null)
			{
				foreach (var c in camps)
				{
					if ((c.x != 0f || c.y != 0f) && Dist2D(x, y, c.x, c.y) < gap)
					{
						nearCamp = true;
						break;
					}
				}
			}
			float z;
			if (nearCamp)
			{
				campNo++;
			}
			else if (!(Dist2D(x, y, youX, youY) < minYou) && ground(x, y, out z))
			{
				ox = x;
				oy = y;
				oz = z;
				return PickWhy.Found;
			}
		}
		if (campNo != tries)
		{
			return PickWhy.Wait;
		}
		return PickWhy.Camp;
	}

	public static float Dist2D(double ax, double ay, double bx, double by)
	{
		double num = ax - bx;
		double dy = ay - by;
		return (float)Math.Sqrt(num * num + dy * dy);
	}

	public static string CircleLabel(Tip t)
	{
		return (t?.Target ?? "A tip") + " (tip" + (string.IsNullOrEmpty(t?.Place) ? "" : (": " + t.Place)) + ")";
	}

	public static string ArrivalLine(string gangName, string target, string place)
	{
		return "This is the spot: " + (target ?? "the job") + (string.IsNullOrEmpty(place) ? "" : (" at " + place)) + ", watched by " + (gangName ?? "gang") + " men.";
	}

	public static string StateWord(string s)
	{
		object obj;
		switch (s)
		{
		default:
			obj = s;
			if (obj == null)
			{
				return "?";
			}
			break;
		case "expired":
			return "expired";
		case "done":
			return "done";
		case "open":
			obj = "live";
			break;
		}
		return (string)obj;
	}

	public static string CfgLine()
	{
		return "[TIPSITE] cfg [TipSites] Enabled=" + Enabled + " Circle=" + Circle + " Spawn=" + Spawn + " ScaleGuards=" + ScaleGuards + " GuardsMin=" + GuardsMin + " GuardsMax=" + GuardsMax + " Stash=" + Stash + " RequireVerified=" + RequireVerified + " TriggerM=" + (int)TriggerM + " CleanupM=" + (int)CleanupM + " CampGapM=" + (int)CampGapM + (Enabled ? "" : " (= 0.7.416)");
	}
}

using System;
using System.Globalization;
using RDR2;
using RDR2.Math;
using RDR2.Native;
using RDR2.UI;

namespace NemesisSystem;

public static class NemesisStandoff
{
	public const string Version = "nemesis-standoff 1.0 (Outfit 0.7.43)";

	public static bool NeedsRestraint = true;

	public static bool PauseInInterro = true;

	public static int GraceMs = 4000;

	public static int WaitMin = 5;

	public static int WaitMax = 90;

	public static int AwayBase = 15;

	public static int AwayMax = 40;

	public static double AwayPerKm = 4.0;

	public static double AwayUnknownKm = 2.0;

	private static Func<string> _cfgSrc;

	private static int _nextCfg;

	private static int _savedBase = int.MinValue;

	private static int _awayAdd;

	private static int _refusedAt;

	private static int _holdLogFor;

	private static void ReadCfg()
	{
		int tickCount = Environment.TickCount;
		if (_nextCfg != 0 && tickCount - _nextCfg < 0)
		{
			return;
		}
		_nextCfg = tickCount + ((_cfgSrc == null) ? 2000 : 10000);
		if (_nextCfg == 0)
		{
			_nextCfg = 1;
		}
		try
		{
			if (_cfgSrc == null)
			{
				_cfgSrc = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NemStandoffCfg") as Func<string>;
			}
			if (_cfgSrc == null)
			{
				return;
			}
			string text = _cfgSrc();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i].IndexOf('=');
				if (num > 0)
				{
					string text2 = array[i].Substring(0, num).Trim();
					string v = array[i].Substring(num + 1).Trim();
					switch (text2)
					{
					case "NeedsRestraint":
						NeedsRestraint = Bool(v);
						break;
					case "PauseInInterro":
						PauseInInterro = Bool(v);
						break;
					case "GraceMs":
						GraceMs = Clamp(Int(v, GraceMs), 0, 60000);
						break;
					case "WaitMin":
						WaitMin = Clamp(Int(v, WaitMin), 0, 100);
						break;
					case "WaitMax":
						WaitMax = Clamp(Int(v, WaitMax), 0, 100);
						break;
					case "AwayBase":
						AwayBase = Clamp(Int(v, AwayBase), -100, 100);
						break;
					case "AwayMax":
						AwayMax = Clamp(Int(v, AwayMax), 0, 100);
						break;
					case "AwayPerKm":
						AwayPerKm = Dbl(v, AwayPerKm);
						break;
					case "AwayUnknownKm":
						AwayUnknownKm = Dbl(v, AwayUnknownKm);
						break;
					}
				}
			}
			if (WaitMax < WaitMin)
			{
				WaitMax = WaitMin;
			}
		}
		catch
		{
			_cfgSrc = null;
		}
	}

	private static bool Bool(string v)
	{
		if (!(v == "1"))
		{
			return v.Equals("true", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static int Int(string v, int d)
	{
		if (!int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		return result;
	}

	private static double Dbl(string v, double d)
	{
		if (!double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		return result;
	}

	private static int Clamp(int v, int lo, int hi)
	{
		if (v >= lo)
		{
			if (v <= hi)
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	private static bool IsEncounterMan(NemesisMod mod, Ped p)
	{
		if (p == null || !p.Exists())
		{
			return false;
		}
		if (mod._activeNemesisPed != null && mod._activeNemesisPed.Exists() && mod._activeNemesisPed.Handle == p.Handle)
		{
			return true;
		}
		for (int i = 0; i < mod._followers.Count; i++)
		{
			Ped ped = mod._followers[i];
			if (ped != null && ped.Exists() && ped.Handle == p.Handle)
			{
				return true;
			}
		}
		return false;
	}

	private static string Restraint(Ped p, Ped me)
	{
		try
		{
			if (NemesisMod.GrappledBy(p, me))
			{
				return "grappled";
			}
			if (p.IsHogtied)
			{
				return "hogtied";
			}
			if (p.IsRagdoll || TASK.IS_PED_IN_WRITHE(p.Handle))
			{
				return "down";
			}
			string text = NemesisHeld.HeldReason(p.Handle);
			if (text != null)
			{
				return "held: " + text;
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool InterroGate(NemesisMod mod)
	{
		try
		{
			ReadCfg();
			if (!NeedsRestraint || mod == null || mod._interro != null || mod._enc == null || mod._enc.StandoffUntil <= 0)
			{
				return false;
			}
			Ped character = Game.Player.Character;
			Ped ped = mod.LockedInterrogable(character);
			if (ped == null)
			{
				ped = mod._interroCandidate;
			}
			if (!IsEncounterMan(mod, ped))
			{
				return false;
			}
			if (Restraint(ped, character) != null)
			{
				return false;
			}
			int gameTime = Game.GameTime;
			if (gameTime - _refusedAt > 1500 || gameTime < _refusedAt)
			{
				_refusedAt = gameTime;
				mod.GrudgeLog("STANDOFF " + NemesisHeld.NameFor(ped.Handle) + ": interrogation refused - he is squared up to fight and not restrained (grab, hogtie or put him down first)");
				try
				{
					Screen.PrintSubtitle("He's squared up to fight. Grab him or put him down before you question him.");
				}
				catch
				{
				}
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool StandoffHold(NemesisMod mod)
	{
		try
		{
			ReadCfg();
			if (!PauseInInterro || mod == null || mod._enc == null || mod._enc.StandoffUntil <= 0)
			{
				return false;
			}
			NemesisMod.Interrogation interro = mod._interro;
			if (interro == null || !IsEncounterMan(mod, interro.Ped))
			{
				return false;
			}
			int num = Game.GameTime + GraceMs;
			if (mod._enc.StandoffUntil < num)
			{
				mod._enc.StandoffUntil = num;
			}
			if (_holdLogFor != interro.Ped.Handle)
			{
				_holdLogFor = interro.Ped.Handle;
				mod.GrudgeLog("STANDOFF " + NemesisHeld.NameFor(interro.Ped.Handle) + ": fuse held while you question him (+" + GraceMs + " ms grace after)");
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static int TownWaitMin()
	{
		ReadCfg();
		return WaitMin;
	}

	public static int TownWaitMax()
	{
		ReadCfg();
		return WaitMax;
	}

	public static void AwayPre(NemesisMod mod, NemesisRecord r)
	{
		_awayAdd = 0;
		try
		{
			ReadCfg();
			if (mod == null || r == null)
			{
				return;
			}
			string currentTown = mod._currentTown;
			Gang gang = Gangs.ById(r.Gang);
			if (currentTown == null || gang == null || gang.HomeTown == null || gang.HomeTown == currentTown)
			{
				return;
			}
			if (gang.JobTowns != null)
			{
				for (int i = 0; i < gang.JobTowns.Length; i++)
				{
					if (gang.JobTowns[i] == currentTown)
					{
						return;
					}
				}
			}
			double num = AwayUnknownKm;
			Vector3? vector = Spot(gang.HomeTown);
			Vector3? vector2 = Spot(currentTown);
			if (vector.HasValue && vector2.HasValue)
			{
				num = (double)vector.Value.DistanceTo(vector2.Value) / 1000.0;
			}
			int num2 = (int)Math.Round(Math.Min(AwayMax, (double)AwayBase + AwayPerKm * num));
			if (num2 != 0)
			{
				_awayAdd = num2;
				_savedBase = Balance.TownWaitOutsideBase;
				Balance.TownWaitOutsideBase = _savedBase + num2;
			}
		}
		catch
		{
		}
	}

	private static Vector3? Spot(string town)
	{
		if (!NemesisMod.TownSpots.TryGetValue(town, out (Vector3?, Vector3?) value))
		{
			return null;
		}
		if (!value.Item2.HasValue)
		{
			return value.Item1;
		}
		return value.Item2;
	}

	public static (int, string) AwayPost((int, string) ret)
	{
		if (_savedBase != int.MinValue)
		{
			Balance.TownWaitOutsideBase = _savedBase;
			_savedBase = int.MinValue;
		}
		if (_awayAdd == 0)
		{
			return ret;
		}
		string item = (string.IsNullOrEmpty(ret.Item2) ? "" : (ret.Item2 + ", ")) + "away from home " + _awayAdd.ToString("+0;-0", CultureInfo.InvariantCulture);
		_awayAdd = 0;
		return (ret.Item1, item);
	}
}

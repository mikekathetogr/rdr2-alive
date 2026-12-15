using System;
using System.Collections.Generic;
using System.Globalization;
using NemesisSystem.BulletImpact;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

public static class NemesisHeld
{
	public const string Version = "nemesis-held 1.0 (X-ray 2.5)";

	private static NemesisMod _mod;

	private static bool _registered;

	private static Func<int, string> _held;

	private static Func<int, string> _outfitName;

	private static int _heldLookAt;

	private static int _nameLookAt;

	private static readonly Dictionary<int, float> _beat = new Dictionary<int, float>();

	private static readonly Dictionary<int, int> _guardLogAt = new Dictionary<int, int>();

	private static object _lastApplied;

	private static int _guardLogs;

	private static Func<int, string> _outfitClaimed;

	private static int _claimLookAt;

	private static bool HardMan1045(int ped)
	{
		try
		{
			NemesisMod m = _mod;
			if (m == null || ped == 0 || m._enc == null || m._enc.Kind == EncounterKind.Idle || m._enc.Kind == EncounterKind.Holdup)
			{
				return false;
			}
			if (m._activeNemesisPed != null && m._activeNemesisPed.Handle == ped)
			{
				return true;
			}
			foreach (RDR2.Ped f in m._followers)
			{
				if (f != null && f.Handle == ped)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	// 1.0.4.6 team grit (Mike 15 Dec): Nemesis owns identity, so it answers "is this man the boss of the men fighting you"
	// (the nemesis leading the current encounter). Hostage's team grit drops when he goes down.
	private static bool IsLeader1046(int ped)
	{
		try
		{
			NemesisMod m = _mod;
			return m != null && ped != 0 && m._activeNemesisPed != null && m._activeNemesisPed.Handle == ped;
		}
		catch
		{
			return false;
		}
	}

	public static void Bind(NemesisMod mod)
	{
		_mod = mod;
		if (_registered)
		{
			return;
		}
		_registered = true;
		try
		{
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Beat", new Func<int, float, string, string>(Beat));
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Query", new Func<int, string>(Query));
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Fear", new Func<int, int>(Fear));
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.NameOf", new Func<int, string>(NameFor));
			// 1.0.4.5 (Mike 14 Dec 02:51/03:06: assassins and hit squads fight harder): true for the men of a live Nemesis
			// ambush / riders / sniper / ahead / callout encounter. Hostage reads it for surrender grit.
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.HardMan", new Func<int, bool>(HardMan1045));
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.IsLeader", new Func<int, bool>(IsLeader1046));
			NemesisMod._modRef1042 = mod;
			NemesisMod.Bind1042();
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Held.Version", "nemesis-held 1.0 (X-ray 2.5)");
		}
		catch
		{
		}
	}

	public static string HeldReason(int h)
	{
		return HeldWhy(h);
	}

	private static string HeldWhy(int h)
	{
		if (h == 0)
		{
			return null;
		}
		try
		{
			int tickCount = Environment.TickCount;
			if (_held == null && (tickCount - _heldLookAt > 5000 || tickCount < _heldLookAt))
			{
				_heldLookAt = tickCount;
				_held = AppDomain.CurrentDomain.GetData("HostageMod.v1.Held") as Func<int, string>;
			}
			if (_held == null)
			{
				return null;
			}
			return _held(h);
		}
		catch
		{
			_held = null;
			return null;
		}
	}

	private static bool Guard(int h, string what)
	{
		string text = HeldWhy(h);
		if (text == null)
		{
			return false;
		}
		int tickCount = Environment.TickCount;
		if (_guardLogs < 400 && (!_guardLogAt.TryGetValue(h, out var value) || tickCount - value > 3000 || tickCount < value))
		{
			_guardLogAt[h] = tickCount;
			_guardLogs++;
			try
			{
				if (_mod != null)
				{
					_mod.GrudgeLog("HELD GUARD " + NameFor(h) + " (ped " + h + "): " + what + " blocked - " + text + " (Hostage hard rule)");
				}
			}
			catch
			{
			}
		}
		return true;
	}

	public static bool NoFlee(int ped, int from)
	{
		try
		{
			return Guard(ped, "flee");
		}
		catch
		{
			return false;
		}
	}

	public static bool NoRun(int h, Ped player)
	{
		try
		{
			return Guard(h, "run");
		}
		catch
		{
			return false;
		}
	}

	public static bool NoWalkPlain(int h)
	{
		try
		{
			return Guard(h, "wander");
		}
		catch
		{
			return false;
		}
	}

	public static bool NoWalk(int h, Ped player)
	{
		try
		{
			return Guard(h, "walk off");
		}
		catch
		{
			return false;
		}
	}

	internal static bool NoAfter(NemesisMod.Interrogation it, Ped player)
	{
		try
		{
			if (it == null || it.Ped == null)
			{
				return false;
			}
			return Guard(it.Ped.Handle, "after-questioning order (run / walk off / wander)");
		}
		catch
		{
			return false;
		}
	}

	private static NemesisRecord Rec(int h)
	{
		try
		{
			return (_mod != null) ? _mod.RecordAt(h) : null;
		}
		catch
		{
			return null;
		}
	}

	private static Acquaintance Acq(int h)
	{
		try
		{
			if (_mod != null && _mod._acqOf.TryGetValue(h, out var value))
			{
				return value;
			}
		}
		catch
		{
		}
		return null;
	}

	public static int Fear(int h)
	{
		float num = 0f;
		try
		{
			if (_beat.TryGetValue(h, out var value) && value > num)
			{
				num = value;
			}
			NemesisRecord nemesisRecord = Rec(h);
			if (nemesisRecord != null && (float)nemesisRecord.Fear > num)
			{
				num = nemesisRecord.Fear;
			}
			Acquaintance acquaintance = Acq(h);
			if (acquaintance != null && (float)acquaintance.Fear > num)
			{
				num = acquaintance.Fear;
			}
			if (_mod != null)
			{
				NemesisMod.Interrogation interro = _mod._interro;
				if (interro != null && interro.Ped != null && interro.Ped.Handle == h && interro.Terror > num)
				{
					num = interro.Terror;
				}
			}
		}
		catch
		{
		}
		return (int)Math.Round(Math.Max(0f, Math.Min(100f, num)));
	}

	public static string Query(int h)
	{
		try
		{
			string text = "";
			float num = 1f;
			NemesisRecord nemesisRecord = Rec(h);
			if (nemesisRecord != null)
			{
				text = (nemesisRecord.Personality.HasValue ? nemesisRecord.Personality.Value.ToString() : "");
				num = nemesisRecord.FearGainMult;
			}
			else if (_mod != null)
			{
				text = _mod.TemperOf(new Ped(h)) ?? "";
				if (text.Length > 0)
				{
					num = NemesisMod.TemperFearGain(text);
				}
			}
			return "temper=" + text + ";feargain=" + num.ToString("0.###", CultureInfo.InvariantCulture) + ";fear=" + Fear(h) + ";name=" + NameFor(h);
		}
		catch (Exception ex)
		{
			return "error=" + ex.Message;
		}
	}

	public static string Beat(int h, float add, string why)
	{
		try
		{
			if (h == 0 || add <= 0f || float.IsNaN(add))
			{
				return "fear=" + Fear(h) + ";name=" + NameFor(h);
			}
			float num = Fear(h);
			float num2 = Math.Min(100f, num + add);
			_beat[h] = num2;
			int num3 = Math.Max(1, (int)Math.Round(add));
			NemesisRecord nemesisRecord = Rec(h);
			if (nemesisRecord != null)
			{
				nemesisRecord.Fear = Math.Min(100, nemesisRecord.Fear + num3);
			}
			Acquaintance acquaintance = Acq(h);
			if (acquaintance != null)
			{
				acquaintance.Fear = Math.Min(100, acquaintance.Fear + num3);
			}
			if (_beat.Count > 256)
			{
				PruneBeat();
			}
			try
			{
				if (_mod != null)
				{
					_mod.GrudgeLog("BEAT " + NameFor(h) + " (ped " + h + ") +" + add.ToString("0.0") + " fear -> " + num2.ToString("0") + " (" + why + ")" + ((nemesisRecord != null) ? " [nemesis record]" : ((acquaintance != null) ? " [acquaintance]" : " [stranger]")));
				}
			}
			catch
			{
			}
			return "fear=" + (int)Math.Round(num2) + ";name=" + NameFor(h);
		}
		catch (Exception ex)
		{
			return "error=" + ex.Message;
		}
	}

	private static void PruneBeat()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, float> item in _beat)
		{
			bool flag = true;
			try
			{
				flag = !ENTITY.DOES_ENTITY_EXIST(item.Key) || ENTITY.IS_ENTITY_DEAD(item.Key);
			}
			catch
			{
			}
			if (flag)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			_beat.Remove(list[i]);
		}
	}

	public static void AfterStart(NemesisMod mod)
	{
		try
		{
			if (mod == null)
			{
				return;
			}
			_mod = mod;
			NemesisMod.Interrogation interro = mod._interro;
			if (interro != null && interro != _lastApplied && !(interro.Ped == null))
			{
				_lastApplied = interro;
				if (_beat.TryGetValue(interro.Ped.Handle, out var value) && !(value <= interro.Terror))
				{
					float terror = interro.Terror;
					interro.Terror = value;
					interro.StartTerror = value;
					interro.StartTags.Add("BEATEN");
					mod.GrudgeLog("INTERRO " + NameFor(interro.Ped.Handle) + ": beaten before questioning - fear " + terror.ToString("0") + " -> " + value.ToString("0"));
				}
			}
		}
		catch
		{
		}
	}

	public static string ClaimedFor(int h)
	{
		try
		{
			int tickCount = Environment.TickCount;
			if (_outfitClaimed == null && (tickCount - _claimLookAt > 5000 || tickCount < _claimLookAt))
			{
				_claimLookAt = tickCount;
				_outfitClaimed = AppDomain.CurrentDomain.GetData("OutfitMod.v1.ClaimedName") as Func<int, string>;
			}
			if (_outfitClaimed != null)
			{
				string text = _outfitClaimed(h);
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static string NameFor(int h)
	{
		string reg1042 = NemesisMod.Registered1042(h);
		string other1042 = NameForNoReg1042(h);
		if (reg1042 != null)
		{
			if (!string.IsNullOrEmpty(other1042) && !string.Equals(other1042, reg1042, StringComparison.OrdinalIgnoreCase) && !other1042.StartsWith("Stranger", StringComparison.Ordinal))
			{
				NemesisMod.Mismatch1042(h, reg1042, other1042, "[OWNERCHECK] NameOf");
			}
			return reg1042;
		}
		return other1042;
	}

	internal static string NameForNoReg1042(int h)
	{
		string text = ClaimedFor(h);
		if (text != null)
		{
			return text;
		}
		try
		{
			if (_mod != null)
			{
				text = _mod.NameOf(h);
				if (text == "a stranger")
				{
					text = null;
				}
			}
		}
		catch
		{
			text = null;
		}
		if (string.IsNullOrEmpty(text))
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (_outfitName == null && (tickCount - _nameLookAt > 5000 || tickCount < _nameLookAt))
				{
					_nameLookAt = tickCount;
					_outfitName = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NameOf") as Func<int, string>;
				}
				if (_outfitName != null)
				{
					text = _outfitName(h);
				}
			}
			catch
			{
				text = null;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	public static string RowName(int h, string had)
	{
		if (!string.IsNullOrEmpty(had) && !had.StartsWith("ped ", StringComparison.Ordinal) && had != "Stranger" && !had.EndsWith(" man", StringComparison.Ordinal))
		{
			return had;
		}
		string text = NameFor(h);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (!string.IsNullOrEmpty(had) && !had.StartsWith("ped ", StringComparison.Ordinal))
		{
			return had;
		}
		return Anon(h);
	}

	public static string Anon(int h)
	{
		string text = "Stranger";
		try
		{
			string text2 = GangWord(Function.Call<uint>(9060627034653941508uL, new InputArgument[1] { h }));
			if (text2 != null)
			{
				text = text2;
			}
			else if (!Function.Call<bool>(7899137457135336006uL, new InputArgument[1] { h }))
			{
				text = "Woman";
			}
		}
		catch
		{
		}
		return text + " #" + ((h >> 8) & 0xFFF).ToString("X3");
	}

	private static string GangWord(uint g)
	{
		if (g == 0)
		{
			return null;
		}
		if (g == Hash("REL_GANG_ODRISCOLL"))
		{
			return "O'Driscoll man";
		}
		if (g == Hash("REL_GANG_LEMOYNE_RAIDERS") || g == Hash("REL_GANG_LEMOYNE_RAIDERS02"))
		{
			return "Raider";
		}
		if (g == Hash("REL_GANG_MURFREE_BROOD"))
		{
			return "Murfree man";
		}
		if (g == Hash("REL_GANG_SKINNER_BROTHERS"))
		{
			return "Skinner man";
		}
		if (g == Hash("REL_GANG_LARAMIE"))
		{
			return "Laramie man";
		}
		if (g == Hash("REL_GANG_DEL_LOBOS"))
		{
			return "Del Lobo";
		}
		if (g == Hash("REL_GANG_NIGHT_FOLK"))
		{
			return "Night Folk";
		}
		if (g == Hash("REL_GANG_KKK"))
		{
			return "Klansman";
		}
		if (g == Hash("REL_GANG_ANGELO_BRONTE"))
		{
			return "Bronte man";
		}
		if (g == Hash("REL_COP"))
		{
			return "Lawman";
		}
		if (g == Hash("REL_ARMY"))
		{
			return "Soldier";
		}
		if (g == Hash("OUTFIT_POSTED") || g == Hash("OUTFIT_RAIDERS"))
		{
			return "Gang man";
		}
		return null;
	}

	private static uint Hash(string s)
	{
		uint num = 0u;
		string text = s.ToLowerInvariant();
		for (int i = 0; i < text.Length; i++)
		{
			num += text[i];
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	public static XRayEntry NameNew(XRayEntry e, ImpactRecord rec)
	{
		try
		{
			if (e != null && rec != null && !e.Animal)
			{
				e.Victim = RowName(rec.PedHandle, e.Victim);
			}
		}
		catch
		{
		}
		return e;
	}
}

using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class GunMelee
{
	private const int ShotWindowMs = 500;

	private const float ReachMetres = 3f;

	private const int KnockoutMemoryMs = 30000;

	private static int _lastShot = -100000;

	private static readonly Dictionary<int, int> Struck = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> Wounded = new Dictionary<int, int>();

	private static readonly HashSet<int> OutCold = new HashSet<int>();

	private static readonly Dictionary<int, int> LastWound = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> LastBlow = new Dictionary<int, int>();

	private static readonly HashSet<int> BledNoted = new HashSet<int>();

	private const int DyingWatchMs = 480000;

	private const int DyingBeforeBlowMs = 1000;

	public static bool PdorPresent;

	private const bool FinishBlowOnDying = false;

	private const bool KoProbeOn = false;

	private static readonly Dictionary<int, int> ProbeSince = new Dictionary<int, int>();

	private static readonly Dictionary<int, string> ProbeLast = new Dictionary<int, string>();

	private static readonly HashSet<int> ProbedEver = new HashSet<int>();

	private static int _nextProbe;

	private static readonly Dictionary<int, int> LyingWoundedSince = new Dictionary<int, int>();

	public static Vector3 LastShotPos;

	public static bool PlayerFiredRecently => Game.GameTime - _lastShot < 500;

	public static int LastShotAt => _lastShot;

	public static void ProbeStart(int h, string why)
	{
	}

	private static void ProbeTick()
	{
		if (ProbeSince.Count == 0 || Game.GameTime < _nextProbe)
		{
			return;
		}
		_nextProbe = Game.GameTime + 1000;
		int handle = Game.Player.Handle;
		foreach (KeyValuePair<int, int> item in ProbeSince.ToList())
		{
			int key = item.Key;
			if (Game.GameTime - item.Value > 90000 || !ENTITY.DOES_ENTITY_EXIST(key))
			{
				ProbeSince.Remove(key);
				ProbeLast.Remove(key);
				Downed.Log?.Invoke($"KOPROBE ped={key} end");
				continue;
			}
			List<int> list = new List<int>();
			for (int i = 0; i < 1000; i++)
			{
				if (Function.Call<bool>(12715354110265278805uL, new InputArgument[2] { key, i }))
				{
					list.Add(i);
				}
			}
			string text = $"dead={ENTITY.IS_ENTITY_DEAD(key)} fatal={Function.Call<bool>(15580560283690424960uL, new InputArgument[1] { key })} injured={Function.Call<bool>(9557445016008013249uL, new InputArgument[1] { key })}" + $" deadOrDying={Function.Call<bool>(3681656254872768568uL, new InputArgument[2] { key, true })} incap={Function.Call<bool>(13138648785673439237uL, new InputArgument[1] { key })} ragdoll={PED.IS_PED_RAGDOLL(key)}" + $" health={ENTITY.GET_ENTITY_HEALTH(key)} hogtied={Function.Call<bool>(4225023839706616697uL, new InputArgument[1] { key })} writhe={TASK.IS_PED_IN_WRITHE(key)}" + $" lockon={Function.Call<bool>(2880227729321003642uL, new InputArgument[3] { handle, key, false })} aim={Function.Call<bool>(10117267415666605349uL, new InputArgument[2] { handle, key })}" + " tasks=[" + string.Join(",", list) + "]";
			if (!ProbeLast.TryGetValue(key, out var value) || !(value == text))
			{
				ProbeLast[key] = text;
				Downed.Log?.Invoke($"KOPROBE ped={key} +{(Game.GameTime - item.Value) / 1000}s {text}");
			}
		}
	}

	public static void Tick(Ped player)
	{
		Downed.CheckDyingFinished();
		if (LastWound.Count > 0)
		{
			int gameTime = Game.GameTime;
			foreach (KeyValuePair<int, int> item in LastWound)
			{
				int key = item.Key;
				if (gameTime - item.Value > 480000 || !ENTITY.DOES_ENTITY_EXIST(key))
				{
					LyingWoundedSince.Remove(key);
					continue;
				}
				if (ENTITY.IS_ENTITY_DEAD(key))
				{
					ProbeStart(key, string.Format("reads dead {0} s after his last wound{1}", (gameTime - item.Value) / 1000, (LastBlow.TryGetValue(key, out var value) && value >= item.Value) ? " (struck since)" : ", no blow since"));
					continue;
				}
				if (new Ped(key).IsHogtied)
				{
					LyingWoundedSince.Remove(key);
					continue;
				}
				int num = Function.Call<int>(7030473103003024859uL, new InputArgument[1] { key });
				if (!TASK.IS_PED_IN_WRITHE(key) && !PED.IS_PED_INCAPACITATED(key) && (!PdorPresent || (!PED.IS_PED_RAGDOLL(key) && num != 2 && num != 3)))
				{
					LyingWoundedSince.Remove(key);
					Downed.UpAgain(key);
				}
				else if (!LyingWoundedSince.ContainsKey(key))
				{
					LyingWoundedSince[key] = gameTime;
				}
			}
		}
		if (PED.IS_PED_SHOOTING(player.Handle) && WEAPON.GET_WEAPONTYPE_GROUP(WEAPON._GET_PED_CURRENT_HELD_WEAPON(player.Handle)) != 308416707)
		{
			_lastShot = Game.GameTime;
			LastShotPos = player.Position;
		}
		if (Game.FrameCount % 600 != 0)
		{
			return;
		}
		foreach (int item2 in Struck.Keys.Where((int h) => !ENTITY.DOES_ENTITY_EXIST(h)).ToList())
		{
			Struck.Remove(item2);
			OutCold.Remove(item2);
		}
		foreach (int item3 in Wounded.Keys.Where((int h) => !ENTITY.DOES_ENTITY_EXIST(h)).ToList())
		{
			Wounded.Remove(item3);
		}
		foreach (int item4 in OutCold.Where((int h) => !ENTITY.DOES_ENTITY_EXIST(h)).ToList())
		{
			OutCold.Remove(item4);
		}
		foreach (int item5 in LastWound.Keys.Where((int h) => !ENTITY.DOES_ENTITY_EXIST(h)).ToList())
		{
			LastWound.Remove(item5);
			BledNoted.Remove(item5);
		}
		foreach (int item6 in LastBlow.Keys.Where((int h) => !ENTITY.DOES_ENTITY_EXIST(h)).ToList())
		{
			LastBlow.Remove(item6);
		}
		foreach (int item7 in LyingWoundedSince.Keys.Where((int h) => !LastWound.ContainsKey(h)).ToList())
		{
			LyingWoundedSince.Remove(item7);
		}
	}

	public static bool IsGun(uint weapon)
	{
		uint num = WEAPON.GET_WEAPONTYPE_GROUP(weapon);
		if (num != 416676503 && num != 3193669993u && num != 3700405225u && num != 970310034 && num != 3082541095u)
		{
			return num == 860033945;
		}
		return true;
	}

	public static bool IsGunMeleeHit(Ped player, int victim, uint weapon)
	{
		if (!IsGun(weapon) || Game.GameTime - _lastShot < 500)
		{
			return false;
		}
		Entity entity = Entity.FromHandle(victim);
		if (entity == null || !entity.Exists() || entity.Position.DistanceTo(player.Position) > 3f)
		{
			return false;
		}
		Struck[victim] = Game.GameTime;
		return true;
	}

	public static void MarkWounded(int victim)
	{
		Wounded[victim] = Game.GameTime;
	}

	public static void Forget(int h)
	{
		Struck.Remove(h);
		Wounded.Remove(h);
		OutCold.Remove(h);
		LastWound.Remove(h);
		LastBlow.Remove(h);
		BledNoted.Remove(h);
		LyingWoundedSince.Remove(h);
	}

	public static void NoteHurt(int victim, uint weapon)
	{
		if (weapon != 0)
		{
			uint num = WEAPON.GET_WEAPONTYPE_GROUP(weapon);
			switch (num)
			{
			case 2685387236u:
			case 308416707u:
				LastBlow[victim] = Game.GameTime;
				ProbeStart(victim, LastWound.ContainsKey(victim) ? string.Format("a blow ({0}) on a man wounded {1} s ago", (num == 308416707) ? "lasso" : "fist / boot", (Game.GameTime - LastWound[victim]) / 1000) : "a blow on an unwounded man");
				break;
			case 2725924767u:
			case 3053283277u:
			case 3082541095u:
			case 3193669993u:
			case 3566412244u:
			case 3700405225u:
			case 416676503u:
			case 860033945u:
			case 970310034u:
			case 1548507267u:
				LastWound[victim] = Game.GameTime;
				break;
			}
		}
	}

	public static bool BledOut(Ped p)
	{
		int handle = p.Handle;
		if (!LastWound.TryGetValue(handle, out var value))
		{
			return false;
		}
		if (LastBlow.TryGetValue(handle, out var value2) && value2 >= value)
		{
			return false;
		}
		if (Struck.TryGetValue(handle, out var value3) && value3 >= value)
		{
			return false;
		}
		Ped character = Game.Player.Character;
		if (character != null && character.Exists() && character.Position.DistanceTo(p.Position) < 3.5f && (Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { character.Handle }) || Function.Call<bool>(15909556250171936727uL, new InputArgument[3] { character.Handle, 0, 0 })))
		{
			return false;
		}
		uint num = PED.GET_PED_CAUSE_OF_DEATH(handle);
		uint num2 = ((num != 0) ? WEAPON.GET_WEAPONTYPE_GROUP(num) : 0u);
		if ((num == 0 || num2 == 2685387236u || num2 == 308416707 || p.IsIncapacitated) && BledNoted.Add(handle))
		{
			Downed.Log?.Invoke($"BLED OUT ped={handle} - dead {(Game.GameTime - value) / 1000} s after his last wound, no blow since (cause {PED.GET_PED_CAUSE_OF_DEATH(handle):X8}, source {PED.GET_PED_SOURCE_OF_DEATH(handle)}, incapacitated={p.IsIncapacitated}): dead, not out cold");
		}
		return true;
	}

	public static bool KnockedOutByGunButt(Ped p)
	{
		if (!Struck.TryGetValue(p.Handle, out var value))
		{
			return false;
		}
		if (Wounded.TryGetValue(p.Handle, out var value2) && value2 > value)
		{
			OutCold.Remove(p.Handle);
			return false;
		}
		if (OutCold.Contains(p.Handle))
		{
			return true;
		}
		if (Game.GameTime - value > 30000)
		{
			return false;
		}
		if (p.IsDead)
		{
			int num = PED.GET_PED_SOURCE_OF_DEATH(p.Handle);
			if (num != 0 && num != Game.Player.Character.Handle)
			{
				return false;
			}
			OutCold.Add(p.Handle);
		}
		return true;
	}
}

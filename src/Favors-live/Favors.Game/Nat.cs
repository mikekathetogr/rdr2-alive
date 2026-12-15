using System;
using System.Collections.Generic;
using System.Text;
using Favors.Core;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace Favors.Game;

internal static class Nat
{
	private static uint _rel;

	private static readonly HashSet<uint> _quiet = new HashSet<uint>();

	public static uint Joaat(string s)
	{
		uint num = 0u;
		byte[] bytes = Encoding.UTF8.GetBytes((s ?? "").ToLowerInvariant());
		foreach (byte b in bytes)
		{
			num += b;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	public static int PlayerId()
	{
		try
		{
			return Function.Call<int>(2413539917624349501uL, Array.Empty<InputArgument>());
		}
		catch
		{
			return 0;
		}
	}

	public static int PlayerPed()
	{
		try
		{
			return Function.Call<int>(676232123644776160uL, Array.Empty<InputArgument>());
		}
		catch
		{
			return 0;
		}
	}

	public static bool Exists(int e)
	{
		try
		{
			return e != 0 && Function.Call<bool>(15288549665617679991uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		catch
		{
			return false;
		}
	}

	public static bool IsDead(int e)
	{
		try
		{
			return Function.Call<bool>(9032848150478474170uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		catch
		{
			return false;
		}
	}

	public static Vector3 Coords(int e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return Function.Call<Vector3>(12136461052684137549uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(e),
				(InputArgument)(true),
				(InputArgument)(false)
			});
		}
		catch
		{
			return default(Vector3);
		}
	}

	public static bool IsOnFoot(int ped)
	{
		try
		{
			return Function.Call<bool>(143805665679202738uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ped) });
		}
		catch
		{
			return true;
		}
	}

	public static bool InCombatWith(int ped, int target)
	{
		try
		{
			return Function.Call<bool>(5213464110014277518uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(ped),
				(InputArgument)(target)
			});
		}
		catch
		{
			return false;
		}
	}

	public static int SourceOfDeath(int ped)
	{
		try
		{
			return Function.Call<int>(10648961764697600652uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ped) });
		}
		catch
		{
			return 0;
		}
	}

	public static uint CurrentWeapon(int ped)
	{
		try
		{
			return Function.Call<uint>(9522234623187299755uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ped) });
		}
		catch
		{
			return 0u;
		}
	}

	public static bool ByYou(int victim, int me)
	{
		int num = SourceOfDeath(victim);
		if (num == me || DamagedBy(victim, me))
		{
			return true;
		}
		if (num == 0)
		{
			return false;
		}
		try
		{
			int num2 = Function.Call<int>(11217113728381725647uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(PlayerId()) });
			return Function.Call<bool>(11218499898526077329uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(num),
				(InputArgument)(num2),
				(InputArgument)(false)
			});
		}
		catch
		{
			return false;
		}
	}

	public static bool Shooting(int ped)
	{
		try
		{
			return PED.IS_PED_SHOOTING(ped);
		}
		catch
		{
			return false;
		}
	}

	public static bool Los(int a, int b)
	{
		try
		{
			return ENTITY.HAS_ENTITY_CLEAR_LOS_TO_ENTITY(a, b, 17);
		}
		catch
		{
			return false;
		}
	}

	public static bool DamagedBy(int ped, int by)
	{
		try
		{
			return ENTITY.HAS_ENTITY_BEEN_DAMAGED_BY_ENTITY(ped, by, true, true);
		}
		catch
		{
			return false;
		}
	}

	public static bool AimingAt(int e)
	{
		try
		{
			int num = PlayerId();
			return PLAYER.IS_PLAYER_FREE_AIMING_AT_ENTITY(num, e) || PLAYER.IS_PLAYER_TARGETTING_ENTITY(num, e, false);
		}
		catch
		{
			return false;
		}
	}

	public static float Dist(Vector3 a, Vector3 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		float num3 = a.Z - b.Z;
		return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	public static float Dist2D(Vector3 a, Vector3 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	public static bool ModelReady(uint m)
	{
		try
		{
			if (!STREAMING.IS_MODEL_VALID(m))
			{
				return false;
			}
			if (STREAMING.HAS_MODEL_LOADED(m))
			{
				return true;
			}
			STREAMING.REQUEST_MODEL(m, false);
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static bool ModelValid(uint m)
	{
		try
		{
			return STREAMING.IS_MODEL_VALID(m);
		}
		catch
		{
			return false;
		}
	}

	public static void ModelDone(uint m)
	{
		try
		{
			STREAMING.SET_MODEL_AS_NO_LONGER_NEEDED(m);
		}
		catch
		{
		}
	}

	public static int CreatePed(uint model, Vector3 at, float heading)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = PED.CREATE_PED(model, at.X, at.Y, at.Z, heading, false, false, false, false);
			if (num == 0)
			{
				return 0;
			}
			try
			{
				PED._SET_RANDOM_OUTFIT_VARIATION(num, true);
			}
			catch
			{
			}
			try
			{
				Function.Call(15859921452270508142uL, (InputArgument[])(object)new InputArgument[3]
				{
					(InputArgument)(num),
					(InputArgument)(true),
					(InputArgument)(true)
				});
			}
			catch
			{
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	public unsafe static void Let(int e, bool deleteIfAlive)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (e == 0 || !Exists(e))
		{
			return;
		}
		if (deleteIfAlive && !IsDead(e))
		{
			try
			{
				ENTITY.SET_ENTITY_AS_MISSION_ENTITY(e, true, true);
				int num = e;
				Function.Call(5535922817165010071uL, (InputArgument[])(object)new InputArgument[1]
				{
					new InputArgument((ulong)(long)(IntPtr)(&num))
				});
				return;
			}
			catch
			{
			}
		}
		try
		{
			int num2 = e;
			ENTITY.SET_ENTITY_AS_NO_LONGER_NEEDED(&num2);
		}
		catch
		{
		}
	}

	public unsafe static Vector3 Ground(Vector3 p)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Vector3 val = default(Vector3);
			if (PATHFIND.GET_SAFE_COORD_FOR_PED(p.X, p.Y, p.Z + 2f, true, &val, 12) && Dist(val, p) < 40f)
			{
				return val;
			}
			float num = 0f;
			if (MISC.GET_GROUND_Z_FOR_3D_COORD(p.X, p.Y, p.Z + 3f, &num, false) && Math.Abs(num - p.Z) < 40f)
			{
				return new Vector3(p.X, p.Y, num + 0.2f);
			}
		}
		catch
		{
		}
		return p;
	}

	public static void Scenario(int ped, string name)
	{
		try
		{
			TASK.TASK_START_SCENARIO_IN_PLACE_HASH(ped, Joaat(name), 0, true, 0u, -1f, false);
		}
		catch
		{
		}
	}

	public static void WalkTo(int ped, Vector3 p)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			TASK.TASK_GO_TO_COORD_ANY_MEANS(ped, p.X, p.Y, p.Z, 1f, 0, false, 786603, -1f);
		}
		catch
		{
		}
	}

	public static void KeepTask(int ped)
	{
		try
		{
			PED.SET_PED_KEEP_TASK(ped, true);
		}
		catch
		{
		}
	}

	public static void BlockEvents(int ped, bool on)
	{
		try
		{
			Function.Call(11496187148832857076uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(ped),
				(InputArgument)(on)
			});
		}
		catch
		{
		}
	}

	public static void Combat(int ped, int target)
	{
		try
		{
			Function.Call(17394841866481616004uL, (InputArgument[])(object)new InputArgument[4]
			{
				(InputArgument)(ped),
				(InputArgument)(target),
				(InputArgument)(0),
				(InputArgument)(16)
			});
		}
		catch
		{
		}
	}

	public static void Flee(int ped, int from, float dist)
	{
		try
		{
			Function.Call(2499727468660491277uL, (InputArgument[])(object)new InputArgument[7]
			{
				(InputArgument)(ped),
				(InputArgument)(from),
				(InputArgument)(dist),
				(InputArgument)(-1),
				(InputArgument)(0),
				(InputArgument)(3f),
				(InputArgument)(0)
			});
		}
		catch
		{
		}
	}

	public static void Accuracy(int ped, int a)
	{
		try
		{
			PED.SET_PED_ACCURACY(ped, a);
		}
		catch
		{
		}
	}

	public static void GiveWeapon(int ped, string weapon, int ammo)
	{
		try
		{
			Function.Call(6790264665805897092uL, (InputArgument[])(object)new InputArgument[13]
			{
				(InputArgument)(ped),
				(InputArgument)(Joaat(weapon)),
				(InputArgument)(ammo),
				(InputArgument)(false),
				(InputArgument)(false),
				(InputArgument)(0),
				(InputArgument)(false),
				(InputArgument)(0.5f),
				(InputArgument)(1f),
				(InputArgument)(Joaat("ADD_REASON_DEFAULT")),
				(InputArgument)(false),
				(InputArgument)(0f),
				(InputArgument)(false)
			});
		}
		catch
		{
		}
	}

	public unsafe static uint MarkGroup()
	{
		if (_rel != 0)
		{
			return _rel;
		}
		try
		{
			uint rel = 0u;
			PED.ADD_RELATIONSHIP_GROUP("FAVORS_MARK", &rel);
			_rel = rel;
		}
		catch
		{
		}
		return _rel;
	}

	public static uint PlayerGroup(int player)
	{
		try
		{
			return PED.GET_PED_RELATIONSHIP_GROUP_HASH(player);
		}
		catch
		{
			return 0u;
		}
	}

	public static void SetGroup(int ped, uint g)
	{
		try
		{
			if (g != 0)
			{
				PED.SET_PED_RELATIONSHIP_GROUP_HASH(ped, g);
			}
		}
		catch
		{
		}
	}

	public static void Relate(uint a, uint b, int rel)
	{
		try
		{
			if (a != 0 && b != 0)
			{
				PED.SET_RELATIONSHIP_BETWEEN_GROUPS(rel, a, b);
				PED.SET_RELATIONSHIP_BETWEEN_GROUPS(rel, b, a);
			}
		}
		catch
		{
		}
	}

	public static int BlipCoords(string style, Vector3 p, string name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = MAP.BLIP_ADD_FOR_COORDS(Joaat(style), p.X, p.Y, p.Z);
			if (num != 0)
			{
				MAP._SET_BLIP_NAME(num, name);
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	public static int BlipRadius(Vector3 p, float r, string name)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = MAP.BLIP_ADD_FOR_RADIUS(Joaat("BLIP_STYLE_RADIUS"), p.X, p.Y, p.Z, r);
			if (num != 0)
			{
				MAP._SET_BLIP_NAME(num, name);
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	public static int BlipEntity(string style, int e, string name)
	{
		try
		{
			int num = MAP.BLIP_ADD_FOR_ENTITY(Joaat(style), e);
			if (num != 0)
			{
				MAP._SET_BLIP_NAME(num, name);
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	public unsafe static void RemoveBlip(ref int blip)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (blip == 0)
		{
			return;
		}
		int num = blip;
		blip = 0;
		try
		{
			Function.Call(17493047316979557706uL, (InputArgument[])(object)new InputArgument[1]
			{
				new InputArgument((ulong)(long)(IntPtr)(&num))
			});
		}
		catch
		{
		}
	}

	public static bool AddCash(int cents)
	{
		if (cents <= 0)
		{
			return true;
		}
		try
		{
			return Function.Call<bool>(13561502708646966817uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(cents),
				(InputArgument)(Function.Call<uint>(18245216261115531191uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)("ADD_REASON_DEFAULT") }))
			});
		}
		catch
		{
			return false;
		}
	}

	public static long GameMin()
	{
		try
		{
			int year = Math.Max(1, Math.Min(9998, CLOCK.GET_CLOCK_YEAR()));
			int month = Math.Max(1, Math.Min(12, CLOCK.GET_CLOCK_MONTH() + 1));
			int day = Math.Max(1, Math.Min(DateTime.DaysInMonth(year, month), CLOCK.GET_CLOCK_DAY_OF_MONTH()));
			return new DateTime(year, month, day, Math.Max(0, Math.Min(23, CLOCK.GET_CLOCK_HOURS())), Math.Max(0, Math.Min(59, CLOCK.GET_CLOCK_MINUTES())), 0).Ticks / 600000000;
		}
		catch
		{
			return 0L;
		}
	}

	public static bool QuietWeapon(uint w)
	{
		if (_quiet.Count == 0)
		{
			string[] array = new string[20]
			{
				"WEAPON_UNARMED", "WEAPON_BOW", "WEAPON_BOW_IMPROVED", "WEAPON_THROWN_THROWING_KNIVES", "WEAPON_THROWN_TOMAHAWK", "WEAPON_THROWN_TOMAHAWK_ANCIENT", "WEAPON_MELEE_KNIFE", "WEAPON_MELEE_KNIFE_JAWBONE", "WEAPON_MELEE_KNIFE_TRADER", "WEAPON_MELEE_KNIFE_HORROR",
				"WEAPON_MELEE_KNIFE_CIVIL_WAR", "WEAPON_MELEE_KNIFE_RUSTIC", "WEAPON_MELEE_KNIFE_MINER", "WEAPON_MELEE_KNIFE_VAMPIRE", "WEAPON_MELEE_HATCHET", "WEAPON_MELEE_HATCHET_HUNTER", "WEAPON_MELEE_CLEAVER", "WEAPON_MELEE_MACHETE", "WEAPON_LASSO", "WEAPON_LASSO_REINFORCED"
			};
			foreach (string s in array)
			{
				_quiet.Add(Joaat(s));
			}
		}
		return _quiet.Contains(w);
	}

	public static bool Held(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		if (WoundsGuard.HandsOff(ped))
		{
			return true;
		}
		try
		{
			if (Function.Call<bool>(4225023839706616697uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ped) }) || Function.Call<bool>(8423237306564019845uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ped) }))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			if (currentDomain.GetData("HostageMod.v1.IsHandsUp") is Func<int, bool> func && func(ped))
			{
				return true;
			}
			if (currentDomain.GetData("HostageMod.v1.IsHoldUpKneeling") is Func<int, bool> func2 && func2(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool TakenAlive(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (Function.Call<bool>(4225023839706616697uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ped) }) || Function.Call<bool>(8423237306564019845uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ped) }))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			if (currentDomain.GetData("HostageMod.v1.IsHandsUp") is Func<int, bool> func && func(ped))
			{
				return true;
			}
			if (currentDomain.GetData("HostageMod.v1.IsHoldUpKneeling") is Func<int, bool> func2 && func2(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool Paused()
	{
		try
		{
			return global::RDR2.Game.IsPaused || global::RDR2.Game.IsLoading;
		}
		catch
		{
			return false;
		}
	}

	public static int ClockHour()
	{
		try
		{
			return Math.Max(0, Math.Min(23, CLOCK.GET_CLOCK_HOURS()));
		}
		catch
		{
			return -1;
		}
	}

	public static bool Ragdoll(int ped)
	{
		try
		{
			return ped != 0 && PED.IS_PED_RAGDOLL(ped);
		}
		catch
		{
			return false;
		}
	}

	public static bool InCombat(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (PED.IS_PED_IN_COMBAT(ped, 0))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			return InCombatWith(ped, PlayerPed());
		}
		catch
		{
			return false;
		}
	}

	public static bool WeaponDrawn(int ped)
	{
		uint num = CurrentWeapon(ped);
		if (num != 0)
		{
			return num != Joaat("WEAPON_UNARMED");
		}
		return false;
	}

	public static void StopScenario(int ped)
	{
		if (ped == 0)
		{
			return;
		}
		try
		{
			TASK.CLEAR_PED_TASKS(ped, true, false);
		}
		catch
		{
		}
	}

	public static bool SeatLife(int ped, Vector3 seed, string[] prefer, HashSet<int> used, float radius, string fallback)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!DailyLifeOk(ped))
		{
			return false;
		}
		int point = 0;
		Vector3 at = seed;
		float heading = 0f;
		bool flag = false;
		try
		{
			flag = FindPoint(seed, prefer, used, radius, out point, out at, out heading);
		}
		catch
		{
			flag = false;
		}
		if (flag && point != 0)
		{
			try
			{
				ENTITY.SET_ENTITY_COORDS(ped, at.X, at.Y, at.Z, false, false, false, false);
				ENTITY.SET_ENTITY_HEADING(ped, heading);
			}
			catch
			{
			}
			try
			{
				TASK.TASK_USE_SCENARIO_POINT(ped, point, "", -1, true, false, 0u, false, -1f, true);
			}
			catch
			{
			}
			used?.Add(point);
			return true;
		}
		try
		{
			ENTITY.SET_ENTITY_COORDS(ped, seed.X, seed.Y, seed.Z, false, false, false, false);
		}
		catch
		{
		}
		if (!string.IsNullOrEmpty(fallback))
		{
			Scenario(ped, fallback);
		}
		return false;
	}

	public static bool DailyLifeOk(int ped)
	{
		return DailyLife.MayUseScenario(Exists(ped), IsDead(ped), Ragdoll(ped), Held(ped));
	}

	private unsafe static bool FindPoint(Vector3 seed, string[] prefer, HashSet<int> used, float radius, out int point, out Vector3 at, out float heading)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		point = 0;
		at = seed;
		heading = 0f;
		if (radius < 4f)
		{
			radius = 4f;
		}
		if (radius > 30f)
		{
			radius = 30f;
		}
		ulong* ptr = stackalloc ulong[50];
		for (int i = 0; i < 50; i++)
		{
			ptr[i] = 0uL;
		}
		*ptr = 48uL;
		int num = TASK.GET_SCENARIO_POINTS_IN_AREA(seed.X, seed.Y, seed.Z, radius, ptr, 48);
		uint[] array = new uint[(prefer != null) ? prefer.Length : 0];
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = Joaat(prefer[j]);
		}
		int num2 = 0;
		Vector3 val = seed;
		float num3 = 0f;
		float num4 = 9999f;
		int num5 = 0;
		Vector3 val2 = seed;
		float num6 = 0f;
		float num7 = 9999f;
		HashSet<int> hashSet = new HashSet<int>();
		int num8 = num + 1;
		if (num8 > 48)
		{
			num8 = 48;
		}
		for (int k = 1; k <= num8; k++)
		{
			int num9 = (int)(ptr[k] & 0xFFFFFFFFu);
			if (num9 == 0 || !hashSet.Add(num9) || (used != null && used.Contains(num9)) || !TASK.DOES_SCENARIO_POINT_EXIST(num9) || TASK._GET_PED_USING_SCENARIO_POINT(num9) != 0)
			{
				continue;
			}
			Vector3 val3 = TASK._GET_SCENARIO_POINT_COORDS(num9, true);
			if (Math.Abs(val3.Z - seed.Z) > 3.5f)
			{
				continue;
			}
			float num10 = Dist(val3, seed);
			if (!(num10 > radius))
			{
				float num11 = TASK._GET_SCENARIO_POINT_HEADING(num9, true);
				uint num12 = 0u;
				try
				{
					num12 = TASK._GET_SCENARIO_POINT_TYPE(num9);
				}
				catch
				{
					num12 = 0u;
				}
				bool flag = num12 != 0 && array.Length != 0 && Array.IndexOf(array, num12) >= 0;
				if (flag && num10 < num7)
				{
					num5 = num9;
					val2 = val3;
					num6 = num11;
					num7 = num10;
				}
				else if (!flag && num10 < num4)
				{
					num2 = num9;
					val = val3;
					num3 = num11;
					num4 = num10;
				}
			}
		}
		if (num5 != 0)
		{
			point = num5;
			at = val2;
			heading = num6;
			return true;
		}
		if (num2 != 0)
		{
			point = num2;
			at = val;
			heading = num3;
			return true;
		}
		return false;
	}

	public static bool IsYourSide(int ped, int me)
	{
		if (ped == 0)
		{
			return false;
		}
		if (ped == me)
		{
			return true;
		}
		try
		{
			int num = Function.Call<int>(11217113728381725647uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(PlayerId()) });
			if (num != 0 && Function.Call<bool>(11218499898526077329uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(ped),
				(InputArgument)(num),
				(InputArgument)(false)
			}))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") is Func<int, bool> func && func(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static List<int> YourSide(int me)
	{
		List<int> list = new List<int>();
		if (me != 0)
		{
			list.Add(me);
		}
		try
		{
			int num = Function.Call<int>(11217113728381725647uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(PlayerId()) });
			int num2 = 0;
			while (num != 0 && num2 < 12)
			{
				int num3 = Function.Call<int>(5856179815557885335uL, (InputArgument[])(object)new InputArgument[2]
				{
					(InputArgument)(num),
					(InputArgument)(num2)
				});
				if (num3 != 0 && num3 != me && Exists(num3) && !IsDead(num3) && !list.Contains(num3))
				{
					list.Add(num3);
				}
				num2++;
			}
		}
		catch
		{
		}
		return list;
	}

	public static int LastDamager(int e)
	{
		try
		{
			return Function.Call<int>(12642427130350949275uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		catch
		{
			return 0;
		}
	}

	public static bool DamagedByAnyPed(int e)
	{
		try
		{
			return Function.Call<bool>(11039705615375194238uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		catch
		{
			return false;
		}
	}

	public static bool DamagedByYourSide(int victim, int me, out int by)
	{
		by = 0;
		if (victim == 0)
		{
			return false;
		}
		if (DamagedBy(victim, me))
		{
			by = me;
			return true;
		}
		int num = LastDamager(victim);
		if (num != 0 && num != victim && IsYourSide(num, me))
		{
			by = num;
			return true;
		}
		int num2 = SourceOfDeath(victim);
		if (num2 != 0 && num2 != victim && IsYourSide(num2, me))
		{
			by = num2;
			return true;
		}
		return false;
	}

	public static void ClearLastDamage(int e)
	{
		try
		{
			Function.Call(12046242566872886458uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		catch
		{
		}
	}

	public static bool OnScreen(int e)
	{
		try
		{
			return Function.Call<bool>(7006499128492128287uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		catch
		{
			return true;
		}
	}

	public static bool Attached(int e)
	{
		try
		{
			return Function.Call<bool>(17179779276364955831uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		catch
		{
			return false;
		}
	}

	public unsafe static void Delete(int e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (e == 0 || !Exists(e))
		{
			return;
		}
		try
		{
			ENTITY.SET_ENTITY_AS_MISSION_ENTITY(e, true, true);
			int num = e;
			Function.Call(5535922817165010071uL, (InputArgument[])(object)new InputArgument[1]
			{
				new InputArgument((ulong)(long)(IntPtr)(&num))
			});
		}
		catch
		{
		}
	}
}

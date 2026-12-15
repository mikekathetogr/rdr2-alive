using System;
using RDR2.Math;
using RDR2.Native;

namespace TestBench;

internal static class N
{
	public const uint UnarmedHash = 2725352035u;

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

	public static bool Exists(int e)
	{
		try
		{
			return e != 0 && Function.Call<bool>(15288549665617679991uL, new InputArgument[1] { e });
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
			return Function.Call<bool>(9032848150478474170uL, new InputArgument[1] { e });
		}
		catch
		{
			return true;
		}
	}

	public static bool Alive(int e)
	{
		if (Exists(e))
		{
			return !IsDead(e);
		}
		return false;
	}

	public static Vector3 Coords(int e)
	{
		try
		{
			return Function.Call<Vector3>(12136461052684137549uL, new InputArgument[3] { e, true, false });
		}
		catch
		{
			return Vector3.Zero;
		}
	}

	public static float Heading(int e)
	{
		try
		{
			return Function.Call<float>(13992927676108592391uL, new InputArgument[1] { e });
		}
		catch
		{
			return 0f;
		}
	}

	public static uint Hash(string s)
	{
		try
		{
			return Function.Call<uint>(18245216261115531191uL, new InputArgument[1] { s });
		}
		catch
		{
			return 0u;
		}
	}

	public static void RequestModel(uint m)
	{
		try
		{
			Function.Call(18025937035260787760uL, m, false);
		}
		catch
		{
		}
	}

	public static bool ModelLoaded(uint m)
	{
		try
		{
			return Function.Call<bool>(1334113017693327798uL, new InputArgument[1] { m });
		}
		catch
		{
			return false;
		}
	}

	public static void ReleaseModel(uint m)
	{
		try
		{
			Function.Call(5393464045162287002uL, m);
		}
		catch
		{
		}
	}

	public static bool ModelUsable(uint m)
	{
		try
		{
			return m != 0 && STREAMING.IS_MODEL_IN_CDIMAGE(m) && STREAMING.IS_MODEL_A_PED(m);
		}
		catch
		{
			return m != 0;
		}
	}

	public static bool IsHogtied(int ped)
	{
		try
		{
			return Function.Call<bool>(4225023839706616697uL, new InputArgument[1] { ped });
		}
		catch
		{
			return false;
		}
	}

	public static bool IsRagdoll(int ped)
	{
		try
		{
			return Function.Call<bool>(5180522170171546453uL, new InputArgument[1] { ped });
		}
		catch
		{
			return false;
		}
	}

	public static bool IsAttached(int e)
	{
		try
		{
			return Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	public static uint RelGroup(int ped)
	{
		try
		{
			return Function.Call<uint>(9060627034653941508uL, new InputArgument[1] { ped });
		}
		catch
		{
			return 0u;
		}
	}

	public static void SetCoords(int e, Vector3 p)
	{
		if (!Alive(e))
		{
			return;
		}
		try
		{
			Function.Call(469568048723526251uL, e, p.X, p.Y, p.Z, false, false, false, false);
		}
		catch
		{
		}
	}

	public static void Freeze(int e, bool on)
	{
		if (!Alive(e))
		{
			return;
		}
		try
		{
			Function.Call(9051948806067820372uL, e, on);
		}
		catch
		{
		}
	}

	public unsafe static bool GroundAt(float x, float y, out float z)
	{
		z = 0f;
		try
		{
			float num = 0f;
			if (MISC.GET_GROUND_Z_FOR_3D_COORD(x, y, 1000f, &num, p4: false))
			{
				z = num + 0.2f;
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static void SetHeading(int e, float h)
	{
		if (!Alive(e))
		{
			return;
		}
		try
		{
			ENTITY.SET_ENTITY_HEADING(e, h);
		}
		catch
		{
		}
	}

	public static void GiveWeapon(int ped, string weapon, int ammo, bool equip)
	{
		if (!Alive(ped))
		{
			return;
		}
		uint num = Hash(weapon);
		try
		{
			Function.Call(6790264665805897092uL, ped, num, ammo, equip, false, 0, false, 0.5f, 1f, Hash("ADD_REASON_DEFAULT"), false, 0f, false);
		}
		catch
		{
		}
		if (!equip)
		{
			return;
		}
		try
		{
			Function.Call(12535367907453402124uL, ped, num, true, 0, false, false);
		}
		catch
		{
		}
	}

	public static void CombatAttr(int ped, int idx, bool on)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			Function.Call(11490816196028522521uL, ped, idx, on);
		}
		catch
		{
		}
	}

	public static void CombatPed(int ped, int target)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			Function.Call(17394841866481616004uL, ped, target, 0, 16);
		}
		catch
		{
		}
	}

	public static void BlockEvents(int ped, bool on)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			Function.Call(11496187148832857076uL, ped, on);
		}
		catch
		{
		}
	}

	public static void SetRelGroup(int ped, uint g)
	{
		if (!Alive(ped) || g == 0)
		{
			return;
		}
		try
		{
			Function.Call(14414461841627274642uL, ped, g);
		}
		catch
		{
		}
	}

	public static void SetRel(int rel, uint a, uint b)
	{
		if (a == 0 || b == 0)
		{
			return;
		}
		try
		{
			Function.Call(13773674009954236333uL, rel, a, b);
		}
		catch
		{
		}
	}

	public static void DisableControl(string input)
	{
		try
		{
			Function.Call(18345895136465843900uL, 0, Hash(input), false);
		}
		catch
		{
		}
	}

	public static bool AddCash(int cents)
	{
		try
		{
			return Function.Call<bool>(13561502708646966817uL, new InputArgument[2]
			{
				cents,
				Hash("ADD_REASON_DEFAULT")
			});
		}
		catch
		{
			return false;
		}
	}

	public unsafe static uint NewRelGroup(string name)
	{
		try
		{
			uint result = 0u;
			PED.ADD_RELATIONSHIP_GROUP(name, &result);
			return result;
		}
		catch
		{
			return 0u;
		}
	}

	public unsafe static float GroundZ(float x, float y, float zGuess)
	{
		try
		{
			float num = 0f;
			if (MISC.GET_GROUND_Z_FOR_3D_COORD(x, y, zGuess + 3f, &num, p4: false) && Math.Abs(num - zGuess) < 15f)
			{
				return num + 0.1f;
			}
		}
		catch
		{
		}
		return zGuess;
	}

	public static int CreatePed(uint model, float x, float y, float z, float heading)
	{
		int num = 0;
		try
		{
			num = PED.CREATE_PED(model, x, y, z, heading, isNetwork: false, bScriptHostPed: false, p7: false, p8: false);
		}
		catch
		{
		}
		if (num != 0)
		{
			try
			{
				PED._SET_RANDOM_OUTFIT_VARIATION(num, p1: true);
			}
			catch
			{
			}
		}
		if (num != 0)
		{
			DspReg.Note(num, model, x, y, z);
		}
		return num;
	}

	public unsafe static void Release(int ped)
	{
		try
		{
			int num = ped;
			ENTITY.SET_ENTITY_AS_NO_LONGER_NEEDED(&num);
		}
		catch
		{
		}
	}

	public static bool IsHuman(int ped)
	{
		try
		{
			return PED.IS_PED_HUMAN(ped);
		}
		catch
		{
			return false;
		}
	}

	public static bool IsPlayer(int ped)
	{
		try
		{
			return PED.IS_PED_A_PLAYER(ped);
		}
		catch
		{
			return true;
		}
	}

	public static bool IsMission(int e)
	{
		try
		{
			return ENTITY.IS_ENTITY_A_MISSION_ENTITY(e);
		}
		catch
		{
			return true;
		}
	}

	public static uint CurrentWeapon(int ped)
	{
		try
		{
			return Function.Call<uint>(9522234623187299755uL, new InputArgument[1] { ped });
		}
		catch
		{
			return 0u;
		}
	}

	public static bool HasWeaponInHand(int ped)
	{
		if (ped == 0 || !Exists(ped))
		{
			return false;
		}
		try
		{
			uint num = CurrentWeapon(ped);
			return num != 0 && num != 2725352035u;
		}
		catch
		{
			return false;
		}
	}

	public static void SetUnarmed(int ped)
	{
		if (!Alive(ped) || IsRagdoll(ped))
		{
			return;
		}
		try
		{
			Function.Call(12535367907453402124uL, ped, 2725352035u, true, 0, false, false);
		}
		catch
		{
		}
	}

	public static bool InCombat(int ped)
	{
		try
		{
			return PED.IS_PED_IN_COMBAT(ped, 0);
		}
		catch
		{
			return true;
		}
	}

	public static bool ModelValid(uint m)
	{
		try
		{
			return m != 0 && STREAMING.IS_MODEL_VALID(m);
		}
		catch
		{
			return false;
		}
	}

	public static void SetOntoMount(int ped, int mount, int seat)
	{
		if (!Alive(ped) || !Exists(mount))
		{
			return;
		}
		try
		{
			Function.Call(184496637685679851uL, ped, mount, seat, true);
		}
		catch
		{
		}
	}

	public unsafe static bool DeleteHorse(int horse)
	{
		if (horse == 0 || !Exists(horse) || IsPlayer(horse))
		{
			return false;
		}
		try
		{
			ENTITY.SET_ENTITY_AS_MISSION_ENTITY(horse, p1: true, p2: true);
			int num = horse;
			PED.DELETE_PED(&num);
			return !Exists(horse);
		}
		catch
		{
			return false;
		}
	}

	public static bool OnMount(int ped)
	{
		try
		{
			return PED.IS_PED_ON_MOUNT(ped);
		}
		catch
		{
			return true;
		}
	}

	public static bool InVehicle(int ped)
	{
		try
		{
			return PED.IS_PED_IN_ANY_VEHICLE(ped, atGetIn: false);
		}
		catch
		{
			return true;
		}
	}

	public static bool OnScreen(int e)
	{
		try
		{
			return ENTITY.IS_ENTITY_ON_SCREEN(e);
		}
		catch
		{
			return true;
		}
	}

	public unsafe static bool DeleteAmbient(int ped)
	{
		if (!Alive(ped) || IsRagdoll(ped) || IsMission(ped) || IsPlayer(ped))
		{
			return false;
		}
		try
		{
			ENTITY.SET_ENTITY_AS_MISSION_ENTITY(ped, p1: true, p2: true);
			int num = ped;
			PED.DELETE_PED(&num);
			return !Exists(ped);
		}
		catch
		{
			return false;
		}
	}

	public static void WalkTo(int ped, float x, float y, float z, float speed)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			TASK.TASK_FOLLOW_NAV_MESH_TO_COORD(ped, x, y, z, speed, 60000, 2f, 0, 0f);
		}
		catch
		{
		}
	}

	public unsafe static bool DeleteLeaver(int ped)
	{
		if (!Alive(ped) || IsRagdoll(ped) || IsPlayer(ped))
		{
			return false;
		}
		try
		{
			ENTITY.SET_ENTITY_AS_MISSION_ENTITY(ped, p1: true, p2: true);
			int num = ped;
			PED.DELETE_PED(&num);
			return !Exists(ped);
		}
		catch
		{
			return false;
		}
	}

	public static int Health(int e)
	{
		try
		{
			return Function.Call<int>(9382835891496796407uL, new InputArgument[1] { e });
		}
		catch
		{
			return 0;
		}
	}

	public static int MaxHealth(int e)
	{
		try
		{
			return Function.Call<int>(1573822666447981628uL, new InputArgument[2] { e, false });
		}
		catch
		{
			return 0;
		}
	}

	public static bool IsBeingHogtied(int ped)
	{
		try
		{
			return Function.Call<bool>(15299778380590375022uL, new InputArgument[1] { ped });
		}
		catch
		{
			return false;
		}
	}

	public static bool IsFleeing(int ped)
	{
		try
		{
			return Function.Call<bool>(13532437319132349570uL, new InputArgument[1] { ped });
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
			return ENTITY.HAS_ENTITY_BEEN_DAMAGED_BY_ENTITY(ped, by, p2: true, p3: true);
		}
		catch
		{
			return false;
		}
	}

	public static void AddClockHours(int h)
	{
		try
		{
			CLOCK.ADD_TO_CLOCK_TIME(h, 0, 0);
		}
		catch
		{
		}
	}

	public static void Weather(string type)
	{
		try
		{
			MISC.SET_WEATHER_TYPE(Hash(type), p1: true, p2: true, transition: true, 0f, p5: false);
		}
		catch
		{
		}
	}

	public static void SetMission(int e)
	{
		if (!Alive(e))
		{
			return;
		}
		try
		{
			ENTITY.SET_ENTITY_AS_MISSION_ENTITY(e, p1: true, p2: true);
		}
		catch
		{
		}
	}

	public static void CanRagdoll(int ped, bool on)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			Function.Call(12765514099411209770uL, ped, on);
		}
		catch
		{
		}
	}

	public static void CombatMove(int ped, int mode)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			PED.SET_PED_COMBAT_MOVEMENT(ped, mode);
		}
		catch
		{
		}
	}

	public static void FleeAttr(int ped, int attr, bool on)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			PED.SET_PED_FLEE_ATTRIBUTES(ped, attr, on);
		}
		catch
		{
		}
	}

	public static void Accuracy(int ped, int v)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			PED.SET_PED_ACCURACY(ped, v);
		}
		catch
		{
		}
	}

	public static void ClearTasksNow(int ped)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			Function.Call(12295758863867781272uL, ped, false, true);
		}
		catch
		{
		}
	}

	public static int AddBlip(int ped, string style, string name)
	{
		if (!Alive(ped))
		{
			return 0;
		}
		try
		{
			int num = Function.Call<int>(2591623878986857569uL, new InputArgument[2]
			{
				Hash(style ?? "BLIP_STYLE_ENEMY"),
				ped
			});
			if (num != 0)
			{
				try
				{
					Function.Call(7362600660482055727uL, num, Hash("BLIP_MODIFIER_MP_HOT_BLIP"));
				}
				catch
				{
				}
				if (!string.IsNullOrEmpty(name))
				{
					try
					{
						Function.Call(11290983183885202434uL, num, name);
					}
					catch
					{
					}
				}
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	public unsafe static void RemoveBlip(int blip)
	{
		if (blip == 0)
		{
			return;
		}
		try
		{
			Function.Call(17493047316979557706uL, new InputArgument((ulong)(long)(IntPtr)(&blip)));
		}
		catch
		{
		}
	}

	public static bool AnimDictExists(string d)
	{
		try
		{
			return Function.Call<bool>(6016603266085754125uL, new InputArgument[1] { d });
		}
		catch
		{
			return false;
		}
	}

	public static void RequestAnimDict(string d)
	{
		try
		{
			Function.Call(12133439210843509940uL, d);
		}
		catch
		{
		}
	}

	public static bool AnimDictLoaded(string d)
	{
		try
		{
			return Function.Call<bool>(2882145328773677258uL, new InputArgument[1] { d });
		}
		catch
		{
			return false;
		}
	}

	public static void RemoveAnimDict(string d)
	{
		try
		{
			Function.Call(5143977534620384582uL, d);
		}
		catch
		{
		}
	}

	public static void PlayAnim(int ped, string dict, string clip, int flags)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			Function.Call(16881741240819145620uL, ped, dict, clip, 4f, -4f, -1, flags, 0f, false, 0, false, new InputArgument(0uL), false);
		}
		catch
		{
		}
	}

	public static void PlayAnimAt(int ped, string dict, string clip, float x, float y, float z, float heading, int flags)
	{
		if (!Alive(ped))
		{
			return;
		}
		try
		{
			Function.Call(9497441865609983755uL, ped, dict, clip, x, y, z, 0f, 0f, heading, 8f, -8f, -1, flags, 0f, 0, 0, 0);
		}
		catch
		{
		}
	}

	public static bool IsPlayingAnim(int e, string dict, string clip)
	{
		if (!Alive(e))
		{
			return false;
		}
		try
		{
			int[] array = new int[4] { 3, 0, 1, 2 };
			foreach (int num in array)
			{
				if (Function.Call<bool>(16061135192370483528uL, new InputArgument[4] { e, dict, clip, num }))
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

	public static void SetInvincible(int e, bool on)
	{
		if (!Alive(e))
		{
			return;
		}
		try
		{
			Function.Call(11944539306005560504uL, e, on);
		}
		catch
		{
		}
	}

	public static void SetCanBeDamaged(int e, bool on)
	{
		if (!Alive(e))
		{
			return;
		}
		try
		{
			Function.Call(938671917463668255uL, e, on);
		}
		catch
		{
		}
	}

	public static void CanRagdollFromPlayer(int p, bool on)
	{
		if (!Alive(p))
		{
			return;
		}
		try
		{
			Function.Call(16111978299072887333uL, p, on);
		}
		catch
		{
		}
	}

	public static void CanBeTargetted(int p, bool on)
	{
		if (!Alive(p))
		{
			return;
		}
		try
		{
			Function.Call(7202820943940500141uL, p, on);
		}
		catch
		{
		}
	}

	public static void BlockEventsOff(int ped, bool on)
	{
		if (!Exists(ped) || IsDead(ped))
		{
			return;
		}
		try
		{
			Function.Call(11496187148832857076uL, ped, on);
		}
		catch
		{
		}
	}

	public unsafe static bool DeleteMine(int ped)
	{
		if (ped == 0 || !Exists(ped) || IsPlayer(ped))
		{
			return false;
		}
		if (IsDead(ped))
		{
			Release(ped);
			return false;
		}
		try
		{
			ENTITY.SET_ENTITY_AS_MISSION_ENTITY(ped, p1: true, p2: true);
			int num = ped;
			PED.DELETE_PED(&num);
			return !Exists(ped);
		}
		catch
		{
			return false;
		}
	}
}

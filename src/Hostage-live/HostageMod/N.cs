using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace HostageMod;

internal static class N
{
	private static readonly ulong NullPtr;

	public static int DeadSkips;

	public const uint UnarmedHash = 2725352035u;

	private static readonly HashSet<int> HideHTracked = new HashSet<int>();

	private static readonly string[] SidearmSlots = new string[10] { "SLOT_REVOLVER_CATTLEMAN", "SLOT_REVOLVER_DOUBLEACTION", "SLOT_REVOLVER_SCHOFIELD", "SLOT_REVOLVER_LEMAT", "SLOT_REVOLVER_NAVY", "SLOT_PISTOL_VOLCANIC", "SLOT_PISTOL_M1899", "SLOT_PISTOL_MAUSER", "SLOT_PISTOL_SEMIAUTO", "SLOT_SHOTGUN_SAWEDOFF" };

	public const ulong TaskFollowOffset = 3479844549214047358uL;

	public const ulong TaskPickupCarriable = 5777768106456599546uL;

	public const ulong CREATE_PED = 15321134921733597150uL;

	public const ulong _SET_RANDOM_OUTFIT_VARIATION = 2898480469501981438uL;

	public static bool DeadNpc(int e)
	{
		if (e == 0)
		{
			return false;
		}
		try
		{
			if (!Function.Call<bool>(14952362603758374565uL, new InputArgument[1] { e }))
			{
				return false;
			}
			if (!Function.Call<bool>(9032848150478474170uL, new InputArgument[1] { e }))
			{
				return false;
			}
			if (e == PlayerPed())
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		DeadSkips++;
		return true;
	}

	public static bool IsPedInWrithe(int ped)
	{
		return Function.Call<bool>(16048248660544706112uL, new InputArgument[1] { ped });
	}

	public static void ClearTasksNow(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12295758863867781272uL, ped, false, true);
		}
	}

	public static void ClearTasks(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(16280297226355339981uL, ped, true, true);
		}
	}

	public static void ClearSecondary(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(1687984505842882311uL, ped);
		}
	}

	public static void KnockOutAndHogtie(int ped, float koOffset, int flags)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(4804324860836235237uL, ped, koOffset, flags);
		}
	}

	public static void HandsUp(int ped, int durationMs, int facePed)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(17503999823725459728uL, ped, durationMs, facePed, -1, 0);
		}
	}

	public static void HandsUpFlags(int ped, int durationMs, int facePed, int flags)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(17503999823725459728uL, ped, durationMs, facePed, -1, flags);
		}
	}

	public static void UpdateHandsUp(int ped, int durationMs)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12218207504077932596uL, ped, durationMs);
		}
	}

	public static void CombatAttr(int ped, int idx, bool on)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(11490816196028522521uL, ped, idx, on);
		}
	}

	public static void PlayAnim(int ped, string dict, string name, int durationMs, int flags, string filter)
	{
		if (!DeadNpc(ped))
		{
			if (string.IsNullOrEmpty(filter))
			{
				Function.Call(16881741240819145620uL, ped, dict, name, 4f, -4f, durationMs, flags, 0f, false, 0, false, new InputArgument(NullPtr), false);
			}
			else
			{
				Function.Call(16881741240819145620uL, ped, dict, name, 4f, -4f, durationMs, flags, 0f, false, 0, false, filter, false);
			}
			PlayerAnimWatchCore.Note(ped, dict, name, durationMs, flags, Game.GameTime);
		}
	}

	public static void StopAnim(int ped, string dict, string name)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(10952532887463698442uL, ped, dict, name, -4f);
		}
	}

	public static void FollowOffset(int ped, int target, Vector3 offset, float speed, float stopRange, bool walkOnly)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(3479844549214047358uL, ped, target, offset.X, offset.Y, offset.Z, speed, -1, stopRange, true, false, walkOnly, false, false, false);
		}
	}

	public static void StandStill(int ped, int ms)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(10492227417279764825uL, ped, ms);
		}
	}

	public static void TurnToFace(int ped, int target, int ms)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(6544360553900626860uL, ped, target, ms, 0f, 0f, 0f);
		}
	}

	public static void MountAnimal(int ped, int mount, int warpTimerMs, int seat)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(10582059692999856518uL, ped, mount, warpTimerMs, seat, 1f, 1, 0, 0);
		}
	}

	public static void DismountAnimal(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(5253780184047534650uL, ped, 0, 0, 0, 0, 0);
		}
	}

	public static void SmartFlee(int ped, int from, float dist)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(2499727468660491277uL, ped, from, dist, -1, 0, 3f, 0);
		}
	}

	public static void CuffPed(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(8755282975637623156uL, ped);
		}
	}

	public static void UncuffPed(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(7440068821593357391uL, ped);
		}
	}

	public static bool IsCuffed(int ped)
	{
		return Function.Call<bool>(8423237306564019845uL, new InputArgument[1] { ped });
	}

	public static void SetHogtieEscapeTimer(int ped, float seconds)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12346929431586771262uL, ped, seconds);
		}
	}

	public static bool IsHogtied(int ped)
	{
		return Function.Call<bool>(4225023839706616697uL, new InputArgument[1] { ped });
	}

	public static bool IsBeingHogtied(int ped)
	{
		return Function.Call<bool>(15299778380590375022uL, new InputArgument[1] { ped });
	}

	public static void TaskHogtieTarget(int ped, int target)
	{
		if (!DeadNpc(ped) && !DeadNpc(target))
		{
			Function.Call(2847008326909406234uL, ped, target);
		}
	}

	public static void PauseWritheBleedout(int ped, bool on)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(10545765671847869126uL, ped, on);
		}
	}

	public static void EnableHandcuffs(int ped, bool on)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(16076435279705359098uL, ped, on, false);
		}
	}

	public static bool IsIntimidated(int ped)
	{
		return Function.Call<bool>(6302676995993906154uL, new InputArgument[1] { ped });
	}

	public static void BlockEvents(int ped, bool on)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(11496187148832857076uL, ped, on);
		}
	}

	public static void KeepTask(int ped, bool on)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(10888921553773003503uL, ped, on);
		}
	}

	public static bool IsHuman(int ped)
	{
		return Function.Call<bool>(13366690418504398749uL, new InputArgument[1] { ped });
	}

	public static bool IsPlayerPed(int ped)
	{
		return Function.Call<bool>(1320482904327632523uL, new InputArgument[1] { ped });
	}

	public static bool IsInCombatWith(int ped, int target)
	{
		return Function.Call<bool>(5213464110014277518uL, new InputArgument[2] { ped, target });
	}

	public static bool IsRagdoll(int ped)
	{
		return Function.Call<bool>(5180522170171546453uL, new InputArgument[1] { ped });
	}

	public static bool IsOnMount(int ped)
	{
		return Function.Call<bool>(5047347065715189086uL, new InputArgument[1] { ped });
	}

	public static bool IsUpright(int ped)
	{
		try
		{
			return IsOnFoot(ped) && !HoldUp.IsLying(ped) && !IsPedInWrithe(ped);
		}
		catch
		{
			return false;
		}
	}

	public static bool IsOnFoot(int ped)
	{
		return Function.Call<bool>(143805665679202738uL, new InputArgument[1] { ped });
	}

	public static int GetMount(int ped)
	{
		return Function.Call<int>(16708666388346900568uL, new InputArgument[1] { ped });
	}

	public static uint RelGroup(int ped)
	{
		return Function.Call<uint>(9060627034653941508uL, new InputArgument[1] { ped });
	}

	public static int SourceOfDeath(int ped)
	{
		return Function.Call<int>(10648961764697600652uL, new InputArgument[1] { ped });
	}

	public static uint CauseOfDeath(int ped)
	{
		return Function.Call<uint>(1657294059935554649uL, new InputArgument[1] { ped });
	}

	public static void Ragdoll(int ped, int minMs, int maxMs)
	{
		if (!DeadNpc(ped))
		{
			Function.Call<bool>(12581363652839441482uL, new InputArgument[7]
			{
				ped,
				minMs,
				maxMs,
				0,
				false,
				false,
				new InputArgument(NullPtr)
			});
		}
	}

	public static int BoneIndex(int ped, int boneId)
	{
		return Function.Call<int>(4558360841545231921uL, new InputArgument[2] { ped, boneId });
	}

	public static bool IsFatallyInjured(int ped)
	{
		return Function.Call<bool>(15580560283690424960uL, new InputArgument[1] { ped });
	}

	public static bool Exists(int e)
	{
		if (e != 0)
		{
			return Function.Call<bool>(15288549665617679991uL, new InputArgument[1] { e });
		}
		return false;
	}

	public static bool IsDead(int e)
	{
		return Function.Call<bool>(9032848150478474170uL, new InputArgument[1] { e });
	}

	public static bool IsPed(int e)
	{
		return Function.Call<bool>(14952362603758374565uL, new InputArgument[1] { e });
	}

	public static bool IsPlayingAnim(int e, string dict, string name)
	{
		return Function.Call<bool>(16061135192370483528uL, new InputArgument[4] { e, dict, name, 3 });
	}

	public static void SetMission(int e)
	{
		if (!DeadNpc(e))
		{
			Function.Call(15859921452270508142uL, e, true, true);
		}
	}

	public unsafe static void NoLongerNeeded(int e)
	{
		int num = e;
		Function.Call(5292243000102721140uL, new InputArgument((ulong)(long)(IntPtr)(&num)));
	}

	public static Vector3 Coords(int e)
	{
		return Function.Call<Vector3>(12136461052684137549uL, new InputArgument[3] { e, true, false });
	}

	public static Vector3 WorldBonePosition(int entity, int boneIndex)
	{
		return Function.Call<Vector3>(9425934025537100965uL, new InputArgument[2] { entity, boneIndex });
	}

	public static int AddHostageBlip(int ped)
	{
		int blip = Function.Call<int>(2591623878986857569uL, new InputArgument[2]
		{
			Hash("BLIP_STYLE_COMPANION"),
			ped
		});
		if (blip != 0)
		{
			Function.Call(7362600660482055727uL, blip, Hash("BLIP_MODIFIER_MP_HOT_BLIP"));
			Function.Call(11290983183885202434uL, blip, "Hostage");
		}
		return blip;
	}

	public unsafe static void RemoveBlip(int blip)
	{
		if (blip != 0)
		{
			Function.Call(17493047316979557706uL, new InputArgument((ulong)(long)(IntPtr)(&blip)));
		}
	}

	public static void RotateProp(int entity, float pitch, float roll, float heading)
	{
		ENTITY.SET_ENTITY_ROTATION(entity, pitch, roll, heading, 2, p5: true);
	}

	public static void MoveProp(int entity, Vector3 point)
	{
		ENTITY.SET_ENTITY_COORDS_NO_OFFSET(entity, point.X, point.Y, point.Z, xAxis: true, yAxis: true, zAxis: true);
	}

	public static void SetCoords(int e, Vector3 p)
	{
		if (!DeadNpc(e))
		{
			Function.Call(469568048723526251uL, e, p.X, p.Y, p.Z, false, false, false, false);
		}
	}

	public static int Health(int e)
	{
		return Function.Call<int>(9382835891496796407uL, new InputArgument[1] { e });
	}

	public static void SetHealth(int e, int hp, int killer)
	{
		if (!DeadNpc(e))
		{
			Function.Call(12404997968566922005uL, e, hp, killer);
		}
	}

	public static void Freeze(int e, bool on)
	{
		if (!DeadNpc(e))
		{
			Function.Call(9051948806067820372uL, e, on);
		}
	}

	public static void Visible(int e, bool on)
	{
		if (!DeadNpc(e))
		{
			Function.Call(1699181957210800431uL, e, on);
		}
	}

	public static void Collision(int e, bool on)
	{
		if (!DeadNpc(e))
		{
			Function.Call(17757554831067003788uL, e, on, false);
		}
	}

	public static void AttachToBone(int child, int parent, int boneIndex, Vector3 pos, Vector3 rot)
	{
		if (!DeadNpc(child))
		{
			Function.Call(7753999234533660383uL, child, parent, boneIndex, pos.X, pos.Y, pos.Z, rot.X, rot.Y, rot.Z, true, true, false, true, 2, true, false, false);
		}
	}

	public static int CarriableState(int e)
	{
		return Function.Call<int>(7030473103003024859uL, new InputArgument[1] { e });
	}

	public static bool IsCarryPickupOrPutdownState(int state)
	{
		switch (state)
		{
		case 4:
		case 5:
		case 6:
		case 7:
			return true;
		case 2:
		case 8:
		case 9:
		case 12:
			return true;
		default:
			return false;
		}
	}

	public static bool IsCarriedByAnyone(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			int st = 0;
			try
			{
				st = CarriableState(ped);
			}
			catch
			{
			}
			if (CarryRelease.CarriedState(st))
			{
				return true;
			}
			int c = 0;
			try
			{
				c = CarrierAsHuman(ped);
			}
			catch
			{
			}
			if (c == 0)
			{
				try
				{
					c = CarrierAsPed(ped);
				}
				catch
				{
				}
			}
			return c != 0;
		}
		catch
		{
			return false;
		}
	}

	public static bool CarryHandsOff(int ped, int player)
	{
		bool pc = false;
		try
		{
			pc = player != 0 && IsCarryingSomething(player);
		}
		catch
		{
		}
		int st = 0;
		bool carrier = false;
		bool dead = false;
		if (ped != 0)
		{
			try
			{
				st = CarriableState(ped);
			}
			catch
			{
			}
			try
			{
				carrier = CarrierAsHuman(ped) != 0 || CarrierAsPed(ped) != 0;
			}
			catch
			{
			}
			try
			{
				dead = !Exists(ped) || IsDead(ped);
			}
			catch
			{
			}
		}
		return CarryRelease.HandsOff(pc, st, carrier, dead);
	}

	public static bool IsCarryingSomething(int ped)
	{
		return Function.Call<bool>(12182780296507596207uL, new InputArgument[1] { ped });
	}

	public static int FirstCarriedEntity(int ped)
	{
		return Function.Call<int>(15566354743653312918uL, new InputArgument[1] { ped });
	}

	public static int CarrierAsHuman(int entity)
	{
		return Function.Call<int>(8738176619952162286uL, new InputArgument[1] { entity });
	}

	public static int CarrierAsPed(int entity)
	{
		return Function.Call<int>(700378362178194644uL, new InputArgument[1] { entity });
	}

	public static bool IsEntityAttached(int e)
	{
		return Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { e });
	}

	public static bool IsPlayerCarryingOrPickingUp(int ped, int player)
	{
		if (ped == 0 || player == 0 || ped == player)
		{
			return false;
		}
		try
		{
			if (!Exists(ped) || !Exists(player))
			{
				return false;
			}
			int state = 0;
			try
			{
				state = CarriableState(ped);
			}
			catch
			{
			}
			if (IsCarryPickupOrPutdownState(state))
			{
				return true;
			}
			try
			{
				int carrier = CarrierAsHuman(ped);
				if (carrier == player)
				{
					return true;
				}
				if (carrier == 0)
				{
					carrier = CarrierAsPed(ped);
					if (carrier == player)
					{
						return true;
					}
				}
			}
			catch
			{
			}
			try
			{
				if (IsCarryingSomething(player))
				{
					int carried = FirstCarriedEntity(player);
					if (carried != 0 && carried == ped)
					{
						return true;
					}
				}
			}
			catch
			{
			}
			try
			{
				if (IsAttachedTo(ped, player) && (IsCarryingSomething(player) || IsCarryPickupOrPutdownState(state)))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static void ReleasePlayerControl()
	{
		try
		{
			Function.Call(5571486630388702592uL, PlayerId(), true, 0, false);
		}
		catch
		{
		}
	}

	public static bool HasWeaponInHand(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (!Exists(ped))
			{
				return false;
			}
			uint w = CurrentWeapon(ped);
			return w != 0 && w != 2725352035u;
		}
		catch
		{
			return false;
		}
	}

	public unsafe static bool HasRealWeaponInHand(int ped, out uint held)
	{
		held = 0u;
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (!Exists(ped))
			{
				return false;
			}
			held = CurrentWeapon(ped);
			if (held == 0 || held == 2725352035u)
			{
				return false;
			}
			uint w = 0u;
			if (!Function.Call<bool>(4217590589943717204uL, new InputArgument[5]
			{
				ped,
				new InputArgument((ulong)(long)(IntPtr)(&w)),
				false,
				0,
				false
			}) || w == 0 || w == 2725352035u)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static void DropHeldWeapon(int ped)
	{
		if (DeadNpc(ped) || ped == 0 || !HasWeaponInHand(ped))
		{
			return;
		}
		try
		{
			DropWeapon(ped);
		}
		catch
		{
		}
		try
		{
			if (HasWeaponInHand(ped))
			{
				SetUnarmed(ped, 2725352035u);
			}
		}
		catch
		{
		}
	}

	public static void SetToRagdoll(int ped, int minMs, int maxMs)
	{
		if (DeadNpc(ped))
		{
			return;
		}
		try
		{
			Function.Call(12581363652839441482uL, ped, minMs, maxMs, 0, false, false, 0);
		}
		catch
		{
		}
	}

	public static uint EntityModel(int e)
	{
		return Function.Call<uint>(15741956411112870757uL, new InputArgument[1] { e });
	}

	public static int ClosestObjectOfType(Vector3 pos, float radius, uint model)
	{
		return Function.Call<int>(16232092507137524585uL, new InputArgument[8] { pos.X, pos.Y, pos.Z, radius, model, false, false, false });
	}

	public static void DetachEntity(int e)
	{
		Function.Call(7263718882564557523uL, e, true, true);
	}

	public static bool IsRopeOrLassoModel(uint model)
	{
		if (model == 0)
		{
			return false;
		}
		string[] array = new string[11]
		{
			"p_cs_lasso01x", "p_lasso02x", "p_cs_nooselasso01x", "p_cs_noose01xb", "p_cs_rope01xb", "p_cs_rope05x", "p_cs_rope06x", "s_ropenoir01x", "p_ropehandyhanger01x", "p_cs_lemoinerope01x",
			"s_hangingtree_ropes01x"
		};
		foreach (string name in array)
		{
			if (model == Hash(name))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsMissionEntity(int e)
	{
		return Function.Call<bool>(1405563946256350161uL, new InputArgument[1] { e });
	}

	public static bool BelongsToThisScript(int e)
	{
		return Function.Call<bool>(7073775680682537778uL, new InputArgument[2] { e, false });
	}

	public unsafe static void DeleteEntity(int e)
	{
		int num = e;
		Function.Call(5535922817165010071uL, new InputArgument((ulong)(long)(IntPtr)(&num)));
	}

	public static int PlayerId()
	{
		return Function.Call<int>(2413539917624349501uL, Array.Empty<InputArgument>());
	}

	public static int PlayerPed()
	{
		return Function.Call<int>(676232123644776160uL, Array.Empty<InputArgument>());
	}

	public static bool IsFreeAiming()
	{
		return Function.Call<bool>(10623875510878457501uL, new InputArgument[1] { PlayerId() });
	}

	public static bool IsAimingAt(int e)
	{
		if (!Function.Call<bool>(10117267415666605349uL, new InputArgument[2]
		{
			PlayerId(),
			e
		}))
		{
			return Function.Call<bool>(2880227729321003642uL, new InputArgument[3]
			{
				PlayerId(),
				e,
				false
			});
		}
		return true;
	}

	public static int ActiveHorse()
	{
		return Function.Call<int>(5114412290720694185uL, new InputArgument[1] { PlayerId() });
	}

	public static void SetUnarmed(int ped, uint unarmedHash)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12535367907453402124uL, ped, unarmedHash, true, 0, false, false);
		}
	}

	public static bool IsMeleeWeapon(uint weapon)
	{
		return Function.Call<bool>(10778103317702656218uL, new InputArgument[1] { weapon });
	}

	public static bool IsArmed(int ped)
	{
		return Function.Call<bool>(14657263401776884081uL, new InputArgument[2] { ped, 7 });
	}

	public static bool AnimDictExists(string d)
	{
		return Function.Call<bool>(6016603266085754125uL, new InputArgument[1] { d });
	}

	public static void RequestAnimDict(string d)
	{
		Function.Call(12133439210843509940uL, d);
	}

	public static bool AnimDictLoaded(string d)
	{
		return Function.Call<bool>(2882145328773677258uL, new InputArgument[1] { d });
	}

	public static void RemoveAnimDict(string d)
	{
		Function.Call(5143977534620384582uL, d);
	}

	public static void RequestModel(uint m)
	{
		Function.Call(18025937035260787760uL, m, false);
	}

	public static bool ModelLoaded(uint m)
	{
		return Function.Call<bool>(1334113017693327798uL, new InputArgument[1] { m });
	}

	public static void ReleaseModel(uint m)
	{
		Function.Call(5393464045162287002uL, m);
	}

	public static int CreateObject(uint model, Vector3 p, bool dynamic)
	{
		return Function.Call<int>(5808896370743568450uL, new InputArgument[9] { model, p.X, p.Y, p.Z, false, false, dynamic, false, false });
	}

	public unsafe static void DeleteObject(int o)
	{
		int num = o;
		OBJECT.DELETE_OBJECT(&num);
	}

	public static int AddRope(Vector3 p, float length)
	{
		return Function.Call<int>(16731672373918347808uL, new InputArgument[18]
		{
			p.X,
			p.Y,
			p.Z,
			0f,
			0f,
			0f,
			length,
			0,
			length + 3f,
			1f,
			1f,
			false,
			true,
			true,
			1.25f,
			true,
			new InputArgument(NullPtr),
			false
		});
	}

	public unsafe static void DeleteRope(int rope)
	{
		int num = rope;
		Function.Call(5959531772662662729uL, new InputArgument((ulong)(long)(IntPtr)(&num)));
	}

	public static bool RopeExists(int rope)
	{
		return Function.Call<bool>(18254295171343707542uL, new InputArgument[1] { rope });
	}

	public static bool RopeBroken(int rope)
	{
		return Function.Call<bool>(8773784791028694911uL, new InputArgument[1] { rope });
	}

	public static void AttachRope(int rope, int ent1, int ent2, Vector3 off1, string bone1)
	{
		Function.Call(5057527693595327044uL, rope, ent1, ent2, off1.X, off1.Y, off1.Z, 0f, 0f, 0f, bone1, new InputArgument(NullPtr));
	}

	public static int AddWristRope(Vector3 p, float length, int ropeType)
	{
		return Function.Call<int>(16731672373918347808uL, new InputArgument[18]
		{
			p.X,
			p.Y,
			p.Z,
			0f,
			0f,
			0f,
			length,
			ropeType,
			length,
			length,
			1f,
			false,
			true,
			true,
			1.25f,
			false,
			new InputArgument(NullPtr),
			false
		});
	}

	public static void AttachRopeBones(int rope, int ent1, int ent2, string bone1, string bone2)
	{
		Function.Call(5057527693595327044uL, rope, ent1, ent2, 0f, 0f, 0f, 0f, 0f, 0f, bone1, bone2);
	}

	public static void DetachRopeFromEntity(int rope, int ent)
	{
		Function.Call(13615228748778988669uL, rope, ent);
	}

	public static void RopeForceLength(int rope, float length)
	{
		Function.Call(14990784799107701531uL, rope, length);
	}

	public static int RopeVertexCount(int rope)
	{
		return Function.Call<int>(3915305126917632181uL, new InputArgument[1] { rope });
	}

	public static Vector3 RopeVertexCoord(int rope, int vertex)
	{
		return Function.Call<Vector3>(16889002791013490253uL, new InputArgument[2] { rope, vertex });
	}

	public static void ActivateRopePhysics(int rope)
	{
		Function.Call(8143371989984347952uL, rope);
	}

	public static void RopeWindingAbility(int rope, string model, float length)
	{
		Function.Call(4351762402719522059uL, rope, new InputArgument(NullPtr), model, length, false);
	}

	public static Vector3 CamRot()
	{
		return Function.Call<Vector3>(167427812476147622uL, new InputArgument[1] { 2 });
	}

	public static Vector3 CamCoord()
	{
		return Function.Call<Vector3>(6436523614448146798uL, Array.Empty<InputArgument>());
	}

	public static uint Hash(string s)
	{
		return Function.Call<uint>(18245216261115531191uL, new InputArgument[1] { s });
	}

	public static ulong VarString(IntPtr literalLabel, IntPtr text)
	{
		return Function.Call<ulong>(18055593637008912569uL, new InputArgument[3]
		{
			10,
			new InputArgument((ulong)literalLabel.ToInt64()),
			new InputArgument((ulong)text.ToInt64())
		});
	}

	public static int PromptBegin()
	{
		return Function.Call<int>(358456065073976345uL, Array.Empty<InputArgument>());
	}

	public static void HideHTick()
	{
		if (!HideHCore.Enabled || HideHTracked.Count == 0)
		{
			return;
		}
		foreach (int hp in HideHTracked)
		{
			try
			{
				Function.Call(8151896636996482542uL, hp, false);
			}
			catch
			{
			}
		}
	}

	public static void PromptEnd(int p)
	{
		Function.Call(17846118901816678585uL, p);
	}

	public static void PromptControl(int p, uint action)
	{
		KatKeys.OnControl(p, action);
		Function.Call(13057390474340368984uL, p, action);
		try
		{
			if (HideHCore.HideNative(HideHCore.Enabled, PromptDraw.KeyOf(action)))
			{
				HideHTracked.Add(p);
			}
			else
			{
				HideHTracked.Remove(p);
			}
		}
		catch
		{
		}
	}

	public static void PromptText(int p, ulong varString)
	{
		Function.Call(6759949783219178967uL, p, new InputArgument(varString));
	}

	public static void PromptHoldMode(int p, int ms)
	{
		KatKeys.OnHold(p, hold: true);
		Function.Call(10666561710547102587uL, p, ms);
	}

	public static void PromptStandardMode(int p, bool releaseMode)
	{
		KatKeys.OnHold(p, hold: false);
		Function.Call(14728554711627559963uL, p, releaseMode);
	}

	public static bool PromptHoldCompleted(int p)
	{
		return KatKeys.HoldDone(p, Function.Call<bool>(16210248389230528023uL, new InputArgument[1] { p }));
	}

	public static void PromptRestart(int p)
	{
		Function.Call(15883164404825607909uL, p);
	}

	public static void PromptPriority(int p, int prio)
	{
		Function.Call(14566036650473906825uL, p, prio);
	}

	public static void PromptTransport(int p, int mode)
	{
		Function.Call(9758819037394658901uL, p, mode);
	}

	public static void PromptVisible(int p, bool on)
	{
		on = KatKeys.Visible(p, on);
		if (on && HideHTracked.Contains(p))
		{
			on = false;
		}
		Function.Call(8151896636996482542uL, p, on);
	}

	public static void PromptEnabled(int p, bool on)
	{
		Function.Call(9948368908310482209uL, p, on);
	}

	public static bool PromptValid(int p)
	{
		return Function.Call<bool>(3779762517737572777uL, new InputArgument[1] { p });
	}

	public static void PromptDelete(int p)
	{
		try
		{
			HideHTracked.Remove(p);
		}
		catch
		{
		}
		KatKeys.OnDelete(p);
		Function.Call(66965263061602137uL, p);
	}

	public static void PromptSetGroup(int p, int group)
	{
		Function.Call(3391724688535625380uL, p, group, 0);
	}

	public static void ActivateGroupThisFrame(int group, ulong varStringTitle)
	{
		Function.Call(14292813145410643495uL, group, new InputArgument(varStringTitle), 1, 0, 0, 0);
	}

	public static bool PromptIsActive(int prompt)
	{
		if (prompt != 0)
		{
			return Function.Call<bool>(6083857518828614095uL, new InputArgument[1] { prompt });
		}
		return false;
	}

	public static void PromptRemoveGroup(int p, int group)
	{
		Function.Call(5643793188101520360uL, p, group);
	}

	public static int TargetPromptGroup(int entity)
	{
		return Function.Call<int>(13228927032456772840uL, new InputArgument[1] { entity });
	}

	public static int GroupActivePage(int group)
	{
		return Function.Call<int>(13978262213139531464uL, new InputArgument[1] { group });
	}

	public static bool ControlActionInPrompt(uint action)
	{
		return Function.Call<bool>(2009046912299164313uL, new InputArgument[1] { action });
	}

	public static bool ControlPressed(uint action)
	{
		return Function.Call<bool>(17555624867233159754uL, new InputArgument[2] { 0, action });
	}

	public static void DisableControl(uint action)
	{
		if (!CtrlWatch.Refuse(action))
		{
			CtrlWatch.Note(action);
			if (!PromptDraw.InUse(action))
			{
				Function.Call(18345895136465843900uL, 0, action, false);
			}
		}
	}

	public static void DisableControlExempt(uint a, string why)
	{
		if (CtrlWatch.MayExempt(a, why))
		{
			CtrlWatch.Note(a);
			if (!PromptDraw.InUse(a))
			{
				Function.Call(18345895136465843900uL, 0, a, false);
			}
		}
	}

	public static bool DisabledJustPressed(uint action)
	{
		return Function.Call<bool>(10497601588777486455uL, new InputArgument[2] { 0, action });
	}

	public static bool DisabledPressed(uint action)
	{
		return Function.Call<bool>(16309926292945926941uL, new InputArgument[2] { 0, action });
	}

	public unsafe static int FreeAimEntity()
	{
		long num = 0L;
		if (!Function.Call<bool>(11998007294941138605uL, new InputArgument[2]
		{
			PlayerId(),
			new InputArgument((ulong)(long)(IntPtr)(&num))
		}))
		{
			return 0;
		}
		return (int)num;
	}

	public unsafe static int TargetEntity()
	{
		long num = 0L;
		if (!Function.Call<bool>(12566799832201078384uL, new InputArgument[2]
		{
			PlayerId(),
			new InputArgument((ulong)(long)(IntPtr)(&num))
		}))
		{
			return 0;
		}
		return (int)num;
	}

	public static bool IsTargettingAnything()
	{
		return Function.Call<bool>(5045657133548527491uL, new InputArgument[1] { PlayerId() });
	}

	public static int MaxHealth(int e)
	{
		return Function.Call<int>(1573822666447981628uL, new InputArgument[2] { e, false });
	}

	public static int Relationship(int a, int b)
	{
		return Function.Call<int>(16980168434936410401uL, new InputArgument[2] { a, b });
	}

	public static Vector3 BoneCoords(int ped, int boneId)
	{
		return Function.Call<Vector3>(1711508347870014286uL, new InputArgument[5] { ped, boneId, 0f, 0f, 0f });
	}

	public static int AttributeRank(int ped, int attr)
	{
		return Function.Call<int>(11873989174166293984uL, new InputArgument[2] { ped, attr });
	}

	public static void CombatPed(int ped, int target)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(17394841866481616004uL, ped, target, 0, 16);
		}
	}

	public static bool IsFleeing(int ped)
	{
		return Function.Call<bool>(13532437319132349570uL, new InputArgument[1] { ped });
	}

	public static bool IsGroupMember(int ped, int group)
	{
		return Function.Call<bool>(11218499898526077329uL, new InputArgument[3] { ped, group, false });
	}

	public static int PlayerGroup()
	{
		return Function.Call<int>(11217113728381725647uL, new InputArgument[1] { PlayerId() });
	}

	public static void Rect(float x, float y, float w, float h, int r, int g, int b, int a)
	{
		Function.Call(4634806931690627109uL, x, y, w, h, r, g, b, a, false, false);
	}

	public static void HolsterForDrag(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12535367907453402124uL, ped, 2725352035u, true, 0, false, false);
		}
	}

	public static bool IsGrappleSidearm(uint weapon)
	{
		if (!Function.Call<bool>(13984505670112785083uL, new InputArgument[1] { weapon }))
		{
			return Function.Call<bool>(15980547593754041014uL, new InputArgument[1] { weapon });
		}
		return true;
	}

	public static uint CurrentWeapon(int ped)
	{
		return Function.Call<uint>(9522234623187299755uL, new InputArgument[1] { ped });
	}

	public static void MaxMoveBlend(int ped, float v)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(4841514138165184074uL, ped, v);
		}
	}

	public static void DesiredMoveBlend(int ped, float v)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(2204559057982395077uL, ped, v);
		}
	}

	public static void PlayAnimAt(int ped, string dict, string name, Vector3 pos, float heading, int durationMs, int flags)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(9497441865609983755uL, ped, dict, name, pos.X, pos.Y, pos.Z, 0f, 0f, heading, 8f, -8f, durationMs, flags, 0f, 0, 0, 0);
			PlayerAnimWatchCore.Note(ped, dict, name, durationMs, flags, Game.GameTime);
		}
	}

	public static void SetHeading(int e, float h)
	{
		if (!DeadNpc(e))
		{
			Function.Call(14928196940603876635uL, e, h);
		}
	}

	public static void SetOntoMount(int ped, int mount, int seat)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(184496637685679851uL, ped, mount, seat, true);
		}
	}

	public static bool IsHorseModel(uint model)
	{
		return Function.Call<bool>(8586703582429571330uL, new InputArgument[1] { model });
	}

	public static uint Model(int e)
	{
		return Function.Call<uint>(15741956411112870757uL, new InputArgument[1] { e });
	}

	public static int RiderOf(int mount)
	{
		return Function.Call<int>(13147959881801325138uL, new InputArgument[2] { mount, true });
	}

	public static bool MountSeatFree(int mount, int seat)
	{
		return Function.Call<bool>(12299609996523457008uL, new InputArgument[2] { mount, seat });
	}

	public static int LastMount(int ped)
	{
		return Function.Call<int>(5515600124389604599uL, new InputArgument[1] { ped });
	}

	public static bool ModelExists(uint m)
	{
		if (Function.Call<bool>(15488924579894460302uL, new InputArgument[1] { m }))
		{
			return Function.Call<bool>(4119823400291471100uL, new InputArgument[1] { m });
		}
		return false;
	}

	public static int BoneIndexByName(int e, string bone)
	{
		return Function.Call<int>(13459728670586049102uL, new InputArgument[2] { e, bone });
	}

	public static void AttachPropToBone(int child, int parent, int boneIndex, Vector3 pos, Vector3 rot)
	{
		Function.Call(7753999234533660383uL, child, parent, boneIndex, pos.X, pos.Y, pos.Z, rot.X, rot.Y, rot.Z, false, false, false, false, 2, true, false, false);
	}

	public static void Detach(int e)
	{
		Function.Call(7263718882564557523uL, e, false, false);
	}

	public static bool IsFalling(int ped)
	{
		return Function.Call<bool>(18127728484137885603uL, new InputArgument[1] { ped });
	}

	public static bool IsGettingUp(int ped)
	{
		return Function.Call<bool>(3059318355911511788uL, new InputArgument[1] { ped });
	}

	public static void ArrestPed(int ped, int target)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(17562252433449906865uL, ped, target);
		}
	}

	public static bool IsArrestingAny(int ped)
	{
		return Function.Call<bool>(12235286601997860133uL, new InputArgument[1] { ped });
	}

	public static void IntoGrapple(int ped, int target, uint style)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(11556024577819507291uL, ped, target, style, 0f, 0f, false, 0);
		}
	}

	public static bool IsBeingGrappled(int ped)
	{
		return Function.Call<bool>(4314394728910750741uL, new InputArgument[1] { ped });
	}

	public static int Grappler(int ped)
	{
		return Function.Call<int>(15039681574686282519uL, new InputArgument[1] { ped });
	}

	public static void GoStraight(int ped, Vector3 p, float moveBlend, float finalHeading, float radius)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(15522596972595670923uL, ped, p.X, p.Y, p.Z, moveBlend, 20000, finalHeading, radius, 0);
		}
	}

	public static void NavTo(int ped, Vector3 p, float moveBlend, float radius, float finalHeading)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(1572784988947265811uL, ped, p.X, p.Y, p.Z, moveBlend, 20000, radius, 0, finalHeading);
		}
	}

	public static uint GrappleStyle(int ped)
	{
		return Function.Call<uint>(8447369359102768099uL, new InputArgument[1] { ped });
	}

	public static void RefreshPedAnimation(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(2452284214444829210uL, ped, true, true);
		}
	}

	public static void SetGrappleStyle(int ped, uint style)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(7137777707690074519uL, ped, style);
		}
	}

	public static void SetGrappleAnim(int ped, uint anim)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(6262750529481154262uL, ped, anim);
		}
	}

	public static void IntoGrappleStyled(int ped, int target)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(11556024577819507291uL, ped, target, 0u, 0f, 0f, true, 0);
		}
	}

	public static int MeleeTarget(int ped)
	{
		return Function.Call<int>(1775519886837546297uL, new InputArgument[1] { ped });
	}

	public static bool IsIncapacitated(int ped)
	{
		return Function.Call<bool>(13138648785673439237uL, new InputArgument[1] { ped });
	}

	public static bool IsGrappling(int ped)
	{
		return Function.Call<bool>(1052122397743473511uL, new InputArgument[1] { ped });
	}

	public static float Speed(int e)
	{
		return Function.Call<float>(18116755416937652097uL, new InputArgument[1] { e });
	}

	public static int DropSearchedWeapon(int ped)
	{
		uint weapon = CurrentWeapon(ped);
		if (weapon == 0 || weapon == 2725352035u)
		{
			weapon = FindHolsteredWeapon(ped);
			if (weapon == 0 || weapon == 2725352035u)
			{
				return 0;
			}
			Function.Call(12535367907453402124uL, ped, weapon, true, 0, false, false);
		}
		return DropAsRealPickup(ped, weapon) ? 1 : 0;
	}

	private static uint FindHolsteredWeapon(int ped)
	{
		string[] sidearmSlots = SidearmSlots;
		foreach (string slot in sidearmSlots)
		{
			uint weapon = Function.Call<uint>(15835981556531239555uL, new InputArgument[2]
			{
				ped,
				Hash(slot)
			});
			if (weapon != 0 && weapon != 2725352035u)
			{
				return weapon;
			}
		}
		return Function.Call<uint>(9548732433391192802uL, new InputArgument[3] { ped, false, false });
	}

	public static void PromptSetGroupTab(int p, int group, int tab)
	{
		Function.Call(3391724688535625380uL, p, group, tab);
	}

	public static void PromptStandardizedHold(int p, uint holdType)
	{
		Function.Call(8414931610529485775uL, p, holdType);
	}

	public static bool PromptStandardCompleted(int p)
	{
		return KatKeys.StandardDone(p, Function.Call<bool>(14495619713002472110uL, new InputArgument[2] { p, 0 }));
	}

	public static bool PromptIsEnabled(int p)
	{
		return Function.Call<bool>(937010267572371240uL, new InputArgument[1] { p });
	}

	public static void ActivateGroupTabs(int group, ulong title, int tabs, int defaultTab)
	{
		Function.Call(14292813145410643495uL, group, new InputArgument(title), tabs, defaultTab, 0, 0);
	}

	public static void ActivateAmbientTabs(int entity, float radius, int group, ulong title, int tabs)
	{
		Function.Call(3556860567750742280uL, entity, radius, 2, tabs, group, new InputArgument(title), 2);
	}

	public static void ActivateAmbientHostageGroup(int entity, float radius, int group, ulong title)
	{
		Function.Call(3556860567750742280uL, entity, radius, 2, 1, group, new InputArgument(title), 2);
	}

	public static void DropWeapon(int ped)
	{
		if (!DeadNpc(ped))
		{
			uint w = 0u;
			try
			{
				w = CurrentWeapon(ped);
			}
			catch
			{
			}
			DropAsRealPickup(ped, w);
		}
	}

	public static bool DropAsRealPickup(int ped, uint w)
	{
		if (ped == 0 || w == 0 || w == 2725352035u)
		{
			return false;
		}
		int ammo = 0;
		try
		{
			ammo = Math.Max(0, AmmoInWeapon(ped, w));
		}
		catch
		{
		}
		try
		{
			Function.Call(2344713528402755814uL, ped, w, 0f, 0.6f, 0f, ammo);
		}
		catch
		{
		}
		bool gone = true;
		try
		{
			gone = !HasWeapon(ped, w);
		}
		catch
		{
		}
		return gone;
	}

	public static void Unhogtie(int ped)
	{
		if (DeadNpc(ped) || ped == 0)
		{
			return;
		}
		try
		{
			Function.Call(8743065421152571448uL, ped, 1, 0u, 0, 0, 0f);
		}
		catch
		{
		}
		try
		{
			if (IsEntityAttached(ped))
			{
				DetachEntity(ped);
			}
		}
		catch
		{
		}
	}

	public static void SetLassoHogtieFlag(int ped, int flag, bool value)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12565047435922562967uL, ped, flag, value);
		}
	}

	public static bool GetPedConfigFlag(int ped, int flag)
	{
		return Function.Call<bool>(9143768600959694099uL, new InputArgument[3] { ped, flag, true });
	}

	public static void SetPedConfigFlag(int ped, int flag, bool value)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(1807067481085428835uL, ped, flag, value);
		}
	}

	public static void ClearGrappleFlag(int ped, int flag)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(16925571592539918911uL, ped, flag);
		}
	}

	public static void SetGrappleAction(int ped, uint action)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(9440064317199868441uL, ped, action);
		}
	}

	public static void ForceMotionState(int ped, uint state)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(17476611774346628554uL, ped, state, false, 0, false);
		}
	}

	public static void ActionDisable(int ped, int flag, bool on)
	{
		if (!DeadNpc(ped))
		{
			if (on)
			{
				Function.Call(13321201129732404627uL, ped, flag);
			}
			else
			{
				Function.Call(10708204898187575133uL, ped, flag);
			}
		}
	}

	public static bool IsAttachedTo(int e, int to)
	{
		return Function.Call<bool>(1534104948450985278uL, new InputArgument[2] { e, to });
	}

	public static void RobPed(int ped, int target)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(8915271253775666139uL, ped, target, 0f, 0, 0);
		}
	}

	public static bool IsBeingRobbed(int ped)
	{
		return Function.Call<bool>(16374974709643152060uL, new InputArgument[3]
		{
			ped,
			PlayerId(),
			false
		});
	}

	public static void AddCash(int cents)
	{
		Function.Call(13561502708646966817uL, cents, Hash("ADD_REASON_DEFAULT"));
	}

	public static float Heading(int e)
	{
		return Function.Call<float>(13992927676108592391uL, new InputArgument[1] { e });
	}

	public static void FleeAttributesOff(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(8116279360099375049uL, ped, 0, false);
			Function.Call(8116279360099375049uL, ped, -1, false);
		}
	}

	public static void PlayAnimBlend(int ped, string dict, string name, int durationMs, int flags, float blendIn, float blendOut)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(16881741240819145620uL, ped, dict, name, blendIn, blendOut, durationMs, flags, 0f, false, 0, false, new InputArgument(NullPtr), false);
			PlayerAnimWatchCore.Note(ped, dict, name, durationMs, flags, Game.GameTime);
		}
	}

	public static bool LoadingScreen()
	{
		return Function.Call<bool>(8202391208449121036uL, Array.Empty<InputArgument>());
	}

	public static bool IsInjured(int ped)
	{
		return Function.Call<bool>(9557445016008013249uL, new InputArgument[1] { ped });
	}

	public static bool HasWeapon(int ped, uint w)
	{
		return Function.Call<bool>(10226742572059207868uL, new InputArgument[4] { ped, w, 0, false });
	}

	public static int AmmoInWeapon(int ped, uint w)
	{
		return Function.Call<int>(97480644549409105uL, new InputArgument[2] { ped, w });
	}

	public static void RemoveWeapon(int ped, uint w)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(5231435679784720824uL, ped, w, true, Hash("REMOVE_REASON_DEFAULT"));
		}
	}

	public static void GiveWeapon(int ped, uint w, int ammo)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(6790264665805897092uL, ped, w, ammo, false, false, 0, false, 0.5f, 1f, Hash("ADD_REASON_DEFAULT"), false, 0f, false);
		}
	}

	public static int DefaultAttach(uint w)
	{
		try
		{
			return Function.Call<int>(7339823705786553547uL, new InputArgument[1] { w });
		}
		catch
		{
			return -1;
		}
	}

	public static int DropWeaponAsPickup(int ped, uint w)
	{
		return DropAsRealPickup(ped, w) ? 1 : 0;
	}

	public static void AddAmmo(int ped, uint w, int ammo)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12794933953719185301uL, ped, w, ammo, Hash("ADD_REASON_DEFAULT"));
		}
	}

	public static uint WeaponInSlot(int ped, uint slot)
	{
		return Function.Call<uint>(15835981556531239555uL, new InputArgument[2] { ped, slot });
	}

	public static uint BestWeapon(int ped)
	{
		return Function.Call<uint>(9548732433391192802uL, new InputArgument[3] { ped, false, false });
	}

	public static void ModifyPedPrompt(int ped, int type, bool mute)
	{
		if (DeadNpc(ped))
		{
			try
			{
				PromptDiag.OnMute(ped, type, mute, ran: false);
				return;
			}
			catch
			{
				return;
			}
		}
		Function.Call(11807092343317153333uL, PlayerId(), ped, type, 1, mute ? 1 : 0);
		try
		{
			PromptDiag.OnMute(ped, type, mute, ran: true);
		}
		catch
		{
		}
	}

	public static void UnmutePedPrompt(int ped, int type)
	{
		if (ped == 0 || !Exists(ped))
		{
			try
			{
				PromptDiag.OnUnmute(ped, type, ran: false);
				return;
			}
			catch
			{
				return;
			}
		}
		Function.Call(11807092343317153333uL, PlayerId(), ped, type, 1, 0);
		try
		{
			PromptDiag.OnUnmute(ped, type, ran: true);
		}
		catch
		{
		}
	}

	public static void PromptAttr(int p, int attr, bool on)
	{
		Function.Call(6201024397942292543uL, p, attr, on);
	}

	public static void PromptSetGroupTab0(int p, int group)
	{
		Function.Call(3391724688535625380uL, p, group, 0);
	}

	public static void AmbientGroupThisFrame(int entity, float dist, int group, string name)
	{
		Function.Call(3556860567750742280uL, entity, dist, 2, 1, group, name ?? "", 0);
	}

	public static bool IsTargetting(int entity)
	{
		return Function.Call<bool>(2880227729321003642uL, new InputArgument[3]
		{
			PlayerId(),
			entity,
			0
		});
	}

	public static bool ControlJustPressed(uint action)
	{
		return Function.Call<bool>(6342219533232326959uL, new InputArgument[2] { 0, action });
	}

	public static bool IsInAnyVehicle(int ped)
	{
		return Function.Call<bool>(11059360085529971211uL, new InputArgument[2] { ped, false });
	}

	public static void LeaveAnyVehicle(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(5786374414059643463uL, ped, 0, 0);
		}
	}

	public static void EmotionalPreset(int ped, string name)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(6646281616506851679uL, ped, name);
		}
	}

	public static void LookAt(int ped, int target, int ms)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(7634936779166218604uL, ped, target, ms, 0, 51, 0);
		}
	}

	public static bool SpeechExists(int ped, string line)
	{
		return Function.Call<bool>(5312448707695254138uL, new InputArgument[3] { ped, line, false });
	}

	public static bool PlayingAnim(int ped, string dict, string name)
	{
		return Function.Call<bool>(16061135192370483528uL, new InputArgument[4] { ped, dict, name, 3 });
	}

	public unsafe static bool Say(int ped, string line, int listener)
	{
		IntPtr name = Marshal.StringToHGlobalAnsi(line);
		IntPtr buf = Marshal.AllocHGlobal(64);
		try
		{
			long* q = (long*)(void*)buf;
			for (int i = 0; i < 8; i++)
			{
				q[i] = 0L;
			}
			*q = name.ToInt64();
			q[1] = 0L;
			q[2] = 0L;
			q[3] = 291934926L;
			q[4] = listener;
			q[5] = 1L;
			return Function.Call<bool>(10233584479118828642uL, new InputArgument[2]
			{
				ped,
				new InputArgument((ulong)buf.ToInt64())
			});
		}
		finally
		{
			Marshal.FreeHGlobal(buf);
			Marshal.FreeHGlobal(name);
		}
	}

	public unsafe static int LastDamageBone(int ped)
	{
		int num = 0;
		try
		{
			if (Function.Call<bool>(15517540603941266588uL, new InputArgument[2]
			{
				ped,
				new InputArgument((ulong)(long)(IntPtr)(&num))
			}) && num != 0)
			{
				return num;
			}
		}
		catch
		{
		}
		return num;
	}

	public static bool IsShooting(int ped)
	{
		try
		{
			return Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { ped });
		}
		catch
		{
			return false;
		}
	}

	public static bool HasBeenDamagedBy(int ped, int by)
	{
		try
		{
			return ENTITY.HAS_ENTITY_BEEN_DAMAGED_BY_ENTITY(ped, by, p2: true, p3: true);
		}
		catch
		{
			try
			{
				return Function.Call<bool>(3320384394uL, new InputArgument[4] { ped, by, true, true });
			}
			catch
			{
				return false;
			}
		}
	}

	public static void ClearLastDamage(int ped)
	{
		if (DeadNpc(ped))
		{
			return;
		}
		try
		{
			Function.Call(2480474378874573448uL, ped);
		}
		catch
		{
		}
	}

	public static bool IsEntityAttachedToAnything(int e)
	{
		try
		{
			return IsEntityAttached(e);
		}
		catch
		{
			return false;
		}
	}

	public unsafe static bool Speak(int ped, string line, int listener)
	{
		if (string.IsNullOrEmpty(line) || ped == 0)
		{
			return false;
		}
		IntPtr name = Marshal.StringToHGlobalAnsi(line);
		IntPtr buf = Marshal.AllocHGlobal(64);
		try
		{
			long* q = (long*)(void*)buf;
			for (int i = 0; i < 8; i++)
			{
				q[i] = 0L;
			}
			*q = name.ToInt64();
			q[1] = 0L;
			q[2] = 0L;
			q[3] = 291934926L;
			q[4] = listener;
			return Function.Call<bool>(10233584479118828642uL, new InputArgument[2]
			{
				ped,
				new InputArgument((ulong)buf.ToInt64())
			});
		}
		catch
		{
			return false;
		}
		finally
		{
			Marshal.FreeHGlobal(buf);
			Marshal.FreeHGlobal(name);
		}
	}

	public static bool InMelee(int ped)
	{
		try
		{
			return Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { ped });
		}
		catch
		{
			return IsGrappling(ped);
		}
	}

	public static bool InMeleeWith(int ped, int target)
	{
		try
		{
			if (InMelee(ped) && MeleeTarget(ped) == target)
			{
				return true;
			}
			if (IsGrappling(ped) && MeleeTarget(ped) == target)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static int TaskStatus(int ped, ulong task)
	{
		try
		{
			return Function.Call<int>(8642898859635411157uL, new InputArgument[2] { ped, task });
		}
		catch
		{
			return 7;
		}
	}

	public static bool TaskRunning(int ped, ulong task)
	{
		return TaskStatus(ped, task) != 7;
	}

	public static void SetRel(int rel, uint a, uint b)
	{
		Function.Call(13773674009954236333uL, rel, a, b);
	}

	public static void SetRelGroup(int ped, uint group)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(14414461841627274642uL, ped, group);
		}
	}

	public static void ClearCombat(int ped)
	{
		if (DeadNpc(ped))
		{
			return;
		}
		try
		{
			Function.Call(11132063835731916420uL, ped);
		}
		catch
		{
		}
		try
		{
			CombatAttr(ped, 5, on: false);
		}
		catch
		{
		}
		try
		{
			CombatAttr(ped, 46, on: false);
		}
		catch
		{
		}
		try
		{
			SetPedConfigFlag(ped, 168, value: true);
		}
		catch
		{
		}
		try
		{
			SetPedConfigFlag(ped, 301, value: false);
		}
		catch
		{
		}
	}

	public static void PickupCarriable(int ped, int entity)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(5777768106456599546uL, ped, entity);
		}
	}

	public static void ClearGroundAnchor(int ped)
	{
		if (DeadNpc(ped) || ped == 0)
		{
			return;
		}
		try
		{
			if (IsEntityAttached(ped))
			{
				DetachEntity(ped);
			}
		}
		catch
		{
		}
		try
		{
			if (IsEntityAttachedToAnything(ped))
			{
				Detach(ped);
			}
		}
		catch
		{
		}
	}

	public static bool IsPickupControl(uint ctrl)
	{
		if (ctrl != Hash("INPUT_PICKUP_CARRIABLE") && ctrl != Hash("INPUT_PICKUP_CARRIABLE2") && ctrl != Hash("INPUT_PICKUP_CARRIABLE_FROM_PARENT") && ctrl != Hash("INPUT_DROP"))
		{
			return ctrl == Hash("INPUT_CARRIABLE_BREAK_FREE");
		}
		return true;
	}

	public static void PromptSetActiveGroup(int group, string title)
	{
		ulong t = PromptDraw.VarString(string.IsNullOrEmpty(title) ? " " : title);
		Function.Call(14292813145410643495uL, group, new InputArgument(t), 1, 0, 0, 0);
	}

	public static int CreatePed(uint model, float x, float y, float z, float heading)
	{
		return Function.Call<int>(15321134921733597150uL, new InputArgument[9] { model, x, y, z, heading, false, false, false, false });
	}

	public static uint GetMetaOutfitHash(int ped)
	{
		try
		{
			return PED._GET_PED_META_OUTFIT_HASH(ped);
		}
		catch
		{
			return 0u;
		}
	}

	public static void EquipMetaOutfit(int ped, uint hash)
	{
		if (ped == 0 || hash == 0)
		{
			return;
		}
		try
		{
			PED._EQUIP_META_PED_OUTFIT(ped, hash);
			PED._UPDATE_PED_VARIATION(ped, p1: false, p2: true, p3: true, p4: true, p5: false);
		}
		catch
		{
		}
	}

	public static void EquipMetaOutfitPreset(int ped, int preset)
	{
		if (ped == 0 || preset < 0)
		{
			return;
		}
		try
		{
			PED._EQUIP_META_PED_OUTFIT_PRESET(ped, preset, p2: false);
		}
		catch
		{
		}
	}
}

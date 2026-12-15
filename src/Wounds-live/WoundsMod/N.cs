using System;
using System.Collections.Generic;
using RDR2.Math;
using RDR2.Native;

namespace WoundsMod;

internal static class N
{
	private static readonly ulong NullPtr = 0uL;

	internal static readonly ulong NullPtrArg = 0uL;

	private static readonly uint[] GunGroups = new uint[8]
	{
		CaliberTable.Joaat("GROUP_PISTOL"),
		CaliberTable.Joaat("GROUP_REVOLVER"),
		CaliberTable.Joaat("GROUP_REPEATER"),
		CaliberTable.Joaat("GROUP_RIFLE"),
		CaliberTable.Joaat("GROUP_SNIPER"),
		CaliberTable.Joaat("GROUP_SNIPERRIFLE"),
		CaliberTable.Joaat("GROUP_SHOTGUN"),
		CaliberTable.Joaat("GROUP_BOW")
	};

	public static int DeadSkips;

	public static readonly HashSet<int> NoUi = new HashSet<int>();

	private static int _noUiNext = 2129526785;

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

	public static int EventCount(int group)
	{
		return Function.Call<int>(6694845320076351304uL, new InputArgument[1] { group });
	}

	public static uint EventAt(int group, int i)
	{
		return Function.Call<uint>(12132241391689398294uL, new InputArgument[2] { group, i });
	}

	public unsafe static bool EventData(int group, int index, ulong* buffer, int fields)
	{
		return SCRIPTS.GET_EVENT_DATA(group, index, buffer, fields);
	}

	public unsafe static int LastDamageBone(int ped)
	{
		int num = 0;
		bool flag = false;
		try
		{
			flag = Function.Call<bool>(15517540603941266588uL, new InputArgument[2]
			{
				ped,
				new InputArgument((ulong)(long)(IntPtr)(&num))
			});
		}
		catch
		{
			flag = false;
		}
		if (num != 0)
		{
			return num;
		}
		try
		{
			if (PED.GET_PED_LAST_DAMAGE_BONE(ped, &num) && num != 0)
			{
				return num;
			}
		}
		catch
		{
		}
		if (!flag)
		{
			return 0;
		}
		return num;
	}

	public static Vector3 BoneCoords(int ped, int boneId)
	{
		return Function.Call<Vector3>(1711508347870014286uL, new InputArgument[5] { ped, boneId, 0f, 0f, 0f });
	}

	public unsafe static bool LastImpact(int shooter, out Vector3 v)
	{
		float* ptr = stackalloc float[6];
		for (int i = 0; i < 6; i++)
		{
			ptr[i] = 0f;
		}
		bool result = Function.Call<bool>(7803898169126431682uL, new InputArgument[2]
		{
			shooter,
			new InputArgument((ulong)(long)(IntPtr)ptr)
		});
		v = new Vector3(*ptr, ptr[2], ptr[4]);
		return result;
	}

	public static uint HeldWeapon(int ped)
	{
		return Function.Call<uint>(9522234623187299755uL, new InputArgument[1] { ped });
	}

	public static bool IsMeleeWeapon(uint weapon)
	{
		return Function.Call<bool>(10778103317702656218uL, new InputArgument[1] { weapon });
	}

	public static uint WeaponGroup(uint weapon)
	{
		if (weapon == 0)
		{
			return 0u;
		}
		try
		{
			return Function.Call<uint>(17134530591469469477uL, new InputArgument[1] { weapon });
		}
		catch
		{
			return 0u;
		}
	}

	public static bool IsProjectileWeapon(uint weapon)
	{
		if (weapon != 0)
		{
			return Array.IndexOf(GunGroups, WeaponGroup(weapon)) >= 0;
		}
		return false;
	}

	public static bool IsFirearmOrBow(uint weapon)
	{
		return IsProjectileWeapon(weapon);
	}

	public static bool IsHuman(int ped)
	{
		return Function.Call<bool>(13366690418504398749uL, new InputArgument[1] { ped });
	}

	public static bool IsPlayerPed(int ped)
	{
		return Function.Call<bool>(1320482904327632523uL, new InputArgument[1] { ped });
	}

	public static bool IsInWrithe(int ped)
	{
		return Function.Call<bool>(16048248660544706112uL, new InputArgument[1] { ped });
	}

	public static bool IsHogtied(int ped)
	{
		return Function.Call<bool>(4225023839706616697uL, new InputArgument[1] { ped });
	}

	public static bool IsBeingHogtied(int ped)
	{
		return Function.Call<bool>(15299778380590375022uL, new InputArgument[1] { ped });
	}

	public static bool IsFatallyInjured(int ped)
	{
		return Function.Call<bool>(15580560283690424960uL, new InputArgument[1] { ped });
	}

	public static bool IsInjured(int ped)
	{
		return Function.Call<bool>(9557445016008013249uL, new InputArgument[1] { ped });
	}

	public static bool IsIncapacitated(int ped)
	{
		return Function.Call<bool>(13138648785673439237uL, new InputArgument[1] { ped });
	}

	public static bool IsRagdoll(int ped)
	{
		return Function.Call<bool>(5180522170171546453uL, new InputArgument[1] { ped });
	}

	public static bool IsOnMount(int ped)
	{
		return Function.Call<bool>(5047347065715189086uL, new InputArgument[1] { ped });
	}

	public static int Grappler(int ped)
	{
		return Function.Call<int>(15039681574686282519uL, new InputArgument[1] { ped });
	}

	public static bool IsGettingUp(int ped)
	{
		return Function.Call<bool>(3059318355911511788uL, new InputArgument[1] { ped });
	}

	public static int CarriableState(int e)
	{
		return Function.Call<int>(7030473103003024859uL, new InputArgument[1] { e });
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
		return KoStatusRule0962.Running(TaskStatus(ped, task), task == 17943510727269112360uL || task == 4804324860836235237L);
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

	public static void SetLassoHogtieFlag(int ped, int flag, bool value)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12565047435922562967uL, ped, flag, value);
		}
	}

	public static void KnockedOutRaw(int ped, bool permanently)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(17943510727269112360uL, ped, 0f, permanently);
		}
	}

	public static bool IsSwimming(int ped)
	{
		return Function.Call<bool>(11376980390135051458uL, new InputArgument[1] { ped });
	}

	public static bool IsShooting(int ped)
	{
		return Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { ped });
	}

	public static bool IsInVehicle(int ped)
	{
		return Function.Call<bool>(11059360085529971211uL, new InputArgument[2] { ped, false });
	}

	public static void PauseWritheBleedout(int ped, bool on)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(10545765671847869126uL, ped, on);
		}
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

	public static void MaxMoveBlend(int ped, float v)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(4841514138165184074uL, ped, v);
		}
	}

	public static void SetAccuracy(int ped, int a)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(8858501697828937398uL, ped, a);
		}
	}

	public static int GetAccuracy(int ped)
	{
		return Function.Call<int>(4032038155253976278uL, new InputArgument[1] { ped });
	}

	public static void Ragdoll(int ped, int minMs, int maxMs)
	{
		if (!DeadNpc(ped) && !WoundsScript.PostureBlocks(ped))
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

	public static void Resurrect(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(8195582117541601333uL, ped);
		}
	}

	public static void ResurrectRaw(int ped)
	{
		Function.Call(8195582117541601333uL, ped);
	}

	public static void ReviveInjuredRaw(int ped)
	{
		Function.Call(10199190270953494990uL, ped);
	}

	public static void ReviveInjured(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(10199190270953494990uL, ped);
		}
	}

	public static void ChangeStamina(int ped, float amount)
	{
		if (!DeadNpc(ped))
		{
			Function.Call<bool>(14111105107100199838uL, new InputArgument[2] { ped, amount });
		}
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

	public static void PlayAnim(int ped, string dict, string name, int durationMs, int flags)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(16881741240819145620uL, ped, dict, name, 4f, -4f, durationMs, flags, 0f, false, 0, false, new InputArgument(NullPtr), false);
		}
	}

	public static void StopAnim(int ped, string dict, string name)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(10952532887463698442uL, ped, dict, name, -4f);
		}
	}

	public static void KnockedOut(int ped, bool permanently)
	{
		if (DeadNpc(ped) || WoundsScript.PostureBlocks(ped))
		{
			return;
		}
		try
		{
			if (IsRagdoll(ped) || IsHogtied(ped) || IsGettingUp(ped) || TaskRunning(ped, 17943510727269112360uL) || TaskRunning(ped, 4804324860836235237uL))
			{
				return;
			}
		}
		catch
		{
		}
		Function.Call(17943510727269112360uL, ped, 0f, permanently);
	}

	public static void KnockOutAndHogtie(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(4804324860836235237uL, ped, 0f, 1);
		}
	}

	public static void SetHogtieEscapeTimer(int ped, float seconds)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(12346929431586771262uL, ped, seconds);
		}
	}

	public static void Wander(int ped)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(13518926983824632347uL, ped, 10f, 10);
		}
	}

	public static void TurnToFace(int ped, int target, int ms)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(6544360553900626860uL, ped, target, ms, 0f, 0f, 0f);
		}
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

	public static Vector3 Coords(int e)
	{
		return Function.Call<Vector3>(12136461052684137549uL, new InputArgument[3] { e, true, false });
	}

	public static int Health(int e)
	{
		return Function.Call<int>(9382835891496796407uL, new InputArgument[1] { e });
	}

	public static int MaxHealth(int e)
	{
		return Function.Call<int>(1573822666447981628uL, new InputArgument[2] { e, false });
	}

	public static void SetHealth(int e, int hp, int killer)
	{
		if (!DeadNpc(e))
		{
			Function.Call(12404997968566922005uL, e, hp, killer);
		}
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

	public static bool IsMissionEntity(int e)
	{
		return Function.Call<bool>(1405563946256350161uL, new InputArgument[1] { e });
	}

	public static bool BelongsToThisScript(int e)
	{
		return Function.Call<bool>(7073775680682537778uL, new InputArgument[2] { e, false });
	}

	public static bool IsPlayingAnim(int e, string dict, string name)
	{
		return Function.Call<bool>(16061135192370483528uL, new InputArgument[4] { e, dict, name, 3 });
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

	public static bool IsAimingAt(int player, int e)
	{
		if (!Function.Call<bool>(10117267415666605349uL, new InputArgument[2] { player, e }))
		{
			return Function.Call<bool>(2880227729321003642uL, new InputArgument[3] { player, e, false });
		}
		return true;
	}

	public static bool DamagedBy(int victim, int by)
	{
		return Function.Call<bool>(8894182567935454342uL, new InputArgument[4] { victim, by, true, true });
	}

	public static bool DamagedByAnyPed(int victim)
	{
		return Function.Call<bool>(11039705615375194238uL, new InputArgument[1] { victim });
	}

	public static bool DamagedByAnyObject(int victim)
	{
		try
		{
			return Function.Call<bool>(8339389120057779110uL, new InputArgument[1] { victim });
		}
		catch
		{
			return false;
		}
	}

	public static bool DamagedByWeapon(int victim, uint weaponHash, int weaponType)
	{
		try
		{
			return Function.Call<bool>(15920344584819213348uL, new InputArgument[3] { victim, weaponHash, weaponType });
		}
		catch
		{
			return false;
		}
	}

	public static bool DamagedByMelee(int victim)
	{
		return DamagedByWeapon(victim, 0u, 1);
	}

	public static bool DamagedByAnyWeapon(int victim)
	{
		return DamagedByWeapon(victim, 0u, 2);
	}

	public static bool DamagedByGun(int victim)
	{
		if (DamagedByWeapon(victim, 0u, 2) && !DamagedByWeapon(victim, 0u, 1))
		{
			return true;
		}
		uint[] gunGroups = GunGroups;
		foreach (uint weaponHash in gunGroups)
		{
			if (DamagedByWeapon(victim, weaponHash, 0))
			{
				return true;
			}
		}
		return false;
	}

	public static uint FindDamagingWeapon(int victim, CaliberTable table)
	{
		if (table == null)
		{
			return 0u;
		}
		foreach (KeyValuePair<uint, Caliber> weapon in table.Weapons)
		{
			if (weapon.Key != 0 && DamagedByWeapon(victim, weapon.Key, 0))
			{
				return weapon.Key;
			}
		}
		return 0u;
	}

	public static bool DamagedByWeaponRecently(int victim, uint weaponHash, int ms)
	{
		try
		{
			return Function.Call<bool>(11397868949467717406uL, new InputArgument[3] { victim, weaponHash, ms });
		}
		catch
		{
			return false;
		}
	}

	public static bool DamagedByFire(int e)
	{
		try
		{
			if (Function.Call<bool>(11836943692687985042uL, new InputArgument[1] { e }))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (Function.Call<bool>(2006287052574129214uL, new InputArgument[1] { e }))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool IsAnimal(int e)
	{
		try
		{
			return Function.Call<bool>(11101389698500945449uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	public static int SourceOfDeath(int ped)
	{
		return Function.Call<int>(10648961764697600652uL, new InputArgument[1] { ped });
	}

	public static uint CauseOfDeath(int ped)
	{
		return Function.Call<uint>(1657294059935554649uL, new InputArgument[1] { ped });
	}

	public static bool LoadingScreen()
	{
		return Function.Call<bool>(8202391208449121036uL, Array.Empty<InputArgument>());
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

	public static void CamShake(string name, float intensity)
	{
		Function.Call(15686911915870782761uL, name, intensity);
	}

	public static void StopCamShake(string name)
	{
		Function.Call(4793378458792984678uL, name, true);
	}

	public static void PostFx(string name)
	{
		Function.Call(4684433203668451423uL, name);
	}

	public static void StopPostFx(string name)
	{
		Function.Call(13041707943063647124uL, name);
	}

	public static bool PostFxRunning(string name)
	{
		return Function.Call<bool>(5337397252959029771uL, new InputArgument[1] { name });
	}

	public static void Pain(int ped, int id)
	{
		if (!DeadNpc(ped))
		{
			Function.Call(13590422653806206188uL, ped, id, 1f, false, false);
		}
	}

	public static uint Hash(string s)
	{
		return Function.Call<uint>(18245216261115531191uL, new InputArgument[1] { s });
	}

	public static int MsPerGameMinute()
	{
		return Function.Call<int>(16486425971063385170uL, Array.Empty<InputArgument>());
	}

	public static float Speed(int e)
	{
		return Function.Call<float>(18116755416937652097uL, new InputArgument[1] { e });
	}

	public static bool IsOnFoot(int ped)
	{
		return Function.Call<bool>(143805665679202738uL, new InputArgument[1] { ped });
	}

	public static bool InMelee(int ped)
	{
		return Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { ped });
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

	public static int PromptBeginNoUi()
	{
		int num = _noUiNext++;
		NoUi.Add(num);
		return num;
	}

	public static int PromptBegin()
	{
		return Function.Call<int>(358456065073976345uL, Array.Empty<InputArgument>());
	}

	public static void PromptEnd(int p)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(17846118901816678585uL, p);
		}
	}

	public static void PromptControl(int p, uint action)
	{
		if (!NoUi.Contains(p))
		{
			KatKeys.OnControl(p, action);
			Function.Call(13057390474340368984uL, p, action);
		}
	}

	public static void PromptText(int p, ulong varString)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(6759949783219178967uL, p, new InputArgument(varString));
		}
	}

	public static void PromptHoldMode(int p, int ms)
	{
		KatKeys.OnHold(p, hold: true);
		if (!NoUi.Contains(p))
		{
			Function.Call(10666561710547102587uL, p, ms);
		}
	}

	public static bool PromptHoldCompleted(int p)
	{
		if (NoUi.Contains(p))
		{
			return false;
		}
		return KatKeys.HoldDone(p, Function.Call<bool>(16210248389230528023uL, new InputArgument[1] { p }));
	}

	public static void PromptStandardMode(int p, bool releaseMode)
	{
		KatKeys.OnHold(p, hold: false);
		if (!NoUi.Contains(p))
		{
			Function.Call(14728554711627559963uL, p, releaseMode);
		}
	}

	public static void PromptStandardizedHold(int p, uint holdType)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(8414931610529485775uL, p, holdType);
		}
	}

	public static bool PromptStandardCompleted(int p)
	{
		if (NoUi.Contains(p))
		{
			return KatKeys.StandardDone(p, native: false);
		}
		return KatKeys.StandardDone(p, Function.Call<bool>(14495619713002472110uL, new InputArgument[2] { p, 0 }));
	}

	public static void PromptRestart(int p)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(15883164404825607909uL, p);
		}
	}

	public static void PromptPriority(int p, int prio)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(14566036650473906825uL, p, prio);
		}
	}

	public static void PromptTransport(int p, int mode)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(9758819037394658901uL, p, mode);
		}
	}

	public static void PromptVisible(int p, bool on)
	{
		if (!NoUi.Contains(p))
		{
			on = KatKeys.Visible(p, on);
			Function.Call(8151896636996482542uL, p, on);
		}
	}

	public static void PromptEnabled(int p, bool on)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(9948368908310482209uL, p, on);
		}
	}

	public static bool PromptValid(int p)
	{
		if (NoUi.Contains(p))
		{
			return true;
		}
		return Function.Call<bool>(3779762517737572777uL, new InputArgument[1] { p });
	}

	public static void PromptDelete(int p)
	{
		KatKeys.OnDelete(p);
		if (!NoUi.Remove(p))
		{
			Function.Call(66965263061602137uL, p);
		}
	}

	public static bool ControlActionInPrompt(uint action)
	{
		return Function.Call<bool>(2009046912299164313uL, new InputArgument[1] { action });
	}

	public static void PromptSetGroup(int p, int group)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(3391724688535625380uL, p, group, 0);
		}
	}

	public static void PromptRemoveGroup(int p, int group)
	{
		if (!NoUi.Contains(p))
		{
			Function.Call(5643793188101520360uL, p, group);
		}
	}

	public static int TargetPromptGroup(int entity)
	{
		return Function.Call<int>(13228927032456772840uL, new InputArgument[1] { entity });
	}

	public static int GroupActivePage(int group)
	{
		return Function.Call<int>(13978262213139531464uL, new InputArgument[1] { group });
	}

	public static void ActivateGroupThisFrame(int group, ulong varStringTitle)
	{
		Function.Call(14292813145410643495uL, group, new InputArgument(varStringTitle), 1, 0, 0, 0);
	}

	public static bool PromptIsActive(int p)
	{
		if (NoUi.Contains(p))
		{
			return false;
		}
		return Function.Call<bool>(6083857518828614095uL, new InputArgument[1] { p });
	}

	public static bool DisabledPressed(uint action)
	{
		return Function.Call<bool>(16309926292945926941uL, new InputArgument[2] { 0, action });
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
}

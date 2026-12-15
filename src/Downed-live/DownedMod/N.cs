using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using RDR2.Math;
using RDR2.Native;

namespace DownedMod;

internal static class N
{
	private static readonly ulong NullPtr;

	private static bool _focusWas = true;

	private static int _focusBackAt = int.MinValue;

	private static int _ignLogAt = int.MinValue;

	public static int DeadSkips;

	public static int HandsOffSkips;

	[ThreadStatic]
	public static bool Restoring;

	private static Func<int, bool> _handsOff;

	private static int _handsOffAt = 0;

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

	public static bool WoundsHandsOff(int e)
	{
		int tickCount = Environment.TickCount;
		bool num;
		if (_handsOff != null)
		{
			if (tickCount - _handsOffAt <= 30000)
			{
				num = tickCount < _handsOffAt;
				goto IL_0041;
			}
		}
		else if (tickCount - _handsOffAt <= 2000)
		{
			num = tickCount < _handsOffAt;
			goto IL_0041;
		}
		goto IL_0043;
		IL_0041:
		if (num)
		{
			goto IL_0043;
		}
		goto IL_006d;
		IL_006d:
		if (_handsOff == null)
		{
			return false;
		}
		try
		{
			return _handsOff(e);
		}
		catch
		{
			return false;
		}
		IL_0043:
		_handsOffAt = tickCount;
		try
		{
			_handsOff = AppDomain.CurrentDomain.GetData("WoundsMod.v1.HandsOff") as Func<int, bool>;
		}
		catch
		{
			_handsOff = null;
		}
		goto IL_006d;
	}

	public static bool DeadNpc(int e)
	{
		if (e == 0 || Restoring)
		{
			return false;
		}
		bool flag;
		try
		{
			if (!Function.Call<bool>(14952362603758374565uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) }))
			{
				return false;
			}
			if (e == PlayerPed())
			{
				return false;
			}
			flag = Function.Call<bool>(9032848150478474170uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		catch
		{
			return false;
		}
		if (flag)
		{
			DeadSkips++;
			return true;
		}
		if (WoundsHandsOff(e))
		{
			HandsOffSkips++;
			return true;
		}
		return false;
	}

	public static bool GameFocused()
	{
		bool flag;
		try
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			uint pid = 0u;
			if (foregroundWindow != IntPtr.Zero)
			{
				GetWindowThreadProcessId(foregroundWindow, out pid);
			}
			flag = foregroundWindow != IntPtr.Zero && pid == (uint)Process.GetCurrentProcess().Id;
		}
		catch
		{
			flag = false;
		}
		int tickCount = Environment.TickCount;
		if (flag && !_focusWas)
		{
			_focusBackAt = tickCount;
		}
		_focusWas = flag;
		if (flag)
		{
			if (_focusBackAt != int.MinValue && tickCount - _focusBackAt < 400)
			{
				return tickCount < _focusBackAt;
			}
			return true;
		}
		return false;
	}

	public static bool KeyDown(int vk)
	{
		bool flag;
		try
		{
			flag = (GetAsyncKeyState(vk) & 0x8000) != 0;
		}
		catch
		{
			return false;
		}
		if (!flag)
		{
			return false;
		}
		if (GameFocused())
		{
			return true;
		}
		int tickCount = Environment.TickCount;
		if (_ignLogAt == int.MinValue || tickCount - _ignLogAt > 1500 || tickCount < _ignLogAt)
		{
			_ignLogAt = tickCount;
			try
			{
				Log.Info("raw key 0x" + vk.ToString("X2") + " IGNORED - RDR2 is not the focused window");
			}
			catch
			{
			}
		}
		return false;
	}

	public static int PlayerId()
	{
		return Function.Call<int>(2413539917624349501uL, Array.Empty<InputArgument>());
	}

	public static int PlayerPed()
	{
		return Function.Call<int>(676232123644776160uL, Array.Empty<InputArgument>());
	}

	public static void SetPlayerInvincible(bool on)
	{
		Function.Call(18356368383150082834uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(PlayerId()),
			(InputArgument)(on)
		});
	}

	public static bool PlayerInvincible()
	{
		return Function.Call<bool>(917550342422912078uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(PlayerId()) });
	}

	public static void EveryoneIgnorePlayer(bool on)
	{
		Function.Call(3774872416889976914uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(PlayerId()),
			(InputArgument)(on)
		});
	}

	public static void ClearWantedLevel()
	{
		Function.Call(5641771649805875878uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(PlayerId()) });
	}

	public static bool Exists(int e)
	{
		if (e != 0)
		{
			return Function.Call<bool>(15288549665617679991uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
		}
		return false;
	}

	public static bool IsDead(int e)
	{
		return Function.Call<bool>(9032848150478474170uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
	}

	public static Vector3 Coords(int e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return Function.Call<Vector3>(12136461052684137549uL, (InputArgument[])(object)new InputArgument[3]
		{
			(InputArgument)(e),
			(InputArgument)(true),
			(InputArgument)(false)
		});
	}

	public static void SetCoords(int e, float x, float y, float z)
	{
		if (!DeadNpc(e))
		{
			Function.Call(469568048723526251uL, (InputArgument[])(object)new InputArgument[8]
			{
				(InputArgument)(e),
				(InputArgument)(x),
				(InputArgument)(y),
				(InputArgument)(z),
				(InputArgument)(false),
				(InputArgument)(false),
				(InputArgument)(false),
				(InputArgument)(false)
			});
		}
	}

	public static void SetCoordsNoOffset(int e, float x, float y, float z)
	{
		if (!DeadNpc(e))
		{
			Function.Call(2565419363613909893uL, (InputArgument[])(object)new InputArgument[7]
			{
				(InputArgument)(e),
				(InputArgument)(x),
				(InputArgument)(y),
				(InputArgument)(z),
				(InputArgument)(false),
				(InputArgument)(false),
				(InputArgument)(false)
			});
		}
	}

	public static float Heading(int e)
	{
		return Function.Call<float>(13992927676108592391uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
	}

	public static void SetHeading(int e, float h)
	{
		if (!DeadNpc(e))
		{
			Function.Call(14928196940603876635uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(e),
				(InputArgument)(h)
			});
		}
	}

	public static int Health(int e)
	{
		return Function.Call<int>(9382835891496796407uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
	}

	public static int MaxHealth(int e)
	{
		return Function.Call<int>(1573822666447981628uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(e),
			(InputArgument)(false)
		});
	}

	public static void SetHealth(int e, int hp)
	{
		if (!DeadNpc(e))
		{
			Function.Call(12404997968566922005uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(e),
				(InputArgument)(hp),
				(InputArgument)(0)
			});
		}
	}

	public static void SetInvincible(int e, bool on)
	{
		if (!DeadNpc(e))
		{
			Function.Call(11944539306005560504uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(e),
				(InputArgument)(on)
			});
		}
	}

	public static uint Model(int e)
	{
		return Function.Call<uint>(15741956411112870757uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
	}

	public static void SetMission(int e)
	{
		if (!DeadNpc(e))
		{
			Function.Call(15859921452270508142uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(e),
				(InputArgument)(true),
				(InputArgument)(true)
			});
		}
	}

	public unsafe static void NoLongerNeeded(int e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		int num = e;
		Function.Call(5292243000102721140uL, (InputArgument[])(object)new InputArgument[1]
		{
			new InputArgument((ulong)(long)(IntPtr)(&num))
		});
	}

	public static bool IsPlayingAnim(int e, string dict, string name)
	{
		return Function.Call<bool>(16061135192370483528uL, (InputArgument[])(object)new InputArgument[4]
		{
			(InputArgument)(e),
			(InputArgument)(dict),
			(InputArgument)(name),
			(InputArgument)(3)
		});
	}

	public static bool ClearLos(int a, int b)
	{
		return Function.Call<bool>(18221554983472701868uL, (InputArgument[])(object)new InputArgument[3]
		{
			(InputArgument)(a),
			(InputArgument)(b),
			(InputArgument)(17)
		});
	}

	public static bool IsHuman(int p)
	{
		return Function.Call<bool>(13366690418504398749uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool IsRagdoll(int p)
	{
		return Function.Call<bool>(5180522170171546453uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool IsInWrithe(int p)
	{
		return Function.Call<bool>(16048248660544706112uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool IsOnMount(int p)
	{
		return Function.Call<bool>(5047347065715189086uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool IsInVehicle(int p)
	{
		return Function.Call<bool>(11059360085529971211uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(false)
		});
	}

	public static bool IsSwimming(int p)
	{
		return Function.Call<bool>(11376980390135051458uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool IsHogtied(int p)
	{
		return Function.Call<bool>(4225023839706616697uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool IsInjured(int p)
	{
		return Function.Call<bool>(9557445016008013249uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool IsFatallyInjured(int p)
	{
		return Function.Call<bool>(15580560283690424960uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool IsFleeing(int p)
	{
		return Function.Call<bool>(13532437319132349570uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static bool InCombatWith(int p, int target)
	{
		return Function.Call<bool>(5213464110014277518uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(target)
		});
	}

	public static bool IsArmed(int p)
	{
		return Function.Call<bool>(14657263401776884081uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(4)
		});
	}

	public static bool IsFacing(int p, int other, float angle)
	{
		return Function.Call<bool>(15498656372762106531uL, (InputArgument[])(object)new InputArgument[3]
		{
			(InputArgument)(p),
			(InputArgument)(other),
			(InputArgument)(angle)
		});
	}

	public static bool IsStealthy(int p)
	{
		return Function.Call<bool>(8947185480862490559uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static int Relationship(int a, int b)
	{
		return Function.Call<int>(16980168434936410401uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(a),
			(InputArgument)(b)
		});
	}

	public static uint RelGroup(int p)
	{
		return Function.Call<uint>(9060627034653941508uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static void SetRelGroup(int p, uint g)
	{
		if (!DeadNpc(p))
		{
			Function.Call(14414461841627274642uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(p),
				(InputArgument)(g)
			});
		}
	}

	public static int AttributeRank(int p, int idx)
	{
		return Function.Call<int>(11873989174166293984uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(idx)
		});
	}

	public static void Ragdoll(int p, int minMs, int maxMs)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		if (!DeadNpc(p))
		{
			Function.Call<bool>(12581363652839441482uL, (InputArgument[])(object)new InputArgument[7]
			{
				(InputArgument)(p),
				(InputArgument)(minMs),
				(InputArgument)(maxMs),
				(InputArgument)(0),
				(InputArgument)(false),
				(InputArgument)(false),
				new InputArgument(NullPtr)
			});
		}
	}

	public static void BlockEvents(int p, bool on)
	{
		if (!DeadNpc(p))
		{
			Function.Call(11496187148832857076uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(p),
				(InputArgument)(on)
			});
		}
	}

	public static void KeepTask(int p, bool on)
	{
		if (!DeadNpc(p))
		{
			Function.Call(10888921553773003503uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(p),
				(InputArgument)(on)
			});
		}
	}

	public static void MaxMoveBlend(int p, float v)
	{
		if (!DeadNpc(p))
		{
			Function.Call(4841514138165184074uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(p),
				(InputArgument)(v)
			});
		}
	}

	public static int CreatePed(uint model, float x, float y, float z, float heading)
	{
		return Function.Call<int>(15321134921733597150uL, (InputArgument[])(object)new InputArgument[9]
		{
			(InputArgument)(model),
			(InputArgument)(x),
			(InputArgument)(y),
			(InputArgument)(z),
			(InputArgument)(heading),
			(InputArgument)(false),
			(InputArgument)(false),
			(InputArgument)(false),
			(InputArgument)(false)
		});
	}

	public static void RandomOutfit(int p)
	{
		if (!DeadNpc(p))
		{
			Function.Call(2898480469501981438uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(p),
				(InputArgument)(true)
			});
		}
	}

	public static void Handcuffs(int p, bool on)
	{
		if (!DeadNpc(p))
		{
			Function.Call(16076435279705359098uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(p),
				(InputArgument)(on),
				(InputArgument)(false)
			});
		}
	}

	public static void ClearTasks(int p)
	{
		if (!DeadNpc(p))
		{
			Function.Call(16280297226355339981uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(p),
				(InputArgument)(true),
				(InputArgument)(true)
			});
		}
	}

	public static void ClearTasksNow(int p)
	{
		if (!DeadNpc(p))
		{
			Function.Call(12295758863867781272uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(p),
				(InputArgument)(false),
				(InputArgument)(true)
			});
		}
	}

	public static void PlayAnim(int p, string dict, string name, int durationMs, int flags)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		if (!DeadNpc(p))
		{
			Function.Call(16881741240819145620uL, (InputArgument[])(object)new InputArgument[13]
			{
				(InputArgument)(p),
				(InputArgument)(dict),
				(InputArgument)(name),
				(InputArgument)(4f),
				(InputArgument)(-4f),
				(InputArgument)(durationMs),
				(InputArgument)(flags),
				(InputArgument)(0f),
				(InputArgument)(false),
				(InputArgument)(0),
				(InputArgument)(false),
				new InputArgument(NullPtr),
				(InputArgument)(false)
			});
		}
	}

	public static void StopAnim(int p, string dict, string name)
	{
		if (!DeadNpc(p))
		{
			Function.Call(10952532887463698442uL, (InputArgument[])(object)new InputArgument[4]
			{
				(InputArgument)(p),
				(InputArgument)(dict),
				(InputArgument)(name),
				(InputArgument)(-4f)
			});
		}
	}

	public static void GoToEntity(int p, int target, float stopDist, float speed)
	{
		if (!DeadNpc(p))
		{
			Function.Call(7640095384362883202uL, (InputArgument[])(object)new InputArgument[7]
			{
				(InputArgument)(p),
				(InputArgument)(target),
				(InputArgument)(-1),
				(InputArgument)(stopDist),
				(InputArgument)(speed),
				(InputArgument)(0f),
				(InputArgument)(0)
			});
		}
	}

	public static void AimAt(int p, int target, int ms)
	{
		if (!DeadNpc(p))
		{
			Function.Call(11192495582369525587uL, (InputArgument[])(object)new InputArgument[5]
			{
				(InputArgument)(p),
				(InputArgument)(target),
				(InputArgument)(ms),
				(InputArgument)(false),
				(InputArgument)(0)
			});
		}
	}

	public static void ShootAt(int p, int target, int ms)
	{
		if (!DeadNpc(p))
		{
			Function.Call(637987121588266866uL, (InputArgument[])(object)new InputArgument[5]
			{
				(InputArgument)(p),
				(InputArgument)(target),
				(InputArgument)(ms),
				(InputArgument)(0u),
				(InputArgument)(true)
			});
		}
	}

	public static void TurnToFace(int p, int target, int ms)
	{
		if (!DeadNpc(p))
		{
			Function.Call(6544360553900626860uL, (InputArgument[])(object)new InputArgument[6]
			{
				(InputArgument)(p),
				(InputArgument)(target),
				(InputArgument)(ms),
				(InputArgument)(0f),
				(InputArgument)(0f),
				(InputArgument)(0f)
			});
		}
	}

	public static void Combat(int p, int target)
	{
		if (!DeadNpc(p))
		{
			Function.Call(17394841866481616004uL, (InputArgument[])(object)new InputArgument[4]
			{
				(InputArgument)(p),
				(InputArgument)(target),
				(InputArgument)(0),
				(InputArgument)(16)
			});
		}
	}

	public static void Wander(int p)
	{
		if (!DeadNpc(p))
		{
			Function.Call(13518926983824632347uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(p),
				(InputArgument)(10f),
				(InputArgument)(10)
			});
		}
	}

	public static void Guard(int p)
	{
		if (!DeadNpc(p))
		{
			Function.Call(5357212602577714356uL, (InputArgument[])(object)new InputArgument[4]
			{
				(InputArgument)(p),
				(InputArgument)(5f),
				(InputArgument)(5f),
				(InputArgument)(true)
			});
		}
	}

	public static bool HasWeapon(int p, uint w)
	{
		return Function.Call<bool>(10226742572059207868uL, (InputArgument[])(object)new InputArgument[4]
		{
			(InputArgument)(p),
			(InputArgument)(w),
			(InputArgument)(0),
			(InputArgument)(false)
		});
	}

	public static int AmmoIn(int p, uint w)
	{
		return Function.Call<int>(97480644549409105uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(w)
		});
	}

	public static void GiveWeapon(int p, uint w, int ammo, uint reason)
	{
		if (!DeadNpc(p))
		{
			Function.Call<uint>(6790264665805897092uL, (InputArgument[])(object)new InputArgument[13]
			{
				(InputArgument)(p),
				(InputArgument)(w),
				(InputArgument)(ammo),
				(InputArgument)(false),
				(InputArgument)(false),
				(InputArgument)(0),
				(InputArgument)(false),
				(InputArgument)(0.5f),
				(InputArgument)(1f),
				(InputArgument)(reason),
				(InputArgument)(true),
				(InputArgument)(0f),
				(InputArgument)(false)
			});
		}
	}

	public static int Bounty()
	{
		return Function.Call<int>(6066641905145948182uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(PlayerId()) });
	}

	public static void SetBounty(int v)
	{
		Function.Call(665016653387336985uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(PlayerId()),
			(InputArgument)(v)
		});
	}

	public static void ClearBounty()
	{
		Function.Call(14370745770113830298uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(PlayerId()) });
	}

	public static void ClearWantedScore()
	{
		Function.Call(444530670779643165uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(PlayerId()) });
	}

	public static int Cash()
	{
		return Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
	}

	public static bool TakeCash(int cents)
	{
		return Function.Call<bool>(5074369816927824506uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(cents) });
	}

	public static void AddClock(int h, int m)
	{
		Function.Call(12356792281783718710uL, (InputArgument[])(object)new InputArgument[3]
		{
			(InputArgument)(h),
			(InputArgument)(m),
			(InputArgument)(0)
		});
	}

	public static bool AnimDictExists(string d)
	{
		return Function.Call<bool>(6016603266085754125uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(d) });
	}

	public static void RequestAnimDict(string d)
	{
		Function.Call(12133439210843509940uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(d) });
	}

	public static bool AnimDictLoaded(string d)
	{
		return Function.Call<bool>(2882145328773677258uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(d) });
	}

	public static void RequestModel(uint m)
	{
		Function.Call(18025937035260787760uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(m),
			(InputArgument)(false)
		});
	}

	public static bool ModelLoaded(uint m)
	{
		return Function.Call<bool>(1334113017693327798uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(m) });
	}

	public static void ReleaseModel(uint m)
	{
		Function.Call(5393464045162287002uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(m) });
	}

	public static void RequestCollision(float x, float y, float z)
	{
		Function.Call(736093285212238793uL, (InputArgument[])(object)new InputArgument[3]
		{
			(InputArgument)(x),
			(InputArgument)(y),
			(InputArgument)(z)
		});
	}

	public unsafe static bool GroundZ(float x, float y, float z, out float gz)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		long num = 0L;
		bool result = Function.Call<bool>(2664515142838723633uL, (InputArgument[])(object)new InputArgument[5]
		{
			(InputArgument)(x),
			(InputArgument)(y),
			(InputArgument)(z),
			new InputArgument((ulong)(long)(IntPtr)(&num)),
			(InputArgument)(false)
		});
		gz = *(float*)(&num);
		return result;
	}

	public static void FadeOut(int ms)
	{
		Function.Call(4667727739079408100uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ms) });
	}

	public static void FadeIn(int ms)
	{
		Function.Call(7639579368401305079uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(ms) });
	}

	public static bool FadedOut()
	{
		return Function.Call<bool>(17674144194650699847uL, Array.Empty<InputArgument>());
	}

	public static bool FadedIn()
	{
		return Function.Call<bool>(4033435428627368690uL, Array.Empty<InputArgument>());
	}

	public static float CamYaw()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return Function.Call<Vector3>(167427812476147622uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(2) }).Z;
	}

	public static uint Hash(string s)
	{
		return Function.Call<uint>(18245216261115531191uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(s) });
	}

	public static bool LoadingScreen()
	{
		return Function.Call<bool>(8202391208449121036uL, Array.Empty<InputArgument>());
	}

	public static ulong VarString(IntPtr literalLabel, IntPtr text)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		return Function.Call<ulong>(18055593637008912569uL, (InputArgument[])(object)new InputArgument[3]
		{
			(InputArgument)(10),
			new InputArgument((ulong)literalLabel.ToInt64()),
			new InputArgument((ulong)text.ToInt64())
		});
	}

	public static bool ControlPressed(uint a)
	{
		return Function.Call<bool>(17555624867233159754uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(0),
			(InputArgument)(a)
		});
	}

	public static bool DisabledPressed(uint a)
	{
		return Function.Call<bool>(16309926292945926941uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(0),
			(InputArgument)(a)
		});
	}

	public static float ControlNormal(uint a)
	{
		return Function.Call<float>(17022651722841437539uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(0),
			(InputArgument)(a)
		});
	}

	public static float DisabledNormal(uint a)
	{
		return Function.Call<float>(1289816700883198844uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(0),
			(InputArgument)(a)
		});
	}

	public static void DisableControl(uint a)
	{
		if (!CtrlWatch.Refuse(a))
		{
			CtrlWatch.Note(a);
			if (!PromptDraw.InUse(a))
			{
				Function.Call(18345895136465843900uL, (InputArgument[])(object)new InputArgument[3]
				{
					(InputArgument)(0),
					(InputArgument)(a),
					(InputArgument)(false)
				});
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
				Function.Call(18345895136465843900uL, (InputArgument[])(object)new InputArgument[3]
				{
					(InputArgument)(0),
					(InputArgument)(a),
					(InputArgument)(false)
				});
			}
		}
	}

	public static int PromptBegin()
	{
		return Function.Call<int>(358456065073976345uL, Array.Empty<InputArgument>());
	}

	public static void PromptEnd(int p)
	{
		Function.Call(17846118901816678585uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static void PromptControl(int p, uint a)
	{
		KatKeys.OnControl(p, a);
		Function.Call(13057390474340368984uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(a)
		});
	}

	public static void PromptText(int p, ulong vs)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		Function.Call(6759949783219178967uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			new InputArgument(vs)
		});
	}

	public static void PromptHoldMode(int p, int ms)
	{
		KatKeys.OnHold(p, hold: true);
		Function.Call(10666561710547102587uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(ms)
		});
	}

	public static bool PromptHoldCompleted(int p)
	{
		return KatKeys.HoldDone(p, Function.Call<bool>(16210248389230528023uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) }));
	}

	public static void PromptStandardizedHold(int p, uint holdType)
	{
		Function.Call(8414931610529485775uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(holdType)
		});
	}

	public static void PromptStandardMode(int p, bool releaseMode)
	{
		KatKeys.OnHold(p, hold: false);
		Function.Call(14728554711627559963uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(releaseMode)
		});
	}

	public static void PromptRestart(int p)
	{
		Function.Call(15883164404825607909uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static void PromptPriority(int p, int prio)
	{
		Function.Call(14566036650473906825uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(prio)
		});
	}

	public static void PromptVisible(int p, bool on)
	{
		on = KatKeys.Visible(p, on);
		Function.Call(8151896636996482542uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(on)
		});
	}

	public static void PromptEnabled(int p, bool on)
	{
		Function.Call(9948368908310482209uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(on)
		});
	}

	public static bool PromptValid(int p)
	{
		return Function.Call<bool>(3779762517737572777uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static void PromptDelete(int p)
	{
		KatKeys.OnDelete(p);
		Function.Call(66965263061602137uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
	}

	public static void PromptSetGroup(int p, int g)
	{
		Function.Call(3391724688535625380uL, (InputArgument[])(object)new InputArgument[3]
		{
			(InputArgument)(p),
			(InputArgument)(g),
			(InputArgument)(0)
		});
	}

	public static void PromptRemoveGroup(int p, int g)
	{
		Function.Call(5643793188101520360uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(g)
		});
	}

	public static void ActivateGroupThisFrame(int g, ulong title)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		Function.Call(14292813145410643495uL, (InputArgument[])(object)new InputArgument[6]
		{
			(InputArgument)(g),
			new InputArgument(title),
			(InputArgument)(1),
			(InputArgument)(0),
			(InputArgument)(0),
			(InputArgument)(0)
		});
	}

	public unsafe static bool ClosestRoadNode(float x, float y, float z, int nth, out float nx, out float ny, out float nz)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		long* ptr = stackalloc long[3];
		*ptr = 0L;
		ptr[1] = 0L;
		ptr[2] = 0L;
		bool flag = ((nth > 1) ? Function.Call<bool>(6516020327800492228uL, (InputArgument[])(object)new InputArgument[8]
		{
			(InputArgument)(x),
			(InputArgument)(y),
			(InputArgument)(z),
			(InputArgument)(nth),
			new InputArgument((ulong)(long)(IntPtr)ptr),
			(InputArgument)(1),
			(InputArgument)(3f),
			(InputArgument)(0)
		}) : Function.Call<bool>(2596914974566212883uL, (InputArgument[])(object)new InputArgument[7]
		{
			(InputArgument)(x),
			(InputArgument)(y),
			(InputArgument)(z),
			new InputArgument((ulong)(long)(IntPtr)ptr),
			(InputArgument)(1),
			(InputArgument)(3f),
			(InputArgument)(0f)
		}));
		byte* ptr2 = (byte*)ptr;
		nx = *(float*)ptr2;
		ny = *(float*)(ptr2 + 8);
		nz = *(float*)(ptr2 + 16);
		if (flag)
		{
			if (nx == 0f && ny == 0f)
			{
				return nz != 0f;
			}
			return true;
		}
		return false;
	}

	public static bool CollisionLoadedAround(int e)
	{
		return Function.Call<bool>(13740869531242975068uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(e) });
	}

	public static void Freeze(int e, bool on)
	{
		if (!DeadNpc(e))
		{
			Function.Call(9051948806067820372uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(e),
				(InputArgument)(on)
			});
		}
	}

	public static bool InAirOrFalling(int p)
	{
		if (!Function.Call<bool>(9830856524580389046uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(p),
			(InputArgument)(0)
		}))
		{
			return Function.Call<bool>(18127728484137885603uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(p) });
		}
		return true;
	}

	public static float VelZ(int e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return Function.Call<Vector3>(5189785806902891689uL, (InputArgument[])(object)new InputArgument[2]
		{
			(InputArgument)(e),
			(InputArgument)(0)
		}).Z;
	}
}

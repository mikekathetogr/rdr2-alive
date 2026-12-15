using System;
using HostageMod.Api;
using RDR2;
using RDR2.Math;
using RDR2.UI;

namespace HostageMod;

internal sealed class Hanging
{
	private readonly HostageScript _s;

	private const int BONE_SKEL_NECK0 = 14283;

	public Hanging(HostageScript s)
	{
		_s = s;
	}

	public void TryHang(Hostage h)
	{
		Config cfg = _s.Cfg;
		if (!cfg.HangingEnabled)
		{
			_s.Hint("Hanging is disabled in Hostage.ini.");
		}
		else
		{
			if (h.State != HostageState.Bound && h.State != HostageState.Hogtied && h.State != HostageState.Surrendered)
			{
				return;
			}
			int num = N.PlayerPed();
			if (N.IsOnMount(num))
			{
				_s.Hint("Get off your horse first.");
				return;
			}
			if (N.IsOnMount(h.Ped))
			{
				_s.Hint("Get him off the horse first.");
				return;
			}
			Vector3 p = N.Coords(num);
			if (HostageScript.DistTo(h.Ped, p) > cfg.HangMaxHostageDistance)
			{
				_s.Hint("Bring him closer.");
				return;
			}
			RaycastResult raycastResult;
			try
			{
				raycastResult = Raycasting.CenterScreenRaycast(cfg.HangMaxRay, RaycastLOSOptions.Map, Game.Player.Character);
			}
			catch (Exception ex)
			{
				Log.Error("hang raycast: " + ex.Message);
				_s.Hint("Couldn't find a branch.");
				return;
			}
			if (!raycastResult.DidHit)
			{
				_s.Hint("Look at a strong branch or beam above you, then choose Hang.");
				return;
			}
			Vector3 hitPosition = raycastResult.HitPosition;
			hitPosition.Z -= 0.05f;
			float num3 = World.GetGroundZ(new Vector3(hitPosition.X, hitPosition.Y, hitPosition.Z - 0.3f));
			if (num3 == 0f || num3 > hitPosition.Z)
			{
				num3 = p.Z - 1f;
			}
			float num4 = hitPosition.Z - num3;
			if (num4 < cfg.HangMinBranchHeight)
			{
				_s.Hint("That branch is too low.");
				return;
			}
			if (num4 > cfg.HangMaxBranchHeight)
			{
				_s.Hint("That's too high to throw a rope over.");
				return;
			}
			if (Math.Abs(num3 - (p.Z - 1f)) > 3f)
			{
				_s.Hint("Find a branch over flat ground near you.");
				return;
			}
			uint num5 = N.Hash(cfg.HangAnchorModel);
			uint num6 = (cfg.HangNoose ? N.Hash(cfg.HangNooseModel) : 0u);
			if (LoadModel(num5))
			{
				if (num6 != 0 && !LoadModel(num6))
				{
					num6 = 0u;
				}
				Screen.FadeOut(400);
				Script.Wait(450);
				try
				{
					N.ClearTasksNow(h.Ped);
					if (h.NativeCuffed)
					{
						N.EnableHandcuffs(h.Ped, on: true);
					}
					h.PendingAnimDict = null;
					float num7 = num3 + cfg.HangDrop;
					Vector3 p2 = new Vector3(hitPosition.X, hitPosition.Y, num7 + 1f);
					N.SetCoords(h.Ped, p2);
					float num8 = num7 + 1.55f;
					float length = Math.Max(0.4f, hitPosition.Z - num8);
					int num9 = N.CreateObject(num5, hitPosition, dynamic: false);
					if (num9 == 0)
					{
						throw new Exception("anchor prop failed");
					}
					N.Freeze(num9, on: true);
					N.Collision(num9, on: false);
					N.Visible(num9, on: false);
					int num10 = N.AddRope(hitPosition, length);
					if (num10 == 0)
					{
						N.DeleteObject(num9);
						throw new Exception("ADD_ROPE returned 0");
					}
					N.AttachRope(num10, h.Ped, num9, new Vector3(0.1f, -0.188f, -0.002f), "SKEL_Neck0");
					N.ActivateRopePhysics(num10);
					if (!string.IsNullOrEmpty(cfg.HangRopeModel))
					{
						N.RopeWindingAbility(num10, cfg.HangRopeModel, length);
					}
					int num2 = 0;
					if (num6 != 0)
					{
						num2 = N.CreateObject(num6, p2, dynamic: true);
						if (num2 != 0)
						{
							int boneIndex = N.BoneIndex(h.Ped, 14283);
							N.AttachToBone(num2, h.Ped, boneIndex, new Vector3(0.09f, -0.068f, 0.008f), new Vector3(-30f, -100f, 15f));
						}
					}
					N.Ragdoll(h.Ped, 5000, 6000);
					h.RopeId = num10;
					h.AnchorObj = num9;
					h.NooseObj = num2;
					h.State = HostageState.Hanging;
					h.Order = HostageOrder.None;
					h.HangStart = _s.Now;
					h.HangHealthStart = Math.Max(1, N.Health(h.Ped));
					h.NextRagdoll = _s.Now + 4000;
					_s.Raise("state", h, "hanging");
					return;
				}
				catch (Exception ex2)
				{
					Log.Error("hang failed: " + ex2);
					Cleanup(h);
					if (!N.IsDead(h.Ped))
					{
						h.State = HostageState.Bound;
						h.Order = HostageOrder.None;
						_s.ApplyOrder(h, HostageOrder.Stop, silent: true);
					}
					_s.Hint("The rope didn't hold.");
					return;
				}
				finally
				{
					Screen.FadeIn(600);
					N.ReleaseModel(num5);
					if (num6 != 0)
					{
						N.ReleaseModel(num6);
					}
				}
			}
			_s.Hint("Couldn't load the rope anchor.");
		}
	}

	private static bool LoadModel(uint m)
	{
		N.RequestModel(m);
		int num = Game.GameTime + 2000;
		while (!N.ModelLoaded(m))
		{
			if (Game.GameTime > num)
			{
				return false;
			}
			Script.Wait(0);
			N.RequestModel(m);
		}
		return true;
	}

	public void Update(Hostage h, int player, int now)
	{
		if (h.RopeId == 0 || !N.RopeExists(h.RopeId) || N.RopeBroken(h.RopeId))
		{
			DropFromRope(h, "rope_broken", "The rope broke.");
			return;
		}
		float num = (float)(now - h.HangStart) / (_s.Cfg.HangKillSeconds * 1000f);
		if (num >= 1f)
		{
			N.SetHealth(h.Ped, 0, player);
			return;
		}
		int num2 = Math.Max(1, (int)((float)h.HangHealthStart * (1f - num)));
		if (N.Health(h.Ped) > num2)
		{
			N.SetHealth(h.Ped, num2, player);
		}
		if (now >= h.NextRagdoll)
		{
			h.NextRagdoll = now + 4000;
			N.Ragdoll(h.Ped, 5000, 6000);
		}
	}

	public void Cut(Hostage h)
	{
		if (h != null && h.RopeId != 0 && (h.State == HostageState.Hanging || h.State == HostageState.Dead))
		{
			int player = N.PlayerPed();
			if (player == 0 || N.IsOnMount(player) || HostageScript.DistTo(h.Ped, N.Coords(player)) > _s.Cfg.HangMaxHostageDistance)
			{
				_s.Hint("Move closer to the rope on foot.");
			}
			else
			{
				DropFromRope(h, "rope_cut", "Rope cut.");
			}
		}
	}

	private void DropFromRope(Hostage h, string detail, string message)
	{
		Cleanup(h);
		if (N.Exists(h.Ped) && !N.IsDead(h.Ped))
		{
			h.State = HostageState.Bound;
			h.Order = HostageOrder.None;
			_s.ApplyOrder(h, HostageOrder.Stop, silent: true);
			_s.Raise("state", h, detail);
		}
		_s.Hint(message);
	}

	public void Cleanup(Hostage h)
	{
		try
		{
			if (h.RopeId != 0)
			{
				if (N.RopeExists(h.RopeId))
				{
					N.DeleteRope(h.RopeId);
				}
				h.RopeId = 0;
			}
			if (h.NooseObj != 0)
			{
				if (N.Exists(h.NooseObj))
				{
					N.DeleteObject(h.NooseObj);
				}
				h.NooseObj = 0;
			}
			if (h.AnchorObj != 0)
			{
				if (N.Exists(h.AnchorObj))
				{
					N.DeleteObject(h.AnchorObj);
				}
				h.AnchorObj = 0;
			}
		}
		catch (Exception ex)
		{
			Log.Error("rope cleanup: " + ex.Message);
			h.RopeId = 0;
			h.NooseObj = 0;
			h.AnchorObj = 0;
		}
	}
}

using System;
using RDR2;
using RDR2.Native;

namespace NemesisSystem;

public static class OutfitInterrogate
{
	public const string Version = "nemesis-interro 1.1 (X-ray 2.4: forced start, settle window bypassed, stale session cleared, every request logged)";

	private static NemesisMod _mod;

	private static bool _registered;

	private static string _lastReply;

	private static int _lastPed;

	private static int _lastAt;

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
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Interrogate", new Func<int, string>(Request));
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Interrogate.Version", "nemesis-interro 1.1 (X-ray 2.4: forced start, settle window bypassed, stale session cleared, every request logged)");
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Xray.Version", WoundsXrayVersion());
		}
		catch
		{
		}
	}

	private static string WoundsXrayVersion()
	{
		try
		{
			return "nemesis-xray 2.7 (2.6 + Stranger recruit API)";
		}
		catch
		{
			return "nemesis-xray 2.3";
		}
	}

	public static string Request(int handle)
	{
		string text = RequestCore(handle);
		try
		{
			NemesisMod mod = _mod;
			if (mod != null && (text != _lastReply || handle != _lastPed || Game.GameTime - _lastAt > 2000))
			{
				mod.GrudgeLog("INTERRO bus request ped=" + handle + " -> " + text);
			}
			_lastReply = text;
			_lastPed = handle;
			_lastAt = Game.GameTime;
		}
		catch
		{
		}
		return text;
	}

	private static string RequestCore(int handle)
	{
		NemesisMod mod = _mod;
		if (mod == null)
		{
			return "no-mod";
		}
		if (handle == 0)
		{
			return "no-handle";
		}
		if (!ENTITY.DOES_ENTITY_EXIST(handle) || !ENTITY.IS_ENTITY_A_PED(handle))
		{
			return "gone";
		}
		Ped ped;
		try
		{
			ped = new Ped(handle);
		}
		catch
		{
			return "bad-handle";
		}
		if ((object)ped == null || !ped.Exists())
		{
			return "gone";
		}
		try
		{
			if (NemesisMod.DeadNow(ped))
			{
				return "dead";
			}
		}
		catch
		{
			if (ped.IsDead)
			{
				return "dead";
			}
		}
		try
		{
			Ped character = Game.Player.Character;
			int handle2 = Game.Player.Handle;
			if (MISC.GET_MISSION_FLAG())
			{
				return "mission";
			}
			if (!PLAYER.IS_PLAYER_CONTROL_ON(handle2))
			{
				return "no-control";
			}
			if (CAM.IS_SCREEN_FADED_OUT() || CAM.IS_SCREEN_FADING_OUT())
			{
				return "fade";
			}
			if (mod._interro != null)
			{
				Ped ped2 = mod._interro.Ped;
				bool flag = (object)ped2 != null && ped2.Exists() && !NemesisMod.DeadNow(ped2);
				if (flag && ped2.Handle == handle)
				{
					mod.OnInterrogateKey();
					return "ok-resumed";
				}
				mod.GrudgeLog("INTERRO bus: closing the old questioning (ped " + (((object)ped2 != null) ? ped2.Handle.ToString() : "0") + (flag ? ", alive" : ", gone") + ") for ped " + handle);
				mod.EndInterrogation(released: false);
				if (mod._interro != null)
				{
					return "busy-stuck";
				}
			}
			Ped ped3 = mod.LockedInterrogable(character);
			if ((object)ped3 != null && ped3.Handle != handle)
			{
				return "locked-other:" + ped3.Handle;
			}
			int quietUntil = mod._quietUntil;
			mod._quietUntil = 0;
			mod._busy = false;
			mod._nextBusyCheck = 0;
			try
			{
				if (mod.WorldBusy(character))
				{
					return "world-busy:" + (mod.QuietWhy ?? "?");
				}
				mod._interroCandidate = ped;
				mod.OnInterrogateKey();
			}
			finally
			{
				if (quietUntil > mod._quietUntil)
				{
					mod._quietUntil = quietUntil;
				}
			}
			if (mod._interro != null)
			{
				Ped ped4 = mod._interro.Ped;
				if ((object)ped4 != null && ped4.Exists() && ped4.Handle == handle)
				{
					mod.GrudgeLog("INTERRO bus start ped=" + handle);
					return "ok";
				}
				return "other-started:" + (((object)ped4 != null) ? ped4.Handle.ToString() : "0");
			}
			return "not-started";
		}
		catch (Exception ex)
		{
			// 1.0.2.9: the raw .NET message came out in the Windows language (Greek boxes in game). Plain English instead.
			try
			{
				mod?.GrudgeLog("INTERRO bus error: " + ex);
			}
			catch
			{
			}
			return "error:he won't be questioned right now";
		}
	}
}

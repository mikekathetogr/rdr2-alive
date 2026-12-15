using System;
using RDR2;
using RDR2.Native;
using RDR2.Math;

namespace OutfitMod;

// 0.7.525 (#16, Mike: "why is my own guy snitching on me"). The game has no verified per-ped "not a witness" flag,
// so when the only living people within 80 m are your own men, witnesses are stopped from calling the law
// (PLAYER.SUPPRESS_WITNESSES_CALLING_POLICE_THIS_FRAME). Any stranger in range = vanilla witnesses as before.
// Scan every 500 ms, suppress every frame while it holds. Kill switch: Outfit.ini CrewNoSnitch=false.
public sealed partial class OutfitScript
{
	private int _cwNext07525;

	private bool _cwOnlyCrew07525;

	private int _cwLogNext07525;

	private void CrewWitnessTick07525(int now, bool dead, bool down)
	{
		if (!Cfg.CrewNoSnitch07525 || dead || Player == 0)
		{
			_cwOnlyCrew07525 = false;
			return;
		}
		try
		{
			if (now >= _cwNext07525)
			{
				_cwNext07525 = now + 500;
				_cwOnlyCrew07525 = OnlyCrewNear07525(80f);
			}
			if (!_cwOnlyCrew07525)
			{
				return;
			}
			int pid = N.PlayerId();
			PLAYER.SUPPRESS_WITNESSES_CALLING_POLICE_THIS_FRAME(pid);
			if (now >= _cwLogNext07525 && (LAW.ARE_WITNESSES_ACTIVE(pid) || LAW._ARE_WITNESSES_PENDING(pid)))
			{
				_cwLogNext07525 = now + 30000;
				Log.Info("[NOSNITCH] only your own men within 80 m - witness report stopped");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("crew witness: " + ex.Message);
		}
	}

	private bool OnlyCrewNear07525(float range)
	{
		Ped[] all;
		try
		{
			all = World.GetAllPeds();
		}
		catch
		{
			return false;
		}
		Vector3 me = N.Coords(Player);
		float r2 = range * range;
		bool crew = false;
		foreach (Ped p in all)
		{
			int h = p?.Handle ?? 0;
			if (h == 0 || h == Player)
			{
				continue;
			}
			try
			{
				if (!N.Exists(h) || N.IsDead(h) || !N.IsHuman(h))
				{
					continue;
				}
				Vector3 at = N.Coords(h);
				float dx = at.X - me.X, dy = at.Y - me.Y, dz = at.Z - me.Z;
				if (dx * dx + dy * dy + dz * dz > r2)
				{
					continue;
				}
				if (IsOurMan(h))
				{
					crew = true;
					continue;
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
		return crew;
	}
}

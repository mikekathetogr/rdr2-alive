using System;
using RDR2.Native;

namespace OutfitMod;

// 0.7.507 (Mike 12 Dec 21:50: "i told this nigga to loot around and he goes AWAY from the fucking bodies"): at 21:50:11
// Griffin Bentley got 4 bodies, spent 20 s not reaching the nearest one ("couldn't reach a body - next" 21:50:32), searched
// one, then failed again at 21:51:07. The loot order turns OFF his event blocking, so on the way he reacts to things around
// him (corpses, armed men nearby, the fist fight at 21:50:49) and that breaks his walk to the body.
// Now, while he walks to and searches a body, he ignores those events (unless a fight is on, so he can still defend
// himself); every 2 s, if he's walking away from the body (3 m further than his closest) or standing still short of it,
// he is sent straight back (up to 4 times per body). Blocking goes back off when the loot run ends or is cancelled.
// Log [LOOTWALK]. Kill switch: Outfit.ini LootWalkFix=false.
public sealed partial class OutfitScript
{
	private void LootBlock07507(Follower f, bool on)
	{
		if (!Cfg.LootWalkFix07507 || f == null || f.Ped == 0)
		{
			return;
		}
		try
		{
			bool b = on && !_fightNow;
			PED.SET_BLOCKING_OF_NON_TEMPORARY_EVENTS(f.Ped, b);
			f.Blocking = b;
		}
		catch
		{
		}
	}

	private void LootWalkCheck07507(Follower f, CrewJob job, int now)
	{
		if (!Cfg.LootWalkFix07507 || job == null || job.Body == 0)
		{
			return;
		}
		float d = Dist2D(N.Coords(f.Ped), N.Coords(job.Body));
		if (d < job.Best07507)
		{
			job.Best07507 = d;
		}
		if (now < job.CheckAt07507)
		{
			return;
		}
		job.CheckAt07507 = now + 2000;
		float speed = 1f;
		try
		{
			speed = ENTITY.GET_ENTITY_SPEED(f.Ped);
		}
		catch
		{
		}
		bool away = d > job.Best07507 + 3f;
		bool still = d > 2.5f && speed < 0.2f && now - job.Started07507 > 3000;
		if ((away || still) && job.Resends07507 < 4)
		{
			job.Resends07507++;
			job.Best07507 = d;
			LootBlock07507(f, on: true);
			N.NavTo(f.Ped, job.To, 2f, 0.6f, 40000f);
			Log.Info("[LOOTWALK] " + f.M.Name + " was " + (away ? ("walking away from body " + job.Body + " (" + d.ToString("0.0") + " m off)") : ("standing still " + d.ToString("0.0") + " m short of body " + job.Body)) + " - sent back (" + job.Resends07507 + "/4, 0.7.507)");
		}
	}
}

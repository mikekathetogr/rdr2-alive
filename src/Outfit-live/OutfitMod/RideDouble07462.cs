using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.462 (Mike 23:17 "sure" to "Get on behind me"): ride double. One row on a crew man's own Hold-G panel,
// "Get on behind me", shown while you are on your horse and he is on foot within RideDoubleM (6 m) and the seat behind
// you is free. He climbs on behind you (TASK_MOUNT_ANIMAL seat 0, the same seat Hostage's ride-along uses; if he isn't
// up in 4 s he is put on). While he rides behind you the row reads "Get down". He gets down by himself when you get
// off, change horse, or tell him to wait. If he falls off he climbs back on once if he's close and not fighting;
// otherwise he goes back to the normal posse rule (his own horse). Everyone else keeps getting their own horse; F3 untouched.
// Kill switch: Outfit.ini RideDouble=false.
public sealed partial class OutfitScript
{
	private sealed class Pillion07462
	{
		public int Horse;

		public int StartedAt;

		public bool Warped;

		public int Retries;

		public bool Seated;
	}

	private readonly Dictionary<int, Pillion07462> _pillion07462 = new Dictionary<int, Pillion07462>();

	private bool SeatFree07462(int horse)
	{
		try
		{
			return Function.Call<bool>(H._IS_MOUNT_SEAT_FREE, horse, 0);
		}
		catch
		{
			return false;
		}
	}

	private void RideDoublePrompt07462(Follower f, int now)
	{
		if (!Cfg.RideDouble || f == null || f.M == null || !N.Exists(f.Ped) || N.IsDead(f.Ped))
		{
			return;
		}
		if (_pillion07462.ContainsKey(f.Ped))
		{
			_person.Show("ride", "Get down", delegate
			{
				PillionEnd07462(f, "you told him to get down", dismount: true);
				Say(f.M.Name + " gets down.");
			});
			return;
		}
		bool youUp = false;
		try
		{
			youUp = N.IsOnMount(Player);
		}
		catch
		{
		}
		if (!youUp || N.IsOnMount(f.Ped) || f.Mode != "follow")
		{
			return;
		}
		if (Dist(N.Coords(f.Ped), PPos) > Cfg.RideDoubleM)
		{
			return;
		}
		int horse = N.GetMount(Player);
		if (horse == 0 || !N.Exists(horse))
		{
			return;
		}
		bool free = SeatFree07462(horse);
		_person.Show("ride", free ? "Get on behind me" : "Get on behind me (someone's already up)", delegate
		{
			PillionStart07462(f, horse);
		}, free);
	}

	private void PillionStart07462(Follower f, int horse)
	{
		int now = Environment.TickCount;
		if (!N.Exists(horse) || !SeatFree07462(horse))
		{
			Say("There's no room behind you.");
			return;
		}
		try
		{
			N.ClearTasks(f.Ped);
		}
		catch
		{
		}
		N.MountAnimal(f.Ped, horse, 10000, 0);
		_pillion07462[f.Ped] = new Pillion07462
		{
			Horse = horse,
			StartedAt = now
		};
		f.NextTask = now + 500;
		f.FollowMounted = false;
		f.FootFollowing = false;
		Say(f.M.Name + " climbs up behind you.");
		Log.Info("RIDE DOUBLE " + f.M.Name + ": getting on behind you (horse " + horse + ", seat 0, TASK_MOUNT_ANIMAL; put on after 4 s if not up)");
	}

	private void PillionEnd07462(Follower f, string why, bool dismount)
	{
		if (f == null || !_pillion07462.TryGetValue(f.Ped, out var p))
		{
			return;
		}
		_pillion07462.Remove(f.Ped);
		if (dismount)
		{
			try
			{
				if (N.IsOnMount(f.Ped) && N.GetMount(f.Ped) == p.Horse)
				{
					N.DismountAnimal(f.Ped);
				}
			}
			catch
			{
			}
		}
		f.NextTask = Environment.TickCount + 3000;
		f.FollowMounted = false;
		f.FootFollowing = false;
		Log.Info("RIDE DOUBLE " + (f.M?.Name ?? "?") + ": off your horse (" + why + ")");
	}

	// Returns true when he is (still) riding double and the normal posse follow logic must leave him alone this tick.
	private bool PillionTick07462(Follower f, int now)
	{
		if (!_pillion07462.TryGetValue(f.Ped, out var p))
		{
			return false;
		}
		if (!Cfg.RideDouble || N.IsDead(f.Ped))
		{
			PillionEnd07462(f, "switched off / dead", dismount: true);
			return false;
		}
		if (f.Mode != "follow")
		{
			PillionEnd07462(f, "told to wait", dismount: true);
			return true;
		}
		bool youUp = false;
		int yourHorse = 0;
		try
		{
			youUp = N.IsOnMount(Player);
			yourHorse = (youUp ? N.GetMount(Player) : 0);
		}
		catch
		{
		}
		if (!youUp)
		{
			PillionEnd07462(f, "you got off", dismount: true);
			return true;
		}
		if (yourHorse != p.Horse)
		{
			PillionEnd07462(f, "you changed horse", dismount: true);
			return true;
		}
		bool heUp = false;
		int hisHorse = 0;
		try
		{
			heUp = N.IsOnMount(f.Ped);
			hisHorse = (heUp ? N.GetMount(f.Ped) : 0);
		}
		catch
		{
		}
		if (heUp && hisHorse == p.Horse)
		{
			if (!p.Seated)
			{
				p.Seated = true;
				Log.Info("RIDE DOUBLE " + f.M.Name + ": seated behind you after " + (now - p.StartedAt) + " ms" + (p.Warped ? " (put on)" : ""));
			}
			f.NextTask = now + 1000;
			return true;
		}
		if (heUp)
		{
			PillionEnd07462(f, "he's on another horse", dismount: false);
			return false;
		}
		float d = Dist(N.Coords(f.Ped), PPos);
		if (!p.Seated && !p.Warped)
		{
			if (now - p.StartedAt < 4000)
			{
				f.NextTask = now + 250;
				return true;
			}
			if (d <= 10f && SeatFree07462(p.Horse))
			{
				N.SetOntoMount(f.Ped, p.Horse, 0);
				p.Warped = true;
				p.StartedAt = now;
				f.NextTask = now + 750;
				Log.Info("RIDE DOUBLE " + f.M.Name + ": not up after 4 s - put on behind you");
				return true;
			}
		}
		if (!p.Seated && p.Warped && now - p.StartedAt < 1500)
		{
			f.NextTask = now + 250;
			return true;
		}
		bool combat = false;
		try
		{
			combat = PED.IS_PED_IN_COMBAT(f.Ped, 0);
		}
		catch
		{
		}
		if (p.Retries < 1 && d <= Cfg.RideDoubleM && !combat && SeatFree07462(p.Horse))
		{
			p.Retries++;
			p.Seated = false;
			p.Warped = false;
			p.StartedAt = now;
			N.MountAnimal(f.Ped, p.Horse, 10000, 0);
			f.NextTask = now + 500;
			Log.Info("RIDE DOUBLE " + f.M.Name + ": came off - climbing back on (retry " + p.Retries + ")");
			return true;
		}
		PillionEnd07462(f, combat ? "came off in a fight" : "came off / couldn't get on", dismount: false);
		return false;
	}
}

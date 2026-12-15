using System;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.532 (Mike 13 Dec 01:28 Q11: "horse should come from wherever it is"). When you whistle on foot and your horse is too
// far to hear it (over 90 m), he is moved to a spot about 45 m from you that you can't see, and rides in to you. Works after
// a camp respawn or when you left him behind. Never moves a dead horse, never while you ride. Kill switch:
// Outfit.ini HorseFromAnywhere=false.
public sealed partial class OutfitScript
{
	private int _horseCallAt07532;

	private static readonly Random _horseRng07532 = new Random();

	private unsafe void HorseAnywhereTick07532(int now)
	{
		if (!Cfg.HorseFromAnywhere07532 || now - _horseCallAt07532 < 4000)
		{
			return;
		}
		bool w = false;
		try
		{
			w = Function.Call<bool>(6342219533232326959uL, new InputArgument[2] { 0, _cWhistleFoot });
		}
		catch
		{
		}
		if (!w)
		{
			return;
		}
		_horseCallAt07532 = now;
		int me = N.PlayerPed();
		if (me == 0 || PED.IS_PED_ON_MOUNT(me))
		{
			return;
		}
		int horse = 0;
		try
		{
			horse = PLAYER._GET_SADDLE_HORSE_FOR_PLAYER(N.PlayerId());
			if (horse == 0 || !N.Exists(horse))
			{
				horse = PLAYER._GET_ACTIVE_HORSE_FOR_PLAYER(N.PlayerId());
			}
		}
		catch
		{
		}
		if (horse == 0 || !N.Exists(horse) || N.IsDead(horse))
		{
			Log.Info("[HORSECALL] whistle: no living horse of yours in the world");
			return;
		}
		Vector3 p = N.Coords(me);
		Vector3 h = N.Coords(horse);
		float dx = h.X - p.X;
		float dy = h.Y - p.Y;
		float d = (float)Math.Sqrt(dx * dx + dy * dy);
		if (d <= 90f)
		{
			return;
		}
		for (int i = 0; i < 16; i++)
		{
			double a = _horseRng07532.NextDouble() * Math.PI * 2.0;
			float r = 38f + (float)_horseRng07532.NextDouble() * 18f;
			float x = p.X + (float)Math.Cos(a) * r;
			float y = p.Y + (float)Math.Sin(a) * r;
			float gz = 0f;
			if (!MISC.GET_GROUND_Z_FOR_3D_COORD(x, y, p.Z + 40f, &gz, false) || Math.Abs(gz - p.Z) > 12f)
			{
				continue;
			}
			float sx = 0f;
			float sy = 0f;
			if (GRAPHICS.GET_SCREEN_COORD_FROM_WORLD_COORD(x, y, gz + 1f, &sx, &sy) && sx > 0f && sx < 1f && sy > 0f && sy < 1f)
			{
				continue;
			}
			ENTITY.SET_ENTITY_COORDS(horse, x, y, gz, false, false, false, false);
			TASK.TASK_GO_TO_ENTITY(horse, me, -1, 2.5f, 3f, 0f, 0);
			Log.Info("[HORSECALL] whistle: your horse was " + (int)d + " m away - moved out of sight " + (int)r + " m off and rides in");
			return;
		}
		Log.Info("[HORSECALL] whistle: horse " + (int)d + " m away, no hidden spot found nearby - try again");
	}
}
using System;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace WoundsMod;

// 0.9.9.88 (Mike 22:42): punches count by placement. Body punches are read in the victim's own frame from his Spine2 bone:
// lat = metres to HIS right (+) or left (-), dz = height above Spine2. Centre-front just above = solar plexus, his right side
// at the lower ribs = liver. A man already fighting (in combat or melee) is on adrenaline: random body/limb shots barely count.
public sealed partial class WoundsScript
{
	private void BodyRead0988(int victim, int damager, Vector3 handR, Vector3 handL, ref FistHit h)
	{
		try
		{
			Vector3 s2 = N.BoneCoords(victim, 14412);
			if (s2.X == 0f && s2.Y == 0f && s2.Z == 0f)
			{
				return;
			}
			bool okR = handR.X != 0f || handR.Y != 0f || handR.Z != 0f;
			bool okL = handL.X != 0f || handL.Y != 0f || handL.Z != 0f;
			if (!okR && !okL)
			{
				return;
			}
			Vector3 f = handR;
			if (!okR || (okL && Dist(handL, s2) < Dist(handR, s2)))
			{
				f = handL;
			}
			float hd = ENTITY.GET_ENTITY_HEADING(victim) * (float)Math.PI / 180f;
			float rx = (float)Math.Cos(hd);
			float ry = (float)Math.Sin(hd);
			float dx = f.X - s2.X;
			float dy = f.Y - s2.Y;
			h.BodyLat = dx * rx + dy * ry;
			h.BodyDz = f.Z - s2.Z;
			h.FistDistM = Dist(f, s2);
			h.FistKnown = true;
			h.BodyKnown = true;
		}
		catch
		{
		}
	}

	private bool Adrenaline0988(int victim, int damager)
	{
		try
		{
			if (N.InMelee(victim))
			{
				return true;
			}
			if (damager != 0 && PED.IS_PED_IN_COMBAT(victim, damager))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}
}
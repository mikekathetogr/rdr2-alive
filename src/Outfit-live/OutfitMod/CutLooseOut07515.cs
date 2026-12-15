using System;
using RDR2.Math;

namespace OutfitMod;

// 0.7.515 (Mike 12 Dec 23:21 Q3 "cutting them loose while inside the cage doesnt free them from cage, only from shackles").
// Cut loose cleared the cage slot on paper only; Walt Kimbrough stayed standing inside the cage and was offered
// "Lock him in the cage" again. Now a man cut loose in the cage or wagon is placed just outside it, on your side,
// before he goes free. Log [CUTOUT]. Kill switch: Outfit.ini CutLooseWalkOut=false.
public sealed partial class OutfitScript
{
	private void CutLooseWalkOut07515(int ped, string kind, string name)
	{
		if (!Cfg.CutLooseWalkOut07515 || ped == 0 || (kind != "cage" && kind != "wagon"))
		{
			return;
		}
		try
		{
			if (!FacilityReady(kind))
			{
				return;
			}
			Vector3 c = FacilityPos(kind, 0);
			Vector3 p = PPos;
			float dx = p.X - c.X;
			float dy = p.Y - c.Y;
			float len = (float)Math.Sqrt(dx * dx + dy * dy);
			if (len < 0.1f)
			{
				float h = N.Heading(Player) * (float)Math.PI / 180f;
				dx = -(float)Math.Sin(h);
				dy = (float)Math.Cos(h);
				len = 1f;
			}
			float r = FacilityRadius(kind) + 1.5f;
			Vector3 spot = new Vector3(c.X + dx / len * r, c.Y + dy / len * r, p.Z + 0.5f);
			float gz = GroundZ(spot.X, spot.Y, p.Z + 1f);
			spot.Z = float.IsNaN(gz) ? p.Z : gz;
			N.SetCoords(ped, spot);
			Log.Info("[CUTOUT] " + (name ?? ("ped " + ped)) + " cut loose in the " + kind + " - placed outside at " + (int)Dist2D(spot, c) + " m from it");
		}
		catch (Exception ex)
		{
			Log.Dbg("[CUTOUT] " + ex.Message);
		}
	}
}

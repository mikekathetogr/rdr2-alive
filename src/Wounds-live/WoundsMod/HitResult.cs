using System.Collections.Generic;

namespace WoundsMod;

public sealed class HitResult
{
	public BodyPart Part;

	public readonly List<WoundType> Wounds = new List<WoundType>();

	public string Method = "";

	public string Caliber = "";

	public float H;

	public float Lat;

	public float Depth;

	public string Entry;

	public string Exit;

	public string TrackText;

	public bool Lodged;

	public readonly List<string> Track = new List<string>();

	public readonly Dictionary<WoundType, float> OrganLat = new Dictionary<WoundType, float>();

	public float BendDist = -1f;

	public Vec3 Dir2;

	public string BendBone = "";

	public string PathRec = "";

	public bool BoneTrusted;

	public BodyPart GeometryPart;

	public bool NonBrainHead;

	public float BrainMissM = -1f;

	public override string ToString()
	{
		return Names.Part(Part) + " [" + string.Join(",", Wounds) + "] via " + Method + ((Caliber.Length > 0) ? (" cal=" + Caliber) : "") + " h=" + H.ToString("0.00") + " lat=" + Lat.ToString("0.00") + " depth=" + Depth.ToString("0.00") + ((TrackText != null && TrackText.Length > 0) ? (" | " + TrackText) : "");
	}
}

using System.Collections.Generic;

namespace NemesisSystem.BulletImpact;

public sealed class WoundsXrayRec
{
	public readonly List<WoundsXrayWound> W = new List<WoundsXrayWound>();

	public string Track = "";

	public bool Dead;

	public bool Kill;

	public string Cause = "";

	public bool External;

	public string Path = "";

	public bool Revived;
}

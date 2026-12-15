namespace HostageMod;

internal sealed class LooseHostageRecord
{
	public string Id;

	public uint ModelHash;

	public float X;

	public float Y;

	public float Z;

	public float Heading;

	public bool Tied;

	public bool Shackled;

	public uint OutfitHash;

	public int Preset = -1;

	public string SavedAtUtc;

	public LooseHostageRecord Clone()
	{
		return new LooseHostageRecord
		{
			Id = Id,
			ModelHash = ModelHash,
			X = X,
			Y = Y,
			Z = Z,
			Heading = Heading,
			Tied = Tied,
			Shackled = Shackled,
			OutfitHash = OutfitHash,
			Preset = Preset,
			SavedAtUtc = SavedAtUtc
		};
	}
}

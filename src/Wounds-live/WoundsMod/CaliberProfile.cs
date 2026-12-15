using System.Globalization;

namespace WoundsMod;

public sealed class CaliberProfile
{
	public Caliber Class;

	public float Penetration;

	public float BoneMult = 1f;

	public float BleedMult = 1f;

	public int Pellets = 1;

	public float SpreadPerM;

	public float MaxSpread;

	public float CloseRange;

	public float LodgedBleedMult = 1f;

	public string Name => Class.ToString();

	public CaliberProfile Clone()
	{
		return (CaliberProfile)MemberwiseClone();
	}

	public override string ToString()
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return Name + "(pen " + Penetration.ToString("0.00", invariantCulture) + " bone x" + BoneMult.ToString("0.0#", invariantCulture) + " bleed x" + BleedMult.ToString("0.0#", invariantCulture) + ((Pellets > 1) ? (" pellets " + Pellets) : "") + ((LodgedBleedMult < 1f) ? (" lodged x" + LodgedBleedMult.ToString("0.0#", invariantCulture)) : "") + ")";
	}
}

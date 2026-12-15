namespace OutfitMod;

// 0.7.477 Q3: say WHERE a gang shoots you on sight. Only their men in that district attack you on sight (IsOnSightHere).
public sealed partial class OutfitScript
{
	// shortTag != null: returns a short tag like ", shoot on sight in Valentine"; null: a full sentence. Returns the old text when off.
	private string OnSightWhere07477(string g, string shortTag)
	{
		string town = null;
		try
		{
			if (Store.Data.OnSight != null && Store.Data.OnSight.TryGetValue(g, out var st) && st != null && !string.IsNullOrEmpty(st.District))
			{
				town = Districts.Get(st.District)?.Town ?? Districts.Get(st.District)?.Name ?? st.District;
			}
		}
		catch
		{
		}
		if (!OnSight07427.ClearWording07477)
		{
			return shortTag;
		}
		if (shortTag != null)
		{
			return string.IsNullOrEmpty(town) ? ", shoot on sight anywhere" : (", shoot on sight in " + town + " only");
		}
		return string.IsNullOrEmpty(town) ? "Their men shoot you on sight anywhere, for now." : ("Their men in " + town + " shoot you on sight, for now. Elsewhere they leave you be unless you start it.");
	}
}
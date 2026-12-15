namespace OutfitMod;

// 0.7.521 (#9, Mike 12 Dec 23:27 Q7 "THIS FUCKING SHIT MENU IS STILL FUCKY IN THE FUCKING EYES"): F2 hub readable -
// solid panel (no town showing through), coloured words drawn in one run (no gaps around them), clear highlight
// on the selected card. Kill switch: Outfit.ini HubReadable=false (back to MenuAlpha and the old drawing).
public sealed partial class OutfitScript
{
	private int MenuAlpha07521
	{
		get
		{
			if (!Cfg.HubReadable07521)
			{
				return Cfg.MenuAlpha;
			}
			return System.Math.Max(Cfg.MenuAlpha, 248);
		}
	}
}

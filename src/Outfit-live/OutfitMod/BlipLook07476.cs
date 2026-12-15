using System;
using RDR2.Native;

namespace OutfitMod;

// 0.7.476 (Mike 12 Dec 01:23, Q8 "the one closer to my person is the new camp i made but its like wrong its small it
// shouldnt habe the camp emoji" + Q9 "lets change the base emoji to be unique different"): your camp and every hideout used
// the same vanilla camp-tent icon, so a hideout looked like a second camp. Now your camp has its own icon (gang strongbox,
// green, a bit bigger) and hideouts a small green house icon. Vanilla camps keep the tent. Kill switch: Outfit.ini
// OwnBlipLook=false (back to the tent for both). Sprites / scale: CampBlipSprite, HideoutBlipSprite, CampBlipScale, HideoutBlipScale.
public sealed partial class OutfitScript
{
	private void BlipLook07476(int b, bool camp)
	{
		if (b == 0 || !Cfg.OwnBlipLook)
		{
			return;
		}
		try
		{
			string sp = (camp ? Cfg.CampBlipSprite : Cfg.HideoutBlipSprite);
			if (!string.IsNullOrWhiteSpace(sp))
			{
				MAP.SET_BLIP_SPRITE(b, MISC.GET_HASH_KEY(sp.Trim()), p2: true);
			}
			MAP.SET_BLIP_SCALE(b, camp ? Cfg.CampBlipScale : Cfg.HideoutBlipScale);
			MAP.BLIP_ADD_MODIFIER(b, N.Hash2("BLIP_MODIFIER_FRIENDLY"));
			Log.Info("[BLIPLOOK] " + (camp ? "camp" : "hideout") + " blip -> " + sp + " x" + (camp ? Cfg.CampBlipScale : Cfg.HideoutBlipScale).ToString("0.00") + " (0.7.476)");
		}
		catch (Exception ex)
		{
			Log.Dbg("[BLIPLOOK] " + ex.Message);
		}
	}
}
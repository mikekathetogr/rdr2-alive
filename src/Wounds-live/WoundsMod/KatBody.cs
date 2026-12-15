using System.Collections.Generic;

namespace WoundsMod;

public static class KatBody
{
	public enum Place
	{
		Standalone,
		TargetGroup
	}

	private static readonly HashSet<string> Legal = new HashSet<string>
	{
		"awake>writhing:wound", "writhing>awake:treated", "awake>unconscious:ko", "writhing>unconscious:ko", "unconscious>awake:comesto", "unconscious>awake:stale", "awake>lfd:beating", "unconscious>lfd:beating", "writhing>lfd:beating", "lfd>dead:fate",
		"lfd>unconscious:fate", "awake>dead:death", "writhing>dead:death", "unconscious>dead:death", "lfd>dead:death", "dead>unconscious:cpr", "awake>awake:shove"
	};

	public static HeadBlowAct OnHeadBlow(ref int koBlows, ref int total, bool inKo, bool lfd, KoRules r)
	{
		koBlows++;
		total++;
		if (lfd)
		{
			return HeadBlowAct.HitWhileLfd;
		}
		if (total >= r.LfdBlows)
		{
			return HeadBlowAct.LeftForDead;
		}
		if (!inKo && koBlows >= r.KoBlows)
		{
			return HeadBlowAct.KnockOut;
		}
		return HeadBlowAct.None;
	}

	public static KoAct KoTick(KoRec k, KoObs o)
	{
		if (!k.Lfd && o.Now >= k.Until)
		{
			return KoAct.ComesTo;
		}
		if (k.PosePending && !o.Hogtied && !o.Attached && !o.CarryAnim)
		{
			k.PosePending = false;
			return KoAct.PoseOnce;
		}
		return KoAct.None;
	}

	public static bool MayControl(BodyWord w)
	{
		if (w != 0)
		{
			return w == BodyWord.Writhing;
		}
		return true;
	}

	public static bool MayControl(string word)
	{
		switch (word)
		{
		default:
			return word == "downed";
		case null:
		case "":
		case "awake":
		case "writhing":
			return true;
		}
	}

	public static BodyWord Word(bool dead, bool lfd, bool inKo, bool orgOut, bool bloodOut, bool upright, bool writhe)
	{
		if (dead)
		{
			return BodyWord.Dead;
		}
		if (lfd)
		{
			return BodyWord.Lfd;
		}
		if (inKo)
		{
			return BodyWord.Unconscious;
		}
		if (upright)
		{
			return BodyWord.Awake;
		}
		if (orgOut || bloodOut)
		{
			return BodyWord.Unconscious;
		}
		if (writhe)
		{
			return BodyWord.Writhing;
		}
		return BodyWord.Awake;
	}

	public static string Text(BodyWord w)
	{
		return w switch
		{
			BodyWord.Dead => "dead", 
			BodyWord.Lfd => "lfd", 
			BodyWord.Unconscious => "unconscious", 
			BodyWord.Writhing => "writhing", 
			_ => "awake", 
		};
	}

	public static bool IsLegal(BodyWord from, BodyWord to, string via)
	{
		return Legal.Contains(Text(from) + ">" + Text(to) + ":" + via);
	}

	public static bool MayYieldH(int target, bool talkable, bool hurtOrDownOrRestrainedOrDead)
	{
		if (target <= 0)
		{
			return false;
		}
		if (hurtOrDownOrRestrainedOrDead)
		{
			return false;
		}
		return talkable;
	}

	public static Place PickPlace(int group, int page)
	{
		if (group == 0 || page < 0)
		{
			return Place.Standalone;
		}
		return Place.TargetGroup;
	}
}

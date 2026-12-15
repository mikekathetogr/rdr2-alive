namespace WoundsMod;

public static class CardOrder0961
{
	public static bool Enabled = true;

	public static int SeverityRank(string sev)
	{
		if (string.IsNullOrEmpty(sev))
		{
			return 4;
		}
		if (sev.StartsWith("fatal"))
		{
			return 0;
		}
		if (sev.StartsWith("critical"))
		{
			return 1;
		}
		if (sev.StartsWith("serious"))
		{
			return 2;
		}
		return 3;
	}

	public static bool IsCause(string cause, WoundType t, BodyPart part, bool topBleeder)
	{
		string text = (cause ?? "").ToLowerInvariant();
		if (text.Length == 0)
		{
			return false;
		}
		bool flag = text.Contains("blood loss") || text.Contains("bled out") || text.Contains("bled to death");
		switch (t)
		{
		case WoundType.Head:
			if (text.Contains("brain") || text.Contains("skull") || text == "head" || text.Contains("head shot") || text.Contains("headshot"))
			{
				return true;
			}
			break;
		case WoundType.Heart:
			if (text.Contains("heart"))
			{
				return true;
			}
			break;
		case WoundType.Aorta:
			if (text.Contains("aorta"))
			{
				return true;
			}
			break;
		case WoundType.NeckArtery:
			if (text.Contains("throat") || text.Contains("neck artery") || text.Contains("neck"))
			{
				return true;
			}
			break;
		}
		string text2 = (Names.Wound(t) ?? "").ToLowerInvariant();
		if (text2.Length > 0 && text.Contains(text2) && (!Names.IsLimb(part) || text.Contains((Names.Part(part) ?? "").ToLowerInvariant())))
		{
			return true;
		}
		if (flag && topBleeder)
		{
			return true;
		}
		return false;
	}

	public static int DeadKey(bool isCause, string sev)
	{
		if (!isCause)
		{
			return 1 + SeverityRank(sev);
		}
		return 0;
	}
}

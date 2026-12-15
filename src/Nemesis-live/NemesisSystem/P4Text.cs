namespace NemesisSystem;

internal static class P4Text
{
	public static uint Fnv(string s)
	{
		uint num = 2166136261u;
		if (s == null)
		{
			return num;
		}
		for (int i = 0; i < s.Length; i++)
		{
			num ^= s[i];
			num *= 16777619;
		}
		return num;
	}

	public static string Cap(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return s;
		}
		return char.ToUpperInvariant(s[0]) + s.Substring(1);
	}
}

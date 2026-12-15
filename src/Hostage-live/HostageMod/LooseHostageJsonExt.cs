namespace HostageMod;

internal static class LooseHostageJsonExt
{
	public static bool CompareOrdinal(this string s, int i, string lit)
	{
		if (i + lit.Length > s.Length)
		{
			return false;
		}
		for (int j = 0; j < lit.Length; j++)
		{
			if (s[i + j] != lit[j])
			{
				return false;
			}
		}
		return true;
	}
}

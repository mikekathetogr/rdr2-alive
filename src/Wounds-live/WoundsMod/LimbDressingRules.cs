namespace WoundsMod;

public static class LimbDressingRules
{
	public static int[] Merge(bool enabled, int[] kind, int[] part, bool[] limb, int tourniquetKind, int bandageKind)
	{
		int num = ((kind != null) ? kind.Length : 0);
		int[] array = new int[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = -1;
			if (!enabled || !limb[i] || (kind[i] != tourniquetKind && kind[i] != bandageKind))
			{
				continue;
			}
			for (int j = 0; j < i; j++)
			{
				if (array[j] == -1 && kind[j] == kind[i] && part[j] == part[i] && limb[j])
				{
					array[i] = j;
					break;
				}
			}
		}
		return array;
	}
}

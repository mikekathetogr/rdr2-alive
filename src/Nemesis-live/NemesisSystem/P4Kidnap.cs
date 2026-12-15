using System;
using System.Collections.Generic;

namespace NemesisSystem;

internal static class P4Kidnap
{
	private static Dictionary<string, string> _k = new Dictionary<string, string>();

	private static int _lastPull;

	internal static void AfterPull(int before)
	{
		if (OutfitGang._nextPull == before)
		{
			return;
		}
		List<OutfitGangRow> rows = OutfitGang._rows;
		if (rows == null || rows.Count == 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < rows.Count; i++)
		{
			if (rows[i].State == "held")
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		ReadK();
		for (int j = 0; j < rows.Count; j++)
		{
			OutfitGangRow outfitGangRow = rows[j];
			if (!(outfitGangRow.State != "held"))
			{
				_k.TryGetValue(outfitGangRow.Id ?? "", out var value);
				outfitGangRow.Status = P4KidnapRules.Status(outfitGangRow.Note, outfitGangRow.Status, value, out var newNote);
				outfitGangRow.Note = newNote;
			}
		}
	}

	private static void ReadK()
	{
		int tickCount = Environment.TickCount;
		if (_lastPull != 0 && tickCount - _lastPull < 3000)
		{
			return;
		}
		_lastPull = tickCount;
		if (_lastPull == 0)
		{
			_lastPull = 1;
		}
		_k.Clear();
		Func<string> pageSrc = OutfitGang._pageSrc;
		if (pageSrc == null)
		{
			return;
		}
		string text;
		try
		{
			text = pageSrc();
		}
		catch
		{
			return;
		}
		if (string.IsNullOrEmpty(text) || text.IndexOf("|K:", StringComparison.Ordinal) < 0)
		{
			return;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('|');
			if (array2.Length >= 17 && !(array2[0] != "M"))
			{
				string text2 = P4KidnapRules.KField(array2);
				if (text2 != null)
				{
					_k[array2[1]] = text2;
				}
			}
		}
	}

	internal static string Word(string s, string orig)
	{
		if (!(s == "held"))
		{
			return orig;
		}
		return "KIDNAPPED";
	}
}

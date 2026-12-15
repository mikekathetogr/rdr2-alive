using System;
using System.Globalization;
using System.IO;
using System.Text;
using DownedMod.Core;

namespace DownedMod;

internal sealed class PersistentState
{
	public string Path;

	public int DebtCents;

	public static PersistentState Load(string path)
	{
		PersistentState persistentState = new PersistentState
		{
			Path = path
		};
		try
		{
			if (!File.Exists(path))
			{
				return persistentState;
			}
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length == 0 || text[0] == ';')
				{
					continue;
				}
				int num = text.IndexOf('=');
				if (num > 0)
				{
					string text2 = text.Substring(0, num).Trim();
					string s = text.Substring(num + 1).Trim();
					if (text2.Equals("DebtCents", StringComparison.OrdinalIgnoreCase))
					{
						int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out persistentState.DebtCents);
					}
				}
			}
			Log.Info("state loaded: debt=" + Money.Dollars(persistentState.DebtCents) + " from " + path);
		}
		catch (Exception ex)
		{
			Log.Error("state load failed (" + path + "): " + ex.Message);
		}
		return persistentState;
	}

	public bool Save()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("; Downed mod state. Doctor debt. Safe to read; edit only with the game closed.");
			stringBuilder.AppendLine("DebtCents=" + DebtCents.ToString(CultureInfo.InvariantCulture));
			string text = Path + ".tmp";
			File.WriteAllText(text, stringBuilder.ToString());
			if (File.Exists(Path))
			{
				File.Copy(text, Path, overwrite: true);
			}
			else
			{
				File.Move(text, Path);
			}
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch
			{
			}
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("state save failed (" + Path + "): " + ex.Message);
			return false;
		}
	}
}

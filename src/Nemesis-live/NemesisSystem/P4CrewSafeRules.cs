using System;
using System.Collections.Generic;

namespace NemesisSystem;

internal static class P4CrewSafeRules
{
	public static bool ParseKey(string[] lines, string section, string key, bool def)
	{
		bool result = def;
		if (lines == null)
		{
			return result;
		}
		bool flag = false;
		string value = "[" + section + "]";
		string text = key.ToLowerInvariant();
		for (int i = 0; i < lines.Length; i++)
		{
			string text2 = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text2.Length == 0 || text2[0] == ';' || text2[0] == '#')
			{
				continue;
			}
			if (text2[0] == '[')
			{
				flag = text2.StartsWith(value, StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				int num = text2.IndexOf(';');
				if (num >= 0)
				{
					text2 = text2.Substring(0, num);
				}
				int num2 = text2.IndexOf('=');
				if (num2 <= 0)
				{
					continue;
				}
				string text3 = text2.Substring(0, num2).Trim().ToLowerInvariant();
				string text4 = text2.Substring(num2 + 1).Trim().ToLowerInvariant();
				if (text3 == text)
				{
					int num3;
					switch (text4)
					{
					default:
						num3 = ((!(text4 == "off")) ? 1 : 0);
						break;
					case "false":
					case "0":
					case "no":
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
				}
			}
		}
		return result;
	}

	public static void ParseCrew(string text, List<string> names, List<int> peds)
	{
		names.Clear();
		peds.Clear();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim('\r').Split('|');
			if (array2.Length == 4 && !(array2[0] != "CH") && !(array2[1] != "1") && array2[2].Length != 0 && int.TryParse(array2[3], out var result) && result != 0)
			{
				names.Add(array2[2]);
				peds.Add(result);
			}
		}
	}

	public static int KeepCrewFirst(int[] handles, float[] dist, bool[] crew, int n)
	{
		int num = -1;
		for (int i = 0; i < n; i++)
		{
			if (num < 0)
			{
				num = i;
			}
			else if (crew[i] != crew[num])
			{
				if (crew[i])
				{
					num = i;
				}
			}
			else if (dist[i] < dist[num] || (dist[i] == dist[num] && handles[i] < handles[num]))
			{
				num = i;
			}
		}
		return num;
	}

	public static bool IsCrewTwin(string name, int ped, List<string> crewNames, List<int> crewPeds)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		for (int i = 0; i < crewNames.Count; i++)
		{
			if (string.Equals(crewNames[i], name, StringComparison.Ordinal) && crewPeds[i] != ped)
			{
				return true;
			}
		}
		return false;
	}

	public static bool UnbindSceneRecord(bool on, string kind, string recordName, string markName)
	{
		if (!on || string.IsNullOrEmpty(kind))
		{
			return false;
		}
		if (kind == "mark")
		{
			if (!string.IsNullOrEmpty(markName))
			{
				return !string.Equals((recordName ?? "").Trim(), markName.Trim(), StringComparison.Ordinal);
			}
			return false;
		}
		if (!(kind == "lookalike"))
		{
			return kind == "guard";
		}
		return true;
	}
}

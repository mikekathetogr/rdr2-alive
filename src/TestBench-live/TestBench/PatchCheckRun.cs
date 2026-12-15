using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace TestBench;

internal static class PatchCheckRun
{
	public static string Run(string rowId)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		PatchCheckCore.Spec spec = PatchCheckCore.Find(rowId);
		if (spec == null)
		{
			return "unknown patch check " + rowId;
		}
		PatchCheckCore.Reading reading = new PatchCheckCore.Reading();
		try
		{
			Type type = Bridges.HostageType(spec.TypeName);
			if (type == null)
			{
				string text = spec.TypeName.Substring(0, spec.TypeName.IndexOf('.'));
				if (!string.IsNullOrEmpty(spec.Asm))
				{
					text = spec.Asm;
				}
				bool flag = false;
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly in assemblies)
				{
					try
					{
						if (assembly.GetName().Name.StartsWith(text.Replace("Mod", ""), StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							reading.Version = assembly.GetName().Version.ToString();
							break;
						}
					}
					catch
					{
					}
				}
				reading.ModPresent = flag;
				reading.TypePresent = false;
				if (!flag)
				{
					reading.Error = text.Replace("Mod", "") + " is not running";
				}
			}
			else
			{
				reading.ModPresent = true;
				reading.TypePresent = true;
				reading.Version = type.Assembly.GetName().Version.ToString();
				object obj2 = Bridges.Field(type, spec.SwitchField);
				reading.SwitchOn = obj2 != null && Convert.ToBoolean(obj2);
				PatchCheckCore.CountMarkers(spec, ReadTail(spec.LogFile), reading);
			}
		}
		catch (Exception ex)
		{
			reading.Error = "could not read (" + ex.Message + ")";
		}
		return PatchCheckCore.Judge(spec, reading);
	}

	private static IEnumerable<string> ReadTail(string file)
	{
		List<string> list = new List<string>();
		try
		{
			string path = Path.Combine(Path.GetDirectoryName(Log.FilePath) ?? "", file);
			if (!File.Exists(path))
			{
				return list;
			}
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			long offset = Math.Max(0L, fileStream.Length - 4194304);
			fileStream.Seek(offset, SeekOrigin.Begin);
			using StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
			string item;
			while ((item = streamReader.ReadLine()) != null)
			{
				list.Add(item);
			}
		}
		catch
		{
		}
		return list;
	}
}

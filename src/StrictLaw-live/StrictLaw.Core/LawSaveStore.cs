using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace StrictLaw.Core;

internal sealed class LawSaveStore
{
	public readonly string Path;

	public int Writes;

	public int Failures;

	public string LastError = "";

	private bool _rotatedThisSession;

	private readonly object _io = new object();

	public string Tmp => Path + ".tmp";

	public LawSaveStore(string path)
	{
		Path = path;
	}

	public string Backup(int n)
	{
		return Path.Substring(0, Path.Length - 5) + "." + n + ".json";
	}

	public T Load<T>(Func<string, T> parse, out string source, List<string> problems, out string corruptCopy) where T : class
	{
		source = "fresh";
		corruptCopy = null;
		lock (_io)
		{
			string[] array = new string[4]
			{
				Path,
				Backup(1),
				Backup(2),
				Backup(3)
			};
			string[] array2 = new string[4] { "main", "backup1", "backup2", "backup3" };
			bool flag = false;
			T result = null;
			for (int i = 0; i < array.Length; i++)
			{
				if (!File.Exists(array[i]))
				{
					if (i == 0)
					{
						problems.Add("main save not found");
					}
					continue;
				}
				try
				{
					result = parse(File.ReadAllText(array[i], Encoding.UTF8));
					source = array2[i];
				}
				catch (Exception ex)
				{
					problems.Add(array2[i] + " rejected: " + ex.GetType().Name + " " + ex.Message);
					if (i == 0)
					{
						flag = true;
					}
					continue;
				}
				break;
			}
			if (flag)
			{
				try
				{
					string text = System.IO.Path.GetDirectoryName(Path);
					if (string.IsNullOrEmpty(text))
					{
						text = ".";
					}
					string text2 = System.IO.Path.Combine(text, "StrictLaw.save.corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + ".json");
					File.Copy(Path, text2, overwrite: true);
					corruptCopy = text2;
					List<string> list = new List<string>(Directory.GetFiles(text, "StrictLaw.save.corrupt-*.json"));
					list.Sort(StringComparer.Ordinal);
					for (int j = 0; j + 5 < list.Count; j++)
					{
						try
						{
							File.Delete(list[j]);
						}
						catch
						{
						}
					}
				}
				catch (Exception ex2)
				{
					problems.Add("could not keep the damaged file: " + ex2.Message);
				}
			}
			return result;
		}
	}

	public bool Write(string text, bool rotate)
	{
		lock (_io)
		{
			try
			{
				string directoryName = System.IO.Path.GetDirectoryName(Path);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text ?? "");
				using (FileStream fileStream = new FileStream(Tmp, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
				{
					fileStream.Write(bytes, 0, bytes.Length);
					fileStream.Flush(flushToDisk: true);
				}
				bool num = File.Exists(Path);
				if (num && (rotate || !_rotatedThisSession))
				{
					if (File.Exists(Backup(3)))
					{
						File.Delete(Backup(3));
					}
					if (File.Exists(Backup(2)))
					{
						File.Move(Backup(2), Backup(3));
					}
					if (File.Exists(Backup(1)))
					{
						File.Move(Backup(1), Backup(2));
					}
					File.Copy(Path, Backup(1), overwrite: true);
					_rotatedThisSession = true;
				}
				if (num)
				{
					File.Replace(Tmp, Path, null);
				}
				else
				{
					File.Move(Tmp, Path);
				}
				Writes++;
				LastError = "";
				return true;
			}
			catch (Exception ex)
			{
				Failures++;
				LastError = ex.GetType().Name + ": " + ex.Message;
				return false;
			}
		}
	}
}

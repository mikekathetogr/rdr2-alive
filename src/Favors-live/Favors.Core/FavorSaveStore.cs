using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Favors.Core;

internal sealed class FavorSaveStore
{
	public readonly string Path;

	public string LastError = "";

	public int Writes;

	public int Failures;

	private bool _rotated;

	private readonly object _io = new object();

	public string Tmp => Path + ".tmp";

	public FavorSaveStore(string path)
	{
		Path = path;
	}

	public string Backup(int n)
	{
		return Path.Substring(0, Path.Length - 5) + "." + n + ".json";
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
				if (rotate && !_rotated && File.Exists(Path))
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
					_rotated = true;
				}
				File.WriteAllText(Tmp, text ?? "", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				if (File.Exists(Path))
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
				LastError = ex.Message;
				return false;
			}
		}
	}

	public string Load(out string source, List<string> problems)
	{
		source = "fresh";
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
			for (int i = 0; i < array.Length; i++)
			{
				if (!File.Exists(array[i]))
				{
					continue;
				}
				try
				{
					string text = File.ReadAllText(array[i], new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					if (string.IsNullOrWhiteSpace(text) || text.IndexOf("\"format\"", StringComparison.Ordinal) < 0)
					{
						problems.Add(array2[i] + " rejected (not a Favors save)");
						continue;
					}
					source = array2[i];
					return text;
				}
				catch (Exception ex)
				{
					problems.Add(array2[i] + ": " + ex.Message);
				}
			}
		}
		return null;
	}
}

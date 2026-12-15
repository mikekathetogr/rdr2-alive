using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HostageMod;

internal sealed class LooseHostageStore
{
	public const int Version = 1;

	public readonly List<LooseHostageRecord> Items = new List<LooseHostageRecord>();

	public static string DefaultPath()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Hostage", "hostages.json");
	}

	public LooseHostageRecord Find(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		for (int i = 0; i < Items.Count; i++)
		{
			if (string.Equals(Items[i].Id, id, StringComparison.OrdinalIgnoreCase))
			{
				return Items[i];
			}
		}
		return null;
	}

	public void Upsert(LooseHostageRecord rec)
	{
		if (rec == null || string.IsNullOrEmpty(rec.Id))
		{
			return;
		}
		for (int i = 0; i < Items.Count; i++)
		{
			if (string.Equals(Items[i].Id, rec.Id, StringComparison.OrdinalIgnoreCase))
			{
				Items[i] = rec;
				return;
			}
		}
		Items.Add(rec);
	}

	public bool Remove(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return false;
		}
		for (int i = Items.Count - 1; i >= 0; i--)
		{
			if (string.Equals(Items[i].Id, id, StringComparison.OrdinalIgnoreCase))
			{
				Items.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	public int Dedup(bool byPosition = true)
	{
		int removed = 0;
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int j = 0;
		while (j < Items.Count)
		{
			string id = Items[j]?.Id;
			if (string.IsNullOrEmpty(id) || !seen.Add(id))
			{
				Items.RemoveAt(j);
				removed++;
			}
			else
			{
				j++;
			}
		}
		if (!byPosition)
		{
			return removed;
		}
		for (int i = 0; i < Items.Count; i++)
		{
			LooseHostageRecord a = Items[i];
			for (int k = Items.Count - 1; k > i; k--)
			{
				LooseHostageRecord b = Items[k];
				if (a.ModelHash == b.ModelHash)
				{
					float dx = a.X - b.X;
					float dy = a.Y - b.Y;
					float dz = a.Z - b.Z;
					if (dx * dx + dy * dy + dz * dz <= 1f)
					{
						Items.RemoveAt(k);
						removed++;
					}
				}
			}
		}
		return removed;
	}

	public void ReplaceAll(IList<LooseHostageRecord> recs)
	{
		Items.Clear();
		if (recs != null)
		{
			for (int i = 0; i < recs.Count; i++)
			{
				Upsert(recs[i]);
			}
			Dedup(byPosition: false);
		}
	}

	public string Serialize()
	{
		StringBuilder sb = new StringBuilder(256 + Items.Count * 220);
		sb.Append("{\n  \"version\": ").Append(1).Append(",\n  \"hostages\": [");
		for (int i = 0; i < Items.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(',');
			}
			sb.Append('\n');
			WriteRecord(sb, Items[i], "    ");
		}
		if (Items.Count > 0)
		{
			sb.Append('\n');
		}
		sb.Append("  ]\n}\n");
		return sb.ToString();
	}

	public static LooseHostageStore Parse(string json)
	{
		LooseHostageStore store = new LooseHostageStore();
		if (string.IsNullOrWhiteSpace(json))
		{
			return store;
		}
		foreach (LooseHostageRecord rec in LooseHostageJson.Read(json))
		{
			store.Upsert(rec);
		}
		store.Dedup();
		return store;
	}

	public static LooseHostageStore LoadFrom(string path)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return new LooseHostageStore();
		}
		return Parse(File.ReadAllText(path, Encoding.UTF8));
	}

	public void SaveTo(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new ArgumentException("path");
		}
		string dir = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(dir))
		{
			Directory.CreateDirectory(dir);
		}
		string json = Serialize();
		string tmp = path + ".tmp";
		File.WriteAllText(tmp, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		if (File.Exists(path))
		{
			string bak = path + ".bak";
			try
			{
				File.Copy(path, bak, overwrite: true);
			}
			catch
			{
			}
			try
			{
				File.Replace(tmp, path, null);
				return;
			}
			catch
			{
				File.Delete(path);
				File.Move(tmp, path);
				return;
			}
		}
		File.Move(tmp, path);
	}

	private static void WriteRecord(StringBuilder sb, LooseHostageRecord r, string ind)
	{
		if (r == null)
		{
			r = new LooseHostageRecord();
		}
		sb.Append(ind).Append("{\n");
		Field(sb, ind, "id", Quote(r.Id ?? ""), comma: true);
		Field(sb, ind, "modelHash", Num(r.ModelHash), comma: true);
		Field(sb, ind, "x", Flt(r.X), comma: true);
		Field(sb, ind, "y", Flt(r.Y), comma: true);
		Field(sb, ind, "z", Flt(r.Z), comma: true);
		Field(sb, ind, "heading", Flt(r.Heading), comma: true);
		Field(sb, ind, "tied", r.Tied ? "true" : "false", comma: true);
		Field(sb, ind, "shackled", r.Shackled ? "true" : "false", comma: true);
		Field(sb, ind, "outfitHash", Num(r.OutfitHash), comma: true);
		Field(sb, ind, "preset", r.Preset.ToString(CultureInfo.InvariantCulture), comma: true);
		Field(sb, ind, "savedAtUtc", Quote(r.SavedAtUtc ?? ""), comma: false);
		sb.Append('\n').Append(ind).Append('}');
	}

	private static void Field(StringBuilder sb, string ind, string name, string val, bool comma)
	{
		sb.Append(ind).Append("  \"").Append(name)
			.Append("\": ")
			.Append(val);
		if (comma)
		{
			sb.Append(",\n");
		}
	}

	private static string Num(uint n)
	{
		return n.ToString(CultureInfo.InvariantCulture);
	}

	private static string Flt(float f)
	{
		return f.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private static string Quote(string s)
	{
		if (s == null)
		{
			s = "";
		}
		StringBuilder sb = new StringBuilder(s.Length + 2);
		sb.Append('"');
		foreach (char c in s)
		{
			switch (c)
			{
			case '"':
				sb.Append("\\\"");
				continue;
			case '\\':
				sb.Append("\\\\");
				continue;
			case '\n':
				sb.Append("\\n");
				continue;
			case '\r':
				sb.Append("\\r");
				continue;
			case '\t':
				sb.Append("\\t");
				continue;
			}
			if (c < ' ')
			{
				StringBuilder stringBuilder = sb.Append("\\u");
				int num = c;
				stringBuilder.Append(num.ToString("x4"));
			}
			else
			{
				sb.Append(c);
			}
		}
		sb.Append('"');
		return sb.ToString();
	}
}

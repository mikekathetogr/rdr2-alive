using System;
using System.Collections.Generic;
using System.Text;

namespace OutfitMod;

internal static class TracerPatcher
{
	public static TracerScanResult Run(ITracerMemory mem, bool patch, long maxBytes = 17179869184L, int chunk = 4194304, bool byContent = false)
	{
		TracerScanResult res = new TracerScanResult();
		try
		{
			if (mem == null)
			{
				res.Status = TracerStatus.Error;
				res.Detail = "no memory reader";
				return res;
			}
			if (chunk < 4096)
			{
				chunk = 4096;
			}
			chunk &= -8;
			int overlap = 64;
			byte[] buf = new byte[chunk + overlap];
			List<ulong> cands = new List<ulong>();
			List<(ulong, int)> hits = new List<(ulong, int)>();
			foreach (KeyValuePair<ulong, ulong> rg in mem.Regions())
			{
				ulong rb = rg.Key;
				ulong rs = rg.Value;
				if (rs < 64)
				{
					continue;
				}
				res.Regions++;
				ulong start = (rb + 7) & 0xFFFFFFFFFFFFFFF8uL;
				ulong end = rb + rs;
				for (ulong a = start; a + 64 <= end; a += (ulong)chunk)
				{
					if (res.BytesScanned >= maxBytes)
					{
						res.Detail = "scan cap " + (maxBytes >> 20) + "MB reached";
						goto end_IL_0149;
					}
					ulong left = end - a;
					int m = (int)Math.Min((ulong)(chunk + overlap), left);
					if (mem.Read(a, buf, 0, m))
					{
						res.BytesScanned += Math.Min(chunk, m);
						FindRuns(buf, m, a, cands);
						if (byContent)
						{
							FindStructs(buf, m, a, hits);
						}
					}
				}
				continue;
				end_IL_0149:
				break;
			}
			res.Candidates = cands.Count;
			if (cands.Count == 0 && !byContent)
			{
				res.Status = TracerStatus.ScanMiss;
				if (res.Detail.Length == 0)
				{
					res.Detail = "tracer key run not found";
				}
				return res;
			}
			List<(ulong, ulong, TracerEntry[])> good = new List<(ulong, ulong, TracerEntry[])>();
			string lastWhy = "";
			byte[] pair = new byte[64];
			TracerEntry[] array;
			foreach (ulong l in cands)
			{
				if (!mem.Read(l, pair, 0, pair.Length))
				{
					lastWhy = "map unreadable";
					continue;
				}
				TracerEntry[] es = new TracerEntry[4];
				bool ok = true;
				ulong hdr = 0uL;
				for (int j = 0; j < 4 && ok; j++)
				{
					uint k = BitConverter.ToUInt32(pair, j * 16);
					ulong p = BitConverter.ToUInt64(pair, j * 16 + 8);
					if (k != TracerSpec.Keys[j])
					{
						ok = false;
						lastWhy = "key changed";
						break;
					}
					if (p == 0L || (p & 7) != 0L)
					{
						ok = false;
						lastWhy = "entry " + j + " pointer 0x" + p.ToString("X") + " not a struct pointer";
						break;
					}
					byte[] s = new byte[32];
					if (!mem.Read(p, s, 0, s.Length))
					{
						ok = false;
						lastWhy = "entry " + j + " unreadable at 0x" + p.ToString("X");
						break;
					}
					string why;
					TracerSpec.State st = TracerSpec.Classify(s, j, out why);
					if (st == TracerSpec.State.Bad)
					{
						ok = false;
						lastWhy = "entry 0x" + TracerSpec.Keys[j].ToString("X8") + " " + why;
						if (res.Dump.Length == 0)
						{
							res.Dump = "pair " + Hex(pair, 0, 16) + " -> @0x" + p.ToString("X") + " " + Hex(s, 0, 32) + " '" + Txt(s) + "'";
						}
						break;
					}
					ulong h = BitConverter.ToUInt64(s, 0);
					if (j == 0)
					{
						hdr = h;
					}
					else if (h != hdr)
					{
						ok = false;
						lastWhy = "entry " + j + " header differs (not one struct type)";
						break;
					}
					es[j] = new TracerEntry
					{
						Key = k,
						PtfxHash = TracerSpec.Ptfx[j],
						Addr = p,
						Original = s,
						WasVanilla = (st == TracerSpec.State.Vanilla)
					};
				}
				if (!ok)
				{
					continue;
				}
				if (hdr != 0L && !mem.InModule(hdr))
				{
					lastWhy = "header 0x" + hdr.ToString("X") + " is not a vtable in the game module";
					continue;
				}
				HashSet<ulong> set2 = new HashSet<ulong>();
				array = es;
				foreach (TracerEntry e2 in array)
				{
					set2.Add(e2.Addr);
				}
				if (set2.Count != 4)
				{
					lastWhy = "entries overlap";
					continue;
				}
				bool dup = false;
				foreach (var g in good)
				{
					bool same = true;
					for (int i = 0; i < 4; i++)
					{
						if (g.Item3[i].Addr != es[i].Addr)
						{
							same = false;
							break;
						}
					}
					if (same)
					{
						dup = true;
						break;
					}
				}
				if (!dup)
				{
					good.Add((l, hdr, es));
				}
			}
			if (good.Count == 0 && byContent)
			{
				string cwhy;
				TracerEntry[] set = PickByContent(mem, hits, res, out cwhy);
				if (set != null)
				{
					good.Add((0uL, BitConverter.ToUInt64(set[0].Original, 0), set));
					res.ByContent = true;
				}
				else
				{
					lastWhy = ((cands.Count == 0) ? "no key run; " : (lastWhy + "; ")) + "by contents: " + cwhy;
				}
			}
			if (good.Count == 0)
			{
				res.Status = ((cands.Count == 0 && hits.Count == 0) ? TracerStatus.ScanMiss : TracerStatus.Refused);
				res.Detail = ((cands.Count > 0) ? "key run found but validation failed: " : "") + lastWhy;
				return res;
			}
			if (good.Count > 1)
			{
				res.Status = TracerStatus.Refused;
				res.Detail = good.Count + " different tracer sets matched - ambiguous, not touching memory";
				return res;
			}
			(ulong, ulong, TracerEntry[]) pick = good[0];
			res.MapAddr = pick.Item1;
			res.Header = pick.Item2;
			res.HeaderInModule = pick.Item2 != 0L && mem.InModule(pick.Item2);
			res.Entries.AddRange(pick.Item3);
			res.Valid = 4;
			bool anyVanilla = false;
			array = pick.Item3;
			for (int n = 0; n < array.Length; n++)
			{
				if (array[n].WasVanilla)
				{
					anyVanilla = true;
				}
			}
			if (!anyVanilla)
			{
				res.Status = TracerStatus.AlreadyPatched;
				return res;
			}
			if (!patch)
			{
				res.Status = TracerStatus.Refused;
				res.Detail = "found 4/4 (dry run, patch off)";
				return res;
			}
			byte[] chk = new byte[32];
			array = pick.Item3;
			foreach (TracerEntry e in array)
			{
				if (e.WasVanilla)
				{
					if (!mem.Read(e.Addr, chk, 0, chk.Length) || TracerSpec.Classify(chk, Array.IndexOf(TracerSpec.Keys, e.Key), out var why2) != TracerSpec.State.Vanilla)
					{
						res.Detail = "entry 0x" + e.Key.ToString("X8") + " changed before write";
					}
					else if (mem.Write(e.Addr + 12, TracerSpec.Zero12, 0, 12) && mem.Write(e.Addr + 24, TracerSpec.Zero1, 0, 1) && mem.Read(e.Addr, chk, 0, chk.Length) && TracerSpec.Classify(chk, Array.IndexOf(TracerSpec.Keys, e.Key), out why2) == TracerSpec.State.Patched)
					{
						res.Patched++;
					}
					else
					{
						res.Detail = "entry 0x" + e.Key.ToString("X8") + " write/read-back failed";
					}
				}
			}
			int need = 0;
			array = pick.Item3;
			for (int n = 0; n < array.Length; n++)
			{
				if (array[n].WasVanilla)
				{
					need++;
				}
			}
			res.Status = ((res.Patched == need) ? TracerStatus.Patched : TracerStatus.WriteFailed);
			return res;
		}
		catch (Exception ex)
		{
			res.Status = TracerStatus.Error;
			res.Detail = ex.GetType().Name + ": " + ex.Message;
			return res;
		}
	}

	internal static string Hex(byte[] b, int o, int n)
	{
		StringBuilder sb = new StringBuilder(n * 2);
		for (int i = o; i < o + n && i < b.Length; i++)
		{
			sb.Append(b[i].ToString("X2"));
		}
		return sb.ToString();
	}

	internal static string Txt(byte[] b)
	{
		StringBuilder sb = new StringBuilder(b.Length);
		foreach (byte c in b)
		{
			sb.Append((char)((c >= 32 && c < 127 && c != 39) ? c : 46));
		}
		return sb.ToString();
	}

	internal unsafe static void FindStructs(byte[] buf, int n, ulong baseAddr, List<(ulong addr, int kind)> outList)
	{
		if (n < 32)
		{
			return;
		}
		uint h2 = TracerSpec.Ptfx[0];
		uint h3 = TracerSpec.Ptfx[1];
		uint h4 = TracerSpec.Ptfx[2];
		int last = n - 32;
		fixed (byte* p = buf)
		{
			for (int i = 0; i <= last; i += 8)
			{
				uint h = *(uint*)(p + i + 8);
				int kind = ((h != h2) ? ((h == h3) ? 1 : ((h == h4) ? 2 : (-1))) : 0);
				if (kind >= 0 && (*(float*)(p + i + 12) == 100f || *(uint*)(p + i + 12) == 0))
				{
					ulong a = baseAddr + (ulong)i;
					if (outList.Count < 256 && !outList.Contains((a, kind)))
					{
						outList.Add((a, kind));
					}
				}
			}
		}
	}

	internal static TracerEntry[] PickByContent(ITracerMemory mem, List<(ulong addr, int kind)> hits, TracerScanResult res, out string why)
	{
		why = "";
		byte[] s = new byte[32];
		List<TracerEntry>[] byKind = new List<TracerEntry>[3]
		{
			new List<TracerEntry>(),
			new List<TracerEntry>(),
			new List<TracerEntry>()
		};
		int[] all = new int[3];
		foreach (var (addr, kind) in hits)
		{
			if (!mem.Read(addr, s, 0, s.Length))
			{
				continue;
			}
			int idx = ((kind == 2) ? 2 : kind);
			string why2;
			TracerSpec.State st = TracerSpec.Classify(s, idx, out why2);
			if (st != 0)
			{
				all[kind]++;
				ulong h = BitConverter.ToUInt64(s, 0);
				if (h != 0L && mem.InModule(h))
				{
					byKind[kind].Add(new TracerEntry
					{
						Addr = addr,
						PtfxHash = TracerSpec.Ptfx[idx],
						Original = (byte[])s.Clone(),
						WasVanilla = (st == TracerSpec.State.Vanilla)
					});
				}
			}
		}
		res.ContentCounts = "CF93=" + all[0] + "(vt " + byKind[0].Count + ") 8565=" + all[1] + "(vt " + byKind[1].Count + ") AA51=" + all[2] + "(vt " + byKind[2].Count + ")";
		if (byKind[0].Count != 1 || byKind[1].Count != 1 || byKind[2].Count != 2)
		{
			why = "need exactly 1+1+2 live structs with a game vtable, saw " + byKind[0].Count + "+" + byKind[1].Count + "+" + byKind[2].Count;
			return null;
		}
		TracerEntry[] es = new TracerEntry[4]
		{
			byKind[0][0],
			byKind[1][0],
			byKind[2][0],
			byKind[2][1]
		};
		ulong hdr = BitConverter.ToUInt64(es[0].Original, 0);
		TracerEntry[] array = es;
		for (int j = 0; j < array.Length; j++)
		{
			if (BitConverter.ToUInt64(array[j].Original, 0) != hdr)
			{
				why = "the four structs have different vtables";
				return null;
			}
		}
		HashSet<ulong> seen = new HashSet<ulong>();
		array = es;
		foreach (TracerEntry e in array)
		{
			for (ulong o = 0uL; o < 32; o += 8)
			{
				if (!seen.Add(e.Addr + o))
				{
					why = "structs overlap";
					return null;
				}
			}
		}
		for (int i = 0; i < 4; i++)
		{
			es[i].Key = TracerSpec.Keys[i];
		}
		return es;
	}

	internal unsafe static void FindRuns(byte[] buf, int n, ulong baseAddr, List<ulong> outList)
	{
		if (n < 64)
		{
			return;
		}
		uint k0 = TracerSpec.Keys[0];
		uint k1 = TracerSpec.Keys[1];
		uint k2 = TracerSpec.Keys[2];
		uint k3 = TracerSpec.Keys[3];
		int last = n - 64;
		fixed (byte* p = buf)
		{
			for (int i = 0; i <= last; i += 8)
			{
				if (*(uint*)(p + i) == k0 && *(uint*)(p + i + 16) == k1 && *(uint*)(p + i + 32) == k2 && *(uint*)(p + i + 48) == k3)
				{
					ulong a = baseAddr + (ulong)i;
					if (!outList.Contains(a))
					{
						outList.Add(a);
					}
					if (outList.Count > 64)
					{
						return;
					}
				}
			}
		}
	}

	public static int Restore(ITracerMemory mem, TracerScanResult r)
	{
		int j = 0;
		if (mem == null || r == null)
		{
			return 0;
		}
		try
		{
			byte[] chk = new byte[32];
			foreach (TracerEntry e in r.Entries)
			{
				if (e.WasVanilla && e.Original != null)
				{
					int i = Array.IndexOf(TracerSpec.Keys, e.Key);
					if (mem.Read(e.Addr, chk, 0, chk.Length) && TracerSpec.Classify(chk, i, out var _) == TracerSpec.State.Patched && mem.Write(e.Addr + 12, e.Original, 12, 12) && mem.Write(e.Addr + 24, e.Original, 24, 1))
					{
						j++;
					}
				}
			}
		}
		catch
		{
		}
		return j;
	}
}

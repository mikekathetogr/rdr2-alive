using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace OutfitMod;

internal sealed class Win32TracerMemory : ITracerMemory
{
	private struct MBI
	{
		public IntPtr BaseAddress;

		public IntPtr AllocationBase;

		public uint AllocationProtect;

		public ushort PartitionId;

		public UIntPtr RegionSize;

		public uint State;

		public uint Protect;

		public uint Type;
	}

	private const uint MEM_COMMIT = 4096u;

	private const uint MEM_PRIVATE = 131072u;

	private const uint MEM_IMAGE = 16777216u;

	private const uint PAGE_READWRITE = 4u;

	private const uint PAGE_GUARD = 256u;

	private const uint PAGE_NOCACHE = 512u;

	private const uint PAGE_WRITECOMBINE = 1024u;

	private readonly IntPtr _proc = GetCurrentProcess();

	public readonly ulong ModuleBase;

	public readonly ulong ModuleSize;

	[DllImport("kernel32.dll")]
	private static extern UIntPtr VirtualQuery(IntPtr lpAddress, out MBI lpBuffer, UIntPtr dwLength);

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr GetModuleHandleW(string name);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool ReadProcessMemory(IntPtr h, IntPtr addr, IntPtr buf, UIntPtr size, out UIntPtr done);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(IntPtr h, IntPtr addr, IntPtr buf, UIntPtr size, out UIntPtr done);

	[DllImport("kernel32.dll")]
	private static extern bool FlushInstructionCache(IntPtr h, IntPtr addr, UIntPtr size);

	public Win32TracerMemory()
	{
		try
		{
			ModuleBase = (ulong)GetModuleHandleW(null).ToInt64();
			byte[] b = new byte[4];
			if (ModuleBase != 0L && Read(ModuleBase + 60, b, 0, 4))
			{
				uint lfanew = BitConverter.ToUInt32(b, 0);
				if (lfanew < 4096 && Read(ModuleBase + lfanew + 80, b, 0, 4))
				{
					ModuleSize = BitConverter.ToUInt32(b, 0);
				}
			}
		}
		catch
		{
		}
	}

	public IEnumerable<KeyValuePair<ulong, ulong>> Regions()
	{
		ulong a = 65536uL;
		ulong max = 140737488289792uL;
		UIntPtr size = (UIntPtr)(ulong)Marshal.SizeOf(typeof(MBI));
		MBI i;
		while (a < max && !(VirtualQuery((IntPtr)(long)a, out i, size) == UIntPtr.Zero))
		{
			ulong rb = (ulong)i.BaseAddress.ToInt64();
			ulong rs = i.RegionSize.ToUInt64();
			if (rs == 0L)
			{
				break;
			}
			uint prot = i.Protect;
			if (i.State == 4096 && (i.Type == 131072 || i.Type == 16777216) && (prot & 0xFF) == 4 && (prot & 0x700) == 0)
			{
				yield return new KeyValuePair<ulong, ulong>(rb, rs);
			}
			ulong next = rb + rs;
			if (next <= a)
			{
				break;
			}
			a = next;
		}
	}

	public unsafe bool Read(ulong addr, byte[] buf, int offset, int count)
	{
		if (buf == null || offset < 0 || count <= 0 || offset + count > buf.Length)
		{
			return false;
		}
		fixed (byte* p = buf)
		{
			if (ReadProcessMemory(_proc, (IntPtr)(long)addr, (IntPtr)(p + offset), (UIntPtr)(uint)count, out var done))
			{
				return done.ToUInt64() == (ulong)count;
			}
			return false;
		}
	}

	public unsafe bool Write(ulong addr, byte[] data, int offset, int count)
	{
		if (data == null || offset < 0 || count <= 0 || offset + count > data.Length)
		{
			return false;
		}
		fixed (byte* p = data)
		{
			if (WriteProcessMemory(_proc, (IntPtr)(long)addr, (IntPtr)(p + offset), (UIntPtr)(uint)count, out var done))
			{
				return done.ToUInt64() == (ulong)count;
			}
			return false;
		}
	}

	public bool InModule(ulong p)
	{
		if (ModuleBase != 0L && ModuleSize != 0L && p >= ModuleBase)
		{
			return p < ModuleBase + ModuleSize;
		}
		return false;
	}
}

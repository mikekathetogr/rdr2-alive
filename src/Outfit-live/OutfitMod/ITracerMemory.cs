using System.Collections.Generic;

namespace OutfitMod;

internal interface ITracerMemory
{
	IEnumerable<KeyValuePair<ulong, ulong>> Regions();

	bool Read(ulong addr, byte[] buf, int offset, int count);

	bool Write(ulong addr, byte[] data, int offset, int count);

	bool InModule(ulong p);
}

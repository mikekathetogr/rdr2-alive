using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal sealed class TracerScanResult
{
	public TracerStatus Status;

	public int Patched;

	public int Valid;

	public ulong MapAddr;

	public ulong Header;

	public bool HeaderInModule;

	public long BytesScanned;

	public int Regions;

	public int Candidates;

	public string Detail = "";

	public string Dump = "";

	public bool ByContent;

	public string ContentCounts = "";

	public readonly List<TracerEntry> Entries = new List<TracerEntry>();

	public string LogLine(long ms)
	{
		string where = ((MapAddr != 0L) ? (" map=0x" + MapAddr.ToString("X")) : (ByContent ? " found_by=contents" : "")) + ((MapAddr != 0L || ByContent) ? (" vt=" + ((Header == 0L) ? "zero" : (HeaderInModule ? "module" : "foreign"))) : "") + ((ContentCounts.Length > 0) ? (" content[" + ContentCounts + "]") : "");
		string scan = " scanned=" + (BytesScanned >> 20).ToString(CultureInfo.InvariantCulture) + "MB regions=" + Regions + " candidates=" + Candidates + " in " + ms + "ms";
		return Status switch
		{
			TracerStatus.Patched => "NO_TRAILS patched " + Patched + "/4 entries (" + Valid + "/4 validated)" + where + scan, 
			TracerStatus.AlreadyPatched => "NO_TRAILS already_patched " + Valid + "/4 entries" + where + scan, 
			TracerStatus.ScanMiss => "NO_TRAILS scan_miss (nothing written)" + scan + ((Detail.Length > 0) ? (" - " + Detail) : ""), 
			TracerStatus.Refused => "NO_TRAILS refused (nothing written): " + Detail + where + scan, 
			TracerStatus.WriteFailed => "NO_TRAILS write_failed: " + Detail + where + scan, 
			TracerStatus.Error => "NO_TRAILS error (nothing written): " + Detail + scan, 
			_ => "NO_TRAILS not run", 
		};
	}
}

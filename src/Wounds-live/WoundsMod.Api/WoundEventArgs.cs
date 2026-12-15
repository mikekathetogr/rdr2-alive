using System;

namespace WoundsMod.Api;

public sealed class WoundEventArgs : EventArgs
{
	public int PedHandle { get; internal set; }

	public bool IsPlayer { get; internal set; }

	public string Detail { get; internal set; }

	public string[] Wounds { get; internal set; }

	public float Blood { get; internal set; }

	public int SourceHandle { get; internal set; }

	public int GameTimeMs { get; internal set; }
}

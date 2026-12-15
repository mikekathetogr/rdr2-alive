using System;

namespace HostageMod.Api;

public sealed class HostageEventArgs : EventArgs
{
	public int PedHandle { get; internal set; }

	public HostageState State { get; internal set; }

	public CaptureSource Source { get; internal set; }

	public string Detail { get; internal set; }

	public int KillerHandle { get; internal set; }

	public uint WeaponHash { get; internal set; }

	public int GameTimeMs { get; internal set; }
}

namespace NemesisSystem;

internal sealed class P4DrCfg
{
	public bool Enabled = true;

	public bool Notify = true;

	public int SnapshotMs = 3000;

	public int BaselineMs = 60000;

	public int SettleMs = 8000;

	public int ConfirmMs = 1500;

	public int MaxDeadMs = 300000;

	public int SlowFeedMs = 15000;

	public string Folder = "C:\\Users\\mikef\\modder\\deathreports";
}

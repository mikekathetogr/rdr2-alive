using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal sealed class P4UndoCfg
{
	public bool Extend = true;

	public int WindowMinutes = 30;

	[SpecialName]
	public int get_WindowMs()
	{
		return WindowMinutes * 60000;
	}
}

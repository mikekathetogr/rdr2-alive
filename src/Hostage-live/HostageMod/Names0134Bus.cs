using System;

namespace HostageMod;

internal static class Names0134Bus
{
	private static Func<int, string> _outfitNameOf;

	private static int _at;

	public static string Outfit(int ped)
	{
		if (ped == 0)
		{
			return null;
		}
		int now = Environment.TickCount;
		if (_outfitNameOf == null && (now - _at > 3000 || now < _at))
		{
			_at = now;
			try
			{
				_outfitNameOf = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NameOf") as Func<int, string>;
			}
			catch
			{
			}
		}
		try
		{
			return _outfitNameOf?.Invoke(ped);
		}
		catch
		{
			return null;
		}
	}

	public static string Shown(Hostage h)
	{
		if (h == null)
		{
			return null;
		}
		if (!Names0134.RealNames)
		{
			return h.Label;
		}
		string nem = null;
		try
		{
			nem = NemesisBridge.NameOf(h.Ped);
		}
		catch
		{
		}
		return Names0134.Pick(on: true, nem, Names0134.Good(nem) ? null : Outfit(h.Ped), h.Label);
	}
}

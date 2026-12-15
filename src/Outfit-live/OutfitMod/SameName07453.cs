using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

// 0.7.453 (Mike 22:18): "I freed this man and he is still held" - he freed Eph Fortune o144, but a second, different
// man also named Eph Fortune (o159) is held by Laramie elsewhere. Two roster men may never share a name: the newer
// one gets a fresh name (same rules as every new recruit), once, with a line telling you who is who.
public sealed partial class OutfitScript
{
	private int _snNext07453;

	private void SameNameTick07453(int now)
	{
		if (!Cfg.UniqueCrewNames || now < _snNext07453 || Store.Data?.Members == null)
		{
			return;
		}
		_snNext07453 = now + 10000;
		List<Member> all = Store.Data.Members;
		foreach (IGrouping<string, Member> g in from m in all
			where !string.IsNullOrEmpty(m.Name)
			group m by m.Name.Trim().ToLowerInvariant())
		{
			List<Member> list = g.OrderBy((Member m) => IdNum07453(m.Id)).ToList();
			for (int i = 1; i < list.Count; i++)
			{
				Member m2 = list[i];
				string old = m2.Name;
				string fresh = RandomName();
				int guard = 0;
				while (guard++ < 30 && all.Any((Member o) => string.Equals(o.Name, fresh, StringComparison.OrdinalIgnoreCase)))
				{
					fresh = RandomName();
				}
				m2.Name = fresh;
				Store.Dirty();
				string where = ((m2.State == "held") ? (" - he's the one held by " + (m2.HeldBy ?? "rivals") + ((m2.RescueDistrict != null) ? (" in " + m2.RescueDistrict) : "")) : "");
				Log.Info("[SAMENAME] two men named " + old + " (" + list[0].Id + " " + list[0].State + ", " + m2.Id + " " + m2.State + "): " + m2.Id + " is now " + fresh + " (0.7.453)");
				Say("Two of your men were both called " + old + ". The second now goes by " + fresh + where + ".");
			}
		}
	}

	private static int IdNum07453(string id)
	{
		int n;
		return (id != null && id.Length > 1 && int.TryParse(id.Substring(1), out n)) ? n : int.MaxValue;
	}
}

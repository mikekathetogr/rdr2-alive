using System;
using System.Collections.Generic;
using System.Linq;
using RDR2.Native;

namespace OutfitMod;

// 0.7.488 (Mike 12 Dec 21:05: "i dont need 'rival camps' to be an option of their own i should just be able to see them on
// the map"): every rival camp you have found yourself now keeps a map marker named "<camp> (<gang>)" for good, and the
// F2 "Rival camps" tab is gone. Hideouts are still never marked (Nemesis keeps them secret until you find them another way).
// Markers refresh every 5 s with the camps bus (a camp that changes hands is renamed; one that disappears loses its marker).
// Log [CAMPMAP]. Kill switch: Outfit.ini RivalCampsOnMap=false (tab back, no permanent markers).
public sealed partial class OutfitScript
{
	private readonly Dictionary<string, (int blip, string name)> _campMap07488 = new Dictionary<string, (int, string)>();

	private void CampsOnMapTick07488()
	{
		if (!Cfg.RivalCampsOnMap)
		{
			CampsOnMapClear07488();
			return;
		}
		if (_campsBus == null || _camps == null)
		{
			return;
		}
		HashSet<string> seen = new HashSet<string>(AllySave07427().CampsSeen);
		HashSet<string> want = new HashSet<string>();
		foreach (Camps07427.Site c in _camps)
		{
			if (c.Hideout || !seen.Contains(c.Id))
			{
				continue;
			}
			// 0.7.526 (Q1): no marker for a camp nobody holds (Nemesis says owner 'none', e.g. a wiped-out gang). Outfit.ini EmptyCampsUnmarked=false.
			if (Cfg.EmptyCampsUnmarked07526 && (string.IsNullOrEmpty(c.Owner) || c.Owner == "none"))
			{
				continue;
			}
			want.Add(c.Id);
			string owner = (string.IsNullOrEmpty(c.Owner) || c.Owner == "none") ? "empty" : DipName07425(c.Owner);
			string name = (c.Label ?? "camp") + " (" + owner + ")";
			if (_campMap07488.TryGetValue(c.Id, out (int, string) have))
			{
				if (have.Item2 != name)
				{
					try
					{
						MAP._SET_BLIP_NAME(have.Item1, name);
					}
					catch
					{
					}
					_campMap07488[c.Id] = (have.Item1, name);
					Log.Info("[CAMPMAP] " + c.Id + " is now " + name);
				}
				continue;
			}
			try
			{
				int b = MAP.BLIP_ADD_FOR_COORDS(N.Hash2("BLIP_STYLE_POI"), c.X, c.Y, c.Z);
				if (b != 0)
				{
					// 0.7.506 (Mike 12 Dec 21:47, map screenshot: "what is this just a camp? random camp? i thougt there was another
					// symbol for the camps"): rival camps were a plain red pin. Now they use the camp-tent icon (the same one the Nemesis
					// map uses for camp sites); your own camp keeps its strongbox icon. Kill: Outfit.ini RivalCampTentIcon=false.
					if (Cfg.RivalCampTentIcon07506)
					{
						try
						{
							MAP.SET_BLIP_SPRITE(b, MISC.GET_HASH_KEY("blip_camp_tent"), p2: true);
						}
						catch
						{
						}
					}
					MAP._SET_BLIP_NAME(b, name);
					_campMap07488[c.Id] = (b, name);
					Log.Info("[CAMPMAP] marked " + name);
				}
			}
			catch (Exception ex)
			{
				Log.Dbg("[CAMPMAP] mark: " + ex.Message);
			}
		}
		foreach (string id in _campMap07488.Keys.ToList())
		{
			if (!want.Contains(id))
			{
				try
				{
					N.RemoveBlip(_campMap07488[id].blip);
				}
				catch
				{
				}
				_campMap07488.Remove(id);
				Log.Info("[CAMPMAP] unmarked " + id);
			}
		}
	}

	private void CampsOnMapClear07488()
	{
		if (_campMap07488.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, (int blip, string name)> kv in _campMap07488.ToList())
		{
			try
			{
				N.RemoveBlip(kv.Value.blip);
			}
			catch
			{
			}
		}
		_campMap07488.Clear();
	}
}

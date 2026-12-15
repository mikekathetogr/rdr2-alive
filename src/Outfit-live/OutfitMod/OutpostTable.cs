using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class OutpostTable
{
	public static readonly List<OutpostSpot> All = new List<OutpostSpot>
	{
		new OutpostSpot("hrt_emerald_ranch", "heartlands", "Emerald Ranch", OutpostKind.Ranch, 1432f, 318f, 89f, 80),
		new OutpostSpot("hrt_oil_fields", "heartlands", "Heartland Oil Fields", OutpostKind.Settlement, 515f, 645f, 115f, 70),
		new OutpostSpot("hrt_flatneck", "heartlands", "Flatneck Station", OutpostKind.Settlement, -305f, -352f, 88f, 50),
		new OutpostSpot("hrt_roadcamp_south", "heartlands", "roadside camp south of Valentine", OutpostKind.RoadCamp, -191.8f, 294.7f, 97.5f, 30),
		new OutpostSpot("hrt_roadcamp_east", "heartlands", "roadside camp east of Valentine", OutpostKind.RoadCamp, 182.8f, 344.3f, 121.4f, 25),
		new OutpostSpot("hrt_lookout_overflow", "heartlands", "lookout above the Heartland Overflow", OutpostKind.Lookout, 649.7f, -111.8f, 150.6f, 10),
		new OutpostSpot("hrt_lookout_north", "heartlands", "lookout north of the oil fields", OutpostKind.Lookout, 275.6f, 835.1f, 191.2f, 8),
		new OutpostSpot("bgv_wallace", "big_valley", "Wallace Station", OutpostKind.Settlement, -1275f, 418f, 95f, 45),
		new OutpostSpot("bgv_riggs", "big_valley", "Riggs Station", OutpostKind.Settlement, -1070f, -560f, 83f, 40),
		new OutpostSpot("bgv_roadcamp", "big_valley", "roadside camp east of Strawberry", OutpostKind.RoadCamp, -1118.4f, -220.2f, 91.2f, 25),
		new OutpostSpot("bgv_lookout", "big_valley", "lookout on Mount Shann", OutpostKind.Lookout, -2601.2f, -24.6f, 161.5f, 8),
		new OutpostSpot("roa_vanhorn", "roanoke", "Van Horn Trading Post", OutpostKind.Settlement, 2990f, 610f, 46f, 55),
		new OutpostSpot("roa_roadcamp", "roanoke", "roadside camp in Roanoke Ridge", OutpostKind.RoadCamp, 2440f, 644f, 70.4f, 25),
		new OutpostSpot("roa_lookout", "roanoke", "lookout on Roanoke Ridge", OutpostKind.Lookout, 2390.1f, 1022.2f, 90.9f, 8),
		new OutpostSpot("scm_roadcamp", "scarlett_meadows", "roadside camp north of Rhodes", OutpostKind.RoadCamp, 1334.9f, -594.7f, 76.2f, 25),
		new OutpostSpot("scm_lookout", "scarlett_meadows", "lookout south of Rhodes", OutpostKind.Lookout, 1380.3f, -1696.1f, 68.3f, 8),
		new OutpostSpot("hen_macfarlane", "hennigans_stead", "MacFarlane's Ranch", OutpostKind.Ranch, -2385f, -2420f, 60f, 60),
		new OutpostSpot("cml_lookout", "cumberland", "lookout in Cumberland Forest", OutpostKind.Lookout, 645.5f, 1298.7f, 197.1f, 8),
		new OutpostSpot("tal_lookout", "tall_trees", "lookout in Tall Trees", OutpostKind.Lookout, -2429.4f, -1329.6f, 151.9f, 8)
	};

	public static string KindName(OutpostKind k)
	{
		return k switch
		{
			OutpostKind.RoadCamp => "road camp", 
			OutpostKind.Settlement => "settlement", 
			OutpostKind.Ranch => "ranch", 
			_ => "lookout", 
		};
	}

	public static IEnumerable<OutpostSpot> Of(string district)
	{
		return All.Where((OutpostSpot s) => s.District == district);
	}

	public static OutpostSpot Get(string id)
	{
		return All.FirstOrDefault((OutpostSpot s) => s.Id == id);
	}
}

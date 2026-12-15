using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.498 (Mike 12 Dec 20:45 Q15: "whats going on here whats theat further up guy doing patrolling or what"):
//  1) Julius, his hurt captive, stood at camp getting worse: only men RIDING with you heal, and nobody was. Now a captive
//     held at camp who is badly hurt gets patched by your camp men when one of them is near him (Wounds stabilize: the
//     bleeding stops; no full heal). One patch per captive per 5 min. Log [CAMPMEDIC]. Kill: CampMenPatchCaptives=false.
//  2) Mose Childress, a free Laramie man, stood around in your camp during the after-arrest ceasefire. Now a rival gang man
//     who isn't fighting, held, tied or surrendered and hangs around inside your camp for 45 s (no raid on) is sent on his
//     way - he walks out ~150 m. Log [CAMPLOITER]. Kill: RivalsLeaveCamp=false.
public sealed partial class OutfitScript
{
	private int _cmedAt07498;

	private readonly Dictionary<int, int> _cmedDone07498 = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _loiterSince07498 = new Dictionary<int, int>();

	private void CampMedicTick07498(int now)
	{
		if ((!Cfg.CampMenPatchCaptives07498 && !Cfg.RivalsLeaveCamp07498) || !Cfg.CampEnabled || !Store.Data.CampSet)
		{
			return;
		}
		if (now - _cmedAt07498 < 5000 && now >= _cmedAt07498)
		{
			return;
		}
		_cmedAt07498 = now;
		Vector3 cc = CampCenter;
		if (Dist2D(PPos, cc) > 250f)
		{
			_loiterSince07498.Clear();
			return;
		}
		List<int> campMen = new List<int>();
		foreach (int m in _campMen)
		{
			try
			{
				if (N.Exists(m) && !N.IsDead(m) && !N.WoundsHandsOff(m))
				{
					campMen.Add(m);
				}
			}
			catch
			{
			}
		}
		HashSet<int> healing = new HashSet<int>(_hlRuns.Select((HealRun x) => x.Patient));
		HashSet<int> seen = new HashSet<int>();
		Ped[] all;
		try
		{
			all = World.GetAllPeds();
		}
		catch
		{
			return;
		}
		foreach (Ped p in all)
		{
			int h = p?.Handle ?? 0;
			if (h == 0 || h == Player)
			{
				continue;
			}
			try
			{
				if (!N.Exists(h) || N.IsDead(h) || !N.IsHuman(h))
				{
					continue;
				}
				Vector3 at = N.Coords(h);
				if (Dist2D(at, cc) > 45f)
				{
					continue;
				}
				if (Cfg.CampMenPatchCaptives07498 && HealCaptive(h) && !healing.Contains(h))
				{
					if (_cmedDone07498.TryGetValue(h, out var last) && now - last < 300000 && now >= last)
					{
						continue;
					}
					float sev = Severity(h);
					if (sev < Cfg.MedicMinSeverity)
					{
						continue;
					}
					int medic = campMen.FirstOrDefault((int m) => Dist(N.Coords(m), at) < 30f);
					if (medic == 0 && Cfg.CampMedicFix07516)
					{
						medic = campMen.OrderBy((int m) => Dist(N.Coords(m), at)).FirstOrDefault();
					}
					if (medic == 0)
					{
						continue;
					}
					_cmedDone07498[h] = now;
					bool ok = false;
					try
					{
						if (Cfg.CampMedicFix07516)
						{
							string tk = CrewHostageRules.FieldTreatment(Needed(h), TreatOrder);
							float tsk = CrewHostageRules.FieldSkill(MedicOf(CampMemberOf(medic)), Cfg.MedicNoMedsSkillCap);
							if (tk != null)
							{
								ok = WApi<Func<int, int, string, float, bool>>("WoundsMod.v1.ApplyTreatmentBy")?.Invoke(medic, h, tk, tsk) ?? false;
							}
							Log.Info("[CAMPMEDIC] treat " + (tk ?? "nothing field-treatable") + " via Wounds ApplyTreatmentBy -> " + ok + " (0.7.516)");
							if (!ok)
							{
								_cmedDone07498[h] = now - 270000;
							}
						}
						else if (AppDomain.CurrentDomain.GetData("WoundsMod.v1.Command") is Func<string, int, string, bool> cmd)
						{
							ok = cmd("stabilize", h, "");
						}
					}
					catch
					{
					}
					string pn = CmdName(h);
					string mn = CampMemberOf(medic)?.Name ?? "One of your camp men";
					Log.Info("[CAMPMEDIC] " + mn + " patched up captive " + pn + " (sev " + sev.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + ")" + (ok ? " - Wounds stabilized him" : " - Wounds said no"));
					if (ok)
					{
						Report(mn + " patched up " + pn + " at camp. The bleeding's stopped.");
					}
					continue;
				}
				if (!Cfg.RivalsLeaveCamp07498 || _campRaid != null || IsOurMan(h) || _campMen.Contains(h) || IsHostage(h) || HealCaptive(h) || N.IsHogtied(h) || N.IsCuffed(h))
				{
					continue;
				}
				string g = IntimGangOf(h);
				if (g == null || SurrenderWhy07331(h) != null || PED.IS_PED_IN_COMBAT(h, 0))
				{
					continue;
				}
				seen.Add(h);
				if (!_loiterSince07498.TryGetValue(h, out var since))
				{
					_loiterSince07498[h] = now;
					continue;
				}
				if (now - since < 45000)
				{
					continue;
				}
				float dx = at.X - cc.X;
				float dy = at.Y - cc.Y;
				float len = (float)Math.Sqrt(dx * dx + dy * dy);
				if (len < 0.5f)
				{
					dx = 1f;
					dy = 0f;
					len = 1f;
				}
				Vector3 to = new Vector3(cc.X + dx / len * 150f, cc.Y + dy / len * 150f, at.Z);
				N.ClearTasks(h);
				TASK.TASK_FOLLOW_NAV_MESH_TO_COORD(h, to.X, to.Y, to.Z, 1.2f, 60000, 2f, 0, 0f);
				_loiterSince07498[h] = now + 60000;
				Log.Info("[CAMPLOITER] " + CmdName(h) + " (" + g + ") hung around your camp 45 s - sent on his way (~150 m out)");
			}
			catch
			{
			}
		}
		foreach (int k in _loiterSince07498.Keys.Where((int x) => !seen.Contains(x)).ToList())
		{
			_loiterSince07498.Remove(k);
		}
		if (_cmedDone07498.Count > 64)
		{
			_cmedDone07498.Clear();
		}
	}
}


using System;
using System.Collections.Generic;
using System.IO;
using RDR2;

namespace NemesisSystem;

internal static class P4TestBench
{
	private static bool _up;

	private static bool _on = true;

	private static bool _said;

	private static NemesisMod _mod;

	private static readonly List<string> _queue = new List<string>();

	private static readonly object _lock = new object();

	private static int _cfgAt = -1000000;

	private static bool On()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _cfgAt < 20000)
		{
			return _on;
		}
		_cfgAt = tickCount;
		try
		{
			string path = Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), Path.Combine("enRAGE", "nemesis_phase4.ini"));
			_on = !File.Exists(path) || P4TestBenchRules.Parse(File.ReadAllLines(path));
		}
		catch (Exception ex)
		{
			P4Log.Err("testbench ini", ex);
		}
		return _on;
	}

	internal static void Tick(NemesisMod mod)
	{
		_mod = mod;
		if (!On())
		{
			if (_up)
			{
				try
				{
					AppDomain.CurrentDomain.SetData("NemesisMod.v1.TestBenchHook", null);
				}
				catch
				{
				}
				_up = false;
				P4Log.Line("[TESTBENCH-HOOK] off (nemesis_phase4.ini [TestBenchHook] Enabled=false)");
			}
			return;
		}
		if (!_up)
		{
			_up = true;
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.TestBenchHook", new Func<string, string, string>(Hook));
			if (!_said)
			{
				_said = true;
				P4Log.Line("[TESTBENCH-HOOK] bus NemesisMod.v1.TestBenchHook up (nemesis_phase4.ini [TestBenchHook] Enabled=false turns it off)");
			}
		}
		string[] array;
		lock (_lock)
		{
			array = _queue.ToArray();
			_queue.Clear();
		}
		try
		{
			P4HeldDrift.TestTick(mod);
		}
		catch (Exception ex)
		{
			P4Log.Err("helddrift test tick", ex);
		}
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				Run(mod, array[i]);
			}
			catch (Exception ex2)
			{
				P4Log.Err("testbench " + array[i], ex2);
			}
		}
	}

	private static void Queue(string cmd)
	{
		lock (_lock)
		{
			if (_queue.Count < 8)
			{
				_queue.Add(cmd);
			}
		}
	}

	private static void Run(NemesisMod mod, string cmd)
	{
		if (cmd == "gang")
		{
			OutfitGang.GoTab(mod, (MenuTab)3);
			P4Log.Line("[TESTBENCH-HOOK] YOUR GANG page " + ((mod._bulletImpact.ViewerOpen && OutfitGang.Page) ? "open" : "did not open (X-ray off?)"));
		}
		if (cmd == "interrolayout")
		{
			OpenInterro(mod);
		}
		if (cmd == "interroopaque")
		{
			OpenInterroOpaque(mod);
		}
		if (cmd == "heldnodrift")
		{
			P4HeldDrift.StartTest(mod);
		}
	}

	private static void OpenInterro(NemesisMod mod)
	{
		P4InterroLayout.ClearResult();
		Ped ped = null;
		try
		{
			ped = Game.Player.Character;
		}
		catch
		{
		}
		Ped ped2 = null;
		float num = 15f;
		Ped[] array = null;
		try
		{
			array = World.GetAllPeds();
		}
		catch (Exception ex)
		{
			P4Log.Err("interro layout peds", ex);
		}
		if (array != null)
		{
			foreach (Ped ped3 in array)
			{
				if (ped3 == null)
				{
					continue;
				}
				try
				{
					if (ped3.Exists() && !ped3.IsDead && (!(ped != null) || ped3.Handle != ped.Handle))
					{
						float num2 = 99f;
						if (ped != null)
						{
							num2 = ped3.Position.DistanceTo(ped.Position);
						}
						if (num2 < num)
						{
							num = num2;
							ped2 = ped3;
						}
					}
				}
				catch
				{
				}
			}
		}
		if (ped2 == null)
		{
			P4Log.Line("[INTERRO-LAYOUT-TEST] FAIL: no living man within 15 m to open the menu on");
			return;
		}
		try
		{
			mod._interroCandidate = ped2;
		}
		catch (Exception ex2)
		{
			P4Log.Err("interro layout candidate", ex2);
			return;
		}
		try
		{
			mod.OnInterrogateKey();
		}
		catch (Exception ex3)
		{
			P4Log.Err("interro layout open", ex3);
			P4Log.Line("[INTERRO-LAYOUT-TEST] FAIL: OnInterrogateKey threw: " + ex3.Message);
			return;
		}
		if (mod._convo == null || mod._convo.Kind != 0)
		{
			P4Log.Line("[INTERRO-LAYOUT-TEST] FAIL: interrogation menu did not open (ped " + ped2.Handle + ")");
			return;
		}
		try
		{
			if (mod._convo.It != null)
			{
				mod._convo.It.OpenCat = "What";
				mod.BuildOptions(mod._convo);
			}
		}
		catch (Exception ex4)
		{
			P4Log.Err("interro layout expand", ex4);
		}
		int num3 = 0;
		try
		{
			num3 = mod._convo.Options.Count;
		}
		catch
		{
		}
		P4Log.Line("[INTERRO-LAYOUT-TEST] opened interrogation on ped " + ped2.Handle + " with " + num3 + " rows (WHAT expanded)");
	}

	private static void OpenInterroOpaque(NemesisMod mod)
	{
		OpenInterro(mod);
	}

	private static string Hook(string cmd, string arg)
	{
		try
		{
			if (!_on)
			{
				return "Nemesis test hook is off (nemesis_phase4.ini [TestBenchHook] Enabled=false).";
			}
			NemesisMod mod = _mod;
			if (mod == null)
			{
				return "Nemesis is still starting - try again in a few seconds.";
			}
			string text = (cmd ?? "").Trim().ToLowerInvariant();
			P4Log.Line("[TESTBENCH-HOOK] " + text + (string.IsNullOrEmpty(arg) ? "" : (" " + arg)));
			int num = 0;
			try
			{
				num = Game.GameTime;
			}
			catch
			{
				num = Environment.TickCount;
			}
			switch (text)
			{
			case "gang":
				if (!mod._bulletImpact.Enabled)
				{
					return "Nemesis X-ray is off in its settings, so YOUR GANG can't open.";
				}
				Queue("gang");
				return "Nemesis: opening X-ray > YOUR GANG - your Outfit men should read 'Your gang' with their crew names.";
			case "callout":
			case "ambush":
			{
				if (mod._activeNemesisPed != null)
				{
					return "Nemesis: " + ((mod.ActiveRecord != null) ? mod.ActiveRecord.Name : "a nemesis") + " is already out for you - deal with him first.";
				}
				mod._spawnForce = ((text == "callout") ? "callout" : null);
				mod._forceAmbushRequested = true;
				bool flag19 = num < mod._quietUntil;
				return "Nemesis: " + ((text == "callout") ? "a call-out" : "an encounter (like F10)") + " is asked for - it comes within a few seconds" + (flag19 ? " (Nemesis is in a quiet spell, so it may say no)" : "") + ". Close every menu.";
			}
			case "crewlow":
			case "crewhigh":
			case "crewlive":
			case "crewforce":
			case "crewjudge":
				return P4ThreatTest.Run(mod, text);
			case "ratcrew":
			case "ratenemy":
			case "ratletter":
			case "ratroll":
			case "ratjudge":
			case "ratclear":
			case "spotintel":
			case "ratintel":
			case "spotjudge":
				return P4RatsTest.Run(mod, text);
			default:
				if (!text.StartsWith("poolguard "))
				{
					if (text == "leadcap" || text.StartsWith("leadcap "))
					{
						return P4Leads.Test(mod, text, arg);
					}
					if (text == "turnhim" || text.StartsWith("turnhim ") || text == "betray" || text.StartsWith("betray "))
					{
						return P4InformantsTest.Run(mod, text, arg);
					}
					switch (text)
					{
					case "letterjob":
					case "letterjob cattle":
					case "letterjob status":
					{
						string text20 = (arg ?? "").Trim().ToLowerInvariant();
						if (text == "letterjob status" || text20 == "status")
						{
							return "Nemesis 2.62 letterjob: " + P4LetterJobs.Status();
						}
						string text21 = "Nemesis 2.62 letterjob: " + P4LetterJobs.Fake(mod, (text == "letterjob cattle") ? ("cattle " + text20) : text20);
						P4Log.Line("[LETTERJOB-TEST] " + text21);
						return text21;
					}
					case "aftermath1km":
					case "aftermath1km status":
					{
						string text16 = (arg ?? "").Trim().ToLowerInvariant();
						if (text == "aftermath1km status" || text16 == "status")
						{
							return "Nemesis 2.61 aftermath1km: " + P4Aftermath.Status();
						}
						string text17 = "Nemesis 2.61 aftermath1km: " + P4Aftermath.Fake(mod);
						P4Log.Line("[AFTERMATH1KM-TEST] " + text17);
						return text17;
					}
					case "deathreport":
					case "deathreport fake":
					case "deathreportfake":
					case "deathreport status":
					{
						string text18 = (arg ?? "").Trim().ToLowerInvariant();
						if (text == "deathreport status" || text18 == "status")
						{
							return "Nemesis 2.60 deathreport: " + P4DeathReport.Status();
						}
						string text19 = "Nemesis 2.60 deathreport fake: " + P4DeathReport.Fake(mod);
						P4Log.Line("[DEATHREPORT-TEST] " + text19);
						return text19;
					}
					case "cfbus":
						return P4ComingBusTest.Run(mod, text);
					case "campsbus":
						return P4Camps.Test(mod);
					case "crewratstay":
						return P4CrewRatStayTest.Run(mod, text);
					case "crewratknow":
					case "crewratblip":
						return P4CrewRatBlipsTest.Run(mod, text);
					case "warlink":
						return P4WarLinkTest.Run(mod, text);
					case "dangerprobe":
					case "dangerforce":
					case "dangerjudge":
						return P4ThreatTest.Run(mod, text);
					default:
						if (!text.StartsWith("undoage", StringComparison.Ordinal))
						{
							switch (text)
							{
							case "interrolayout":
							{
								string text15 = (arg ?? "").Trim().ToLowerInvariant();
								if (text15 == "judge" || text15 == "check")
								{
									if (!P4InterroLayout.On())
									{
										return "Nemesis 2.38: the hold-H interrogation menu is drawn with the original 2.36 row packing (default). [Menu] CompactRows=false brings back the 2.37 spaced rows, which this overlap row checks.";
									}
									if (!P4InterroLayout.get_Drew())
									{
										return "Nemesis: the interrogation menu has not been drawn yet - wait a few seconds with the menu open, then run the judge step again.";
									}
									return "Nemesis: " + P4InterroLayout.get_LastResult();
								}
								Queue("interrolayout");
								return "Nemesis: opening the hold-H interrogation menu on the nearest man (WHAT category open). Wait a few seconds so it can draw, then the judge step checks that the rows do not overlap.";
							}
							case "leftfordead":
							{
								string text4 = P4LeftForDeadRules.Fix("KILLED BY YOU near Valentine");
								string text5 = P4LeftForDeadRules.Fix("KILLED by the Lemoyne Raiders near Rhodes - shot dead");
								bool flag3 = text4 == "LEFT FOR DEAD BY YOU near Valentine" && text5 == "LEFT FOR DEAD by the Lemoyne Raiders near Rhodes - shot dead";
								NemesisRecord n = new NemesisRecord
								{
									Name = "TestBench Cover",
									IsAlive = true,
									PresumedDead = true
								};
								List<HistoryEntry> list3 = new List<HistoryEntry>();
								HistoryEntry historyEntry = new HistoryEntry
								{
									Text = "KILLED BY YOU near Valentine"
								};
								list3.Add(historyEntry);
								P4LeftForDead.Apply(n, list3);
								NemesisRecord n2 = new NemesisRecord
								{
									Name = "TestBench Dead",
									IsAlive = false,
									PresumedDead = false
								};
								List<HistoryEntry> list4 = new List<HistoryEntry>();
								HistoryEntry historyEntry2 = new HistoryEntry
								{
									Text = "KILLED BY YOU near Valentine"
								};
								list4.Add(historyEntry2);
								P4LeftForDead.Apply(n2, list4);
								int num2 = 0;
								try
								{
									foreach (NemesisRecord item in mod.Roster)
									{
										if (item != null && item.IsAlive && item.PresumedDead)
										{
											num2++;
										}
									}
								}
								catch
								{
								}
								bool on2 = P4LeftForDead.get_On();
								bool flag4 = flag3 && (on2 ? historyEntry.Text.StartsWith("LEFT FOR DEAD BY YOU", StringComparison.Ordinal) : historyEntry.Text.StartsWith("KILLED BY YOU", StringComparison.Ordinal)) && historyEntry2.Text.StartsWith("KILLED BY YOU", StringComparison.Ordinal);
								string text6 = (flag4 ? "PASS" : "FAIL") + ": cheated-death man reads '" + historyEntry.Text + "', really dead man reads '" + historyEntry2.Text + "' (wording " + (on2 ? "on" : "OFF") + "); " + num2 + " men in your roster are alive and presumed dead - open X-ray on one to see it";
								P4Log.Line("[LEFTFORDEAD-TEST] " + text6);
								return "Nemesis 2.40: " + text6;
							}
							case "lastoutcome":
							{
								NemesisRecord nemesisRecord4 = new NemesisRecord();
								nemesisRecord4.Name = "TestBench Stale";
								nemesisRecord4.LastOutcome = "killed you";
								nemesisRecord4.TimesKilledPlayer = 0;
								nemesisRecord4.IsAlive = false;
								nemesisRecord4.KilledByPlayer = true;
								NemesisRecord nemesisRecord5 = new NemesisRecord();
								nemesisRecord5.Name = "TestBench Real";
								nemesisRecord5.TimesKilledPlayer = 1;
								nemesisRecord5.IsAlive = true;
								NemesisRecord nemesisRecord6 = new NemesisRecord();
								nemesisRecord6.Name = "TestBench Never";
								nemesisRecord6.TimesKilledPlayer = 0;
								nemesisRecord6.IsAlive = true;
								bool on3 = P4OutcomeFix.get_On();
								P4OutcomeFix.SweepRecord(nemesisRecord4);
								mod.NoteOutcome(nemesisRecord5, "killed you");
								mod.NoteOutcome(nemesisRecord6, "killed you");
								int num4 = 0;
								try
								{
									foreach (NemesisRecord item2 in mod.Roster)
									{
										if (item2 != null && item2.TimesKilledPlayer <= 0 && string.Equals(item2.LastOutcome, "killed you", StringComparison.OrdinalIgnoreCase))
										{
											num4++;
										}
									}
								}
								catch
								{
								}
								bool flag6 = ((!on3) ? (nemesisRecord5.LastOutcome == "killed you") : (nemesisRecord4.LastOutcome == "killed" && nemesisRecord5.LastOutcome == "killed you" && nemesisRecord6.LastOutcome == null));
								string text8 = (flag6 ? "PASS" : "FAIL") + ": stale dead man -> '" + (nemesisRecord4.LastOutcome ?? "-") + "' (want killed), man who killed you -> '" + (nemesisRecord5.LastOutcome ?? "-") + "' (want killed you), man who never did -> '" + (nemesisRecord6.LastOutcome ?? "-") + "' (want -); roster still stale: " + num4 + " (the 30 s sweep clears them)";
								P4Log.Line("[OUTCOME-TEST] " + text8);
								return "Nemesis 2.41: " + text8;
							}
							case "kocount":
							{
								NemesisMod.Provocation provocation = new NemesisMod.Provocation();
								NemesisRecord nemesisRecord2 = new NemesisRecord();
								nemesisRecord2.Name = "TestBench KO";
								provocation.Record = nemesisRecord2;
								provocation.KnockedOut = true;
								provocation.KoScored = true;
								NemesisMod.Provocation provocation2 = new NemesisMod.Provocation();
								NemesisRecord nemesisRecord3 = new NemesisRecord();
								nemesisRecord3.Name = "TestBench KO world";
								provocation2.Record = nemesisRecord3;
								provocation2.KnockedOut = true;
								provocation2.KoScored = true;
								bool on = P4KoCount.get_On();
								P4KoCount.CountOne(provocation, countedByWorld: false);
								P4KoCount.CountOne(provocation, countedByWorld: false);
								P4KoCount.CountOne(provocation2, countedByWorld: true);
								bool flag2 = ((!on) ? (nemesisRecord2.TimesKnockedOutByPlayer == 0) : (nemesisRecord2.TimesKnockedOutByPlayer == 1 && nemesisRecord3.TimesKnockedOutByPlayer == 0));
								string text3 = (flag2 ? "PASS" : "FAIL") + ": knocked-out man counted " + nemesisRecord2.TimesKnockedOutByPlayer + " (want 1, two sweeps), man already counted by the world path " + nemesisRecord3.TimesKnockedOutByPlayer + " (want 0); real knock-outs counted this session: " + P4KoCount.Counted + ". Then punch a stranger out cold and check X-ray KO'D.";
								P4Log.Line("[KOCOUNT-TEST] " + text3);
								return "Nemesis 2.42: " + text3;
							}
							case "witnesstension":
							{
								int num3 = P4WitnessTension.CountWitnesses(mod);
								bool flag5 = P4WitnessTensionRules.Drop(on: true, "killed one of their men", 0) && !P4WitnessTensionRules.Drop(on: true, "killed one of their men", 1) && !P4WitnessTensionRules.Drop(on: true, "you robbed a train", 0);
								string text7 = (flag5 ? "PASS" : "FAIL") + ": rules (unseen kill dropped, seen kill kept, robbery untouched); right now " + num3 + " witness(es) within 60 m see you - a kill here would " + ((num3 > 0) ? "anger the gang" : "stay unknown") + "; session: " + P4WitnessTension.Dropped + " unseen dropped, " + P4WitnessTension.Passed + " seen, switch " + (P4WitnessTension.get_On() ? "on" : "OFF");
								P4Log.Line("[WITNESSTENSION-TEST] " + text7);
								return "Nemesis 2.44: " + text7;
							}
							case "interroopaque":
							{
								string text13 = (arg ?? "").Trim().ToLowerInvariant();
								if (text13 == "judge" || text13 == "check")
								{
									string text14 = P4InterroOpaqueRules.Judge(P4InterroOpaque.get_On(), P4InterroOpaque.InterroDrawn, P4InterroOpaque.SolidBrushes, P4InterroOpaque.OldBrushes);
									P4Log.Line("[INTERRO-OPAQUE-TEST] " + text14);
									return "Nemesis 2.46: " + text14;
								}
								P4InterroOpaque.ClearResult();
								Queue("interroopaque");
								return "Nemesis 2.46: opening the hold-H interrogation menu on the nearest man (WHAT category open). Wait a few seconds so it can draw, then the judge step checks that its background is drawn solid (alpha 255).";
							}
							case "isolation":
							{
								if ((arg ?? "").Trim().ToLowerInvariant() == "status")
								{
									string reason;
									float nearest;
									bool flag7 = P4Isolation.Verdict(mod, null, out reason, out nearest);
									string text9 = "right now " + (flag7 ? ("a messenger exists (" + reason + ") - a warning would SHOW") : ("you are alone (nearest person " + ((nearest < 0f) ? "none seen" : (nearest.ToString("0") + " m")) + ") - a warning would be HELD BACK")) + "; session: " + P4Isolation.Held + " held, " + P4Isolation.Shown + " shown, " + P4Isolation.Delivered + " delivered later, " + P4Isolation.Dropped + " dropped; gate " + (P4Isolation.get_Cfg().Gate ? "on" : "OFF") + ", defer " + (P4Isolation.get_Cfg().Defer ? "on" : "off");
									P4Log.Line("[ISOLATION-TEST] INFO " + text9);
									return "Nemesis 2.45: " + text9;
								}
								int testMode = P4Isolation.TestMode;
								bool testArrived = P4Isolation.TestArrived;
								int held = P4Isolation.Held;
								int delivered = P4Isolation.Delivered;
								int dropped = P4Isolation.Dropped;
								string text10 = "Riders coming up behind you: TestBench Rider (isolation test, ignore).";
								string text11 = "";
								bool flag8 = false;
								try
								{
									P4Isolation.ClearPending();
									bool gate = P4Isolation.get_Cfg().Gate;
									P4Isolation.TestMode = 1;
									P4Isolation.TestArrived = false;
									bool flag9 = P4Isolation.HoldNotice(mod, text10);
									bool flag10 = P4Isolation.HoldSquad(mod, null, "Test Gang coming for you", "led by TestBench, about to call you out", "isolation test", "isotest", "", null);
									P4Isolation.TestMode = 2;
									bool flag11 = P4Isolation.HoldNotice(mod, text10);
									bool flag12 = P4Isolation.HoldSquad(mod, null, "Test Gang coming for you", "led by TestBench, about to call you out", "isolation test", "isotest", "", null);
									bool flag13 = P4Isolation.HoldNotice(mod, "The Klan saw that.");
									if (gate)
									{
										if (!flag9 || !flag10)
										{
											flag8 = true;
											text11 = text11 + " WRONG alone: notice held=" + flag9 + ", squad held=" + flag10 + " (want true, true);";
										}
										else
										{
											text11 += " ok alone: notice and squad card held back;";
										}
										if (flag11 || flag12)
										{
											flag8 = true;
											text11 = text11 + " WRONG in town: notice held=" + flag11 + ", squad held=" + flag12 + " (want false, false);";
										}
										else
										{
											text11 += " ok in town: both show;";
										}
										if (flag13)
										{
											flag8 = true;
											text11 += " WRONG: an unrelated notice was held;";
										}
										else
										{
											text11 += " ok other notices untouched;";
										}
										if (P4Isolation.get_Cfg().Defer)
										{
											P4Isolation.ClearPending();
											P4Isolation.TestMode = 1;
											P4Isolation.HoldNotice(mod, text10);
											bool flag14 = P4Isolation.get_PendingCount() == 1;
											P4Isolation.TestMode = 2;
											P4Isolation.Tick(mod, force: true);
											bool flag15 = flag14 && P4Isolation.get_PendingCount() == 0 && P4Isolation.Delivered == delivered + 1;
											P4Isolation.TestMode = 1;
											P4Isolation.HoldNotice(mod, text10);
											P4Isolation.TestMode = 2;
											P4Isolation.TestArrived = true;
											P4Isolation.Tick(mod, force: true);
											bool flag16 = P4Isolation.get_PendingCount() == 0 && P4Isolation.Dropped == dropped + 1;
											if (!flag15 || !flag16)
											{
												flag8 = true;
												text11 = text11 + " WRONG defer: kept=" + flag14 + ", delivered in town=" + flag15 + ", dropped when the hunters are here=" + flag16 + ";";
											}
											else
											{
												text11 += " ok defer: kept while alone, delivered once in town, dropped when the hunters are already here;";
											}
										}
									}
									else if (flag9 || flag10)
									{
										flag8 = true;
										text11 += " WRONG: gate is OFF but a warning was held;";
									}
									else
									{
										text11 += " ok gate OFF: nothing held (= 2.44);";
									}
								}
								catch (Exception ex)
								{
									flag8 = true;
									text11 = text11 + " EXCEPTION " + ex.Message;
								}
								finally
								{
									P4Isolation.TestMode = testMode;
									P4Isolation.TestArrived = testArrived;
									P4Isolation.ClearPending();
								}
								string text12 = (flag8 ? "FAIL" : "PASS") + ":" + text11 + " (test counters not kept: held " + (P4Isolation.Held - held) + " during the test)";
								P4Log.Line("[ISOLATION-TEST] " + text12);
								return "Nemesis 2.45: " + text12;
							}
							case "heldnodrift":
								switch ((arg ?? "").Trim().ToLowerInvariant())
								{
								case "judge":
								case "check":
								case "status":
									return "Nemesis 2.52: " + P4HeldDrift.TestStatus();
								default:
									Queue("heldnodrift");
									return "Nemesis 2.52: tie a man first (hands up, then tie him) and stand next to him with the gun holstered. Opening the questioning on the nearest tied man within 15 m now - keep the gun DOWN for the whole window (15 s, longer for a cold man), then run the judge step. Switch: [Interrogation] HeldCaptiveNoDrift (currently " + (P4HeldDrift.get_On() ? "on" : "OFF") + ").";
								}
							case "identity":
							{
								NemesisRecord nemesisRecord = new NemesisRecord();
								nemesisRecord.Name = "TestBench Fisk";
								Dictionary<int, NemesisRecord> world = new Dictionary<int, NemesisRecord>
								{
									[-101] = nemesisRecord,
									[-102] = nemesisRecord,
									[-103] = new NemesisRecord()
								};
								Dictionary<int, float> dist = new Dictionary<int, float>
								{
									[-101] = 30f,
									[-102] = 4f,
									[-103] = 9f
								};
								List<int> namedHandles = new List<int> { -103, -104 };
								List<int> list = new List<int>();
								List<int> list2 = P4Identity.Plan(world, namedHandles, dist, list);
								bool flag = list2.Count == 1 && list2[0] == -101 && list.Count == 1 && list[0] == -103;
								string text2 = (flag ? "PASS" : "FAIL") + ": record on two men -> far one unbound (" + string.Join(",", list2) + ", want -101), record man's stale stranger name dropped (" + string.Join(",", list) + ", want -103); live session: " + P4Identity.Unbound + " unbound, " + P4Identity.NamesDropped + " names dropped, switch " + (P4Identity.get_On() ? "on" : "OFF");
								P4Log.Line("[IDENTITY-TEST] " + text2);
								return "Nemesis 2.43: " + text2;
							}
							default:
								return "Nemesis test hook: unknown command " + text;
							}
						}
						goto case "undostatus";
					case "undostatus":
					{
						string undoPoint = mod._undoPoint;
						bool num5 = undoPoint != null && undoPoint.Length > 0;
						P4UndoCfg p4UndoCfg = P4Undo.Cfg();
						if (!num5)
						{
							return "Nemesis: no restore to undo in this session. Do F11 > a save point > restore first, then use this row again.";
						}
						if (text.StartsWith("undoage", StringComparison.Ordinal))
						{
							int result = 25;
							int num6 = text.IndexOf(':');
							if (num6 > 0)
							{
								int.TryParse(text.Substring(num6 + 1), out result);
							}
							if (!string.IsNullOrEmpty(arg))
							{
								int.TryParse(arg, out result);
							}
							mod._undoUntil = P4TestBenchRules.UntilFor(num, result);
							bool flag17 = P4UndoRules.StillOpen(p4UndoCfg.Extend, num, mod._undoUntil, p4UndoCfg.get_WindowMs(), hasPoint: true);
							P4Log.Line("[TESTBENCH-HOOK] undo clock set to " + result + " min ago (window " + p4UndoCfg.WindowMinutes + " min) -> " + (flag17 ? "still open" : "expired"));
							return "Nemesis: the last restore now counts as " + result + " min old (window " + p4UndoCfg.WindowMinutes + " min). Shift+F11 should " + (flag17 ? "UNDO it." : "say nothing to undo.");
						}
						int num7 = P4TestBenchRules.MinutesAgo(num, mod._undoUntil);
						bool flag18 = P4UndoRules.StillOpen(p4UndoCfg.Extend, num, mod._undoUntil, p4UndoCfg.get_WindowMs(), hasPoint: true);
						return "Nemesis: a restore " + num7 + " min ago can be undone: " + (flag18 ? "yes" : "no") + " (window " + p4UndoCfg.WindowMinutes + " min, extend " + (p4UndoCfg.Extend ? "on" : "off") + ").";
					}
					}
				}
				goto case "poolguard";
			case "poolguard":
				return P4PoolGuard.Test(mod, text, arg);
			}
		}
		catch (Exception ex2)
		{
			P4Log.Err("testbench hook " + cmd, ex2);
			return "Nemesis test hook failed: " + ex2.Message;
		}
	}
}

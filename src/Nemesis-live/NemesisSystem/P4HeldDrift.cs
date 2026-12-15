using System;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;

namespace NemesisSystem;

internal static class P4HeldDrift
{
	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	internal static int Cleared;

	internal static int Skipped;

	internal static int Guarded;

	private static int _lastLogAt = -100000;

	private static NemesisMod.Interrogation _testIt;

	private static int _testStart = -1;

	private static int _testWindow;

	private static int _testWouldArmMs;

	private static int _testLastCall = -1;

	private static float _testTerror;

	private static bool _testArmed;

	private static int _testPed;

	private static string _testResult;

	private static int _testDoneAt = -1;

	internal static int TestMode;

	internal static int TestNow = int.MinValue;

	[SpecialName]
	internal static bool get_On()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 20000)
		{
			_at = tickCount;
			try
			{
				if (_path == null)
				{
					_path = Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), Path.Combine("enRAGE", "nemesis_phase4.ini"));
				}
				bool flag = true;
				if (File.Exists(_path))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_path);
					if (lastWriteTimeUtc != _stamp)
					{
						_stamp = lastWriteTimeUtc;
						flag = P4HeldDriftRules.Parse(File.ReadAllLines(_path));
						if (flag != _on || !_said)
						{
							P4Log.Line("[HELDDRIFT] settings read: HeldCaptiveNoDrift " + (flag ? "on" : "OFF (2.45 behaviour)"));
						}
						_on = flag;
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_on = true;
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("helddrift ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[HELDDRIFT] a tied / held man is never 'slipped away' by the interrogation drift timer: HeldCaptiveNoDrift " + (_on ? "on" : "OFF"));
			}
		}
		return _on;
	}

	private static int Now()
	{
		if (TestNow == int.MinValue)
		{
			return Game.GameTime;
		}
		return TestNow;
	}

	private static string Why(NemesisMod.Interrogation it)
	{
		if (TestMode == 1)
		{
			return "your captive (Bound)";
		}
		if (TestMode == 2)
		{
			return null;
		}
		try
		{
			if (it != null && it.Ped != null && it.Ped.Exists())
			{
				return NemesisHeld.HeldReason(it.Ped.Handle);
			}
		}
		catch
		{
		}
		return null;
	}

	private static void Say(NemesisMod self, string text)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _lastLogAt < 3000)
		{
			return;
		}
		_lastLogAt = tickCount;
		try
		{
			self.GrudgeLog(text);
		}
		catch
		{
		}
	}

	internal static bool Enter(NemesisMod self, NemesisMod.Interrogation it, out int saved, out int shown)
	{
		saved = 0;
		shown = 0;
		string text = null;
		bool flag = false;
		try
		{
			flag = get_On();
			if (flag)
			{
				text = Why(it);
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("helddrift gate", ex);
		}
		if (!P4HeldDriftRules.Skip(flag, text) || it.WasGrappled)
		{
			return false;
		}
		saved = it.LastAimedAt;
		shown = saved;
		try
		{
			if (it.DriftSince >= 0)
			{
				it.DriftSince = -1;
				Cleared++;
				Say(self, "INTERRO " + NameOf(it) + " is " + text + " - the 'no gun on him' timer is cleared, he is not slipping away (2.52)");
			}
			if (!it.HandsUp)
			{
				it.HandsUp = true;
				it.HeldByUs = false;
				it.Defiant = false;
				try
				{
					it.HoldPos = it.Ped.Position;
				}
				catch
				{
				}
				Skipped++;
				try
				{
					self.GrudgeLog("INTERRO " + NameOf(it) + " is " + text + " - no cower / hands-up order, his pose stays Hostage's; no drift timer (2.52)");
				}
				catch
				{
				}
			}
			int now = Now();
			bool arm = P4HeldDriftRules.WouldArm(saved, now);
			shown = P4HeldDriftRules.ShownAimedAt(saved, now);
			it.LastAimedAt = shown;
			TestCall(it, now, arm);
		}
		catch (Exception ex2)
		{
			P4Log.Err("helddrift pre", ex2);
			try
			{
				it.LastAimedAt = saved;
			}
			catch
			{
			}
			shown = saved;
		}
		return true;
	}

	internal static void Leave(NemesisMod.Interrogation it, int saved, int shown)
	{
		try
		{
			if (it.LastAimedAt == shown && shown != saved)
			{
				it.LastAimedAt = saved;
			}
			if (it.DriftSince >= 0)
			{
				it.DriftSince = -1;
			}
		}
		catch
		{
		}
	}

	internal static bool DriftOutBlocked(NemesisMod self, NemesisMod.Interrogation it)
	{
		string text = null;
		bool flag = false;
		try
		{
			flag = get_On();
			if (flag)
			{
				text = Why(it);
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("helddrift guard gate", ex);
		}
		if (!P4HeldDriftRules.Skip(flag, text))
		{
			return false;
		}
		it.DriftSince = -1;
		Guarded++;
		Say(self, "INTERRO " + NameOf(it) + " is " + text + " - 'slips away' blocked: no 'got away' message, no GotAway, no Bolt, no fear drain (2.52)");
		return true;
	}

	private static string NameOf(NemesisMod.Interrogation it)
	{
		try
		{
			if (it.Rec != null && !string.IsNullOrEmpty(it.Rec.Name))
			{
				return it.Rec.Name;
			}
		}
		catch
		{
		}
		try
		{
			return "ped " + it.Ped.Handle;
		}
		catch
		{
			return "?";
		}
	}

	private static void TestCall(NemesisMod.Interrogation it, int now, bool arm)
	{
		if (_testIt == null || _testIt != it || _testStart < 0)
		{
			return;
		}
		if (_testLastCall >= 0 && arm)
		{
			int num = now - _testLastCall;
			if (num > 0 && num < 1000)
			{
				_testWouldArmMs += num;
			}
		}
		_testLastCall = now;
	}

	internal static void StartTest(NemesisMod mod)
	{
		_testIt = null;
		_testStart = -1;
		_testResult = null;
		_testWouldArmMs = 0;
		_testLastCall = -1;
		_testArmed = false;
		_testPed = 0;
		_testDoneAt = -1;
		Ped ped = null;
		try
		{
			ped = Game.Player.Character;
		}
		catch
		{
		}
		Ped ped2 = null;
		string text = null;
		float num = 15f;
		Ped[] array = null;
		try
		{
			array = World.GetAllPeds();
		}
		catch (Exception ex)
		{
			P4Log.Err("helddrift peds", ex);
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
					if (!ped3.Exists() || ped3.IsDead || (ped != null && ped3.Handle == ped.Handle))
					{
						continue;
					}
					string text2 = NemesisHeld.HeldReason(ped3.Handle);
					if (text2 != null)
					{
						float num2 = ((ped != null) ? ped3.Position.DistanceTo(ped.Position) : 99f);
						if (num2 < num)
						{
							num = num2;
							ped2 = ped3;
							text = text2;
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
			Finish("FAIL: no tied / held man within 15 m - tie one first (hands up, then tie him), stand next to him with the gun holstered and run this row again");
			return;
		}
		try
		{
			mod._interroCandidate = ped2;
		}
		catch (Exception ex2)
		{
			P4Log.Err("helddrift candidate", ex2);
			Finish("FAIL: could not pick him: " + ex2.Message);
			return;
		}
		try
		{
			mod.OnInterrogateKey();
		}
		catch (Exception ex3)
		{
			P4Log.Err("helddrift open", ex3);
			Finish("FAIL: OnInterrogateKey threw: " + ex3.Message);
			return;
		}
		NemesisMod.Interrogation interrogation = null;
		try
		{
			interrogation = mod._interro;
		}
		catch
		{
		}
		if (interrogation == null || interrogation.Ped == null || interrogation.Ped.Handle != ped2.Handle)
		{
			Finish("FAIL: the interrogation did not open on ped " + ped2.Handle + " (" + text + ")");
			return;
		}
		_testIt = interrogation;
		_testPed = ped2.Handle;
		_testStart = Game.GameTime;
		_testTerror = interrogation.Terror;
		int graceMs = 8000;
		try
		{
			graceMs = NemesisMod.DriftGraceMs(interrogation, ped);
		}
		catch
		{
		}
		_testWindow = P4HeldDriftRules.TestWindowMs(graceMs);
		P4Log.Line("[HELDDRIFT-TEST] started on ped " + ped2.Handle + " (" + text + "), window " + _testWindow / 1000 + " s, fear " + _testTerror.ToString("0.0") + ", switch " + (get_On() ? "on" : "OFF"));
		try
		{
			mod.GrudgeLog("HELDDRIFT-TEST started on ped " + ped2.Handle + " (" + text + "), keep the gun down for " + _testWindow / 1000 + " s");
		}
		catch
		{
		}
	}

	private static void Finish(string result)
	{
		_testResult = result;
		_testDoneAt = Environment.TickCount;
		_testIt = null;
		_testStart = -1;
		P4Log.Line("[HELDDRIFT-TEST] " + result);
	}

	internal static void TestTick(NemesisMod mod)
	{
		if (_testIt == null || _testStart < 0)
		{
			return;
		}
		NemesisMod.Interrogation testIt = _testIt;
		int gameTime = Game.GameTime;
		try
		{
			if (testIt.DriftSince >= 0)
			{
				_testArmed = true;
			}
		}
		catch
		{
		}
		bool flag = false;
		bool flag2 = true;
		try
		{
			flag = mod._interro != testIt;
		}
		catch
		{
		}
		try
		{
			flag2 = testIt.Ped != null && testIt.Ped.Exists() && !testIt.Ped.IsDead;
		}
		catch
		{
			flag2 = false;
		}
		int num = gameTime - _testStart;
		if (!flag2 || flag || num >= _testWindow)
		{
			string text = P4HeldDriftRules.Judge(get_On(), !flag, flag2, testIt.GotAway, testIt.Bolt, _testArmed, _testTerror, testIt.Terror, _testWouldArmMs, _testWindow);
			try
			{
				mod.GrudgeLog("HELDDRIFT-TEST " + text);
			}
			catch
			{
			}
			Finish(text);
		}
	}

	internal static string TestStatus()
	{
		if (_testIt != null && _testStart >= 0)
		{
			int num = _testWindow - (Game.GameTime - _testStart);
			return "RUNNING: keep the gun down on him, " + ((num >= 0) ? (num / 1000) : 0) + " s left (then run the judge step again). Press B afterwards to close the questioning.";
		}
		if (_testResult == null)
		{
			return "no test has been started - run the start step first.";
		}
		return _testResult;
	}
}

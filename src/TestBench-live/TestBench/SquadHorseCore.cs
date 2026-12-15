using System.Collections.Generic;

namespace TestBench;

public static class SquadHorseCore
{
	public enum Stage
	{
		LoadModel,
		Create,
		Mount,
		Verify,
		Done,
		Fallback
	}

	public enum Act
	{
		Wait,
		RequestModel,
		CreateHorse,
		SetOntoMount,
		Finish,
		Fall
	}

	public sealed class Job
	{
		public int Ped;

		public int Horse;

		public int StartAt;

		public int Deadline;

		public int ModelIdx;

		public int CreateTries;

		public int MountTries;

		public Stage Stage;

		public string Why = "";

		public string Model = "";

		public bool Mounted;
	}

	public static bool Enabled = true;

	public const string LogTag = "[SQUADHORSE]";

	public static readonly string[] Models = new string[3] { "A_C_Horse_KentuckySaddle_Black", "A_C_Horse_KentuckySaddle_Grey", "A_C_Horse_Morgan_Bay" };

	public const int ModelWaitMs = 5000;

	public const int MountWaitMs = 3000;

	public const int MaxMountTries = 2;

	public const int MaxCreateTries = 2;

	public const int HorseGraceMs = 15000;

	public static bool Wants(bool enabled, string role, bool squadRow)
	{
		return enabled && role == "crew" && squadRow;
	}

	public static Job Start(int ped, int now)
	{
		return new Job
		{
			Ped = ped,
			StartAt = now,
			Deadline = now + 5000,
			Model = Models[0]
		};
	}

	public static bool Settled(Job j)
	{
		if (j != null && j.Stage != Stage.Done)
		{
			return j.Stage == Stage.Fallback;
		}
		return true;
	}

	public static Act Next(Job j, int now, bool riderAlive, bool modelUsable, bool modelLoaded, bool horseAlive, bool riderOnMount)
	{
		if (j.Stage == Stage.Done || j.Stage == Stage.Fallback)
		{
			return Act.Wait;
		}
		if (!riderAlive)
		{
			return Fail(j, "the rider is gone or dead");
		}
		switch (j.Stage)
		{
		case Stage.LoadModel:
			if (j.ModelIdx >= Models.Length)
			{
				return Fail(j, "no horse model usable / loaded");
			}
			j.Model = Models[j.ModelIdx];
			if (!modelUsable)
			{
				j.ModelIdx++;
				j.Deadline = now + 5000;
				if (j.ModelIdx >= Models.Length)
				{
					return Fail(j, "no horse model usable / loaded");
				}
				j.Model = Models[j.ModelIdx];
				return Act.RequestModel;
			}
			if (modelLoaded)
			{
				j.Stage = Stage.Create;
				return Act.CreateHorse;
			}
			if (now - j.Deadline >= 0)
			{
				j.ModelIdx++;
				j.Deadline = now + 5000;
				if (j.ModelIdx >= Models.Length)
				{
					return Fail(j, "horse model did not load in " + 5 + " s (all " + Models.Length + " models tried)");
				}
				j.Model = Models[j.ModelIdx];
				return Act.RequestModel;
			}
			return Act.Wait;
		case Stage.Create:
			return Act.Wait;
		case Stage.Mount:
			j.MountTries++;
			j.Stage = Stage.Verify;
			j.Deadline = now + 3000;
			return Act.SetOntoMount;
		case Stage.Verify:
			if (!horseAlive)
			{
				return Fail(j, "the horse is gone or dead");
			}
			if (riderOnMount)
			{
				j.Stage = Stage.Done;
				j.Mounted = true;
				return Act.Finish;
			}
			if (now - j.Deadline >= 0)
			{
				if (j.MountTries < 2)
				{
					j.Stage = Stage.Mount;
					return Act.Wait;
				}
				return Fail(j, "rider not on the mount " + 3 + " s after SET_PED_ONTO_MOUNT (" + j.MountTries + " tries)");
			}
			return Act.Wait;
		default:
			return Act.Wait;
		}
	}

	public static Act OnCreated(Job j, int horse, bool horseAlive)
	{
		if (horse != 0 && horseAlive)
		{
			j.Horse = horse;
			j.Stage = Stage.Mount;
			return Act.Wait;
		}
		j.CreateTries++;
		if (j.CreateTries < 2)
		{
			j.Stage = Stage.Create;
			return Act.CreateHorse;
		}
		return Fail(j, "CREATE_PED gave no living horse (" + j.Model + ", " + j.CreateTries + " tries)");
	}

	public static Act RetryCreate(Job j)
	{
		if (j.Stage != Stage.Create)
		{
			return Act.Wait;
		}
		return Act.CreateHorse;
	}

	private static Act Fail(Job j, string why)
	{
		j.Stage = Stage.Fallback;
		j.Why = why;
		return Act.Fall;
	}

	public static string StartLog(int ped, int jobs)
	{
		return "[SQUADHORSE] start ped=" + ped + " (" + jobs + " horse job" + ((jobs == 1) ? "" : "s") + " running)";
	}

	public static string DoneLog(Job j, int now)
	{
		return "[SQUADHORSE] MOUNTED ped=" + j.Ped + " horse=" + j.Horse + " model=" + j.Model + " in " + (now - j.StartAt) + " ms (tries " + j.MountTries + ")";
	}

	public static string FallbackLog(Job j, int now)
	{
		return "[SQUADHORSE] FALLBACK on foot ped=" + j.Ped + ": " + j.Why + " (after " + (now - j.StartAt) + " ms, horse " + ((j.Horse != 0) ? "deleted" : "none") + ")";
	}

	public static string OffLog()
	{
		return "[SQUADHORSE] off ([TestBench] SpawnWithHorse=false): riders spawn on foot as 0.1.35";
	}

	public static bool RegistrationMayGo(IEnumerable<Job> jobs, int sinceSqStartMs, int spawnWaitMs)
	{
		if (sinceSqStartMs > spawnWaitMs + 15000)
		{
			return true;
		}
		if (jobs == null)
		{
			return true;
		}
		foreach (Job job in jobs)
		{
			if (!Settled(job))
			{
				return false;
			}
		}
		return true;
	}
}

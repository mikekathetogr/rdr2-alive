using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace KathetoDiag;

internal static class DiagLog
{
	public static volatile bool Enabled;

	public static volatile int GameTime;

	public static string Tag = "Mod";

	public static string FilePath;

	public static long MaxBytes = 8388608L;

	public static int Files = 3;

	public static int FlushMs = 250;

	private static readonly object _q = new object();

	private static StringBuilder _buf = new StringBuilder();

	private static Timer _timer;

	private static Mutex _mx;

	private static long _dropped;

	private const int MaxQueuedChars = 4194304;

	public static void Configure(string dir, string baseName, string tag, bool enabled, long maxBytes = 8388608L, int files = 3, bool rotateOnStart = true)
	{
		try
		{
			Tag = (string.IsNullOrWhiteSpace(tag) ? "Mod" : tag.Trim());
			MaxBytes = Math.Max(262144L, maxBytes);
			Files = Math.Max(1, Math.Min(10, files));
			FilePath = Path.Combine(dir, baseName + ".log");
			string mxName = "Local\\KathetoDiag_" + ((uint)FilePath.ToLowerInvariant().GetHashCode()).ToString("X8");
			try
			{
				_mx = new Mutex(initiallyOwned: false, mxName);
			}
			catch
			{
				_mx = null;
			}
			if (rotateOnStart)
			{
				Lock();
				try
				{
					if (File.Exists(FilePath) && new FileInfo(FilePath).Length > 0)
					{
						Rotate();
					}
				}
				catch
				{
				}
				finally
				{
					Unlock();
				}
			}
			if (_timer == null)
			{
				_timer = new Timer(delegate
				{
					Flush();
				}, null, FlushMs, FlushMs);
				try
				{
					AppDomain.CurrentDomain.DomainUnload += delegate
					{
						Flush();
					};
				}
				catch
				{
				}
				try
				{
					AppDomain.CurrentDomain.ProcessExit += delegate
					{
						Flush();
					};
				}
				catch
				{
				}
			}
			Enabled = enabled;
		}
		catch
		{
		}
	}

	public static void Write(string category, int ped, string evt, params object[] kv)
	{
		if (!Enabled || FilePath == null)
		{
			return;
		}
		try
		{
			StringBuilder sb = Head(category, ped, evt);
			if (kv != null)
			{
				for (int i = 0; i + 1 < kv.Length; i += 2)
				{
					sb.Append(' ').Append(kv[i]).Append('=');
					AppendVal(sb, kv[i + 1]);
				}
			}
			Enqueue(sb);
		}
		catch
		{
		}
	}

	public static void WriteFields(string category, int ped, string evt, string fields)
	{
		if (!Enabled || FilePath == null)
		{
			return;
		}
		try
		{
			StringBuilder sb = Head(category, ped, evt);
			if (!string.IsNullOrEmpty(fields))
			{
				sb.Append(' ').Append(fields);
			}
			Enqueue(sb);
		}
		catch
		{
		}
	}

	public static void Marker(string category, string evt, params object[] kv)
	{
		bool was = Enabled;
		try
		{
			Enabled = true;
			Write(category, 0, evt, kv);
		}
		finally
		{
			Enabled = was;
		}
	}

	public static string Val(object v)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendVal(stringBuilder, v);
		return stringBuilder.ToString();
	}

	private static StringBuilder Head(string category, int ped, string evt)
	{
		StringBuilder stringBuilder = new StringBuilder(160);
		stringBuilder.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(" g=").Append(GameTime)
			.Append(" [")
			.Append(Tag)
			.Append('/')
			.Append(category ?? "-")
			.Append("] ped=")
			.Append(ped)
			.Append(" ev=")
			.Append(evt ?? "-");
		return stringBuilder;
	}

	private static void AppendVal(StringBuilder sb, object v)
	{
		if (v == null)
		{
			sb.Append('-');
			return;
		}
		if (v is bool b)
		{
			sb.Append(b ? '1' : '0');
			return;
		}
		if (v is float f)
		{
			sb.Append(f.ToString("0.###", CultureInfo.InvariantCulture));
			return;
		}
		if (v is double d)
		{
			sb.Append(d.ToString("0.###", CultureInfo.InvariantCulture));
			return;
		}
		string s = Convert.ToString(v, CultureInfo.InvariantCulture) ?? "";
		if (s.Length == 0)
		{
			sb.Append("\"\"");
			return;
		}
		bool q = false;
		string text = s;
		foreach (char c in text)
		{
			if (c == ' ' || c == '"' || c == '=' || c == '\t' || c == '\r' || c == '\n')
			{
				q = true;
				break;
			}
		}
		if (!q)
		{
			sb.Append(s);
		}
		else
		{
			sb.Append('"').Append(s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ")
				.Replace("\n", " ")).Append('"');
		}
	}

	private static void Enqueue(StringBuilder line)
	{
		line.Append(Environment.NewLine);
		lock (_q)
		{
			if (_buf.Length + line.Length > 4194304)
			{
				_dropped++;
			}
			else
			{
				_buf.Append(line);
			}
		}
	}

	public static void Flush()
	{
		try
		{
			string text;
			long dropped;
			lock (_q)
			{
				if (_buf.Length == 0 && _dropped == 0L)
				{
					return;
				}
				text = _buf.ToString();
				_buf.Clear();
				dropped = _dropped;
				_dropped = 0L;
			}
			if (dropped > 0)
			{
				text = text + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " g=" + GameTime + " [" + Tag + "/DIAG] ped=0 ev=DROPPED lines=" + dropped + Environment.NewLine;
			}
			Lock();
			try
			{
				long len = 0L;
				try
				{
					if (File.Exists(FilePath))
					{
						len = new FileInfo(FilePath).Length;
					}
				}
				catch
				{
				}
				if (len > 0 && len + text.Length > MaxBytes)
				{
					Rotate();
				}
				File.AppendAllText(FilePath, text);
			}
			catch
			{
			}
			finally
			{
				Unlock();
			}
		}
		catch
		{
		}
	}

	private static string Nth(int n)
	{
		if (n != 0)
		{
			return Path.Combine(Path.GetDirectoryName(FilePath), Path.GetFileNameWithoutExtension(FilePath) + "." + n + ".log");
		}
		return FilePath;
	}

	private static void Rotate()
	{
		try
		{
			if (Files <= 1)
			{
				File.WriteAllText(FilePath, "");
				return;
			}
			string last = Nth(Files - 1);
			if (File.Exists(last))
			{
				File.Delete(last);
			}
			for (int i = Files - 2; i >= 0; i--)
			{
				string a = Nth(i);
				if (File.Exists(a))
				{
					File.Move(a, Nth(i + 1));
				}
			}
		}
		catch
		{
		}
	}

	private static void Lock()
	{
		try
		{
			_mx?.WaitOne(2000);
		}
		catch (AbandonedMutexException)
		{
		}
		catch
		{
		}
	}

	private static void Unlock()
	{
		try
		{
			_mx?.ReleaseMutex();
		}
		catch
		{
		}
	}
}

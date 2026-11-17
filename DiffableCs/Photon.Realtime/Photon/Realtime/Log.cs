namespace Photon.Realtime;

public static class Log
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0`1
	{
		public Action<MessageType> handler; //Field offset: 0x0

		public <>c__DisplayClass3_0`1() { }

		internal void <ListenManual>b__0(MessageType msg) { }

	}

	public enum LogOutputOption : int
	{
		Auto = null,
		Console = null,
		Debug = null,
		UnityDebug = null,
	}

	public enum PrefixOptions : int
	{
		None = null,
		Time = null,
		Level = null,
		TimeAndLevel = null,
	}

	public static PrefixOptions LogPrefix; //Field offset: 0x0
	private static Action<string> onError; //Field offset: 0x8
	private static Action<string> onWarn; //Field offset: 0x10
	private static Action<string> onInfo; //Field offset: 0x18
	private static Action<string> onDebug; //Field offset: 0x20
	private static Action<Exception, string> onException; //Field offset: 0x28
	private static Stopwatch sw; //Field offset: 0x30
	private static readonly StringBuilder prefixesBuilder; //Field offset: 0x38

	private static Log() { }

	private static string ApplyPrefixes(string msg, LogLevel lvl = null, string prefix = null) { }

	[Conditional("DEBUG")]
	[Conditional("PHOTON_LOG_DEBUG")]
	public static void Debug(string msg, LogLevel lvl = null, string prefix = null) { }

	public static void Error(string msg, LogLevel lvl = null, string prefix = null) { }

	public static void Exception(Exception ex, LogLevel lvl = null, string prefix = null) { }

	[Conditional("DEBUG")]
	[Conditional("PHOTON_LOG_INFO")]
	public static void Info(string msg, LogLevel lvl = null, string prefix = null) { }

	[RuntimeInitializeOnLoadMethod]
	private static void Init() { }

	public static void Init(LogOutputOption logOutput) { }

	public static void Init(Action<string> error, Action<string> warn, Action<string> info, Action<string> debug, Action<Exception, string> exception) { }

	[Conditional("DEBUG")]
	[Conditional("PHOTON_LOG_WARNING")]
	public static void Warn(string msg, LogLevel lvl = null, string prefix = null) { }

}


namespace Liv.Lck;

internal static class LckLog
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"type", "message", "memberName", "filePath", "lineNumber"})]
	private static readonly Queue<ValueTuple<LogType, string, string, string, int>> _earlyLogs; //Field offset: 0x0
	private static bool _isInitialized; //Field offset: 0x8
	private static readonly object _lockObject; //Field offset: 0x10

	private static LckLog() { }

	private static string GetFileName(string filePath) { }

	public static void Log(string message, string memberName = null, string filePath = null, int lineNumber = null) { }

	public static void LogError(string message, string memberName = null, string filePath = null, int lineNumber = null) { }

	[Conditional("LCK_TRACE")]
	public static void LogTrace(string message, string memberName = null, string filePath = null, int lineNumber = null) { }

	public static void LogWarning(string message, string memberName = null, string filePath = null, int lineNumber = null) { }

	internal static void OnLckCoreInitialized() { }

	private static void SendToLckCore(LogType type, string message, string memberName, string filePath, int lineNumber) { }

	private static bool ShouldPrint(LogLevel level) { }

}


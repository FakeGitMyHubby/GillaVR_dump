namespace UnityEngine;

public class Debug
{
	internal static readonly ILogger s_DefaultLogger; //Field offset: 0x0
	internal static ILogger s_Logger; //Field offset: 0x8

	public static bool isDebugBuild
	{
		 get { } //Length: 40
	}

	public static ILogger unityLogger
	{
		 get { } //Length: 88
	}

	private static Debug() { }

	public static void Assert(bool condition, string message) { }

	public static void Assert(bool condition) { }

	public static void AssertFormat(bool condition, string format, object[] args) { }

	internal static bool CallOverridenDebugHandler(Exception exception, Object obj) { }

	public static void DrawLine(Vector3 start, Vector3 end, Color color) { }

	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest) { }

	private static void DrawLine_Injected(in Vector3 start, in Vector3 end, in Color color, float duration, bool depthTest) { }

	public static int ExtractStackTraceNoAlloc(byte* buffer, int bufferMax, string projectFolder) { }

	private static int ExtractStackTraceNoAlloc_Injected(byte* buffer, int bufferMax, ref ManagedSpanWrapper projectFolder) { }

	public static bool get_isDebugBuild() { }

	public static ILogger get_unityLogger() { }

	internal static bool IsLoggingEnabled() { }

	public static void Log(object message) { }

	public static void Log(object message, Object context) { }

	public static void LogAssertion(object message) { }

	public static void LogAssertionFormat(string format, object[] args) { }

	public static void LogError(object message, Object context) { }

	public static void LogError(object message) { }

	public static void LogErrorFormat(Object context, string format, object[] args) { }

	public static void LogErrorFormat(string format, object[] args) { }

	public static void LogException(Exception exception, Object context) { }

	public static void LogException(Exception exception) { }

	public static void LogFormat(string format, object[] args) { }

	public static void LogFormat(Object context, string format, object[] args) { }

	public static void LogFormat(LogType logType, LogOption logOptions, Object context, string format, object[] args) { }

	public static void LogWarning(object message, Object context) { }

	public static void LogWarning(object message) { }

	public static void LogWarningFormat(Object context, string format, object[] args) { }

	public static void LogWarningFormat(string format, object[] args) { }

}


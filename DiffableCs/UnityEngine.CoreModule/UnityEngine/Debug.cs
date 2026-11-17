namespace UnityEngine;

[NativeHeader("Runtime/Export/Debug/Debug.bindings.h")]
[NativeHeader("Runtime/Diagnostics/IntegrityCheck.h")]
[NativeHeader("Runtime/Diagnostics/Validation.h")]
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

	[Conditional("UNITY_ASSERTIONS")]
	public static void Assert(bool condition, string message) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void Assert(bool condition) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void AssertFormat(bool condition, string format, object[] args) { }

	[RequiredByNativeCode]
	internal static bool CallOverridenDebugHandler(Exception exception, Object obj) { }

	[ExcludeFromDocs]
	public static void DrawLine(Vector3 start, Vector3 end, Color color) { }

	[FreeFunction("DebugDrawLine", IsThreadSafe = True)]
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest) { }

	private static void DrawLine_Injected(in Vector3 start, in Vector3 end, in Color color, float duration, bool depthTest) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int ExtractStackTraceNoAlloc(byte* buffer, int bufferMax, string projectFolder) { }

	private static int ExtractStackTraceNoAlloc_Injected(byte* buffer, int bufferMax, ref ManagedSpanWrapper projectFolder) { }

	public static bool get_isDebugBuild() { }

	public static ILogger get_unityLogger() { }

	[RequiredByNativeCode]
	internal static bool IsLoggingEnabled() { }

	public static void Log(object message) { }

	public static void Log(object message, Object context) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void LogAssertion(object message) { }

	[Conditional("UNITY_ASSERTIONS")]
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

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.BurstModule"})]
	public static void LogWarning(object message) { }

	public static void LogWarningFormat(Object context, string format, object[] args) { }

	public static void LogWarningFormat(string format, object[] args) { }

}


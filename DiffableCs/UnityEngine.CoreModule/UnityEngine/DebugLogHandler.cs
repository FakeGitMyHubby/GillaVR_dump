namespace UnityEngine;

[NativeHeader("Runtime/Export/Debug/Debug.bindings.h")]
internal sealed class DebugLogHandler : Action<VisualElement, MatchResultInfo>
{

	public DebugLogHandler() { }

	[NativeMethod(IsThreadSafe = True)]
	internal static void Internal_Log(LogType level, LogOption options, string msg, Object obj) { }

	private static void Internal_Log_Injected(LogType level, LogOption options, ref ManagedSpanWrapper msg, nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static void Internal_LogException(Exception ex, Object obj) { }

	private static void Internal_LogException_Injected(Exception ex, nint obj) { }

	public void LogException(Exception exception, Object context) { }

	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	public void LogFormat(LogType logType, LogOption logOptions, Object context, string format, object[] args) { }

}


namespace UnityEngine;

internal sealed class DebugLogHandler : T
{

	public DebugLogHandler() { }

	internal static void Internal_Log(LogType level, LogOption options, string msg, Object obj) { }

	private static void Internal_Log_Injected(LogType level, LogOption options, ref ManagedSpanWrapper msg, nint obj) { }

	internal static void Internal_LogException(Exception ex, Object obj) { }

	private static void Internal_LogException_Injected(Exception ex, nint obj) { }

	public void LogException(Exception exception, Object context) { }

	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	public void LogFormat(LogType logType, LogOption logOptions, Object context, string format, object[] args) { }

}


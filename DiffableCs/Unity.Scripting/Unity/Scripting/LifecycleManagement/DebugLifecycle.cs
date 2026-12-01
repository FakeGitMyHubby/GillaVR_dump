namespace Unity.Scripting.LifecycleManagement;

internal static class DebugLifecycle
{
	private static readonly bool loggingEnabled; //Field offset: 0x0
	private static readonly bool verificationEnabled; //Field offset: 0x1

	private static DebugLifecycle() { }

	internal static bool IsLoggingEnabled() { }

	internal static bool IsVerificationEnabled() { }

	public static void Log(string message) { }

	public static void ReportError(string message, bool criticalError = null) { }

}


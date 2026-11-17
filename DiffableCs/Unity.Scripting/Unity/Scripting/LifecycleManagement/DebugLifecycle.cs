namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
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


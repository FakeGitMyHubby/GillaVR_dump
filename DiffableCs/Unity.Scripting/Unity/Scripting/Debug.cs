namespace Unity.Scripting;

internal static class Debug
{
	private static IScriptingCoreDebug <scriptingCoreDebug>k__BackingField; //Field offset: 0x0

	public static IScriptingCoreDebug scriptingCoreDebug
	{
		 get { } //Length: 72
		 set { } //Length: 88
	}

	public static void Assert(bool condition) { }

	public static void AssertMsg(bool condition, string message) { }

	public static IScriptingCoreDebug get_scriptingCoreDebug() { }

	public static bool IsDiagnosticSwitchEnabled(string name) { }

	public static void Log(string message) { }

	public static void LogError(string message) { }

	public static void LogError(string message, Exception exception) { }

	public static bool RunAssemblyLoadContextLeakDetection(List<nint> assemblyLoadContextWeakHandles) { }

	public static void set_scriptingCoreDebug(IScriptingCoreDebug value) { }

}


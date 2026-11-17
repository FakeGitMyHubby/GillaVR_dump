namespace Unity.Scripting;

[Nullable(0)]
[NullableContext(1)]
internal static class Debug
{
	[CompilerGenerated]
	[Nullable(2)]
	private static IScriptingCoreDebug <scriptingCoreDebug>k__BackingField; //Field offset: 0x0

	[Nullable(2)]
	public static IScriptingCoreDebug scriptingCoreDebug
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 72
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 88
	}

	public static void Assert(bool condition) { }

	public static void AssertMsg(bool condition, string message) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static IScriptingCoreDebug get_scriptingCoreDebug() { }

	public static bool IsDiagnosticSwitchEnabled(string name) { }

	public static void Log(string message) { }

	public static void LogError(string message) { }

	public static void LogError(string message, Exception exception) { }

	public static bool RunAssemblyLoadContextLeakDetection(List<nint> assemblyLoadContextWeakHandles) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static void set_scriptingCoreDebug(IScriptingCoreDebug value) { }

}


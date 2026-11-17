namespace Fusion;

public abstract class FusionEditorLog
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public ExceptionDispatchInfo edi; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		internal void <Exception>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public ExceptionDispatchInfo edi; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal void <Exception>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public ExceptionDispatchInfo edi; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal void <Exception>b__0() { }

	}

	private static string s_prefixColor; //Field offset: 0x0

	private static FusionEditorLog() { }

	protected FusionEditorLog() { }

	[AssertionMethod]
	[Conditional("UNITY_ASSERTIONS")]
	[ContractAnnotation("condition: false => halt")]
	[HideInCallstack]
	public static void Assert(bool condition) { }

	[AssertionMethod]
	[Conditional("UNITY_ASSERTIONS")]
	[ContractAnnotation("condition: false => halt")]
	[HideInCallstack]
	public static void Assert(bool condition, string message) { }

	private static string Color32ToHex(Color32 color) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Error(string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Error(string msg, Object obj) { }

	[Conditional("UNITY_EDITOR")]
	public static void ErrorConfig(string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void ErrorImport(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void ErrorImport(string assetPath, string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void ErrorImport(string msg, Object asset) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void ErrorInspector(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void ErrorInstaller(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void ErrorPlugin(string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Exception(string message, Exception ex) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Exception(Exception ex) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Exception(Exception ex, Object obj) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Exception(string message, Exception ex, Object obj) { }

	public static void Initialize(bool isDarkMode) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Log(string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Log(string msg, Object obj) { }

	[Conditional("UNITY_EDITOR")]
	public static void LogConfig(string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void LogImport(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void LogImport(string msg, Object asset) { }

	[Conditional("UNITY_EDITOR")]
	public static void LogImport(string assetPath, string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void LogInspector(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void LogInstaller(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void LogPlugin(string msg) { }

	public static void SetPrefixColor(Color32 c) { }

	[Conditional("FUSION_EDITOR_TRACE")]
	[HideInCallstack]
	public static void Trace(string msg) { }

	[Conditional("FUSION_EDITOR_TRACE")]
	public static void TraceConfig(string msg) { }

	[Conditional("FUSION_EDITOR_TRACE_IMPORT")]
	public static void TraceImport(string msg, Object asset) { }

	[Conditional("FUSION_EDITOR_TRACE_IMPORT")]
	public static void TraceImport(string assetPath, string msg) { }

	[Conditional("FUSION_EDITOR_TRACE_IMPORT")]
	[HideInCallstack]
	public static void TraceImport(string msg) { }

	[Conditional("FUSION_EDITOR_TRACE_INSPECTOR")]
	[HideInCallstack]
	public static void TraceInspector(string msg) { }

	[Conditional("FUSION_EDITOR_TRACE")]
	public static void TraceInstaller(string msg) { }

	[Conditional("FUSION_EDITOR_TRACE_MPPM")]
	[HideInCallstack]
	public static void TraceMppm(string msg) { }

	[Conditional("FUSION_EDITOR_TRACE")]
	public static void TracePlugin(string msg) { }

	[Conditional("FUSION_EDITOR_TRACE_TEST")]
	[HideInCallstack]
	public static void TraceTest(string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Warn(string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void Warn(string msg, Object obj) { }

	[Conditional("UNITY_EDITOR")]
	public static void WarnConfig(string msg) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void WarnImport(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void WarnImport(string assetPath, string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void WarnImport(string msg, Object asset) { }

	[Conditional("UNITY_EDITOR")]
	[HideInCallstack]
	public static void WarnInspector(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void WarnInstaller(string msg) { }

	[Conditional("UNITY_EDITOR")]
	public static void WarnPlugin(string msg) { }

}


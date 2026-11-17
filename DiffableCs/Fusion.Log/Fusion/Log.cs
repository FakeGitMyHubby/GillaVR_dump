namespace Fusion;

public static class Log
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static CreateLogStreamDelegate <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal LogStream <InitializeForConsole>b__12_0(LogLevel type, LogFlags flags, TraceChannels channel) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public ExceptionDispatchInfo edi; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal void <Exception>b__0() { }

	}

	public delegate CreateLogStreamDelegate
	{

		public CreateLogStreamDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(LogLevel level, LogFlags flags, TraceChannels channel, AsyncCallback callback, object object) { }

		public virtual LogStream EndInvoke(IAsyncResult result) { }

		public virtual LogStream Invoke(LogLevel level, LogFlags flags, TraceChannels channel) { }

	}

	private class DelegateMessageStream : LogStream
	{
		private readonly Action<string> _logAction; //Field offset: 0x10
		private readonly Action<Exception> _exceptionAction; //Field offset: 0x18
		private readonly string _prefix; //Field offset: 0x20

		public DelegateMessageStream(Action<string> action, Action<Exception> exceptionAction, string prefix = null) { }

		public override void Log(ILogSource source, string message) { }

		public override void Log(string message) { }

		public override void Log(ILogSource source, string message, Exception error) { }

		public override void Log(string message, Exception error) { }

		public override void Log(Exception error) { }

	}

	[IsByRefLike]
	[IsReadOnly]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	private struct Factory
	{
		public readonly CreateLogStreamDelegate StreamFactory; //Field offset: 0x0
		public readonly LogSettings Settings; //Field offset: 0x8

		public Factory(LogSettings settings, CreateLogStreamDelegate streamFactory) { }

		public void Init(ref DebugLogStream stream, TraceChannels channel) { }

		public void Init(ref TraceLogStream stream, TraceChannels channel) { }

		public void Init(ref LogStream stream, LogLevel logLevel) { }

	}

	[CompilerGenerated]
	private static bool <IsInitialized>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static LogSettings <Settings>k__BackingField; //Field offset: 0x4

	[Obsolete("Use IsInitialized instead")]
	public static bool Initialized
	{
		 get { } //Length: 64
	}

	public static bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 80
	}

	public static LogSettings Settings
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 76
	}

	[Conditional("DEBUG")]
	[Obsolete("Use string overloads instead")]
	public static void Debug(T source, object msg) { }

	[Conditional("DEBUG")]
	[Obsolete("Use string overloads instead")]
	public static void Debug(object msg) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[HideInCallstack]
	public static void Debug(string message) { }

	[Conditional("DEBUG")]
	[Obsolete("Use string overloads instead")]
	public static void DebugError(T source, object msg) { }

	[Conditional("DEBUG")]
	[Obsolete("Use string overloads instead")]
	public static void DebugError(object msg) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public static void DebugError(string message) { }

	[Conditional("DEBUG")]
	[Obsolete("Use string overloads instead")]
	public static void DebugWarn(object msg) { }

	[Conditional("DEBUG")]
	[Obsolete("Use string overloads instead")]
	public static void DebugWarn(T source, object msg) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public static void DebugWarn(string message) { }

	public static void Dispose() { }

	private static void DisposeAndNullify(ref T obj) { }

	[Obsolete("Use overloads with strings instead")]
	public static void Error(object msg) { }

	[Obsolete("Use overloads with strings instead")]
	internal static void Error(ILogSource source, object msg) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[Conditional("FUSION_LOGLEVEL_WARN")]
	[Conditional("FUSION_LOGLEVEL_ERROR")]
	[HideInCallstack]
	public static void Error(ILogSource logSource, string message) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[Conditional("FUSION_LOGLEVEL_WARN")]
	[Conditional("FUSION_LOGLEVEL_ERROR")]
	[HideInCallstack]
	public static void Error(string message) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[Conditional("FUSION_LOGLEVEL_WARN")]
	[Conditional("FUSION_LOGLEVEL_ERROR")]
	[HideInCallstack]
	public static void Exception(ILogSource source, string message, Exception ex) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[Conditional("FUSION_LOGLEVEL_WARN")]
	[Conditional("FUSION_LOGLEVEL_ERROR")]
	[HideInCallstack]
	public static void Exception(string message, Exception ex) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[Conditional("FUSION_LOGLEVEL_WARN")]
	[Conditional("FUSION_LOGLEVEL_ERROR")]
	[HideInCallstack]
	public static void Exception(Exception ex) { }

	public static bool get_Initialized() { }

	[CompilerGenerated]
	public static bool get_IsInitialized() { }

	[CompilerGenerated]
	public static LogSettings get_Settings() { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[HideInCallstack]
	public static void Info(ILogSource logSource, string message) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[HideInCallstack]
	public static void Info(string message) { }

	[Obsolete("Use overloads with strings instead")]
	public static void Info(object msg) { }

	[Obsolete("Use overloads with strings instead")]
	internal static void Info(ILogSource source, object msg) { }

	[Obsolete("Use Initialize instead")]
	public static void Init(Action<string> info, Action<string> warn, Action<string> error, Action<Exception> exn) { }

	[Obsolete("Use InitializeForConsole instead")]
	public static void InitForConsole() { }

	[Obsolete("Use InitializeForConsole instead")]
	public static void InitForConsole(LogType logType) { }

	public static void Initialize(LogLevel logLevel, CreateLogStreamDelegate streamFactory, TraceChannels traceChannels = null) { }

	public static void Initialize(LogSettings settings, CreateLogStreamDelegate streamFactory) { }

	public static void InitializeForConsole(LogSettings settings) { }

	public static void InitializeForConsole(LogLevel logLevel, TraceChannels traceChannels = null) { }

	private static void InitInternal(in Factory factory) { }

	private static void InitPartial(in Factory factory) { }

	[CompilerGenerated]
	private static void set_IsInitialized(bool value) { }

	[CompilerGenerated]
	private static void set_Settings(LogSettings value) { }

	[Conditional("FUSION_TRACE_GLOBAL")]
	public static void Trace(T source, string msg) { }

	[Conditional("FUSION_TRACE_GLOBAL")]
	public static void Trace(string msg) { }

	[Conditional("TRACE")]
	[Obsolete("Use string overloads instead")]
	public static void Trace(T source, object msg) { }

	[Conditional("TRACE")]
	[Obsolete("Use string overloads instead")]
	public static void Trace(object msg) { }

	[Conditional("FUSION_TRACE_GLOBAL")]
	public static void TraceError(T source, string msg) { }

	[Conditional("TRACE")]
	[Obsolete("Use string overloads instead")]
	public static void TraceError(object msg) { }

	[Conditional("TRACE")]
	[Obsolete("Use string overloads instead")]
	public static void TraceError(T source, object msg) { }

	[Conditional("FUSION_TRACE_GLOBAL")]
	public static void TraceError(string msg) { }

	[Conditional("FUSION_TRACE_REALTIME")]
	public static void TraceRealtime(T source, string msg) { }

	[Conditional("FUSION_TRACE_REALTIME")]
	public static void TraceRealtime(string msg) { }

	[Conditional("FUSION_TRACE_REALTIME")]
	public static void TraceRealtimeError(string msg) { }

	[Conditional("FUSION_TRACE_REALTIME")]
	public static void TraceRealtimeError(T source, string msg) { }

	[Conditional("FUSION_TRACE_REALTIME")]
	public static void TraceRealtimeWarn(string msg) { }

	[Conditional("FUSION_TRACE_REALTIME")]
	public static void TraceRealtimeWarn(T source, string msg) { }

	[Conditional("FUSION_TRACE_SCENEMANAGER")]
	public static void TraceSceneManager(string msg) { }

	[Conditional("FUSION_TRACE_SCENEMANAGER")]
	public static void TraceSceneManager(T source, string msg) { }

	[Conditional("FUSION_TRACE_SCENEMANAGER")]
	public static void TraceSceneManagerError(string msg) { }

	[Conditional("FUSION_TRACE_SCENEMANAGER")]
	public static void TraceSceneManagerError(T source, string msg) { }

	[Conditional("FUSION_TRACE_SCENEMANAGER")]
	public static void TraceSceneManagerWarn(string msg) { }

	[Conditional("FUSION_TRACE_SCENEMANAGER")]
	public static void TraceSceneManagerWarn(T source, string msg) { }

	[Conditional("FUSION_TRACE_GLOBAL")]
	public static void TraceWarn(T source, string msg) { }

	[Conditional("TRACE")]
	[Obsolete("Use string overloads instead")]
	public static void TraceWarn(object msg) { }

	[Conditional("FUSION_TRACE_GLOBAL")]
	public static void TraceWarn(string msg) { }

	[Conditional("TRACE")]
	[Obsolete("Use string overloads instead")]
	public static void TraceWarn(T source, object msg) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[Conditional("FUSION_LOGLEVEL_WARN")]
	[HideInCallstack]
	public static void Warn(ILogSource logSource, string message) { }

	[Conditional("FUSION_LOGLEVEL_TRACE")]
	[Conditional("FUSION_LOGLEVEL_DEBUG")]
	[Conditional("FUSION_LOGLEVEL_INFO")]
	[Conditional("FUSION_LOGLEVEL_WARN")]
	[HideInCallstack]
	public static void Warn(string message) { }

	[Obsolete("Use overloads with strings instead")]
	internal static void Warn(ILogSource source, object msg) { }

	[Obsolete("Use overloads with strings instead")]
	public static void Warn(object msg) { }

}


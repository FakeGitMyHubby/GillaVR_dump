namespace System.Runtime.Diagnostics;

internal abstract class DiagnosticTraceBase
{
	protected static string AppDomainFriendlyName; //Field offset: 0x0
	private object thisLock; //Field offset: 0x10
	private bool tracingEnabled; //Field offset: 0x18
	private bool calledShutdown; //Field offset: 0x19
	private bool haveListeners; //Field offset: 0x1A
	private SourceLevels level; //Field offset: 0x1C
	protected string TraceSourceName; //Field offset: 0x20
	private TraceSource traceSource; //Field offset: 0x28
	private string eventSourceName; //Field offset: 0x30
	[CompilerGenerated]
	private DateTime <LastFailure>k__BackingField; //Field offset: 0x38

	protected bool CalledShutdown
	{
		 get { } //Length: 8
	}

	protected string EventSourceName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool HaveListeners
	{
		 get { } //Length: 8
	}

	protected DateTime LastFailure
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SourceLevels Level
	{
		 get { } //Length: 100
	}

	protected static int ProcessId
	{
		 get { } //Length: 348
	}

	protected static string ProcessName
	{
		 get { } //Length: 348
	}

	public TraceSource TraceSource
	{
		 get { } //Length: 8
	}

	public bool TracingEnabled
	{
		 get { } //Length: 32
	}

	private static DiagnosticTraceBase() { }

	public DiagnosticTraceBase(string traceSourceName) { }

	protected void AddDomainEventHandlersForCleanup() { }

	internal static string CreateDefaultSourceString(object source) { }

	protected static string CreateSourceString(object source) { }

	private void ExitOrUnloadEventHandler(object sender, EventArgs e) { }

	private SourceLevels FixLevel(SourceLevels level) { }

	protected bool get_CalledShutdown() { }

	protected string get_EventSourceName() { }

	public bool get_HaveListeners() { }

	[CompilerGenerated]
	protected DateTime get_LastFailure() { }

	public SourceLevels get_Level() { }

	protected static int get_ProcessId() { }

	protected static string get_ProcessName() { }

	public TraceSource get_TraceSource() { }

	public bool get_TracingEnabled() { }

	public abstract bool IsEnabled() { }

	protected void LogTraceFailure(string traceString, Exception exception) { }

	protected virtual void OnSetLevel(SourceLevels level) { }

	protected abstract void OnShutdownTracing() { }

	protected abstract void OnUnhandledException(Exception exception) { }

	protected void set_EventSourceName(string value) { }

	[CompilerGenerated]
	protected void set_LastFailure(DateTime value) { }

	private void SetLevel(SourceLevels level) { }

	protected void SetTraceSource(TraceSource traceSource) { }

	public bool ShouldTrace(TraceEventType type) { }

	public virtual bool ShouldTrace(TraceEventLevel level) { }

	public bool ShouldTraceToTraceSource(TraceEventLevel level) { }

	private void ShutdownTracing() { }

	protected static string StackTraceString(Exception exception) { }

	public abstract void TraceEventLogEvent(TraceEventType type, TraceRecord traceRecord) { }

	protected void UnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs args) { }

	private static void UnsafeRemoveDefaultTraceListener(TraceSource traceSource) { }

	public static string XmlEncode(string text) { }

}


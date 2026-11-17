namespace Fusion;

public abstract class LogStream : T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public Action<string> info; //Field offset: 0x10
		public Action<Exception> exn; //Field offset: 0x18
		public Action<string> warn; //Field offset: 0x20
		public Action<string> error; //Field offset: 0x28

		public <>c__DisplayClass34_0() { }

		internal LogStream <Init>b__0(LogLevel type, LogFlags flags, TraceChannels name) { }

	}


	protected LogStream() { }

	public virtual void Dispose() { }

	[CanBeNull]
	public LogStream If(bool condition) { }

	[CanBeNull]
	internal LogStream Limit(LogTracker tracker, int dynamicUniqueId, out ulong logCount, out bool allowLogging) { }

	[CanBeNull]
	internal LogStream Limit(LogTracker tracker, int dynamicUniqueId, out ulong logCount) { }

	[CanBeNull]
	internal LogStream Limit(LogTracker tracker, int dynamicUniqueId) { }

	[HideInCallstack]
	public virtual void Log(ILogSource source, string message) { }

	[HideInCallstack]
	public abstract void Log(string message) { }

	[HideInCallstack]
	public virtual void Log(ILogSource source, string message, Exception error) { }

	[HideInCallstack]
	public virtual void Log(ILogSource source, Exception error) { }

	[HideInCallstack]
	public virtual void Log(string message, Exception error) { }

	[HideInCallstack]
	public abstract void Log(Exception error) { }

	[Conditional("DEBUG")]
	internal void Log(object message) { }

	[CanBeNull]
	public LogStream Once(ref bool flag) { }

}


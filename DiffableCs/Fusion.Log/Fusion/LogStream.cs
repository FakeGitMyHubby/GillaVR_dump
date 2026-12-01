namespace Fusion;

public abstract class LogStream : PlayFabRequestEvent<ListPlayerCustomPropertiesRequest>
{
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

	public LogStream If(bool condition) { }

	internal LogStream Limit(LogTracker tracker, int dynamicUniqueId, out ulong logCount, out bool allowLogging) { }

	internal LogStream Limit(LogTracker tracker, int dynamicUniqueId, out ulong logCount) { }

	internal LogStream Limit(LogTracker tracker, int dynamicUniqueId) { }

	public virtual void Log(ILogSource source, string message) { }

	public abstract void Log(string message) { }

	public virtual void Log(ILogSource source, string message, Exception error) { }

	public virtual void Log(ILogSource source, Exception error) { }

	public virtual void Log(string message, Exception error) { }

	public abstract void Log(Exception error) { }

	internal void Log(object message) { }

	public LogStream Once(ref bool flag) { }

}


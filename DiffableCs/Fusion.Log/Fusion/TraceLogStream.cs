namespace Fusion;

public sealed class TraceLogStream : T
{
	public readonly LogStream InfoStream; //Field offset: 0x10
	public readonly LogStream WarnStream; //Field offset: 0x18
	public readonly LogStream ErrorStream; //Field offset: 0x20

	public TraceLogStream(LogStream innerStream, LogStream warnStream, LogStream errorStream) { }

	public void Dispose() { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Error(ILogSource source, string message) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Error(string message) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Error(Exception message) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Exception(Exception message) { }

	[CanBeNull]
	public TraceLogStream If(bool condition) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Info(ILogSource source, string message) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Info(string message) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Log(ILogSource source, string message) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Log(string message) { }

	[Conditional("DEBUG")]
	internal void Log(object message) { }

	[CanBeNull]
	public TraceLogStream Once(ref bool flag) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Warn(ILogSource source, string message) { }

	[Conditional("TRACE")]
	[HideInCallstack]
	public void Warn(string message) { }

}


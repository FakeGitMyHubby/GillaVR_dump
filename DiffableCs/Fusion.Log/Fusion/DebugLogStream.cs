namespace Fusion;

public sealed class DebugLogStream : T
{
	public readonly LogStream InfoStream; //Field offset: 0x10

	public DebugLogStream(LogStream innerStream) { }

	public void Dispose() { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public void Error(ILogSource source, string message) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public void Error(string message) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public void Error(Exception message) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public void Exception(Exception message) { }

	[CanBeNull]
	public DebugLogStream If(bool condition) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public void Info(ILogSource source, string message) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public void Info(string message) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	public void Log(ILogSource source, string message) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	public void Log(string message) { }

	[Conditional("DEBUG")]
	internal void Log(object message) { }

	[CanBeNull]
	public DebugLogStream Once(ref bool flag) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public void Warn(ILogSource source, string message) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[Obsolete("No longer functional", True)]
	public void Warn(string message) { }

}

